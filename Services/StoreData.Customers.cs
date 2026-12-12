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
    public void SaveCustomer(Customer customer, bool isNew)
    {
        if (customer.Name.Trim().Length == 0) throw new InvalidOperationException("Customer Name cannot be empty.");
        if (Customers.Any(c => c != customer && c.Name.Equals(customer.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A customer named {customer.Name.Trim()} already exists.");
        if (customer.Mobile.Length > 0 && Customers.Any(c => c != customer && c.Mobile == customer.Mobile))
            throw new InvalidOperationException($"The mobile number {customer.Mobile} is already used by another customer.");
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
    }

    /// <summary>Deletes a customer that has no invoices, returns or pending money.</summary>
    public void DeleteCustomer(Customer customer)
    {
        if (Invoices.Any(i => i.CustomerInfo == customer || i.Customer == customer.Name))
            throw new InvalidOperationException($"{customer.Name} has sales invoices, so the customer cannot be deleted. Mark the customer inactive instead.");
        if (customer.StoreCredit != 0 || customer.AdvanceAmount != 0)
            throw new InvalidOperationException($"{customer.Name} still has store credit or advance money, so the customer cannot be deleted.");
        Customers.Remove(customer);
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
            var points = Math.Floor(invoice.Total / LoyaltyAmountPerPoint);
            if (points <= 0) continue;
            list.Add(new LoyaltyTransaction(invoice.BusinessLocation.Length > 0 ? invoice.BusinessLocation : Locations[0].ShopName,
                customer.Name, invoice.SavedAt, points, 0, 0, $"Points earned on invoice {invoice.Number}"));
            if (invoice.IsCanceled)
                list.Add(new LoyaltyTransaction(invoice.BusinessLocation.Length > 0 ? invoice.BusinessLocation : Locations[0].ShopName,
                    customer.Name, invoice.CanceledAt ?? invoice.SavedAt, 0, points, 0, $"Points taken back: invoice {invoice.Number} cancelled"));
        }
        return list.OrderBy(t => t.Date).ToList();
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
