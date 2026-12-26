using System.Globalization;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>One component of a bill of material and how much of it one parent item takes.</summary>
public sealed record BomLine(string ComponentCode, decimal Quantity);

/// <summary>An item's bill of material (BOM Management, tutorial D320): its components and the making cost of one item.</summary>
public sealed record ItemBom(IReadOnlyList<BomLine> Lines, decimal Labour, decimal Packaging)
{
    public static ItemBom Empty { get; } = new([], 0, 0);
}

public sealed partial class StoreData
{
    private const string BomTable = "item_bom";

    public ItemBom BomOf(string code)
    {
        var rows = Table(BomTable).Where(r => r.Text("ItemCode") == code).ToList();
        if (rows.Count == 0) return ItemBom.Empty;
        var lines = rows.Where(r => _catalog.FindByCode(r.Text("ComponentCode")) is not null)
            .Select(r => new BomLine(r.Text("ComponentCode"), r.Number("Quantity"))).ToList();
        return new ItemBom(lines, rows[0].Number("Labour"), rows[0].Number("Packaging"));
    }

    /// <summary>The bill of material that moves stock: only while the item is marked HasBOM.</summary>
    public ItemBom ActiveBom(string code) =>
        _catalog.FindByCode(code) is { } item && item.Flags.HasFlag(ItemFlags.HasBom) ? BomOf(code) : ItemBom.Empty;

    /// <summary>An item whose bill of material holds this one, or null.</summary>
    public Product? BomUsing(string componentCode) =>
        Table(BomTable).Where(r => r.Text("ComponentCode") == componentCode)
            .Select(r => _catalog.FindByCode(r.Text("ItemCode"))).FirstOrDefault(p => p is not null);

    /// <summary>Replaces an item's bill of material. No lines removes it.</summary>
    public void SaveBom(string code, ItemBom bom, string functionality) => Post(functionality, "Could not save the bill of material.", () =>
    {
        if (bom.Lines.Any(l => l.Quantity <= 0)) throw new InvalidOperationException("Every component needs a quantity above zero.");
        if (bom.Lines.Any(l => l.ComponentCode == code)) throw new InvalidOperationException("An item cannot be a component of itself.");
        var table = Table(BomTable);
        var before = table.ToList();
        if (_posting) _undoSteps.Add(() => Restore(table, before));
        table.RemoveAll(r => r.Text("ItemCode") == code);
        foreach (var line in bom.Lines)
            AddRow(BomTable, ("ItemCode", code), ("ComponentCode", line.ComponentCode), ("Quantity", line.Quantity),
                ("Labour", bom.Labour), ("Packaging", bom.Packaging));
        PersistTables(BomTable);
    });

    // ================= Auto make and auto break =================

    /// <summary>
    /// Auto make: an item marked Is Auto Make is made from its components when a sale takes more of it than the
    /// warehouse has. Cancelling or deleting the invoice unmakes it (<see cref="CancelAutoMakeBreak"/>).
    /// </summary>
    private void AutoMake(SavedInvoice invoice, string warehouse, DateTime at)
    {
        foreach (var group in invoice.Lines.GroupBy(l => l.Product.Code))
        {
            if (AutoItem(group.Key, ItemFlags.IsAutoMake) is not { } item) continue;
            var shortBy = group.Sum(l => l.Quantity) - Math.Max(0, _catalog.StockIn(item.Code, warehouse));
            if (shortBy > 0)
                RecordMakeBreak("Make", item, shortBy, warehouse, invoice.SalesExecutive, $"Auto make for {invoice.Number}", at, invoice.Number, manual: false);
        }
    }

    /// <summary>Auto break: an item marked Is Auto Break is broken into its components as a GRN receives it.</summary>
    private void AutoBreak(Grn grn, string warehouse)
    {
        if (_seeding) return;
        foreach (var group in grn.Lines.Where(l => l.TotalQuantity > 0).GroupBy(l => l.Product.Code))
        {
            if (AutoItem(group.Key, ItemFlags.IsAutoBreak) is not { } item) continue;
            RecordMakeBreak("Break", item, group.Sum(l => l.SalesQuantity), warehouse, grn.ReceivingEmployee, $"Auto break for {grn.Number}",
                grn.Date, grn.Number, manual: false);
        }
    }

    private Product? AutoItem(string code, ItemFlags flag) =>
        _catalog.FindByCode(code) is { } item && item.Flags.HasFlag(flag) && ActiveBom(code).Lines.Count > 0 ? item : null;

    /// <summary>The automatic makes or breaks of a document that are still in force.</summary>
    private List<SetUpRecord> AutoMakeBreakOf(string type, string documentNumber) =>
        HiddenTable(HiddenTables.MakeBreak).Where(r => !r.Flag("IsManualMake") && !r.Flag("IsCancelled") && r.Text("Type") == type
            && r.Text("InvoiceIdNumber") == documentNumber).ToList();

    private void CancelAutoMakeBreak(string type, string documentNumber, DateTime at)
    {
        foreach (var row in AutoMakeBreakOf(type, documentNumber)) CancelMakeBreak(row, at);
    }

    /// <summary>Refuses to take back an automatic break when some of its components have left the warehouse.</summary>
    private void CheckCanUnbreak(string documentNumber, string warehouse)
    {
        var parts = AutoMakeBreakOf("Break", documentNumber).SelectMany(ComponentsOf)
            .GroupBy(c => c.ComponentCode).Select(g => (Code: g.Key, Quantity: g.Sum(c => c.Quantity)));
        foreach (var (code, quantity) in parts)
            if (_catalog.FindByCode(code) is { } part && _catalog.StockIn(code, warehouse) < quantity)
                throw new InvalidOperationException($"{part.Name} from {documentNumber} has already been sold, so the GRN cannot be deleted.");
    }

    /// <summary>The components a make or break moved, kept on its record as "code=quantity;..." totals.</summary>
    private static IEnumerable<BomLine> ComponentsOf(SetUpRecord row) =>
        row.Text("Components").Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('='))
            .Select(pair => new BomLine(pair[0], decimal.Parse(pair[1], CultureInfo.InvariantCulture)));

    private static string ComponentsText(IEnumerable<BomLine> parts) =>
        string.Join(";", parts.Select(p => $"{p.ComponentCode}={p.Quantity.ToString(CultureInfo.InvariantCulture)}"));
}
