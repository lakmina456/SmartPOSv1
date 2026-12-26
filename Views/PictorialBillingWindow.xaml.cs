using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Pictorial Billing: touch billing with item pictures. It works on the same invoice as the billing screen
/// (same view model), so everything added here is on the main invoice too. Same F-keys as the main screen.
/// </summary>
public partial class PictorialBillingWindow : Window
{
    private const int PageSize = 40;

    public static readonly DependencyProperty TileWidthProperty =
        DependencyProperty.Register(nameof(TileWidth), typeof(double), typeof(PictorialBillingWindow), new PropertyMetadata(96.0));

    private readonly BillingViewModel _vm;
    private List<Product> _filtered = [];
    private int _page;
    private readonly List<string> _levelValues = [];
    private IReadOnlyList<FilterGroup> _filterGroups = [];
    private IReadOnlyList<string> _order = ["Category", "Brand", "Type"];
    private int _level;

    public PictorialBillingWindow(BillingViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        _order = vm.CategoryTreeOrder("Default");
        vm.InvoiceSaved += Vm_InvoiceSaved;
        Closed += (_, _) => vm.InvoiceSaved -= Vm_InvoiceSaved;
        Filter();
        Loaded += (_, _) => ItemNameBox.Focus();
    }

    public double TileWidth
    {
        get => (double)GetValue(TileWidthProperty);
        set => SetValue(TileWidthProperty, value);
    }

    // ================= Product tiles =================

    private void Filter()
    {
        var q = SearchBox.Text.Trim();
        // Ticks of one field widen the choice; each field with a tick narrows it.
        var ticked = _filterGroups.Select(g => (g.Field, Values: g.Ticked())).Where(g => g.Values.Count > 0).ToList();
        IEnumerable<Product> items = _vm.Products.Where(p =>
            Enumerable.Range(0, _levelValues.Count).All(i => string.Equals(FieldOf(p, _order[i]), _levelValues[i], StringComparison.OrdinalIgnoreCase)) &&
            ticked.All(g => g.Values.Contains(FieldOf(p, g.Field))) &&
            (q.Length == 0 || p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Code.Contains(q, StringComparison.OrdinalIgnoreCase)));
        items = DisplayByCombo.SelectedIndex switch
        {
            1 => items.OrderBy(p => p.Name),
            2 => items.OrderBy(p => p.Price),
            3 => items.OrderByDescending(p => p.Stock),
            _ => items.OrderBy(p => p.Code),
        };
        _filtered = items.ToList();
        _page = 0;
        ShowPage();
    }

    private void ShowPage()
    {
        var page = _filtered.Skip(_page * PageSize).Take(PageSize).ToList();
        ProductList.ItemsSource = page;
        ProductList.SelectedIndex = page.Count > 0 ? 0 : -1;
        RecordsText.Text = $"Showing \"{page.Count}\" Records";
        NextPageLink.IsEnabled = (_page + 1) * PageSize < _filtered.Count || _page > 0;
    }

    private void NextPage_Click(object sender, RoutedEventArgs e)
    {
        // Wraps back to the first page after the last one.
        _page = (_page + 1) * PageSize < _filtered.Count ? _page + 1 : 0;
        ShowPage();
    }

    private void AddProduct(Product product)
    {
        _vm.AddPicturedProduct(product);
        if (_vm.SelectedLine is { } line) MiniGrid.ScrollIntoView(line);
    }

    private void ProductList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(ProductList, (DependencyObject)e.OriginalSource) is ListBoxItem { DataContext: Product p })
            AddProduct(p);
    }

    private void ProductList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || ProductList.SelectedItem is not Product p) return;
        e.Handled = true;
        AddProduct(p);
    }

    // ================= Hierarchy filter (behaviour_map/21) =================

    /// <summary>Show Hierarchy Filter: the 200-wide panel with the ticked list of the current level (Category first).</summary>
    private void ToggleFilterPanel_Click(object sender, RoutedEventArgs e)
    {
        FilterPanel.Visibility = FilterPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        if (FilterPanel.Visibility == Visibility.Visible) FillFilterList();
    }

    /// <summary>Show Categories by level: the strip of the first level's values (Category in the Default tree).</summary>
    private void Categories_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryBar.Visibility == Visibility.Visible && _level == 0)
        {
            CategoryBar.Visibility = Visibility.Collapsed;
            return;
        }
        _level = 0;
        _levelValues.Clear();
        ShowLevelBar();
    }

    /// <summary>The next level of the tree under the value picked on the strip (Brand within a Category, then Type).</summary>
    private void SubCategories_Click(object sender, RoutedEventArgs e)
    {
        if (_levelValues.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", $"Please select a {_order[0]} first.");
            return;
        }
        if (_level + 1 >= _order.Count) return;
        _level++;
        ShowLevelBar();
    }

    private void ShowLevelBar()
    {
        CategoryBar.ItemsSource = ItemsAboveLevel().Select(p => FieldOf(p, _order[_level])).Where(v => v.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        CategoryBar.Visibility = Visibility.Visible;
    }

    private void Category_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Content is not string value) return;
        while (_levelValues.Count > _level) _levelValues.RemoveAt(_levelValues.Count - 1);
        _levelValues.Add(value);
        Filter();
    }

    /// <summary>Items that match the values picked on the levels above the current one.</summary>
    private IEnumerable<Product> ItemsAboveLevel() =>
        _vm.Products.Where(p => Enumerable.Range(0, Math.Min(_level, _levelValues.Count))
            .All(i => string.Equals(FieldOf(p, _order[i]), _levelValues[i], StringComparison.OrdinalIgnoreCase)));

    private static string FieldOf(Product p, string field) => p.TreeField(field);

    private void FillFilterList()
    {
        var ticked = _filterGroups.ToDictionary(g => g.Field, g => g.Ticked());
        _filterGroups = _order.Concat(["Category", "Brand", "Type"]).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(field => new FilterGroup(field, _vm.Products.Select(p => FieldOf(p, field)).Where(v => v.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)
                .Select(name => new FilterOption(name) { IsChecked = ticked.GetValueOrDefault(field)?.Contains(name) == true }).ToList()))
            .Where(g => g.Options.Count > 0).ToList();
        FilterGroups.ItemsSource = _filterGroups;
    }

    private void FilterOption_Click(object sender, RoutedEventArgs e) => Filter();

    /// <summary>Refresh Filters: reloads the panel's list from the catalog (items added in Set-Up show up).</summary>
    private void RefreshFilters_Click(object sender, RoutedEventArgs e)
    {
        FillFilterList();
        Filter();
    }

    /// <summary>Unselect All: clears every tick and the picked levels, so all items show again.</summary>
    private void UnselectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var o in _filterGroups.SelectMany(g => g.Options)) o.IsChecked = false;
        _levelValues.Clear();
        _level = 0;
        SearchBox.Text = "";
        CategoryBar.Visibility = Visibility.Collapsed;
        Filter();
    }

    /// <summary>"..." beside Select Category Tree: Category Tree Manager as a picker (behaviour_map/21).</summary>
    private void TreeLookup_Click(object sender, RoutedEventArgs e)
    {
        if (_vm.PickCategoryTree() is { } picked) TreeBox.Text = picked.Tree;
    }

    /// <summary>Apply: the picked tree's field order becomes the levels of the filter panel and the strip.</summary>
    private void ApplyTree_Click(object sender, RoutedEventArgs e)
    {
        _order = _vm.CategoryTreeOrder(TreeBox.Text);
        _levelValues.Clear();
        _level = 0;
        foreach (var o in _filterGroups.SelectMany(g => g.Options)) o.IsChecked = false;
        if (FilterPanel.Visibility == Visibility.Visible) FillFilterList();
        if (CategoryBar.Visibility == Visibility.Visible) ShowLevelBar();
        Filter();
    }

    private void SizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        TileWidth = SizeCombo.SelectedIndex switch { 1 => 132.0, 2 => 72.0, _ => 96.0 };

    private void DisplayByCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) Filter();
    }

    private void Search_Click(object sender, RoutedEventArgs e) => Filter();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Filter();
        ProductList.Focus();
    }

    // ================= Item Name box =================

    private void ItemNameBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var q = ItemNameBox.Text.Trim();
        if (q.Length == 0) return;
        var match = _vm.Products.FirstOrDefault(p => p.Barcode.Equals(q, StringComparison.OrdinalIgnoreCase) ||
                                                     p.Code.Equals(q, StringComparison.OrdinalIgnoreCase))
                    ?? _vm.Products.FirstOrDefault(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            SearchBox.Text = q;
            Filter();
            return;
        }
        AddProduct(match);
        ItemNameBox.Clear();
    }

    /// <summary>Item "..." (behaviour_map/21): Item Manager opens as a picker; the picked item is added.</summary>
    private void ItemLookup_Click(object sender, RoutedEventArgs e)
    {
        if (_vm.PickItem(ItemNameBox.Text.Trim()) is not { } product) return;
        AddProduct(product);
        ItemNameBox.Clear();
        ItemNameBox.Focus();
    }

    // ================= Keys and closing =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.Escape)
        {
            Close();
            e.Handled = true;
            return;
        }
        if (_vm.RunShortcut(key, Keyboard.Modifiers)) e.Handled = true;
    }

    private void Vm_InvoiceSaved(object? sender, EventArgs e)
    {
        if (KeepOpenCheck.IsChecked != true) Close();
    }

    private sealed record FilterGroup(string Field, IReadOnlyList<FilterOption> Options)
    {
        public HashSet<string> Ticked() => Options.Where(o => o.IsChecked).Select(o => o.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
