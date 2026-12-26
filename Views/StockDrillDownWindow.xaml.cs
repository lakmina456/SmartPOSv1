using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of Stock Drill Down: a group one level down, or an item (then <see cref="Product"/> is set).</summary>
public sealed record DrillRow(string Name, decimal Quantity, decimal SalesValue, decimal PurchaseValue, Product? Product);

/// <summary>
/// Stock Drill Down (09_Stock/0069), opened from Manage Stock (F6). The tree is All > Category > ufBrand > ufType.
/// "Show Next level" lists the groups one level under the node picked, with their total quantity and their stock value at
/// the sales price (under a type the grid is empty); "Show Items Under Selected Group" lists the items.
/// Quantity and Sales Price at the top are the totals of the rows shown. The warehouse box limits the stock to one
/// warehouse (empty: every warehouse that counts in stock). "As on Date" with "Apply Date" works the stock out as it
/// stood at that date and time from the stock ledger. Enter or double-click on a group opens it; on an item it
/// opens the stock ledger.
/// </summary>
public partial class StockDrillDownWindow : DialogBase
{
    private readonly SetUpContext _context;
    private Warehouse? _warehouse;
    private List<DrillRow> _rows = [];
    private string _search = "";

    public StockDrillDownWindow(SetUpContext context, Warehouse? warehouse)
    {
        InitializeComponent();
        _context = context;
        _warehouse = warehouse is { IsAllRow: false } ? warehouse : null;
        WarehouseBox.Text = _warehouse?.Name ?? "";
        AsOnDate.SelectedDate = DateTime.Today;
        AsOnTime.Text = DateTime.Now.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        BuildTree();
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => FocusGrid(DrillGrid);
    }

    private StoreData Store => _context.Store;
    private ProductCatalog Catalog => _context.Catalog;
    private DrillRow? Selected => DrillGrid.SelectedItem as DrillRow;
    private DrillNode Node => DrillTree.Picked(CategoryTree)!;

    protected override void Accept() => DialogResult = true;

    // ================= Tree =================

    private string _tree = "Default";

    private void BuildTree() => DrillTree.Fill(CategoryTree, Catalog.AllForManager(), Store.CategoryTreeOrder(_tree));

    private void CategoryTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (CategoryTree.SelectedItem is not null) Reload();
    }

    /// <summary>Another tree shows from Apply on.</summary>
    private void TreePick_Click(object sender, RoutedEventArgs e) => TreeBox.Text = _tree = CategoryTreeWindow.Pick(this, Store) ?? _tree;

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        BuildTree();
        Reload();
    }

    // ================= Rows =================

    private decimal StockOf(Product product, DateTime? asOn)
    {
        IEnumerable<string> warehouses = _warehouse is { } w ? [w.Name] : Store.StockWarehouses.Select(x => x.Name);
        if (asOn is null && _warehouse is null) return product.Stock;
        return warehouses.Sum(name => asOn is { } at ? Catalog.StockIn(product.Code, name, at) : Catalog.StockIn(product.Code, name));
    }

    private DateTime? AsOn()
    {
        if (ApplyDateCheck.IsChecked != true) return null;
        var date = (AsOnDate.SelectedDate ?? DateTime.Today).Date;
        return DateTime.TryParse(AsOnTime.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out var time)
            ? date.Add(time.TimeOfDay)
            : date.AddDays(1).AddTicks(-1);
    }

    private void Reload(DrillRow? keep = null)
    {
        var asOn = AsOn();
        var node = Node;
        var leaf = false;
        var items = Catalog.AllForManager()
            .Where(p => node.Holds(p))
            .Where(p => OnlyInactiveCheck.IsChecked == true ? !p.IsActive : InactiveAlsoCheck.IsChecked == true || p.IsActive)
            .Select(p => (Product: p, Qty: StockOf(p, asOn)))
            .Where(x => ZeroCheck.IsChecked == true || x.Qty != 0)
            .ToList();
        if (ItemsRadio.IsChecked == true)
        {
            _rows = items.Select(x => new DrillRow(x.Product.Name, x.Qty, x.Qty * x.Product.Price, x.Qty * x.Product.LastPurchasePrice, x.Product))
                .OrderBy(r => r.Name).ToList();
            NameColumn.Header = "Item Name";
        }
        else
        {
            leaf = node.IsLeaf;
            _rows = leaf ? [] : items.GroupBy(x => node.GroupOf(x.Product))
                .Select(g => new DrillRow(g.Key, g.Sum(x => x.Qty), g.Sum(x => x.Qty * x.Product.Price), g.Sum(x => x.Qty * x.Product.LastPurchasePrice), null))
                .OrderBy(r => r.Name).ToList();
            NameColumn.Header = node.NextHeader;
        }
        if (_search.Length > 0) _rows = _rows.Where(r => r.Name.Contains(_search, StringComparison.OrdinalIgnoreCase)).ToList();
        PurchaseColumn.Visibility = PurchasePriceCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        DrillGrid.ItemsSource = _rows;
        DrillGrid.SelectedItem = keep is not null ? _rows.FirstOrDefault(r => r.Name == keep.Name) ?? _rows.FirstOrDefault() : _rows.FirstOrDefault();
        QuantityText.Text = _rows.Sum(r => r.Quantity).ToString("N2", CultureInfo.CurrentCulture);
        ValueText.Text = _rows.Sum(r => r.SalesValue).ToString("N2", CultureInfo.CurrentCulture);
        // As in Daily Sales Drill Down: under a type the grid empties and the count is not refreshed.
        if (!leaf) RecordsText.Text = $"Total Records : {_rows.Count}";
        UpdateTiles();
    }

    private void UpdateTiles() =>
        ItemTile.IsEnabled = LedgerTile.IsEnabled = SalesTile.IsEnabled = CartTile.IsEnabled = EditTile.IsEnabled = FindTile.IsEnabled = Selected?.Product is not null;

    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, OnlyInactiveCheck) && OnlyInactiveCheck.IsChecked == true) InactiveAlsoCheck.IsChecked = false;
        if (ReferenceEquals(sender, InactiveAlsoCheck) && InactiveAlsoCheck.IsChecked == true) OnlyInactiveCheck.IsChecked = false;
        Reload(Selected);
    }

    private void DrillGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    /// <summary>Opens a group (picks it in the tree) or, on an item, its stock ledger.</summary>
    private void Drill()
    {
        if (Selected is not { } row) return;
        if (row.Product is not null)
        {
            Ledger_Click(this, new RoutedEventArgs());
            return;
        }
        DrillTree.Open(CategoryTree, row.Name);
        FocusGrid(DrillGrid);
    }

    private void DrillGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Drill();

    private void DrillGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { Drill(); e.Handled = true; }
        else if (e.Key == Key.Back) e.Handled = DrillTree.Up(CategoryTree);
    }

    // ================= Warehouse =================

    private void Warehouse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new WarehousePickerWindow(Store, _ => true, _warehouse?.Name) { Owner = this };
        if (picker.ShowDialog() != true) return;
        _warehouse = picker.Selected;
        WarehouseBox.Text = _warehouse?.Name ?? "";
        Reload(Selected);
    }

    // ================= Search =================

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _search = SearchBox.Text.Trim();
        Reload();
        FocusGrid(DrillGrid);
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Search_Click(sender, e);
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _search = "";
        OnlyInactiveCheck.IsChecked = InactiveAlsoCheck.IsChecked = ZeroCheck.IsChecked = ApplyDateCheck.IsChecked = false;
        NextLevelRadio.IsChecked = true;
        _warehouse = null;
        WarehouseBox.Text = "";
        ((TreeViewItem)CategoryTree.Items[0]).IsSelected = true;
        Reload();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _rows.Count == 0) return;
        var start = Selected is { } s ? _rows.IndexOf(s) : -1;
        for (var i = 1; i <= _rows.Count; i++)
        {
            var row = _rows[(start + i) % _rows.Count];
            if (!row.Name.Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            DrillGrid.SelectedItem = row;
            FocusGrid(DrillGrid);
            return;
        }
        MessageWindow.ShowInfo(this, Title, $"Nothing matches \"{text}\".");
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F3) { Next_Click(sender, e); e.Handled = true; }
        else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control) { SearchBox.Focus(); e.Handled = true; }
    }

    // ================= Item tiles =================

    private void ViewItem_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Product is not { } p) return;
        MessageWindow.ShowInfo(this, p.Name,
            $"Barcode : {p.Barcode}\nCategory : {p.Category}\nUnit : {p.Unit}\nSales Price : {p.Price:N2}   MRP : {p.Mrp:N2}\n" +
            $"Last Purchase Price : {p.LastPurchasePrice:N2}\nStock : {Selected.Quantity:0.###}{(_warehouse is null ? "" : $" in {_warehouse.Name}")}");
    }

    private void Ledger_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Product is not { } p) return;
        new StockLedgerWindow(_context, p, _warehouse) { Owner = this }.ShowDialog();
    }

    private void SalesHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Product is not { } p) return;
        var context = new SalesInvoiceManagerContext(Store, [], _context.Register) { ItemCode = p.Code };
        new SalesInvoiceManagerWindow(context, isPicker: false) { Owner = this }.ShowDialog();
    }

    private void PurchaseHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Product is not { } p) return;
        var rows = Store.Grns
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == p.Code).Select(l => new { g.Date, g.Number, g.StatusText, Supplier = g.SupplierName, l.Quantity, l.SubTotalAfterTax }))
            .OrderByDescending(r => r.Date).ToList();
        new ListReportWindow("Purchase History", $"GRNs that received {p.Name}",
        [
            new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new ReportColumn("GRN Number", "Number", 110),
            new ReportColumn("Status", "StatusText", 60), new ReportColumn("Supplier Name", "Supplier", 170),
            new ReportColumn("Qty", "Quantity", 60, true, "0.###"), new ReportColumn("SubTotal After Tax", "SubTotalAfterTax", 110, true, "N2"),
        ], rows) { Owner = this }.ShowDialog();
    }

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, $"{(sender as Button)?.ToolTip} is not built yet.");
}
