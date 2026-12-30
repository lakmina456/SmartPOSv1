using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>A financial account that SmartPOS makes by itself, with the account group it belongs to.</summary>
public sealed record FaAccount(string Name, string Group, bool IsProfitAndLoss, string Description);

/// <summary>
/// Accounts: every document posts its double-entry lines in the same save (<see cref="Post{T}"/>), and keeps them as they
/// were posted. Account names, groups, transaction types and narrations follow the live original, read on 25 Dec 2026
/// (HDPOS_Investigation/live_parity/FA-posting, log E-108).
/// </summary>
public sealed partial class StoreData
{
    /// <summary>Account groups, as listed beside Financial Accounts.</summary>
    public static readonly string[] AccountGroups =
        ["Bank Accounts", "Cash-in-hand", "Current Liabilities", "Direct Expenses", "Duties & Taxes", "Indirect Expenses",
         "Indirect Incomes", "Purchase Accounts", "Sales Accounts", "Sundry Creditors", "Sundry Debtors"];

    /// <summary>Narration of a pending amount received without a receipt; such a payment posts on its own date.</summary>
    private const string PendingAmountReceived = "Pending amount received";

    private readonly Dictionary<string, FaPosting[]> _accountEntries = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The account lines of every document and journal entry, oldest first.</summary>
    public IReadOnlyList<FaPosting> FaPostings()
    {
        var journal = Table("fa_manual").Select(row => new FaPosting(row.Text("BusinessLocation"), row.Text("TransactionType"),
            row.Text("AccountName"), row.Date("TransactionDate") ?? DateTime.Today, row.Number("CreditAmount"), row.Number("DebitAmount"),
            row.Text("NarrationText"), row.Text("DocumentNumber")) { CashRegister = row.Text("CashRegister") });
        return _accountEntries.Values.SelectMany(e => e).Concat(journal).OrderBy(p => p.TransactionDate).ToList();
    }

    // ================= Accounts =================

    private static FaAccount ShopAccount(string name, string group, string shop, bool profitAndLoss = false) =>
        new($"{name} ({shop})", group, profitAndLoss, $"Auto Generated {name.Replace(" A/c", "")} Account");

    private static FaAccount PettyCash(string shop) => ShopAccount("Petty Cash A/c", "Cash-in-hand", shop);
    private static FaAccount Discount(string shop) => ShopAccount("Discount A/c", "Indirect Expenses", shop, profitAndLoss: true);
    private static FaAccount PurchaseDiscount(string shop) => ShopAccount("Purchase Discount A/c", "Indirect Incomes", shop, profitAndLoss: true);
    private static FaAccount RoundOff(string shop) => ShopAccount("Round Off A/c", "Indirect Expenses", shop, profitAndLoss: true);
    private static FaAccount StoreCredit(string shop) => ShopAccount("Store Credit A/c", "Current Liabilities", shop);
    private static FaAccount GiftCard(string shop) => ShopAccount("Gift Card A/c", "Current Liabilities", shop);

    /// <summary>The account chosen in Settings > FA Setting.</summary>
    private FaAccount SalesAccount(string setting = "fa.sales") =>
        new(Settings.Get(setting, "Sales A/c"), "Sales Accounts", true, "Auto Generated Sales Account");
    private FaAccount PurchaseAccount(string setting = "fa.purchase") =>
        new(Settings.Get(setting, "Purchase A/c"), "Purchase Accounts", true, "Auto Generated Purchase Account");

    /// <summary>"&lt;agency> A/c": what a finance agency owes for the bills it took over (live original, Q24).</summary>
    private static FaAccount AgencyAccount(string agency) => new($"{agency} A/c", "Sundry Debtors", false, "Auto generated finance agency account.");

    /// <summary>
    /// Why this agency cannot take over <paramref name="amount"/> more, or null when it can: it must be a saved agency, and with
    /// "Consider Credit Limit" its account may not go above the limit (tutorial D088).
    /// </summary>
    public string? FinanceAgencyProblem(string name, decimal amount)
    {
        if (Table(HiddenTables.FinanceAgencies).FirstOrDefault(a => a.Text("Name").Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)) is not { } agency)
            return "Select the finance agency.";
        if (!agency.Flag("IsConsiderCreditLimit")) return null;
        var owes = AccountBalances(DateTime.MinValue, DateTime.MaxValue.Date).GetValueOrDefault(AgencyAccount(agency.Text("Name")).Name);
        var left = Math.Max(0, agency.Number("CreditLimit") - owes);
        return amount > left ? $"{agency.Text("Name")} can take only {left:N2} more (credit limit)." : null;
    }

    /// <summary>The account named on the card terminal (Credit Card Terminal Manager), or null when it has none.</summary>
    private FaAccount? TerminalAccount(string terminal) =>
        terminal.Length > 0 && Table("card_terminals").FirstOrDefault(t => t.Text("Name") == terminal)?.Text("AccountName") is { Length: > 0 } account
            ? new FaAccount(account, "Bank Accounts", false, "Card terminal account.") : null;

    private static FaAccount PurchaseFreight() => new("Purchase Freight A/c", "Direct Expenses", true, "Auto Generated Purchase Freight Account");

    // Invoice lines name the parts of a GST "CGST 2.5"; the Tax Manager and the accounts name them "CGST@2.5".
    private static FaAccount SalesTax(string tax) =>
        new($"{tax.Replace("GST ", "GST@")} - Sales A/c", "Duties & Taxes", false, "Auto generated Tax account.");
    private static FaAccount PurchaseTax(string tax) => new($"{tax} - Purchase A/c", "Duties & Taxes", false, "Auto generated purchase Tax account.");

    private static FaAccount CustomerAccount(Customer? customer, string name) =>
        new(customer?.LedgerAccount ?? $"{(name.Length > 0 ? name : "Cash Customer")} A/c", "Sundry Debtors", false, "Auto generated customer account.");

    private static FaAccount SupplierAccount(Supplier? supplier) =>
        new(supplier is null ? "Cash Supplier A/c" : $"{supplier.Name}[S-{supplier.Code}] A/c", "Sundry Creditors", false, "Auto generated supplier account.");

    private static FaAccount EmployeeAccount(Employee e) =>
        new($"{$"{e.FirstName} {e.LastName}".Trim()}[E-{e.Code}] A/c", "Current Liabilities", false, "Auto generated employee account.");

    private static FaAccount BankAccount(SetUpRecord account)
    {
        var (number, bank) = (account.Text("BankAccountNumber"), account.Text("BankName"));
        return new($"{number} (B-{(account.Text("SearchCode") is { Length: > 0 } code ? code : bank)}) A/c", "Bank Accounts", false,
            $"financial account for account number {number} at {bank}");
    }

    /// <summary>The shop's bank account that a typed bank name means, or an account of its own when none matches.</summary>
    private FaAccount BankAccountOf(string text, string shop)
    {
        var accounts = Table("bank_accounts").Where(a => a.Text("BankAccountNumber").Length > 0).ToList();
        var match = accounts.FirstOrDefault(a => text.Contains(a.Text("BankAccountNumber"), StringComparison.OrdinalIgnoreCase))
            ?? accounts.FirstOrDefault(a => a.Text("BankName").Length > 0 && text.Contains(a.Text("BankName"), StringComparison.OrdinalIgnoreCase));
        return match is not null ? BankAccount(match) : ShopAccount("Bank Transfer A/c", "Bank Accounts", shop);
    }

    /// <summary>
    /// Where a customer's tender is debited. A cheque and the customer's advance stay on the customer's account: the
    /// original debits the customer for a cheque sale, until the cheque is cleared.
    /// </summary>
    private FaAccount TenderAccount(InvoicePayment tender, FaAccount customer, string shop) => tender.Mode switch
    {
        "Cash" => PettyCash(shop),
        AdvanceBookingMode => ShopAccount("Advance Booking A/c", "Current Liabilities", shop),
        "Cheque" or "Advance Amount" => customer,
        "Card" => TerminalAccount(tender.Terminal) ?? ShopAccount("Credit Card A/c", "Bank Accounts", shop),
        "Food Coupon" => ShopAccount("Food Coupon A/c", "Current Liabilities", shop),
        "Gift Card" => GiftCard(shop),
        "Store Credit" => StoreCredit(shop),
        "Discount" => Discount(shop),
        FinanceAgencyMode => AgencyAccount(tender.FinanceAgency),
        "Bank Transfer" => BankAccountOf(tender.BankName, shop),
        _ => ShopAccount($"{tender.Mode} A/c", "Bank Accounts", shop),
    };

    /// <summary>The accounts every shop has before its first document, and those of the banks and employees.</summary>
    private IEnumerable<FaAccount> StandardAccounts()
    {
        yield return SalesAccount();
        yield return SalesAccount("fa.sales_return");
        yield return PurchaseAccount();
        yield return PurchaseAccount("fa.purchase_return");
        foreach (var shop in Locations.Select(l => l.ShopName))
        {
            yield return PettyCash(shop);
            yield return ShopAccount("Petty Cash Adjustment A/c", "Cash-in-hand", shop);
            yield return ShopAccount("Credit Card A/c", "Bank Accounts", shop);
            yield return ShopAccount("Advance Booking A/c", "Current Liabilities", shop);
            yield return ShopAccount("Exchange A/c", "Current Liabilities", shop);
            yield return ShopAccount("Food Coupon A/c", "Current Liabilities", shop);
            yield return GiftCard(shop);
            yield return ShopAccount("Gift Card SurCharge A/c", "Current Liabilities", shop);
            yield return StoreCredit(shop);
            yield return Discount(shop);
            yield return ShopAccount("CcCommissionExpense", "Direct Expenses", shop, profitAndLoss: true);
            yield return ShopAccount("FcCommissionExpense", "Direct Expenses", shop, profitAndLoss: true);
            yield return ShopAccount("CcCommissionCollection", "Indirect Incomes", shop, profitAndLoss: true);
            yield return ShopAccount("FcCommissionCollection", "Indirect Incomes", shop, profitAndLoss: true);
        }
        foreach (var account in Table("bank_accounts").Where(a => a.Text("BankAccountNumber").Length > 0)) yield return BankAccount(account);
        foreach (var employee in Employees) yield return EmployeeAccount(employee);
    }

    // ================= Lines of each document =================

    /// <summary>Collects the lines of one document. A line of 0 is left out; a negative one goes to the other side.</summary>
    private sealed class EntryList(string document, string shop, DateTime date)
    {
        public string Document { get; } = document;
        public List<FaPosting> Lines { get; } = [];
        public Dictionary<string, FaAccount> Accounts { get; } = new(StringComparer.OrdinalIgnoreCase);

        public void Credit(FaAccount account, decimal amount, string type, string narration, string register = "") =>
            Add(account, amount, type, narration, register, null, null);

        public void Debit(FaAccount account, decimal amount, string type, string narration, string register = "",
            InvoicePayment? tender = null, DateTime? at = null) => Add(account, -amount, type, narration, register, tender, at);

        private void Add(FaAccount account, decimal credit, string type, string narration, string register, InvoicePayment? tender, DateTime? at)
        {
            if (credit == 0) return;
            Accounts[account.Name] = account;
            Lines.Add(new FaPosting(shop, type, account.Name, at ?? date, Math.Max(0, credit), Math.Max(0, -credit), narration, Document)
            {
                CashRegister = type == "Cash" ? register : "",
                ChequeNumber = tender?.ChequeNumber ?? "",
                ChequeDate = tender?.Mode == "Cheque" ? tender.Date.ToString("dd/MM/yyyy") : "",
                BankName = tender?.BankName ?? "",
            });
        }
    }

    /// <summary>Tax of the lines by tax name, sharing out <paramref name="total"/>; the last one takes the rounding.</summary>
    private static List<(string Tax, decimal Amount)> SharedTax(IEnumerable<(string Tax, decimal Amount)> parts, decimal total)
    {
        var taxes = parts.GroupBy(p => p.Tax).Select(g => (Tax: g.Key, Amount: g.Sum(p => p.Amount))).Where(t => t.Amount != 0).ToList();
        var sum = taxes.Sum(t => t.Amount);
        var left = total;
        for (var i = 0; i < taxes.Count; i++)
        {
            var amount = i == taxes.Count - 1 ? left : Math.Round(taxes[i].Amount * total / sum, 2);
            left -= amount;
            taxes[i] = (taxes[i].Tax, amount);
        }
        return taxes;
    }

    private static List<(string Tax, decimal Amount)> SalesTaxes(IEnumerable<InvoiceLine> lines, decimal total) =>
        SharedTax(lines.SelectMany(l => l.TaxBreakdown()).Select(t => (t.TaxName, t.TaxAmount)), total);

    private static IEnumerable<(string Tax, decimal Amount)> PurchaseTaxParts(GrnLine line)
    {
        if (TaxCatalog.Find(line.TaxName) is not { IsStructure: true, Parts.Count: > 0 } tax) return [(line.TaxName, line.TotalTax)];
        var percents = tax.Parts.Select(p => TaxCatalog.Find(p)?.Percent ?? 0).ToList();
        var sum = percents.Sum();
        return tax.Parts.Select((part, i) => (part, sum == 0 ? line.TotalTax / tax.Parts.Count : line.TotalTax * percents[i] / sum));
    }

    private string ShopOf(string businessLocation, string register) => businessLocation.Length > 0 ? businessLocation : LocationOfRegister(register);

    /// <summary>
    /// Sale: Sales A/c is credited before discount and tax, each tax its own account; the tenders (or the customer, for
    /// what is not paid yet) and the discount are debited. A withdrawn (canceled or deleted) invoice keeps only the money
    /// that did not go back the way it came: change left as advance, and a cash receipt paid back out of the drawer.
    /// </summary>
    private EntryList EntriesOf(SavedInvoice invoice, bool withdrawn)
    {
        var shop = ShopOf(invoice.BusinessLocation, invoice.CashRegister);
        var list = new EntryList(invoice.Number, shop, invoice.SavedAt);
        var customer = CustomerAccount(invoice.CustomerInfo, invoice.Customer);
        var (type, register) = (invoice.PaymentMode, invoice.CashRegister);
        var credited = $"Credited based on the Invoice Reference Number.{invoice.Number}";
        var debited = $"Debited based on the Invoice Reference Number.{invoice.Number}";
        // Money received by a receipt posts with the receipt.
        var own = invoice.Payments.Where(p => p.ReceiptNumber.Length == 0).ToLookup(p => p.Narration == PendingAmountReceived);
        var atCounter = own[false].ToList();
        // Change that the customer left with the shop: the cash is in the drawer and the shop owes it to the customer.
        var keptAsAdvance = invoice.TenderedAmount - invoice.ChangeDue - atCounter.Where(p => p.Mode != "Discount").Sum(p => p.Amount);
        if (keptAsAdvance > 0 && invoice.CustomerInfo is not null)
        {
            list.Debit(PettyCash(shop), keptAsAdvance, "Cash", debited, register);
            list.Credit(customer, keptAsAdvance, "Cash", credited, register);
        }
        if (withdrawn)
        {
            var paidBack = invoice.Payments.Where(p => p.ReceiptNumber.Length > 0 && p.InRegister).Sum(p => p.Amount);
            var at = invoice.CanceledAt ?? DateTime.Now;
            list.Debit(customer, paidBack, "Cash", debited, register, at: at);
            list.Debit(PettyCash(shop), -paidBack, "Cash", credited, register, at: at);
            return list;
        }

        list.Credit(SalesAccount(), invoice.Total - invoice.RoundOff - invoice.TaxTotal + invoice.DiscountTotal, type, credited, register);
        foreach (var (tax, amount) in SalesTaxes(invoice.Lines, invoice.TaxTotal)) list.Credit(SalesTax(tax), amount, type, credited);
        list.Credit(RoundOff(shop), invoice.RoundOff, type, credited);
        list.Debit(Discount(shop), invoice.DiscountTotal, type, debited);

        foreach (var tender in atCounter)
        {
            list.Debit(TenderAccount(tender, customer, shop), tender.Amount, tender.Mode, debited + CardOrCheque(tender), register, tender);
            PostCommission(list, tender, TenderAccount(tender, customer, shop), shop, invoice.Number);
        }
        list.Debit(customer, invoice.Total - atCounter.Sum(p => p.Amount), "Credit", debited);
        foreach (var later in own[true])
        {
            list.Debit(PettyCash(shop), later.Amount, "Cash", debited, register, at: later.Date);
            list.Debit(customer, -later.Amount, "Cash", credited, register, at: later.Date);
        }
        return list;
    }

    /// <summary>
    /// Card and food coupon commission (live original, Q24): the company keeps it, so it is an expense taken out of the
    /// tender's account. When the customer paid it on top, it also comes into that account as income. <paramref name="sign"/>
    /// -1 reverses it.
    /// </summary>
    private static void PostCommission(EntryList list, InvoicePayment tender, FaAccount account, string shop, string number, int sign = 1, DateTime? at = null)
    {
        if (tender.CommissionAmount <= 0 || tender.Mode is not ("Card" or "Food Coupon")) return;
        var (amount, code) = (sign * tender.CommissionAmount, tender.Mode == "Card" ? "Cc" : "Fc");
        var note = $"{tender.Mode} commission on the Invoice Reference Number.{number}";
        list.Debit(ShopAccount($"{code}CommissionExpense", "Direct Expenses", shop, profitAndLoss: true), amount, tender.Mode, "Debited " + note, at: at);
        list.Debit(account, -amount, tender.Mode, "Credited " + note, at: at);
        if (!tender.CommissionCollected) return;
        list.Debit(account, amount, tender.Mode, "Debited " + note, at: at);
        list.Debit(ShopAccount($"{code}CommissionCollection", "Indirect Incomes", shop, profitAndLoss: true), -amount, tender.Mode, "Credited " + note, at: at);
    }

    private static string CardOrCheque(InvoicePayment tender) => tender.Mode switch
    {
        "Card" => $"  CardHolderName: {tender.CardHolderName}  BankName: {tender.BankName}  ApprovalNumber: {tender.ApprovalNumber}",
        "Cheque" => $"  ChequeNumber: {tender.ChequeNumber}  ChequeDate: {tender.Date:yyyy-MM-dd HH:mm:ss}  BankName: {tender.BankName}",
        _ => "",
    };

    /// <summary>Sales return: the sale's lines the other way round, and the refund credited where the money went.</summary>
    private EntryList EntriesOf(SalesReturnRecord record)
    {
        var shop = ShopOf(record.BusinessLocation, record.CashRegister);
        var list = new EntryList(record.Number, shop, record.Date);
        var (refund, type) = record.RefundMode switch
        {
            "Issue StoreCredit" => (StoreCredit(shop), "Store Credit"),
            "Issue GiftCard" => (GiftCard(shop), "Gift Card"),
            "Save Advance Amount" => (CustomerAccount(record.CustomerInfo, record.Customer), "Advance"),
            "Issue Cheque" => (BankAccountOf(record.BankAccountNumber, shop), "Cheque"),
            "Bank Transfer" => (BankAccountOf(record.BankAccountNumber, shop), "Bank Transfer"),
            _ => (PettyCash(shop), "Cash"),
        };
        var credited = $"Credited based on the Sales Return No.{record.Number}";
        var debited = $"Debited based on the Sales Return No.{record.Number}";
        var lines = record.Items.Select(i => i.Line).ToList();
        var (tax, discount) = (lines.Sum(l => l.TaxAmount), lines.Sum(l => l.Discount));
        list.Debit(SalesAccount("fa.sales_return"), record.TotalAmount - tax + discount + record.ChargesTotal, type, debited, record.CashRegister);
        foreach (var (name, amount) in SalesTaxes(lines, tax)) list.Debit(SalesTax(name), amount, type, debited);
        list.Debit(RoundOff(shop), record.RoundOff, type, debited);
        list.Credit(Discount(shop), discount, type, credited);
        list.Credit(CustomerAccount(record.CustomerInfo, record.Customer), record.PendingAdjusted, type, credited);
        var cheque = record.ChequeNumber.Length > 0 ? $"  ChequeNumber: {record.ChequeNumber}  ChequeDate: {record.ChequeDate:yyyy-MM-dd}" : "";
        list.Credit(refund, record.ReturnAmount - record.PendingAdjusted, type, credited + cheque, record.CashRegister);
        return list;
    }

    /// <summary>
    /// GRN: Purchase A/c and the purchase taxes are debited, the supplier credited. The cash paid with it posts with its
    /// own supplier payment. A held or draft GRN has no lines.
    /// </summary>
    private EntryList EntriesOf(Grn grn)
    {
        var shop = ShopOf(grn.BusinessLocation, grn.CashRegister);
        var list = new EntryList(grn.Number, shop, grn.Date);
        if (grn.Status != GrnStatus.Saved) return list;
        var type = grn.IsPaymentByCash ? "Cash" : "Purchase";
        var invoice = grn.SupplierInvoiceNumber.Length > 0 ? $" against Supplier Invoice Number:{grn.SupplierInvoiceNumber}" : "";
        list.Debit(PurchaseAccount(), grn.TotalAmount - grn.RoundOff - grn.TotalTax, type, $"Debited based on Received Item Entry No.{grn.Number}{invoice}");
        foreach (var (tax, amount) in SharedTax(grn.Lines.SelectMany(PurchaseTaxParts), grn.TotalTax))
            list.Debit(PurchaseTax(tax), amount, "Purchase", $"Debited based on Received Item Entry No.{grn.Number}");
        list.Debit(RoundOff(shop), grn.RoundOff, type, $"Debited based on Received Item Entry No.{grn.Number}");
        list.Debit(PurchaseFreight(), grn.SupplierCharges, "FreightCharges", $"Debited based on freight charges for GRN No.{grn.Number}{invoice}");
        list.Credit(SupplierAccount(grn.Supplier), grn.SupplierCharges, "FreightCharges", $"Credited based on freight charges for GRN No.{grn.Number}{invoice}");
        // Without a supplier no supplier payment exists, so the cash is credited here.
        if (grn.Supplier is null && grn.PaidAmount > 0)
            list.Credit(PettyCash(shop), grn.PaidAmount, "Cash", $"Paid in cash for Received Item Entry No.{grn.Number}{invoice}", grn.CashRegister);
        list.Credit(PurchaseDiscount(shop), grn.PaymentDiscount, "Discount", $"Credited based on Received Item Entry No.{grn.Number}{invoice}");
        list.Credit(SupplierAccount(grn.Supplier), grn.TotalAmount - grn.PaymentDiscount - (grn.Supplier is null ? grn.PaidAmount : 0), type,
            $"Credited based on Received Item Entry No.{grn.Number}{invoice}");
        return list;
    }

    /// <summary>
    /// Purchase return (live original, a return of a cash GRN saved on 25 Dec 2026): the supplier is debited, the account of Settings > FA Setting >
    /// Purchase Return and the purchase taxes are credited. No line names a register: no money
    /// comes back to the drawer, not even for a cash GRN. A draft has no lines.
    /// </summary>
    private EntryList EntriesOf(PurchaseReturn entry)
    {
        var shop = ShopOf(entry.BusinessLocation, entry.CashRegister);
        var list = new EntryList(entry.Number, shop, entry.Date);
        if (entry.Status != PurchaseReturnStatus.Saved) return list;
        const string type = "Purchase Return";
        var credited = $"Credited based on purchase return '{entry.Number}'";
        var rounded = entry.GrnRoundOff + entry.RoundOff + entry.Adjustment;
        list.Credit(PurchaseAccount("fa.purchase_return"), entry.TotalAmount - rounded - entry.TotalTax, type, credited);
        foreach (var (tax, amount) in SharedTax(entry.Lines.SelectMany(l => PurchaseTaxParts(l.Item)), entry.TotalTax))
            list.Credit(PurchaseTax(tax), amount, type, $"Credited based on Purchase Return No.{entry.Number}");
        list.Credit(RoundOff(shop), rounded, type, credited);
        list.Debit(SupplierAccount(entry.Supplier), entry.TotalAmount, type, $"Debited based on purchase return '{entry.Number}'");
        return list;
    }

    /// <summary>Supplier payment: the supplier is debited with the money that was paid. Advance used moves no money.</summary>
    private EntryList EntriesOf(SupplierPayment payment)
    {
        var shop = ShopOf(payment.BusinessLocation, payment.CashRegister);
        var list = new EntryList(payment.Number, shop, payment.Date);
        var narration = payment.Allocations.Count == 0 ? payment.Narration
            : $"Paid {(payment.Mode == "Cash" ? "in cash" : $"by {payment.Mode}")} for " + string.Join(", ", payment.Allocations.Select(a =>
                $"Received Item Entry No.{a.GrnNumber}" + (Grns.FirstOrDefault(g => g.Number == a.GrnNumber) is { SupplierInvoiceNumber.Length: > 0 } g
                    ? $" against Supplier Invoice Number:{g.SupplierInvoiceNumber}" : "")));
        list.Debit(SupplierAccount(payment.Supplier), payment.MoneyPaid, payment.Mode, narration, payment.CashRegister);
        list.Credit(payment.Mode == "Cash" ? PettyCash(shop) : BankAccountOf(payment.BankName, shop), payment.MoneyPaid, payment.Mode, narration,
            payment.CashRegister);
        return list;
    }

    /// <summary>Receive Payment: the tenders are debited and the customer credited. A canceled receipt has no lines.</summary>
    private EntryList EntriesOf(CustomerReceipt receipt)
    {
        var shop = receipt.LocationName;
        var list = new EntryList(receipt.Number, shop, receipt.Date);
        if (receipt.CanceledAt is not null) return list;
        var customer = CustomerAccount(receipt.Customer, "");
        var reference = $" based on the payment received with Received Payment No. {receipt.Number}" +
            (receipt.InvoiceNumbers.Length > 0 ? $" for the Invoice Reference No.{receipt.InvoiceNumbers}" : "");
        // A cheque or the customer's own advance would debit and credit the same account.
        foreach (var tender in receipt.Tenders.Where(t => t.Mode is not ("Cheque" or "Advance Amount")))
        {
            list.Debit(TenderAccount(tender, customer, shop), tender.Amount, tender.Mode, $"Debited{reference}{CardOrCheque(tender)}", receipt.RegisterName, tender);
            list.Credit(customer, tender.Amount, tender.Mode, $"Credited{reference}", receipt.RegisterName);
        }
        if (!receipt.ReturnableAsAdvance && receipt.Returnable > 0)
        {
            list.Credit(PettyCash(shop), receipt.Returnable, "Cash", $"Credited{reference}", receipt.RegisterName);
            list.Debit(customer, receipt.Returnable, "Cash", $"Debited{reference}", receipt.RegisterName);
        }
        return list;
    }

    /// <summary>
    /// Cash transfer: nothing between two registers of one shop, as in the original (live 26 Dec 2026, log E-112), because
    /// the money stays in the shop's Petty Cash. Between two shops it goes from the one Petty Cash to the other.
    /// </summary>
    private EntryList EntriesOf(CashTransferRecord transfer)
    {
        var from = LocationOfRegister(transfer.FromRegister);
        var list = new EntryList(transfer.Number, from, transfer.Date);
        if (transfer.ToBankAccount.Length > 0)
        {
            var bank = BankAccountOf(transfer.ToBankAccount, from);
            var note = $"on cash transfer {transfer.Number}";
            list.Credit(PettyCash(from), transfer.Amount, "Cash", $"Credited {note}", transfer.FromRegister);
            list.Debit(bank, transfer.Amount, "Cash", $"Debited {note}");
            list.Credit(ShopAccount("Credit Card A/c", "Bank Accounts", from), transfer.CardAmount, "Card", $"Credited {note}", transfer.FromRegister);
            list.Debit(bank, transfer.CardAmount, "Card", $"Debited {note}");
            return list;
        }
        var to = LocationOfRegister(transfer.ToRegister);
        if (from.Equals(to, StringComparison.OrdinalIgnoreCase)) return list;
        list.Credit(PettyCash(from), transfer.Amount, "Cash", $"Credited on cash transfer {transfer.Number}", transfer.FromRegister);
        list.Debit(PettyCash(to), transfer.Amount, "Cash", $"Debited on cash transfer {transfer.Number}", transfer.ToRegister);
        return list;
    }

    /// <summary>A customer's cheque that the bank cleared: the bank is debited and the customer no longer owes it.</summary>
    private EntryList EntriesOf(ChequeRecord cheque)
    {
        var list = new EntryList($"{cheque.InvoiceNumber}/{cheque.ChequeNumber}", cheque.BusinessLocation, cheque.LastUpdatedDate);
        if (cheque.ChequeStatus != "Cleared") return list;
        var invoice = FindInvoice(cheque.InvoiceNumber);
        var note = $"based on the cleared cheque for the Invoice Reference No.{cheque.InvoiceNumber}  ChequeNumber: {cheque.ChequeNumber}";
        list.Debit(BankAccountOf(cheque.DepositedBankName, cheque.BusinessLocation), cheque.ChequeAmount, "Cheque", $"Debited {note}");
        list.Credit(CustomerAccount(invoice?.CustomerInfo, invoice?.Customer ?? cheque.CustomerName), cheque.ChequeAmount, "Cheque", $"Credited {note}");
        return list;
    }

    // ================= Posting =================

    /// <summary>Posts the lines of a document in place of those it had. Call it inside the document's <see cref="Post{T}"/>.</summary>
    private void PostAccounts(EntryList entries)
    {
        if (_seeding) return; // the sample documents are posted together at the end of the seed
        _accountEntries.TryGetValue(entries.Document, out var before);
        if (before is null ? entries.Lines.Count == 0 : before.SequenceEqual(entries.Lines)) return;
        if (_posting)
            _undoSteps.Add(() =>
            {
                if (before is null) _accountEntries.Remove(entries.Document);
                else _accountEntries[entries.Document] = before;
            });
        if (entries.Lines.Count == 0) _accountEntries.Remove(entries.Document);
        else _accountEntries[entries.Document] = [.. entries.Lines];
        PersistAccounts(db =>
        {
            db.Accounts.ReplaceDocumentAsync(entries.Document, entries.Lines).GetAwaiter().GetResult();
            foreach (var account in entries.Accounts.Values)
                if (AddAccount(account) is { } row)
                    db.SetupMisc.AppendRowAsync("financial_accounts", row).GetAwaiter().GetResult();
        }, () => { foreach (var account in entries.Accounts.Values) AddAccount(account); });
    }

    /// <summary>Takes the lines of a deleted document off again.</summary>
    private void RemoveAccounts(string document) => PostAccounts(new EntryList(document, "", default));

    /// <summary>Adds an account to Set-Up > Financial Accounts, or returns null when it is there already.</summary>
    private SetUpRecord? AddAccount(FaAccount account)
    {
        var table = Table("financial_accounts");
        if (table.Any(a => a.Text("AccountName").Equals(account.Name, StringComparison.OrdinalIgnoreCase))) return null;
        var row = AddRow("financial_accounts", ("AccountName", account.Name), ("SearchCode", ""), ("AccountGroup", account.Group),
            ("AccountType", account.IsProfitAndLoss ? "Profit And Loss" : "Balance Sheet"), ("Description", account.Description), ("IsAutoGenerated", true));
        if (_posting) _undoSteps.Add(() => table.Remove(row));
        return row;
    }

    private void PersistAccounts(Action<DatabaseSession> save, Action? withoutDatabase = null)
    {
        if (_seeding || DatabaseSession.Current is not { } session) { withoutDatabase?.Invoke(); return; }
        try { save(session); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the account entries to the database.\n" + ex.Message, ex); }
    }

    /// <summary>
    /// Takes over the lines read from the database. A document saved before SmartPOS stored them is posted now, once.
    /// </summary>
    public void LoadAccountEntries(IEnumerable<FaPosting> stored)
    {
        _accountEntries.Clear();
        foreach (var document in stored.GroupBy(e => e.DocumentNumber, StringComparer.OrdinalIgnoreCase))
            _accountEntries[document.Key] = [.. document];

        var missing = Invoices.Select(i => EntriesOf(i, i.IsCanceled)).Concat(Returns.Select(EntriesOf)).Concat(Grns.Select(EntriesOf))
            .Concat(PurchaseReturns.Select(EntriesOf)).Concat(SupplierPayments.Select(EntriesOf)).Concat(Receipts.Select(EntriesOf)).Concat(CashTransfers.Select(EntriesOf))
            .Concat(Cheques.Select(EntriesOf)).Where(d => d.Lines.Count > 0 && !_accountEntries.ContainsKey(d.Document)).ToList();
        foreach (var document in missing) _accountEntries[document.Document] = [.. document.Lines];

        var accounts = Table("financial_accounts");
        var used = FaPostings().Select(p => p.AccountName).Concat(Settings.Snapshot().Where(s => s.Key.StartsWith("fa.")).Select(s => s.Value))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var changed = accounts.RemoveAll(a => a.Flag("IsAutoGenerated") && ReplacedAccounts.Contains(a.Text("AccountName")) && !used.Contains(a.Text("AccountName")));
        foreach (var account in StandardAccounts().Concat(missing.SelectMany(d => d.Accounts.Values)))
            if (AddAccount(account) is not null) changed++;
        foreach (var account in accounts.Where(a => a.Text("AccountGroup").Length == 0))
        {
            if (account.Text("AccountName") == SalesAccount().Name) account["AccountGroup"] = "Sales Accounts";
            else if (account.Text("AccountName") == PurchaseAccount().Name) account["AccountGroup"] = "Purchase Accounts";
            else continue;
            changed++;
        }
        if (missing.Count == 0 && changed == 0) return;
        PersistAccounts(db =>
        {
            using var transaction = UnitOfWork.BeginShared(db.Factory);
            db.Accounts.AddAsync(missing.SelectMany(d => d.Lines).ToList()).GetAwaiter().GetResult();
            if (changed > 0) PersistTables("financial_accounts");
            transaction.Commit();
        });
    }

    /// <summary>
    /// Accounts that builds before E-108 showed for documents. The accounts above took their place, so they go away
    /// unless a journal entry or a setting uses them.
    /// </summary>
    private static readonly HashSet<string> ReplacedAccounts = new(StringComparer.OrdinalIgnoreCase)
    {
        "Petty Cash", "Cheques In Hand", "Credit Card Receivable", "Food Coupon Receivable", "Customer Advance", "Gift Card Liability",
        "CGST Input", "SGST Input", "CGST Output", "SGST Output", "Discount Allowed", "Round Off",
    };

    /// <summary>Deposit, clear, bounce or return a customer's cheque; clearing it posts the bank and the customer.</summary>
    public void SetChequeStatus(ChequeRecord cheque, string status, string depositedBankName)
    {
        var before = (cheque.ChequeStatus, cheque.DepositedBankName, cheque.LastUpdatedDate, cheque.Note);
        try
        {
            Post("Could not change the cheque.", () =>
            {
                cheque.ChequeStatus = status;
                cheque.DepositedBankName = depositedBankName;
                cheque.LastUpdatedDate = DateTime.Now;
                cheque.Note += $"\n- {status} on {DateTime.Now:dd/MM/yyyy hh:mm tt}";
                PostAccounts(EntriesOf(cheque));
                PersistSetupMisc();
            });
        }
        catch
        {
            (cheque.ChequeStatus, cheque.DepositedBankName, cheque.LastUpdatedDate, cheque.Note) = before;
            throw;
        }
    }

    /// <summary>A customer, supplier or shop with a new name keeps one account: the lines and the account take the name.</summary>
    private void RenameAccount(string code, string newName)
    {
        if (_seeding) return;
        var suffix = $"[{code}] A/c";
        var row = Table("financial_accounts").FirstOrDefault(a => a.Text("AccountName").EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
        if (row is not null && row.Text("AccountName") != newName) RenameAccount(row, newName);
    }

    private void RenameAccount(SetUpRecord row, string newName)
    {
        MoveEntries(row.Text("AccountName"), newName);
        ChangeRow(row, "AccountName", newName);
        PersistTables("financial_accounts", "fa_manual");
    }

    /// <summary>Two suppliers become one: the account of the first gives its lines to the account of the second and goes away.</summary>
    private void MergeSupplierAccounts(Supplier from, Supplier into)
    {
        var accounts = Table("financial_accounts");
        SetUpRecord? AccountOf(Supplier s) => accounts.FirstOrDefault(a => a.Text("AccountName").EndsWith($"[S-{s.Code}] A/c", StringComparison.OrdinalIgnoreCase));
        if (AccountOf(from) is not { } row) return;
        if (AccountOf(into) is not { } target)
        {
            RenameAccount(row, SupplierAccount(into).Name);
            return;
        }
        MoveEntries(row.Text("AccountName"), target.Text("AccountName"));
        var index = accounts.IndexOf(row);
        accounts.RemoveAt(index);
        if (_posting) _undoSteps.Add(() => accounts.Insert(index, row));
        PersistTables("financial_accounts", "fa_manual");
    }

    /// <summary>Gives the lines of one account, those of journal entries too, to another account name.</summary>
    private void MoveEntries(string oldName, string newName)
    {
        PersistAccounts(db => db.Accounts.RenameAccountAsync(oldName, newName).GetAwaiter().GetResult());
        ChangeEntries(e => e.AccountName == oldName ? e with { AccountName = newName } : e);
        foreach (var line in Table("fa_manual").Where(l => l.Text("AccountName") == oldName)) ChangeRow(line, "AccountName", newName);
    }

    private void ChangeRow(SetUpRecord row, string key, object? value)
    {
        var before = row[key];
        if (_posting) _undoSteps.Add(() => row[key] = before);
        row[key] = value;
    }

    public void RenameShopAccounts(string oldShop, string newShop)
    {
        foreach (var row in Table("financial_accounts").Where(a => a.Text("AccountName").EndsWith($"({oldShop})", StringComparison.OrdinalIgnoreCase)).ToList())
            RenameAccount(row, row.Text("AccountName")[..^(oldShop.Length + 2)] + $"({newShop})");
        PersistAccounts(db => db.Accounts.RenameLocationAsync(oldShop, newShop).GetAwaiter().GetResult());
        ChangeEntries(e => e.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase) ? e with { BusinessLocation = newShop } : e);
    }

    private void ChangeEntries(Func<FaPosting, FaPosting> change)
    {
        if (_posting)
        {
            var before = _accountEntries.ToList();
            _undoSteps.Add(() => { foreach (var (document, lines) in before) _accountEntries[document] = lines; });
        }
        foreach (var document in _accountEntries.Keys.ToList())
            _accountEntries[document] = [.. _accountEntries[document].Select(change)];
    }
}
