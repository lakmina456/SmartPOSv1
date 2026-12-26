using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SmartPOSv1.Views;

/// <summary>
/// The date box with, when <see cref="ShowTime"/> is on, the time in the same box ("10/12/2026 12:00 AM"), as the original's
/// Time Range (live_parity/D2-002/original_time_range.png). Up and Down change the part at the caret, Alt+Down opens the
/// calendar. A text that is no date and time goes back to the last good value.
/// </summary>
public sealed class DateTimeBox : DatePicker
{
    private const string Pattern = "dd/MM/yyyy hh:mm tt";
    private static readonly string[] Typed = ["d/M/yyyy h:mm tt", "d/M/yyyy h:mmtt", "d/M/yyyy H:mm", "d/M/yyyy"];

    public static readonly DependencyProperty ShowTimeProperty = DependencyProperty.Register(nameof(ShowTime), typeof(bool), typeof(DateTimeBox),
        new PropertyMetadata(false, (d, _) => ((DateTimeBox)d).Render()));

    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(nameof(Time), typeof(TimeSpan), typeof(DateTimeBox),
        new PropertyMetadata(TimeSpan.Zero, (d, _) => ((DateTimeBox)d).Render()));

    private TextBox? _text;
    private UIElement? _dateOnly;

    public bool ShowTime { get => (bool)GetValue(ShowTimeProperty); set => SetValue(ShowTimeProperty, value); }

    /// <summary>Time of day; kept while <see cref="ShowTime"/> is off.</summary>
    public TimeSpan Time { get => (TimeSpan)GetValue(TimeProperty); set => SetValue(TimeProperty, value); }

    /// <summary>The date, with the time when it is shown. Takes over a text that is still being typed.</summary>
    public DateTime Value
    {
        get
        {
            if (ShowTime) Commit();
            var date = (SelectedDate ?? DateTime.Today).Date;
            return ShowTime ? date + Time : date;
        }
    }

    /// <summary>The last moment of a period that ends here: the end of the minute when the time is shown, otherwise of the day.</summary>
    public DateTime End => (ShowTime ? Value.AddMinutes(1) : Value.AddDays(1)).AddTicks(-1);

    /// <summary>Makes <paramref name="range"/> the Time Range tick of a From and a To box: 12:00 AM to 11:59 PM until changed.</summary>
    public static void BindRange(CheckBox range, DateTimeBox from, DateTimeBox to)
    {
        to.Time = new TimeSpan(23, 59, 0);
        foreach (var box in new[] { from, to })
            box.SetBinding(ShowTimeProperty, new Binding(nameof(CheckBox.IsChecked)) { Source = range });
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _dateOnly = GetTemplateChild("PART_TextBox") as UIElement;
        if (GetTemplateChild("PART_Root") is not Grid root) return;
        _text = new TextBox
        {
            Style = null, BorderThickness = new Thickness(0), Background = System.Windows.Media.Brushes.Transparent, Padding = new Thickness(0),
            Margin = new Thickness(1, 1, 33, 1), VerticalContentAlignment = VerticalAlignment.Center, MaxLength = 20,
        };
        _text.LostKeyboardFocus += (_, _) => Commit();
        _text.PreviewKeyDown += Text_PreviewKeyDown;
        root.Children.Insert(2, _text);
        Render();
    }

    protected override void OnSelectedDateChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectedDateChanged(e);
        Render();
    }

    protected override void OnGotFocus(RoutedEventArgs e)
    {
        if (ShowTime && ReferenceEquals(e.OriginalSource, this) && _text is not null) _text.Focus();
        else base.OnGotFocus(e);
    }

    private void Render()
    {
        if (_text is null) return;
        _text.Visibility = ShowTime ? Visibility.Visible : Visibility.Collapsed;
        if (_dateOnly is not null) _dateOnly.Visibility = ShowTime ? Visibility.Collapsed : Visibility.Visible;
        _text.Text = Show((SelectedDate ?? DateTime.Today).Date + Time);
    }

    private static string Show(DateTime value) => value.ToString(Pattern, CultureInfo.InvariantCulture);

    private void Commit()
    {
        if (_text is null) return;
        if (DateTime.TryParseExact(_text.Text.Trim(), Typed, CultureInfo.InvariantCulture, DateTimeStyles.AllowInnerWhite, out var value)) Set(value);
        Render();
    }

    private void Set(DateTime value)
    {
        SelectedDate = value.Date;
        Time = value.TimeOfDay;
    }

    private void Text_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is not (Key.Up or Key.Down)) return;
        e.Handled = true;
        if (Keyboard.Modifiers == ModifierKeys.Alt)
        {
            IsDropDownOpen = true;
            return;
        }
        var caret = _text!.CaretIndex;
        Commit();
        var step = key == Key.Up ? 1 : -1;
        var value = Value;
        // Places in "dd/MM/yyyy hh:mm tt". As in the original's box, a part turns over without changing the parts before it.
        Set(caret switch
        {
            <= 2 => new DateTime(value.Year, value.Month, Turn(value.Day - 1, step, DateTime.DaysInMonth(value.Year, value.Month)) + 1) + value.TimeOfDay,
            <= 5 => value.AddMonths(Turn(value.Month - 1, step, 12) + 1 - value.Month),
            <= 10 => value.Year + step is > 1752 and < 9999 ? value.AddYears(step) : value,
            <= 13 => value.Date + new TimeSpan(value.Hour / 12 * 12 + Turn(value.Hour % 12, step, 12), value.Minute, 0),
            <= 16 => value.Date + new TimeSpan(value.Hour, Turn(value.Minute, step, 60), 0),
            _ => value.Date + new TimeSpan((value.Hour + 12) % 24, value.Minute, 0),
        });
        _text.CaretIndex = caret;
    }

    private static int Turn(int value, int step, int count) => (value + step + count) % count;
}
