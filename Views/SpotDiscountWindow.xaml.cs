using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Result of the spot discount dialog. Item discounts are stored as an amount on the line.</summary>
public sealed record SpotDiscountResult(bool ForInvoice, SpotDiscount Discount);

/// <summary>Add Spot Discount: an amount or percentage off the whole invoice or off the selected item.</summary>
public partial class SpotDiscountWindow : DialogBase
{
    private readonly InvoiceLine? _line;
    private readonly decimal _invoiceAmount;
    private readonly decimal _invoiceBeforeTax;
    private readonly decimal? _maxPercent;
    private bool _ready;

    /// <param name="linesTotal">Invoice amount after item discounts, before any invoice discount.</param>
    /// <param name="maxPercent">The signed-in employee's "Maximum Spot Discount" percentage, or null when not limited.</param>
    public SpotDiscountWindow(decimal linesTotal, decimal linesBeforeTax, InvoiceLine? selectedLine, SpotDiscount? current, decimal? maxPercent = null)
    {
        InitializeComponent();
        _maxPercent = maxPercent;
        _line = selectedLine;
        _invoiceAmount = linesTotal;
        _invoiceBeforeTax = linesBeforeTax;

        InvBeforeTaxOut.Text = Format(_invoiceBeforeTax);
        InvAfterTaxOut.Text = Format(_invoiceAmount);
        if (current is not null)
        {
            if (current.Percent is { } pct) InvPercentBox.Text = pct.ToString("0.##", CultureInfo.CurrentCulture);
            else { InvAmountRadio.IsChecked = true; InvAmountBox.Text = Format(current.Amount); }
            ReasonBox.Text = current.Reason;
        }

        ItemRadio.IsEnabled = _line is not null;
        if (_line is not null)
        {
            ItemCodeText.Text = _line.Product.Code;
            ItemNameText.Text = _line.Product.Name;
            ItemBaseOut.Text = Format(_line.BasePrice);
            ItemPriceOut.Text = Format(_line.UnitPrice);
            ItemQtyOut.Text = _line.Quantity.ToString("0.00", CultureInfo.CurrentCulture);
            if (_line.ManualDiscount > 0) ItemAmountBox.Text = Format(_line.ManualDiscount);
        }

        _ready = true;
        UpdateModes();
        Recalculate();
        Loaded += (_, _) => FocusActiveBox();
    }

    public SpotDiscountResult? Result { get; private set; }

    protected override void Accept()
    {
        var error = Calculate(out var amount, out var percent);
        if (error is not null || amount <= 0)
        {
            ErrorText.Text = error ?? "Enter a discount.";
            FocusActiveBox();
            return;
        }
        if (_maxPercent is { } max && percent > max)
        {
            // Live original (D573): the box shows after the amounts are recalculated; the discount is not applied and the dialog stays open.
            Recalculate();
            MessageWindow.ShowInfo(this, "Information", $"You cannot give spot discount more than \"{max.ToString("0.##", CultureInfo.CurrentCulture)}\" percentage.");
            FocusActiveBox();
            return;
        }
        var reason = ReasonBox.Text.Trim();
        var forInvoice = InvoiceRadio.IsChecked == true;
        var percentMode = forInvoice ? InvPercentRadio.IsChecked == true : ItemPercentRadio.IsChecked == true;
        Result = new SpotDiscountResult(forInvoice, new SpotDiscount(percentMode ? percent : null, amount, reason));
        DialogResult = true;
    }

    private void Target_Changed(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        UpdateModes();
        Recalculate();
        FocusActiveBox();
    }

    private void Mode_Changed(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        UpdateModes();
        Recalculate();
        FocusActiveBox();
    }

    private void Input_Changed(object sender, TextChangedEventArgs e)
    {
        if (_ready) Recalculate();
    }

    private void UpdateModes()
    {
        var forInvoice = InvoiceRadio.IsChecked == true;
        InvoiceGroup.IsEnabled = forInvoice;
        ItemGroup.IsEnabled = !forInvoice;
        InvAmountBox.IsEnabled = InvAmountRadio.IsChecked == true;
        InvPercentBox.IsEnabled = InvPercentRadio.IsChecked == true;
        ItemAmountBox.IsEnabled = ItemAmountRadio.IsChecked == true;
        ItemPercentBox.IsEnabled = ItemPercentRadio.IsChecked == true;
    }

    private void FocusActiveBox()
    {
        TextBox box = InvoiceRadio.IsChecked == true
            ? (InvPercentRadio.IsChecked == true ? InvPercentBox : InvAmountBox)
            : (ItemPercentRadio.IsChecked == true ? ItemPercentBox : ItemAmountBox);
        box.Focus();
        box.SelectAll();
    }

    private void Recalculate()
    {
        var error = Calculate(out var amount, out var percent);
        ErrorText.Text = error ?? "";
        var pctText = $"{percent:0.00} %";
        if (InvoiceRadio.IsChecked == true)
        {
            InvPctOut.Text = pctText;
            InvDiscountOut.Text = Format(amount);
            InvNewOut.Text = Format(_invoiceAmount - amount);
        }
        else if (_line is not null)
        {
            ItemPctOut.Text = pctText;
            ItemDiscountOut.Text = Format(amount);
            ItemNewOut.Text = Format(_line.GrossAmount - amount);
        }
    }

    /// <summary>Works out the discount from whichever box is active. Returns an error message, or null.</summary>
    private string? Calculate(out decimal amount, out decimal percent)
    {
        amount = 0;
        percent = 0;
        var forInvoice = InvoiceRadio.IsChecked == true;
        var baseAmount = forInvoice ? _invoiceAmount : _line?.GrossAmount ?? 0;
        var percentMode = forInvoice ? InvPercentRadio.IsChecked == true : ItemPercentRadio.IsChecked == true;
        var box = forInvoice ? (percentMode ? InvPercentBox : InvAmountBox) : (percentMode ? ItemPercentBox : ItemAmountBox);

        if (string.IsNullOrWhiteSpace(box.Text)) return null;
        if (!TryParseAmount(box.Text, out var value) || value < 0) return "Enter a number of 0 or more.";
        if (baseAmount <= 0) return "Nothing to discount.";

        if (percentMode)
        {
            if (value > 100) return "Percentage cannot be more than 100.";
            percent = value;
            amount = Math.Round(baseAmount * value / 100m, 2);
        }
        else
        {
            if (value > baseAmount) return $"Discount cannot be more than {Format(baseAmount)}.";
            amount = Math.Round(value, 2);
            percent = Math.Round(amount / baseAmount * 100m, 2);
        }
        return null;
    }
}
