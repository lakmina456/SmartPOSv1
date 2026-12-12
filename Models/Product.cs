namespace SmartPOSv1.Models;

/// <summary>Catalog item. Price is the selling price including tax; TaxRate is a percentage.</summary>
public sealed record Product(
    string Code,
    string Barcode,
    string Name,
    string Unit,
    decimal Price,
    decimal Cost,
    decimal TaxRate,
    decimal Stock)
{
    /// <summary>Maximum retail price. Selling price may not go above it.</summary>
    public decimal Mrp { get; init; } = Price;

    public string BatchNo { get; init; } = "";
    public DateTime? ExpiryDate { get; init; }
    public string Category { get; init; } = "General";

    /// <summary>Pack shot shown in Pictorial Billing (drawn by Assets/Toolbar/make_icons.py).</summary>
    public string PicturePath => $"/Assets/Products/{Code}.png";

    public bool IsWeighed => Unit == "Kg";
    public string TaxName => TaxRate == 0 ? "Exempt" : $"GST {TaxRate:0.##}%";

    /// <summary>Components of the item's tax: GST is split equally into CGST and SGST; exempt items have one 0% line.</summary>
    public IReadOnlyList<(string Name, decimal Percent)> TaxComponents => TaxRate == 0
        ? [("Exempt", 0m)]
        : [($"CGST {TaxRate / 2:0.##}", TaxRate / 2), ($"SGST {TaxRate / 2:0.##}", TaxRate / 2)];

    /// <summary>True when the tax has more than one component (grids then show "***" for the tax percent).</summary>
    public bool HasCompositeTax => TaxComponents.Count > 1;

    /// <summary>Tax Percent cell text: "***" for a composite tax (05_Test_Sale_Workflow/0030), else the rate.</summary>
    public string TaxPercentText => HasCompositeTax ? "***" : TaxRate.ToString("0.##");
}

/// <summary>One stock batch of an item (Select Item With Batch). Batches can carry their own price and MRP.</summary>
public sealed record ProductBatch(string BatchNo, DateTime? ExpiryDate, decimal SalesPrice, decimal Mrp, decimal Stock, decimal PurchasePrice)
{
    public bool IsExpired => ExpiryDate is { } date && date.Date < DateTime.Today;
}
