using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Views;

/// <summary>
/// Start Cash Register (live original D2-020, live_parity/D2-020/original_start.png): Cash Register (read-only), Add
/// Opening Balance, the Select Denomination link with the counts beside it ("..." before any count), Save and Cancel.
/// Client 454 x 124 at the original's control positions. Built in code, so it has no XAML file.
/// </summary>
public sealed class StartCashRegisterWindow : DialogBase
{
    private const string NoCounts = "...";

    private readonly TextBox _amount;
    private readonly TextBlock _denominations;
    private IReadOnlyList<int>? _counts;

    public StartCashRegisterWindow(string registerName)
    {
        Title = "Start Cash Register";
        FontSize = 11;
        Background = Brushes.White;

        var canvas = new Canvas { Width = 454, Height = 124, Background = Brushes.White };
        Label(canvas, "Cash Register :", 11);
        At(canvas, new TextBlock { Text = registerName }, 167, 11);
        Label(canvas, "Add Opening Balance :", 34);
        _amount = new TextBox { Width = 98, Height = 20, Text = Money(0) };
        _amount.SetResourceReference(StyleProperty, "WinNumberBox");
        AmountEntry.Attach(_amount, decimals: true);
        // As in the original: the box shows "300" while it has the focus and "300.00" after it.
        _amount.GotKeyboardFocus += (_, _) =>
        {
            _amount.Text = Entered.ToString("0.##", CultureInfo.CurrentCulture);
            _amount.SelectAll();
        };
        _amount.LostKeyboardFocus += (_, _) => _amount.Text = Money(Entered);
        At(canvas, _amount, 167, 31);

        var link = new Button { Content = "Select Denomination :" };
        link.SetResourceReference(StyleProperty, "LinkButton");
        link.Click += (_, _) => PickDenominations();
        Canvas.SetRight(link, 454 - 154);
        Canvas.SetTop(link, 58);
        canvas.Children.Add(link);
        _denominations = new TextBlock { Text = NoCounts, Width = 280, TextTrimming = TextTrimming.CharacterEllipsis };
        At(canvas, _denominations, 167, 58);

        var save = new Button { Content = "Save", Width = 81, Height = 24 };
        save.SetResourceReference(StyleProperty, "GreenBevelButton");
        save.Click += Accept_Click;
        At(canvas, save, 273, 91);
        var cancel = new Button { Content = "Cancel", Width = 81, Height = 24, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "GreenBevelButton");
        At(canvas, cancel, 360, 91);

        Content = canvas;
        Loaded += (_, _) => { _amount.Focus(); _amount.SelectAll(); };
    }

    public decimal Amount { get; private set; }

    private decimal Entered => TryParseAmount(_amount.Text, out var amount) ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : 0;

    /// <summary>The counts are kept, so the link opens again with them. A typed amount does not change them.</summary>
    private void PickDenominations()
    {
        var dialog = new CurrencyDenominationsWindow(_counts) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _counts = dialog.Counts;
        _amount.Text = Money(dialog.Total);
        _denominations.Text = dialog.Summary.Length > 0 ? dialog.Summary : NoCounts;
        _denominations.ToolTip = dialog.Summary.Length > 0 ? dialog.Summary : null;
    }

    protected override void Accept()
    {
        Amount = Entered;
        DialogResult = true;
    }

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.CurrentCulture);

    private static void Label(Canvas canvas, string text, double y)
    {
        var label = new TextBlock { Text = text };
        Canvas.SetRight(label, 454 - 154);
        Canvas.SetTop(label, y);
        canvas.Children.Add(label);
    }

    private static void At(Canvas canvas, UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        canvas.Children.Add(element);
    }
}
