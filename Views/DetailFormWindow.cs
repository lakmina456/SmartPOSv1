using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartPOSv1.Views;

/// <summary>Kind of a DetailFormWindow field.</summary>
public enum DetailKind { Text, Number, Check, Date, Lookup, Combo, Multiline, Label, Picture, Password }

/// <summary>
/// One field of a DetailFormWindow. Value is the text, "True"/"False" for a check box, or a date as yyyy-MM-dd
/// ("" for no date). A Lookup field has a "..." button that runs <see cref="Pick"/> (it gets the current value and
/// returns the new one, or null when cancelled). <see cref="ButtonText"/> adds a plain button after the box
/// (Clear, Check ID, Send Email, Change...).
/// </summary>
public sealed class DetailField(string key, string label, string value = "", DetailKind kind = DetailKind.Text)
{
    public string Key { get; } = key;
    public string Label { get; } = label;
    public DetailKind Kind { get; } = kind;
    public string Value { get; set; } = value;
    public bool Required { get; init; }
    public bool ReadOnly { get; init; }
    public double BoxWidth { get; init; } = 180;
    public IReadOnlyList<string> Options { get; init; } = [];
    public Func<string, string?>? Pick { get; init; }
    public string? ButtonText { get; init; }
    public Action<DetailFormWindow>? ButtonAction { get; init; }
    /// <summary>Text after the box ("Days", "Cr", "Qty").</summary>
    public string Suffix { get; init; } = "";
    public string ToolTip { get; init; } = "";
    /// <summary>Key of a Check field (earlier in the form): this field (and its "..." button) is greyed out until that
    /// box is ticked (For Login under "Associate Cash Register with this Login", 10_Cash_Registers/0083). "!key" greys
    /// it out while the box is ticked instead.</summary>
    public string? EnabledBy { get; init; }
    /// <summary>The <see cref="ButtonText"/> button opens something of its own, so <see cref="EnabledBy"/> leaves it usable.</summary>
    public bool ButtonAlwaysOn { get; init; }

    public bool IsChecked => Value == bool.TrueString;
    public decimal Number => decimal.TryParse(Value, NumberStyles.Number, CultureInfo.CurrentCulture, out var n) ? n : 0;
    public DateTime? Date => DateTime.TryParseExact(Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    public static string DateText(DateTime? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
}

/// <summary>
/// A group of fields. Sections with a Title are drawn in a group box. Sections of one column stack top to bottom;
/// sections that share a <see cref="Tab"/> name in a column become the pages of one tab control (Shipping Address /
/// Billing Address in 11_Customers/0085, General Details / User Fields in 13/0095).
/// </summary>
public sealed class DetailSection(string? title, int column, params DetailField[] fields)
{
    public string? Title { get; } = title;
    public int Column { get; } = column;
    public IReadOnlyList<DetailField> Fields { get; } = fields;
    public string? Tab { get; init; }
}

/// <summary>
/// Master record forms of the Set-Up managers (Add New Customer 11/0085, Supplier Information 12/0088, View Business
/// Location 13/0092-0093, Add New Employee 13/0095, Add New Cash Register 10/0083). The reference forms are WinForms
/// screens laid out by hand; this window rebuilds them from columns of labelled group boxes in the same order, with
/// the same captions, buttons and keys (F8 saves, Esc cancels). Exact pixel positions are not copied (see the gap
/// lists). Built in code, so it has no XAML file.
/// </summary>
public sealed class DetailFormWindow : DialogBase
{
    private readonly List<DetailField> _fields = [];
    private readonly Dictionary<DetailField, FrameworkElement> _editors = [];
    private readonly Func<DetailFormWindow, string?>? _validate;
    private readonly bool _readOnly;

    /// <summary>When set, a validation error opens an Information box with this title instead of a Warning titled like the form.</summary>
    public string? InfoTitle { get; init; }

    /// <summary>The text field that has the cursor when the window opens, instead of the first one.</summary>
    public string? FocusKey { get; init; }

    public DetailFormWindow(string title, IReadOnlyList<DetailSection> sections, bool readOnly = false,
        Func<DetailFormWindow, string?>? validate = null, string acceptText = "Save (F8)", double width = 0, double height = 0,
        IReadOnlyList<(string Text, Action<DetailFormWindow> Click)>? extraButtons = null)
    {
        Title = title;
        _validate = validate;
        _readOnly = readOnly;
        FontSize = 11;
        if (width > 0) { SizeToContent = SizeToContent.Manual; Width = width; Height = height; ResizeMode = ResizeMode.CanResize; }

        var columns = new Grid { Margin = new Thickness(8, 8, 8, 0) };
        foreach (var group in sections.GroupBy(s => s.Column).OrderBy(g => g.Key))
        {
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var stack = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
            TabControl? tabs = null;
            foreach (var section in group)
            {
                var body = BuildSection(section);
                if (section.Tab is { } tabName)
                {
                    if (tabs is null) { tabs = new TabControl { Margin = new Thickness(0, 0, 0, 6) }; stack.Children.Add(tabs); }
                    tabs.Items.Add(new TabItem { Header = tabName, Content = body });
                }
                else
                {
                    tabs = null;
                    stack.Children.Add(section.Title is null ? body
                        : new GroupBox { Header = section.Title, Content = body, Margin = new Thickness(0, 0, 0, 6), Padding = new Thickness(4) });
                }
            }
            Grid.SetColumn(stack, columns.ColumnDefinitions.Count - 1);
            columns.Children.Add(stack);
        }

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(8) };
        foreach (var (text, click) in extraButtons ?? [])
        {
            var b = new Button { Content = text, MinWidth = 90 };
            b.SetResourceReference(StyleProperty, "PlainButton");
            b.Margin = new Thickness(0, 0, 6, 0);
            b.Click += (_, _) => click(this);
            buttons.Children.Add(b);
        }
        var ok = new Button { Content = acceptText, MinWidth = 79, IsEnabled = !readOnly };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        buttons.Children.Add(ok);
        var cancel = new Button { Content = readOnly ? "Close" : "Cancel", MinWidth = 79, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(cancel);

        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(new ScrollViewer
        {
            Content = columns, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        });
        Content = root;
        Loaded += (_, _) =>
        {
            var first = FocusKey is { } key && _editors.FirstOrDefault(e => e.Key.Key == key).Value is TextBox wanted ? wanted
                : _editors.Values.OfType<TextBox>().FirstOrDefault(t => !t.IsReadOnly && t.IsEnabled);
            first?.Focus();
            first?.SelectAll();
        };
    }

    /// <summary>A field by key, after OK.</summary>
    public DetailField this[string key] => _fields.First(f => f.Key == key);

    public string Text(string key) => this[key].Value.Trim();
    public bool Checked(string key) => this[key].IsChecked;

    /// <summary>Sets a field's value and its box while the form is open (a Change button or a template).</summary>
    public void SetValue(string key, string value)
    {
        var field = this[key];
        field.Value = value;
        switch (_editors[field])
        {
            case TextBox t: t.Text = value; break;
            case CheckBox c: c.IsChecked = value == bool.TrueString; break;
            case ComboBox c: c.Text = value; break;
            case PasswordBox p: p.Password = value; break;
            case DatePicker d: d.SelectedDate = field.Date; break;
            case TextBlock t: t.Text = value; break;
        }
    }

    /// <summary>Reads a field's current value from its box (before OK).</summary>
    public string Current(string key)
    {
        Collect();
        return this[key].Value.Trim();
    }

    private FrameworkElement BuildSection(DetailSection section)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var field in section.Fields)
        {
            _fields.Add(field);
            var row = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition { Height = field.Kind switch
            {
                DetailKind.Multiline => new GridLength(58),
                DetailKind.Picture => new GridLength(150),
                _ => new GridLength(25),
            } });
            if (field.Kind is not (DetailKind.Check or DetailKind.Picture))
            {
                var label = new TextBlock
                {
                    Text = field.Label.Length == 0 ? "" : field.Label + " :", HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = field.Kind == DetailKind.Multiline ? VerticalAlignment.Top : VerticalAlignment.Center,
                    Margin = new Thickness(0, 3, 6, 0),
                };
                if (field.Required) label.Inlines.Add(new System.Windows.Documents.Run(" *") { Foreground = Brushes.Red });
                Grid.SetRow(label, row);
                grid.Children.Add(label);
            }
            var line = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var editor = BuildEditor(field);
            if (field.Label.Length > 0)
                System.Windows.Automation.AutomationProperties.SetName(editor, field.Label);
            _editors[field] = editor;
            line.Children.Add(editor);
            if (field.Kind == DetailKind.Lookup)
            {
                var dots = new Button { Content = "...", Width = 23, Height = 20, Margin = new Thickness(3, 0, 0, 0), IsEnabled = !_readOnly && !field.ReadOnly };
                dots.SetResourceReference(StyleProperty, "WinButton");
                dots.Click += (_, _) =>
                {
                    if (field.Pick?.Invoke(((TextBox)editor).Text.Trim()) is { } picked) ((TextBox)editor).Text = picked;
                };
                line.Children.Add(dots);
            }
            if (field.Suffix.Length > 0)
                line.Children.Add(new TextBlock { Text = field.Suffix, Margin = new Thickness(4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
            Button? ownButton = null;
            if (field.ButtonText is { } buttonText)
            {
                var b = new Button { Content = buttonText, Height = 20, MinWidth = 50, Margin = new Thickness(4, 0, 0, 0), IsEnabled = !_readOnly };
                b.SetResourceReference(StyleProperty, "WinButton");
                b.Click += (_, _) => field.ButtonAction?.Invoke(this);
                line.Children.Add(b);
                if (field.ButtonAlwaysOn) ownButton = b;
            }
            if (field.EnabledBy is { } gateKey)
            {
                // "!key": enabled while that box is NOT ticked (Credit Limit under "Use System Default Credit Limit").
                var invert = gateKey.StartsWith('!');
                var key = invert ? gateKey[1..] : gateKey;
                if (_fields.FirstOrDefault(f => f.Key == key) is { } owner && _editors[owner] is CheckBox gate)
                {
                    var gated = line.Children.OfType<UIElement>().Where(c => c != ownButton).ToList();
                    void Gate(bool on) { foreach (var child in gated) child.IsEnabled = on && (child is not Control { Tag: false }); }
                    foreach (var child in gated.OfType<Control>().Where(c => !c.IsEnabled)) child.Tag = false; // stays off (read only)
                    Gate((gate.IsChecked == true) != invert);
                    gate.Checked += (_, _) => Gate(!invert);
                    gate.Unchecked += (_, _) => Gate(invert);
                }
            }
            Grid.SetRow(line, row);
            Grid.SetColumn(line, field.Kind is DetailKind.Check or DetailKind.Picture ? 0 : 1);
            if (field.Kind is DetailKind.Check or DetailKind.Picture) Grid.SetColumnSpan(line, 2);
            if (field.Kind == DetailKind.Check) line.Margin = new Thickness(field.Label.Length > 40 ? 0 : 40, 0, 0, 0);
            grid.Children.Add(line);
        }
        return grid;
    }

    private FrameworkElement BuildEditor(DetailField field)
    {
        var locked = _readOnly || field.ReadOnly;
        switch (field.Kind)
        {
            case DetailKind.Check:
                return new CheckBox { Content = field.Label, IsChecked = field.IsChecked, IsEnabled = !locked, VerticalAlignment = VerticalAlignment.Center, ToolTip = Tip(field) };
            case DetailKind.Date:
            {
                var picker = new DatePicker { Width = field.BoxWidth, SelectedDate = field.Date, IsEnabled = !locked, ToolTip = Tip(field) };
                picker.SetResourceReference(StyleProperty, "HdDatePicker");
                return picker;
            }
            case DetailKind.Combo:
            {
                var combo = new ComboBox { Width = field.BoxWidth, Height = 21, ItemsSource = field.Options, IsEditable = true, Text = field.Value, IsEnabled = !locked };
                return combo;
            }
            case DetailKind.Password:
            {
                // A password box never shows what was typed; its value starts empty, so a blank box keeps the old password.
                var box = new PasswordBox { Width = field.BoxWidth, Height = 20, IsEnabled = !locked, ToolTip = Tip(field), VerticalContentAlignment = VerticalAlignment.Center };
                return box;
            }
            case DetailKind.Label:
                return new TextBlock { Text = field.Value, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Bold };
            case DetailKind.Picture:
            {
                var panel = new StackPanel { Orientation = Orientation.Horizontal };
                var border = new Border
                {
                    Width = 150, Height = 140, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1),
                    Child = new Image { Source = new BitmapImage(new Uri($"pack://application:,,,{field.Value}")), Stretch = Stretch.Uniform, Margin = new Thickness(4) },
                };
                panel.Children.Add(border);
                var side = new StackPanel { Margin = new Thickness(4, 0, 0, 0) };
                foreach (var (text, tip) in new[] { ("+", "Add Picture"), ("−", "Remove Picture"), ("↓", "Save Picture") })
                {
                    var b = new Button { Content = text, Width = 24, Height = 24, Margin = new Thickness(0, 0, 0, 4), ToolTip = tip, IsEnabled = !locked };
                    b.SetResourceReference(StyleProperty, "WinButton");
                    b.Click += (_, _) => MessageWindow.ShowInfo(this, Title, $"{tip} is not built yet.");
                    side.Children.Add(b);
                }
                panel.Children.Add(side);
                return panel;
            }
            default:
            {
                var box = new TextBox
                {
                    Text = field.Value, Width = field.BoxWidth,
                    Height = field.Kind == DetailKind.Multiline ? 52 : 20, IsReadOnly = locked,
                    VerticalContentAlignment = field.Kind == DetailKind.Multiline ? VerticalAlignment.Top : VerticalAlignment.Center,
                    TextWrapping = field.Kind == DetailKind.Multiline ? TextWrapping.Wrap : TextWrapping.NoWrap,
                    AcceptsReturn = field.Kind == DetailKind.Multiline,
                    TextAlignment = field.Kind == DetailKind.Number ? TextAlignment.Right : TextAlignment.Left,
                    Background = locked ? (Brush)FindResource("ReadOnlyBackBrush") : Brushes.White,
                    ToolTip = Tip(field),
                };
                return box;
            }
        }
    }

    private static object? Tip(DetailField field) => field.ToolTip.Length > 0 ? field.ToolTip : null;

    private void Collect()
    {
        foreach (var (field, editor) in _editors)
            field.Value = editor switch
            {
                CheckBox c => (c.IsChecked == true).ToString(),
                DatePicker d => DetailField.DateText(d.SelectedDate),
                ComboBox c => c.Text.Trim(),
                PasswordBox p => p.Password,
                TextBox t => t.Text.Trim(),
                _ => field.Value,
            };
    }

    protected override void Accept()
    {
        if (_readOnly) return;
        Collect();
        foreach (var field in _fields)
        {
            if (field.Required && field.Value.Length == 0)
            {
                MessageWindow.ShowWarning(this, Title, $"{field.Label} cannot be empty.");
                _editors[field].Focus();
                return;
            }
            if (field.Kind == DetailKind.Number && field.Value.Length > 0 && !TryParseAmount(field.Value, out _))
            {
                MessageWindow.ShowWarning(this, Title, $"{field.Label} must be a number.");
                _editors[field].Focus();
                return;
            }
        }
        if (_validate?.Invoke(this) is { } error)
        {
            if (InfoTitle is not null) MessageWindow.ShowInfo(this, InfoTitle, error);
            else MessageWindow.ShowWarning(this, Title, error);
            return;
        }
        DialogResult = true;
    }
}
