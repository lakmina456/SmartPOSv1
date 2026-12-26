namespace SmartPOSv1.Models;

/// <summary>A tax in the Tax Manager (07_Items/0056). A tax structure is made of other taxes (GST@5 = CGST@2.5 + SGST@2.5).</summary>
public sealed record TaxDefinition(string Name, decimal Percent, bool IsStructure, int InState, IReadOnlyList<string> Parts)
{
    /// <summary>Tax Percent column: blank for a structure, as in the reference.</summary>
    public string PercentText => IsStructure ? "" : Percent.ToString("0.##");
    public string IsStructureText => IsStructure ? "Yes" : "No";
}

/// <summary>Taxes known to the app. GST rates are structures of equal CGST and SGST halves.</summary>
public static class TaxCatalog
{
    private static readonly List<TaxDefinition> Taxes = Build();
    public static IReadOnlyList<TaxDefinition> All => Taxes;

    private static List<TaxDefinition> Build()
    {
        var list = new List<TaxDefinition>();
        foreach (var half in new[] { 2.5m, 6m, 9m, 14m })
        {
            list.Add(new($"CGST@{half:0.##}", half, false, 1, []));
            list.Add(new($"SGST@{half:0.##}", half, false, 1, []));
        }
        foreach (var rate in new[] { 5m, 12m, 18m, 28m })
            list.Add(new($"GST@{rate:0.##}", rate, true, 1, [$"CGST@{rate / 2:0.##}", $"SGST@{rate / 2:0.##}"]));
        list.Add(new("Exempt", 0m, false, 1, []));
        list.Add(new("IGST@18", 18m, false, 0, []));
        list.Add(new("VAT", 5.5m, false, 1, [])); // a single-rate tax, as in the reference list (07_Items/0056)
        return list.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Name of the tax used for a rate: "Exempt" for 0, else the GST structure "GST@rate".</summary>
    public static string NameOf(decimal rate) => rate == 0 ? "Exempt" : $"GST@{rate:0.##}";

    public static TaxDefinition? Find(string name) =>
        All.FirstOrDefault(t => t.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>The tax's own percent: 0 for a structure (its parts carry the percent).</summary>
    public static decimal OwnPercentOf(decimal rate) => Find(NameOf(rate)) is { IsStructure: true } ? 0 : rate;

    /// <summary>Own percent of a named tax: 0 for a structure, else the rate.</summary>
    public static decimal OwnPercentOfName(string name, decimal rate) => Find(name) is { IsStructure: true } ? 0 : rate;

    /// <summary>Adds a tax made in the Tax Manager (Add Tax / Add Tax Structure).</summary>
    public static void Add(TaxDefinition tax)
    {
        if (Find(tax.Name) is not null) throw new InvalidOperationException($"A tax named {tax.Name} already exists.");
        Taxes.Add(tax);
        Taxes.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
    }

    /// <summary>Replaces a tax after Tax Manager > Edit (the caller checks that a used tax keeps its name and percent).</summary>
    public static void Replace(TaxDefinition old, TaxDefinition edited)
    {
        var index = Taxes.IndexOf(old);
        if (index < 0) throw new InvalidOperationException($"{old.Name} is not in the Tax Manager.");
        Taxes[index] = edited;
        Taxes.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
    }

    /// <summary>Deletes a tax that no item and no structure uses.</summary>
    public static void Remove(TaxDefinition tax, IEnumerable<Product> items)
    {
        if (items.Any(p => p.SalesTaxName == tax.Name || p.PurchaseTaxName == tax.Name))
            throw new InvalidOperationException($"{tax.Name} is used by items, so it cannot be deleted.");
        if (Taxes.Any(t => t.Parts.Contains(tax.Name)))
            throw new InvalidOperationException($"{tax.Name} is part of a tax structure, so it cannot be deleted.");
        Taxes.Remove(tax);
    }

    /// <summary>Replaces the in-memory tax list from the database (Phase 3 catalogue sync).</summary>
    public static void ReplaceAll(IEnumerable<TaxDefinition> taxes)
    {
        Taxes.Clear();
        Taxes.AddRange(taxes);
        Taxes.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
    }
}

/// <summary>An item category (Category Manager, 07_Items/0055).</summary>
public sealed class ItemCategory
{
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public string BarcodePrefix { get; set; } = "";
    public bool NotForPortal { get; set; }
    public int DisplayIndex { get; set; }
    public string NotForPortalText => NotForPortal ? "Yes" : "No";

    /// <summary>Categories have no picture of their own yet.</summary>
    public string PicturePath => "/Assets/Products/no_image.png";
    public override string ToString() => Name;
}

/// <summary>A measuring unit (Sales / Purchase Measuring Unit pickers).</summary>
public sealed record MeasuringUnit(string Name, string Description, int DecimalPlaces);

/// <summary>
/// One stock movement of one item in one warehouse (Manage Stock Transaction Ledger, 09_Stock/0070): an opening stock,
/// a purchase (GRN), a sale, a sales return, a stock transfer or a stock correction. Quantity is positive for stock in.
/// </summary>
public sealed record StockMove(DateTime Date, string ItemCode, decimal Quantity, string Narration)
{
    /// <summary>Warehouse the stock moved in or out of ("" = the item's default warehouse, older moves).</summary>
    public string Warehouse { get; init; } = "";

    /// <summary>Document Type column: OPENING STOCK, PURCHASE, SALES, SALES RETURN, STOCK TRANSFER, STOCK CORRECTION...</summary>
    public string DocumentType { get; init; } = "";

    /// <summary>Number of the document that moved the stock (GRN, invoice, transfer...).</summary>
    public string DocumentNumber { get; init; } = "";

    public decimal StockIn => Quantity > 0 ? Quantity : 0;
    public decimal StockOut => Quantity < 0 ? -Quantity : 0;
}
