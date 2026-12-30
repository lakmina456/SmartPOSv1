using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartPOSv1.Views;

/// <summary>Kind of a FieldFormWindow field.</summary>
public enum FieldKind { Text, Number, Check }

/// <summary>One field of a FieldFormWindow. Value holds the text, or "True"/"False" for a check box.</summary>
public sealed class FormField(string label, string value = "", FieldKind kind = FieldKind.Text, bool required = false)
{
    public string Label { get; } = label;
    public string Value { get; set; } = value;
    public FieldKind Kind { get; } = kind;
    public bool Required { get; } = required;
    /// <summary>Shown for information only (greyed, cannot be typed in), like a customer's current points.</summary>
    public bool ReadOnly { get; init; }
    /// <summary>When set, the value is picked from this list.</summary>
    public IReadOnlyList<string>? Options { get; init; }
    public bool IsChecked => Value == bool.TrueString;
    public decimal Number => decimal.TryParse(Value, NumberStyles.Number, CultureInfo.CurrentCulture, out var n) ? n : 0;
}

/// <summary>
/// Small label / box form for the Add, Edit and View tiles of the pickers (Category, Tax, Supplier, Cash Register).
/// The reference screenshots never open these forms, so they follow the look of the other SmartPOS dialogs:
/// labels on the left, boxes on the right, OK (F8) and Cancel (Esc) at the bottom right. Read-only in View mode.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class FieldFormWindow : DialogBase
{
    private readonly IReadOnlyList<FormField> _fields;
    private readonly List<Control> _editors = [];
    private readonly Func<IReadOnlyList<FormField>, string?>? _validate;

    public FieldFormWindow(string title, IReadOnlyList<FormField> fields, bool readOnly = false,
        Func<IReadOnlyList<FormField>, string?>? validate = null, string acceptText = "OK (F8)")
    {
        Title = title;
        _fields = fields;
        _validate = validate;

        var grid = new Grid { Margin = new Thickness(12, 12, 12, 6) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
        for (var i = 0; i < fields.Count; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });
            var field = fields[i];
            var label = new TextBlock
            {
                Text = field.Kind == FieldKind.Check ? "" : field.Label + " :",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            if (field.Required && field.Kind != FieldKind.Check)
                label.Inlines.Add(new System.Windows.Documents.Run(" *") { Foreground = Brushes.Red });
            Grid.SetRow(label, i);
            grid.Children.Add(label);

            Control editor = field.Kind == FieldKind.Check
                ? new CheckBox { Content = field.Label, IsChecked = field.IsChecked, VerticalAlignment = VerticalAlignment.Center, IsEnabled = !readOnly }
                : field.Options is { } options
                ? new ComboBox { ItemsSource = options, SelectedItem = field.Value, Height = 22, IsEnabled = !readOnly }
                : new TextBox
                {
                    Text = field.Value,
                    Height = 22,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    IsReadOnly = readOnly || field.ReadOnly,
                    Focusable = !field.ReadOnly || readOnly,
                    TextAlignment = field.Kind == FieldKind.Number ? TextAlignment.Right : TextAlignment.Left,
                    Background = readOnly || field.ReadOnly ? Brushes.Gainsboro : Brushes.White,
                };
            Grid.SetRow(editor, i);
            Grid.SetColumn(editor, 1);
            grid.Children.Add(editor);
            _editors.Add(editor);
        }

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 6, 12, 12) };
        if (!readOnly)
        {
            var ok = new Button { Content = acceptText, MinWidth = 64 };
            ok.SetResourceReference(StyleProperty, "DialogButton");
            ok.Click += Accept_Click;
            buttons.Children.Add(ok);
        }
        var cancel = new Button { Content = readOnly ? "Close" : "Cancel", MinWidth = 64, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(cancel);

        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(grid);
        Content = root;

        Loaded += (_, _) =>
        {
            if (!readOnly && _editors.OfType<TextBox>().FirstOrDefault(t => !t.IsReadOnly) is { } first) { first.Focus(); first.SelectAll(); }
        };
    }

    /// <summary>The fields with the values typed in, after OK.</summary>
    public IReadOnlyList<FormField> Fields => _fields;

    protected override void Accept()
    {
        for (var i = 0; i < _fields.Count; i++)
        {
            var field = _fields[i];
            field.Value = _editors[i] switch
            {
                CheckBox box => (box.IsChecked == true).ToString(),
                TextBox box => box.Text.Trim(),
                ComboBox list => list.SelectedItem as string ?? "",
                _ => field.Value,
            };
            if (field.Required && field.Kind != FieldKind.Check && field.Value.Length == 0)
            {
                MessageWindow.ShowWarning(this, Title, $"{field.Label} cannot be empty.");
                _editors[i].Focus();
                return;
            }
            if (field.Kind == FieldKind.Number && field.Value.Length > 0 && !TryParseAmount(field.Value, out _))
            {
                MessageWindow.ShowWarning(this, Title, $"{field.Label} must be a number.");
                _editors[i].Focus();
                return;
            }
        }
        if (_validate?.Invoke(_fields) is { } error)
        {
            MessageWindow.ShowWarning(this, Title, error);
            return;
        }
        DialogResult = true;
    }
}

/// <summary>One-box prompt (Add Opening Stock and similar). Built in code, so it has no XAML file.</summary>
public sealed class TextPromptWindow : DialogBase
{
    private readonly TextBox _box;
    private readonly bool _numeric;

    public TextPromptWindow(string title, string label, string initial, bool numeric = false)
    {
        Title = title;
        _numeric = numeric;
        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 0, 0, 4) });
        _box = new TextBox
        {
            Text = initial, Width = 220, Height = 22, VerticalContentAlignment = VerticalAlignment.Center,
            TextAlignment = numeric ? TextAlignment.Right : TextAlignment.Left,
        };
        panel.Children.Add(_box);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
        var ok = new Button { Content = "OK (F8)", MinWidth = 64, IsDefault = true };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 64, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;
        Loaded += (_, _) => { _box.Focus(); _box.SelectAll(); };
    }

    public string Value => _box.Text.Trim();

    protected override void Accept()
    {
        if (_numeric && Value.Length > 0 && !TryParseAmount(Value, out _))
        {
            MessageWindow.ShowWarning(this, Title, "Enter a number.");
            _box.Focus();
            return;
        }
        DialogResult = true;
    }
}
