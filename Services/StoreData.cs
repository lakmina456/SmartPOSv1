using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>The coupon applied to a bill and the discount it gave.</summary>
public sealed record CouponUse(string Number, decimal Discount);

/// <summary>
/// In-memory business locations, cash registers, saved invoices and document counters for this session.
/// Masters and sales documents sync to SQL when DatabaseSession is attached (Phase 3).
/// </summary>
public sealed partial class StoreData
{
    private int _nextTransferNo = 1;
    private int _nextReturnNo = 1;
    private int _nextReceiptNo = 1;

    public StoreData(ProductCatalog catalog)
    {
        _catalog = catalog;
        var main = new BusinessLocation
        {
            ShopName = "SmartPOS Demo Store",
            DocumentPrefix = "SP",
            TinNo = "134567890",
            CompanyName = "SmartPOS Demo (Pvt) Ltd",
            Address1 = "No. 12, Market Street",
            Address2 = "City Centre",
            City = "Colombo 03",
            Phone = "+94 11 234 5678",
        };
        var kandy = new BusinessLocation
        {
            ShopName = "SmartPOS Demo Store - Kandy",
            DocumentPrefix = "SK",
            TinNo = "134567891",
            CompanyName = "SmartPOS Demo (Pvt) Ltd",
            Address1 = "No. 48, Peradeniya Road",
            City = "Kandy",
            Phone = "+94 81 222 4455",
        };
        main.Registers.Add(new CashRegisterInfo { Name = "01 - Manager's Drawer", Location = main, Cash = 5000m });
        main.Registers.Add(new CashRegisterInfo { Name = "02 - Counter One", Location = main, Cash = 2500m });
        main.Registers.Add(new CashRegisterInfo { Name = "03 - Counter Two", Location = main, Cash = 2500m });
        kandy.Registers.Add(new CashRegisterInfo { Name = "01 - Front Counter", Location = kandy, Cash = 3000m });
        Locations = [main, kandy];
        main.Registers[0].Prefix = "MD";
        main.Registers[0].Login = "Admin";
        main.Registers[1].Prefix = "CR1";
        main.Registers[1].Login = "kasun";
        main.Registers[2].Prefix = "CR2";
        kandy.Registers[0].Prefix = "KF";
        SeedWarehouses();

        CustomerGroups =
        [
            new CustomerGroup("Retail", "Walk-in and regular customers (catalog prices)", 0m),
            new CustomerGroup("Wholesale", "Trade customers: price list 8.5% below catalog", 8.5m),
        ];
        Customers =
        [
            new Customer { Code = "C00001", Name = "Nimal Perera", Mobile = "0771234567", Email = "nimal.perera@example.com", SearchCode = "NIMAL",
                IsLoyaltyEnrolled = true, LoyaltyNumber = "LY000001", EnrollmentDate = DateTime.Today.AddDays(-400), City = "Colombo 05" },
            new Customer { Code = "C00002", Name = "Kumari Silva", Mobile = "0712345678", Email = "kumari.silva@example.com", SearchCode = "KUMARI", CreditLimit = 5000m,
                IsLoyaltyEnrolled = true, LoyaltyNumber = "LY000002", EnrollmentDate = DateTime.Today.AddDays(-380), City = "Dehiwala", Telephone = "0112 734 567" },
            new Customer { Code = "C00003", Name = "Ruwan Fernando", Mobile = "0759876543", Email = "ruwan.f@example.com", SearchCode = "RUWAN" },
            new Customer { Code = "C00004", Name = "Dilani Jayasinghe", Mobile = "0778899001", Email = "dilani.j@example.com", SearchCode = "DILANI" },
            new Customer { Code = "C00005", Name = "Sunil Bandara", Mobile = "0763344556", Email = "sunil.bandara@example.com", SearchCode = "SUNIL" },
            new Customer { Code = "C00006", Name = "Chaminda Rathnayake", Mobile = "0770000002", Email = "chaminda.r@example.com", Group = "Wholesale", SearchCode = "CHAMI", CreditLimit = 25000m,
                IsLoyaltyEnrolled = true, LoyaltyNumber = "LY000003", EnrollmentDate = DateTime.Today.AddDays(-300), City = "Gampaha", Telephone = "0332 224 466" },
            new Customer { Code = "C00007", Name = "Priyanka Gunawardena", Mobile = "0719988776", Email = "priyanka.g@example.com", SearchCode = "PRIYA", IsActive = false },
        ];

        // Earlier sales, so the Sales Invoice Manager, ledgers and register totals start with realistic data.
        // Older bills do not touch today's drawer; today's three bills are the cash-up seed used before.
        var drawer = main.Registers[0];
        var today = DateTime.Today;
        AddSeedInvoice(catalog, drawer, today.AddDays(-207).AddHours(9).AddMinutes(42), "Cash", "C00001", 0,
            ("T00073", 5), ("T00075", 2), ("T00082", 2));
        AddSeedInvoice(catalog, drawer, today.AddDays(-207).AddHours(15).AddMinutes(6), "Card", "C00002", 0,
            ("T00076", 1), ("T00078", 3));
        AddSeedInvoice(catalog, drawer, today.AddDays(-180).AddHours(10).AddMinutes(20), "Cash", "C00005", 0,
            ("T00074", 3), ("T00079", 4), ("T00083", 1));
        AddSeedInvoice(catalog, drawer, today.AddDays(-180).AddHours(12).AddMinutes(45), "Cash", "C00003", 500m,
            ("T00077", 2), ("T00071", 1), ("T00080", 4));
        AddSeedInvoice(catalog, drawer, today.AddDays(-62).AddHours(16).AddMinutes(11), "Cash", "", 0,
            ("T00072", 2), ("T00081", 3));
        AddSeedInvoice(catalog, drawer, today.AddDays(-62).AddHours(18).AddMinutes(30), "Card", "C00004", 0,
            ("T00076", 2), ("T00073", 2), ("T00084", 1));
        AddSeedInvoice(catalog, drawer, today.AddDays(-3).AddHours(11).AddMinutes(2), "Cash", "C00001", 0,
            ("T00075", 1), ("T00082", 3), ("T00079", 2), ("T00072", 1));
        AddSeedInvoice(catalog, drawer, today.AddDays(-1).AddHours(17).AddMinutes(48), "Credit", "C00002", 0,
            ("T00077", 1), ("T00083", 2));
        Invoices[2].Cancel(Invoices[2].SavedAt.AddMinutes(14)); // a bill voided at the counter
        Invoices[6].SetDelivered(false);         // a home delivery still on its way
        AddSeedInvoice(catalog, drawer, today.AddHours(9).AddMinutes(12), "Cash", "", null, ("T00071", 1), ("T00080", 2));
        AddSeedInvoice(catalog, drawer, today.AddHours(10).AddMinutes(41), "Card", "", null, ("T00077", 1), ("T00076", 1));
        AddSeedInvoice(catalog, drawer, today.AddHours(11).AddMinutes(5), "Cash", "", null, ("T00073", 2), ("T00075", 1));
        drawer.ChequeCount = 1;
        drawer.ChequeAmount = 1175m;
        // Known approvals for Cash Transfer Find-slip QA (Wave B). Today's Card seed
        // already adds a generated slip, so Count==0 never ran — always ensure these keys.
        if (!drawer.CardSlips.Any(s => s.ApprovalNumber == "712345"))
            drawer.CardSlips.Add(new CardSlip("712345", today.AddHours(10).AddMinutes(41), 450.00m));
        if (!drawer.CardSlips.Any(s => s.ApprovalNumber == "798001"))
            drawer.CardSlips.Add(new CardSlip("798001", today.AddHours(11).AddMinutes(5), 275.50m));

        // Two earlier sales returns (Sales Return Manager). Neither touches today's drawer.
        AddSeedReturn(Invoices[3], today.AddDays(-178).AddHours(10).AddMinutes(15), "Issue StoreCredit", (0, 1m), (2, 2m));
        AddSeedReturn(Invoices[5], today.AddDays(-60).AddHours(13).AddMinutes(52), "Return Cash", (0, 1m));

        SeedPurchases(catalog);
        SeedEmployees();
        SeedStockLedger();
        SeedSetUpData();
        EnsurePrinterSettings();
        // Billing Estimates page (`EstimateManagerView`) reads `Estimates`, not the TablePage seed rows.
        SaveEstimate($"{drawer.Location.DocumentPrefix}-E{NextEstimateNumber:00000}",
            [new InvoiceLine(catalog.FindByCode("T00071")!, 2), new InvoiceLine(catalog.FindByCode("T00080")!, 1)],
            0, "C00002", drawer, today.AddDays(-4).AddHours(15), note: "Counter quotation");
        SaveEstimate($"{drawer.Location.DocumentPrefix}-E{NextEstimateNumber:00000}",
            [new InvoiceLine(catalog.FindByCode("T00077")!, 1), new InvoiceLine(catalog.FindByCode("T00076")!, 2)],
            0, "C00006", drawer, today.AddHours(9).AddMinutes(30), note: "");
        foreach (var c in Customers) c.SplitName();
        LoadAccountEntries([]);
        _seeding = false;
    }

    public List<BusinessLocation> Locations { get; }
    public List<SavedInvoice> Invoices { get; } = [];
    public List<SavedEstimate> Estimates { get; } = [];
    public List<HeldInvoice> HeldInvoices { get; } = [];
    public List<Customer> Customers { get; }
    public List<CustomerGroup> CustomerGroups { get; }

    /// <summary>Saved sales returns (Sales Return Manager).</summary>
    public List<SalesReturnRecord> Returns { get; } = [];

    public CustomerGroup GroupOf(Customer? customer) =>
        CustomerGroups.FirstOrDefault(g => g.Name == customer?.Group) ?? CustomerGroups[0];

    /// <summary>Next invoice serial. A counter, not the list size, so a deleted invoice leaves a gap in the series.</summary>
    public int NextInvoiceNumber { get; private set; } = 1;

    /// <summary>Next estimate serial (Set-Up &gt; Estimates / F11). Gaps stay after delete, same as invoices.</summary>
    public int NextEstimateNumber { get; private set; } = 1;

    /// <summary>Applies document counters loaded from the database (Phase 3 sales sync).</summary>
    public void SetDocumentSeries(int nextInvoice, int nextEstimate)
    {
        if (nextInvoice > 0) NextInvoiceNumber = nextInvoice;
        if (nextEstimate > 0) NextEstimateNumber = nextEstimate;
    }

    /// <summary>Next sales-return serial (Composite Sales Return). Gaps stay after delete.</summary>
    public int NextReturnNumber
    {
        get => _nextReturnNo;
        private set => _nextReturnNo = value;
    }

    /// <summary>Applies the return counter loaded from the database (Phase 3 returns sync).</summary>
    public void SetReturnSeries(int nextReturn)
    {
        if (nextReturn > 0) _nextReturnNo = nextReturn;
    }

    /// <summary>Next receive-payment serial (Receive Payment / manager).</summary>
    public int NextReceiptNumber => _nextReceiptNo;

    /// <summary>Applies the receive-payment counter loaded from the database (Phase 3 receive sync).</summary>
    public void SetReceiptSeries(int nextReceipt)
    {
        if (nextReceipt > 0) _nextReceiptNo = nextReceipt;
    }

    /// <summary>The next cash transfer number follows the transfers loaded from the database, so none is used twice.</summary>
    public void ContinueTransferNumbers() =>
        _nextTransferNo = CashTransfers
            .Select(t => int.TryParse(t.Number[(t.Number.LastIndexOf("-TD", StringComparison.Ordinal) + 3)..], out var n) ? n : 0)
            .DefaultIfEmpty(0).Max() + 1;

    public string TakeTransferNumber(BusinessLocation location) => $"{location.DocumentPrefix}-TD{_nextTransferNo++:00000}";
    public string PeekTransferNumber(BusinessLocation location) => $"{location.DocumentPrefix}-TD{_nextTransferNo:00000}";
    public string PeekReturnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SR{_nextReturnNo:00000}";
    public string TakeReceiptNumber(BusinessLocation location) => $"{location.DocumentPrefix}-RP{_nextReceiptNo++:00000}";
    public string PeekReceiptNumber(BusinessLocation location) => $"{location.DocumentPrefix}-RP{_nextReceiptNo:00000}";

    /// <summary>
    /// Saves an invoice paid from the Pay Now window. Each tender goes where it belongs (cash and food coupons into the
    /// drawer, card slips, cheques, the customer's store credit or advance). Approved Pending leaves the rest unpaid.
    /// The returnable balance (change) is given back from the cash, or kept as the customer's advance.
    /// The coupon that was applied to the bill counts as used in the same save.
    /// </summary>
    public SavedInvoice SavePaidInvoice(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, DateTime savedAt, string salesExecutive,
        IReadOnlyList<InvoicePayment> tenders, decimal returnable, bool returnableAsAdvance, string note, bool delivered,
        CouponUse? coupon = null, string holdNote = "", SalesCharges? charges = null) =>
        Post("Sales Invoice - Add", "Could not save the invoice.", () => SavePaidInvoiceCore(number, lines, invoiceDiscount, customer, register, savedAt,
            salesExecutive, tenders, returnable, returnableAsAdvance, note, delivered, coupon, holdNote, charges ?? SalesCharges.None));

    /// <summary>The percent of an executive by name, or 0.</summary>
    private decimal CommissionPercentOf(string name) =>
        Employees.FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.SalesCommissionPercent ?? 0;

    /// <summary>
    /// Commission of the invoice's executive and of each line's (guide D128). With "Apply Commission only for Items
    /// without Item Level Executive", lines without one take the invoice's executive and the invoice itself earns nothing.
    /// </summary>
    private void ApplyCommission(SavedInvoice invoice)
    {
        var itemsOnly = Settings.CommissionForItemsWithoutExecutiveOnly;
        if (itemsOnly)
            foreach (var line in invoice.Lines.Where(l => l.SalesExecutive.Length == 0))
                line.SalesExecutive = invoice.SalesExecutive;
        invoice.SalesCommission = itemsOnly ? 0 : CommissionOn(invoice);
        for (var i = 0; i < invoice.Lines.Count; i++)
        {
            var line = invoice.Lines[i];
            var percent = CommissionPercentOf(line.SalesExecutive);
            line.SalesCommission = percent > 0
                ? Math.Round(invoice.NetUnitPrice(i) * line.Quantity * percent / 100m, 2, MidpointRounding.AwayFromZero)
                : 0;
        }
    }

    /// <summary>
    /// The executive's "Sales Commission Percent" of the invoice total. Additional charges count only with Invoice Settings >
    /// "Calculate Sales Executive Commission on Grand Total with Additional Charges" (D442: 577.00 x 2% = 11.54).
    /// </summary>
    private decimal CommissionOn(SavedInvoice invoice)
    {
        var executive = Employees.FirstOrDefault(e => e.Name.Equals(invoice.SalesExecutive, StringComparison.OrdinalIgnoreCase));
        if (executive is not { SalesCommissionPercent: > 0 }) return 0;
        var amount = invoice.Total - (Settings.CommissionWithCharges ? 0 : invoice.Charges.Total);
        return Math.Round(amount * executive.SalesCommissionPercent / 100m, 2, MidpointRounding.AwayFromZero);
    }

    private SavedInvoice SavePaidInvoiceCore(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, DateTime savedAt, string salesExecutive,
        IReadOnlyList<InvoicePayment> tenders, decimal returnable, bool returnableAsAdvance, string note, bool delivered, CouponUse? coupon,
        string holdNote, SalesCharges charges)
    {
        var known = FindCustomer(customer);
        if (known is null && tenders.Any(t => t.Mode == FinanceAgencyMode))
            throw new InvalidOperationException("Please select a 'Customer'.");
        var modes = tenders.Select(t => t.Mode).Distinct().ToList();
        var mode = modes.Count switch { 0 => "Credit", 1 => modes[0], _ => "Multiple" };
        var invoice = new SavedInvoice(number, savedAt, lines, invoiceDiscount, known?.Name ?? customer.Trim(), register.Name, mode)
        {
            CustomerInfo = known,
            BusinessLocation = register.Location.ShopName,
            SalesExecutive = salesExecutive.Trim(),
            Note = note.Trim(),
            HoldNote = holdNote.Trim(),
        };
        invoice.ApplyCharges(charges);
        invoice.ApplyRoundOff(RoundOffFor(invoice.Total));
        ApplyCommission(invoice);
        AddSale(invoice, register.Location);
        MoveInvoiceStock(invoice, -1, "SALES", savedAt);
        // Gift cards pay in full (no change comes off them), so their balance goes down by the tender.
        foreach (var tender in tenders.Where(t => t.Mode == "Gift Card" && t.GiftCardNumber.Length > 0))
            UseGiftCard(tender.GiftCardNumber, tender.Amount, number, savedAt);

        // Change comes out of the cash tendered first; only what stays with the shop is recorded against the invoice.
        var change = returnable;
        foreach (var tender in tenders)
        {
            var kept = tender.Amount;
            if (tender.Mode == "Cash" && change > 0)
            {
                var back = Math.Min(change, kept);
                kept -= back;
                change -= back;
            }
            var intoRegister = ApplyTender(register, tender, known, savedAt);
            if (tender.Mode == "Cash" && !returnableAsAdvance) register.Cash -= tender.Amount - kept;
            if (kept > 0 && invoice.PendingAmount > 0)
                invoice.AddPayment(tender with { Amount = Math.Min(kept, invoice.PendingAmount), InRegister = intoRegister });
        }
        if (returnableAsAdvance && returnable > 0 && known is not null)
            known.AdvanceAmount += returnable;
        if (known is not null) RefreshLoyaltyPoints(known);
        invoice.TenderedAmount = tenders.Where(t => t.Mode != "Discount").Sum(t => t.Amount);
        invoice.ChangeDue = returnableAsAdvance ? 0 : Math.Max(0, returnable);
        if (!delivered) invoice.SetDelivered(false);
        UseCoupon(coupon, invoice);
        PersistInvoice(invoice);
        PostAccounts(EntriesOf(invoice, invoice.IsCanceled));
        PersistRegisterState(register);
        if (known is not null) PersistCustomer(known);
        PersistSalesSeries();
        return invoice;
    }

    /// <summary>A coupon that was deleted while the bill was open leaves nothing to record.</summary>
    private void UseCoupon(CouponUse? coupon, SavedInvoice invoice)
    {
        if (coupon is not null && FindCoupon(coupon.Number) is not null)
            RecordCouponUse(coupon.Number, invoice.Number, coupon.Discount, invoice.SavedAt);
    }

    /// <summary>The tender of a finance agency's share of a bill.</summary>
    public const string FinanceAgencyMode = "Finance Agency";

    /// <summary>Puts one tender where it belongs. Returns true when it went into the cash register.</summary>
    private static bool ApplyTender(CashRegisterInfo register, InvoicePayment tender, Customer? customer, DateTime at)
    {
        switch (tender.Mode)
        {
            case "Cash":
                register.Cash += tender.Amount;
                return true;
            case "Card":
                register.CardSlips.Add(new CardSlip(tender.ApprovalNumber, at, tender.Gross));
                return true;
            case "Cheque":
                register.ChequeCount++;
                register.ChequeAmount += tender.Amount;
                return true;
            case "Food Coupon":
                register.FoodCouponAmount += tender.Gross;
                return true;
            case "Store Credit" when customer is not null:
                customer.StoreCredit -= tender.Amount;
                return false;
            case "Advance Amount" when customer is not null:
                customer.AdvanceAmount -= tender.Amount;
                return false;
            default: // Gift Card, Bank Transfer: no money in the drawer
                return false;
        }
    }

    /// <summary>
    /// Receive Payment: shares the money received over the selected invoices (in the order given) and puts each tender
    /// where it belongs. Money left over after the invoices is the returnable balance; it can be kept as the customer's advance.
    /// </summary>
    public string ReceiveCustomerPayment(Customer customer, IReadOnlyList<(SavedInvoice Invoice, decimal Amount)> allocations,
        IReadOnlyList<InvoicePayment> tenders, CashRegisterInfo register, DateTime at, decimal returnable, bool returnableAsAdvance,
        string note = "") =>
        Post("Receive Payment - Add", "Could not save the payment.", () => ReceiveCustomerPaymentCore(customer, allocations, tenders, register, at, returnable,
            returnableAsAdvance, note), [.. allocations.Select(a => a.Invoice)]);

    private string ReceiveCustomerPaymentCore(Customer customer, IReadOnlyList<(SavedInvoice Invoice, decimal Amount)> allocations,
        IReadOnlyList<InvoicePayment> tenders, CashRegisterInfo register, DateTime at, decimal returnable, bool returnableAsAdvance,
        string note)
    {
        var receipt = TakeReceiptNumber(register.Location);
        foreach (var tender in tenders.Where(t => t.Mode == "Gift Card" && t.GiftCardNumber.Length > 0))
            UseGiftCard(tender.GiftCardNumber, tender.Amount, receipt, at);
        foreach (var tender in tenders) ApplyTender(register, tender, customer, at);
        if (returnable > 0)
        {
            if (returnableAsAdvance) customer.AdvanceAmount += returnable;
            else register.Cash -= returnable;
        }
        var mode = string.Join(" + ", tenders.Select(t => t.Mode).Distinct());
        var singleCash = mode == "Cash";
        foreach (var (invoice, amount) in allocations.Where(a => a.Amount > 0))
            invoice.AddPayment(new InvoicePayment(at, Math.Min(amount, invoice.PendingAmount), mode)
            {
                Narration = $"Received in {receipt}",
                ReceiptNumber = receipt,
                InRegister = singleCash,
            });
        var saved = new CustomerReceipt(receipt, at, customer, register, tenders, allocations.Where(a => a.Amount > 0).ToList(),
            returnable, returnableAsAdvance, note);
        Receipts.Add(saved);
        foreach (var (invoice, _) in allocations.Where(a => a.Amount > 0))
            PersistInvoice(invoice);
        PersistRegisterState(register);
        PersistCustomer(customer);
        PersistReceipt(saved);
        PostAccounts(EntriesOf(saved));
        PersistReceiptSeries();
        return receipt;
    }

    /// <summary>Invoices of a customer that still have money pending, oldest first (Receive Payment).</summary>
    public IReadOnlyList<SavedInvoice> PendingInvoicesOf(Customer customer) =>
        Invoices.Where(i => i.CustomerInfo == customer && i.PendingAmount > 0).OrderBy(i => i.SavedAt).ToList();

    /// <summary>Saves a sales return: marks the items returned on the invoice and pays the refund out.</summary>
    public SalesReturnRecord SaveReturn(SalesReturnRecord draft, CashRegisterInfo register) =>
        Post("Sales Return - Add", "Could not save the sales return.", () => SaveReturnCore(draft, register),
            InvoiceOf(draft).Concat(PendingInvoicesFor(draft)).Distinct().ToArray());

    /// <summary>What a customer still owes on saved invoices.</summary>
    public decimal CustomerPending(Customer? customer) =>
        customer is null ? 0 : Invoices.Where(i => i.CustomerInfo == customer).Sum(i => i.PendingAmount);

    /// <summary>The invoices a cash return pays off first (guide D124): the returned one, then the oldest.</summary>
    private IReadOnlyList<SavedInvoice> PendingInvoicesFor(SalesReturnRecord record) =>
        !record.IsCashRefund || record.CustomerInfo is not { } customer ? []
            : Invoices.Where(i => i.CustomerInfo == customer && i.PendingAmount > 0)
                .OrderByDescending(i => i == record.Invoice).ThenBy(i => i.SavedAt).ToList();

    private static SavedInvoice[] InvoiceOf(SalesReturnRecord record) => record.Invoice is { } invoice ? [invoice] : [];

    private SalesReturnRecord SaveReturnCore(SalesReturnRecord draft, CashRegisterInfo register)
    {
        if (draft.Invoice is { } invoice)
            foreach (var item in draft.Items.Where(i => i.SourceIndex >= 0)) invoice.RecordReturn(item.SourceIndex, item.Line.Quantity);
        var left = draft.ReturnAmount;
        var adjusted = new List<SavedInvoice>();
        foreach (var pending in PendingInvoicesFor(draft))
        {
            var part = Math.Min(left, pending.PendingAmount);
            if (part <= 0) break;
            pending.AddPayment(new InvoicePayment(draft.Date, part, SalesReturnRecord.AdjustedMode) { ReceiptNumber = draft.Number });
            left -= part;
            adjusted.Add(pending);
        }
        draft.PendingAdjusted = draft.ReturnAmount - left;
        ApplyReturnRefund(draft, register, +1);
        _nextReturnNo++;
        Returns.Add(draft);
        MoveReturnStock(draft, +1, draft.Date);
        PersistReturn(draft);
        PostAccounts(EntriesOf(draft));
        foreach (var changed in InvoiceOf(draft).Concat(adjusted).Distinct()) PersistInvoice(changed);
        if (draft.CustomerInfo is { } cust) PersistCustomer(cust);
        PersistRegisterState(register);
        PersistReturnSeries();
        return draft;
    }

    /// <summary>Deletes a saved sales return: the items go back on the invoice and the refund is taken back.</summary>
    public void DeleteReturn(SalesReturnRecord record) =>
        Post("Sales Return - Delete", "Could not delete the sales return.", () => DeleteReturnCore(record),
            InvoiceOf(record).Concat(AdjustedBy(record)).Distinct().ToArray());

    private List<SavedInvoice> AdjustedBy(SalesReturnRecord record) =>
        Invoices.Where(i => i.Payments.Any(p => p.Mode == SalesReturnRecord.AdjustedMode && p.ReceiptNumber == record.Number)).ToList();

    private void DeleteReturnCore(SalesReturnRecord record)
    {
        if (record.IsStoreCreditRefund && record.CustomerInfo is { } customer && customer.StoreCredit < record.ReturnAmount)
            throw new InvalidOperationException(
                $"The store credit from {record.Number} has already been spent, so the return cannot be deleted.");
        if (record.IsAdvanceRefund && record.CustomerInfo is { } adv && adv.AdvanceAmount < record.ReturnAmount)
            throw new InvalidOperationException(
                $"The advance from {record.Number} has already been spent, so the return cannot be deleted.");
        if (record.IsGiftCardRefund && FindGiftCard(record.GiftCardNumber) is { } card && card.Number("GiftCardBalance") < card.Number("GiftCardAmount"))
            throw new InvalidOperationException(
                $"Gift card {record.GiftCardNumber} from {record.Number} has already been used, so the return cannot be deleted.");
        if (record.Invoice is { } invoice)
            foreach (var item in record.Items.Where(i => i.SourceIndex >= 0)) invoice.UndoReturn(item.SourceIndex, item.Line.Quantity);
        var register = FindRegister(record.CashRegister);
        ApplyReturnRefund(record, register, -1);
        Returns.Remove(record);
        MoveReturnStock(record, -1, DateTime.Now);
        PersistDeleteReturn(record.Number);
        RemoveAccounts(record.Number);
        var adjusted = AdjustedBy(record);
        foreach (var paid in adjusted) paid.RemovePayments(p => p.Mode == SalesReturnRecord.AdjustedMode && p.ReceiptNumber == record.Number);
        foreach (var changed in InvoiceOf(record).Concat(adjusted).Distinct()) PersistInvoice(changed);
        if (record.CustomerInfo is { } cust) PersistCustomer(cust);
        if (register is not null) PersistRegisterState(register);
        PersistReturnSeries();
    }

    private void PersistReturn(SalesReturnRecord record)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.SalesReturns.UpsertAsync(record).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the sales return to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteReturn(string returnNumber)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.SalesReturns.DeleteAsync(returnNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the sales return from the database.\n" + ex.Message, ex); }
    }

    /// <summary>direction +1 pays the refund out; -1 takes it back (delete).</summary>
    private void ApplyReturnRefund(SalesReturnRecord record, CashRegisterInfo? register, int direction)
    {
        var amount = record.ReturnAmount * direction;
        if (record.IsGiftCardRefund)
        {
            // Issue GiftCard: a new gift card for the return amount (Set-Up > Gift Cards); deleting the return removes it again.
            if (direction > 0)
            {
                if (record.GiftCardNumber.Length == 0) record.GiftCardNumber = NewGiftCardCode();
                IssueGiftCard(record.GiftCardNumber, record.ReturnAmount, "Sales Return Gift Card",
                    record.BusinessLocation.Length > 0 ? record.BusinessLocation : Locations[0].ShopName, record.Date, null, record.Number);
            }
            else if (FindGiftCard(record.GiftCardNumber) is { } issued)
            {
                HiddenTable(HiddenTables.GiftCards).Remove(issued);
                PersistTables(HiddenTables.GiftCards);
            }
            return;
        }
        if (record.IsCashRefund)
        {
            if (register is null) return;
            if (direction < 0 && record.Date.Date != DateTime.Today) return;
            register.Cash -= record.CashPaidOut * direction; // +1 pays out (cash falls); -1 restores
            return;
        }
        if (record.CustomerInfo is not { } customer) return;
        if (record.IsStoreCreditRefund) customer.StoreCredit += amount;
        else if (record.IsAdvanceRefund) customer.AdvanceAmount += amount;
        // Cheque / Bank Transfer: recorded on the return only until those ledgers exist.
        if (!_seeding) PersistCustomer(customer);
    }

    /// <summary>
    /// Records a completed sale. The amount paid (all of it unless <paramref name="paidAmount"/> says otherwise)
    /// goes into the register when <paramref name="intoRegister"/> is true. Payment mode "Credit" pays nothing.
    /// </summary>
    public SavedInvoice SaveInvoice(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, string paymentMode, DateTime savedAt,
        string salesExecutive = "", decimal? paidAmount = null, bool intoRegister = true, CouponUse? coupon = null,
        string holdNote = "") =>
        Post("Sales Invoice - Add", "Could not save the invoice.", () => SaveInvoiceCore(number, lines, invoiceDiscount, customer, register, paymentMode,
            savedAt, salesExecutive, paidAmount, intoRegister, coupon, holdNote));

    private SavedInvoice SaveInvoiceCore(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, string paymentMode, DateTime savedAt,
        string salesExecutive, decimal? paidAmount, bool intoRegister, CouponUse? coupon, string holdNote)
    {
        var known = FindCustomer(customer);
        var invoice = new SavedInvoice(number, savedAt, lines, invoiceDiscount, known?.Name ?? customer.Trim(), register.Name, paymentMode)
        {
            CustomerInfo = known,
            BusinessLocation = register.Location.ShopName,
            SalesExecutive = salesExecutive.Trim(),
            HoldNote = holdNote.Trim(),
        };
        invoice.ApplyRoundOff(RoundOffFor(invoice.Total));
        ApplyCommission(invoice);
        AddSale(invoice, register.Location);
        MoveInvoiceStock(invoice, -1, "SALES", savedAt);
        var paid = paymentMode == "Credit" ? 0 : Math.Min(paidAmount ?? invoice.Total, invoice.Total);
        if (paid > 0)
        {
            var approval = paymentMode == "Card" ? $"{700000 + NextInvoiceNumber * 7919 % 99999}" : "";
            invoice.AddPayment(new InvoicePayment(savedAt, paid, paymentMode)
            {
                ApprovalNumber = approval,
                CardHolderName = paymentMode == "Card" ? invoice.Customer : "",
                InRegister = intoRegister,
            });
            if (intoRegister)
            {
                if (paymentMode == "Card") register.CardSlips.Add(new CardSlip(approval, savedAt, paid));
                else register.Cash += paid;
            }
        }
        if (known is not null && !_seeding) RefreshLoyaltyPoints(known);
        UseCoupon(coupon, invoice);
        PersistInvoice(invoice);
        PostAccounts(EntriesOf(invoice, invoice.IsCanceled));
        if (intoRegister) PersistRegisterState(register);
        PersistSalesSeries();
        return invoice;
    }

    public string PeekInvoiceNumber(BusinessLocation location) => $"{InvoiceStem(location)}{NextInvoiceNumber:00000}";

    /// <summary>Everything of an invoice number before its digits.</summary>
    public string InvoiceStem(BusinessLocation location) => $"{location.DocumentPrefix}-{Settings.InvoiceLetters}";

    /// <summary>
    /// Code Format with another Document Prefix for invoices (tutorial D570): the series starts again at 1, or after the
    /// last number already saved under that prefix.
    /// </summary>
    public void RestartInvoiceNumbers(string letters)
    {
        Require("Settings - Change");
        var stems = Locations.Select(l => $"{l.DocumentPrefix}-{letters}").ToList();
        var next = Invoices.Select(i => stems.Where(s => i.Number.StartsWith(s, StringComparison.OrdinalIgnoreCase))
                .Select(s => int.TryParse(i.Number[s.Length..], out var n) ? n : 0).FirstOrDefault())
            .DefaultIfEmpty(0).Max() + 1;
        ChangeSettings([new(AppSettings.InvoiceLettersKey, letters)]);
        NextInvoiceNumber = next;
        PersistSeries((db, _) => db.Invoices.ResetInvoiceSeriesAsync(next));
    }

    /// <summary>
    /// Adds a new sale. A number is used once: a number chosen by hand (tutorial D492) leaves the series where it is,
    /// and the series steps over the numbers already taken.
    /// </summary>
    private void AddSale(SavedInvoice invoice, BusinessLocation location)
    {
        if (FindInvoice(invoice.Number) is not null)
            throw new InvalidOperationException($"Invoice number {invoice.Number} already exists.");
        var fromSeries = invoice.Number == PeekInvoiceNumber(location);
        Invoices.Add(invoice);
        if (!fromSeries) return;
        do NextInvoiceNumber++; while (FindInvoice(PeekInvoiceNumber(location)) is not null);
    }

    public SavedInvoice? FindInvoice(string number) =>
        Invoices.FirstOrDefault(i => i.Number.Equals(number.Trim(), StringComparison.OrdinalIgnoreCase));

    public string PeekEstimateNumber(BusinessLocation location) =>
        $"{location.DocumentPrefix}-E{NextEstimateNumber:00000}";

    /// <summary>Saves a quotation from the billing screen. Does not move stock or cash.</summary>
    public SavedEstimate SaveEstimate(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, DateTime savedAt, string salesExecutive = "", string note = "",
        string holdNote = "") =>
        Post("Estimate - Add", "Could not save the estimate.", () => SaveEstimateCore(number, lines, invoiceDiscount, customer, register, savedAt,
            salesExecutive, note, holdNote));

    private SavedEstimate SaveEstimateCore(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, DateTime savedAt, string salesExecutive, string note, string holdNote)
    {
        var known = FindCustomer(customer);
        var estimate = new SavedEstimate(number, savedAt, lines, invoiceDiscount, known?.Name ?? customer.Trim(),
            register.Name, register.Location.ShopName, salesExecutive.Trim(), note)
        {
            CustomerInfo = known,
            HoldNote = holdNote.Trim(),
        };
        Estimates.Add(estimate);
        NextEstimateNumber++;
        PersistEstimate(estimate);
        PersistSalesSeries();
        return estimate;
    }

    public void DeleteEstimate(SavedEstimate estimate) => Post("Estimate - Delete", "Could not delete the estimate.", () => DeleteEstimateCore(estimate));

    private void DeleteEstimateCore(SavedEstimate estimate)
    {
        Estimates.Remove(estimate);
        PersistDeleteDocument(estimate.Number);
        PersistSalesSeries();
    }

    /// <summary>Convert Estimate To Invoice: a credit invoice with the estimate's lines takes the place of the estimate.</summary>
    public SavedInvoice ConvertEstimate(SavedEstimate estimate, CashRegisterInfo register, DateTime at) =>
        Post("Could not convert the estimate.", () =>
        {
            var invoice = SaveInvoice(PeekInvoiceNumber(register.Location), estimate.Lines,
                estimate.InvoiceDiscount, estimate.Customer, register, "Credit", at, estimate.SalesExecutive, paidAmount: 0, intoRegister: false,
                holdNote: estimate.HoldNote);
            DeleteEstimateCore(estimate); // the bill replaces it, so this needs no right to delete estimates
            return invoice;
        });

    /// <summary>
    /// The bills Held Invoice (F7) offers: those held in the last "Number of days to hold invoice" days. Older ones are kept, not deleted.
    /// </summary>
    public IReadOnlyList<HeldInvoice> PickableHeldInvoices =>
        HeldInvoices.Where(h => Settings.HoldDays == 0 || h.HeldAt.Date >= DateTime.Today.AddDays(-Settings.HoldDays)).ToList();

    /// <summary>Holds the current bill for later (F6). Persists when the database session is attached.</summary>
    public HeldInvoice HoldInvoice(IEnumerable<InvoiceLine> lines, string customer, string salesExecutive,
        string cashRegister, SpotDiscount? invoiceDiscount, string note = "") => Post("Held Invoice - Add", "Could not hold the invoice.", () =>
    {
        var held = new HeldInvoice(lines, customer, salesExecutive, cashRegister, invoiceDiscount, note: note);
        HeldInvoices.Add(held);
        PersistHeld(held);
        return held;
    });

    /// <summary>Removes a held bill after it is picked back onto the billing screen.</summary>
    public void RemoveHeldInvoice(HeldInvoice held) => Post("Held Invoice - Pick", "Could not pick up the held invoice.", () =>
    {
        HeldInvoices.Remove(held);
        PersistDeleteDocument(held.HoldKey);
    });

    /// <summary>Finds a registered customer by name, code or mobile number (the billing screen's Customer box).</summary>
    public Customer? FindCustomer(string text)
    {
        var key = text.Trim();
        if (key.Length == 0) return null;
        return Customers.FirstOrDefault(c => c.Name.Equals(key, StringComparison.OrdinalIgnoreCase) ||
                                             c.Code.Equals(key, StringComparison.OrdinalIgnoreCase) ||
                                             c.Mobile == key);
    }

    public CashRegisterInfo? FindRegister(string name) =>
        Locations.SelectMany(l => l.Registers).FirstOrDefault(r => r.Name == name);

    /// <summary>Receives money against an invoice that still has an amount pending. Cash goes into the given register.</summary>
    public void ReceivePayment(SavedInvoice invoice, decimal amount, CashRegisterInfo register, DateTime at) =>
        Post("Receive Payment - Add", "Could not save the payment.", () => ReceivePaymentCore(invoice, amount, register, at), invoice);

    /// <summary>Receives everything still pending on these invoices, all of it or nothing.</summary>
    public void ReceivePendingPayments(IReadOnlyList<SavedInvoice> invoices, CashRegisterInfo register, DateTime at) =>
        Post("Receive Payment - Add", "Could not save the payments.", () =>
        {
            foreach (var invoice in invoices) ReceivePaymentCore(invoice, invoice.PendingAmount, register, at);
        }, [.. invoices]);

    private void ReceivePaymentCore(SavedInvoice invoice, decimal amount, CashRegisterInfo register, DateTime at)
    {
        if (amount <= 0 || amount > invoice.PendingAmount)
            throw new InvalidOperationException($"The payment must be above 0 and at most {invoice.PendingAmount:N2}.");
        invoice.AddPayment(new InvoicePayment(at, amount, "Cash") { Narration = PendingAmountReceived, InRegister = true });
        register.Cash += amount;
        PersistInvoice(invoice);
        PostAccounts(EntriesOf(invoice, invoice.IsCanceled));
        PersistRegisterState(register);
    }

    /// <summary>Cancels an invoice and takes this session's payments for it back out of the register.</summary>
    public void CancelInvoice(SavedInvoice invoice) =>
        Post("Sales Invoice - Cancel", "Could not cancel the invoice.", () => CancelInvoiceCore(invoice), invoice);

    private void CancelInvoiceCore(SavedInvoice invoice)
    {
        if (invoice.Payments.FirstOrDefault(p => p.Mode == SalesReturnRecord.AdjustedMode) is { } adjustment)
            throw new InvalidOperationException(
                $"Sales return {adjustment.ReceiptNumber} paid off part of invoice {invoice.Number}. Delete that sales return first.");
        invoice.Cancel(DateTime.Now);
        ReverseRegisterMoney(invoice);
        RefundBalances(invoice);
        ReopenBookingOf(invoice);
        if (invoice.CustomerInfo is { } customer) RefreshLoyaltyPoints(customer);
        MoveInvoiceStock(invoice, +1, "SALES CANCEL", invoice.CanceledAt ?? DateTime.Now);
        PersistInvoice(invoice);
        PostAccounts(EntriesOf(invoice, invoice.IsCanceled));
        if (FindRegister(invoice.CashRegister) is { } register) PersistRegisterState(register);
    }

    /// <summary>Deletes an invoice completely. Its number then shows under Missing Sales Invoice Numbers.</summary>
    public void DeleteInvoice(SavedInvoice invoice) =>
        Post("Sales Invoice - Delete", "Could not delete the invoice.", () => DeleteInvoiceCore(invoice), invoice);

    /// <summary>Mark as Delivered / Not Delivered.</summary>
    public void SetInvoiceDelivered(SavedInvoice invoice, bool delivered) => Post("Could not save the delivery.", () =>
    {
        invoice.SetDelivered(delivered);
        PersistInvoice(invoice);
        if (!delivered && DeliveryOf(invoice) is { } row)
        {
            ChangeRow(row, "DeliveryDate", null);
            PersistTables("deliveries");
        }
    }, invoice);

    /// <summary>The invoice's line of Set-Up > Deliveries, or null.</summary>
    public SetUpRecord? DeliveryOf(SavedInvoice invoice) => Table("deliveries").FirstOrDefault(r => r.Text("InvNumber") == invoice.Number);

    /// <summary>Mark As Delivered with Invoice Delivery Details (tutorial D410).</summary>
    public void DeliverInvoice(SavedInvoice invoice, string employee, DateTime at, string receiver, string note) => Post("Could not save the delivery.", () =>
    {
        invoice.SetDelivered(true);
        PersistInvoice(invoice);
        var row = DeliveryOf(invoice);
        if (row is null)
        {
            row = AddRow("deliveries", ("InvNumber", invoice.Number), ("Date", invoice.SavedAt), ("CustomerName", invoice.Customer));
            var added = row;
            _undoSteps.Add(() => Table("deliveries").Remove(added));
        }
        foreach (var (key, value) in new (string, object?)[] { ("DeliveryDate", at), ("Employee", employee), ("ReceiverName", receiver), ("Note", note) })
            ChangeRow(row, key, value);
        PersistTables("deliveries");
    }, invoice);

    /// <summary>Change Customer (Sales Invoice Manager). The points of the invoice move to the new customer.</summary>
    public void ChangeInvoiceCustomer(SavedInvoice invoice, Customer customer) => Post("Could not change the customer.", () =>
    {
        // Tutorial D161: not for an invoice with credit in it, whose money is already in the old customer's account.
        if (invoice.PaymentMode == "Credit" || invoice.PendingAmount > 0
            || invoice.Payments.Any(p => p.Mode is "Advance" or "Cheque" or "Store Credit" || p.ReceiptNumber.Length > 0))
            throw new InvalidOperationException($"The customer of invoice {invoice.Number} cannot be changed: it has a credit, advance, cheque or store credit payment.");
        var before = invoice.CustomerInfo;
        invoice.SetCustomer(customer);
        if (before is not null) RefreshLoyaltyPoints(before);
        RefreshLoyaltyPoints(customer);
        PersistInvoice(invoice);
        PostAccounts(EntriesOf(invoice, invoice.IsCanceled));
    }, invoice);

    /// <summary>Change Sales Executive on Sales Invoice Details (tutorial D168): the commission is worked out again with the new percent.</summary>
    public void ChangeInvoiceSalesExecutive(SavedInvoice invoice, string executive) =>
        Post("Sales Invoice - Add", "Could not change the sales executive.", () =>
        {
            if (invoice.IsCanceled) throw new InvalidOperationException($"Invoice {invoice.Number} is canceled.");
            invoice.SalesExecutive = executive.Trim();
            ApplyCommission(invoice);
            PersistInvoice(invoice);
        }, invoice);

    /// <summary>The same for one line's executive (link "Item Sales Executive Name").</summary>
    public void ChangeItemSalesExecutive(SavedInvoice invoice, int lineIndex, string executive) =>
        Post("Sales Invoice - Add", "Could not change the sales executive.", () =>
        {
            if (invoice.IsCanceled) throw new InvalidOperationException($"Invoice {invoice.Number} is canceled.");
            invoice.Lines[lineIndex].SalesExecutive = executive.Trim();
            ApplyCommission(invoice);
            PersistInvoice(invoice);
        }, invoice);

    private void DeleteInvoiceCore(SavedInvoice invoice)
    {
        if (invoice.Payments.FirstOrDefault(p => p.Mode == SalesReturnRecord.AdjustedMode) is { } adjustment)
            throw new InvalidOperationException(
                $"Sales return {adjustment.ReceiptNumber} paid off part of invoice {invoice.Number}. Delete that sales return first.");
        if (invoice.HasReturns) throw new InvalidOperationException($"Invoice {invoice.Number} has sales returns, so it cannot be deleted.");
        var register = FindRegister(invoice.CashRegister);
        if (!invoice.IsCanceled)
        {
            ReverseRegisterMoney(invoice);
            RefundBalances(invoice);
            MoveInvoiceStock(invoice, +1, "SALES DELETE", DateTime.Now);
            ReopenBookingOf(invoice);
        }
        Invoices.Remove(invoice);
        if (invoice.CustomerInfo is { } customer) RefreshLoyaltyPoints(customer);
        PersistDeleteDocument(invoice.Number);
        PostAccounts(EntriesOf(invoice, withdrawn: true));
        if (register is not null) PersistRegisterState(register);
        PersistSalesSeries();
    }

    private void PersistInvoice(SavedInvoice invoice)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Invoices.UpsertSalesInvoiceAsync(invoice).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the invoice to the database.\n" + ex.Message, ex); }
    }

    private void PersistEstimate(SavedEstimate estimate)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Invoices.UpsertEstimateAsync(estimate).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the estimate to the database.\n" + ex.Message, ex); }
    }

    private void PersistHeld(HeldInvoice held)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Invoices.UpsertHeldAsync(held).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the held invoice to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteDocument(string invoiceNumber)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Invoices.DeleteDocumentAsync(invoiceNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the document from the database.\n" + ex.Message, ex); }
    }

    /// <summary>Invoice numbers missing from the series of one prefix (deleted invoices).</summary>
    /// <remarks>
    /// With a date range (tutorial D045): the gaps after the last number dated before <paramref name="from"/>, up to the
    /// last number dated inside the range.
    /// </remarks>
    public IReadOnlyList<string> MissingInvoiceNumbers(string stem, DateTime? from = null, DateTime? to = null)
    {
        var lead = stem;
        var saved = Invoices.Where(i => i.Number.StartsWith(lead, StringComparison.OrdinalIgnoreCase))
            .Select(i => (Number: int.TryParse(i.Number[lead.Length..], out var n) ? n : 0, i.SavedAt.Date))
            .Where(i => i.Number > 0)
            .ToList();
        var last = saved.Where(i => (from is null || i.Date >= from.Value.Date) && (to is null || i.Date <= to.Value.Date))
            .Select(i => i.Number).DefaultIfEmpty(0).Max();
        var before = saved.Where(i => from is not null && i.Date < from.Value.Date).Select(i => i.Number).DefaultIfEmpty(0).Max();
        var used = saved.Select(i => i.Number).ToHashSet();
        return Enumerable.Range(before + 1, Math.Max(0, last - before)).Where(n => !used.Contains(n)).Select(n => $"{lead}{n:00000}").ToList();
    }

    /// <summary>
    /// Ledger of a customer's account: each invoice is a debit, each payment a credit, a cancel reverses the debit.
    /// </summary>
    public IReadOnlyList<LedgerEntry> CustomerLedger(Customer customer)
    {
        var entries = new List<LedgerEntry>();
        foreach (var invoice in Invoices.Where(i => i.CustomerInfo == customer))
        {
            entries.Add(new LedgerEntry(invoice.SavedAt, 0, invoice.Total, $"Sales Invoice {invoice.Number}", "Sales Invoice"));
            foreach (var payment in invoice.Payments.Where(p => p.Mode != SalesReturnRecord.AdjustedMode)) // in the return below
                entries.Add(new LedgerEntry(payment.Date, payment.Amount, 0,
                    $"{payment.Mode} received against {invoice.Number}", "Receive Payment"));
            if (invoice.CanceledAt is { } canceledAt)
            {
                // The cancel takes the sale off the account, and any money taken is paid back.
                entries.Add(new LedgerEntry(canceledAt, invoice.Total, 0,
                    $"Sales Invoice {invoice.Number} canceled", "Sales Invoice Cancel"));
                if (invoice.PaidAmount > 0)
                    entries.Add(new LedgerEntry(canceledAt, 0, invoice.PaidAmount,
                        $"Refund for canceled invoice {invoice.Number}", "Payment Refund"));
            }
        }
        foreach (var record in Returns.Where(r => r.CustomerInfo == customer))
        {
            entries.Add(new LedgerEntry(record.Date, record.ReturnAmount, 0, $"Sales Return {record.Number}", "Sales Return"));
            if (record.CashPaidOut > 0)
                entries.Add(new LedgerEntry(record.Date, 0, record.CashPaidOut, $"Cash refund for {record.Number}", "Payment Refund"));
        }
        return entries.OrderBy(e => e.Date).ToList();
    }

    /// <summary>
    /// A cancelled or deleted invoice gives back what its gift cards, the customer's store credit and the advance paid.
    /// What a receipt paid is given back when that receipt is cancelled.
    /// </summary>
    private void RefundBalances(SavedInvoice invoice)
    {
        if (invoice.CustomerInfo is { } customer)
        {
            decimal Paid(string mode) => invoice.Payments.Where(p => p.Mode == mode && p.ReceiptNumber.Length == 0).Sum(p => p.Amount);
            var (credit, advance) = (Paid("Store Credit"), Paid("Advance Amount"));
            customer.StoreCredit += credit;
            customer.AdvanceAmount += advance;
            if (credit + advance > 0) PersistCustomer(customer);
        }
        foreach (var payment in invoice.Payments.Where(p => p.Mode == "Gift Card" && p.GiftCardNumber.Length > 0 && p.ReceiptNumber.Length == 0))
            if (FindGiftCard(payment.GiftCardNumber) is not null)
                RefundToGiftCard(payment.GiftCardNumber, payment.Amount, invoice.Number, DateTime.Now);
    }

    private void ReverseRegisterMoney(SavedInvoice invoice)
    {
        if (FindRegister(invoice.CashRegister) is { } register) ReverseRegisterMoney(register, invoice.Payments);
    }

    private static void ReverseRegisterMoney(CashRegisterInfo register, IEnumerable<InvoicePayment> payments)
    {
        foreach (var payment in payments.Where(p => p.InRegister))
        {
            switch (payment.Mode)
            {
                case "Card":
                    register.CardSlips.RemoveAll(s => s.ApprovalNumber == payment.ApprovalNumber);
                    break;
                case "Cheque":
                    register.ChequeCount = Math.Max(0, register.ChequeCount - 1);
                    register.ChequeAmount -= payment.Amount;
                    break;
                case "Food Coupon":
                    register.FoodCouponAmount -= payment.Gross;
                    break;
                default:
                    register.Cash -= payment.Amount;
                    break;
            }
        }
    }

    private void AddSeedReturn(SavedInvoice invoice, DateTime at, string refundMode, params (int LineIndex, decimal Qty)[] items)
    {
        var lines = items.Select(i => new ReturnedItem(
            new InvoiceLine(invoice.Lines[i.LineIndex].Product, i.Qty) { UnitPrice = invoice.NetUnitPrice(i.LineIndex) }, i.LineIndex)).ToList();
        var location = Locations[0];
        var record = new SalesReturnRecord
        {
            Number = PeekReturnNumber(location),
            Date = at,
            Invoice = invoice,
            Items = lines,
            RefundMode = refundMode,
            CashRegister = invoice.CashRegister,
            BusinessLocation = location.ShopName,
            Warehouse = location.ShopName,
            Customer = invoice.Customer,
            CustomerInfo = invoice.CustomerInfo,
            CustomerEmail = invoice.CustomerEmail,
            CustomerMobile = invoice.CustomerMobile,
            ReferenceNumber = invoice.Number,
            SalesExecutive = "Admin",
        };
        // Old returns: the refund left the drawer on that day, so only the invoice and the customer change now.
        foreach (var item in record.Items) invoice.RecordReturn(item.SourceIndex, item.Line.Quantity);
        if (!record.IsCashRefund && record.CustomerInfo is { } customer) customer.StoreCredit += record.ReturnAmount;
        _nextReturnNo++;
        Returns.Add(record);
    }

    private void AddSeedInvoice(ProductCatalog catalog, CashRegisterInfo register, DateTime at, string paymentMode,
        string customerCode, decimal? paidAmount, params (string Code, decimal Qty)[] items)
    {
        var lines = items.Select(i => new InvoiceLine(catalog.FindByCode(i.Code)!, i.Qty)).ToList();
        var customer = Customers.FirstOrDefault(c => c.Code == customerCode)?.Name ?? "";
        // paidAmount: null = paid in full today (counted in the drawer); 0 = paid in full on an earlier day; above 0 = part paid.
        var intoRegister = paidAmount is null;
        var paid = paidAmount is > 0 ? paidAmount : null;
        SaveInvoice(PeekInvoiceNumber(register.Location), lines, 0, customer, register, paymentMode, at,
            paidAmount: paid, intoRegister: intoRegister);
    }
}
