using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Edit Tax Definition (tutorial D406): another tax percent, or tax amount on one unit, for one bill line. The price
/// before tax stays and the sales price moves; the item and the tax definition are not changed.
/// </summary>
public partial class EditTaxWindow : DialogBase
{
    private readonly InvoiceLine _line;
    private bool _ready;

    public EditTaxWindow(InvoiceLine line)
    {
        InitializeComponent();
        _line = line;
        CodeText.Text = line.Product.Code;
        NameText.Text = line.Product.Name;
        TaxNameText.Text = line.TaxName;
        BaseBox.Text = Format(line.BasePrice);
        PercentBox.Text = Format(line.TaxRate);
        AmountBox.Text = Format(line.UnitTaxAmount);
        PriceBox.Text = Format(line.UnitPrice);
        AmountBox.IsEnabled = false;
        _ready = true;
        Loaded += (_, _) => FocusActiveBox();
    }

    public decimal Rate { get; private set; }

    protected override void Accept()
    {
        var error = Read(out var rate);
        if (error is null && _line.Mrp > 0 && _line.PriceWithRate(rate) > _line.Mrp)
            error = $"Sales Price cannot be more than MRP {Format(_line.Mrp)}.";
        if (error is not null)
        {
            ErrorText.Text = error;
            FocusActiveBox();
            return;
        }
        Rate = rate;
        DialogResult = true;
    }

    private string? Read(out decimal rate)
    {
        rate = 0;
        var amountMode = AmountRadio.IsChecked == true;
        if (!TryParseAmount((amountMode ? AmountBox : PercentBox).Text, out var value) || value < 0) return "Enter a number of 0 or more.";
        if (!amountMode) rate = value;
        else if (_line.BasePrice > 0) rate = Math.Round(value / _line.BasePrice * 100m, 4);
        return rate > 100 ? "Tax Percent cannot be more than 100." : null;
    }

    private void Mode_Changed(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        PercentBox.IsEnabled = PercentRadio.IsChecked == true;
        AmountBox.IsEnabled = AmountRadio.IsChecked == true;
        FocusActiveBox();
    }

    private void Input_Changed(object sender, TextChangedEventArgs e)
    {
        if (!_ready) return;
        ErrorText.Text = Read(out var rate) ?? "";
        if (ErrorText.Text.Length > 0) return;
        var price = _line.PriceWithRate(rate);
        PriceBox.Text = Format(price);
        // The box not being typed in follows.
        _ready = false;
        if (PercentRadio.IsChecked == true) AmountBox.Text = Format(price - _line.BasePrice);
        else PercentBox.Text = Format(rate);
        _ready = true;
    }

    private void FocusActiveBox()
    {
        var box = AmountRadio.IsChecked == true ? AmountBox : PercentBox;
        box.Focus();
        box.SelectAll();
    }
}
