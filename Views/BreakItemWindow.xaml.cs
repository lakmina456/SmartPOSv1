using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Break Invoice Item (tutorial D152): which components of the selected bill line stay on the bill.</summary>
public partial class BreakItemWindow : DialogBase
{
    private readonly List<Row> _rows;

    public BreakItemWindow(string itemName, decimal lineQuantity, IReadOnlyList<(Product Item, decimal Quantity)> components)
    {
        InitializeComponent();
        ItemText.Text = $"Invoice Item :  {itemName}";
        QuantityText.Text = $"Invoice Quantity :  {lineQuantity:N2}";
        _rows = components.Select((c, i) => new Row(i + 1, c.Item, c.Quantity, c.Quantity * lineQuantity)).ToList();
        LineGrid.ItemsSource = _rows;
        LineGrid.SelectedIndex = 0;
        Loaded += (_, _) => FocusGrid(LineGrid);
    }

    /// <summary>The ticked components with the quantity each puts on the bill.</summary>
    public IReadOnlyList<(Product Item, decimal Quantity)> Kept { get; private set; } = [];

    protected override void Accept()
    {
        var kept = _rows.Where(r => r.Selected).Select(r => (r.Item, r.InvoiceQuantity)).ToList();
        if (kept.Count == 0)
        {
            MessageWindow.ShowWarning(this, Title, "Select at least one item to keep on the invoice.");
            return;
        }
        Kept = kept;
        DialogResult = true;
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e) => _rows.ForEach(r => r.Selected = true);

    private void UnselectAll_Click(object sender, RoutedEventArgs e) => _rows.ForEach(r => r.Selected = false);

    private void Invert_Click(object sender, RoutedEventArgs e) => _rows.ForEach(r => r.Selected = !r.Selected);

    private void LineGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Space || LineGrid.SelectedItem is not Row row) return;
        row.Selected = !row.Selected;
        e.Handled = true;
    }

    private sealed class Row(int serialNo, Product item, decimal quantity, decimal whole) : ObservableObject
    {
        private bool _selected = true;

        public int SerialNo { get; } = serialNo;
        public Product Item { get; } = item;
        public string Barcode => Item.Barcode;
        public string Name => Item.Name;
        public decimal Quantity { get; } = quantity;
        public decimal InvoiceQuantity => Selected ? whole : 0;

        public bool Selected
        {
            get => _selected;
            set
            {
                if (SetProperty(ref _selected, value)) OnPropertyChanged(nameof(InvoiceQuantity));
            }
        }
    }
}
