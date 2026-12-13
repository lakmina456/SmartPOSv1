using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Linq;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One Name / Value row of the designer's Properties grid; a changed value goes straight into the XML.</summary>
public sealed class LayoutPropertyRow(XElement owner, string name, Action changed)
{
    public string Name { get; } = name;

    public string Value
    {
        get => (string?)owner.Attribute(Name) ?? "";
        set
        {
            if (value == Value) return;
            owner.SetAttributeValue(Name, value);
            changed();
        }
    }
}

/// <summary>
/// Report Layout Designer Form (14_Reports/0105, 0106, 0107; 15_XML4_Invoice_Format_Test/0124, 0125).
/// Menu: Show Layout XML | Set Layout XML | Remove Layout. At the left the page in bands on a dark grey ground, each
/// band under a navy title bar (Page Header, ItemTemplate or "Composite Section - [BillNumber]" with its pale
/// Composite Header / Body / Footer bars, Page Footer) and a blue line at the page's right edge. At the right: Selected
/// Fields (the report's columns), Fixed Fields, Total Fields, and Properties with the Report / Page tabs (plus the
/// selected element's own tab), "Unit of Measurement:" and Save / Cancel.
/// Double-click a field to put it in the selected band; drag an element to move it, arrow keys move it by one pixel
/// (Shift: by ten), Delete removes it. Save keeps the layout on the report, so the next preview prints with it.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class ReportLayoutDesignerWindow : DialogBase
{
    private static readonly string[] FixedFields =
        ["PlainText", "Line", "Image", "Rectangle", "Table", "ConditionalGroup", "[ReportName]", "[PageNumber]", "[TotalPages]",
         "[SYSDATE]", "[SYSTIME]", "[S]", "[AmountInWords([GrandTotal])]"];

    private static readonly Brush BandBrush = new SolidColorBrush(Color.FromRgb(0x00, 0x00, 0x80));
    private static readonly Brush SubBandBrush = new SolidColorBrush(Color.FromRgb(0xC8, 0xD8, 0xF0));
    private static readonly Brush SelectBrush = new SolidColorBrush(Color.FromRgb(0xE2, 0x23, 0x1A));

    private readonly string _reportName;
    private LayoutDocument? _doc;
    private readonly StackPanel _bands = new() { Margin = new Thickness(12) };
    private readonly ListBox _totals = new();
    private readonly TabControl _tabs = new();
    private readonly DataGrid _reportProps, _pageProps, _elementProps;
    private readonly TabItem _elementTab;
    private XElement? _selected;
    private XElement? _selectedBand;
    private Point _dragStart;
    private FrameworkElement? _dragging;

    /// <summary>layoutXml empty: a new layout (Define Layout on a report that has none), roll or A4 by laser.</summary>
    public ReportLayoutDesignerWindow(string reportName, string layoutXml, IReadOnlyList<string> fields, bool laser)
    {
        _reportName = reportName;
        _doc = layoutXml.Trim().Length > 0 ? LayoutDocument.Parse(layoutXml).Copy() : LayoutDocument.Parse(Blank(laser));
        Title = "Report Layout Designer Form";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = 1024;
        Height = 700;
        WindowState = WindowState.Maximized;

        // ----- menu -----
        var menu = new Menu();
        menu.Items.Add(MenuEntry("Show Layout XML", ShowXml));
        menu.Items.Add(new Separator());
        menu.Items.Add(MenuEntry("Set Layout XML", SetXml));
        menu.Items.Add(new Separator());
        menu.Items.Add(MenuEntry("Remove Layout", RemoveLayout));

        // ----- page -----
        var scroll = new ScrollViewer
        {
            Content = _bands,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Background = new SolidColorBrush(Color.FromRgb(0x5F, 0x5F, 0x5F)),
            Focusable = true,
        };

        // ----- right panel -----
        var selectedFields = FieldList(fields, f => AddElement("TextElement", $"[{f}]"));
        var fixedFields = FieldList(FixedFields, AddFixed);
        _totals.MouseDoubleClick += (_, _) =>
        {
            if (_totals.SelectedItem is string caption) AddElement("TextElement", $"[{caption[..caption.IndexOf('(')]}]");
        };
        _reportProps = PropertyGrid();
        _pageProps = PropertyGrid();
        _elementProps = PropertyGrid();
        _tabs.Items.Add(new TabItem { Header = "Report", Content = _reportProps });
        _tabs.Items.Add(new TabItem { Header = "Page", Content = _pageProps });
        _elementTab = new TabItem { Header = "Element", Content = _elementProps, Visibility = Visibility.Collapsed };
        _tabs.Items.Add(_elementTab);

        var unit = new ComboBox { Width = 90, Height = 21, Margin = new Thickness(6, 0, 0, 0), IsEnabled = false, ToolTip = "Positions are in pixels of the page (96 per inch)" };
        unit.Items.Add("Pixel");
        unit.SelectedIndex = 0;
        var unitRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
        unitRow.Children.Add(new TextBlock { Text = "Unit of Measurement:", VerticalAlignment = VerticalAlignment.Center });
        unitRow.Children.Add(unit);

        var save = new Button { Content = "Save", MinWidth = 79 };
        save.SetResourceReference(StyleProperty, "DialogButton");
        save.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 79, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);

        var right = new Grid { Width = 300, Margin = new Thickness(6) };
        // Caption rows take their height; the lists share the rest 2 : 2 : 1 : 3, as measured on 0105.
        foreach (var stars in new[] { 0, 2, 0, 2, 0, 1, 0, 3, 0, 0 })
            right.RowDefinitions.Add(new RowDefinition { Height = stars == 0 ? GridLength.Auto : new GridLength(stars, GridUnitType.Star) });
        Place(right, Caption("Selected Fields"), 0);
        Place(right, selectedFields, 1);
        Place(right, Caption("Fixed Fields"), 2);
        Place(right, fixedFields, 3);
        Place(right, Caption("Total Fields"), 4);
        Place(right, _totals, 5);
        Place(right, Caption("Properties"), 6);
        Place(right, _tabs, 7);
        Place(right, unitRow, 8);
        Place(right, buttons, 9);

        var body = new DockPanel();
        DockPanel.SetDock(right, Dock.Right);
        body.Children.Add(right);
        body.Children.Add(scroll);
        var root = new DockPanel();
        DockPanel.SetDock(menu, Dock.Top);
        root.Children.Add(menu);
        root.Children.Add(body);
        Content = root;

        PreviewKeyDown += Designer_PreviewKeyDown;
        Loaded += (_, _) => Redraw();
    }

    /// <summary>The saved layout XML; empty when Remove Layout was used.</summary>
    public string LayoutXml { get; private set; } = "";

    protected override void Accept()
    {
        LayoutXml = _doc?.ToXml() ?? "";
        DialogResult = true;
    }

    // ================= Drawing =================

    private void Redraw()
    {
        _bands.Children.Clear();
        if (_doc is null)
        {
            _bands.Children.Add(new TextBlock { Text = "This report has no layout. Save to print it as a grid, or use Set Layout XML.", Foreground = Brushes.White, Margin = new Thickness(4) });
            _reportProps.ItemsSource = _pageProps.ItemsSource = _elementProps.ItemsSource = null;
            _totals.ItemsSource = null;
            return;
        }
        var width = _doc.PageWidth;
        if (_doc.PageHeader is { } header) AddBand(header, width, false);
        if (_doc.HasComposite)
        {
            _bands.Children.Add(Bar($"Composite Section - {_doc.UniqueField}", BandBrush, Brushes.White, width));
            foreach (var band in new[] { _doc.CompositeHeader, _doc.Item, _doc.CompositeFooter }.OfType<LayoutBand>())
                AddBand(band, width, true);
        }
        else if (_doc.Item is { } item)
        {
            AddBand(item, width, false);
        }
        if (_doc.PageFooter is { } footer) AddBand(footer, width, false);

        _reportProps.ItemsSource = Rows(_doc.Root);
        _pageProps.ItemsSource = Rows(_doc.PageSettings);
        _totals.ItemsSource = _doc.TotalFieldCaptions;
        if (_selected is not null && _selected.Parent is null) _selected = null;
        _elementTab.Visibility = _selected is null ? Visibility.Collapsed : Visibility.Visible;
        _elementProps.ItemsSource = _selected is null ? null : Rows(_selected);
        if (_selected is null && _tabs.SelectedItem == _elementTab) _tabs.SelectedIndex = 0;
    }

    private ObservableCollection<LayoutPropertyRow> Rows(XElement element) =>
        new(element.Attributes().Select(a => new LayoutPropertyRow(element, a.Name.LocalName, () => Dispatcher.BeginInvoke(Redraw))));

    private void AddBand(LayoutBand band, double width, bool sub)
    {
        var bar = sub ? Bar(band.Title, SubBandBrush, Brushes.Black, width) : Bar(band.Title, BandBrush, Brushes.White, width);
        if (ReferenceEquals(band.Container, _selectedBand)) bar.BorderBrush = SelectBrush;
        bar.MouseLeftButtonDown += (_, _) => { _selectedBand = band.Container; Redraw(); };
        _bands.Children.Add(bar);
        var canvas = new Canvas
        {
            Width = width,
            Height = Math.Max(24, band.Height + 8),
            Background = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Left,
            ClipToBounds = true,
        };
        canvas.MouseLeftButtonDown += (_, e) =>
        {
            if (e.OriginalSource != canvas) return;
            _selectedBand = band.Container;
            _selected = null;
            Redraw();
        };
        foreach (var element in band.Elements) canvas.Children.Add(Visual(element, band));
        // The blue line at the page's right edge (0105).
        var edge = new Grid { HorizontalAlignment = HorizontalAlignment.Left };
        edge.Children.Add(canvas);
        edge.Children.Add(new Rectangle { Width = 2, Fill = Brushes.RoyalBlue, HorizontalAlignment = HorizontalAlignment.Right });
        _bands.Children.Add(edge);
    }

    private static Border Bar(string text, Brush background, Brush foreground, double width) => new()
    {
        Width = width,
        Height = 18,
        Background = background,
        BorderThickness = new Thickness(1),
        BorderBrush = background,
        HorizontalAlignment = HorizontalAlignment.Left,
        Child = new TextBlock { Text = text, Foreground = foreground, FontWeight = FontWeights.Bold, Margin = new Thickness(4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center },
    };

    private FrameworkElement Visual(LayoutElement element, LayoutBand band)
    {
        var box = element.Box;
        FrameworkElement inner;
        switch (element.Kind)
        {
            case "LineElement":
                inner = new Line { X1 = 0, X2 = Math.Max(1, box.Width), Y1 = box.Height / 2, Y2 = box.Height / 2, Stroke = Brushes.Black, StrokeThickness = 1 };
                break;
            case "RectElement":
                inner = new Rectangle { Stroke = Brushes.Black, StrokeThickness = 1 };
                break;
            default:
                var font = ReportRenderer.ParseFont(element.Attr("Font") ?? _doc!.Attr("Font", "Arial, 8.25pt"));
                var align = element.Attr("Align") ?? (string?)band.Container.Attribute("Align") ?? _doc!.Attr("Align", "Center");
                inner = new TextBlock
                {
                    Text = element.Kind == "TextElement" ? element.Value : $"{element.Kind.Replace("Element", "")}: {element.Value}",
                    FontFamily = font.Family,
                    FontSize = font.Size,
                    FontWeight = font.Bold ? FontWeights.Bold : FontWeights.Normal,
                    TextAlignment = align switch { "Left" => TextAlignment.Left, "Right" => TextAlignment.Right, _ => TextAlignment.Center },
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                break;
        }
        var selected = ReferenceEquals(element.Source, _selected);
        var holder = new Border
        {
            Width = Math.Max(4, box.Width),
            Height = Math.Max(4, box.Height),
            Child = inner,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(selected ? 2 : 1),
            BorderBrush = selected ? SelectBrush : Brushes.LightGray,
            ToolTip = element.Value.Length > 0 ? element.Value : element.Kind,
            Cursor = Cursors.SizeAll,
        };
        Canvas.SetLeft(holder, box.X);
        Canvas.SetTop(holder, box.Y);
        holder.MouseLeftButtonDown += (_, e) =>
        {
            _selected = element.Source;
            _selectedBand = band.Container;
            _dragging = holder;
            _dragStart = e.GetPosition((IInputElement)holder.Parent);
            holder.CaptureMouse();
            holder.BorderBrush = SelectBrush;
            e.Handled = true;
        };
        holder.MouseMove += (_, e) =>
        {
            if (_dragging != holder || e.LeftButton != MouseButtonState.Pressed) return;
            var now = e.GetPosition((IInputElement)holder.Parent);
            Canvas.SetLeft(holder, box.X + now.X - _dragStart.X);
            Canvas.SetTop(holder, box.Y + now.Y - _dragStart.Y);
        };
        holder.MouseLeftButtonUp += (_, e) =>
        {
            if (_dragging != holder) return;
            _dragging = null;
            holder.ReleaseMouseCapture();
            var now = e.GetPosition((IInputElement)holder.Parent);
            var moved = box;
            moved.Offset(Math.Round(now.X - _dragStart.X), Math.Round(now.Y - _dragStart.Y));
            element.SetBox(moved);
            Redraw();
            _tabs.SelectedItem = _elementTab;
        };
        return holder;
    }

    // ================= Editing =================

    private void AddFixed(string name)
    {
        switch (name)
        {
            case "PlainText": AddElement("TextElement", "Text"); break;
            case "Line": AddElement("LineElement", null, 200, 6); break;
            case "Rectangle": AddElement("RectElement", null, 120, 40); break;
            case "Image": AddElement("ImageElement", "", 80, 60); break;
            case "Table":
            case "ConditionalGroup":
                MessageWindow.ShowInfo(this, Title, $"{name} elements are not built yet.");
                break;
            default: AddElement("TextElement", name); break;
        }
    }

    private void AddElement(string kind, string? value, double width = 100, double height = 16)
    {
        if (_doc is null)
        {
            MessageWindow.ShowInfo(this, Title, "This report has no layout. Use Set Layout XML to give it one.");
            return;
        }
        var band = _selectedBand ?? _doc.Item?.Container;
        if (band is null) return;
        var element = new XElement(kind);
        if (value is not null) element.SetAttributeValue("Value", value);
        element.SetAttributeValue("PositionRect", string.Create(CultureInfo.InvariantCulture, $"0,0,{width},{height}"));
        // A new element goes under the band's last one, so it is not hidden by others.
        var bottom = new LayoutBand("", band).Height;
        if (bottom > 0) element.SetAttributeValue("PositionRect", string.Create(CultureInfo.InvariantCulture, $"0,{Math.Round(bottom)},{width},{height}"));
        band.Add(element);
        _selected = element;
        _selectedBand = band;
        Redraw();
        _tabs.SelectedItem = _elementTab;
    }

    private void Designer_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_selected is null || e.OriginalSource is TextBox || _doc is null) return;
        var element = new LayoutElement(_selected);
        var step = Keyboard.Modifiers == ModifierKeys.Shift ? 10 : 1;
        var box = element.Box;
        switch (e.Key)
        {
            case Key.Delete:
                _selected.Remove();
                _selected = null;
                break;
            case Key.Left: box.Offset(-step, 0); element.SetBox(box); break;
            case Key.Right: box.Offset(step, 0); element.SetBox(box); break;
            case Key.Up: box.Offset(0, -step); element.SetBox(box); break;
            case Key.Down: box.Offset(0, step); element.SetBox(box); break;
            default: return;
        }
        e.Handled = true;
        Redraw();
    }

    private void ShowXml()
    {
        if (_doc is null)
        {
            MessageWindow.ShowInfo(this, Title, "This report has no layout.");
            return;
        }
        new LayoutXmlWindow(_doc.ToXml(), editable: false) { Owner = this }.ShowDialog();
    }

    private void SetXml()
    {
        var input = new LayoutXmlWindow(_doc?.ToXml() ?? "", editable: true) { Owner = this };
        if (input.ShowDialog() != true || input.Layout is null) return;
        _doc = input.Layout;
        _selected = null;
        _selectedBand = null;
        Redraw();
    }

    private void RemoveLayout()
    {
        if (_doc is null) return;
        if (!MessageWindow.Confirm(this, Title, $"Remove the layout of \"{_reportName}\"? The report then shows its rows in a grid.")) return;
        _doc = null;
        _selected = null;
        _selectedBand = null;
        Redraw();
    }

    // ================= Helpers =================

    private static string Blank(bool laser) => string.Create(CultureInfo.InvariantCulture, $"""
<Report LineStyle="Solid" AutoBreakLineFeeds="True" TextMode="False" RepeatHorizontalCount="1" Align="Center" FontColor="Black" NeedTotalNumberOfPages="True" Name="Report" NeedRowIndex="True" RenderEmptyReport="True" VAlign="Middle" LineThickness="1" VerticalColumns="1" LineColor="Black" Font="Arial, 8.25pt" SpaceBetweenColumns="0"  >
    <PageSettings LinesOnSinglePage="0" PrintFooterOnLastPage="True" LinesOnFirstPage="0" PageHeight="{(laser ? 1123 : 1100)}" Landscape="False" LinesOnLastPage="0" NumberOfLines="0" PageWidth="{(laser ? 794 : 306)}"  />
    <PageHeaderTemplate>
        <TextElement  Value="[ReportName]" PositionRect="0,0,{(laser ? 794 : 306)},20" Font="Arial, 9.75pt, style=Bold"  />
    </PageHeaderTemplate>
    <ItemTemplate>
    </ItemTemplate>
    <PageFooterTemplate>
    </PageFooterTemplate>
</Report>
""");

    private static MenuItem MenuEntry(string header, Action click)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) => click();
        return item;
    }

    private static TextBlock Caption(string text) =>
        new() { Text = text, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 4, 0, 2) };

    private static ListBox FieldList(IEnumerable<string> items, Action<string> pick)
    {
        var list = new ListBox { ItemsSource = items.ToList(), ToolTip = "Double-click to add to the selected band" };
        list.MouseDoubleClick += (_, _) => { if (list.SelectedItem is string s) pick(s); };
        list.KeyDown += (_, e) => { if (e.Key == Key.Enter && list.SelectedItem is string s) { pick(s); e.Handled = true; } };
        return list;
    }

    private static DataGrid PropertyGrid()
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            RowHeight = 20,
            SelectionMode = DataGridSelectionMode.Single,
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new System.Windows.Data.Binding(nameof(LayoutPropertyRow.Name)), IsReadOnly = true, Width = new DataGridLength(110) });
        grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Value",
            Binding = new System.Windows.Data.Binding(nameof(LayoutPropertyRow.Value)) { UpdateSourceTrigger = System.Windows.Data.UpdateSourceTrigger.LostFocus },
            Width = new DataGridLength(1, DataGridLengthUnitType.Star),
        });
        return grid;
    }

    private static void Place(Grid grid, UIElement element, int row)
    {
        Grid.SetRow(element, row);
        grid.Children.Add(element);
    }
}
