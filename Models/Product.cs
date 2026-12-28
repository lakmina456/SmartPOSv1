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

    /// <summary>False for items added in Set-Up without a picture: grids then show the "no image" drawing.</summary>
    public bool HasPicture { get; init; } = true;

    /// <summary>A picture file picked in the item form (Add Picture); null for the built-in pack shots.</summary>
    public string? PictureFile { get; init; }

    /// <summary>Pack shot shown in Pictorial Billing and Item Manager (drawn by Assets/Toolbar/make_icons.py), or the picked file.</summary>
    public string PicturePath => PictureFile ?? (HasPicture ? $"/Assets/Products/{Code}.png" : "/Assets/Products/no_image.png");

    /// <summary>The item's value for a field of a category tree (Category Tree Manager's Available Fields).</summary>
    public string TreeField(string field) => field switch
    {
        "Brand" => Brand,
        "Type" => ItemType,
        "Unit" => Unit,
        "Supplier" => PreferredSupplier,
        _ => Category,
    };

    // ---- Item master fields (Set-Up > Items, 07_Items/0054) ----

    /// <summary>
    /// The Name typed in the item form. Name itself is the Item Unique Name that the item name template
    /// (Services/ItemNameTemplate, tutorial D675) builds from it; empty means Name was never built by a template.
    /// </summary>
    public string BaseName { get; init; } = "";

    /// <summary>The typed name: what the item form shows in Name and what [Name] stands for in a template.</summary>
    public string TypedName => BaseName.Length > 0 ? BaseName : Name;

    public string SearchCode { get; init; } = "";
    public string Brand { get; init; } = "";
    public string ItemType { get; init; } = "";
    public string GroupName { get; init; } = "";
    public string RegionalName { get; init; } = "";
    public string Hsn { get; init; } = "";
    public string Keywords { get; init; } = "";
    public string AccessoriesKeywords { get; init; } = "";
    public string Description { get; init; } = "";
    public string WebsiteDescription { get; init; } = "";
    public string PreferredSupplier { get; init; } = "";
    public int DisplayIndex { get; init; }

    /// <summary>Stock at or below this level lists under Manage Stock's "Show only items to be reordered" (0 = never).</summary>
    public decimal ReorderLevel { get; init; }
    public decimal MaxEshopQty { get; init; }

    /// <summary>Purchase tax rate. Defaults to the sales rate.</summary>
    public decimal PurchaseTaxRate { get; init; } = TaxRate;
    public bool PriceIncludesTax { get; init; } = true;
    public string PurchaseUnit { get; init; } = Unit;

    /// <summary>"1 Purchase unit is equal to : n Sales Units."</summary>
    public decimal SalesUnitsPerPurchaseUnit { get; init; } = 1;

    /// <summary>Last purchase price per purchase unit, tax included (as entered in the item form and on GRNs).</summary>
    public decimal LastPurchasePrice { get; init; } = Cost;

    /// <summary>Item Attributes check boxes. Only the ones the app acts on are read elsewhere.</summary>
    public ItemFlags Flags { get; init; } = ItemFlags.Default;

    public bool IsActive => Flags.HasFlag(ItemFlags.IsActive);
    /// <summary>A service item keeps no stock (tutorial D072): nothing moves it and it gives no stock warning.</summary>
    public bool IsServiceItem => Flags.HasFlag(ItemFlags.IsServiceItem);
    public bool UsesMeasuringDenomination => Flags.HasFlag(ItemFlags.UseMeasuringDenomination);
    public bool NotForSale => Flags.HasFlag(ItemFlags.NotForSale);

    /// <summary>Billing offers the item only when it is active and not marked Not For Sale.</summary>
    public bool IsSellable => IsActive && !NotForSale;

    /// <summary>Order the item was created in this session; 0 for the sample catalog. Newest items list first.</summary>
    public int CreatedOrder { get; init; }

    /// <summary>Tax picked in the Tax Manager for selling / purchasing; null means the GST structure of the rate.</summary>
    public string? SalesTaxLabel { get; init; }
    public string? PurchaseTaxLabel { get; init; }

    /// <summary>Tax names as the Tax Manager lists them (07_Items/0056): "GST@5", "VAT", or "Exempt".</summary>
    public string SalesTaxName => SalesTaxLabel ?? TaxCatalog.NameOf(TaxRate);
    public string PurchaseTaxName => PurchaseTaxLabel ?? TaxCatalog.NameOf(PurchaseTaxRate);

    /// <summary>
    /// Tax Percent columns of the Item Manager: a tax structure (GST = CGST + SGST) has no percent of its own, so it
    /// shows 0, as the GRN grid does (08_GRN_Purchase/0063).
    /// </summary>
    public decimal SalesTaxPercent => TaxCatalog.OwnPercentOfName(SalesTaxName, TaxRate);
    public decimal PurchaseTaxPercent => TaxCatalog.OwnPercentOfName(PurchaseTaxName, PurchaseTaxRate);

    /// <summary>Item Manager cells (07_Items/0058): blank for a tax structure, else the percent.</summary>
    public string SalesTaxPercentText => TaxCatalog.Find(SalesTaxName) is { IsStructure: true } ? "" : SalesTaxPercent.ToString("0.##");
    public string PurchaseTaxPercentText => TaxCatalog.Find(PurchaseTaxName) is { IsStructure: true } ? "" : PurchaseTaxPercent.ToString("0.##");

    /// <summary>Sales price before tax (the grey box of the item form).</summary>
    public decimal PriceBeforeTax => PriceIncludesTax ? Math.Round(Price / (1 + TaxRate / 100m), 2, MidpointRounding.AwayFromZero) : Price;

    public bool IsWeighed => Unit == "Kg";
    public string TaxName => TaxRate == 0 ? "Exempt" : $"GST {TaxRate:0.##}%";

    /// <summary>Components of the item's tax: GST is split equally into CGST and SGST; exempt items have one 0% line.</summary>
    public IReadOnlyList<(string Name, decimal Percent)> TaxComponents => TaxRate == 0
        ? [("Exempt", 0m)]
        : TaxCatalog.Find(SalesTaxName) is { IsStructure: false } single
            ? [(single.Name, TaxRate)]
            : [($"CGST {TaxRate / 2:0.##}", TaxRate / 2), ($"SGST {TaxRate / 2:0.##}", TaxRate / 2)];

    /// <summary>True when the tax has more than one component (grids then show "***" for the tax percent).</summary>
    public bool HasCompositeTax => TaxComponents.Count > 1;

    /// <summary>Tax Percent cell text: "***" for a composite tax (05_Test_Sale_Workflow/0030), else the rate.</summary>
    public string TaxPercentText => HasCompositeTax ? "***" : TaxRate.ToString("0.##");
}

/// <summary>Item Attributes of the item form (07_Items/0054). Default = Is Active, Is Purchased, Need To Print Barcode Sticker.</summary>
[Flags]
public enum ItemFlags
{
    None = 0,
    IsActive = 1 << 0,
    NotForSale = 1 << 1,
    IsPurchased = 1 << 2,
    IsServiceItem = 1 << 3,
    HasBom = 1 << 4,
    IsAutoMake = 1 << 5,
    IsAutoBreak = 1 << 6,
    IsSortable = 1 << 7,
    HasManualBatch = 1 << 8,
    HasAutoBatch = 1 << 9,
    IsGiftCard = 1 << 10,
    CreateTimeToken = 1 << 11,
    HasLabel = 1 << 12,
    PrintBarcodeSticker = 1 << 13,
    MeasuredAtSale = 1 << 14,
    UseMeasuringDenomination = 1 << 15,
    WeighingScale = 1 << 16,
    IsKit = 1 << 17,
    OnlyOnline = 1 << 18,
    NotOnline = 1 << 19,
    EshopWhenOutOfStock = 1 << 20,
    HasVariant = 1 << 21,
    Default = IsActive | IsPurchased | PrintBarcodeSticker,
}

/// <summary>One stock batch of an item (Select Item With Batch). Batches can carry their own price and MRP.</summary>
public sealed record ProductBatch(string BatchNo, DateTime? ExpiryDate, decimal SalesPrice, decimal Mrp, decimal Stock, decimal PurchasePrice)
{
    public bool IsExpired => ExpiryDate is { } date && date.Date < DateTime.Today;
}
