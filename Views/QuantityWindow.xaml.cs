using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Change quantity (F2) for the selected line, shown per batch as on the reference screen.</summary>
public partial class QuantityWindow : DialogBase
{
    private readonly InvoiceLine _line;

    public QuantityWindow(InvoiceLine line)
    {
        InitializeComponent();
        _line = line;
        var p = line.Product;
        NameText.Text = p.Name;
        BarcodeText.Text = p.Code;
        BatchText.Text = string.IsNullOrEmpty(p.BatchNo) ? "-" : p.BatchNo;
        ExpiryText.Text = p.ExpiryDate?.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture) ?? "-";
        PriceText.Text = Format(line.UnitPrice);
        MrpText.Text = Format(line.Mrp);
        CostText.Text = Format(p.Cost);
        UnitText.Text = p.Unit;
        QuantityBox.Text = line.Quantity.ToString(p.IsWeighed ? "0.000" : "0.00", CultureInfo.CurrentCulture);
        Loaded += (_, _) => { QuantityBox.Focus(); QuantityBox.SelectAll(); };
    }

    public decimal Quantity { get; private set; }

    protected override void Accept()
    {
        var error = Validate(out var qty);
        if (error is not null)
        {
            ErrorText.Text = error;
            QuantityBox.Focus();
            QuantityBox.SelectAll();
            return;
        }
        Quantity = qty;
        DialogResult = true;
    }

    private string? Validate(out decimal qty)
    {
        if (!TryParseAmount(QuantityBox.Text, out qty)) return "Enter a number.";
        if (qty <= 0) return "Quantity must be more than 0.";
        if (!_line.Product.IsWeighed && qty != decimal.Truncate(qty)) return $"{_line.Product.Unit} items are sold in whole numbers.";
        if (decimal.Round(qty, 3) != qty) return "Use up to 3 decimal places.";
        return null;
    }

    private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var valid = Validate(out var qty) is null;
        TotalText.Text = valid ? qty.ToString(_line.Product.IsWeighed ? "0.000" : "0.00", CultureInfo.CurrentCulture) : "-";
        ErrorText.Text = valid && qty > _line.Product.Stock
            ? $"Only {_line.Product.Stock:0.##} {_line.Product.Unit} in stock."
            : "";
    }

    private void ShowCostCheck_Changed(object sender, RoutedEventArgs e) =>
        CostColumn.Width = ShowCostCheck.IsChecked == true ? new GridLength(110) : new GridLength(0);
}
