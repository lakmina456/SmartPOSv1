using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of Stock Drill Down: a category (next level) or an item under the selected group.</summary>
public sealed record DrillRow(string Name, decimal Quantity, decimal SalesValue, decimal PurchaseValue, Product? Product, string? Category);

/// <summary>
/// Stock Drill Down (09_Stock/0069), opened from Manage Stock (F6). The tree lists All and the item categories.
/// "Show Next level" lists the categories under the node picked (All: every category with its total quantity and its
/// stock value at the sales price); on a category, and with "Show Items Under Selected Group", it lists the items.
/// Quantity and Sales Price at the top are the totals of the rows shown. The warehouse box limits the stock to one
/// warehouse (empty: every warehouse that counts in stock). "As on Date" with "Apply Date" works the stock out as it
/// stood at that date and time from the stock ledger. Enter or double-click on a category opens it; on an item it
/// opens the stock ledger.
/// </summary>
public partial class StockDrillDownWindow : DialogBase
{
    private const string AllNode = "All";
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
    private string Node => (CategoryTree.SelectedItem as TreeViewItem)?.Tag as string ?? AllNode;

    protected override void Accept() => DialogResult = true;

    // ================= Tree =================

    private void BuildTree()
    {
        CategoryTree.Items.Clear();
        var root = new TreeViewItem { Header = TreeHeader(AllNode, open: true), Tag = AllNode, IsExpanded = true };
        foreach (var category in Catalog.Categories())
            root.Items.Add(new TreeViewItem { Header = TreeHeader(category, open: false), Tag = category });
        CategoryTree.Items.Add(root);
        root.IsSelected = true;
    }

    /// <summary>A folder picture and the node's name (the reference tree's yellow and blue folders).</summary>
    internal static StackPanel TreeHeader(string text, bool open)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(new Image
        {
            Source = new System.Windows.Media.Imaging.BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{(open ? "sd_folder_open" : "sd_folder")}.png")),
            Width = 16, Height = 16, Margin = new Thickness(0, 0, 4, 0),
        });
        panel.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });
        return panel;
    }

    private void CategoryTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e) => Reload();

    private void TreePick_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Category Tree", "SmartPOS has one category tree, Default. Other category trees are not built yet.");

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
        var items = Catalog.AllForManager()
            .Where(p => OnlyInactiveCheck.IsChecked == true ? !p.IsActive : InactiveAlsoCheck.IsChecked == true || p.IsActive)
            .Select(p => (Product: p, Qty: StockOf(p, asOn)))
            .Where(x => ZeroCheck.IsChecked == true || x.Qty != 0)
            .ToList();
        var node = Node;
        var showItems = ItemsRadio.IsChecked == true || node != AllNode;
        if (showItems)
        {
            _rows = items.Where(x => node == AllNode || x.Product.Category == node)
                .Select(x => new DrillRow(x.Product.Name, x.Qty, x.Qty * x.Product.Price, x.Qty * x.Product.LastPurchasePrice, x.Product, x.Product.Category))
                .OrderBy(r => r.Name).ToList();
            NameColumn.Header = "Item Name";
        }
        else
        {
            _rows = items.GroupBy(x => x.Product.Category)
                .Select(g => new DrillRow(g.Key, g.Sum(x => x.Qty), g.Sum(x => x.Qty * x.Product.Price), g.Sum(x => x.Qty * x.Product.LastPurchasePrice), null, g.Key))
                .OrderBy(r => r.Name).ToList();
            NameColumn.Header = "Category";
        }
        if (_search.Length > 0) _rows = _rows.Where(r => r.Name.Contains(_search, StringComparison.OrdinalIgnoreCase)).ToList();
        PurchaseColumn.Visibility = PurchasePriceCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        DrillGrid.ItemsSource = _rows;
        DrillGrid.SelectedItem = keep is not null ? _rows.FirstOrDefault(r => r.Name == keep.Name) ?? _rows.FirstOrDefault() : _rows.FirstOrDefault();
        QuantityText.Text = _rows.Sum(r => r.Quantity).ToString("N2", CultureInfo.CurrentCulture);
        ValueText.Text = _rows.Sum(r => r.SalesValue).ToString("N2", CultureInfo.CurrentCulture);
        RecordsText.Text = $"Total Records : {_rows.Count}";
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

    /// <summary>Opens a category (selects it in the tree) or, on an item, its stock ledger.</summary>
    private void Drill()
    {
        if (Selected is not { } row) return;
        if (row.Product is not null)
        {
            Ledger_Click(this, new RoutedEventArgs());
            return;
        }
        foreach (TreeViewItem child in ((TreeViewItem)CategoryTree.Items[0]).Items)
            if ((string)child.Tag == row.Category) { child.IsSelected = true; break; }
        FocusGrid(DrillGrid);
    }

    private void DrillGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Drill();

    private void DrillGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { Drill(); e.Handled = true; }
        else if (e.Key == Key.Back && Node != AllNode)
        {
            ((TreeViewItem)CategoryTree.Items[0]).IsSelected = true;
            e.Handled = true;
        }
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
