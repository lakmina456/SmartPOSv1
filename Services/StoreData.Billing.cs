namespace SmartPOSv1.Services;

public sealed partial class StoreData
{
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
