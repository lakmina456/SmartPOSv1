using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Infrastructure;

namespace SmartPOSv1.Views;

/// <summary>
/// Currency Denominations: the counts of notes, coins and small coins with a total per row and a grand total (live
/// original, live_parity/D2-020/original_denominations.png). Opened from Select Denomination on Start Cash Register and
/// Add New Cash Transfer, and as Pay Now's Denomination Calculator. Clear / OK (F8) / Cancel. Client 803 x 436 at the
/// original's control positions. Built in code, so it has no XAML file.
/// </summary>
public sealed class CurrencyDenominationsWindow : DialogBase
{
    private static readonly (decimal Value, double Top)[] Notes =
        [(2000, 57), (1000, 86), (500, 115), (200, 144), (100, 173), (50, 202), (20, 231), (10, 260), (5, 289), (2, 318), (1, 347)];
    private static readonly (decimal Value, double Top)[] Coins = [(10, 55), (5, 85), (2, 115), (1, 145)];
    private static readonly (decimal Value, double Top)[] SmallCoins = [(0.50m, 229), (0.25m, 258), (0.10m, 288), (0.05m, 316), (0.01m, 346)];

    private readonly List<(decimal Value, TextBox Count, TextBlock Total)> _rows = [];
    private readonly Canvas _canvas = new() { Width = 803, Height = 436, Background = Brushes.White };
    private readonly TextBlock _total;

    /// <param name="counts">Counts of an earlier visit (<see cref="Counts"/>), or null to start at 0.</param>
    public CurrencyDenominationsWindow(IReadOnlyList<int>? counts = null)
    {
        Title = "Currency Denominations";
        FontSize = 11;
        Background = Brushes.White;

        Heading("Denominations", 24, 12);
        Heading("Value", 182, 14);
        Heading("Total", 362, 14);
        Heading("Total", 741, 14);
        Group("Notes", 24, 37);
        Group("Coins", 461, 37);
        Group("Small Coins", 427, 205);
        foreach (var (value, top) in Notes) Row(value, top, 157, 397);
        foreach (var (value, top) in Coins) Row(value, top, 531, 771);
        foreach (var (value, top) in SmallCoins) Row(value, top, 531, 771);
        At(new TextBlock { Text = "Total -", FontSize = 13, FontWeight = FontWeights.Bold }, 581, 375);
        _total = RightText(771, 373, bold: true);

        var clear = Button("Clear", 12);
        clear.Click += (_, _) => { foreach (var row in _rows) row.Count.Text = "0"; };
        var ok = Button("OK", 623);
        ok.IsDefault = true;
        ok.Click += Accept_Click;
        Button("Cancel", 710).IsCancel = true;
        Content = _canvas;

        if (counts is not null)
            for (var i = 0; i < _rows.Count && i < counts.Count; i++) _rows[i].Count.Text = counts[i].ToString(CultureInfo.CurrentCulture);
        RefreshTotals();
        Loaded += (_, _) => _rows[0].Count.Focus();
    }

    public decimal Total { get; private set; }

    /// <summary>The count of every row, in row order.</summary>
    public IReadOnlyList<int> Counts => _rows.Select(r => CountOf(r.Count)).ToList();

    /// <summary>The counts entered, as the reference shows them beside Select Denomination: "100(2); 50(2); 5(10);".</summary>
    public string Summary { get; private set; } = "";

    protected override void Accept()
    {
        Total = _rows.Sum(r => r.Value * CountOf(r.Count));
        Summary = string.Concat(_rows.Where(r => CountOf(r.Count) > 0)
            .Select(r => $"{r.Value.ToString("0.##", CultureInfo.CurrentCulture)}({CountOf(r.Count)}); "));
        DialogResult = true;
    }

    private static int CountOf(TextBox box) =>
        int.TryParse(box.Text, NumberStyles.None, CultureInfo.CurrentCulture, out var count) ? count : 0;

    private void RefreshTotals()
    {
        foreach (var (value, count, total) in _rows) total.Text = Money(value * CountOf(count));
        _total.Text = Money(_rows.Sum(r => r.Value * CountOf(r.Count)));
    }

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.CurrentCulture);

    private void Row(decimal value, double top, double boxLeft, double totalRight)
    {
        var name = value >= 1 ? value.ToString("0", CultureInfo.CurrentCulture) : Money(value);
        var label = new TextBlock { Text = name, FontSize = 13, FontWeight = FontWeights.Bold };
        Canvas.SetRight(label, 803 - (boxLeft - (value >= 1 ? 34 : 30)));
        Canvas.SetTop(label, top + 2);
        _canvas.Children.Add(label);
        At(new TextBlock { Text = "X", FontSize = 13, FontWeight = FontWeights.Bold }, boxLeft - 23, top + 2);

        var count = new TextBox { Text = "0", Width = 100, Height = 20, MaxLength = 7 };
        count.SetResourceReference(StyleProperty, "WinNumberBox");
        System.Windows.Automation.AutomationProperties.SetName(count, $"{name} X");
        AmountEntry.Attach(count, decimals: false);
        count.GotKeyboardFocus += (_, _) => count.SelectAll();
        count.TextChanged += (_, _) => { if (IsLoaded) RefreshTotals(); };
        At(count, boxLeft, top);
        _rows.Add((value, count, RightText(totalRight, top + 2, bold: false)));
    }

    private TextBlock RightText(double right, double top, bool bold)
    {
        var text = new TextBlock { FontSize = 13, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal };
        Canvas.SetRight(text, 803 - right);
        Canvas.SetTop(text, top);
        _canvas.Children.Add(text);
        return text;
    }

    private void Heading(string text, double x, double y) =>
        At(new TextBlock { Text = text, FontSize = 15, FontWeight = FontWeights.Bold, TextDecorations = TextDecorations.Underline }, x, y);

    private void Group(string text, double x, double y) => At(new TextBlock { Text = text, FontWeight = FontWeights.Bold }, x, y);

    private Button Button(string caption, double x)
    {
        var button = new Button { Content = caption, Width = 81, Height = 24 };
        button.SetResourceReference(StyleProperty, "GreenBevelButton");
        At(button, x, 406);
        return button;
    }

    private void At(UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        _canvas.Children.Add(element);
    }
}
