using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Show Tax Definition (02_Sales_Invoice_Manager/0009): how the tax of one invoice line is made up.
/// Opened from Show Tax Detail, or by double-click / Enter on a line of Sales Invoice Details.
/// </summary>
public partial class TaxDefinitionWindow : DialogBase
{
    private readonly InvoiceLine _line;

    public TaxDefinitionWindow(InvoiceLine line)
    {
        InitializeComponent();
        _line = line;
        ItemNameText.Text = line.Product.Name;
        BarcodeText.Text = line.Product.Barcode;
        BeforeTaxText.Text = line.BaseTotal.ToString("0.##", CultureInfo.CurrentCulture);
        TaxText.Text = line.TaxAmount.ToString("0.##", CultureInfo.CurrentCulture);
        AfterTaxText.Text = line.LineTotal.ToString("0.##", CultureInfo.CurrentCulture);
        var parts = line.TaxBreakdown();
        TaxGrid.ItemsSource = parts;
        Loaded += (_, _) =>
        {
            if (parts.Count == 0) return;
            TaxGrid.Focus();
            var first = new DataGridCellInfo(parts[0], TaxGrid.Columns[0]);
            TaxGrid.CurrentCell = first;
            TaxGrid.SelectedCells.Add(first);
        };
    }

    protected override void Accept() => DialogResult = true;

    private void Close_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void ViewDefinition_Click(object sender, RoutedEventArgs e)
    {
        var product = _line.Product;
        var parts = product.TaxComponents;
        var text = product.TaxRate == 0
            ? $"{product.TaxName}: no tax is charged on {product.Name}."
            : $"{product.TaxName} is made of {string.Join(" and ", parts.Select(p => $"{p.Name}%"))}. " +
              "Each part is charged on the price before tax, and the selling price includes the tax.";
        MessageWindow.ShowInfo(this, "Tax Definition", text);
    }
}
