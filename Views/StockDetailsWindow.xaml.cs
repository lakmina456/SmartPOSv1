using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Show Stock: stock per warehouse and batch. Other items can be looked up without adding them.</summary>
public partial class StockDetailsWindow : DialogBase
{
    private sealed record StockRow(string Warehouse, string Code, string BatchNo, DateTime? ExpiryDate, decimal Quantity, string Unit);

    private readonly string _warehouse;
    private readonly Func<string, string, Product?> _lookup;

    /// <param name="lookup">Finds an item by (barcode, item name); either may be empty.</param>
    /// <param name="product">The item to show; null opens the window empty, as HDPOS does for Show Stock on an empty invoice.</param>
    public StockDetailsWindow(Product? product, string warehouse, Func<string, string, Product?> lookup)
    {
        InitializeComponent();
        _warehouse = warehouse;
        _lookup = lookup;
        if (product is not null) Display(product);
        else RecordsText.Text = "Total Records : 0";
        BarcodeBox.KeyDown += SearchBox_KeyDown;
        ItemNameBox.KeyDown += SearchBox_KeyDown;
        Loaded += (_, _) => BarcodeBox.Focus();
    }

    protected override void Accept() => DialogResult = true;

    private void Display(Product p)
    {
        NameText.Text = p.Name;
        CodeText.Text = p.Code;
        PriceText.Text = Format(p.Price);
        var rows = new List<StockRow> { new(_warehouse, p.Code, p.BatchNo, p.ExpiryDate, p.Stock, p.Unit) };
        StockGrid.ItemsSource = rows;
        StockGrid.SelectedIndex = 0;
        RecordsText.Text = $"Total Records : {rows.Count}";
    }

    private void Search_Click(object sender, RoutedEventArgs e) => Search();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Search();
        e.Handled = true;
    }

    private void Search()
    {
        var found = _lookup(BarcodeBox.Text.Trim(), ItemNameBox.Text.Trim());
        SearchError.Text = found is null ? "No matching item." : "";
        if (found is not null) Display(found);
    }
}
