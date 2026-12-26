using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Show Stock: stock per warehouse and batch. Other items can be looked up without adding them.</summary>
public partial class StockDetailsWindow : DialogBase
{
    private sealed record StockRow(string Warehouse, string Code, string BatchNo, DateTime? ExpiryDate, decimal Quantity, string Unit);

    private readonly string _warehouse;
    private readonly StoreData _store;
    private readonly bool _includeNotForSale;
    private readonly AutoGrid _auto;
    private List<StockRow> _rows = [];

    /// <summary>The original keeps the warehouse at 120 and the date at 141 and sizes the others (05_Test_Sale_Workflow/0029).</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Warehouse Name", "Warehouse", FixedWidth: 120), new("Barcode", "Code"), new("Batch Number", "BatchNo"),
        new("Expiry Date", "ExpiryDate", "dd/MM/yyyy hh:mm tt", FixedWidth: 141), new("Quantity", "Quantity", "N2", Number: true),
        new("Sales Measuring Unit", "Unit", Fill: true),
    ];

    /// <param name="product">The item to show; null opens the window empty, as HDPOS does for Show Stock on an empty invoice.</param>
    public StockDetailsWindow(Product? product, string warehouse, StoreData store, bool includeNotForSale)
    {
        InitializeComponent();
        _auto = new AutoGrid(StockGrid);
        _warehouse = warehouse;
        _store = store;
        _includeNotForSale = includeNotForSale;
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
        _rows = [new(_warehouse, p.Code, p.BatchNo, p.ExpiryDate, p.Stock, p.Unit)];
        SearchBox.Text = "";
        ShowRows();
    }

    /// <summary>Barcode or Item Name: shows that item.</summary>
    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        string barcode = BarcodeBox.Text.Trim(), name = ItemNameBox.Text.Trim();
        var found = barcode.Length > 0 ? _store.Catalog.FindByBarcode(barcode)
            : name.Length > 0 ? _store.Catalog.Search(name, _includeNotForSale).FirstOrDefault() : null;
        if (found is not null) Display(found);
        else MessageWindow.ShowInfo(this, "Information", "No matching item.");
    }

    private void PickItem_Click(object sender, RoutedEventArgs e)
    {
        var picker = new ItemPickerWindow(_store, _store.Catalog, ItemNameBox.Text.Trim()) { Owner = this };
        if (picker.ShowDialog() == true && picker.Picked is { } item) Display(item);
    }

    // ---- the search over the list ----

    private void ShowRows()
    {
        var text = SearchBox.Text.Trim();
        var shown = _rows.Where(r => new[] { r.Warehouse, r.Code, r.BatchNo }.Any(v => v.Contains(text, StringComparison.OrdinalIgnoreCase))).ToList();
        _auto.Show(Columns, shown, null);
        if (shown.Count > 0) StockGrid.SelectedIndex = 0;
        RecordsText.Text = $"Total Records : {shown.Count}";
    }

    private void Search_Click(object sender, RoutedEventArgs e) => ShowRows();

    private void TableSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        ShowRows();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        ShowRows();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (StockGrid.Items.Count > 0) StockGrid.SelectedIndex = (StockGrid.SelectedIndex + 1) % StockGrid.Items.Count;
    }
}
