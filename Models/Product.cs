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

    public bool IsWeighed => Unit == "Kg";
    public string TaxName => TaxRate == 0 ? "Exempt" : $"GST {TaxRate:0.##}%";
}
