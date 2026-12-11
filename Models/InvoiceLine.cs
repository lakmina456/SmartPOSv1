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
    }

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

    public InvoiceLine Clone() => new(Product, Quantity) { UnitPrice = UnitPrice, Mrp = Mrp, Discount = Discount };

    private decimal RemoveTax(decimal amountWithTax) => Math.Round(amountWithTax / (1 + Product.TaxRate / 100m), 2);

    private void OnAmountsChanged()
    {
        OnPropertyChanged(nameof(GrossAmount));
        OnPropertyChanged(nameof(LineTotal));
        OnPropertyChanged(nameof(BasePrice));
        OnPropertyChanged(nameof(BaseTotal));
        OnPropertyChanged(nameof(TaxAmount));
    }
}
