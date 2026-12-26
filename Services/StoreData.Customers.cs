using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Customers, loyalty points and the catalog accessor used by the Set-Up pages (11_Customers).</summary>
public sealed partial class StoreData
{
    /// <summary>
    /// Invoice amount that earns one loyalty point. The reference screens show points (11_Customers/0086) but not the
    /// earning rule, so 1 point per 100 is a guess; it is listed in reports/customers-gap-list.md.
    /// </summary>
    public const decimal LoyaltyAmountPerPoint = 100m;

    /// <summary>The item catalog, for pages that need item stock (Manage Stock, Stock Correction).</summary>
    public ProductCatalog Catalog => _catalog;

    public string NextCustomerCode() =>
        $"C{Customers.Select(c => int.TryParse(c.Code.TrimStart('C'), out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1:00000}";

    public string NextLoyaltyNumber() =>
        $"LY{Customers.Select(c => int.TryParse(c.LoyaltyNumber.Replace("LY", ""), out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1:000000}";

    /// <summary>Checks and adds or updates a customer. Invoices keep the old name text, so a rename only changes the master.</summary>
    /// <param name="checkMobile">False when the mobile number cannot have changed, so an old duplicate does not stop the save.</param>
    public void SaveCustomer(Customer customer, bool isNew, bool checkMobile = true)
    {
        Require(isNew ? "Customer - Add" : "Customer - Edit");
        if (customer.Name.Trim().Length == 0) throw new InvalidOperationException("Customer Name cannot be empty.");
        if (Customers.Any(c => c != customer && c.Name.Equals(customer.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A customer named {customer.Name.Trim()} already exists.");
        if (checkMobile && HasMobileOfAnother(customer, customer.Mobile))
            throw new InvalidOperationException(isNew
                ? "Mobile Number already exists with another customer. Customer might be inactive."
                : "Failed to Update the Customer. Mobile Number already exists with another customer.");
        if (customer.IsLoyaltyEnrolled)
        {
            if (customer.LoyaltyNumber.Length == 0) customer.LoyaltyNumber = NextLoyaltyNumber();
            if (Customers.Any(c => c != customer && c.LoyaltyNumber == customer.LoyaltyNumber))
                throw new InvalidOperationException($"The loyalty number {customer.LoyaltyNumber} is already used.");
            customer.EnrollmentDate ??= DateTime.Today;
        }
        if (!CustomerGroups.Any(g => g.Name == customer.Group)) customer.Group = CustomerGroups[0].Name;
        if (isNew) Customers.Add(customer);
        RefreshLoyaltyPoints(customer);
        PersistCustomer(customer);
    }

    /// <summary>What two mobile numbers are compared by: the last digits, "Phone Number Length" of them, without spaces and signs.</summary>
    private static string MobileKey(string mobile, int length)
    {
        var digits = string.Concat(mobile.Where(char.IsDigit));
        return length > 0 && digits.Length > length ? digits[^length..] : digits;
    }

    private bool HasMobileOfAnother(Customer customer, string mobile)
    {
        var key = MobileKey(mobile, Settings.PhoneLength);
        return key.Length > 0 && Customers.Any(c => c != customer && MobileKey(c.Mobile, Settings.PhoneLength) == key);
    }

    /// <summary>
    /// "Update Existing Customer Database" (tutorial D692): cuts every stored mobile number to its last <paramref name="length"/>
    /// digits. A number that another customer has already is left as it is and reported.
    /// </summary>
    public void ShortenMobileNumbers(int length, Action<string> updated, Action<string> failed)
    {
        Require("Customer - Edit");
        if (length <= 0) throw new InvalidOperationException("Enter a Phone Number Length of more than 0.");
        foreach (var customer in Customers.ToList())
        {
            var (old, key) = (customer.Mobile, MobileKey(customer.Mobile, length));
            if (key.Length == 0 || key == old) continue;
            if (Customers.Any(c => c != customer && MobileKey(c.Mobile, length) == key))
            {
                failed($"Customer \"{customer.Name}\" with Mobile Number \"{old}\" : Mobile Number already exists with another customer.");
                continue;
            }
            customer.Mobile = key;
            try
            {
                PersistCustomer(customer);
                updated($"Customer \"{customer.Name}\"  with Mobile Number \"{key}\" Updated successfully.");
            }
            catch (InvalidOperationException ex)
            {
                customer.Mobile = old;
                failed($"Customer \"{customer.Name}\" with Mobile Number \"{old}\" : {ex.Message}");
            }
        }
    }

    /// <summary>
    /// The credit limit in force: the customer's own, or the one in Settings > General for a customer with "Use System Default
    /// Credit Limit". While that setting is 0 (not set) the customer's own limit stays in force.
    /// </summary>
    public decimal CreditLimitOf(Customer customer) =>
        customer.UseSystemDefaultCreditLimit && Settings.DefaultCreditLimit > 0 ? Settings.DefaultCreditLimit : customer.CreditLimit;

    /// <summary>Deletes a customer that has no invoices, returns or pending money.</summary>
    public void DeleteCustomer(Customer customer)
    {
        Require("Customer - Delete");
        if (Invoices.Any(i => i.CustomerInfo == customer || i.Customer == customer.Name))
            throw new InvalidOperationException($"{customer.Name} has sales invoices, so the customer cannot be deleted. Mark the customer inactive instead.");
        if (customer.StoreCredit != 0 || customer.AdvanceAmount != 0)
            throw new InvalidOperationException($"{customer.Name} still has store credit or advance money, so the customer cannot be deleted.");
        Customers.Remove(customer);
        PersistDeleteCustomer(customer.Code);
    }

    /// <summary>Writes customer groups after Customer Group Manager add/edit/delete.</summary>
    public void PersistCustomerGroups()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Customers.ReplaceGroupsAsync(CustomerGroups).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save customer groups to the database.\n" + ex.Message, ex); }
    }

    private void PersistCustomer(Customer customer)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Customers.UpsertCustomerAsync(customer).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the customer to the database.\n" + ex.Message, ex); }
        RenameAccount($"C-{customer.Code}", customer.LedgerAccount);
    }

    private void PersistDeleteCustomer(string customerCode)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Customers.DeleteCustomerAsync(customerCode).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the customer from the database.\n" + ex.Message, ex); }
    }

    /// <summary>
    /// Loyalty Transaction Details (11_Customers/0086): one credit per invoice of an enrolled customer, dated after
    /// enrolment, and a debit when that invoice was cancelled.
    /// </summary>
    public IReadOnlyList<LoyaltyTransaction> LoyaltyTransactions(Customer customer)
    {
        var list = new List<LoyaltyTransaction>();
        if (!customer.IsLoyaltyEnrolled) return list;
        foreach (var invoice in Invoices.Where(i => i.CustomerInfo == customer || i.Customer == customer.Name))
        {
            if (customer.EnrollmentDate is { } since && invoice.SavedAt.Date < since.Date) continue;
            // Set-Up > Loyalty Points: the active setting's invoice and flat ranges; without one, 1 point per 100.
            var points = ActiveLoyaltySetting(invoice.SavedAt, customer.Group) is not null
                ? Math.Floor(LoyaltyPointsFor(invoice.Total, invoice.SavedAt, customer.Group))
                : Math.Floor(invoice.Total / LoyaltyAmountPerPoint);
            if (points <= 0) continue;
            list.Add(new LoyaltyTransaction(invoice.BusinessLocation.Length > 0 ? invoice.BusinessLocation : Locations[0].ShopName,
                customer.Name, invoice.SavedAt, points, 0, 0, $"Points earned on invoice {invoice.Number}"));
            if (invoice.IsCanceled)
                list.Add(new LoyaltyTransaction(invoice.BusinessLocation.Length > 0 ? invoice.BusinessLocation : Locations[0].ShopName,
                    customer.Name, invoice.CanceledAt ?? invoice.SavedAt, 0, points, 0, $"Points taken back: invoice {invoice.Number} cancelled"));
        }
        list.AddRange(_loyaltyMoves.Where(t => t.Customer == customer).Select(t => t.Transaction));
        return list.OrderBy(t => t.Date).ToList();
    }

    /// <summary>Redemptions and adjustments made in Customer Manager; invoices give the rest of the transactions.</summary>
    private readonly List<(Customer Customer, LoyaltyTransaction Transaction)> _loyaltyMoves = [];

    /// <summary>
    /// Customer Manager "Redeem Loyalty Points": turns points into store credit at the Loyalty Redemption Setting's
    /// rate (Set-Up > Loyalty Points), which Pay Now's Store Credit tab then spends. Returns the store credit added.
    /// </summary>
    public decimal RedeemLoyaltyPoints(Customer customer, decimal points, DateTime at)
    {
        if (CannotRedeemLoyalty(customer, points) is { } reason) throw new InvalidOperationException(reason);
        var credit = StoreCreditForPoints(points);
        if (credit <= 0) throw new InvalidOperationException($"{points:0.##} points are worth no store credit at the redemption setting's rate.");
        customer.StoreCredit += credit;
        _loyaltyMoves.Add((customer, new LoyaltyTransaction(Locations[0].ShopName, customer.Name, at, 0, 0, points,
            $"Redeemed for {credit:N2} store credit")));
        RefreshLoyaltyPoints(customer);
        PersistCustomer(customer);
        return credit;
    }

    /// <summary>Customer Manager "Adjust Loyalty Points": adds (plus) or takes away (minus) points, with a reason.</summary>
    public void AdjustLoyaltyPoints(Customer customer, decimal change, string reason, DateTime at)
    {
        if (!customer.IsLoyaltyEnrolled) throw new InvalidOperationException($"{customer.Name} is not enrolled for loyalty points.");
        if (change == 0) throw new InvalidOperationException("Enter the points to add (plus) or take away (minus).");
        if (change < 0 && -change > customer.LoyaltyPoints)
            throw new InvalidOperationException($"{customer.Name} has only {customer.LoyaltyPoints:0.##} points, so {-change:0.##} cannot be taken away.");
        var narration = reason.Trim().Length > 0 ? $"Adjusted: {reason.Trim()}" : "Adjusted";
        _loyaltyMoves.Add((customer, new LoyaltyTransaction(Locations[0].ShopName, customer.Name, at,
            change > 0 ? change : 0, change < 0 ? -change : 0, 0, narration)));
        RefreshLoyaltyPoints(customer);
    }

    public void RefreshLoyaltyPoints(Customer customer) =>
        customer.LoyaltyPoints = LoyaltyTransactions(customer).Sum(t => t.CreditPoints - t.DebitPoints - t.UsedCreditPoints);

    public void RefreshLoyaltyPoints()
    {
        foreach (var customer in Customers) RefreshLoyaltyPoints(customer);
    }

    /// <summary>What the customer still owes on their invoices (Customer Manager "Pending Amount").</summary>
    public decimal PendingFromCustomer(Customer customer) => PendingInvoicesOf(customer).Sum(i => i.PendingAmount);
}
