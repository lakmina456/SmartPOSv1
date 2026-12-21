using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of the drill down: a category, a brand under it, or an item (then <see cref="Item"/> is set).</summary>
public sealed record SalesDrillRow(string Name, string Category, string Brand, decimal SalesQuantity, decimal SalesAmount,
    decimal ReturnQuantity, decimal ReturnAmount, StoreData.ItemSalesRow? Item)
{
    public decimal TotalAmount => SalesAmount - ReturnAmount;
    public decimal TotalQuantity => SalesQuantity - ReturnQuantity;
    public string Barcode => Item?.Barcode ?? "";
    public string SearchCode => Item?.SearchCode ?? "";
}

/// <summary>
/// Daily Sales Drill Down (tutorial D667; window opened live in the original on 21 Dec 2026), opened from Set-Up > Daily Sales. The Default category tree is All, the categories,
/// and the brands under each category (the original's next user-field level). "Show Next level" lists the children of the node
/// picked; a brand, or "Show Items Under Selected Group", lists the items. View Details reloads for the business location and
/// dates; Time Range adds times to the dates (12:00 AM to 11:59 PM by default). View Sales Invoices / View Sales Returns list
/// the documents of the selected item.
/// </summary>
public partial class DailySalesDrillDownWindow : DialogBase
{
    private const string AllNode = "All";
    private readonly StoreData _store;
    private readonly CashRegisterInfo? _register;
    private readonly TextBox _location;
    private IReadOnlyList<StoreData.ItemSalesRow> _sales = [];
    private List<SalesDrillRow> _rows = [];
    private string _search = "";

    public DailySalesDrillDownWindow(StoreData store, CashRegisterInfo? register, string location, DateTime from, DateTime to)
    {
        InitializeComponent();
        _store = store;
        _register = register;
        (_location, _) = PageBits.LocationPicker(LocationRow, store, this, LoadSales);
        _location.Text = location.Length > 0 ? location : store.Locations.FirstOrDefault()?.ShopName ?? "";
        FromDate.SelectedDate = from;
        ToDate.SelectedDate = to;
        // White like the reference; SmartPOS has one tree, so the text always stays "Default".
        TreeBox.TextChanged += (_, _) => TreeBox.Text = "Default";
        PreviewKeyDown += Window_PreviewKeyDown;
        LoadSales();
        Loaded += (_, _) => FocusGrid(DrillGrid);
    }

    private SalesDrillRow? Selected => DrillGrid.SelectedItem as SalesDrillRow;

    /// <summary>The tree node picked: (category, brand); null parts mean "all".</summary>
    private (string? Category, string? Brand) Node => (CategoryTree.SelectedItem as TreeViewItem)?.Tag switch
    {
        ValueTuple<string, string> t => (t.Item1, t.Item2),
        string c when c != AllNode => (c, null),
        _ => (null, null),
    };

    protected override void Accept() => DialogResult = true;

    /// <summary>The From / To bounds; with Time Range the typed times, otherwise whole days.</summary>
    private (DateTime From, DateTime To)? Range()
    {
        var from = (FromDate.SelectedDate ?? DateTime.Today).Date;
        var to = (ToDate.SelectedDate ?? DateTime.Today).Date;
        if (TimeRangeCheck.IsChecked != true) return (from, to.AddDays(1).AddTicks(-1));
        if (!TryTime(FromTime.Text, out var start) || !TryTime(ToTime.Text, out var end))
        {
            MessageWindow.ShowInfo(this, "Information", "Enter the time as hh:mm AM/PM.");
            return null;
        }
        return (from + start, to + end.Add(TimeSpan.FromSeconds(59)));
    }

    private static bool TryTime(string text, out TimeSpan time)
    {
        time = default;
        if (!DateTime.TryParseExact(text.Trim(), ["h:mm tt", "hh:mm tt", "h:mmtt", "HH:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)) return false;
        time = t.TimeOfDay;
        return true;
    }

    private void LoadSales()
    {
        if (Range() is not { } range) return;
        _sales = _store.ItemSales(range.From, range.To, _location.Text.Length > 0 ? _location.Text : null, withTime: true)
            .Where(r => r.SalesQuantity != 0 || r.ReturnQuantity != 0).ToList();
        TotalText.Text = _sales.Sum(r => r.TotalAmount).ToString("N2", CultureInfo.CurrentCulture);
        BuildTree();
    }

    private void BuildTree()
    {
        CategoryTree.Items.Clear();
        var root = new TreeViewItem { Header = StockDrillDownWindow.TreeHeader(AllNode, open: true), Tag = AllNode, IsExpanded = true };
        // Live original (21 Dec 2026): the tree lists every category of the catalogue, sold or not; the grid lists only sales.
        foreach (var category in _store.Catalog.All().GroupBy(p => p.Category).Where(g => g.Key.Length > 0).OrderBy(g => g.Key))
        {
            var node = new TreeViewItem { Header = StockDrillDownWindow.TreeHeader(category.Key, open: false), Tag = category.Key };
            foreach (var brand in category.Select(p => p.Brand).Where(b => b.Length > 0).Distinct().Order())
                node.Items.Add(new TreeViewItem { Header = StockDrillDownWindow.TreeHeader(brand, open: false), Tag = (category.Key, brand) });
            root.Items.Add(node);
        }
        CategoryTree.Items.Add(root);
        root.IsSelected = true;
        Reload();
    }

    private static SalesDrillRow Sum(string name, string category, string brand, IEnumerable<StoreData.ItemSalesRow> rows)
    {
        var list = rows.ToList();
        return new(name, category, brand, list.Sum(r => r.SalesQuantity), list.Sum(r => r.SalesAmount), list.Sum(r => r.ReturnQuantity), list.Sum(r => r.ReturnAmount), null);
    }

    private void Reload()
    {
        var (category, brand) = Node;
        var under = _sales.Where(s => (category is null || s.Category == category) && (brand is null || s.Brand == brand)).ToList();
        string level;
        if (ItemsRadio.IsChecked == true || brand is not null)
        {
            level = "Items";
            _rows = under.Select(s => new SalesDrillRow(s.ItemName, s.Category, s.Brand, s.SalesQuantity, s.SalesAmount, s.ReturnQuantity, s.ReturnAmount, s))
                .OrderBy(r => r.Name).ToList();
        }
        else if (category is null)
        {
            level = "Category";
            _rows = under.GroupBy(s => s.Category).Select(g => Sum(g.Key, g.Key, "", g)).OrderBy(r => r.Name).ToList();
        }
        else
        {
            level = "Brand";
            _rows = under.GroupBy(s => s.Brand).Select(g => Sum(g.Key.Length > 0 ? g.Key : "(No Brand)", category, g.Key, g)).OrderBy(r => r.Name).ToList();
        }
        if (_search.Length > 0) _rows = _rows.Where(r => $"{r.Name} {r.Barcode} {r.SearchCode}".Contains(_search, StringComparison.OrdinalIgnoreCase)).ToList();
        SetColumns(level);
        DrillGrid.ItemsSource = _rows;
        DrillGrid.SelectedItem = _rows.FirstOrDefault();
        PathText.Text = string.Join("  ", new[] { category, brand }.Where(p => p is not null));
        RecordsText.Text = $"Total Records : {_rows.Count}";
        UpdateTiles();
    }

    private void SetColumns(string level)
    {
        DrillGrid.Columns.Clear();
        if (level == "Items")
        {
            Text("Barcode", "Barcode", 112);
            Text("Item Name", "Name", 170);
            Text("Search Code", "SearchCode", 80);
            Text("Category", "Category", 110);
        }
        else Text(level, "Name", 170);
        Number("Sales Quantity", "SalesQuantity", 80, "0.###");
        Number("Sales Amount", "SalesAmount", 95, "N2");
        Number("Return Quantity", "ReturnQuantity", 80, "0.###");
        Number("Return Amount", "ReturnAmount", 95, "N2");
        Number("Total Amount", "TotalAmount", 95, "N2");
        Number("Total Quantity", "TotalQuantity", 80, "0.###");
    }

    private void Text(string header, string path, double width) => DrillGrid.Columns.Add(new DataGridTextColumn
    {
        Header = header, Width = width, Binding = new Binding(path), ElementStyle = (Style)Resources["DrillCell"],
    });

    private void Number(string header, string path, double width, string format) => DrillGrid.Columns.Add(new DataGridTextColumn
    {
        Header = header, Width = width, Binding = new Binding(path) { StringFormat = format }, SortMemberPath = path,
        ElementStyle = (Style)Resources["DrillNumberCell"],
    });

    /// <summary>The document tiles need an item row, as in the reference (greyed at category level).</summary>
    private void UpdateTiles() => InvoicesTile.IsEnabled = ReturnsTile.IsEnabled = Selected?.Item is not null;

    private void CategoryTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (CategoryTree.SelectedItem is not null) Reload();
    }

    private void DrillGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    private void TreePick_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Category Tree", "SmartPOS has one category tree, Default. Other category trees are not built yet.");

    private void Apply_Click(object sender, RoutedEventArgs e) => BuildTree();

    private void ViewDetails_Click(object sender, RoutedEventArgs e) => LoadSales();

    private void TimeRange_Click(object sender, RoutedEventArgs e) =>
        FromTime.Visibility = ToTime.Visibility = TimeRangeCheck.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>Radio Checked (mouse, Space or UI Automation). Ignored while the window is still being built.</summary>
    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) Reload();
    }

    /// <summary>Opens a category or brand row: selects it in the tree.</summary>
    private void Drill()
    {
        if (Selected is not { Item: null } row) return;
        var root = (TreeViewItem)CategoryTree.Items[0];
        foreach (TreeViewItem category in root.Items)
        {
            if ((string)category.Tag != row.Category) continue;
            category.IsExpanded = true;
            if (row.Brand.Length == 0 || Node.Category == null) { category.IsSelected = true; break; }
            foreach (TreeViewItem brand in category.Items)
                if (brand.Tag is (string _, string b) && b == row.Brand) { brand.IsSelected = true; break; }
            break;
        }
        FocusGrid(DrillGrid);
    }

    private void DrillGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Drill();

    private void DrillGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { Drill(); e.Handled = true; }
    }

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
        NextLevelRadio.IsChecked = true;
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
            if (!$"{row.Name} {row.Barcode} {row.SearchCode}".Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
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

    private void Invoices_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Item is not { } row) return;
        if (_register is null) { MessageWindow.ShowInfo(this, Title, "View Sales Invoices needs a cash register."); return; }
        var context = new SalesInvoiceManagerContext(_store, [], _register) { ItemCode = row.Item.Code };
        new SalesInvoiceManagerWindow(context, isPicker: false) { Owner = this }.ShowDialog();
    }

    private void Returns_Click(object sender, RoutedEventArgs e)
    {
        if (Selected?.Item is not { } row) return;
        var code = row.Item.Code;
        var rows = _store.Returns
            .SelectMany(r => r.Items.Where(i => i.Line.Product.Code == code)
                .Select(i => new { r.Date, r.Number, Invoice = r.Invoice?.Number ?? "", r.Customer, i.Line.Quantity, Amount = i.Line.LineTotal }))
            .OrderByDescending(r => r.Date).ToList();
        new ListReportWindow("Sales Returns", $"Sales returns of {row.ItemName}",
        [
            new ReportColumn("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new ReportColumn("Sales Return Number", "Number", 130),
            new ReportColumn("Invoice Number", "Invoice", 110), new ReportColumn("Customer", "Customer", 160),
            new ReportColumn("Quantity", "Quantity", 70, true), new ReportColumn("Amount", "Amount", 90, true, "N2"),
        ], rows) { Owner = this }.ShowDialog();
    }
}
