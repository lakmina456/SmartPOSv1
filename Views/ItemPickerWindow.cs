using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Item Manager as a picker (button_audit 01/031 and 01/032, behaviour_map/23): opened by the "..." beside Item Name and
/// Search Code on the billing screen, and by the Item "..." in Pictorial Billing. About 1000x730. Three tiles at the
/// top left (change view, category tree, filter panel), Show Images, the search row at the right (Search, "!", "->"),
/// the item list in big bold rows (Item Name, Barcode, Search Code, MRP, Sales Price, Sales Measuring Unit, Is
/// Measured In Weight, Is Measured The Time Of Sale), then "Next Page", Showing "20" Records and OK (F8) / Cancel.
/// Double-click or Enter on a row picks it. Built in code, so it has no XAML file.
/// The reference shows no tooltips on the three tiles, so their names here are our own.
/// </summary>
public sealed class ItemPickerWindow : DialogBase
{
    private const int PageSize = 20;

    private readonly ProductCatalog _catalog;
    private readonly StoreData _store;
    private readonly DataGrid _grid;
    private readonly ListBox _tiles;
    private readonly ListBox _categoryList;
    private readonly Border _filterPanel;
    private readonly TextBox _search;
    private readonly TextBox _treeBox;
    private readonly TextBlock _records;
    private readonly Button _nextPage;
    private readonly CheckBox _images;
    private readonly DataGridColumn _imageColumn;
    private List<Product> _matches = [];
    private int _shown;
    private string? _category;

    public ItemPickerWindow(StoreData store, ProductCatalog catalog, string search = "")
    {
        _store = store;
        _catalog = catalog;
        Title = "Item Manager";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = 1000;
        Height = 730;

        // Tiles row (01/031: teal four squares, yellow-green tree, yellow-green purple arrow).
        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 4, 0, 0) };
        tiles.Children.Add(Tile("im_tiles_view", "Change View", (_, _) => ToggleView()));
        tiles.Children.Add(Tile("ip_tree", "Show Categories by level", (_, _) => ShowCategories()));
        tiles.Children.Add(Tile("ip_panel", "Show / Hide Filter Panel", (_, _) => ToggleFilterPanel()));

        _images = new CheckBox { Content = "Show Images", Margin = new Thickness(8, 6, 0, 4), FontSize = 11 };
        _images.Click += (_, _) => ShowImages(_images.IsChecked == true);

        _search = new TextBox { Width = 121, Height = 20, VerticalContentAlignment = VerticalAlignment.Center, Text = search };
        _search.SetResourceReference(StyleProperty, "FormBox");
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Reload(); } };
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 8, 6), Height = 20 };
        searchRow.Children.Add(_search);
        searchRow.Children.Add(SmallButton("Search", 63, "Search item name, barcode or search code", (_, _) => Reload()));
        searchRow.Children.Add(SmallButton("!", 20, "Show all items", (_, _) => { _search.Text = ""; _category = null; _categoryList!.SelectedItem = null; Reload(); }));
        searchRow.Children.Add(SmallButton("->", 21, "Next item (F3)", (_, _) => NextMatch()));

        var header = new Grid { Background = Brushes.White };
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var left = new StackPanel();
        left.Children.Add(tiles);
        left.Children.Add(_images);
        header.Children.Add(left);
        Grid.SetColumn(searchRow, 1);
        header.Children.Add(searchRow);

        // The list: big bold rows, as in the reference.
        _grid = new DataGrid
        {
            FontSize = 20, FontWeight = FontWeights.Bold, ColumnHeaderHeight = 37, RowHeight = 90,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Visible, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            CanUserSortColumns = true, CanUserResizeColumns = true,
        };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _imageColumn = new DataGridTemplateColumn
        {
            Header = "Image", Width = 100, Visibility = Visibility.Collapsed,
            CellTemplate = ImageTemplate(),
        };
        _grid.Columns.Add(_imageColumn);
        AddColumn("Item Name", "Name", 119);
        AddColumn("Barcode", "Barcode", 115);
        AddColumn("Search Code", "SearchCode", 132);
        AddColumn("MRP", "Mrp", 107, "N2");
        AddColumn("Sales Price", "Price", 117, "N2");
        AddColumn("Sales Measuring Unit", "Unit", 164);
        AddColumn("Is Measured In Weight", "WeightText", 156);
        AddColumn("Is Measured The Time Of Sale", "MeasuredText", 156);
        _grid.MouseDoubleClick += (_, e) => { if (_grid.SelectedItem is not null && e.OriginalSource is FrameworkElement { DataContext: Row }) Accept(); };
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            Accept();
        };

        // Tile view (first tile): pictures with the name under each, like Pictorial Billing.
        _tiles = new ListBox { Visibility = Visibility.Collapsed, BorderThickness = new Thickness(0) };
        ScrollViewer.SetHorizontalScrollBarVisibility(_tiles, ScrollBarVisibility.Disabled);
        _tiles.ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(WrapPanel)));
        _tiles.ItemTemplate = TileTemplate();
        _tiles.MouseDoubleClick += (_, _) => Accept();
        _tiles.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Accept(); } };

        // Filter panel (third tile): the categories, one click filters the list.
        _categoryList = new ListBox { Width = 200, BorderThickness = new Thickness(0) };
        _categoryList.SelectionChanged += (_, _) => { _category = _categoryList.SelectedItem as string; Reload(); };
        var panelStack = new DockPanel();
        // behaviour_map/21: the filter panel has "Select Category Tree :" with "..." to the Category Tree Manager.
        var treeRow = new DockPanel { Margin = new Thickness(4, 4, 4, 0) };
        var treeLabel = new TextBlock { Text = "Select Category Tree :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0) };
        _treeBox = new TextBox { Text = "Default", IsReadOnly = true, Height = 20 };
        _treeBox.SetResourceReference(StyleProperty, "FormBox");
        var treeLookup = new Button { Margin = new Thickness(2, 0, 0, 0), ToolTip = "Category Tree Manager" };
        treeLookup.SetResourceReference(StyleProperty, "LookupButton");
        treeLookup.Click += (_, _) => PickCategoryTree();
        DockPanel.SetDock(treeLabel, Dock.Top);
        DockPanel.SetDock(treeLookup, Dock.Right);
        treeRow.Children.Add(treeLabel);
        treeRow.Children.Add(treeLookup);
        treeRow.Children.Add(_treeBox);
        DockPanel.SetDock(treeRow, Dock.Top);
        panelStack.Children.Add(treeRow);
        var panelTitle = new TextBlock { Text = "Category", FontWeight = FontWeights.Bold, Margin = new Thickness(4, 6, 0, 4) };
        DockPanel.SetDock(panelTitle, Dock.Top);
        panelStack.Children.Add(panelTitle);
        panelStack.Children.Add(_categoryList);
        _filterPanel = new Border { Child = panelStack, Visibility = Visibility.Collapsed, BorderThickness = new Thickness(0, 0, 1, 0), Margin = new Thickness(0, 0, 4, 0) };
        _filterPanel.SetResourceReference(Border.BorderBrushProperty, "GridLineBrush");

        _nextPage = new Button { Content = "Next Page", HorizontalAlignment = HorizontalAlignment.Center };
        _nextPage.SetResourceReference(StyleProperty, "LinkButton");
        _nextPage.Click += (_, _) => ShowMore();
        _records = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0), FontSize = 11 };

        var ok = new Button { Content = "OK (F8)", Width = 79, Margin = new Thickness(0, 0, 6, 0) };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", Width = 79, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 10, 6) };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var footer = new StackPanel { Background = Brushes.White };
        footer.Children.Add(_nextPage);
        footer.Children.Add(_records);
        footer.Children.Add(buttons);

        var body = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
        DockPanel.SetDock(_filterPanel, Dock.Left);
        body.Children.Add(_filterPanel);
        var lists = new Grid();
        lists.Children.Add(_grid);
        lists.Children.Add(_tiles);
        body.Children.Add(lists);

        var root = new DockPanel { Background = Brushes.Black };
        DockPanel.SetDock(header, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(header);
        root.Children.Add(footer);
        root.Children.Add(new Border { Background = Brushes.White, Margin = new Thickness(0, 2, 0, 2), Child = body });
        Content = root;

        _categoryList.ItemsSource = _catalog.Categories();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F3) { NextMatch(); e.Handled = true; }
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control) { _search.Focus(); _search.SelectAll(); e.Handled = true; }
        };
        Loaded += (_, _) => { Reload(); FocusList(); };
    }

    /// <summary>The item picked with OK (F8), double-click or Enter.</summary>
    public Product? Picked { get; private set; }

    protected override void Accept()
    {
        var row = (_tiles.Visibility == Visibility.Visible ? _tiles.SelectedItem : _grid.SelectedItem) as Row;
        if (row is null)
        {
            MessageWindow.ShowInfo(this, "Information", "Please select an item.");
            return;
        }
        Picked = row.Product;
        DialogResult = true;
    }

    // ================= List =================

    /// <summary>One list row: the item plus the Yes / No texts of the two "Is Measured" columns.</summary>
    public sealed record Row(Product Product)
    {
        public string Name => Product.Name;
        public string Barcode => Product.Barcode;
        public string SearchCode => Product.SearchCode;
        public decimal Mrp => Product.Mrp;
        public decimal Price => Product.Price;
        public string Unit => Product.Unit;
        public string PicturePath => Product.PicturePath;
        public string WeightText => Product.Flags.HasFlag(ItemFlags.WeighingScale) ? "Yes" : "No";
        public string MeasuredText => Product.Flags.HasFlag(ItemFlags.MeasuredAtSale) ? "Yes" : "No";
    }

    private void Reload()
    {
        var query = _search.Text.Trim();
        IEnumerable<Product> items = query.Length == 0 ? _catalog.ForSale() : _catalog.Search(query, max: int.MaxValue);
        if (_category is not null) items = items.Where(p => string.Equals(p.Category, _category, StringComparison.OrdinalIgnoreCase));
        _matches = items.Where(p => p.IsActive).OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList();
        _shown = 0;
        ShowMore();
    }

    private void ShowMore()
    {
        _shown = Math.Min(_matches.Count, _shown + PageSize);
        var rows = _matches.Take(_shown).Select(p => new Row(p)).ToList();
        var selected = (_grid.SelectedItem as Row)?.Product;
        _grid.ItemsSource = rows;
        _tiles.ItemsSource = rows;
        _grid.SelectedItem = rows.FirstOrDefault(r => r.Product == selected) ?? rows.FirstOrDefault();
        _tiles.SelectedItem = _grid.SelectedItem;
        _records.Text = $"Showing \"{rows.Count}\" Records";
        _nextPage.IsEnabled = _shown < _matches.Count;
    }

    private void NextMatch()
    {
        if (_grid.ItemsSource is not List<Row> rows || rows.Count == 0) return;
        var start = _grid.SelectedIndex + 1;
        var query = _search.Text.Trim();
        var next = rows.Skip(start).FirstOrDefault(r => query.Length == 0 || r.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || r.Barcode.Contains(query, StringComparison.OrdinalIgnoreCase) || r.SearchCode.Contains(query, StringComparison.OrdinalIgnoreCase));
        if (next is null) return;
        _grid.SelectedItem = next;
        _grid.ScrollIntoView(next);
    }

    private void FocusList()
    {
        if (_tiles.Visibility == Visibility.Visible) { _tiles.Focus(); return; }
        if (_grid.SelectedItem is not null) FocusGrid(_grid);
        else _search.Focus();
    }

    // ================= Tiles =================

    private void ToggleView()
    {
        var showTiles = _tiles.Visibility != Visibility.Visible;
        _tiles.SelectedItem = _grid.SelectedItem;
        _tiles.Visibility = showTiles ? Visibility.Visible : Visibility.Collapsed;
        _grid.Visibility = showTiles ? Visibility.Collapsed : Visibility.Visible;
        if (!showTiles) _grid.SelectedItem = _tiles.SelectedItem;
        FocusList();
    }

    /// <summary>Show Categories by level: opens the filter panel on its category list.</summary>
    private void ShowCategories()
    {
        _filterPanel.Visibility = Visibility.Visible;
        _categoryList.Focus();
    }

    /// <summary>"..." beside Select Category Tree: the Category Tree Manager as a picker.</summary>
    private void PickCategoryTree()
    {
        var picker = new CategoryTreeWindow(_store, isPicker: true) { Owner = this };
        if (picker.ShowDialog() == true && picker.PickedTree is { } tree) _treeBox.Text = tree;
    }

    private void ToggleFilterPanel() =>
        _filterPanel.Visibility = _filterPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;

    private void ShowImages(bool show)
    {
        _imageColumn.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        _grid.RowHeight = show ? 100 : 90;
    }

    // ================= Building blocks =================

    private void AddColumn(string header, string path, double width, string? format = null) =>
        _grid.Columns.Add(new DataGridTextColumn
        {
            Header = header,
            Width = width,
            Binding = new Binding(path) { StringFormat = format },
            SortMemberPath = path,
            ElementStyle = (Style)FindResource(format is null ? "WrapCell" : "WrapNumberCell"),
        });

    private static Button Tile(string icon, string tip, RoutedEventHandler click)
    {
        var tile = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = tip };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        System.Windows.Automation.AutomationProperties.SetName(tile, tip);
        tile.Click += click;
        return tile;
    }

    private static Button SmallButton(string text, double width, string tip, RoutedEventHandler click)
    {
        var b = new Button { Content = text, Width = width, Margin = new Thickness(4, 0, 0, 0), ToolTip = tip };
        b.SetResourceReference(StyleProperty, "WinButton");
        b.Click += click;
        return b;
    }

    private static DataTemplate ImageTemplate()
    {
        var image = new FrameworkElementFactory(typeof(Image));
        image.SetBinding(Image.SourceProperty, new Binding(nameof(Row.PicturePath)));
        image.SetValue(Image.HeightProperty, 84.0);
        image.SetValue(Image.StretchProperty, Stretch.Uniform);
        return new DataTemplate { VisualTree = image };
    }

    private static DataTemplate TileTemplate()
    {
        var panel = new FrameworkElementFactory(typeof(StackPanel));
        panel.SetValue(WidthProperty, 140.0);
        panel.SetValue(MarginProperty, new Thickness(4));
        var image = new FrameworkElementFactory(typeof(Image));
        image.SetBinding(Image.SourceProperty, new Binding(nameof(Row.PicturePath)));
        image.SetValue(Image.HeightProperty, 100.0);
        image.SetValue(Image.StretchProperty, Stretch.Uniform);
        panel.AppendChild(image);
        var name = new FrameworkElementFactory(typeof(TextBlock));
        name.SetBinding(TextBlock.TextProperty, new Binding(nameof(Row.Name)));
        name.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        name.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
        name.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        panel.AppendChild(name);
        var price = new FrameworkElementFactory(typeof(TextBlock));
        price.SetBinding(TextBlock.TextProperty, new Binding(nameof(Row.Price)) { StringFormat = "N2" });
        price.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
        panel.AppendChild(price);
        return new DataTemplate { VisualTree = panel };
    }
}
