using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartPOSv1.Views;

/// <summary>
/// Start Cash Register (tutorial D684 p3): Cash Register (read-only), Add Opening Balance, the Select Denomination link with the
/// counts beside it, Save, Cancel. Save returns the amount; the caller moves it from the main (master) cash register.
/// </summary>
public sealed class StartCashRegisterWindow : DialogBase
{
    private readonly TextBox _amount;
    private readonly TextBlock _denominations;

    public StartCashRegisterWindow(string registerName)
    {
        Title = "Start Cash Register";
        Width = 500;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;

        var grid = new Grid { Margin = new Thickness(14, 12, 14, 6) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < 3; i++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });

        Add(grid, 0, 0, Label("Cash Register :"));
        Add(grid, 0, 1, new TextBlock { Text = registerName, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) });
        Add(grid, 1, 0, Label("Add Opening Balance :"));
        _amount = new TextBox { Width = 105, Height = 20, HorizontalAlignment = HorizontalAlignment.Left, TextAlignment = TextAlignment.Right, Margin = new Thickness(6, 0, 0, 0) };
        _amount.SetResourceReference(StyleProperty, "EntryTextBox");
        Add(grid, 1, 1, _amount);

        var link = new Button { Content = "Select Denomination :", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        link.SetResourceReference(StyleProperty, "LinkButton");
        link.Click += (_, _) => PickDenominations();
        Add(grid, 2, 0, link);
        _denominations = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        Add(grid, 2, 1, _denominations);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(14, 6, 14, 12) };
        var save = new Button { Content = "Save", MinWidth = 90, Margin = new Thickness(0, 0, 6, 0) };
        save.SetResourceReference(StyleProperty, "DialogButton");
        save.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 90, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);

        var root = new StackPanel();
        root.Children.Add(grid);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => { _amount.Focus(); _amount.SelectAll(); };
    }

    public decimal Amount { get; private set; }

    private void PickDenominations()
    {
        var dialog = new CurrencyDenominationsWindow { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _amount.Text = dialog.Total.ToString("0.00", CultureInfo.CurrentCulture);
        _denominations.Text = dialog.Summary;
        _denominations.ToolTip = dialog.Summary;
    }

    protected override void Accept()
    {
        var text = _amount.Text.Trim();
        if (!decimal.TryParse(text.Length == 0 ? "0" : text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount < 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Enter an opening balance of 0 or more.");
            _amount.Focus();
            _amount.SelectAll();
            return;
        }
        Amount = amount;
        DialogResult = true;
    }

    private static TextBlock Label(string text) => new() { Text = text, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };

    private static void Add(Grid grid, int row, int column, UIElement child)
    {
        Grid.SetRow(child, row);
        Grid.SetColumn(child, column);
        grid.Children.Add(child);
    }
}
