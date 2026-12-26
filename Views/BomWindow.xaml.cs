using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// BOM Management (tutorial D320): the components that make one unit of an item, the making cost and a suggested
/// basic sales price. Del removes the selected component. The caller saves <see cref="Result"/> with the item.
/// </summary>
public partial class BomWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ProductCatalog _catalog;
    private readonly Product _parent;
    private readonly decimal _current;
    private readonly ObservableCollection<Row> _rows = [];

    /// <param name="parent">The item as the item form has it, saved or not.</param>
    public BomWindow(StoreData store, ProductCatalog catalog, Product parent, ItemBom bom)
    {
        InitializeComponent();
        _store = store;
        _catalog = catalog;
        _parent = parent;
        _current = NewBasicPrice = parent.PriceBeforeTax;
        ParentBarcode.Text = parent.Barcode;
        ParentName.Text = parent.Name;
        ParentCategory.Text = parent.Category;
        ContainsText.Text = $"1.00 '{parent.Unit}' of '{parent.Name}' Contains Following List of Items";
        LabourBox.Text = bom.Labour.ToString("0.00", CultureInfo.CurrentCulture);
        PackagingBox.Text = bom.Packaging.ToString("0.00", CultureInfo.CurrentCulture);
        MarginBox.Text = DiscountBox.Text = 0m.ToString("0.00", CultureInfo.CurrentCulture);
        foreach (var line in bom.Lines)
            if (catalog.FindByCode(line.ComponentCode) is { } item) Append(item, line.Quantity);
        LineGrid.ItemsSource = _rows;
        LineGrid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Delete || e.OriginalSource is TextBox) return;
            RemoveSelected();
            e.Handled = true;
        };
        Loaded += (_, _) => BarcodeBox.Focus();
        Recalculate();
    }

    public ItemBom Result { get; private set; } = ItemBom.Empty;

    /// <summary>The parent's basic sales price after OK: a suggestion when one was applied, else unchanged.</summary>
    public decimal NewBasicPrice { get; private set; }

    private void Append(Product item, decimal quantity)
    {
        var row = new Row(item, quantity);
        row.PropertyChanged += (_, _) => Recalculate();
        _rows.Add(row);
    }

    private void RemoveSelected()
    {
        if (LineGrid.SelectedItem is not Row row) return;
        _rows.Remove(row);
        Recalculate();
    }

    private void Remove_Click(object sender, RoutedEventArgs e) => RemoveSelected();

    private void Add(Product? item)
    {
        if (item is null) return;
        if (item.Code == _parent.Code)
        {
            MessageWindow.ShowWarning(this, Title, "An item cannot be a component of itself.");
            return;
        }
        if (_rows.FirstOrDefault(r => r.Item.Code == item.Code) is null) Append(item, 1);
        LineGrid.SelectedItem = _rows.First(r => r.Item.Code == item.Code);
        LineGrid.ScrollIntoView(LineGrid.SelectedItem);
        BarcodeBox.Text = NameBox.Text = CodeBox.Text = "";
        Recalculate();
    }

    private Product? Pick(string search)
    {
        var picker = new ItemPickerWindow(_store, _catalog, search) { Owner = this };
        return picker.ShowDialog() == true ? picker.Picked : null;
    }

    private void Barcode_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || BarcodeBox.Text.Trim().Length == 0) return;
        e.Handled = true;
        if (_catalog.FindByBarcode(BarcodeBox.Text.Trim()) is { } item) Add(item);
        else MessageWindow.ShowWarning(this, Title, $"No item has the barcode {BarcodeBox.Text.Trim()}.");
    }

    private void Name_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Add(Pick(NameBox.Text.Trim()));
    }

    private void Code_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Add(Pick(CodeBox.Text.Trim()));
    }

    private void NameLookup_Click(object sender, RoutedEventArgs e) => Add(Pick(NameBox.Text.Trim()));

    private void CodeLookup_Click(object sender, RoutedEventArgs e) => Add(Pick(CodeBox.Text.Trim()));

    private void Figures_Changed(object sender, TextChangedEventArgs e) => Recalculate();

    private void Apply_Changed(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, ApplyPurchase) && ApplyPurchase.IsChecked == true) ApplySales.IsChecked = false;
        if (ReferenceEquals(sender, ApplySales) && ApplySales.IsChecked == true) ApplyPurchase.IsChecked = false;
        Recalculate();
    }

    private static decimal Number(TextBox box) => TryParseAmount(box.Text, out var value) ? value : 0;

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private void Recalculate()
    {
        if (ApplySales is null) return; // still loading
        var making = Number(LabourBox) + Number(PackagingBox);
        var purchase = _rows.Sum(r => r.LinePurchase) + making;
        var sales = _rows.Sum(r => r.LineSales) + making;
        var fromPurchase = Money(purchase * (1 + Number(MarginBox) / 100));
        var fromSales = Money(sales * (1 - Number(DiscountBox) / 100));
        NewBasicPrice = ApplyPurchase.IsChecked == true ? fromPurchase : ApplySales.IsChecked == true ? fromSales : _current;
        MakingText.Text = making.ToString("N2");
        PurchaseCostText.Text = purchase.ToString("N2");
        SalesCostText.Text = sales.ToString("N2");
        FromPurchaseText.Text = fromPurchase.ToString("N2");
        FromSalesText.Text = fromSales.ToString("N2");
        CurrentText.Text = _current.ToString("N2");
        NewText.Text = NewBasicPrice.ToString("N2");
    }

    protected override void Accept()
    {
        if (!LineGrid.CommitEdit(DataGridEditingUnit.Row, true)) return;
        if (_rows.FirstOrDefault(r => r.Quantity <= 0) is { } empty)
        {
            MessageWindow.ShowWarning(this, Title, $"Enter a quantity above zero for {empty.Name}.");
            return;
        }
        if (Number(LabourBox) < 0 || Number(PackagingBox) < 0 || NewBasicPrice < 0)
        {
            MessageWindow.ShowWarning(this, Title, "Charges and the sales price cannot be below zero.");
            return;
        }
        if (NewBasicPrice != _current && !MessageWindow.Confirm(this, "Warning",
                "New Basic Sales Price is different from Current Basic Sales Price do you want to continue ?")) return;
        Result = new ItemBom(_rows.Select(r => new BomLine(r.Item.Code, r.Quantity)).ToList(), Number(LabourBox), Number(PackagingBox));
        DialogResult = true;
    }

    private sealed class Row(Product item, decimal quantity) : ObservableObject
    {
        private decimal _quantity = quantity;

        public Product Item { get; } = item;
        public string Name => Item.Name;
        public string Barcode => Item.Barcode;
        public string Unit => Item.Unit;
        public string Category => Item.Category;
        public decimal PurchasePrice => Item.Cost;
        public decimal LastPurchasePrice => Item.LastPurchasePrice;
        public string AutoBreak => Item.Flags.HasFlag(ItemFlags.IsAutoBreak) ? "Yes" : "No";
        public string HasBom => Item.Flags.HasFlag(ItemFlags.HasBom) ? "Yes" : "No";
        public decimal LinePurchase => Money(Item.Cost * Quantity);
        public decimal LineSales => Money(Item.PriceBeforeTax * Quantity);

        public decimal Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LinePurchase));
                OnPropertyChanged(nameof(LineSales));
            }
        }
    }
}
