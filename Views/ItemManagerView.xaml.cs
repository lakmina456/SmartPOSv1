using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One ticked entry of the Item Manager filter panel (a category, brand or type).</summary>
public sealed class FilterOption(string name) : ObservableObject
{
    private bool _isChecked;
    public string Name { get; } = name;
    public bool IsChecked { get => _isChecked; set => SetProperty(ref _isChecked, value); }
}

/// <summary>
/// Set-Up > Items (07_Items/0053, 0058): the tool strip, the Category / Brand / Type filter panel, and the item list
/// with pictures. New items list first. Add, Edit and View open the item form; the history tiles open the Sales
/// Invoice Manager (0060) or Sales Return Manager filtered to the item, or a plain history list.
/// Keys: Insert add, Enter edit, Delete delete, Ctrl+F search, F3 next match.
/// </summary>
public partial class ItemManagerView : UserControl, ISetUpPage
{
    private const int PageSize = 25;

    private readonly SetUpContext _context;
    private readonly Action<string> _openById;
    private readonly ObservableCollection<FilterOption> _categories = [];
    private readonly ObservableCollection<FilterOption> _brands = [];
    private readonly ObservableCollection<FilterOption> _types = [];
    private readonly ObservableCollection<FilterOption> _levelCategories = [];
    private readonly ObservableCollection<FilterOption> _levelBrands = [];
    private FilterMode _mode = FilterMode.Filter;
    private bool _pictureView;
    private List<Product> _matches = [];
    private int _shown;
    private string _tree = "Default";
    private readonly AutoGrid _auto;
    private string _searchText = "";

    public ItemManagerView(SetUpContext context, Action<string> openById)
    {
        InitializeComponent();
        Access.HideDenied(this, context.Store);
        _auto = new AutoGrid(ItemGrid);
        _context = context;
        _openById = openById;
        CategoryList.ItemsSource = _categories;
        BrandList.ItemsSource = _brands;
        TypeList.ItemsSource = _types;
        LevelCategoryList.ItemsSource = _levelCategories;
        LevelBrandList.ItemsSource = _levelBrands;
        PreviewKeyDown += View_PreviewKeyDown;
        SetSize();
        ShowMode(FilterMode.Filter);
        Loaded += (_, _) => FocusList();
    }

    private ProductCatalog Catalog => _context.Catalog;
    private Product? Selected => ItemGrid.SelectedItem as Product;

    /// <summary>The five panes of the filter panel (D668 p1-p5).</summary>
    private enum FilterMode { List, Filter, Tree, Level, Collection }

    /// <summary>A row of Show Collection List: an item collection from Set-Up > Collections.</summary>
    private sealed record CollectionRow(string Name, string Description, decimal DisplayIndex, IReadOnlyCollection<string> Members);
    private Window Owner => Window.GetWindow(this)!;

    /// <summary>Runs each time Items is opened from the side tool bar: the catalog may have changed (GRN, billing).</summary>
    public void Refresh()
    {
        LoadFilterLists();
        Reload(Selected);
    }

    // ================= List =================

    private void LoadFilterLists()
    {
        Fill(_categories, CategoryNames());
        Fill(_brands, Catalog.Brands());
        Fill(_types, Catalog.ItemTypes());
        LoadModeLists();
    }

    private List<string> CategoryNames() =>
        Catalog.ItemCategories.Select(c => c.Name).Concat(Catalog.Categories())
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>Refills a filter list and keeps the ticks of names still in use.</summary>
    private static void Fill(ObservableCollection<FilterOption> list, IEnumerable<string> names)
    {
        var ticked = list.Where(o => o.IsChecked).Select(o => o.Name).ToHashSet();
        list.Clear();
        foreach (var name in names.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase))
            list.Add(new FilterOption(name) { IsChecked = ticked.Contains(name) });
    }

    /// <summary>Rebuilds the matching items (search, ticks, Show Inactive Items Only) and shows the first page.</summary>
    private void Reload(Product? keep = null)
    {
        var inactiveOnly = InactiveCheck.IsChecked == true;
        var inPane = PaneFilter();
        _matches = Catalog.AllForManager()
            .Where(p => inactiveOnly ? !p.IsActive : p.IsActive)
            .Where(inPane)
            .Where(Matches)
            .ToList();
        _shown = Math.Min(PageSize, _matches.Count);
        if (keep is not null)
        {
            var index = _matches.FindIndex(p => p.Code == keep.Code);
            if (index >= _shown) _shown = Math.Min(_matches.Count, (index / PageSize + 1) * PageSize);
        }
        ShowPage(keep);
    }

    private static HashSet<string> Ticked(IEnumerable<FilterOption> list) =>
        list.Where(o => o.IsChecked).Select(o => o.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

    private bool Matches(Product p)
    {
        if (_searchText.Length == 0) return true;
        return new[] { p.Name, p.Barcode, p.Code, p.SearchCode, p.Category, p.Brand, p.ItemType, p.Hsn, p.Keywords }
            .Any(v => v.Contains(_searchText, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Sized to their content (0053, 0058).</summary>
    private List<AutoColumn> Columns(bool byName)
    {
        List<AutoColumn> columns = [];
        if (ImagesCheck.IsChecked == true) columns.Add(new("Image", "PicturePath", FixedWidth: 100, Sortable: false) { IsImage = true });
        columns.AddRange([new("Item Name", "Name", Sorted: byName ? System.ComponentModel.ListSortDirection.Ascending : null), new("Barcode", "Barcode"),
            new("Search Code", "SearchCode"), new("MRP", "Mrp", "N2", Number: true), new("Sales Price", "Price", "N2", Number: true)]);
        if (PurchasePriceCheck.IsChecked == true) columns.Add(new("Last Purchase Price", "LastPurchasePrice", "N2", Number: true));
        columns.AddRange([new("Sales Measuring Unit", "Unit"), new("Purchase Measuring Unit", "PurchaseUnit"), new("Sales Tax Name", "SalesTaxName"),
            new("Sales Tax Percent", "SalesTaxPercentText", Number: true), new("Purchase Tax Name", "PurchaseTaxName"),
            new("Purchase Tax Percent", "PurchaseTaxPercentText", Number: true), new("Category", "Category"), new("Brand", "Brand"), new("Type", "ItemType"),
            new("Stock", "Stock", "0.###", Number: true), new("HSN/SAC", "Hsn")]);
        return columns;
    }

    private void ShowPage(Product? keep)
    {
        var rows = _matches.Take(_shown).ToList();
        // Newest items stay on top (0058); a header click sorts as the user asks.
        var byName = rows.Select(p => p.Name).SequenceEqual(rows.Select(p => p.Name).Order(StringComparer.OrdinalIgnoreCase));
        _auto.Show(Columns(byName), rows, null);
        PictureList.ItemsSource = rows;
        var select = keep is null ? null : rows.FirstOrDefault(p => p.Code == keep.Code);
        ItemGrid.SelectedItem = select ?? rows.FirstOrDefault();
        PictureList.SelectedItem = ItemGrid.SelectedItem;
        if (ItemGrid.SelectedItem is not null)
        {
            ItemGrid.ScrollIntoView(ItemGrid.SelectedItem);
            PictureList.ScrollIntoView(ItemGrid.SelectedItem);
        }
        var more = _shown < _matches.Count;
        RecordsText.Text = more ? $"Showing \"{rows.Count}\" Records" : $"Total Records : {rows.Count}";
        NextPageLink.Visibility = more ? Visibility.Visible : Visibility.Hidden;
        UpdateToolBar();
    }

    private void NextPage_Click(object sender, RoutedEventArgs e)
    {
        _shown = Math.Min(_matches.Count, _shown + PageSize);
        ShowPage(Selected);
    }

    private void UpdateToolBar()
    {
        var item = Selected;
        var any = item is not null;
        foreach (var tile in new[] { EditTile, ViewTile, DeleteTile, ScaleTile, PurchasePriceTile, SalesPriceTile, StockTile,
                     BatchTile, ChangePriceTile, SalesHistoryTile, ReturnHistoryTile, PurchaseHistoryTile })
            tile.IsEnabled = any;
        // Grey in the reference for an item without a bill of material / sort definition (0053).
        BomTile.IsEnabled = item?.Flags.HasFlag(ItemFlags.HasBom) == true;
        SortTile.IsEnabled = item?.Flags.HasFlag(ItemFlags.IsSortable) == true;
    }

    private void ItemGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateToolBar();

    /// <summary>Picture View shares the grid's selection, so every tile on the tool strip works on the picked picture.</summary>
    private void PictureList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PictureList.SelectedItem is Product item && !ReferenceEquals(ItemGrid.SelectedItem, item)) ItemGrid.SelectedItem = item;
    }

    private void FocusList()
    {
        if (_pictureView)
        {
            if (PictureList.SelectedItem is { } picked && PictureList.ItemContainerGenerator.ContainerFromItem(picked) is ListBoxItem tile) tile.Focus();
            else PictureList.Focus();
            return;
        }
        ItemGrid.Focus();
        if (ItemGrid.SelectedItem is null || ItemGrid.Columns.Count == 0) return;
        ItemGrid.ScrollIntoView(ItemGrid.SelectedItem);
        ItemGrid.CurrentCell = new DataGridCellInfo(ItemGrid.SelectedItem, ItemGrid.Columns[ImagesCheck.IsChecked == true ? 1 : 0]);
    }

    // ================= Search and options =================

    private void Search_Click(object sender, RoutedEventArgs e) => RunSearch();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        RunSearch();
    }

    private void RunSearch()
    {
        _searchText = SearchBox.Text.Trim();
        Reload();
        if (_matches.Count == 0)
            MessageWindow.ShowInfo(Owner, "Items", $"No item matches \"{_searchText}\".");
        FocusList();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _searchText = "";
        ClearPaneSelection();
        InactiveCheck.IsChecked = false;
        Reload();
        FocusList();
    }

    /// <summary>-> (F3): selects the next shown item that matches the search box, wrapping round.</summary>
    private void Next_Click(object sender, RoutedEventArgs e) => SelectNextMatch();

    private void SelectNextMatch()
    {
        var key = SearchBox.Text.Trim();
        if (ItemGrid.ItemsSource is not List<Product> rows || rows.Count == 0) return;
        var start = Selected is null ? -1 : rows.IndexOf(Selected);
        for (var step = 1; step <= rows.Count; step++)
        {
            var candidate = rows[(start + step) % rows.Count];
            if (key.Length == 0 || candidate.Name.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                candidate.Barcode.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                candidate.SearchCode.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                ItemGrid.SelectedItem = candidate;
                FocusList();
                return;
            }
        }
    }

    private void Option_Click(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, InactiveCheck)) Reload(Selected);
        else ShowPage(Selected);
    }

    // ================= Filter panel: five modes (D668) =================

    /// <summary>The filter of the active pane only; the other panes keep their state but do not filter.</summary>
    private Func<Product, bool> PaneFilter()
    {
        switch (_mode)
        {
            case FilterMode.List:
                if (ShowAllCheck.IsChecked == true || CategoryPickGrid.SelectedItem is not string category) return _ => true;
                return p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase);
            case FilterMode.Tree:
                return DrillTree.Picked(CategoryTreeView) is { } node ? node.Holds : _ => true;
            case FilterMode.Level:
                var levelCats = Ticked(_levelCategories);
                var levelBrands = Ticked(_levelBrands);
                return p => (levelCats.Count == 0 || levelCats.Contains(p.Category)) && (levelBrands.Count == 0 || levelBrands.Contains(p.Brand));
            case FilterMode.Collection:
                if (CollectionGrid.SelectedItem is not CollectionRow row) return _ => true;
                return p => row.Members.Contains(p.Code);
            default:
                var cats = Ticked(_categories);
                var brands = Ticked(_brands);
                var types = Ticked(_types);
                return p => (cats.Count == 0 || cats.Contains(p.Category)) && (brands.Count == 0 || brands.Contains(p.Brand))
                    && (types.Count == 0 || types.Contains(p.ItemType));
        }
    }

    private void ShowMode(FilterMode mode)
    {
        _mode = mode;
        var panes = new (FilterMode Mode, FrameworkElement Pane, Border Frame)[]
        {
            (FilterMode.List, ListPane, ListModeFrame), (FilterMode.Filter, FilterPane, FilterModeFrame), (FilterMode.Tree, TreePane, TreeModeFrame),
            (FilterMode.Level, LevelPane, LevelModeFrame), (FilterMode.Collection, CollectionPane, CollectionModeFrame),
        };
        foreach (var (m, pane, frame) in panes)
        {
            var on = m == mode;
            pane.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            if (on)
            {
                frame.SetResourceReference(Border.BorderBrushProperty, "ActiveModeFrameBrush");
                frame.SetResourceReference(Border.BackgroundProperty, "ActiveModeBackBrush");
            }
            else
            {
                frame.BorderBrush = Brushes.Transparent;
                frame.Background = Brushes.Transparent;
            }
        }
    }

    private void SwitchMode(FilterMode mode)
    {
        ShowMode(mode);
        Reload(Selected);
    }

    private void ListMode_Click(object sender, RoutedEventArgs e) => SwitchMode(FilterMode.List);
    private void FilterMode_Click(object sender, RoutedEventArgs e) => SwitchMode(FilterMode.Filter);
    private void TreeMode_Click(object sender, RoutedEventArgs e) => SwitchMode(FilterMode.Tree);
    private void LevelMode_Click(object sender, RoutedEventArgs e) => SwitchMode(FilterMode.Level);
    private void CollectionMode_Click(object sender, RoutedEventArgs e) => SwitchMode(FilterMode.Collection);

    /// <summary>Fills the Categories List, the tree, the level lists and the collections; keeps what is picked where it still exists.</summary>
    private void LoadModeLists()
    {
        var categories = CategoryNames();
        LoadCategoryGrid(categories);
        Fill(_levelCategories, categories);
        LoadLevelBrands();

        LoadTree();
        LoadCollections();
    }

    /// <summary>Show Categories List: the categories matching the search; the first row is picked, as in the original.</summary>
    private void LoadCategoryGrid(List<string> categories)
    {
        var picked = CategoryPickGrid.SelectedItem as string;
        var key = CategorySearchBox.Text.Trim();
        var rows = categories.Where(c => key.Length == 0 || c.Contains(key, StringComparison.OrdinalIgnoreCase)).ToList();
        CategoryPickGrid.ItemsSource = rows;
        CategoryPickGrid.SelectedItem = rows.FirstOrDefault(c => c == picked) ?? rows.FirstOrDefault();
        CategoryRecordsText.Text = $"Total Records : {rows.Count}";
    }

    /// <summary>Show Categories by Level: the Brand list holds the brands of the ticked categories and shows only when one is ticked.</summary>
    private void LoadLevelBrands()
    {
        var categories = Ticked(_levelCategories);
        Fill(_levelBrands, Catalog.AllForManager()
            .Where(p => categories.Contains(p.Category) && p.Brand.Length > 0)
            .Select(p => p.Brand));
        var show = categories.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        LevelBrandHeading.Visibility = show;
        LevelBrandList.Visibility = show;
    }

    /// <summary>Show Categories Tree: the levels of the applied category tree.</summary>
    private void LoadTree() => DrillTree.Fill(CategoryTreeView, Catalog.AllForManager(), _context.Store.CategoryTreeOrder(_tree));

    private void TreePick_Click(object sender, RoutedEventArgs e) => TreeBox.Text = CategoryTreeWindow.Pick(Owner, _context.Store) ?? TreeBox.Text;

    private void LoadCollections()
    {
        var key = CollectionSearchBox.Text.Trim();
        var picked = (CollectionGrid.SelectedItem as CollectionRow)?.Name;
        var rows = _context.Store.Table("collections")
            .Where(r => r.Text("ObjectType") != "Customer")
            .Select(r => new CollectionRow(r.Text("CollectionName"), r.Text("Description"), r.Number("DisplayIndex"),
                r.List("Members").ToHashSet()))
            .Where(r => key.Length == 0 || r.Name.Contains(key, StringComparison.OrdinalIgnoreCase) || r.Description.Contains(key, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        CollectionGrid.ItemsSource = rows;
        CollectionGrid.SelectedItem = rows.FirstOrDefault(r => r.Name == picked);
        CollectionRecordsText.Text = $"Total Records : {rows.Count}";
    }

    private void ModeSelection_Changed(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) Reload(Selected);
    }

    private void CategoryTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (IsLoaded) Reload(Selected);
    }

    /// <summary>Apply builds the tree named in the box and shows all its items.</summary>
    private void TreeApply_Click(object sender, RoutedEventArgs e)
    {
        _tree = TreeBox.Text;
        LoadTree();
        Reload(Selected);
    }

    private void CategorySearch_Click(object sender, RoutedEventArgs e) => LoadModeLists();

    /// <summary>"!": clears the category search and lists every category again.</summary>
    private void CategoryReset_Click(object sender, RoutedEventArgs e)
    {
        CategorySearchBox.Text = "";
        LoadModeLists();
        Reload(Selected);
    }

    /// <summary>"->": picks the next category.</summary>
    private void CategoryNext_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryPickGrid.Items.Count == 0) return;
        CategoryPickGrid.SelectedIndex = (CategoryPickGrid.SelectedIndex + 1) % CategoryPickGrid.Items.Count;
        CategoryPickGrid.ScrollIntoView(CategoryPickGrid.SelectedItem);
    }

    /// <summary>Apply (by level): reloads the lists from the one Default tree and keeps the ticks.</summary>
    private void LevelApply_Click(object sender, RoutedEventArgs e)
    {
        Fill(_levelCategories, CategoryNames());
        LoadLevelBrands();
        Reload(Selected);
    }

    /// <summary>Refresh Filters (by level): reloads the lists and clears the ticks.</summary>
    private void LevelRefresh_Click(object sender, RoutedEventArgs e)
    {
        foreach (var o in _levelCategories.Concat(_levelBrands)) o.IsChecked = false;
        LevelApply_Click(sender, e);
    }

    /// <summary>Unselect All (by level): clears the ticks; the Brand list goes away.</summary>
    private void LevelClear_Click(object sender, RoutedEventArgs e)
    {
        foreach (var o in _levelCategories.Concat(_levelBrands)) o.IsChecked = false;
        LoadLevelBrands();
        Reload(Selected);
    }

    private void CategorySearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        LoadModeLists();
    }

    private void CollectionSearch_Click(object sender, RoutedEventArgs e) => LoadCollections();

    private void CollectionSearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        LoadCollections();
    }

    private void CollectionReset_Click(object sender, RoutedEventArgs e)
    {
        CollectionSearchBox.Text = "";
        LoadCollections();
        Reload(Selected);
    }

    private void CollectionNext_Click(object sender, RoutedEventArgs e)
    {
        if (CollectionGrid.Items.Count == 0) return;
        CollectionGrid.SelectedIndex = (CollectionGrid.SelectedIndex + 1) % CollectionGrid.Items.Count;
        CollectionGrid.ScrollIntoView(CollectionGrid.SelectedItem);
    }

    private void FilterOption_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is FilterOption option && _levelCategories.Contains(option)) LoadLevelBrands();
        Reload(Selected);
    }

    /// <summary>Refresh Filters: reloads the lists (new categories and fields) and clears the ticks (D668 p4).</summary>
    private void RefreshFilters_Click(object sender, RoutedEventArgs e)
    {
        foreach (var o in _categories.Concat(_brands).Concat(_types)) o.IsChecked = false;
        LoadFilterLists();
        Reload(Selected);
    }

    /// <summary>Unselect All: clears every tick.</summary>
    private void ClearFilters_Click(object sender, RoutedEventArgs e)
    {
        foreach (var o in _categories.Concat(_brands).Concat(_types)) o.IsChecked = false;
        Reload(Selected);
    }

    /// <summary>The "!" button: clears the picks of every pane.</summary>
    private void ClearPaneSelection()
    {
        foreach (var o in _categories.Concat(_brands).Concat(_types)) o.IsChecked = false;
        foreach (var o in _levelCategories.Concat(_levelBrands)) o.IsChecked = false;
        LoadLevelBrands();
        ShowAllCheck.IsChecked = true;
        CollectionGrid.UnselectAll();
        if (CategoryTreeView.Items.Count > 0 && CategoryTreeView.Items[0] is TreeViewItem root) root.IsSelected = true;
    }

    /// <summary>Hide Filters: the filter panel collapses and the list takes the full width; Show Filters brings it back.</summary>
    private void TogglePanel_Click(object sender, RoutedEventArgs e)
    {
        var hide = FilterPanel.Visibility == Visibility.Visible;
        FilterPanel.Visibility = hide ? Visibility.Collapsed : Visibility.Visible;
        FilterColumn.Width = hide ? new GridLength(0) : new GridLength(273);
        PanelTile.ToolTip = hide ? "Show Filters" : "Hide Filters";
    }

    /// <summary>Show Picture View / Show List (D668 p7): tiles with picture and name, and a Size box beside the search.</summary>
    private void TogglePictureView_Click(object sender, RoutedEventArgs e)
    {
        _pictureView = !_pictureView;
        PictureList.Visibility = _pictureView ? Visibility.Visible : Visibility.Collapsed;
        ItemFrame.Visibility = _pictureView ? Visibility.Collapsed : Visibility.Visible;
        SizePanel.Visibility = _pictureView ? Visibility.Visible : Visibility.Collapsed;
        ViewTile2.Content = _pictureView ? "/Assets/Toolbar/im_list_view.png" : "/Assets/Toolbar/im_tiles_view.png";
        ViewTile2.Tag = _pictureView ? "/Assets/Toolbar/im_list_view_off.png" : "/Assets/Toolbar/im_tiles_view_off.png";
        ViewTile2.ToolTip = _pictureView ? "Show List" : "Show Picture View";
        PictureList.SelectedItem = ItemGrid.SelectedItem;
        FocusList();
    }

    private void SizeBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => SetSize();

    /// <summary>Picture size of a tile: Default 110, Small 80, Large 160 (the tile width follows).</summary>
    private void SetSize()
    {
        if (PictureList is null) return; // SizeBox raises SelectionChanged while the XAML is still loading
        PictureList.Tag = SizeBox.SelectedIndex switch { 1 => 80d, 2 => 160d, _ => 110d };
    }

    // ================= Add / edit / view / delete =================

    private void Add_Click(object sender, RoutedEventArgs e) => AddItem();

    private void AddItem()
    {
        if (!Access.Allows(Owner, _context.Store, "Item - Add")) return;
        var form = new ItemFormWindow(_context, null, ItemFormMode.Add) { Owner = Owner };
        form.ShowDialog();
        if (form.Saved.Count == 0)
        {
            ReloadAfterRename(form);
            return;
        }
        foreach (var item in form.Saved) _context.Messages.Add($"Item {item.Name} ({item.Barcode}) created.");
        LoadFilterLists();
        // A new item lists first (0058), so clear a search or a filter that would hide it.
        var last = form.Saved[^1];
        if (!_matches.Any(p => p.Code == last.Code)) { SearchBox.Text = _searchText = ""; }
        Reload(Catalog.FindByCode(last.Code));
        if (!_matches.Any(p => p.Code == last.Code)) Reset_Click(this, new RoutedEventArgs());
        FocusList();
    }

    private void Edit_Click(object sender, RoutedEventArgs e) => EditItem();

    private void EditItem()
    {
        if (!Access.Allows(Owner, _context.Store, "Item - Edit")) return;
        if (Selected is not { } item) return;
        var form = new ItemFormWindow(_context, item, ItemFormMode.Edit) { Owner = Owner };
        form.ShowDialog();
        if (form.Saved.Count == 0)
        {
            ReloadAfterRename(form);
            return;
        }
        _context.Messages.Add($"Item {form.Saved[^1].Name} updated.");
        LoadFilterLists();
        Reload(form.Saved[^1]);
        FocusList();
    }

    /// <summary>The form was cancelled after Item Name Template > Apply to all Items renamed the items: show the new names.</summary>
    private void ReloadAfterRename(ItemFormWindow form)
    {
        if (!form.RenamedOthers) return;
        Reload(Selected is { } item ? Catalog.FindByCode(item.Code) : null);
        FocusList();
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        new ItemFormWindow(_context, item, ItemFormMode.View) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void Delete_Click(object sender, RoutedEventArgs e) => DeleteItem();

    private void DeleteItem()
    {
        if (!Access.Allows(Owner, _context.Store, "Item - Delete")) return;
        if (Selected is not { } item) return;
        if (_context.Store.Invoices.Any(i => i.Lines.Any(l => l.Product.Code == item.Code)) ||
            _context.Store.Grns.Any(g => g.Lines.Any(l => l.Product.Code == item.Code)) ||
            _context.Store.PurchaseReturns.Any(r => r.Lines.Any(l => l.Item.Product.Code == item.Code)))
        {
            MessageWindow.ShowWarning(Owner, "Delete Item",
                $"{item.Name} is used on invoices, GRNs or purchase returns, so it cannot be deleted. Untick Is Active in Edit Item instead.");
            return;
        }
        if (_context.Store.BomUsing(item.Code) is { } whole)
        {
            MessageWindow.ShowWarning(Owner, "Delete Item", $"{item.Name} is a component of {whole.Name}, so it cannot be deleted. Remove it from that bill of material first.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Delete Item", $"Delete {item.Name} ({item.Barcode})?")) return;
        try
        {
            Catalog.Remove(item);
            _context.Store.SaveBom(item.Code, ItemBom.Empty, "Item - Delete");
            _context.Messages.Add($"Item {item.Name} deleted.");
            var index = _matches.IndexOf(item);
            Reload(index + 1 < _matches.Count ? _matches[index + 1] : null);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Item", ex.Message);
        }
        FocusList();
    }

    // ================= Prices =================

    /// <summary>Assign Sales Price to Multiple Items: Bulk Edit with its pricing part, for the items listed now.</summary>
    private void AssignPrice_Click(object sender, RoutedEventArgs e) => OpenBulkEdit(pricingOnly: true);

    private void BulkEdit_Click(object sender, RoutedEventArgs e) => OpenBulkEdit(pricingOnly: false);

    private void OpenBulkEdit(bool pricingOnly)
    {
        if (!Access.Allows(Owner, _context.Store, "Item - Edit")) return;
        if (_matches.Count == 0) return;
        var dialog = new BulkEditWindow(_context, Selected, _matches, pricingOnly) { Owner = Owner };
        if (dialog.ShowDialog() != true) return;
        _context.Messages.Add($"Bulk edit applied to {dialog.ChangedCount} item(s).");
        LoadFilterLists();
        Reload(Selected is null ? null : Catalog.FindByCode(Selected.Code));
        FocusList();
    }

    private void ChangePrice_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(Owner, _context.Store, "Item - Edit")) return;
        if (Selected is not { } item) return;
        var window = new ChangePriceWindow(new InvoiceLine(item)) { Owner = Owner };
        if (window.ShowDialog() != true || window.Result is not { } change) return;
        if (change.Mrp > 0 && change.Price > change.Mrp)
        {
            MessageWindow.ShowWarning(Owner, "Change Price", "Sales Price cannot be more than the MRP.");
            return;
        }
        var updated = Catalog.UpdatePrice(item, change.Price, change.Mrp > 0 ? change.Mrp : item.Mrp);
        _context.Messages.Add($"Price of {item.Name} changed to {updated.Price:N2}.");
        Reload(updated);
        FocusList();
    }

    private void PurchasePriceHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        var rows = _context.Store.Grns
            .Where(g => g.Status == GrnStatus.Saved)
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == item.Code).Select(l => new
            {
                g.Date, GrnNumber = g.Number, Supplier = g.SupplierName, l.Quantity, l.MeasuringUnit,
                PriceBeforeTax = l.UnitPriceBeforeTax, PriceAfterTax = l.UnitPriceAfterTax, l.EffectiveRate,
            }))
            .OrderByDescending(r => r.Date).ToList();
        ShowReport("Purchase Price History", $"{item.Name}: last purchase price {item.LastPurchasePrice:N2}", rows,
        [
            new("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new("GRN Number", "GrnNumber", 110),
            new("Supplier Name", "Supplier", 170), new("Qty", "Quantity", 60, true, "0.###"),
            new("Measuring Unit", "MeasuringUnit", 90), new("Unit Price Before Tax", "PriceBeforeTax", 120, true, "N2"),
            new("Unit Price After Tax", "PriceAfterTax", 120, true, "N2"), new("Effective Rate", "EffectiveRate", 100, true, "N2"),
        ]);
    }

    private void SalesPriceHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        var rows = _context.Store.Invoices
            .SelectMany(i => i.Lines.Where(l => l.Product.Code == item.Code).Select(l => new
            {
                Date = i.SavedAt, i.Number, l.Quantity, l.UnitPrice, l.Mrp, l.Discount, l.LineTotal,
            }))
            .OrderByDescending(r => r.Date).ToList();
        ShowReport("Sales Price History", $"{item.Name}: sales price now {item.Price:N2}, MRP {item.Mrp:N2}", rows,
        [
            new("Invoice Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new("Inv Number", "Number", 110),
            new("Qty", "Quantity", 60, true, "0.###"), new("Sales Price", "UnitPrice", 90, true, "N2"),
            new("MRP", "Mrp", 80, true, "N2"), new("Discount", "Discount", 80, true, "N2"), new("Amount", "LineTotal", 100, true, "N2"),
        ]);
    }

    private void PurchaseHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        var rows = _context.Store.Grns
            .SelectMany(g => g.Lines.Where(l => l.Product.Code == item.Code).Select(l => new
            {
                g.Date, g.Number, g.StatusText, Supplier = g.SupplierName, g.SupplierInvoiceNumber, l.Quantity,
                l.MeasuringUnit, l.SubTotalAfterTax,
            }))
            .OrderByDescending(r => r.Date).ToList();
        ShowReport("Purchase History", $"GRNs that received {item.Name}", rows,
        [
            new("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new("GRN Number", "Number", 110), new("Status", "StatusText", 60),
            new("Supplier Name", "Supplier", 170), new("Supplier Invoice Number", "SupplierInvoiceNumber", 130),
            new("Qty", "Quantity", 60, true, "0.###"), new("Measuring Unit", "MeasuringUnit", 90),
            new("SubTotal After Tax", "SubTotalAfterTax", 110, true, "N2"),
        ]);
    }

    /// <summary>Show Batch Detail (tutorial D666): the Item Batch Manager; a non-batch item is refused as in the live original.</summary>
    private void BatchDetail_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        if (!Catalog.IsBatchItem(item))
        {
            MessageWindow.ShowInfo(Owner, "Information", ItemBatchManagerWindow.NotBatchMessage);
            FocusList();
            return;
        }
        new ItemBatchManagerWindow(_context, item) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void ShowReport(string title, string heading, System.Collections.IList rows, IReadOnlyList<ReportColumn> columns)
    {
        new ListReportWindow(title, heading, columns, rows) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    // ================= Stock and history windows =================

    private void ShowStock_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        new StockDetailsWindow(item, _context.Register.Location.ShopName, _context.Store, includeNotForSale: true) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    /// <summary>Item Sales History (0060): the Sales Invoice Manager, restored, listing the invoices that sell the item.</summary>
    private void SalesHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        var context = new SalesInvoiceManagerContext(_context.Store, [], _context.Register) { ItemCode = item.Code };
        new SalesInvoiceManagerWindow(context, isPicker: false) { Owner = Owner }.ShowDialog();
        FocusList();
    }

    private void SalesReturnHistory_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } item) return;
        new SalesReturnManagerWindow(Catalog, _context.Dialogs, _context.Store, _context.Register) { Owner = Owner, ItemCode = item.Code }
            .ShowDialog();
        Reload(Catalog.FindByCode(item.Code));
        FocusList();
    }

    // ================= Export =================

    /// <summary>
    /// Export to Excel (live original, LIVE-G10): Save As "Item List.xlsx" (Excel Workbook) with the listed items in the
    /// original's 67 columns, then a "Success" box, then the file opens in Excel.
    /// </summary>
    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_matches.Count == 0) return;
        var dialog = new SaveFileDialog { FileName = "Item List.xlsx", Filter = "Excel Workbook(*.xlsx)|*.xlsx" };
        if (dialog.ShowDialog(Owner) != true) return;
        try { ItemImport.WriteItemList(dialog.FileName, _matches); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(Owner, "Error", $"The file could not be written: {ex.Message}");
            return;
        }
        MessageWindow.ShowInfo(Owner, "Success", $"'Item List' was saved successfully as \"{dialog.FileName}\".");
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true }); }
        catch (Exception ex) { MessageWindow.ShowWarning(Owner, "Error", $"The file cannot be opened.\n{ex.Message}"); }
    }

    // ================= Keys and the rest =================

    private void ItemGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is FrameworkElement { DataContext: Product }) EditItem();
    }

    private void ItemGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            EditItem();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete)
        {
            DeleteItem();
            e.Handled = true;
        }
    }

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (e.Key == Key.Insert && Keyboard.Modifiers == ModifierKeys.None)
        {
            AddItem();
            e.Handled = true;
        }
        else if (ctrl && e.Key == Key.F)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.F3)
        {
            SelectNextMatch();
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Insert : Add New Item\nEnter : Edit Item\nDelete : Delete Item\nCtrl+F : Search\nF3 : Next matching item\n" +
            "Ctrl+PageUp / Ctrl+PageDown : Set-Up pages");

    // ================= UI shells (Wave A E-032) =================

    private bool RequireItem(string title)
    {
        if (Selected is not null) return true;
        MessageWindow.ShowInfo(Owner, title, "Please select an item.");
        return false;
    }

    private void Bom_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Bill Of Material")) return;
        var item = Selected!;
        ShowReport("Bill Of Material", $"Components of {item.Name} ({item.Code})",
            Array.Empty<object>(),
            [
                new("Component Code", "Code", 120), new("Component Name", "Name", 220),
                new("Qty", "Quantity", 80, true), new("Unit", "Unit", 80),
            ]);
    }

    private void Scale_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Send to Weighing Scale")) return;
        MessageWindow.ShowInfo(Owner, "Send to Weighing Scale",
            $"No weighing scale is configured.\nItem: {Selected!.Name} ({Selected.Code})\nOpen Set-Up > Settings > Weighing Scale when that screen is built.");
        FocusList();
    }

    private void SortDefinition_Click(object sender, RoutedEventArgs e)
    {
        var rows = new[]
        {
            new { Sequence = 1, Field = "Category", Direction = "Ascending" },
            new { Sequence = 2, Field = "Item Name", Direction = "Ascending" },
            new { Sequence = 3, Field = "Barcode", Direction = "Ascending" },
        };
        ShowReport("Sort Definition", "Default item list sort (edit later when sort manager is built)", rows,
        [
            new("Sequence", "Sequence", 80, true), new("Field", "Field", 160), new("Direction", "Direction", 120),
        ]);
    }

    /// <summary>
    /// Upload Items (live original, tutorial D652): the bulk-change Warning (Yes / No / Cancel) and then Import Data for Items.
    /// </summary>
    private void UploadItems_Click(object sender, RoutedEventArgs e)
    {
        if (!MessageWindow.ConfirmBulkChange(Owner, _context.Store)) { FocusList(); return; }
        var import = new ImportItemsWindow(Catalog, _context.Store, _context.Register.Location) { Owner = Owner };
        import.ShowDialog();
        if (import.Imported) Refresh();
        FocusList();
    }

    private void UploadPictures_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Upload Item Pictures",
            Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*",
            Multiselect = true,
        };
        if (dialog.ShowDialog(Owner) != true) return;
        MessageWindow.ShowInfo(Owner, "Upload Item Pictures",
            $"{dialog.FileNames.Length} file(s) selected.\nAssigning pictures to items is deferred until picture import is built.");
        FocusList();
    }

    private void ItemGroup_Click(object sender, RoutedEventArgs e) =>
        ShowReport("Item Group", "Item groups (none defined yet)", Array.Empty<object>(),
        [
            new("Group Name", "Name", 200), new("Items", "ItemCount", 80, true), new("Description", "Description", 260),
        ]);

    private void PurchaseReturnHistory_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Purchase Return History")) return;
        ShowReport("Purchase Return History", $"Purchase returns for {Selected!.Name}",
            _context.Store.PurchaseReturns.Where(r => r.Status == PurchaseReturnStatus.Saved)
                .SelectMany(r => r.Lines.Where(l => l.Item.Product.Code == Selected.Code)
                    .Select(l => new { r.Date, r.Number, Supplier = r.SupplierName, Quantity = l.Item.TotalQuantity, Amount = l.Item.SubTotalAfterTax }))
                .OrderByDescending(r => r.Date).ToList(),
            [
                new("Date", "Date", 120, Format: "dd/MM/yyyy HH:mm"), new("PR Number", "Number", 110), new("Supplier", "Supplier", 170),
                new("Qty", "Quantity", 60, true, "0.###"), new("Amount", "Amount", 100, true, "N2"),
            ]);
    }

    private void PurchaseOrderHistory_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Purchase Order History")) return;
        ShowReport("Purchase Order History", $"Purchase orders for {Selected!.Name}",
            Array.Empty<object>(),
            [
                new("Date", "Date", 120), new("PO Number", "Number", 110), new("Supplier", "Supplier", 170),
                new("Qty", "Quantity", 60, true), new("Status", "Status", 100),
            ]);
    }

    private void LabelManager_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Label Manager")) return;
        var item = Selected!;
        var print = new System.Windows.Controls.PrintDialog();
        if (print.ShowDialog() != true) { FocusList(); return; }
        var doc = new System.Windows.Documents.FlowDocument
        {
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif, Arial"),
            FontSize = 14,
            PagePadding = new Thickness(36),
            PageWidth = print.PrintableAreaWidth,
            PageHeight = print.PrintableAreaHeight,
            ColumnWidth = print.PrintableAreaWidth,
        };
        doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Bold(new System.Windows.Documents.Run(item.Name))));
        doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"Barcode: {item.Barcode}")));
        doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"MRP: {item.Mrp:N2}")));
        doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"Price: {item.Price:N2}")));
        print.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator, $"Label {item.Code}");
        FocusList();
    }

    private void SalesGraph_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Item Sales Graph")) return;
        var item = Selected!;
        var rows = _context.Store.Invoices
            .SelectMany(i => i.Lines.Where(l => l.Product.Code == item.Code).Select(l => new
            {
                Date = i.SavedAt.Date,
                Qty = l.Quantity,
                Amount = l.LineTotal,
            }))
            .GroupBy(r => r.Date)
            .Select(g => new
            {
                Date = g.Key,
                Quantity = g.Sum(x => x.Qty),
                Amount = g.Sum(x => x.Amount),
            })
            .OrderBy(r => r.Date)
            .ToList();
        ShowReport("Item Sales Graph", $"{item.Name}: quantity sold by day (table view until a chart control is added)", rows,
        [
            new("Date", "Date", 120, Format: "dd/MM/yyyy"),
            new("Qty Sold", "Quantity", 100, true, "0.###"),
            new("Amount", "Amount", 120, true, "N2"),
        ]);
    }

    private void MergeItems_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Merge Items")) return;
        var keep = Selected!;
        var others = Catalog.AllForManager().Where(p => p.Code != keep.Code)
            .Select(p => new NameRow($"{p.Code} — {p.Name}")).ToList();
        if (others.Count == 0)
        {
            MessageWindow.ShowInfo(Owner, "Merge Items", "There is no other item to merge into this one.");
            FocusList();
            return;
        }
        var pick = new PickerWindow("Merge Items — select item to merge away",
            [new ReportColumn("Item", "Name", 360)],
            others, o => ((NameRow)o).Name, null)
        { Owner = Owner };
        if (pick.ShowDialog() != true || pick.SelectedName is not { } name) { FocusList(); return; }
        if (!MessageWindow.Confirm(Owner, "Merge Items",
                $"Merge '{name}' into '{keep.Code} — {keep.Name}'?\nStock and history merge is deferred; this only confirms the UI path."))
        {
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "Merge Items", "Merge is recorded for UI only. Catalog merge runs when that feature is built.");
        FocusList();
    }

    private void ItemVariants_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Item Variants")) return;
        ShowReport("Item Variants", $"Variants of {Selected!.Name}", Array.Empty<object>(),
        [
            new("Variant Code", "Code", 120), new("Variant Name", "Name", 200),
            new("Barcode", "Barcode", 120), new("Sales Price", "Price", 100, true),
        ]);
    }

    private void VariantGroups_Click(object sender, RoutedEventArgs e) =>
        ShowReport("Variant Groups", "Variant groups (none defined yet)", Array.Empty<object>(),
        [
            new("Group Name", "Name", 200), new("Options", "Options", 260),
        ]);

    private void CustomerPrices_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireItem("Customer Wise Item Price")) return;
        var item = Selected!;
        var rows = _context.Store.CustomerGroups.Select(g => new
        {
            Group = g.Name,
            DiscountPercent = g.PriceDiscountPercent,
            Price = Math.Round(item.Price * (1 - g.PriceDiscountPercent / 100m), 2),
        }).ToList();
        ShowReport("Customer Wise Item Price", $"{item.Name}: list price {item.Price:N2}", rows,
        [
            new("Customer Group", "Group", 160),
            new("Discount %", "DiscountPercent", 100, true, "0.##"),
            new("Sales Price", "Price", 120, true, "N2"),
        ]);
    }

    private void ExpiryReport_Click(object sender, RoutedEventArgs e)
    {
        var rows = Catalog.AllForManager()
            .SelectMany(p => Catalog.BatchesOf(p).Where(b => b.ExpiryDate is not null).Select(b => new
            {
                p.Code,
                p.Name,
                b.BatchNo,
                Expiry = b.ExpiryDate,
                b.Stock,
                Expired = b.IsExpired ? "Yes" : "No",
            }))
            .OrderBy(r => r.Expiry)
            .ToList();
        ShowReport("Item Expiry Report", "Batches with an expiry date", rows,
        [
            new("Barcode", "Code", 100), new("Item Name", "Name", 200), new("Batch", "BatchNo", 100),
            new("Expiry Date", "Expiry", 110, Format: "dd/MM/yyyy"), new("Stock", "Stock", 80, true, "0.###"),
            new("Expired", "Expired", 70),
        ]);
    }
}
