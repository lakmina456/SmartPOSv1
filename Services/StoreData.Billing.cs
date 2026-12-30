using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>One price of an item: a price list's, or the item's own ("Default Price"). Prices include tax.</summary>
public sealed record ItemPrice(string Name, decimal SalesPrice, decimal Mrp, decimal TaxRate)
{
    public decimal BasicPrice => Math.Round(SalesPrice / (1 + TaxRate / 100m), 2);
}

public sealed partial class StoreData
{
    /// <summary>This computer's unsaved bill as stored, or null when there is none.</summary>
    private string? _openBill;

    public void LoadOpenBill(string? stored) => _openBill = stored;

    public OpenBill? OpenBill =>
        _openBill is null ? null : InvoiceRepository.ReadOpenBill(_catalog, _openBill);

    /// <summary>Stores the bill on the billing screen (null: the screen is empty). Writes only when it changed.</summary>
    public void KeepOpenBill(OpenBill? bill)
    {
        var json = bill is null ? null : InvoiceRepository.WriteOpenBill(bill);
        if (json == _openBill) return;
        try { DatabaseSession.Current?.Invoices.SaveOpenBillAsync(Environment.MachineName, json).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not keep the unsaved bill in the database.\n" + ex.Message, ex); }
        _openBill = json;
    }

    /// <summary>Why a saved invoice cannot be edited (tutorial D496), or null when it can.</summary>
    public string? EditRefusal(SavedInvoice invoice, BusinessLocation location)
    {
        if (!Invoices.Contains(invoice)) return $"Invoice {invoice.Number} no longer exists.";
        if (invoice.IsCanceled) return "A canceled invoice cannot be edited.";
        if (invoice.HasReturns) return $"Invoice {invoice.Number} has sales returns, so it cannot be edited.";
        if (invoice.Payments.Any(p => p.Mode == AdvanceBookingMode))
            return $"Invoice {invoice.Number} was made from an advance booking, so it cannot be edited.";
        if (invoice.Payments.Any(p => p.ReceiptNumber.Length > 0))
            return $"Payments were received against invoice {invoice.Number}, so it cannot be edited.";
        if (HiddenTable(HiddenTables.CouponUsage).Any(r => r.Text("InvoiceNumber").Equals(invoice.Number, StringComparison.OrdinalIgnoreCase)))
            return $"A coupon was used on invoice {invoice.Number}, so it cannot be edited.";
        if (invoice.BusinessLocation.Length > 0 && invoice.BusinessLocation != location.ShopName)
            return $"Invoice {invoice.Number} was made at {invoice.BusinessLocation}. Change the business location first.";
        if (invoice.Charges != SalesCharges.None && !Settings.ApplyAdditionalCharges && !Settings.ApplyAdditionalTax)
            return $"Invoice {invoice.Number} has additional charges. Switch them on in Invoice Settings to edit it.";
        return null;
    }

    /// <summary>
    /// Saves an edited invoice over the original, under its number: the original's money, stock, balances and account
    /// entries are taken back and the new ones written in one transaction.
    /// </summary>
    public SavedInvoice ReplaceInvoice(SavedInvoice original, BusinessLocation location, Func<SavedInvoice> save) =>
        Post("Sales Invoice - Delete", "Could not save the edited invoice.", () =>
        {
            if (EditRefusal(original, location) is { } why) throw new InvalidOperationException(why);
            DeleteInvoiceCore(original);
            var edited = save();
            if (original.KeptNumber is { } kept)
            {
                edited.KeptNumber = kept;
                PersistInvoice(edited);
            }
            return edited;
        }, original);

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
    /// <summary>
    /// Saves uploaded prices on a price list. An item the list did not have, uploaded at its own default price and MRP,
    /// stays off the list, so it keeps following the item. Returns how many prices were saved.
    /// </summary>
    public int UploadPriceList(SetUpRecord list, IEnumerable<(Product Item, decimal Price, decimal Mrp)> rows)
    {
        if (list.Raw("Items") is not Dictionary<string, decimal> prices) list["Items"] = prices = [];
        if (list.Raw("Mrps") is not Dictionary<string, decimal> mrps) list["Mrps"] = mrps = [];
        var saved = 0;
        foreach (var (item, price, mrp) in rows)
        {
            if (!prices.ContainsKey(item.Code) && price == Views.PriceListItemRow.DefaultWithTax(item) && (mrp == 0 || mrp == item.Mrp)) continue;
            prices[item.Code] = price;
            if (mrp > 0) mrps[item.Code] = mrp;
            saved++;
        }
        if (saved > 0) PersistTables("price_lists");
        return saved;
    }

    public decimal? PriceListPrice(string customerGroup, string itemCode)
    {
        foreach (var list in Table("price_lists"))
        {
            if (list.Flag("IsFixedMarginPercentage") || !string.Equals(list.Text("CustomerGroup"), customerGroup, StringComparison.OrdinalIgnoreCase)) continue;
            if (list.Raw("Items") is Dictionary<string, decimal> prices && prices.TryGetValue(itemCode, out var price)) return price;
        }
        return null;
    }

    /// <summary>
    /// The prices Item Additional Price Manager offers for an item (tutorials D131, D446): one for every price list with
    /// typed prices that is for all customer groups and holds the item. Empty when no list does.
    /// </summary>
    public IReadOnlyList<ItemPrice> ListPrices(Product item)
    {
        var offered = new List<ItemPrice>();
        foreach (var list in Table("price_lists"))
        {
            if (list.Flag("IsFixedMarginPercentage") || list.Text("CustomerGroup").Length > 0) continue;
            if (list.Raw("Items") is Dictionary<string, decimal> prices && prices.TryGetValue(item.Code, out var price))
                offered.Add(new ItemPrice(list.Text("Name"), price, ListMrp(list, item), item.TaxRate));
        }
        return offered;
    }

    /// <summary>The MRP a price list gives an item; the item's own when the list has none.</summary>
    public static decimal ListMrp(SetUpRecord list, Product item) =>
        list.Raw("Mrps") is Dictionary<string, decimal> mrps && mrps.TryGetValue(item.Code, out var mrp) ? mrp : item.Mrp;
}
