using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace SmartPOSv1.Views;

/// <summary>
/// Currency Denominations — opened from Select Denomination on Add New Cash Transfer
/// (HDPOS behaviour_map 11). Clear / OK (F8) / Cancel.
/// </summary>
public sealed class CurrencyDenominationsWindow : DialogBase
{
    private static readonly decimal[] NoteValues = [2000, 1000, 500, 200, 100, 50, 20, 10, 5, 2, 1];
    private static readonly decimal[] CoinValues = [10, 5, 2, 1, 0.50m, 0.25m, 0.10m, 0.05m, 0.01m];

    private readonly List<(decimal Value, TextBox Qty)> _rows = [];
    private readonly TextBlock _totalText;

    public CurrencyDenominationsWindow(decimal initialTotal = 0)
    {
        Title = "Currency Denominations";
        Width = 520;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;

        var grid = new Grid { Margin = new Thickness(12, 10, 12, 4) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var notes = BuildColumn("Notes", NoteValues);
        var coins = BuildColumn("Coins", CoinValues);
        Grid.SetColumn(notes, 0);
        Grid.SetColumn(coins, 1);
        grid.Children.Add(notes);
        grid.Children.Add(coins);

        _totalText = new TextBlock
        {
            Text = "Total - 0.00",
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(12, 6, 12, 4),
            HorizontalAlignment = HorizontalAlignment.Right,
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(12, 4, 12, 12),
        };
        var clear = new Button { Content = "Clear", MinWidth = 72 };
        clear.SetResourceReference(StyleProperty, "PlainButton");
        clear.Click += (_, _) => ClearAll();
        var ok = new Button { Content = "OK (F8)", MinWidth = 72 };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 72, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(clear);
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        DockPanel.SetDock(_totalText, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(_totalText);
        root.Children.Add(grid);
        Content = root;

        if (initialTotal > 0)
        {
            // Leave qtys at 0; user fills. Total starts at 0 until edited.
        }
        RefreshTotal();
        Loaded += (_, _) => { if (_rows.Count > 0) { _rows[0].Qty.Focus(); _rows[0].Qty.SelectAll(); } };
    }

    public decimal Total { get; private set; }

    /// <summary>The counts entered, as the reference shows them beside Select Denomination: "100(2); 50(2); 5(10);".</summary>
    public string Summary { get; private set; } = "";

    protected override void Accept()
    {
        Total = ComputeTotal();
        Summary = string.Concat(_rows
            .Select(r => (r.Value, Count: int.TryParse(r.Qty.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var n) ? n : 0))
            .Where(r => r.Count > 0)
            .Select(r => $"{r.Value.ToString("0.##", CultureInfo.CurrentCulture)}({r.Count}); "));
        DialogResult = true;
    }

    private StackPanel BuildColumn(string title, decimal[] values)
    {
        var panel = new StackPanel { Margin = new Thickness(4, 0, 4, 0) };
        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 6),
        });
        foreach (var value in values)
        {
            var row = new DockPanel { Margin = new Thickness(0, 1, 0, 1) };
            var label = new TextBlock
            {
                Text = value >= 1 ? $"{value:0}   X" : $"{value:0.##}  X",
                Width = 70,
                VerticalAlignment = VerticalAlignment.Center,
            };
            var qty = new TextBox
            {
                Text = "0",
                Width = 56,
                Height = 20,
                VerticalContentAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Right,
                Margin = new Thickness(6, 0, 0, 0),
            };
            qty.TextChanged += (_, _) => RefreshTotal();
            DockPanel.SetDock(qty, Dock.Right);
            row.Children.Add(qty);
            row.Children.Add(label);
            panel.Children.Add(row);
            _rows.Add((value, qty));
        }
        return panel;
    }

    private void ClearAll()
    {
        foreach (var (_, qty) in _rows) qty.Text = "0";
        RefreshTotal();
    }

    private void RefreshTotal() => _totalText.Text = $"Total - {ComputeTotal().ToString("N2", CultureInfo.CurrentCulture)}";

    private decimal ComputeTotal()
    {
        decimal sum = 0;
        foreach (var (value, qty) in _rows)
        {
            if (int.TryParse(qty.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var n) && n > 0)
                sum += value * n;
        }
        return Math.Round(sum, 2, MidpointRounding.AwayFromZero);
    }
}
