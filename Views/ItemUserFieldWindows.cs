using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Infrastructure;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Add New / Edit / View Item User Field (live original, live_parity/LIVE-G14/02_Add, 03_Edit, 04_View), at the original's
/// control positions. Field name and type are fixed after Create; a lookup value has two more online shop boxes.
/// </summary>
public sealed class ItemUserFieldWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly SetUpRecord _field;
    private readonly bool _isNew, _readOnly;
    private readonly Canvas _canvas = new() { Width = 317, Height = 373, Background = Brushes.White };
    private readonly TextBox _name, _index;
    private readonly TextBox? _rename;
    private readonly ComboBox _type;
    private readonly CheckBox _onPage, _filter, _oneUp;

    public ItemUserFieldWindow(StoreData store, SetUpRecord field, bool isNew, bool readOnly)
    {
        (_store, _field, _isNew, _readOnly) = (store, field, isNew, readOnly);
        Title = isNew ? "Add New Item User Field" : readOnly ? "View Item User Field" : "Edit Item User Field";
        FontSize = 11;
        Background = Brushes.White;

        Label("Field Name:", 31);
        _name = Box(field.Text("FieldName"), 28, enabled: isNew);
        Label("Field Type:", 62);
        _type = new ComboBox { Width = 188, Height = 21, ItemsSource = ItemUserFields.FieldTypes, SelectedItem = field.Text("FieldType"), IsEnabled = isNew };
        _type.SelectionChanged += (_, _) => ShowLookupBoxes();
        At(_type, 118, 58);
        Label("Display Index:", 93);
        _index = Box(field.Text("DisplayIndex"), 89, enabled: true);
        _index.SetResourceReference(StyleProperty, "WinNumberBox");
        _index.TextAlignment = TextAlignment.Left;
        _index.IsReadOnly = readOnly;
        AmountEntry.Attach(_index, decimals: false);
        if (!isNew)
        {
            Label("Rename Field Name:", 224);
            _rename = Box(field.Text("RenameFieldName"), 220, enabled: !readOnly);
        }

        At(new GroupBox { Header = "For Online Shop", Width = 297, Height = 80 }, 9, 248);
        _onPage = Check("Display On Page", "DisplayOnPage", 263);
        _filter = Check("Display As Filter", "UseAsFilter", 284);
        _oneUp = Check("Select For Oneup", "SelectForOneUp", 306);
        ShowLookupBoxes();

        if (!readOnly)
        {
            var ok = Green(isNew ? "Create" : "Update", 150);
            ok.Click += Accept_Click;
        }
        Green(readOnly ? "Close" : "Cancel", 231).IsCancel = true;
        Content = _canvas;
        Loaded += (_, _) => (isNew ? _name : _index).Focus();
    }

    protected override void Accept()
    {
        if (_readOnly) return;
        var name = _name.Text.Trim();
        var type = _type.SelectedItem as string ?? "";
        var rename = _rename?.Text.Trim() ?? "";
        var error = _isNew ? ItemUserFields.NameError(_store, name) ?? (type.Length == 0 ? "Select the field type." : null)
            : rename.Length > 0 ? ItemUserFields.NameError(_store, rename) : null;
        if (!int.TryParse(_index.Text, NumberStyles.None, CultureInfo.CurrentCulture, out var index) || index < 1)
            error ??= "Enter a display index of 1 or more.";
        if (error is not null)
        {
            MessageWindow.ShowInfo(this, "Information", error);
            return;
        }
        if (_isNew)
        {
            _field["FieldName"] = name;
            _field["FieldType"] = type;
        }
        else _field["RenameFieldName"] = rename;
        var lookup = type == ItemUserFields.Lookup;
        _field["DisplayIndex"] = (decimal)index;
        _field["DisplayOnPage"] = Bit(_onPage.IsChecked == true);
        _field["UseAsFilter"] = Bit(lookup && _filter.IsChecked == true);
        _field["SelectForOneUp"] = Bit(lookup && _oneUp.IsChecked == true);
        DialogResult = true;
    }

    private static decimal Bit(bool on) => on ? 1m : 0m;

    private void ShowLookupBoxes() => _filter.Visibility = _oneUp.Visibility =
        _type.SelectedItem as string == ItemUserFields.Lookup ? Visibility.Visible : Visibility.Collapsed;

    private void Label(string text, double y)
    {
        var label = new TextBlock { Text = text };
        Canvas.SetRight(label, 317 - 112);
        Canvas.SetTop(label, y);
        _canvas.Children.Add(label);
    }

    private TextBox Box(string text, double y, bool enabled)
    {
        var box = new TextBox { Width = 188, Height = 20, Text = text, IsEnabled = enabled };
        box.SetResourceReference(StyleProperty, "WinEntryBox");
        At(box, 118, y);
        return box;
    }

    private CheckBox Check(string text, string key, double y)
    {
        var check = new CheckBox { Content = text, IsChecked = _field.Number(key) != 0, IsEnabled = !_readOnly, VerticalContentAlignment = VerticalAlignment.Center };
        At(check, 118, y);
        return check;
    }

    private Button Green(string text, double x)
    {
        var button = new Button { Content = text, Width = 75, Height = 23 };
        button.SetResourceReference(StyleProperty, "GreenBevelButton");
        At(button, x, 344);
        return button;
    }

    private void At(UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        _canvas.Children.Add(element);
    }
}

/// <summary>Add Suggested Item User Fields (live_parity/LIVE-G14/08_suggested): a business type and its fields to tick.</summary>
public sealed class SuggestedItemFieldsWindow : DialogBase
{
    private readonly ListBox _list = new() { Width = 177, Height = 139, Padding = new Thickness(0) };

    public SuggestedItemFieldsWindow()
    {
        Title = "Add Suggested Item User Fields";
        FontSize = 11;
        Background = Brushes.White;
        var canvas = new Canvas { Width = 376, Height = 244, Background = Brushes.White };
        void At(UIElement element, double x, double y)
        {
            Canvas.SetLeft(element, x);
            Canvas.SetTop(element, y);
            canvas.Children.Add(element);
        }
        Button Green(string text, double x)
        {
            var button = new Button { Content = text, Width = 75, Height = 23 };
            button.SetResourceReference(StyleProperty, "GreenBevelButton");
            At(button, x, 215);
            return button;
        }

        At(new TextBlock { Text = "Select Business Type :" }, 14, 21);
        var types = new ComboBox { Width = 177, Height = 21, ItemsSource = ItemUserFields.Suggested.Select(s => s.BusinessType).ToList() };
        types.SelectionChanged += (_, _) =>
        {
            _list.ItemsSource = ItemUserFields.Suggested[types.SelectedIndex].Fields.Select(f => new CheckBox { Content = f }).ToList();
            _list.SelectedIndex = 0;
        };
        At(types, 137, 18);
        _list.SetResourceReference(BorderBrushProperty, "ListFrameBrush");
        _list.SetResourceReference(ItemsControl.ItemContainerStyleProperty, "ClassicCheckItem");
        At(_list, 137, 55);
        types.SelectedIndex = 0;
        Green("OK", 212).Click += Accept_Click;
        Green("Close", 291).IsCancel = true;
        Content = canvas;
        Loaded += (_, _) => types.Focus();
    }

    public IReadOnlyList<string> Chosen { get; private set; } = [];

    protected override void Accept()
    {
        Chosen = _list.Items.Cast<CheckBox>().Where(c => c.IsChecked == true).Select(c => (string)c.Content).ToList();
        if (Chosen.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Select at least one field.");
            return;
        }
        DialogResult = true;
    }
}
