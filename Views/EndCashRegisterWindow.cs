using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// End Cash Register (tutorial D408, page 1 and 2): Cash Amount, the Select Denomination link with the counts beside it
/// ("..." before any count), Note with Pick Message, Save and Cancel. Laid out like Start Cash Register. Built in code.
/// </summary>
public sealed class EndCashRegisterWindow : DialogBase
{
    private const string NoCounts = "...";

    private readonly StoreData _store;
    private readonly TextBox _amount;
    private readonly TextBlock _denominations;
    private readonly TextBox _note;
    private IReadOnlyList<int>? _counts;

    public EndCashRegisterWindow(StoreData store)
    {
        _store = store;
        Title = "End Cash Register";
        FontSize = 11;
        Background = Brushes.White;

        var canvas = new Canvas { Width = 454, Height = 190, Background = Brushes.White };
        Label(canvas, "Cash Amount :", 14);
        _amount = new TextBox { Width = 98, Height = 20, Text = Money(0) };
        _amount.SetResourceReference(StyleProperty, "WinNumberBox");
        AmountEntry.Attach(_amount, decimals: true);
        _amount.GotKeyboardFocus += (_, _) =>
        {
            _amount.Text = Entered.ToString("0.##", CultureInfo.CurrentCulture);
            _amount.SelectAll();
        };
        _amount.LostKeyboardFocus += (_, _) => _amount.Text = Money(Entered);
        At(canvas, _amount, 167, 11);

        var link = new Button { Content = "Select Denomination :" };
        link.SetResourceReference(StyleProperty, "LinkButton");
        link.Click += (_, _) => PickDenominations();
        Canvas.SetRight(link, 454 - 154);
        Canvas.SetTop(link, 40);
        canvas.Children.Add(link);
        _denominations = new TextBlock { Text = NoCounts, Width = 280, TextTrimming = TextTrimming.CharacterEllipsis };
        At(canvas, _denominations, 167, 40);

        Label(canvas, "Note :", 68);
        _note = new TextBox { Width = 214, Height = 70, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _note.SetResourceReference(StyleProperty, "WinNumberBox");
        At(canvas, _note, 167, 66);
        var pick = new Button { Content = "Pick\nMessage", Width = 70, Height = 70 };
        pick.SetResourceReference(StyleProperty, "WinButton");
        pick.Click += (_, _) =>
        {
            if (DocumentNoteManagerWindow.Pick(this, _store, "Sales Invoice") is { } picked) _note.Text = picked;
        };
        At(canvas, pick, 388, 66);

        var save = new Button { Content = "Save", Width = 81, Height = 24 };
        save.SetResourceReference(StyleProperty, "GreenBevelButton");
        save.Click += Accept_Click;
        At(canvas, save, 273, 156);
        var cancel = new Button { Content = "Cancel", Width = 81, Height = 24, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "GreenBevelButton");
        At(canvas, cancel, 360, 156);

        Content = canvas;
        Loaded += (_, _) => { _amount.Focus(); _amount.SelectAll(); };
    }

    public decimal Amount { get; private set; }
    public string Note { get; private set; } = "";

    private decimal Entered => TryParseAmount(_amount.Text, out var amount) ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : 0;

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
        Note = _note.Text.Trim();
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
