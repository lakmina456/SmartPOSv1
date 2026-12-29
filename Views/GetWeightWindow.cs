using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// Get Weight (live original, live_parity/S1/20-27; tutorial D491): asked when an item "Is Measured at the time of sale" is put on the bill.
/// The weight and the price for that weight follow each other: 2 Kg of a 30.00 item shows 60.00, and 60.00 shows 2 Kg.
/// </summary>
public sealed class GetWeightWindow : DialogBase
{
    private readonly decimal _unitPrice;
    private readonly TextBox _weight = new() { Height = 26, FontSize = 15, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly TextBox _price = new() { Height = 20, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right, Text = "0.00" };
    private bool _changing;

    public GetWeightWindow(Product product, decimal unitPrice)
    {
        _unitPrice = unitPrice;
        Title = "Get Weight";
        var panel = new StackPanel { Margin = new Thickness(10, 8, 10, 10), Width = 300 };
        panel.Children.Add(Info("Code :", new TextBlock { Text = product.Code }));
        panel.Children.Add(Info("Name :", new TextBlock { Text = product.Name }));
        panel.Children.Add(Info("Unit Price :", new TextBlock { Text = unitPrice.ToString("0.00", CultureInfo.InvariantCulture), Foreground = System.Windows.Media.Brushes.Red, FontWeight = FontWeights.Bold, FontSize = 14 }));

        var weightRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 18, 0, 8) };
        weightRow.Children.Add(Caption("Enter Weight :"));
        _weight.Width = 167;
        weightRow.Children.Add(_weight);
        weightRow.Children.Add(new TextBlock { Text = product.Unit, Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        panel.Children.Add(weightRow);
        var priceRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
        priceRow.Children.Add(Caption("Price For Weight :"));
        _price.Width = 167;
        priceRow.Children.Add(_price);
        panel.Children.Add(priceRow);

        var ok = new Button { Content = "OK", Width = 62, Height = 23, IsDefault = true, HorizontalAlignment = HorizontalAlignment.Center };
        ok.SetResourceReference(StyleProperty, "GreenOkButton");
        ok.Click += Accept_Click;
        // Greyed until there is a weight, as in the original (live_parity/S1/20).
        void Grey() { ok.IsEnabled = Weight > 0; ok.Opacity = ok.IsEnabled ? 1 : 0.45; }
        _weight.TextChanged += (_, _) => Grey();
        Grey();
        // There is no Cancel button, so Esc closes it here (the original adds nothing on Esc).
        PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape) { e.Handled = true; DialogResult = false; } };
        panel.Children.Add(ok);
        Content = panel;
        SizeToContent = SizeToContent.WidthAndHeight;

        Infrastructure.AmountEntry.Attach(_weight, decimals: true);
        Infrastructure.AmountEntry.Attach(_price, decimals: true);
        _weight.TextChanged += (_, _) => Sync(fromWeight: true);
        _price.TextChanged += (_, _) => Sync(fromWeight: false);
        Loaded += (_, _) => _weight.Focus();
    }

    /// <summary>The weight, 3 decimals as the original shows it.</summary>
    public decimal Weight => Parse(_weight.Text);

    private static decimal Parse(string text) =>
        decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : 0;

    private void Sync(bool fromWeight)
    {
        if (_changing) return;
        _changing = true;
        if (fromWeight) _price.Text = (Parse(_weight.Text) * _unitPrice).ToString("0.00", CultureInfo.InvariantCulture);
        else if (_unitPrice > 0) _weight.Text = Math.Round(Parse(_price.Text) / _unitPrice, 3).ToString("0.###", CultureInfo.InvariantCulture);
        _changing = false;
    }

    private static UIElement Info(string label, TextBlock value)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 3) };
        row.Children.Add(Caption(label));
        value.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(value);
        return row;
    }

    private static TextBlock Caption(string text) => new() { Text = text, Width = 100, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };

    protected override void Accept()
    {
        if (Weight <= 0)
        {
            MessageWindow.ShowWarning(this, Title, "Weight must be above 0.");
            _weight.Focus();
            return;
        }
        DialogResult = true;
    }
}
