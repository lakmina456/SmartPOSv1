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

    /// <summary>The measuring denomination that makes up <see cref="Quantity"/> (<see cref="MeasuringDenomination.ToText"/>), else "".</summary>
    public string Denominations { get; set; } = "";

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
    /// <remarks>Reads the whole discount of the line; writing sets the part given by hand, the offer part stays.</remarks>
    public decimal Discount
    {
        get => _discount + _offerDiscount;
        set { if (SetProperty(ref _discount, value)) OnAmountsChanged(); }
    }

    /// <summary>The discount given by hand (spot, manual, coupon).</summary>
    public decimal ManualDiscount => _discount;

    private decimal _offerDiscount;

    /// <summary>The discount an offer gave (Services/OfferEngine); set it before <see cref="OfferName"/> is read.</summary>
    public decimal OfferDiscount
    {
        get => _offerDiscount;
        set
        {
            if (!SetProperty(ref _offerDiscount, value)) return;
            OnPropertyChanged(nameof(Discount));
            OnAmountsChanged();
        }
    }

    public string OfferName { get; set; } = "";

    private string _note = "";

    /// <summary>Add Invoice Item Note (tutorial D074), or empty.</summary>
    public string Note
    {
        get => _note;
        set { if (SetProperty(ref _note, value)) OnPropertyChanged(nameof(NoteTip)); }
    }

    /// <summary>The note as the S No. cell's tooltip; null shows none.</summary>
    public string? NoteTip => Note.Length > 0 ? Note : null;

    /// <summary>Add Labels (tutorial D144): the label numbers (serial / IMEI) of the pieces on this line, one per row.</summary>
    public string Labels { get; set; } = "";

    public IReadOnlyList<string> LabelList => Labels.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Why the manual discount was given (tutorial D005), or empty.</summary>
    public string DiscountNote { get; set; } = "";

    private decimal? _taxRateOverride;

    /// <summary>
    /// Set-Up > Tax Management: the business location's own percent for the item's sales tax, or null to use the
    /// item's rate. Prices include tax, so the override changes the tax inside the price, not the price.
    /// </summary>
    public decimal? TaxRateOverride
    {
        get => _taxRateOverride;
        set { if (SetProperty(ref _taxRateOverride, value)) OnAmountsChanged(); }
    }

    /// <summary>Tax percent this line is worked out with.</summary>
    public decimal TaxRate => _taxRateOverride ?? Product.TaxRate;

    private string? _taxNameOverride;

    /// <summary>The tax picked for this line by Change Sales Tax, or null for the item's own.</summary>
    public string? TaxNameOverride
    {
        get => _taxNameOverride;
        set { if (SetProperty(ref _taxNameOverride, value)) OnAmountsChanged(); }
    }

    public string TaxName => _taxNameOverride ?? Product.TaxName;

    /// <summary>Tax Percent cell: "***" for a tax of more than one part.</summary>
    public string TaxPercentText => TaxBreakdown().Count > 1 ? "***" : TaxRate.ToString("0.##");

    /// <summary>The price that keeps the price before tax at another tax percent.</summary>
    public decimal PriceWithRate(decimal rate) => Math.Round(BasePrice * (1 + rate / 100m), 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Taxes this line, and only it, at another rate (Edit Tax, Change Sales Tax: tutorials D406, D171). The price
    /// before tax stays, so the price moves. A name picks another tax definition.
    /// </summary>
    public void SetTax(decimal rate, string? name = null)
    {
        var price = PriceWithRate(rate);
        if (name is not null) TaxNameOverride = name;
        TaxRateOverride = rate;
        UnitPrice = price;
        if (ManualDiscount > GrossAmount) Discount = GrossAmount;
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
        if (_taxNameOverride is { } picked)
        {
            var tax = TaxCatalog.Find(picked);
            parts = tax is { IsStructure: true, Parts.Count: > 0, Percent: > 0 }
                ? tax.Parts.Select(p => (p, Math.Round((TaxCatalog.Find(p)?.Percent ?? 0) * TaxRate / tax.Percent, 4))).ToList()
                : [(picked, TaxRate)];
        }
        else if (_taxRateOverride is { } rate)
            parts = Product.TaxRate > 0 && parts.Count > 0
                ? parts.Select(p => (p.Name, Math.Round(p.Percent * rate / Product.TaxRate, 4))).ToList()
                : [(Product.SalesTaxName, rate)];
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

    /// <summary>Item Sales Executive of this line (Invoice Settings > item level panel; guide D128), or empty.</summary>
    public string SalesExecutive { get => _salesExecutive; set => SetProperty(ref _salesExecutive, value); }
    private string _salesExecutive = "";

    /// <summary>That executive's commission on this line, worked out when the invoice is saved.</summary>
    public decimal SalesCommission { get; set; }

    public InvoiceLine Clone() =>
        new(Product, Quantity) { UnitPrice = UnitPrice, Mrp = Mrp, Discount = ManualDiscount, OfferDiscount = OfferDiscount, OfferName = OfferName, BatchNo = BatchNo, ExpiryDate = ExpiryDate, CatalogPrice = CatalogPrice, TaxRateOverride = TaxRateOverride, TaxNameOverride = TaxNameOverride, Denominations = Denominations, DiscountNote = DiscountNote, Note = Note, Labels = Labels, SalesExecutive = SalesExecutive, SalesCommission = SalesCommission };

    private decimal RemoveTax(decimal amountWithTax) => Math.Round(amountWithTax / (1 + TaxRate / 100m), 2);

    private void OnAmountsChanged()
    {
        OnPropertyChanged(nameof(GrossAmount));
        OnPropertyChanged(nameof(LineTotal));
        OnPropertyChanged(nameof(BasePrice));
        OnPropertyChanged(nameof(BaseTotal));
        OnPropertyChanged(nameof(TaxAmount));
        OnPropertyChanged(nameof(UnitTaxAmount));
        OnPropertyChanged(nameof(TaxName));
        OnPropertyChanged(nameof(TaxPercentText));
    }
}
