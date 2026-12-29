using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// "Add Card For Payment" (tutorial D481) and "Add Food Coupon For Payment" (D483): one card or coupon of a bill paid with
/// several. Pending Amount on top, the purple arrow (Ctrl+P) puts it in the amount box, the commission is worked out as you type.
/// </summary>
public sealed class AddPaymentWindow : DialogBase
{
    private readonly bool _card;
    private readonly decimal _pending;
    private readonly TextBox _amount = Box(170), _holder = Box(170), _bank = Box(170), _approval = Box(170), _percent = Box(50), _commission = Box(90), _name = Box(170);

    public AddPaymentWindow(bool card, decimal pending, string percent, Func<Window, (string Name, string Percent)?> pick, bool canPick)
    {
        _card = card;
        _pending = pending;
        Title = card ? "Add Card For Payment" : "Add Food Coupon For Payment";
        _percent.Text = percent;
        _commission.IsReadOnly = true;
        _commission.Background = System.Windows.Media.Brushes.WhiteSmoke;
        _name.IsReadOnly = true;

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(Row("Pending Amount :", new TextBlock { Text = pending.ToString("0.00", CultureInfo.CurrentCulture), VerticalAlignment = VerticalAlignment.Center }));
        var dots = FormBits.Dots((_, _) =>
        {
            if (pick(this) is not { } picked) return;
            _name.Text = picked.Name;
            if (!_card) _percent.Text = picked.Percent;
        });
        dots.IsEnabled = canPick;
        if (!card) panel.Children.Add(Row("Food Coupon :", _name, dots));

        var fill = new Button { Focusable = false };
        fill.SetResourceReference(StyleProperty, "FillArrowButton");
        fill.Click += (_, _) => Fill();
        panel.Children.Add(Row(card ? "Amount :" : "Food Coupon Amount :", _amount, fill));
        if (card)
        {
            panel.Children.Add(Row("Card Holder Name :", _holder));
            panel.Children.Add(Row("Bank Name :", _bank));
            panel.Children.Add(Row("Approval Number :", _approval));
            panel.Children.Add(Row("Payment Gateway :", _name, dots));
        }
        panel.Children.Add(Row(card ? "Commission :" : "Commission Percent :", _percent, new TextBlock { Text = " %", VerticalAlignment = VerticalAlignment.Center }));
        panel.Children.Add(Row("Commission Amount :", _commission));
        if (!card) _percent.IsReadOnly = canPick;

        var ok = FormBits.Green("OK (F8)", 80, Accept_Click);
        ok.IsDefault = true;
        var cancel = FormBits.Green("Cancel", 80, (_, _) => { }, cancel: true);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;
        SizeToContent = SizeToContent.WidthAndHeight;

        _amount.TextChanged += (_, _) => Recalculate();
        _percent.TextChanged += (_, _) => Recalculate();
        PreviewKeyDown += (_, e) => { if (e.Key == Key.P && Keyboard.Modifiers == ModifierKeys.Control) { Fill(); e.Handled = true; } };
        Recalculate();
        Loaded += (_, _) => _amount.Focus();
    }

    public CardEntry Card => new(Parse(_amount.Text), Parse(_commission.Text), _holder.Text.Trim(), _bank.Text.Trim(), _approval.Text.Trim(), _name.Text.Trim());
    public CouponEntry Coupon => new(_name.Text.Trim(), Parse(_amount.Text), Parse(_commission.Text));

    private void Fill() => _amount.Text = _pending.ToString("0.00", CultureInfo.CurrentCulture);

    private void Recalculate() => _commission.Text = Math.Round(Parse(_amount.Text) * Parse(_percent.Text) / 100m, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.CurrentCulture);

    private static decimal Parse(string text) => decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var n) && n > 0 ? n : 0;

    protected override void Accept()
    {
        var problem = Parse(_amount.Text) <= 0 ? "Enter the amount."
            : Parse(_percent.Text) >= 100 ? "Enter a valid commission percent."
            : _card && _approval.Text.Trim().Length == 0 ? "Enter the Approval Number."
            : !_card && _name.Text.Trim().Length == 0 ? "Select the food coupon."
            : null;
        if (problem is not null) { MessageWindow.ShowWarning(this, Title, problem); return; }
        DialogResult = true;
    }

    private static TextBox Box(double width) => new() { Width = width, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };

    private static StackPanel Row(string label, params UIElement[] items)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
        row.Children.Add(new TextBlock { Text = label, Width = 140, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        foreach (var item in items) row.Children.Add(item);
        return row;
    }
}
