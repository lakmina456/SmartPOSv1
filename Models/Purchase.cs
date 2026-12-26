using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Models;

/// <summary>A supplier (Supplier Management, 08_GRN_Purchase/0064).</summary>
public sealed class Supplier
{
    public required string Code { get; init; }
    public required string Name { get; set; }
    public string SearchCode { get; set; } = "";
    public string VatNo { get; set; } = "";
    public string CstNo { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string City { get; set; } = "";
    public int PaymentTermsDays { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Money paid to the supplier in advance and not yet used on a GRN.</summary>
    public decimal AdvanceAmount { get; set; }

    // ---- Supplier Information (12_Suppliers_Payments/0088) ----
    public string TinNo { get; set; } = "";
    public string PanNo { get; set; } = "";
    public string GstNo { get; set; } = "";
    public bool IsPreferred { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Fax { get; set; } = "";
    public string Website { get; set; } = "";
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "Sri Lanka";
    public string Zip { get; set; } = "";
    public decimal OpeningBalance { get; set; }
    public string DisplayName { get; set; } = "";

    /// <summary>Amounts owed to the supplier outside GRNs (Make Payment "Other Pending Amount").</summary>
    public decimal OtherPendingAmount { get; set; }

    public string IsPreferredText => IsPreferred ? "Yes" : "No";
    public string IsActiveText => IsActive ? "Yes" : "No";
    public string PaymentTermsText => PaymentTermsDays == 0 ? "" : $"{PaymentTermsDays} Days";

    public string PicturePath => "/Assets/Customers/person.png";
    public override string ToString() => Name;
}

/// <summary>Where a GRN stands: saved (stock received), held for later, or saved as a draft.</summary>
public enum GrnStatus { Saved, Held, Draft }

/// <summary>A goods received note: stock bought from a supplier (08_GRN_Purchase/0062-0067).</summary>
public sealed class Grn
{
    public required string Number { get; init; }
    public DateTime Date { get; set; }
    public DateTime ReceivedOn { get; set; }
    public required string BusinessLocation { get; set; }
    public string Warehouse { get; set; } = "";
    public Supplier? Supplier { get; set; }
    public string SupplierInvoiceNumber { get; set; } = "";
    public DateTime? SupplierInvoiceDate { get; set; }
    public int PaymentTermsDays { get; set; }
    public string ReceivingEmployee { get; set; } = "";
    public string Note { get; set; } = "";
    public List<GrnLine> Lines { get; set; } = [];
    public decimal InvoiceDiscountAmount { get; set; }
    public decimal AdditionalCharges { get; set; }
    public decimal RoundOff { get; set; }

    /// <summary>"Discount Amount" under the totals: comes off what is paid, not off the items' purchase price (General Settings).</summary>
    public decimal PaymentDiscount { get; set; }

    /// <summary>
    /// The charges stay out of the totals, as in the original (seen live, E-155). They are owed to the supplier only when
    /// <see cref="ChargesToSupplier"/> is ticked (tutorial D068). False only on a GRN saved before E-155 without the setting
    /// "Allow to Pay Additional Charges in GRN to Supplier": its total and account entries include them.
    /// </summary>
    public bool ChargesSeparate { get; set; } = true;
    public bool ChargesToSupplier { get; set; }
    public decimal SupplierCharges => ChargesSeparate && ChargesToSupplier ? AdditionalCharges : 0;
    public decimal SupplierAdvanceUsed { get; set; }
    public bool IsPaymentByCash { get; set; }
    public string CashRegister { get; set; } = "";
    public GrnStatus Status { get; set; } = GrnStatus.Saved;
    public decimal PaidAmount { get; set; }

    public decimal SubTotalBeforeTax => Lines.Sum(l => l.SubTotalBeforeTax);
    public decimal TotalTax => Lines.Sum(l => l.TotalTax);
    public decimal SubTotal => Lines.Sum(l => l.SubTotalAfterTax);
    public decimal TotalAmount => SubTotal - InvoiceDiscountAmount + (ChargesSeparate ? 0 : AdditionalCharges) + RoundOff;
    public decimal GrandTotal => TotalAmount - PaymentDiscount - SupplierAdvanceUsed;
    /// <summary>"Total Credit Amount To Supplier": the grand total and the charges the supplier is to be paid.</summary>
    public decimal Payable => GrandTotal + SupplierCharges;
    public decimal PendingAmount => Status == GrnStatus.Saved ? Math.Max(0, Payable - PaidAmount) : 0;

    // ---- GRN Manager columns (08_GRN_Purchase/0061) ----
    public int Age => Math.Max(0, (DateTime.Today - Date.Date).Days);
    public string IsPaymentByCashText => IsPaymentByCash ? "Yes" : "No";
    public string StatusText => Status.ToString();
    public string SupplierName => Supplier?.Name ?? "";
    public string PaymentStatus => Status != GrnStatus.Saved ? "" : PendingAmount == 0 ? "Cleared" : PaidAmount > 0 ? "Partial" : "Pending";
    public decimal NumberOfPackages => Lines.Sum(l => l.Quantity);
    public DateTime? DueDate => Status == GrnStatus.Saved ? Date.Date.AddDays(PaymentTermsDays) : null;
}

/// <summary>
/// One item on a GRN. Prices are per purchase unit. Line maths, checked against 08_GRN_Purchase/0063 and 0065
/// (purchase price 40.00 tax included, GST 5%, 20 units):
/// unit before tax 38.10, unit after tax 40.01, sub total before tax 762.00, tax 38.10, sub total 800.10,
/// markup 24.98%, margin 19.99% (against the sales price before tax, 50 / 1.05).
/// </summary>
public sealed class GrnLine : ObservableObject
{
    private int _serialNo;
    private decimal _quantity;
    private decimal _freeQuantity;
    private decimal _unitPriceBeforeTax;
    private decimal _itemDiscountPercent;
    private decimal _invoiceDiscountPercent;
    private decimal _salesPrice;
    private decimal _mrp;
    private decimal _chargesShare;
    private decimal _taxRate;
    private string? _taxLabel;

    public GrnLine(Product product, decimal quantity)
    {
        Product = product;
        _quantity = quantity;
        TaxRate = product.PurchaseTaxRate;
        TaxLabel = product.PurchaseTaxLabel;
        _unitPriceBeforeTax = Round(product.PriceIncludesTax ? product.LastPurchasePrice / (1 + TaxRate / 100m) : product.LastPurchasePrice);
        _salesPrice = product.Price;
        _mrp = product.Mrp;
    }

    public Product Product { get; set; }

    public decimal TaxRate
    {
        get => _taxRate;
        set
        {
            if (!SetProperty(ref _taxRate, value)) return;
            Changed();
            OnPropertyChanged(nameof(TaxName));
            OnPropertyChanged(nameof(TaxPercent));
        }
    }

    /// <summary>Tax picked for the line in the Tax Manager; null means the GST structure of the rate.</summary>
    public string? TaxLabel
    {
        get => _taxLabel;
        set
        {
            if (!SetProperty(ref _taxLabel, value)) return;
            OnPropertyChanged(nameof(TaxName));
            OnPropertyChanged(nameof(TaxPercent));
        }
    }
    public string TaxName => TaxLabel ?? TaxCatalog.NameOf(TaxRate);
    public decimal TaxPercent => TaxCatalog.OwnPercentOfName(TaxName, TaxRate);
    public string Barcode => Product.Barcode;
    public string ItemName => Product.Name;
    public string MeasuringUnit => Product.PurchaseUnit;

    public int SerialNo { get => _serialNo; set => SetProperty(ref _serialNo, value); }

    public decimal Quantity { get => _quantity; set { if (SetProperty(ref _quantity, Math.Max(0, value))) Changed(); } }

    /// <summary>Received Free Qty/Weight: units received free. They add to stock but not to the amounts.</summary>
    public decimal FreeQuantity { get => _freeQuantity; set { if (SetProperty(ref _freeQuantity, Math.Max(0, value))) Changed(); } }

    /// <summary>Total Qty/Weight = paid + free.</summary>
    public decimal TotalQuantity => Quantity + FreeQuantity;

    public decimal UnitPriceBeforeTax { get => _unitPriceBeforeTax; set { if (SetProperty(ref _unitPriceBeforeTax, Math.Max(0, Round(value)))) Changed(); } }

    public decimal ItemDiscountPercent
    {
        get => _itemDiscountPercent;
        set { if (SetProperty(ref _itemDiscountPercent, Math.Clamp(value, 0, 100))) Changed(); }
    }

    /// <summary>Share of a discount on the total before tax, as a percent of this line (set by Apply Discount).</summary>
    public decimal InvoiceDiscountPercent
    {
        get => _invoiceDiscountPercent;
        set { if (SetProperty(ref _invoiceDiscountPercent, Math.Clamp(value, 0, 100))) Changed(); }
    }

    /// <summary>Share of Additional Charges per unit, when "Apply For Effective Price" is ticked.</summary>
    public decimal ChargesSharePerUnit { get => _chargesShare; set { if (SetProperty(ref _chargesShare, value)) Changed(); } }

    public decimal SalesPrice { get => _salesPrice; set { if (SetProperty(ref _salesPrice, Math.Max(0, value))) Changed(); } }
    public decimal Mrp { get => _mrp; set => SetProperty(ref _mrp, Math.Max(0, value)); }

    public decimal SubTotalBeforeTax
    {
        get
        {
            var gross = UnitPriceBeforeTax * Quantity;
            var afterItem = gross - gross * ItemDiscountPercent / 100m;
            return Round(afterItem - afterItem * InvoiceDiscountPercent / 100m);
        }
    }

    public decimal TotalTax => Round(SubTotalBeforeTax * TaxRate / 100m);
    public decimal UnitPriceAfterTax => Round(UnitPriceBeforeTax * (1 + TaxRate / 100m));
    public decimal SubTotalAfterTax => SubTotalBeforeTax + TotalTax;

    /// <summary>What one unit really costs, tax included, after discounts (and charges when applied).</summary>
    public decimal EffectiveRate
    {
        get => Quantity == 0 ? UnitPriceAfterTax : Round(SubTotalAfterTax / Quantity + ChargesSharePerUnit);
        set
        {
            // Typing the effective rate works the unit price back out of it.
            var factor = (1 - ItemDiscountPercent / 100m) * (1 - InvoiceDiscountPercent / 100m) * (1 + TaxRate / 100m);
            if (factor > 0) UnitPriceBeforeTax = (value - ChargesSharePerUnit) / factor;
        }
    }

    private decimal EffectiveBeforeTax => Quantity == 0 ? UnitPriceBeforeTax : SubTotalBeforeTax / Quantity;
    private decimal SalesBeforeTax => Product.PriceIncludesTax ? SalesPrice / (1 + Product.TaxRate / 100m) : SalesPrice;

    public decimal MarkupPercent => EffectiveBeforeTax == 0 ? 0 : Round((SalesBeforeTax - EffectiveBeforeTax) / EffectiveBeforeTax * 100m);
    public decimal MarginPercent => SalesBeforeTax == 0 ? 0 : Round((SalesBeforeTax - EffectiveBeforeTax) / SalesBeforeTax * 100m);

    /// <summary>Quantity in sales units (paid and free), added to stock when the GRN is saved.</summary>
    public decimal SalesQuantity => TotalQuantity * Product.SalesUnitsPerPurchaseUnit;

    /// <summary>Purchase price kept on the item (tax included, like the item form's Last Purchase Unit Price).</summary>
    public decimal PurchasePriceForItem => Quantity == 0 ? UnitPriceAfterTax : Round(SubTotalAfterTax / Quantity);

    public GrnLine Copy() => new(Product, Quantity)
    {
        _freeQuantity = _freeQuantity,
        TaxRate = TaxRate,
        TaxLabel = TaxLabel,
        _unitPriceBeforeTax = _unitPriceBeforeTax,
        _itemDiscountPercent = _itemDiscountPercent,
        _invoiceDiscountPercent = _invoiceDiscountPercent,
        _salesPrice = _salesPrice,
        _mrp = _mrp,
        _chargesShare = _chargesShare,
    };

    private void Changed()
    {
        OnPropertyChanged(nameof(TotalQuantity));
        OnPropertyChanged(nameof(SubTotalBeforeTax));
        OnPropertyChanged(nameof(TotalTax));
        OnPropertyChanged(nameof(UnitPriceAfterTax));
        OnPropertyChanged(nameof(SubTotalAfterTax));
        OnPropertyChanged(nameof(EffectiveRate));
        OnPropertyChanged(nameof(MarkupPercent));
        OnPropertyChanged(nameof(MarginPercent));
    }

    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

/// <summary>
/// A payment made to a supplier (Make Payments, 12_Suppliers_Payments/0089, 0090). A cash GRN creates one
/// automatically. Allocations say how much of it went to each GRN; what is left over is an advance.
/// </summary>
public sealed record SupplierPayment(string Number, DateTime Date, Supplier Supplier, decimal Amount, string Mode,
    string CashRegister, string Narration)
{
    /// <summary>GRN number and the amount of this payment that cleared it.</summary>
    public IReadOnlyList<(string GrnNumber, decimal Amount)> Allocations { get; init; } = [];

    /// <summary>Part of the payment kept as the supplier's advance.</summary>
    public decimal AdvanceAmount { get; init; }

    /// <summary>Part of the payment taken from the supplier's advance: no money moved for it.</summary>
    public decimal AdvanceUsed { get; init; }

    /// <summary>Cash, cheque or transfer that really left the shop.</summary>
    public decimal MoneyPaid => Amount - AdvanceUsed;

    /// <summary>Part of the payment that cleared the supplier's other pending amount.</summary>
    public decimal OtherPendingCleared { get; init; }

    public string Creator { get; init; } = "Admin";
    public string BusinessLocation { get; set; } = "";
    public string ChequeNumber { get; init; } = "";
    public string BankName { get; init; } = "";

    // ---- Make Payments columns (0089) ----
    public string SupplierName => Supplier.Name;
    public string Note => Narration;
}
