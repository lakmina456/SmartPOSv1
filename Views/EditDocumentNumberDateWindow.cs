using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Edit Document Number And Date — opened from Sales Return Number / Date links on Composite Sales Return
/// (HDPOS behaviour_map 09). Change Number / Change Date unlock the matching field and OK.
/// </summary>
public sealed class EditDocumentNumberDateWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly TextBox _prefixBox;
    private readonly TextBox _numberBox;
    private readonly DatePicker _datePicker;
    private readonly Button _ok;
    private readonly TextBlock _sample;
    private bool _numberUnlocked;
    private bool _dateUnlocked;

    public EditDocumentNumberDateWindow(StoreData store, string prefix, string number, DateTime date)
    {
        _store = store;
        Title = "Edit Document Number And Date";
        Width = 360;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;

        Prefix = prefix;
        Number = number;
        Date = date.Date;

        var grid = new Grid { Margin = new Thickness(14, 12, 14, 6) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 4; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        AddLabel(grid, 0, 0, "Prefix :");
        _prefixBox = new TextBox
        {
            Text = prefix,
            Height = 22,
            Margin = new Thickness(0, 2, 6, 2),
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        Grid.SetRow(_prefixBox, 0);
        Grid.SetColumn(_prefixBox, 1);
        grid.Children.Add(_prefixBox);

        var changeNumber = new Button { Content = "Change Number", MinWidth = 100, Height = 22, Margin = new Thickness(0, 2, 0, 2) };
        changeNumber.SetResourceReference(StyleProperty, "PlainButton");
        changeNumber.Click += (_, _) => UnlockNumber();
        Grid.SetRow(changeNumber, 0);
        Grid.SetColumn(changeNumber, 2);
        grid.Children.Add(changeNumber);

        AddLabel(grid, 1, 0, "Number :");
        _numberBox = new TextBox
        {
            Text = number,
            Height = 22,
            Margin = new Thickness(0, 2, 6, 2),
            VerticalContentAlignment = VerticalAlignment.Center,
            IsEnabled = false,
            Background = Brushes.Gainsboro,
        };
        Grid.SetRow(_numberBox, 1);
        Grid.SetColumn(_numberBox, 1);
        grid.Children.Add(_numberBox);

        AddLabel(grid, 2, 0, "Date :");
        _datePicker = new DatePicker
        {
            SelectedDate = date.Date,
            Margin = new Thickness(0, 2, 6, 2),
            IsEnabled = false,
        };
        Grid.SetRow(_datePicker, 2);
        Grid.SetColumn(_datePicker, 1);
        grid.Children.Add(_datePicker);

        var changeDate = new Button { Content = "Change Date", MinWidth = 100, Height = 22, Margin = new Thickness(0, 2, 0, 2) };
        changeDate.SetResourceReference(StyleProperty, "PlainButton");
        changeDate.Click += (_, _) => UnlockDate();
        Grid.SetRow(changeDate, 2);
        Grid.SetColumn(changeDate, 2);
        grid.Children.Add(changeDate);

        _sample = new TextBlock
        {
            Text = $"Sample Code: {BuildSample(prefix, number)}",
            Margin = new Thickness(0, 8, 0, 4),
            Foreground = Brushes.DimGray,
        };
        Grid.SetRow(_sample, 3);
        Grid.SetColumnSpan(_sample, 3);
        grid.Children.Add(_sample);

        _prefixBox.TextChanged += (_, _) => RefreshSample();
        _numberBox.TextChanged += (_, _) => RefreshSample();

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(14, 6, 14, 12),
        };
        _ok = new Button { Content = "OK (F8)", MinWidth = 75, IsEnabled = false };
        _ok.SetResourceReference(StyleProperty, "DialogButton");
        _ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 75, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(_ok);
        buttons.Children.Add(cancel);

        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(grid);
        Content = root;

        Loaded += (_, _) => _prefixBox.Focus();
    }

    public string Prefix { get; private set; }
    public string Number { get; private set; }
    public DateTime Date { get; private set; }

    /// <summary>Full document number as shown on the parent (prefix + number digits).</summary>
    public string FullNumber => BuildSample(Prefix, Number);

    protected override void Accept()
    {
        if (!_numberUnlocked && !_dateUnlocked) return;
        var prefix = _prefixBox.Text.Trim();
        var number = _numberBox.Text.Trim();
        if (_numberUnlocked)
        {
            if (prefix.Length == 0)
            {
                MessageWindow.ShowInfo(this, "Information", "Prefix cannot be empty.");
                _prefixBox.Focus();
                return;
            }
            if (number.Length == 0 || !int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                MessageWindow.ShowInfo(this, "Information", "Number must be a whole number.");
                _numberBox.Focus();
                return;
            }
        }
        if (_dateUnlocked && !Access.AllowsDate(this, _store, _datePicker.SelectedDate ?? Date)) return;
        Prefix = prefix;
        Number = number;
        Date = (_datePicker.SelectedDate ?? Date).Date;
        DialogResult = true;
    }

    private void UnlockNumber()
    {
        _numberUnlocked = true;
        _numberBox.IsEnabled = true;
        _numberBox.Background = Brushes.White;
        _ok.IsEnabled = true;
        _numberBox.Focus();
        _numberBox.SelectAll();
    }

    private void UnlockDate()
    {
        _dateUnlocked = true;
        _datePicker.IsEnabled = true;
        _ok.IsEnabled = true;
        _datePicker.Focus();
    }

    private void RefreshSample() =>
        _sample.Text = $"Sample Code: {BuildSample(_prefixBox.Text.Trim(), _numberBox.Text.Trim())}";

    private static string BuildSample(string prefix, string number)
    {
        if (number.Length == 0) return prefix;
        if (int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
            return $"{prefix}{n:00000}";
        return prefix + number;
    }

    private static void AddLabel(Grid grid, int row, int col, string text)
    {
        var label = new TextBlock
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 2, 8, 2),
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        Grid.SetRow(label, row);
        Grid.SetColumn(label, col);
        grid.Children.Add(label);
    }
}
