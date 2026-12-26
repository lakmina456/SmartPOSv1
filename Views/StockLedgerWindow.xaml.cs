using System.Globalization;
using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of the stock transaction ledger.</summary>
public sealed record LedgerRow(DateTime Date, decimal StockIn, decimal StockOut, string Narration, string DocumentType, string DocumentNumber, string Warehouse, string Company);

/// <summary>
/// Manage Stock Transaction Ledger (09_Stock/0070), opened from Manage Stock (the ledger tile, Enter or double-click
/// on an item) and from Stock Drill Down. Lists every stock movement of the item between From and To, in the chosen
/// warehouse or, with none, in every warehouse that counts in stock; Company limits it to one business location.
/// Stock In / Stock Out / Total Transaction add up the rows shown; Opening Stock is the stock before From and Closing
/// Stock the stock at the end of To. The three "Show Only" boxes keep only that kind of document (they can be
/// combined). Moves are written by GRNs, sales, returns, transfers and corrections (Services/StoreData.Inventory.cs).
/// </summary>
public partial class StockLedgerWindow : DialogBase
{
    /// <summary>The original keeps the date column at 141 and sizes the others; the last two share the free room (17_SetUp_Page2/0151, 09_Stock/0070).</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 141), new("Transaction Stock In", "StockIn", "0.###"), new("Transaction Stock Out", "StockOut", "0.###"),
        new("Narration", "Narration"), new("Document Type", "DocumentType"), new("Document Number", "DocumentNumber"),
        new("Warehouse Name", "Warehouse", Fill: true), new("Company Name", "Company", Fill: true),
    ];

    private readonly SetUpContext _context;
    private readonly AutoGrid _auto;
    private Product? _item;
    private Warehouse? _warehouse;
    private BusinessLocation? _company;

    public StockLedgerWindow(SetUpContext context, Product? item, Warehouse? warehouse)
    {
        InitializeComponent();
        _auto = new AutoGrid(LedgerGrid);
        _context = context;
        _item = item;
        _warehouse = warehouse is { IsAllRow: false } ? warehouse : null;
        FromDate.SelectedDate = ToDate.SelectedDate = DateTime.Today;
        ShowFilters();
        Reload();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.F5 || Keyboard.Modifiers != ModifierKeys.None) return;
            Print_Click(this, e);
            e.Handled = true;
        };
        Loaded += (_, _) => FocusGrid(LedgerGrid);
    }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => _context.Catalog;

    protected override void Accept() => DialogResult = true;

    private void ShowFilters()
    {
        CompanyBox.Text = CompanyName(_company);
        WarehouseBox.Text = _warehouse?.Name ?? "";
        ItemBox.Text = _item?.Name ?? "";
    }

    private static string CompanyName(BusinessLocation? location) =>
        location is null ? "" : location.CompanyName.Length > 0 ? location.CompanyName : location.ShopName;

    /// <summary>The warehouses whose moves count: the chosen one, else the counting warehouses (of the company).</summary>
    private HashSet<string> Warehouses() =>
        _warehouse is { } w ? [w.Name]
            : Store.StockWarehouses.Where(x => _company is null || x.Location == _company).Select(x => x.Name).ToHashSet();

    private void Reload()
    {
        var warehouses = Warehouses();
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date.AddDays(1);
        var moves = Catalog.StockMoves
            .Where(m => (_item is null || m.ItemCode == _item.Code) && warehouses.Contains(Catalog.WarehouseOf(m)))
            .ToList();
        var opening = moves.Where(m => m.Date < from).Sum(m => m.Quantity);
        var inRange = moves.Where(m => m.Date >= from && m.Date < to).ToList();
        var closing = opening + inRange.Sum(m => m.Quantity);

        var anyType = CorrectionCheck.IsChecked == true || DumpCheck.IsChecked == true || TransferCheck.IsChecked == true;
        var shown = inRange.Where(m => !anyType
                                       || (CorrectionCheck.IsChecked == true && m.DocumentType == "STOCK CORRECTION")
                                       || (DumpCheck.IsChecked == true && m.DocumentType == "DUMP STOCK")
                                       || (TransferCheck.IsChecked == true && m.DocumentType == "STOCK TRANSFER"))
            .OrderByDescending(m => m.Date)
            .Select(m => new LedgerRow(m.Date, m.StockIn, m.StockOut, m.Narration, m.DocumentType, m.DocumentNumber, Catalog.WarehouseOf(m),
                CompanyName(Store.StockWarehouses.FirstOrDefault(w => w.Name == Catalog.WarehouseOf(m))?.Location)))
            .ToList();

        _auto.Show(Columns, shown, null);
        LedgerGrid.SelectedItem = shown.FirstOrDefault();
        var stockIn = shown.Sum(r => r.StockIn);
        var stockOut = shown.Sum(r => r.StockOut);
        StockInText.Text = Number(stockIn);
        StockOutText.Text = Number(stockOut);
        TotalText.Text = Number(stockIn - stockOut);
        OpeningText.Text = Number(opening);
        ClosingText.Text = Number(closing);
        RecordsText.Text = $"Total Records : {shown.Count}";
    }

    private static string Number(decimal value) => value.ToString("N2", CultureInfo.CurrentCulture);

    private void Filter_Click(object sender, RoutedEventArgs e) => Reload();

    private void ViewDetails_Click(object sender, RoutedEventArgs e)
    {
        if (FromDate.SelectedDate > ToDate.SelectedDate)
        {
            MessageWindow.ShowWarning(this, Title, "From date cannot be after To date.");
            return;
        }
        Reload();
        FocusGrid(LedgerGrid);
    }

    private void Company_Click(object sender, RoutedEventArgs e)
    {
        var rows = Store.Locations.ToList();
        var picker = new PickerWindow("Select Company", [new ReportColumn("Company Name", "CompanyName", 220), new ReportColumn("Shop Name", "ShopName", 220)],
            rows, o => ((BusinessLocation)o).ShopName, _company?.ShopName) { Owner = this };
        if (picker.ShowDialog() != true) return;
        _company = rows.FirstOrDefault(l => l.ShopName == picker.SelectedName);
        if (_warehouse is not null && _company is not null && _warehouse.Location != _company) _warehouse = null;
        ShowFilters();
        Reload();
    }

    private void Warehouse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new WarehousePickerWindow(Store, w => _company is null || w.Location == _company, _warehouse?.Name) { Owner = this };
        if (picker.ShowDialog() != true) return;
        _warehouse = picker.Selected;
        ShowFilters();
        Reload();
    }

    private void Item_Click(object sender, RoutedEventArgs e)
    {
        var items = Catalog.AllForManager();
        var picker = new PickerWindow("Select Item",
        [
            new ReportColumn("Item Name", "Name", 240), new ReportColumn("Barcode", "Barcode", 100),
            new ReportColumn("Search Code", "SearchCode", 90), new ReportColumn("Stock", "Stock", 80, true, "0.###"),
        ], items.ToList(), o => ((Product)o).Code, _item?.Code) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedName is not { } code) return;
        _item = Catalog.FindByCode(code);
        ShowFilters();
        Reload();
    }

    private void Print_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, "Printing the stock transaction ledger is not built yet.");

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Shortcut keys", "F5 : Print\nEsc : Close");
}
