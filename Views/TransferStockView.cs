using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up > Transfer Stock (09_Stock/0074 opened, 0080 after the test transfer is saved): every stock transfer and
/// stock correction, newest first, with the four "Show Only" filters. Add opens Warehouse To Warehouse Stock Transfer
/// (0075); View shows a saved document's items, or continues a held one; Delete removes a held document (a saved one
/// has moved stock). Tile tooltips are not shown in the reference: they are guesses (reports/stock-gap-list.md).
/// Measured on 0080 (1019 px screenshot, 1 px ≈ 1.89 WPF units).
/// </summary>
public sealed class TransferStockView : RecordManagerView
{
    private readonly SetUpContext _context;
    private readonly CheckBox _transfer, _correction, _dump, _request;

    public TransferStockView(SetUpContext context) : base(context.Store, isPicker: false)
    {
        _context = context;
        Register = context.Register;
        UseRights(add: "Stock Transfer - Add", open: "Stock Transfer - View", delete: "Stock Transfer - Delete");
        AddTile("im_add", "Add Stock Transfer (Insert)", (_, _) => Add(), right: "Stock Transfer - Add");
        AddTile("sim_view", "View Stock Transfer (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true, right: "Stock Transfer - View");
        AddTile("ts_export_list", "Export Stock Transfers To Excel", Export_Click);
        AddTile("sim_delete", "Delete Stock Transfer (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Stock Transfer - Delete");
        AddGap();
        AddTile("ts_request", "Add Stock Transfer Request", null);
        AddTile("ts_receive", "Receive Stock Transfer Request", null, enabled: r => r is StockDocument { Type: StockDocumentType.TransferRequest });
        AddTile("ts_dump", "Add Dump Stock", null);
        AddGap();
        AddTile("ts_held", "Continue Held Stock Transfer", (_, _) => ContinueHeld(), enabled: r => r is StockDocument { Status: StockDocumentStatus.Held }, right: "Stock Transfer - Add");
        AddTile("ts_import", "Import Stock Transfer From Excel", null);
        AddTile("ts_export_items", "Export Stock Transfer Items To Excel", ExportItems_Click);
        AddGap();
        AddTile("ts_container", "Container Transfer / Driver Details", (_, _) => Driver(), needsRow: true);

        var row1 = AddFilterRow();
        _transfer = AddCheck(row1, "Show Only Stock Transfer", width: 165);
        _dump = AddCheck(row1, "Show Only Dump Stock Correction");
        var row2 = AddFilterRow();
        _correction = AddCheck(row2, "Show Only Stock Correction", width: 165);
        _request = AddCheck(row2, "Show Only Stock Transfer Request");

        AddColumn("Number", "Number");
        AddColumn("From Warehouse", "FromWarehouse");
        AddColumn("To Warehouse", "ToWarehouse");
        AddColumn("Employee", "Employee");
        AddColumn("Comment", "Comment");
        AddColumn("Stock Transfer Type", "TypeText");
        AddColumn("Date", "Date", format: "dd/MM/yyyy hh:mm tt", sorted: System.ComponentModel.ListSortDirection.Descending);
        AddColumn("Status", "StatusText");
        AddColumn("Is Container Transfer", "IsContainerTransferText");
        AddColumn("Driver Name", "DriverName");
        Reload();
    }

    protected override string Title => "Transfer Stock";

    protected override IEnumerable<object> LoadRows()
    {
        var any = _transfer.IsChecked == true || _correction.IsChecked == true || _dump.IsChecked == true || _request.IsChecked == true;
        return Store.StockDocuments
            .Where(d => !any
                        || (_transfer.IsChecked == true && d.Type == StockDocumentType.StockTransfer)
                        || (_correction.IsChecked == true && d.Type == StockDocumentType.StockCorrection)
                        || (_dump.IsChecked == true && d.Type == StockDocumentType.DumpStock)
                        || (_request.IsChecked == true && d.Type == StockDocumentType.TransferRequest))
            .OrderByDescending(d => d.Date);
    }

    protected override string SearchTextOf(object row)
    {
        var d = (StockDocument)row;
        return $"{d.Number} {d.FromWarehouse} {d.ToWarehouse} {d.Employee} {d.Comment} {d.TypeText} {d.DriverName}";
    }

    protected override void ResetFilters() => _transfer.IsChecked = _correction.IsChecked = _dump.IsChecked = _request.IsChecked = false;

    protected override void Add()
    {
        var location = CurrentLocation;
        var window = new StockDocumentWindow(_context, StockDocumentType.StockTransfer, location, Store.DefaultWarehouseOf(location), []) { Owner = Owner };
        if (window.ShowDialog() == true && window.Saved is { } saved) AfterSave(saved);
    }

    protected override void Open(object row)
    {
        var doc = (StockDocument)row;
        if (doc.Status == StockDocumentStatus.Held)
        {
            if (Access.Allows(Owner, Store, "Stock Transfer - Add")) ContinueHeld();
            return;
        }
        ShowList(doc.Type == StockDocumentType.StockCorrection ? "View Stock Correction" : "View Stock Transfer",
            $"{doc.Number}  ·  {doc.Date:dd/MM/yyyy hh:mm tt}  ·  {doc.FromWarehouse} to {doc.ToWarehouse}  ·  {doc.Employee}" +
            (doc.Comment.Length > 0 ? $"  ·  {doc.Comment}" : ""),
            doc.Type == StockDocumentType.StockCorrection
                ?
                [
                    new ReportColumn("S No.", "SerialNo", 50, true), new ReportColumn("Barcode", "Barcode", 100),
                    new ReportColumn("Item Name", "ItemName", 220), new ReportColumn("System Stock", "SystemStock", 100, true, "0.###"),
                    new ReportColumn("Actual Stock", "Quantity", 100, true, "0.###"), new ReportColumn("Missing Stock", "MissingStock", 100, true, "0.###"),
                    new ReportColumn("Sales Measuring Unit", "Unit", 120),
                ]
                :
                [
                    new ReportColumn("S No.", "SerialNo", 50, true), new ReportColumn("Barcode", "Barcode", 100),
                    new ReportColumn("Item Name", "ItemName", 220), new ReportColumn("Transfer Qty / Weight", "Quantity", 130, true, "0.###"),
                    new ReportColumn("Sales Measuring Unit", "Unit", 120), new ReportColumn("Note", "Note", 160),
                ],
            doc.Lines);
    }

    private void ContinueHeld()
    {
        if (Selected is not StockDocument { Status: StockDocumentStatus.Held } held) return;
        var location = Store.LocationNamed(held.BusinessLocation);
        var window = new StockDocumentWindow(_context, held.Type, location, Store.FindWarehouse(held.FromWarehouse), [], held) { Owner = Owner };
        if (window.ShowDialog() == true && window.Saved is { } saved) AfterSave(saved);
    }

    private void AfterSave(StockDocument saved)
    {
        _context.Messages.Add($"{(saved.Type == StockDocumentType.StockCorrection ? "Stock correction" : "Stock transfer")} {saved.Number} {saved.StatusText.ToLowerInvariant()}.");
        ResetFilters();
        Reload(saved);
    }

    protected override void Delete(object row)
    {
        var doc = (StockDocument)row;
        try
        {
            if (doc.Status == StockDocumentStatus.Saved) Store.DeleteStockDocument(doc); // throws with the reason
            if (!MessageWindow.Confirm(Owner, "Delete", $"Delete held document {doc.Number}?")) return;
            Store.DeleteStockDocument(doc);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete", ex.Message);
            return;
        }
        Reload();
    }

    private void Driver()
    {
        if (Selected is not StockDocument doc) return;
        var form = new DetailFormWindow("Container Transfer",
        [
            new DetailSection(null, 0,
                new DetailField("number", "Number", doc.Number, DetailKind.Label),
                new DetailField("container", "Is Container Transfer", doc.IsContainerTransfer.ToString(), DetailKind.Check),
                new DetailField("driver", "Driver Name", doc.DriverName) { BoxWidth = 200 }),
        ]) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        try { Store.SetStockDocumentDriver(doc, form.Checked("container"), form.Text("driver")); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Container Transfer", ex.Message); }
        Reload(doc);
    }

    private void Export_Click(object sender, RoutedEventArgs e) =>
        CsvExport.Save(Owner, "Export Stock Transfers", "StockTransfers.csv",
        [
            new ReportColumn("Number", "Number", 0), new ReportColumn("From Warehouse", "FromWarehouse", 0),
            new ReportColumn("To Warehouse", "ToWarehouse", 0), new ReportColumn("Employee", "Employee", 0),
            new ReportColumn("Comment", "Comment", 0), new ReportColumn("Stock Transfer Type", "TypeText", 0),
            new ReportColumn("Date", "Date", 0, Format: "dd/MM/yyyy HH:mm"), new ReportColumn("Status", "StatusText", 0),
            new ReportColumn("Is Container Transfer", "IsContainerTransferText", 0), new ReportColumn("Driver Name", "DriverName", 0),
        ], Rows);

    private void ExportItems_Click(object sender, RoutedEventArgs e) =>
        CsvExport.Save(Owner, "Export Stock Transfer Items", "StockTransferItems.csv",
        [
            new ReportColumn("Number", "Number", 0), new ReportColumn("Barcode", "Barcode", 0), new ReportColumn("Item Name", "ItemName", 0),
            new ReportColumn("Quantity", "Quantity", 0, true, "0.###"), new ReportColumn("Unit", "Unit", 0),
            new ReportColumn("From Warehouse", "From", 0), new ReportColumn("To Warehouse", "To", 0),
        ], Rows.Cast<StockDocument>().SelectMany(d => d.Lines.Select(l => new
            { d.Number, l.Barcode, l.ItemName, l.Quantity, l.Unit, From = d.FromWarehouse, To = d.ToWarehouse })).ToList());
}
