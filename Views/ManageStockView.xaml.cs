using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of Warehouse Wise Item Stock: an item and its stock in the selected warehouse.</summary>
public sealed class ItemStockRow(Product product, decimal quantity)
{
    public Product Product { get; } = product;
    public decimal Quantity { get; } = quantity;
    public string Barcode => Product.Barcode;
    public string Name => Product.Name;
    public string Unit => Product.Unit;
    public string SearchCode => Product.SearchCode;
    public string Category => Product.Category;
    public decimal ReorderLevel => Product.ReorderLevel;
    public decimal SalesValue => Quantity * Product.Price;
    public decimal PurchaseValue => Quantity * Product.LastPurchasePrice;
    public string IsGiftCardText => Product.Flags.HasFlag(ItemFlags.IsGiftCard) ? "Yes" : "No";
    /// <summary>The reference shows this column as 0 / 1 (0068).</summary>
    public string NotForSaleText => Product.NotForSale ? "1" : "0";
    public string IsAutoBatchText => Product.Flags.HasFlag(ItemFlags.HasAutoBatch) ? "Yes" : "No";
}

/// <summary>One row of the Warehouse Wise Stock report (warehouse, item, stock).</summary>
public sealed record WarehouseStockRow(string Warehouse, string Barcode, string ItemName, string Unit, decimal Quantity, decimal Value);

/// <summary>One row of the Stock Value report (per category).</summary>
public sealed record CategoryValueRow(string Category, decimal Quantity, decimal SalesValue, decimal PurchaseValue);

/// <summary>
/// Set-Up > Manage Stock (09_Stock/0068). Left: the warehouses, with an All Warehouses row on top. Right: every item's
/// stock in the selected warehouse (All = the item's stock over every warehouse that counts), with the reorder,
/// inactive, negative, expiring and zero-stock filters. Stock Correction (0071-0073), Stock Drill Down (0069), the
/// Stock Transaction Ledger (0070) and Warehouse To Warehouse Stock Transfer (0075) open from the tiles.
/// Keys: Enter ledger, F5 correction, F6 drill down, F7 transfer, Ctrl+F search, F3 next match.
/// </summary>
public partial class ManageStockView : UserControl, ISetUpPage
{
    private const int PageSize = 25;

    private readonly SetUpContext _context;
    private static readonly Warehouse AllRow = new()
    {
        Name = "All Warehouses", IsAllRow = true,
        Location = new BusinessLocation { ShopName = "", DocumentPrefix = "", CompanyName = "", Address1 = "", City = "", Phone = "" },
    };
    private List<Warehouse> _warehouses = [];
    private List<ItemStockRow> _matches = [];
    private string _searchText = "";
    private string _warehouseSearch = "";
    private int _pages = 1;
    private readonly AutoGrid _warehouseList, _stock;
    private readonly HashSet<string> _hiddenColumns = [];

    /// <summary>Both lists are sized to their content (0068).</summary>
    private static readonly AutoColumn[] WarehouseColumns =
    [
        new("Business Location Name", "LocationName"), new("Warehouse Name", "Name"), new("Is Default Warehouse", "IsDefaultText"),
        new("Is Used For Stock Correction", "IsUsedForStockCorrectionText"),
    ];

    private static readonly AutoColumn[] StockColumns =
    [
        new("Image", "Product.PicturePath", FixedWidth: 100, Sortable: false) { IsImage = true },
        new("Barcode", "Barcode"), new("Name", "Name", Sorted: System.ComponentModel.ListSortDirection.Ascending), new("Quantity", "Quantity", "0.###"),
        new("Sales Measuring Unit", "Unit"), new("Search Code", "SearchCode"), new("Category Name", "Category"), new("Is Gift Card", "IsGiftCardText"),
        new("Not For Sale", "NotForSaleText"), new("Is Auto Batch", "IsAutoBatchText"), new("Reorder Level", "ReorderLevel", "0.###"),
    ];

    public ManageStockView(SetUpContext context)
    {
        InitializeComponent();
        Access.HideDenied(this, context.Store);
        _warehouseList = new AutoGrid(WarehouseGrid);
        _stock = new AutoGrid(StockGrid);
        _context = context;
        StockGrid.SelectionMode = DataGridSelectionMode.Extended;
        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => FocusList();
    }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => _context.Catalog;
    private Window Owner => Window.GetWindow(this)!;

    /// <summary>The selected warehouse; null for the All Warehouses row.</summary>
    private Warehouse? SelectedWarehouse => WarehouseGrid.SelectedItem is Warehouse { IsAllRow: false } w ? w : null;
    private ItemStockRow? Selected => StockGrid.SelectedItem as ItemStockRow;

    public void Refresh()
    {
        ReloadWarehouses(SelectedWarehouse);
        Reload(Selected?.Product);
    }

    // ================= Warehouses =================

    private void ReloadWarehouses(Warehouse? keep)
    {
        IEnumerable<Warehouse> list = Store.Warehouses;
        if (HideCorrectionCheck.IsChecked == true) list = list.Where(w => !w.IsUsedForStockCorrection);
        if (_warehouseSearch.Length > 0)
            list = list.Where(w => w.Name.Contains(_warehouseSearch, StringComparison.OrdinalIgnoreCase) ||
                                   w.LocationName.Contains(_warehouseSearch, StringComparison.OrdinalIgnoreCase));
        _warehouses = list.ToList();
        _warehouseList.Show(WarehouseColumns, new[] { AllRow }.Concat(_warehouses).ToList(), null);
        WarehouseGrid.SelectedItem = keep is not null && _warehouses.Contains(keep) ? keep : AllRow;
        // The All Warehouses row is not counted (0068 lists 5 rows, Total Records : 4).
        WarehouseRecordsText.Text = $"Total Records : {_warehouses.Count}";
    }

    private void WarehouseGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;
        _pages = 1;
        Reload(Selected?.Product);
    }

    /// <summary>Print Barcode Labels: the sticker sheet form of Barcode Printing with the selected items, one sticker each.</summary>
    private void PrintBarcodes_Click(object sender, RoutedEventArgs e)
    {
        var items = StockGrid.SelectedItems.OfType<ItemStockRow>().Select(r => (r.Product, 1m)).ToList();
        if (items.Count == 0) return;
        StickerSheetWindow.OpenForItems(Owner, _context.Store, items, _context.Register);
    }

    private void HideCorrection_Click(object sender, RoutedEventArgs e) => ReloadWarehouses(SelectedWarehouse);

    private void WarehouseSearch_Click(object sender, RoutedEventArgs e)
    {
        _warehouseSearch = WarehouseSearchBox.Text.Trim();
        ReloadWarehouses(SelectedWarehouse);
    }

    private void WarehouseSearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        WarehouseSearch_Click(sender, e);
        e.Handled = true;
    }

    private void WarehouseReset_Click(object sender, RoutedEventArgs e)
    {
        WarehouseSearchBox.Text = _warehouseSearch = "";
        HideCorrectionCheck.IsChecked = false;
        ReloadWarehouses(SelectedWarehouse);
    }

    private void WarehouseNext_Click(object sender, RoutedEventArgs e)
    {
        var text = WarehouseSearchBox.Text.Trim();
        if (text.Length == 0 || _warehouses.Count == 0) return;
        var start = SelectedWarehouse is { } w ? _warehouses.IndexOf(w) : -1;
        for (var i = 1; i <= _warehouses.Count; i++)
        {
            var next = _warehouses[(start + i) % _warehouses.Count];
            if (!next.Name.Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            WarehouseGrid.SelectedItem = next;
            WarehouseGrid.ScrollIntoView(next);
            return;
        }
        MessageWindow.ShowInfo(Owner, "Manage Stock", $"No warehouse matches \"{text}\".");
    }

    private void WarehouseGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        FocusList();
        e.Handled = true;
    }

    // ================= Item stock =================

    /// <summary>Stock of an item in the selected warehouse, or over every counting warehouse for All Warehouses.</summary>
    private decimal StockOf(Product product) =>
        SelectedWarehouse is { } w ? Catalog.StockIn(product.Code, w.Name) : product.Stock;

    private void Reload(Product? keep = null)
    {
        IEnumerable<ItemStockRow> list = Catalog.AllForManager().Select(p => new ItemStockRow(p, StockOf(p)));
        list = InactiveCheck.IsChecked == true ? list.Where(r => !r.Product.IsActive) : list;
        if (ReorderCheck.IsChecked == true) list = list.Where(r => r.Product.ReorderLevel > 0 && r.Quantity <= r.Product.ReorderLevel);
        if (NegativeCheck.IsChecked == true) list = list.Where(r => r.Quantity < 0);
        if (HideZeroCheck.IsChecked == true) list = list.Where(r => r.Quantity != 0);
        if (ExpiringCheck.IsChecked == true)
        {
            var from = DateTime.Today.AddDays(DaysIn(ExpiryFromBox, 0));
            var to = DateTime.Today.AddDays(DaysIn(ExpiryToBox, 30));
            list = list.Where(r => Catalog.BatchesOf(r.Product).Any(b => b.Stock > 0 && b.ExpiryDate is { } d && d.Date >= from && d.Date <= to));
        }
        if (_searchText.Length > 0)
            list = list.Where(r => Has(r.Barcode) || Has(r.Name) || Has(r.SearchCode) || Has(r.Category));
        _matches = list.OrderBy(r => r.Name).ToList();
        if (keep is not null && _matches.FindIndex(r => r.Product.Code == keep.Code) is var at && at >= PageSize * _pages) _pages = at / PageSize + 1;
        var shown = _matches.Take(PageSize * _pages).ToList();
        _stock.Show(StockColumns.Where(c => c.IsImage ? ImagesCheck.IsChecked == true : !_hiddenColumns.Contains(c.Header)).ToList(), shown, null);
        StockGrid.SelectedItem = keep is not null ? shown.FirstOrDefault(r => r.Product.Code == keep.Code) ?? shown.FirstOrDefault() : shown.FirstOrDefault();
        var more = shown.Count < _matches.Count;
        NextPageLink.Visibility = more ? Visibility.Visible : Visibility.Collapsed;
        ShowingText.Text = more ? $"Showing \"{shown.Count}\" Records" : $"Total Records : {shown.Count}";
    }

    private static int DaysIn(TextBox box, int fallback) =>
        int.TryParse(box.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var days) ? days : fallback;

    private bool Has(string text) => text.Contains(_searchText, StringComparison.OrdinalIgnoreCase);

    private void FocusList()
    {
        StockGrid.Focus();
        if (StockGrid.SelectedItem is null || StockGrid.Columns.Count == 0) return;
        StockGrid.ScrollIntoView(StockGrid.SelectedItem);
        StockGrid.CurrentCell = new DataGridCellInfo(StockGrid.SelectedItem, StockGrid.Columns[ImagesCheck.IsChecked == true ? 1 : 0]);
    }

    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        _pages = 1;
        Reload(Selected?.Product);
    }

    private void ExpiryBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        ExpiringCheck.IsChecked = true;
        Filter_Click(sender, e);
        e.Handled = true;
    }

    private void Images_Click(object sender, RoutedEventArgs e) => Reload(Selected?.Product);

    private void NextPage_Click(object sender, RoutedEventArgs e)
    {
        _pages++;
        Reload(Selected?.Product);
        FocusList();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _searchText = SearchBox.Text.Trim();
        _pages = 1;
        Reload();
        FocusList();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Search_Click(sender, e);
        e.Handled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _searchText = "";
        ReorderCheck.IsChecked = InactiveCheck.IsChecked = NegativeCheck.IsChecked = ExpiringCheck.IsChecked = HideZeroCheck.IsChecked = false;
        _pages = 1;
        Reload();
        FocusList();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _matches.Count == 0) return;
        var start = Selected is { } current ? _matches.FindIndex(r => r.Product.Code == current.Product.Code) : -1;
        for (var i = 1; i <= _matches.Count; i++)
        {
            var index = (start + i) % _matches.Count;
            var row = _matches[index];
            if (!(row.Barcode + " " + row.Name + " " + row.SearchCode).Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            if (index >= PageSize * _pages) Reload(row.Product);
            else StockGrid.SelectedItem = ((IEnumerable<ItemStockRow>)StockGrid.ItemsSource).First(r => r.Product.Code == row.Product.Code);
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "Manage Stock", $"No item matches \"{text}\".");
    }

    // ================= Tiles =================

    /// <summary>
    /// Stock Correction (0071-0073): asks first, as the reference does. With All Warehouses selected the reference shows
    /// "Warehouse not found." (0072) and opens the form without a warehouse; the form then asks for one before saving.
    /// </summary>
    private void Correction_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(Owner, Store, "Manage Stock - Stock Correction")) return;
        var items = StockGrid.SelectedItems.OfType<ItemStockRow>().Select(r => r.Product).ToList();
        if (!MessageWindow.Confirm(Owner, "Confirmation", "Do you want to specify correct stock for selected item(s)?")) return;
        var warehouse = SelectedWarehouse;
        if (warehouse is null || warehouse.IsUsedForStockCorrection)
        {
            var error = new MessageWindow("Error", "Warehouse not found.", MessageKind.Info, ["Send Error to Support Team...", "Close"], 1) { Owner = Owner };
            error.ShowDialog();
            if (error.Choice == 0) MessageWindow.ShowInfo(Owner, "Error", "Sending errors to the support team is not built yet.");
            warehouse = null;
        }
        var location = warehouse?.Location ?? _context.Register.Location;
        var window = new StockDocumentWindow(_context, StockDocumentType.StockCorrection, location, warehouse, items) { Owner = Owner };
        window.ShowDialog();
        AfterDocument(window.Saved);
    }

    private void Transfer_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(Owner, Store, "Stock Transfer - Add")) return;
        var from = SelectedWarehouse is { IsUsedForStockCorrection: false } w ? w : null;
        var location = from?.Location ?? _context.Register.Location;
        var window = new StockDocumentWindow(_context, StockDocumentType.StockTransfer, location, from ?? Store.DefaultWarehouseOf(location), []) { Owner = Owner };
        window.ShowDialog();
        AfterDocument(window.Saved);
    }

    private void AfterDocument(StockDocument? saved)
    {
        if (saved is not null)
            _context.Messages.Add($"{(saved.Type == StockDocumentType.StockCorrection ? "Stock correction" : "Stock transfer")} {saved.Number} {saved.StatusText.ToLowerInvariant()}.");
        Reload(Selected?.Product);
        FocusList();
    }

    private void DrillDown_Click(object sender, RoutedEventArgs e) =>
        new StockDrillDownWindow(_context, SelectedWarehouse) { Owner = Owner }.ShowDialog();

    private void Ledger_Click(object sender, RoutedEventArgs e)
    {
        new StockLedgerWindow(_context, Selected?.Product, SelectedWarehouse) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void Export_Click(object sender, RoutedEventArgs e) =>
        CsvExport.Save(Owner, "Export Stock To Excel", $"Stock - {(SelectedWarehouse?.Name ?? "All Warehouses")}.csv",
        [
            new ReportColumn("Barcode", "Barcode", 0), new ReportColumn("Name", "Name", 0), new ReportColumn("Quantity", "Quantity", 0, true, "0.###"),
            new ReportColumn("Sales Measuring Unit", "Unit", 0), new ReportColumn("Search Code", "SearchCode", 0),
            new ReportColumn("Category Name", "Category", 0), new ReportColumn("Reorder Level", "ReorderLevel", 0, true, "0.###"),
            new ReportColumn("Stock Value With Sales Price", "SalesValue", 0, true),
        ], _matches);

    /// <summary>Every warehouse's stock of every item that has any, warehouse by warehouse.</summary>
    private void Report_Click(object sender, RoutedEventArgs e)
    {
        var rows = new List<WarehouseStockRow>();
        foreach (var w in Store.Warehouses)
            foreach (var p in Catalog.AllForManager())
            {
                var qty = Catalog.StockIn(p.Code, w.Name);
                if (qty != 0) rows.Add(new WarehouseStockRow(w.Name, p.Barcode, p.Name, p.Unit, qty, qty * p.Price));
            }
        new ListReportWindow("Warehouse Wise Stock Report", $"Stock held in each warehouse on {DateTime.Now:dd/MM/yyyy hh:mm tt}",
        [
            new ReportColumn("Warehouse", "Warehouse", 190), new ReportColumn("Barcode", "Barcode", 80), new ReportColumn("Item Name", "ItemName", 230),
            new ReportColumn("Unit", "Unit", 50), new ReportColumn("Quantity", "Quantity", 80, true, "0.###"),
            new ReportColumn("Value (Sales Price)", "Value", 120, true, "N2"),
        ], rows) { Owner = Owner }.ShowDialog();
    }

    private void Value_Click(object sender, RoutedEventArgs e)
    {
        var rows = Catalog.AllForManager().Select(p => new ItemStockRow(p, StockOf(p)))
            .GroupBy(r => r.Category).OrderBy(g => g.Key)
            .Select(g => new CategoryValueRow(g.Key, g.Sum(r => r.Quantity), g.Sum(r => r.SalesValue), g.Sum(r => r.PurchaseValue)))
            .ToList();
        rows.Add(new CategoryValueRow("Total", rows.Sum(r => r.Quantity), rows.Sum(r => r.SalesValue), rows.Sum(r => r.PurchaseValue)));
        new ListReportWindow("Stock Value", $"Stock value in {SelectedWarehouse?.Name ?? "all warehouses"}",
        [
            new ReportColumn("Category", "Category", 200), new ReportColumn("Quantity", "Quantity", 90, true, "0.###"),
            new ReportColumn("Value With Sales Price", "SalesValue", 150, true, "N2"),
            new ReportColumn("Value With Purchase Price", "PurchaseValue", 160, true, "N2"),
        ], rows) { Owner = Owner }.ShowDialog();
    }

    private void Reorder_Click(object sender, RoutedEventArgs e)
    {
        ReorderCheck.IsChecked = true;
        Filter_Click(sender, e);
        if (_matches.Count == 0) MessageWindow.ShowInfo(Owner, "Items To Be Reordered", "No item is at or below its reorder level in this warehouse.");
        FocusList();
    }

    private void Columns_Click(object sender, RoutedEventArgs e)
    {
        if (AutoGrid.PickColumns(Owner, StockColumns.Where(c => !c.IsImage), _hiddenColumns)) Reload(Selected?.Product);
    }

    // ================= Keys =================

    private void StockGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindRow(source) is null) return;
        Ledger_Click(sender, e);
    }

    private static DataGridRow? FindRow(DependencyObject? node)
    {
        while (node is not null and not DataGridRow) node = System.Windows.Media.VisualTreeHelper.GetParent(node);
        return node as DataGridRow;
    }

    private void StockGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Ledger_Click(sender, e);
        e.Handled = true;
    }

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.F when Keyboard.Modifiers == ModifierKeys.Control:
                SearchBox.Focus();
                SearchBox.SelectAll();
                break;
            case Key.F3: Next_Click(sender, e); break;
            case Key.F5: Correction_Click(sender, e); break;
            case Key.F6: DrillDown_Click(sender, e); break;
            case Key.F7: Transfer_Click(sender, e); break;
            default: return;
        }
        e.Handled = true;
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Enter : Stock Transaction Ledger of the selected item\nF5 : Stock Correction\nF6 : Stock Drill Down\n" +
            "F7 : Warehouse To Warehouse Stock Transfer\nCtrl+F : Search\nF3 : Next matching item\nCtrl+PageUp / Ctrl+PageDown : Set-Up pages");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Manage Stock", $"{(sender as Button)?.ToolTip} is not built yet.");
}
