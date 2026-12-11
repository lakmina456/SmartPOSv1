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
    private string? _category;

    public PictorialBillingWindow(BillingViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        CategoryBar.ItemsSource = vm.ProductCategories;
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
        IEnumerable<Product> items = _vm.Products.Where(p =>
            (_category is null || p.Category == _category) &&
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

    private void ShowAll_Click(object sender, RoutedEventArgs e)
    {
        _category = null;
        SearchBox.Text = "";
        CategoryBar.Visibility = Visibility.Collapsed;
        Filter();
    }

    private void Categories_Click(object sender, RoutedEventArgs e) =>
        CategoryBar.Visibility = CategoryBar.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;

    private void Category_Click(object sender, RoutedEventArgs e)
    {
        _category = (sender as Button)?.Content as string;
        Filter();
    }

    private void SubCategories_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, Title, "Sub categories are not built yet.");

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

    private void ItemLookup_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = ItemNameBox.Text.Trim();
        Filter();
        ProductList.Focus();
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
}
