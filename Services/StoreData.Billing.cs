using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

public sealed partial class StoreData
{
    /// <summary>This computer's unsaved bill as stored, or null when there is none.</summary>
    private string? _openBill;

    public void LoadOpenBill(string? stored) => _openBill = stored;

    /// <summary>
    /// False in a second SmartPOS on the same computer. The stored bill is one per computer, so a second billing screen
    /// must neither bring it back (it could then be saved twice) nor overwrite it.
    /// </summary>
    public bool KeepsOpenBill { get; set; } = true;

    public OpenBill? OpenBill =>
        !KeepsOpenBill || _openBill is null ? null : InvoiceRepository.ReadOpenBill(_catalog, _openBill);

    /// <summary>Stores the bill on the billing screen (null: the screen is empty). Writes only when it changed.</summary>
    public void KeepOpenBill(OpenBill? bill)
    {
        if (!KeepsOpenBill) return;
        var json = bill is null ? null : InvoiceRepository.WriteOpenBill(bill);
        if (json == _openBill) return;
        try { DatabaseSession.Current?.Invoices.SaveOpenBillAsync(Environment.MachineName, json).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not keep the unsaved bill in the database.\n" + ex.Message, ex); }
        _openBill = json;
    }

    /// <summary>
    /// Saves the billing screen's bill as a document and drops the unsaved copy in the same transaction, so a crash
    /// cannot bring back a bill that is already saved.
    /// </summary>
    public T EndOpenBill<T>(Func<T> save) => Post("Could not save the bill.", () =>
    {
        var saved = save();
        KeepOpenBill(null);
        return saved;
    });

    /// <summary>
    /// Set-Up > Tax Management (0159): the business location's own percent for a tax, or null when the location keeps
    /// the tax's own rate. Billing applies it to each new invoice line.
    /// </summary>
    public decimal? LocationTaxRate(string businessLocation, string taxName) =>
        TaxOverrides.TryGetValue($"{businessLocation}|{taxName}", out var rate) ? rate : null;

    /// <summary>
    /// The price (with tax) of an item in a Set-Up > Price Lists list that is not fixed margin and belongs to this customer
    /// group, or null. Fixed-margin lists act through the group's margin (CustomerGroup.PriceDiscountPercent) instead.
    /// </summary>
    public decimal? PriceListPrice(string customerGroup, string itemCode)
    {
        foreach (var list in Table("price_lists"))
        {
            if (list.Flag("IsFixedMarginPercentage") || !string.Equals(list.Text("CustomerGroup"), customerGroup, StringComparison.OrdinalIgnoreCase)) continue;
            if (list.Raw("Items") is Dictionary<string, decimal> prices && prices.TryGetValue(itemCode, out var price)) return price;
        }
        return null;
    }
}
