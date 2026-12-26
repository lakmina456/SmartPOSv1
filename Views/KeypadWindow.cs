using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// General Settings > Application > "On Screen Numpad Keyboard" (tutorial D664): a click on a number box opens the Keypad.
/// Number boxes are the right aligned ones.
/// </summary>
public static class Numpad
{
    public static void Attach(StoreData store) => EventManager.RegisterClassHandler(typeof(TextBox), UIElement.PreviewMouseLeftButtonUpEvent,
        new MouseButtonEventHandler((sender, _) =>
        {
            var box = (TextBox)sender;
            if (box.TextAlignment != TextAlignment.Right || box.IsReadOnly || !box.IsEnabled || !Wanted(store)) return;
            // After the click is over, so the box does not keep the mouse.
            box.Dispatcher.BeginInvoke(DispatcherPriority.Input, () => Open(box, store));
        }));

    private static bool Wanted(StoreData store) => store.Settings.NumpadShow switch
    {
        "always" => true,
        "never" => false,
        _ => !HasKeyboard(),
    };

    private static void Open(TextBox box, StoreData store)
    {
        if (Window.GetWindow(box) is not { } owner) return;
        var pad = new KeypadWindow(store, box.Text, box.MaxLength) { Owner = owner };
        if (pad.ShowDialog() != true) return;
        box.Text = pad.Value;
        box.CaretIndex = box.Text.Length;
        box.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInputDevice
    {
        public IntPtr Device;
        public uint Type;
    }

    [DllImport("user32.dll")]
    private static extern uint GetRawInputDeviceList([Out] RawInputDevice[]? devices, ref uint count, uint size);

    private static bool HasKeyboard()
    {
        const uint keyboard = 1;
        uint count = 0, size = (uint)Marshal.SizeOf<RawInputDevice>();
        // When Windows cannot say, the keyboard is taken to be there.
        if (GetRawInputDeviceList(null, ref count, size) != 0) return true;
        var devices = new RawInputDevice[count];
        if (GetRawInputDeviceList(devices, ref count, size) == uint.MaxValue) return true;
        return devices.Take((int)count).Any(d => d.Type == keyboard);
    }
}

/// <summary>"Keypad" (D664 p3): digits, Backspace, Del, Clear, the arrows, Settings and Done.</summary>
public sealed class KeypadWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly TextBox _box = new() { Width = 159, Height = 24, FontSize = 17, Margin = new Thickness(3) };
    private readonly Grid _digits = new();
    private readonly string _separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

    public KeypadWindow(StoreData store, string value, int maxLength)
    {
        _store = store;
        Title = "Keypad";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        _box.MaxLength = maxLength;
        _box.Text = value;
        AmountEntry.Attach(_box, decimals: true);

        var left = new StackPanel();
        left.Children.Add(_box);
        left.Children.Add(_digits);
        for (var i = 0; i < 3; i++) _digits.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        for (var i = 0; i < 4; i++) _digits.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        BuildDigits();

        var right = new StackPanel { Margin = new Thickness(14, 0, 0, 0), Width = 86 };
        right.Children.Add(Key("Backspace", 80, 24, () => Delete(-1)));
        right.Children.Add(Pair(Key("Del", 37, 34, () => Delete(1)), Key("Clear", 37, 34, () => _box.Text = "")));
        right.Children.Add(Pair(Key("<-", 37, 34, () => Move(-1)), Key("->", 37, 34, () => Move(1))));
        right.Children.Add(Key("Settings", 80, 34, ChangeKeypad));
        var done = Key("Done", 80, 80, Accept);
        done.FontSize = 17;
        right.Children.Add(done);

        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8) };
        panel.Children.Add(left);
        panel.Children.Add(right);
        Content = panel;

        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Enter) Accept();
            else if (e.Key == System.Windows.Input.Key.Escape) Close();
            else return;
            e.Handled = true;
        };
        Loaded += (_, _) => { _box.Focus(); _box.SelectAll(); };
    }

    public string Value => _box.Text;

    protected override void Accept() => DialogResult = true;

    private void BuildDigits()
    {
        _digits.Children.Clear();
        string[] rows = _store.Settings.NumpadSevenOnTop ? ["789", "456", "123"] : ["123", "456", "789"];
        for (var row = 0; row < rows.Length; row++)
            for (var column = 0; column < 3; column++) AddDigit(rows[row][column].ToString(), row, column, 1);
        AddDigit("0", 3, 0, 2);
        AddDigit(_separator, 3, 2, 1);
    }

    private void AddDigit(string text, int row, int column, int span)
    {
        var key = Key(text, 49 * span + 6 * (span - 1), 45, () => Type(text));
        key.FontSize = 17;
        Grid.SetRow(key, row);
        Grid.SetColumn(key, column);
        Grid.SetColumnSpan(key, span);
        _digits.Children.Add(key);
    }

    private static Button Key(string text, double width, double height, Action press)
    {
        var button = new Button { Content = text, Width = width, Height = height, MinWidth = 0, Margin = new Thickness(3), Padding = new Thickness(0), Focusable = false };
        button.SetResourceReference(StyleProperty, "PlainButton");
        button.Click += (_, _) => press();
        return button;
    }

    private static StackPanel Pair(Button first, Button second)
    {
        var pair = new StackPanel { Orientation = Orientation.Horizontal };
        pair.Children.Add(first);
        pair.Children.Add(second);
        return pair;
    }

    private void Type(string text)
    {
        var rest = _box.Text.Remove(_box.SelectionStart, _box.SelectionLength);
        if (text == _separator && rest.Contains(_separator) || _box.MaxLength > 0 && rest.Length >= _box.MaxLength) return;
        var at = _box.SelectionStart;
        _box.Text = rest.Insert(at, text);
        _box.CaretIndex = at + text.Length;
    }

    /// <summary>Backspace (-1) takes the character before the caret, Del (1) the one after it.</summary>
    private void Delete(int direction)
    {
        var at = _box.SelectionStart;
        if (_box.SelectionLength > 0) _box.SelectedText = "";
        else if (direction < 0 && at > 0) _box.Text = _box.Text.Remove(--at, 1);
        else if (direction > 0 && at < _box.Text.Length) _box.Text = _box.Text.Remove(at, 1);
        _box.CaretIndex = at;
    }

    private void Move(int step)
    {
        var at = Math.Clamp(_box.SelectionStart + step, 0, _box.Text.Length);
        _box.SelectionLength = 0;
        _box.CaretIndex = at;
    }

    /// <summary>"Keypad Settings" (D664 p3): the layout and when the keypad shows.</summary>
    private void ChangeKeypad()
    {
        var dialog = new KeypadSettingsWindow(_store) { Owner = this };
        if (dialog.ShowDialog() == true) BuildDigits();
    }
}

public sealed class KeypadSettingsWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly RadioButton _oneOnTop = new() { Content = "1 2 3\n4 5 6\n7 8 9\n0", GroupName = "Layout", Margin = new Thickness(24, 4, 30, 4) };
    private readonly RadioButton _sevenOnTop = new() { Content = "7 8 9\n4 5 6\n1 2 3\n0", GroupName = "Layout", Margin = new Thickness(0, 4, 24, 4) };
    private readonly (string Value, RadioButton Radio)[] _show =
    [
        ("none", new RadioButton { Content = "Show When Keyboard is Not Connected", GroupName = "Show", Margin = new Thickness(0, 4, 0, 4) }),
        ("always", new RadioButton { Content = "Always Show", GroupName = "Show", Margin = new Thickness(0, 4, 0, 4) }),
        ("never", new RadioButton { Content = "Never Show", GroupName = "Show", Margin = new Thickness(0, 4, 0, 4) }),
    ];

    public KeypadSettingsWindow(StoreData store)
    {
        _store = store;
        Title = "Keypad Settings";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        (store.Settings.NumpadSevenOnTop ? _sevenOnTop : _oneOnTop).IsChecked = true;
        foreach (var (value, radio) in _show) radio.IsChecked = value == store.Settings.NumpadShow;

        var layout = new StackPanel { Orientation = Orientation.Horizontal };
        layout.Children.Add(_oneOnTop);
        layout.Children.Add(_sevenOnTop);
        var show = new StackPanel();
        foreach (var (_, radio) in _show) show.Children.Add(radio);
        var panel = new StackPanel { Margin = new Thickness(10) };
        panel.Children.Add(Group("Layout", layout));
        panel.Children.Add(Group("Show", show));

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) };
        var ok = new Button { Content = "OK", IsDefault = true };
        ok.SetResourceReference(StyleProperty, "PlainButton");
        ok.Click += (_, _) => Accept();
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "PlainButton");
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;
        Loaded += (_, _) => ok.Focus();
    }

    private static GroupBox Group(string header, UIElement content)
    {
        var box = new GroupBox { Header = header, Content = content };
        box.SetResourceReference(StyleProperty, "SectionBox");
        return box;
    }

    protected override void Accept()
    {
        try
        {
            _store.ChangeSettings(new Dictionary<string, string>
            {
                ["gen.numpad_layout"] = _sevenOnTop.IsChecked == true ? "789" : "123",
                ["gen.numpad"] = _show.First(s => s.Radio.IsChecked == true).Value,
            });
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
            return;
        }
        DialogResult = true;
    }
}
