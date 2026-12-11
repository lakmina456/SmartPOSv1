using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// In-memory business locations, cash registers, saved invoices and document counters for this session.
/// Replace with the database-backed store when it exists.
/// </summary>
public sealed class StoreData
{
    private int _nextTransferNo = 1;
    private int _nextReturnNo = 1;

    public StoreData(ProductCatalog catalog)
    {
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

        // Earlier sales of the day, so the managers and register totals start with realistic data.
        var drawer = main.Registers[0];
        var today = DateTime.Today;
        AddSeedInvoice(catalog, drawer, today.AddHours(9).AddMinutes(12), "Cash", ("T00071", 1), ("T00080", 2));
        AddSeedInvoice(catalog, drawer, today.AddHours(10).AddMinutes(41), "Card", ("T00077", 1), ("T00076", 1));
        AddSeedInvoice(catalog, drawer, today.AddHours(11).AddMinutes(5), "Cash", ("T00073", 2), ("T00075", 1));
        drawer.ChequeCount = 1;
        drawer.ChequeAmount = 1175m;
    }

    public IReadOnlyList<BusinessLocation> Locations { get; }
    public List<SavedInvoice> Invoices { get; } = [];

    public int NextInvoiceNumber => Invoices.Count + 1;

    public string TakeTransferNumber(BusinessLocation location) => $"{location.DocumentPrefix}-TD{_nextTransferNo++:00000}";
    public string PeekTransferNumber(BusinessLocation location) => $"{location.DocumentPrefix}-TD{_nextTransferNo:00000}";
    public string TakeReturnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SR{_nextReturnNo++:00000}";
    public string PeekReturnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SR{_nextReturnNo:00000}";

    /// <summary>Records a completed sale and puts the money in the register.</summary>
    public SavedInvoice SaveInvoice(string number, IEnumerable<InvoiceLine> lines, decimal invoiceDiscount,
        string customer, CashRegisterInfo register, string paymentMode, DateTime savedAt)
    {
        var invoice = new SavedInvoice(number, savedAt, lines, invoiceDiscount, customer, register.Name, paymentMode);
        Invoices.Add(invoice);
        if (paymentMode == "Card")
            register.CardSlips.Add(new CardSlip($"{700000 + Invoices.Count * 7919 % 99999}", savedAt, invoice.Total));
        else
            register.Cash += invoice.Total;
        return invoice;
    }

    public SavedInvoice? FindInvoice(string number) =>
        Invoices.FirstOrDefault(i => i.Number.Equals(number.Trim(), StringComparison.OrdinalIgnoreCase));

    private void AddSeedInvoice(ProductCatalog catalog, CashRegisterInfo register, DateTime at, string paymentMode,
        params (string Code, decimal Qty)[] items)
    {
        var lines = items.Select(i => new InvoiceLine(catalog.FindByCode(i.Code)!, i.Qty)).ToList();
        SaveInvoice($"{register.Location.DocumentPrefix}-I{NextInvoiceNumber:00000}", lines, 0, "", register, paymentMode, at);
    }
}
