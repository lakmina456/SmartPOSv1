using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Item Unique name Template (live original, live_parity/D2-016/original_template.png, 568 x 562; tutorial D675), opened by
/// the Item Name Template button of the item form and the tile of Manage Item User Field. The template box, a list of fields (double click adds one at the caret),
/// the example block, and Apply to all Items / Apply / Close. Apply saves the template, which the item form then uses
/// for the Item Unique Name. Apply to all Items saves it, asks, and renames every item in Change Item Name With Template.
/// Positions are the capture's, less the 3 x 26 window frame.
/// </summary>
public sealed class ItemNameTemplateWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly ProductCatalog _catalog;
    private readonly TextBox _template;
    private readonly Canvas _canvas = new() { Width = 562, Height = 533 };

    public ItemNameTemplateWindow(StoreData store, ProductCatalog catalog)
    {
        _store = store;
        _catalog = catalog;
        Title = "Item Unique name Template";
        SetResourceReference(FontFamilyProperty, "UiFont");
        FontSize = 11;

        Text("Specify the Item Unique name Template below:", 15, 44);
        _template = new TextBox { Width = 539, Height = 22, FontSize = 13, Text = ItemNameTemplate.Current(store), VerticalContentAlignment = VerticalAlignment.Center };
        _template.SetResourceReference(StyleProperty, "WinEntryBox");
        Put(_template, 16, 69);
        Text("DOUBLE CLICK the field name from the below list box to add into the template", 15, 98);

        var fields = new ListBox { Width = 287, Height = 108, ItemsSource = ItemNameTemplate.Fields(store), Padding = new Thickness(0) };
        fields.SetResourceReference(BorderBrushProperty, "ListFrameBrush");
        fields.SetResourceReference(ItemsControl.ItemContainerStyleProperty, "ClassicListItem");
        fields.MouseDoubleClick += (_, _) => AddField(fields.SelectedItem as string);
        fields.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            AddField(fields.SelectedItem as string);
            e.Handled = true;
        };
        Put(fields, 15, 121);

        // Example block (fixed text, as in the original).
        Text("Example:", 17, 232, bold: true);
        Text("If your item Name is", 17, 252, bold: true);
        Text("\"Cotton Shirt\"", 136, 252, brush: "TemplateSampleBrush", size: 12);
        Text("and  you have defined the following Custom Fields:", 17, 269, bold: true);
        Text("Color =  \"Red\"\nSize =  \"XXL\"\nType = \"Designer Shirts\"\nCode = \"144567\"", 17, 288, brush: "TemplateSampleBrush", size: 12);
        Text("Below are the Sample Templates and unique Item Names :", 12, 357, bold: true);
        Sample(1, 380, "[Name] - [Color] - [Size] - [Type] - [Code]", "Cotton Shirt - Red - XXL - Designer Shirts - 144567");
        Sample(2, 430, "[Name] ([Type]) ([Code]) (C- [Color])_[Size]", "Cotton Shirt (Designed Shirts) (144567) (C- Red)_XXL");
        Sample(3, 479, "[Name]-[Size]_[Type], Color: [Color] ([Code])", "Cotton Shirt-XXL_Designer Shirts, Color: Red(144567)");

        Button("Apply to all Items", 15, 109, (_, _) => ApplyToAll());
        Button("Apply", 401, 75, Accept_Click);
        var close = Button("Close", 480, 75, (_, _) => Close());
        close.IsCancel = true;

        Background = Brushes.White;
        Content = _canvas;
        Loaded += (_, _) =>
        {
            _template.Focus();
            _template.SelectAll();
        };
    }

    /// <summary>True after Apply to all Items renamed at least one item, so the item lists reload.</summary>
    public bool Renamed { get; private set; }

    protected override void Accept()
    {
        if (!HasTemplate()) return;
        Save();
        DialogResult = true;
    }

    private bool HasTemplate()
    {
        if (!Access.Allows(this, _store, "Item - Edit")) return false;
        if (_template.Text.Trim().Length > 0) return true;
        MessageWindow.ShowWarning(this, "Error", "Please specify the Item Unique name Template.");
        _template.Focus();
        return false;
    }

    private void Save()
    {
        _store.Settings.Set(ItemNameTemplate.SettingKey, _template.Text.Trim());
        _store.PersistSettings();
    }

    private void ApplyToAll()
    {
        if (!HasTemplate()) return;
        if (!MessageWindow.Confirm(this, "Confirm", "This will change all the existing item's unique name. Are you sure, you want to continue ?"))
            return;
        Save();
        var update = new ChangeItemNameWindow(_catalog, ItemNameTemplate.Current(_store)) { Owner = this };
        update.ShowDialog();
        Renamed |= update.Updated > 0;
        DialogResult = true;
    }

    private void AddField(string? field)
    {
        if (field is null) return;
        // As in the original: the field goes in front of a selection, it does not replace it.
        var caret = _template.SelectionStart;
        _template.Text = _template.Text.Insert(caret, field);
        _template.CaretIndex = caret + field.Length;
        _template.Focus();
    }

    private void Sample(int n, double y, string template, string result)
    {
        Text($"Template {n} :", 24, y + 2);
        Text(template, 89, y, brush: "TemplateFieldBrush", size: 13, bold: true);
        Text($"Item Name {n} :", 17, n == 1 ? y + 23 : y + 21);
        Text(result, 89, n == 3 ? y + 19 : y + 20, brush: "TemplateResultBrush", size: 13, bold: true);
    }

    private void Text(string text, double x, double y, string? brush = null, double size = 11, bool bold = false)
    {
        var block = new TextBlock { Text = text, FontSize = size, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal };
        if (brush is not null) block.SetResourceReference(TextBlock.ForegroundProperty, brush);
        if (size > 11) block.SetResourceReference(TextBlock.FontFamilyProperty, "GridFont");
        // A WinForms label starts its text 3 px inside its own left edge.
        Put(block, x + 3, y);
    }

    private Button Button(string text, double x, double width, RoutedEventHandler click)
    {
        var b = new Button { Content = text, Width = width, Height = 23 };
        b.SetResourceReference(StyleProperty, "GreenBevelButton");
        b.Click += click;
        Put(b, x, 530);
        return b;
    }

    private void Put(UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x - 3);
        Canvas.SetTop(element, y - 26);
        _canvas.Children.Add(element);
    }
}

/// <summary>
/// Change Item Name With Template (tutorial D675 p3): "Itemname Template :" with the template, Start Update, the
/// success log on the left (green) and errors on the right (red), and the counts at the bottom. Start Update renames
/// every item through ItemNameTemplate.Rename, which saves each one; an item whose new name is empty or already used
/// keeps its name and is listed on the right.
/// </summary>
public sealed class ChangeItemNameWindow : DialogBase
{
    private readonly ProductCatalog _catalog;
    private readonly string _template;
    private readonly TextBox _log, _errors;
    private readonly TextBlock _counts;
    private readonly Button _start;

    public ChangeItemNameWindow(ProductCatalog catalog, string template)
    {
        _catalog = catalog;
        _template = template;
        Title = "Change Item Name With Template";
        SizeToContent = SizeToContent.Manual;
        Width = 820;
        Height = 520;
        MinWidth = 600;
        MinHeight = 360;
        ResizeMode = ResizeMode.CanResizeWithGrip;
        SetResourceReference(FontFamilyProperty, "UiFont");
        FontSize = 13;

        var root = new Grid { Margin = new Thickness(10) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var top = new DockPanel { Margin = new Thickness(0, 0, 0, 8), LastChildFill = false };
        top.Children.Add(new TextBlock { Text = "Itemname Template :   " + template, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });
        _start = new Button { Content = "Start Update", Width = 108, Height = 30, FontWeight = FontWeights.Bold, Margin = new Thickness(20, 0, 0, 0) };
        _start.SetResourceReference(StyleProperty, "PlainButton");
        _start.Click += Accept_Click;
        top.Children.Add(_start);
        root.Children.Add(top);

        var panes = new Grid();
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _log = Pane("TemplateResultBrush");
        _errors = Pane(null);
        _errors.Foreground = Brushes.Red;
        _errors.Margin = new Thickness(4, 0, 0, 0);
        Grid.SetColumn(_errors, 1);
        panes.Children.Add(_log);
        panes.Children.Add(_errors);
        Grid.SetRow(panes, 1);
        root.Children.Add(panes);

        _counts = new TextBlock { Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
        Grid.SetRow(_counts, 2);
        root.Children.Add(_counts);

        Content = root;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { Close(); e.Handled = true; }
        };
        Loaded += (_, _) => _start.Focus();
    }

    /// <summary>Items whose unique name was saved (changed or already right).</summary>
    public int Updated { get; private set; }

    protected override void Accept()
    {
        if (!_start.IsEnabled) return;
        _start.IsEnabled = false;
        var items = _catalog.AllForManager();
        int done = 0, failed = 0;
        foreach (var item in items)
        {
            done++;
            var (saved, error) = ItemNameTemplate.Rename(_catalog, item, _template);
            if (error is null)
            {
                Updated++;
                _log.AppendText($"Successfully updated. Old Item name: \"{item.Name}\". Barcode : \"{item.Barcode}\". New Itemname: \"{saved.Name}\".{Environment.NewLine}");
            }
            else
            {
                failed++;
                _errors.AppendText($"Item name not updated. Item name: \"{item.Name}\". Barcode : \"{item.Barcode}\". {error}{Environment.NewLine}");
            }
        }
        _counts.Text = $"\"{done}\"  Completed out of  \"{items.Count}\".  \"{Updated}\"  Successful.  \"{failed}\"  Failed.";
        if (failed == 0) MessageWindow.ShowInfo(this, "Information", "All Item names are updated successfully.");
        else MessageWindow.ShowWarning(this, "Error", $"{failed} item name(s) could not be updated. The reasons are on the right.");
    }

    internal static TextBox Pane(string? brush)
    {
        var box = new TextBox
        {
            IsReadOnly = true, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontSize = 12,
        };
        box.SetResourceReference(BackgroundProperty, "ReadOnlyBackBrush");
        box.SetResourceReference(BorderBrushProperty, "InputBorderBrush");
        if (brush is not null) box.SetResourceReference(ForegroundProperty, brush);
        return box;
    }
}
