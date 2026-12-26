using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One batch row of the Item Batch Manager. A batch received on a GRN is named after the GRN, which gives its supplier and date.</summary>
public sealed record BatchRow(ProductBatch Batch, string Unit, string Supplier, DateTime? CreatedOn)
{
    public string BatchNo => Batch.BatchNo;
    public decimal Stock => Batch.Stock;
    public DateTime? ExpiryDate => Batch.ExpiryDate;
    public decimal SalesPrice => Batch.SalesPrice;
    public decimal Mrp => Batch.Mrp;
    /// <summary>SmartPOS does not record a manufacturing date yet; the column stays empty.</summary>
    public DateTime? ManufacturingDate => null;
}

/// <summary>
/// Item Batch Manager (tutorial D666), opened by Show Batch Detail on Set-Up > Items for a batch item. Lists the item's batches,
/// filtered by creation date and zero stock, with Update / View / Delete and the batch's sales, return and purchase history.
/// </summary>
public partial class ItemBatchManagerWindow : DialogBase
{
    private readonly SetUpContext _context;
    private Product _item;
    private List<BatchRow> _rows = [];
    private string _search = "";
    private bool _ready;

    public ItemBatchManagerWindow(SetUpContext context, Product item)
    {
        InitializeComponent();
        Access.HideDenied(this, context.Store);
        _context = context;
        _item = item;
        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        ShowItem();
        _ready = true;
        Reload();
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => FocusGrid(BatchGrid);
    }

    private ProductCatalog Catalog => _context.Catalog;
    private BatchRow? Selected => BatchGrid.SelectedItem as BatchRow;

    protected override void Accept() => DialogResult = true;

    private void ShowItem()
    {
        BarcodeBox.Text = _item.Barcode;
        NameBox.Text = _item.Name;
        CodeBox.Text = _item.SearchCode;
    }

    private void Reload(string? keep = null)
    {
        if (!_ready) return;
        var grns = _context.Store.Grns.ToDictionary(g => g.Number, g => g);
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date;
        _rows = Catalog.BatchesOf(_item)
            .Select(b => grns.TryGetValue(b.BatchNo, out var g) ? new BatchRow(b, _item.Unit, g.SupplierName, g.Date) : new BatchRow(b, _item.Unit, "", null))
            .Where(r => ZeroCheck.IsChecked == true || r.Stock != 0)
            .Where(r => CreationDateCheck.IsChecked != true || (r.CreatedOn is { } d && d.Date >= from && d.Date <= to))
            .Where(r => _search.Length == 0 || $"{r.BatchNo} {r.Supplier}".Contains(_search, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.ExpiryDate ?? DateTime.MaxValue).ToList();
        BatchGrid.ItemsSource = _rows;
        BatchGrid.SelectedItem = _rows.FirstOrDefault(r => r.BatchNo == keep) ?? _rows.FirstOrDefault();
        RecordsText.Text = $"Total Records : {_rows.Count}";
        UpdateTiles();
    }

    private void UpdateTiles() =>
        UpdateTile.IsEnabled = ViewTile.IsEnabled = DeleteTile.IsEnabled = SalesTile.IsEnabled = ReturnsTile.IsEnabled =
            PurchaseTile.IsEnabled = PurchaseReturnTile.IsEnabled = Selected is not null;

    private void BatchGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();
    private void BatchGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => View_Click(sender, e);
    private void Filter_Click(object sender, RoutedEventArgs e) => Reload(Selected?.BatchNo);
    private void Filter_Changed(object? sender, SelectionChangedEventArgs e) => Reload(Selected?.BatchNo);

    /// <summary>Barcode / Item Name / Search Code + Enter: switches to that item when it is a batch item.</summary>
    private void ItemBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var text = ((TextBox)sender).Text.Trim();
        var found = ReferenceEquals(sender, BarcodeBox) ? Catalog.FindByBarcode(text)
            : Catalog.Search(text, includeNotForSale: true).FirstOrDefault();
        SwitchTo(found, text);
    }

    private void PickItem_Click(object sender, RoutedEventArgs e)
    {
        var batchItems = Catalog.All().Where(Catalog.IsBatchItem).OrderBy(p => p.Name).ToList();
        var picker = new PickerWindow("Batch Items",
            [new ReportColumn("Item Name", "Name", 260), new ReportColumn("Barcode", "Barcode", 130), new ReportColumn("Search Code", "SearchCode", 100)],
            batchItems, o => ((Product)o).Name, _item.Name, o => $"{((Product)o).Name} {((Product)o).Barcode} {((Product)o).SearchCode}") { Owner = this };
        if (picker.ShowDialog() == true && batchItems.FirstOrDefault(p => p.Name == picker.SelectedName) is { } item) SwitchTo(item, "");
    }

    private void SwitchTo(Product? item, string typed)
    {
        if (item is null) { MessageWindow.ShowInfo(this, "Information", $"Item \"{typed}\" not found!"); ShowItem(); return; }
        if (!Catalog.IsBatchItem(item))
        {
            MessageWindow.ShowInfo(this, "Information", NotBatchMessage);
            ShowItem();
            return;
        }
        _item = item;
        ShowItem();
        Reload();
        FocusGrid(BatchGrid);
    }

    /// <summary>Live original wording (21 Dec 2026).</summary>
    public const string NotBatchMessage = "Selected Item is not a batch item, to view batch wise stock details please select a batch item.";

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row || !Access.Allows(this, _context.Store, "Item - Edit")) return;
        var fields = new List<FormField>
        {
            new("Batch Number", row.BatchNo, required: true),
            new("Expiry Date (dd/MM/yyyy)", row.ExpiryDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? ""),
        };
        var form = new FieldFormWindow("Update Batch details", fields, validate: f =>
            f[1].Value.Trim().Length == 0 || DateTime.TryParseExact(f[1].Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                ? null : "Enter the expiry date as dd/MM/yyyy.") { Owner = this };
        if (form.ShowDialog() != true) return;
        DateTime? expiry = fields[1].Value.Trim().Length == 0 ? null
            : DateTime.ParseExact(fields[1].Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        try { Catalog.UpdateBatch(_item, row.BatchNo, fields[0].Value, expiry); }
        catch (InvalidOperationException ex) { MessageWindow.ShowInfo(this, "Information", ex.Message); return; }
        Reload(fields[0].Value.Trim());
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        new FieldFormWindow("View Item Batch Detail",
        [
            new("Item Name", _item.Name) { ReadOnly = true }, new("Barcode", _item.Barcode) { ReadOnly = true },
            new("Batch Number", row.BatchNo) { ReadOnly = true },
            new("Expiry Date", row.ExpiryDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "") { ReadOnly = true },
            new("Supplier Name", row.Supplier) { ReadOnly = true },
            new("Total Quantity", row.Stock.ToString("0.###", CultureInfo.CurrentCulture)) { ReadOnly = true },
            new("Sales Price", row.SalesPrice.ToString("N2", CultureInfo.CurrentCulture)) { ReadOnly = true },
            new("MRP", row.Mrp.ToString("N2", CultureInfo.CurrentCulture)) { ReadOnly = true },
            new("Purchase Price", row.Batch.PurchasePrice.ToString("N2", CultureInfo.CurrentCulture)) { ReadOnly = true },
        ], readOnly: true) { Owner = this }.ShowDialog();
    }

    private IEnumerable<(SavedInvoice Invoice, InvoiceLine Line)> SalesOf(BatchRow row) =>
        _context.Store.Invoices.SelectMany(i => i.Lines.Where(l => l.Product.Code == _item.Code && l.BatchNo == row.BatchNo).Select(l => (i, l)));

    private IEnumerable<(SalesReturnRecord Return, InvoiceLine Line)> ReturnsOf(BatchRow row) =>
        _context.Store.Returns.SelectMany(r => r.Items.Where(i => i.Line.Product.Code == _item.Code && i.Line.BatchNo == row.BatchNo).Select(i => (r, i.Line)));

    /// <summary>Tutorial: "Once a transaction is made with any batch, you won't be able to delete that batch."</summary>
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row || !Access.Allows(this, _context.Store, "Item - Edit")) return;
        if (row.Supplier.Length > 0 || SalesOf(row).Any() || ReturnsOf(row).Any())
        {
            MessageWindow.ShowInfo(this, "Information", $"A transaction is made with batch {row.BatchNo}, so it cannot be deleted.");
            return;
        }
        if (row.Stock != 0)
        {
            MessageWindow.ShowInfo(this, "Information", $"Batch {row.BatchNo} still holds {row.Stock:0.###} in stock, so it cannot be deleted.");
            return;
        }
        if (!MessageWindow.Confirm(this, "Confirm", $"Are you sure, you want to delete batch {row.BatchNo} ?")) return;
        try { Catalog.DeleteBatch(_item, row.BatchNo); }
        catch (InvalidOperationException ex) { MessageWindow.ShowInfo(this, "Information", ex.Message); return; }
        Reload();
    }

    private void Sales_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        var rows = SalesOf(row).Select(x => new { Date = x.Invoice.SavedAt, x.Invoice.Number, x.Invoice.Customer, x.Line.Quantity, Amount = x.Line.LineTotal })
            .OrderByDescending(x => x.Date).ToList();
        Report("Item Batch Sales History", $"Sales of {_item.Name}, batch {row.BatchNo}", "Invoice Number", rows);
    }

    private void Returns_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        var rows = ReturnsOf(row).Select(x => new { x.Return.Date, x.Return.Number, x.Return.Customer, x.Line.Quantity, Amount = x.Line.LineTotal })
            .OrderByDescending(x => x.Date).ToList();
        Report("Item Batch Sales Return History", $"Sales returns of {_item.Name}, batch {row.BatchNo}", "Sales Return Number", rows);
    }

    private void Purchase_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        var rows = _context.Store.Grns.Where(g => g.Number == row.BatchNo)
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == _item.Code)
                .Select(l => new { g.Date, g.Number, Customer = g.SupplierName, l.Quantity, Amount = l.SubTotalAfterTax }))
            .ToList();
        Report("Item Batch Purchase History", $"GRNs of {_item.Name}, batch {row.BatchNo}", "GRN Number", rows, "Supplier");
    }

    private void PurchaseReturn_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        Report("Item Batch Purchase Return History", $"Purchase returns of {_item.Name}, batch {row.BatchNo}", "Purchase Return Number",
            _context.Store.PurchaseReturns.Where(r => r.GrnNumber == row.BatchNo && r.Status == PurchaseReturnStatus.Saved)
                .SelectMany(r => r.Lines.Where(l => l.Item.Product.Code == _item.Code)
                    .Select(l => new { r.Date, r.Number, Customer = r.SupplierName, Quantity = l.Item.TotalQuantity, Amount = l.Item.SubTotalAfterTax }))
                .OrderByDescending(r => r.Date).ToList(), "Supplier");
    }

    private void Report(string title, string heading, string numberHeader, System.Collections.IList rows, string partyHeader = "Customer") =>
        new ListReportWindow(title, heading,
        [
            new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new ReportColumn(numberHeader, "Number", 140),
            new ReportColumn(partyHeader, "Customer", 170), new ReportColumn("Quantity", "Quantity", 80, true, "0.###"),
            new ReportColumn("Amount", "Amount", 100, true, "N2"),
        ], rows) { Owner = this }.ShowDialog();

    private void Search_Click(object sender, RoutedEventArgs e) { _search = SearchBox.Text.Trim(); Reload(); FocusGrid(BatchGrid); }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Search_Click(sender, e);
    }

    private void Reset_Click(object sender, RoutedEventArgs e) { SearchBox.Text = _search = ""; Reload(); }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _rows.Count == 0) return;
        var start = Selected is { } s ? _rows.IndexOf(s) : -1;
        for (var i = 1; i <= _rows.Count; i++)
        {
            var row = _rows[(start + i) % _rows.Count];
            if (!$"{row.BatchNo} {row.Supplier}".Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            BatchGrid.SelectedItem = row;
            FocusGrid(BatchGrid);
            return;
        }
        MessageWindow.ShowInfo(this, Title, $"Nothing matches \"{text}\".");
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F3) { Next_Click(sender, e); e.Handled = true; }
        else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control) { SearchBox.Focus(); e.Handled = true; }
    }
}
