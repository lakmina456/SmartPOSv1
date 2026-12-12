using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

public sealed class InvoiceLine : ObservableObject
{
    private int _serialNo;
    private decimal _quantity;
    private decimal _unitPrice;
    private decimal _mrp;
    private decimal _discount;

    public InvoiceLine(Product product, decimal quantity = 1)
    {
        Product = product;
        _quantity = quantity;
        _unitPrice = product.Price;
        _mrp = product.Mrp;
        BatchNo = product.BatchNo;
        ExpiryDate = product.ExpiryDate;
        CatalogPrice = product.Price;
    }

    /// <summary>
    /// Price list base for this line: the item's (or picked batch's) sales price before any customer group price.
    /// The customer group price is worked out from it when a customer is picked (05_Test_Sale_Workflow/0033).
    /// </summary>
    public decimal CatalogPrice { get; init; }

    /// <summary>Batch the units come from (picked in Select Item With Batch). Lines of different batches are kept apart.</summary>
    public string BatchNo { get; init; }

    /// <summary>Expiry of <see cref="BatchNo"/>.</summary>
    public DateTime? ExpiryDate { get; init; }

    public Product Product { get; }

    public int SerialNo { get => _serialNo; set => SetProperty(ref _serialNo, value); }

    public decimal Quantity
    {
        get => _quantity;
        set { if (SetProperty(ref _quantity, value)) OnAmountsChanged(); }
    }

    /// <summary>Unit price including tax.</summary>
    public decimal UnitPrice
    {
        get => _unitPrice;
        set { if (SetProperty(ref _unitPrice, value)) OnAmountsChanged(); }
    }

    /// <summary>MRP for this line. Starts at the catalog MRP; a price change can raise it.</summary>
    public decimal Mrp { get => _mrp; set => SetProperty(ref _mrp, value); }

    /// <summary>Item-level (spot) discount for the whole line, as an amount including tax.</summary>
    public decimal Discount
    {
        get => _discount;
        set { if (SetProperty(ref _discount, value)) OnAmountsChanged(); }
    }

    public decimal GrossAmount => Quantity * UnitPrice;
    public decimal LineTotal => GrossAmount - Discount;
    public decimal BasePrice => RemoveTax(UnitPrice);
    public decimal BaseTotal => RemoveTax(LineTotal);
    public decimal TaxAmount => LineTotal - BaseTotal;

    /// <summary>Price before tax per unit, and the tax on one unit (Sales Invoice Details columns).</summary>
    public decimal UnitTaxAmount => UnitPrice - BasePrice;

    /// <summary>
    /// Tax worked out per component on the line total before tax. The last component takes any rounding
    /// difference, so the components always add up to <see cref="TaxAmount"/>.
    /// </summary>
    public IReadOnlyList<TaxComponentLine> TaxBreakdown()
    {
        var parts = Product.TaxComponents;
        var result = new List<TaxComponentLine>(parts.Count);
        var left = TaxAmount;
        for (var i = 0; i < parts.Count; i++)
        {
            var (name, percent) = parts[i];
            var amount = i == parts.Count - 1 ? left : Math.Round(BaseTotal * percent / 100m, 2);
            left -= amount;
            result.Add(new TaxComponentLine(BaseTotal, name, BaseTotal, percent, amount));
        }
        return result;
    }

    public InvoiceLine Clone() =>
        new(Product, Quantity) { UnitPrice = UnitPrice, Mrp = Mrp, Discount = Discount, BatchNo = BatchNo, ExpiryDate = ExpiryDate, CatalogPrice = CatalogPrice };

    private decimal RemoveTax(decimal amountWithTax) => Math.Round(amountWithTax / (1 + Product.TaxRate / 100m), 2);

    private void OnAmountsChanged()
    {
        OnPropertyChanged(nameof(GrossAmount));
        OnPropertyChanged(nameof(LineTotal));
        OnPropertyChanged(nameof(BasePrice));
        OnPropertyChanged(nameof(BaseTotal));
        OnPropertyChanged(nameof(TaxAmount));
        OnPropertyChanged(nameof(UnitTaxAmount));
    }
}
