using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One row of the drill down: a category, brand or type group, or an item (then <see cref="Item"/> is set).</summary>
public sealed record SalesDrillRow(string Name, string Category, string Brand, string Type, decimal SalesQuantity, decimal SalesAmount,
    decimal ReturnQuantity, decimal ReturnAmount, StoreData.ItemSalesRow? Item)
{
    public decimal TotalAmount => SalesAmount - ReturnAmount;
    public decimal TotalQuantity => SalesQuantity - ReturnQuantity;
    public string Barcode => Item?.Barcode ?? "";
    public string SearchCode => Item?.SearchCode ?? "";
}

/// <summary>
/// Daily Sales Drill Down (tutorial D667; checked on the live original 21 Dec 2026, live_parity/D2-002), opened from
/// Set-Up > Daily Sales. The Default category tree is All > Category > ufBrand > ufType. "Show Next level" lists the
/// groups one level under the node picked (double-click or Enter on a group picks it in the tree); under a type there is
/// no next level, so the grid empties and Total Records keeps its last count, as in the original. "Show Items Under
/// Selected Group" lists the items, and only then View Sales Invoices / View Sales Returns are on. Total Amount is the
/// total of the rows shown. Column widths and row heights follow the original's auto-size grid (<see cref="AutoGrid"/>).
/// </summary>
public partial class DailySalesDrillDownWindow : DialogBase
{
    /// <summary>A tree node: depth 0 All, 1 a category, 2 a brand, 3 a type.</summary>
    private sealed record DrillNode(int Depth, string Category, string Brand, string Type);

    private static readonly string[] LevelHeaders = ["Category", "ufBrand", "ufType"];

    private readonly StoreData _store;
    private readonly TextBox _location;
    private readonly AutoGrid _auto;
    private readonly Dictionary<string, double> _widths = [];
    private IReadOnlyList<StoreData.ItemSalesRow> _sales = [];
    private List<SalesDrillRow> _rows = [];
    private string _search = "";

    public DailySalesDrillDownWindow(StoreData store, CashRegisterInfo? register, string location, DateTime from, DateTime to)
    {
        InitializeComponent();
        _store = store;
        _auto = new AutoGrid(DrillGrid);
        (_location, var dots) = PageBits.LocationPicker(LocationRow, store, this, LoadSales);
        var label = (TextBlock)LocationRow.Children[0];
        label.Text = "Select Business Location :";
        label.Width = 129;
        label.Margin = new Thickness(3, 0, 0, 0);
        label.VerticalAlignment = VerticalAlignment.Top;
        _location.Width = 253;
        _location.Height = 20;
        _location.Background = (System.Windows.Media.Brush)FindResource("WindowBrush"); // white in the original
        dots.Width = 26;
        dots.Height = 20;
        dots.Margin = new Thickness(0);
        _location.Text = location.Length > 0 ? location : store.Locations.FirstOrDefault()?.ShopName ?? "";
        FromDate.SelectedDate = from;
        ToDate.SelectedDate = to;
        // White like the reference; SmartPOS has one tree, so the text always stays "Default".
        TreeBox.TextChanged += (_, _) => TreeBox.Text = "Default";
        PreviewKeyDown += Window_PreviewKeyDown;
        RecordsText.Text = "Total Records : 0";
        LoadSales();
        Loaded += (_, _) => FocusGrid(DrillGrid);
    }

    private SalesDrillRow? Selected => DrillGrid.SelectedItem as SalesDrillRow;

    private DrillNode Node => (CategoryTree.SelectedItem as TreeViewItem)?.Tag as DrillNode ?? new DrillNode(0, "", "", "");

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

    private string? LocationFilter => _location.Text.Length > 0 ? _location.Text : null;

    private void LoadSales()
    {
        if (Range() is not { } range) return;
        _sales = _store.ItemSales(range.From, range.To, LocationFilter, withTime: true)
            .Where(r => r.SalesQuantity != 0 || r.ReturnQuantity != 0).ToList();
        BuildTree();
    }

    private static TreeViewItem TreeNode(string text, DrillNode node, bool open = false) =>
        new() { Header = text, Tag = node, IsExpanded = open };

    /// <summary>Every category of the catalogue (sold or not, as in the original), its brands and their types.</summary>
    private void BuildTree()
    {
        CategoryTree.Items.Clear();
        var root = TreeNode("All", new DrillNode(0, "", "", ""), open: true);
        foreach (var category in _store.Catalog.All().Where(p => p.Category.Length > 0).GroupBy(p => p.Category).OrderBy(g => g.Key))
        {
            var categoryNode = TreeNode(category.Key, new DrillNode(1, category.Key, "", ""));
            foreach (var brand in category.Where(p => p.Brand.Length > 0).GroupBy(p => p.Brand).OrderBy(g => g.Key))
            {
                var brandNode = TreeNode(brand.Key, new DrillNode(2, category.Key, brand.Key, ""));
                foreach (var type in brand.Select(p => p.ItemType).Where(t => t.Length > 0).Distinct().Order())
                    brandNode.Items.Add(TreeNode(type, new DrillNode(3, category.Key, brand.Key, type)));
                categoryNode.Items.Add(brandNode);
            }
            root.Items.Add(categoryNode);
        }
        CategoryTree.Items.Add(root);
        root.IsSelected = true;
        Reload();
    }

    private static SalesDrillRow Sum(string name, DrillNode node, string brand, string type, IEnumerable<StoreData.ItemSalesRow> rows)
    {
        var list = rows.ToList();
        return new(name, list.Count > 0 ? list[0].Category : node.Category, brand, type, list.Sum(r => r.SalesQuantity), list.Sum(r => r.SalesAmount),
            list.Sum(r => r.ReturnQuantity), list.Sum(r => r.ReturnAmount), null);
    }

    private static readonly AutoColumn[] Numbers =
    [
        new("Sales Quantity", "SalesQuantity", "0.###"), new("Sales Amount", "SalesAmount", "N2", Number: true),
        new("Return Quantity", "ReturnQuantity", "0.###"), new("Return Amount", "ReturnAmount", "N2", Number: true),
        new("Total Amount", "TotalAmount", "N2", Number: true), new("Total Quantity", "TotalQuantity", "0.###"),
    ];

    private static readonly AutoColumn[] ItemColumns =
    [
        new("Barcode", "Barcode"), new("Item Name", "Name", HeaderOnly: true), new("Search Code", "SearchCode"), new("Category", "Category"), .. Numbers,
    ];

    private void Reload()
    {
        var node = Node;
        var under = _sales.Where(s => (node.Depth < 1 || s.Category == node.Category) && (node.Depth < 2 || s.Brand == node.Brand)
            && (node.Depth < 3 || s.ItemType == node.Type)).ToList();
        AutoColumn[] columns;
        var leaf = false;
        if (ItemsRadio.IsChecked == true)
        {
            columns = ItemColumns;
            _rows = under.Select(s => new SalesDrillRow(s.ItemName, s.Category, s.Brand, s.ItemType, s.SalesQuantity, s.SalesAmount, s.ReturnQuantity, s.ReturnAmount, s))
                .OrderBy(r => r.Name).ToList();
        }
        else
        {
            leaf = node.Depth >= LevelHeaders.Length;
            columns = [new(LevelHeaders[Math.Min(node.Depth, LevelHeaders.Length - 1)], "Name",
                Sorted: System.ComponentModel.ListSortDirection.Ascending), .. Numbers];
            _rows = node.Depth switch
            {
                0 => under.GroupBy(s => s.Category).Select(g => Sum(g.Key, node, "", "", g)).ToList(),
                1 => under.GroupBy(s => s.Brand).Select(g => Sum(g.Key, node, g.Key, "", g)).ToList(),
                2 => under.GroupBy(s => s.ItemType).Select(g => Sum(g.Key, node, node.Brand, g.Key, g)).ToList(),
                _ => [],
            };
            _rows = _rows.OrderBy(r => r.Name).ToList();
        }
        if (_search.Length > 0) _rows = _rows.Where(r => $"{r.Name} {r.Barcode} {r.SearchCode}".Contains(_search, StringComparison.OrdinalIgnoreCase)).ToList();
        _auto.Show(columns, _rows, keepWidths: _widths);
        DrillGrid.SelectedItem = _rows.FirstOrDefault();
        PathText.Text = GridAutoSize.AsLabel(string.Join(" > ", new[] { node.Category, node.Brand, node.Type }.Where(p => p.Length > 0)));
        TotalText.Text = Format(_rows.Sum(r => r.TotalAmount));
        // Live original: under a type there is no next level; the grid empties and the count is not refreshed.
        if (!leaf) RecordsText.Text = $"Total Records : {_rows.Count}";
        UpdateTiles();
    }

    /// <summary>The document tiles need an item row (greyed for groups, as in the original).</summary>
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

    /// <summary>Time Range: the original shows the time inside the date box; SmartPOS splits the same 150 px into date and time.</summary>
    private void TimeRange_Click(object sender, RoutedEventArgs e)
    {
        var on = TimeRangeCheck.IsChecked == true;
        FromTime.Visibility = ToTime.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        FromDate.Width = ToDate.Width = on ? 90 : 150;
    }

    /// <summary>Radio Checked (mouse, Space or UI Automation). Ignored while the window is still being built.</summary>
    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) Reload();
    }

    /// <summary>Opens a group row: picks its node in the tree (the tree opens down to it).</summary>
    private void Drill()
    {
        if (Selected is not { Item: null } row || ItemsRadio.IsChecked == true) return;
        var depth = Node.Depth + 1;
        if (depth > LevelHeaders.Length) return;
        var target = depth switch
        {
            1 => new DrillNode(1, row.Category, "", ""),
            2 => new DrillNode(2, row.Category, row.Brand, ""),
            _ => new DrillNode(3, row.Category, row.Brand, row.Type),
        };
        var item = Find((TreeViewItem)CategoryTree.Items[0], target);
        if (item is null) return;
        for (var parent = item.Parent as TreeViewItem; parent is not null; parent = parent.Parent as TreeViewItem) parent.IsExpanded = true;
        item.IsSelected = true;
        FocusGrid(DrillGrid);
    }

    private static TreeViewItem? Find(TreeViewItem from, DrillNode node)
    {
        if (Equals(from.Tag, node)) return from;
        foreach (TreeViewItem child in from.Items)
            if (Find(child, node) is { } hit) return hit;
        return null;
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

    private void ShowDocuments(bool returns)
    {
        if (Selected?.Item is not { } row || Range() is not { } range) return;
        var lines = returns
            ? _store.ItemReturnLines(row.Item.Code, range.From, range.To, LocationFilter, withTime: true)
            : _store.ItemInvoiceLines(row.Item.Code, range.From, range.To, LocationFilter, withTime: true);
        new ItemDocumentsWindow(returns, lines) { Owner = this }.ShowDialog();
    }

    private void Invoices_Click(object sender, RoutedEventArgs e) => ShowDocuments(returns: false);

    private void Returns_Click(object sender, RoutedEventArgs e) => ShowDocuments(returns: true);
}
