using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>The discount a line is to carry (an amount with tax; zero takes it off) and why.</summary>
public sealed record ManualDiscountResult(decimal Amount, string Reason);

/// <summary>
/// Add Manual Discount (tutorial D005): an amount or a percentage off one line, taken off the price with tax or off the
/// basic price. A percentage is the same either way; an amount before tax takes its tax off too.
/// </summary>
public partial class ManualDiscountWindow : DialogBase
{
    private readonly InvoiceLine _line;
    private readonly decimal? _maxPercent;
    private readonly bool _ready;

    public ManualDiscountWindow(InvoiceLine line, decimal? maxPercent)
    {
        InitializeComponent();
        _line = line;
        _maxPercent = maxPercent;
        CodeText.Text = line.Product.Code;
        NameText.Text = line.Product.Name;
        BaseOut.Text = Format(line.BasePrice);
        PriceOut.Text = Format(line.UnitPrice);
        QtyOut.Text = line.Quantity.ToString("0.00", CultureInfo.CurrentCulture);
        GrossOut.Text = Format(line.GrossAmount);
        if (line.ManualDiscount > 0) AmountBox.Text = Format(line.ManualDiscount);
        ReasonBox.Text = line.DiscountNote;
        RemoveButton.IsEnabled = line.ManualDiscount > 0;
        _ready = true;
        UpdateModes();
        Recalculate();
        Loaded += (_, _) => FocusActiveBox();
    }

    public ManualDiscountResult? Result { get; private set; }

    protected override void Accept()
    {
        var error = Calculate(out var amount, out var percent);
        if (error is not null || amount <= 0)
        {
            ErrorText.Text = error ?? "Enter a discount.";
            FocusActiveBox();
            return;
        }
        // The employee's "Maximum Spot Discount" limits a manual discount too.
        if (_maxPercent is { } max && percent > max)
        {
            MessageWindow.ShowInfo(this, "Information", $"You cannot give discount more than \"{max.ToString("0.##", CultureInfo.CurrentCulture)}\" percentage.");
            FocusActiveBox();
            return;
        }
        Result = new ManualDiscountResult(amount, ReasonBox.Text.Trim());
        DialogResult = true;
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        Result = new ManualDiscountResult(0, "");
        DialogResult = true;
    }

    private void Mode_Changed(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        UpdateModes();
        Recalculate();
        FocusActiveBox();
    }

    // The two boxes are one choice, as in the original.
    private void AfterTax_Click(object sender, RoutedEventArgs e) => SetTaxSide(before: AfterTaxBox.IsChecked != true);

    private void BeforeTax_Click(object sender, RoutedEventArgs e) => SetTaxSide(before: BeforeTaxBox.IsChecked == true);

    private void SetTaxSide(bool before)
    {
        BeforeTaxBox.IsChecked = before;
        AfterTaxBox.IsChecked = !before;
        Recalculate();
    }

    private void Input_Changed(object sender, TextChangedEventArgs e)
    {
        if (_ready) Recalculate();
    }

    private void UpdateModes()
    {
        AmountBox.IsEnabled = AmountRadio.IsChecked == true;
        PercentBox.IsEnabled = PercentRadio.IsChecked == true;
    }

    private void FocusActiveBox()
    {
        var box = PercentRadio.IsChecked == true ? PercentBox : AmountBox;
        box.Focus();
        box.SelectAll();
    }

    private void Recalculate()
    {
        ErrorText.Text = Calculate(out var amount, out var percent) ?? "";
        PctOut.Text = $"{percent:0.00} %";
        BeforeOut.Text = Format(Math.Round(amount / (1 + _line.TaxRate / 100m), 2));
        AfterOut.Text = Format(amount);
        NewOut.Text = Format(_line.GrossAmount - amount);
    }

    /// <summary>The discount with tax from the active box. Returns an error message, or null.</summary>
    private string? Calculate(out decimal amount, out decimal percent)
    {
        amount = 0;
        percent = 0;
        var percentMode = PercentRadio.IsChecked == true;
        var box = percentMode ? PercentBox : AmountBox;
        if (string.IsNullOrWhiteSpace(box.Text)) return null;
        if (!TryParseAmount(box.Text, out var value) || value < 0) return "Enter a number of 0 or more.";
        var gross = _line.GrossAmount;
        if (gross <= 0) return "Nothing to discount.";

        if (percentMode)
        {
            if (value > 100) return "Percentage cannot be more than 100.";
            percent = value;
            amount = Math.Round(gross * value / 100m, 2);
        }
        else
        {
            var withTax = Math.Round(BeforeTaxBox.IsChecked == true ? value * (1 + _line.TaxRate / 100m) : value, 2);
            if (withTax > gross) return $"Discount cannot be more than {Format(gross)}.";
            amount = withTax;
            percent = Math.Round(amount / gross * 100m, 2);
        }
        return null;
    }
}
