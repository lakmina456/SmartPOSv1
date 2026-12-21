using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Sales Invoice Quantity Drill Down, opened by the Quantity Total link on billing (live original, 21 Dec 2026). The tree lists
/// All and the categories of the items on the invoice. "Show Next level" lists the categories under the node picked; a category,
/// or "Show Items Under Selected Group", lists the invoice lines. Sales Price is the line total (after discount, with tax);
/// Purchase Price is the quantity times the item's last purchase price. Total Quantity is the sum of the rows shown.
/// </summary>
public partial class QuantityDrillDownWindow : DialogBase
{
    private const string AllNode = "All";
    private readonly IReadOnlyList<InvoiceLine> _lines;
    private List<DrillRow> _rows = [];
    private string _search = "";

    public QuantityDrillDownWindow(IReadOnlyList<InvoiceLine> lines)
    {
        InitializeComponent();
        _lines = lines;
        BuildTree();
        // The reference's box is white (not the grey read-only look). SmartPOS has one tree, so the text always stays "Default".
        TreeBox.TextChanged += (_, _) => TreeBox.Text = "Default";
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => FocusGrid(DrillGrid);
    }

    private DrillRow? Selected => DrillGrid.SelectedItem as DrillRow;
    private string Node => (CategoryTree.SelectedItem as TreeViewItem)?.Tag as string ?? AllNode;

    protected override void Accept() => DialogResult = true;

    private void BuildTree()
    {
        CategoryTree.Items.Clear();
        var root = new TreeViewItem { Header = StockDrillDownWindow.TreeHeader(AllNode, open: true), Tag = AllNode, IsExpanded = true };
        foreach (var category in _lines.Select(l => l.Product.Category).Distinct().Order())
            root.Items.Add(new TreeViewItem { Header = StockDrillDownWindow.TreeHeader(category, open: false), Tag = category });
        CategoryTree.Items.Add(root);
        root.IsSelected = true;
    }

    private void CategoryTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e) => Reload();

    private void TreePick_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Category Tree", "SmartPOS has one category tree, Default. Other category trees are not built yet.");

    private void Apply_Click(object sender, RoutedEventArgs e) => BuildTree();

    private static DrillRow ForLine(InvoiceLine l) =>
        new(l.Product.Name, l.Quantity, l.LineTotal, l.Quantity * l.Product.LastPurchasePrice, l.Product, l.Product.Category);

    private void Reload(DrillRow? keep = null)
    {
        var node = Node;
        if (ItemsRadio.IsChecked == true || node != AllNode)
        {
            _rows = _lines.Where(l => node == AllNode || l.Product.Category == node).Select(ForLine).OrderBy(r => r.Name).ToList();
            NameColumn.Header = "Item Name";
        }
        else
        {
            _rows = _lines.GroupBy(l => l.Product.Category)
                .Select(g => new DrillRow(g.Key, g.Sum(l => l.Quantity), g.Sum(l => l.LineTotal), g.Sum(l => l.Quantity * l.Product.LastPurchasePrice), null, g.Key))
                .OrderBy(r => r.Name).ToList();
            NameColumn.Header = "Category";
        }
        if (_search.Length > 0) _rows = _rows.Where(r => r.Name.Contains(_search, StringComparison.OrdinalIgnoreCase)).ToList();
        DrillGrid.ItemsSource = _rows;
        DrillGrid.SelectedItem = keep is not null ? _rows.FirstOrDefault(r => r.Name == keep.Name) ?? _rows.FirstOrDefault() : _rows.FirstOrDefault();
        QuantityText.Text = _rows.Sum(r => r.Quantity).ToString("N2", CultureInfo.CurrentCulture);
        RecordsText.Text = $"Total Records : {_rows.Count}";
    }

    /// <summary>Radio Checked (mouse, Space or UI Automation). Ignored while the window is still being built.</summary>
    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) Reload(Selected);
    }

    /// <summary>Opens a category: selects it in the tree.</summary>
    private void Drill()
    {
        if (Selected is not { Product: null } row) return;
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
}
