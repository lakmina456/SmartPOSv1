using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>One series of a chart: a name ("SalesTotal") and its points (label, value).</summary>
public sealed record ChartSeries(string Name, IReadOnlyList<(string Label, decimal Value)> Points);

/// <summary>What a graph shows: its title lines, the legend title and the series.</summary>
public sealed record ChartData(IReadOnlyList<string> Titles, string LegendTitle, IReadOnlyList<ChartSeries> Series);

/// <summary>Parameters of a graph run (Set Parameter Values, 20_SetUp_Page4/0224).</summary>
public sealed record GraphParameters(DateTime Start, DateTime End, string Location, string Register);

/// <summary>
/// Works out the figures of the six graphs of Set-Up > Graph (0221) and the Dashboard (21/0228) from the store's own
/// sales, stock and cash data.
/// </summary>
public static class GraphEngine
{
    public static ChartData Build(StoreData store, GraphDefinition graph, GraphParameters p)
    {
        var titles = new List<string> { graph.Name, $"Start Date: {p.Start:dd/MM/yyyy hh:mm tt}", $"End Date: {p.End:dd/MM/yyyy hh:mm tt}" };
        if (p.Location.Length > 0) titles.Add($"Business Location:{p.Location}");
        if (p.Register.Length > 0) titles.Add($"Cash Register:{p.Register}");
        var legend = p.Location.Length > 0 ? p.Location : store.Locations[0].ShopName;
        var invoices = store.Invoices.Where(i => !i.IsCanceled && i.SavedAt.Date >= p.Start.Date && i.SavedAt.Date <= p.End.Date
            && (p.Location.Length == 0 || LocationOf(store, i) == p.Location)).ToList();
        IReadOnlyList<ChartSeries> series = graph.Source switch
        {
            "BrandSales" =>
            [
                new("SalesTotal", invoices.SelectMany(i => i.Lines).GroupBy(l => Brand(l.Product))
                    .OrderByDescending(g => g.Key).Select(g => (g.Key, Math.Round(g.Sum(l => l.LineTotal), 2))).ToList()),
            ],
            "BrandStock" =>
            [
                new("ClosingStock", store.Catalog.All().GroupBy(Brand).OrderBy(g => g.Key)
                    .Select(g => (g.Key, g.Sum(x => StockOn(store, x, p.End)))).ToList()),
            ],
            "RegisterAmounts" => RegisterSeries(store, invoices, p),
            "CategoryStock" => store.Warehouses.Where(w => !w.IsAllRow && (p.Location.Length == 0 || w.Location.ShopName == p.Location))
                .Select(w => new ChartSeries(w.Name, store.Catalog.All().GroupBy(x => x.Category.Length > 0 ? x.Category : "(None)").OrderBy(g => g.Key)
                    .Select(g => (g.Key, g.Sum(x => WarehouseStock(store, x, w.Name)))).ToList())).ToList(),
            "DateProfit" => ProfitSeries(invoices),
            _ => [],
        };
        return new ChartData(titles, legend, series);
    }

    private static string Brand(Product p) => p.Brand.Length > 0 ? p.Brand : "(No Brand)";

    private static string LocationOf(StoreData store, SavedInvoice i) =>
        i.BusinessLocation.Length > 0 ? i.BusinessLocation
        : store.Locations.FirstOrDefault(l => l.Registers.Any(r => r.Name == i.CashRegister))?.ShopName ?? store.Locations[0].ShopName;

    private static decimal StockOn(StoreData store, Product item, DateTime asOn) =>
        Math.Max(0, store.Catalog.StockMoves.Where(m => m.ItemCode == item.Code && m.Date.Date <= asOn.Date).Sum(m => m.Quantity));

    private static decimal WarehouseStock(StoreData store, Product item, string warehouse) =>
        Math.Max(0, store.Catalog.StockMoves.Where(m => m.ItemCode == item.Code && store.Catalog.WarehouseOf(m) == warehouse).Sum(m => m.Quantity));

    private static IReadOnlyList<ChartSeries> RegisterSeries(StoreData store, List<SavedInvoice> invoices, GraphParameters p)
    {
        var chosen = invoices.Where(i => p.Register.Length == 0 || i.CashRegister == p.Register).ToList();
        decimal Mode(string mode) => chosen.Sum(i => i.Payments.Where(x => x.Mode == mode).Sum(x => x.Amount)
            + (i.Payments.Count == 0 && i.PaymentMode == mode ? i.Total : 0));
        var label = p.Location.Length > 0 ? p.Location : store.Locations[0].ShopName;
        return [new("CashAmt", [(label, Mode("Cash"))]), new("CardAmt", [(label, Mode("Card"))])];
    }

    private static IReadOnlyList<ChartSeries> ProfitSeries(List<SavedInvoice> invoices)
    {
        var sales = invoices.Sum(i => i.Lines.Sum(l => l.LineTotal));
        var cost = invoices.Sum(i => i.Lines.Sum(l => l.Quantity * l.Product.Cost));
        return [new("Hyper", [("Profit", Math.Round(sales - cost, 2)), ("Sales", Math.Round(sales, 2)), ("Cost", Math.Round(cost, 2))])];
    }
}

/// <summary>
/// A chart drawn with WPF shapes in the look of the reference charts (0226, 0228): grey gradient back, the title lines
/// centred at the top, a white legend box at the top right, value labels on the points. Kinds: Bar (horizontal),
/// Column, StackedColumn, Area, Pie and Funnel. Built in code, so it has no XAML file.
/// </summary>
public sealed class ChartControl : Canvas
{
    private static readonly Color[] Palette =
    [
        Color.FromRgb(0x41, 0x8C, 0xF0), Color.FromRgb(0xFC, 0xB4, 0x41), Color.FromRgb(0xDF, 0x3A, 0x02), Color.FromRgb(0x05, 0x64, 0x92),
        Color.FromRgb(0xBF, 0xBF, 0xBF), Color.FromRgb(0x1A, 0x3B, 0x69), Color.FromRgb(0xFF, 0xE3, 0x82), Color.FromRgb(0x12, 0x9C, 0xDD),
    ];

    private ChartData? _data;
    private string _kind = "Bar";

    public ChartControl()
    {
        Background = new LinearGradientBrush(Color.FromRgb(0x9E, 0x9E, 0x9E), Colors.White, 90);
        ClipToBounds = true;
        SizeChanged += (_, _) => Draw();
    }

    public bool Show3D { get; set; } = true;
    public bool LabelsInside { get; set; }
    public HashSet<string> HiddenSeries { get; } = [];

    public void Show(ChartData data, string kind)
    {
        _data = data;
        _kind = kind;
        Draw();
    }

    public static Color ColorOf(int index) => Palette[index % Palette.Length];

    public void Draw()
    {
        Children.Clear();
        if (_data is null || ActualWidth < 60 || ActualHeight < 60) return;
        var top = 6.0;
        foreach (var line in _data.Titles)
        {
            var t = Text(line, 9, Brushes.Black);
            t.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Place(t, (ActualWidth - t.DesiredSize.Width) / 2, top);
            top += 12;
        }
        var series = _data.Series.Where(s => !HiddenSeries.Contains(s.Name)).ToList();
        var legendWidth = DrawLegend(series);
        var area = new Rect(40, top + 10, Math.Max(40, ActualWidth - 70 - legendWidth), Math.Max(40, ActualHeight - top - 50));
        if (series.Count == 0 || series.All(s => s.Points.Count == 0))
        {
            Place(Text("No data in the chosen dates.", 12, Brushes.DimGray), area.Left + 10, area.Top + 10);
            return;
        }
        switch (_kind)
        {
            case "Pie": DrawPie(series, area); break;
            case "Funnel": DrawFunnel(series, area); break;
            case "Bar": DrawBars(series, area); break;
            case "Area": DrawArea(series, area); break;
            default: DrawColumns(series, area, stacked: _kind == "StackedColumn"); break;
        }
    }

    private double DrawLegend(List<ChartSeries> series)
    {
        var names = _kind is "Pie" or "Funnel" && series.Count == 1 ? series[0].Points.Select(p => p.Label).ToList() : series.Select(s => s.Name).ToList();
        if (_kind == "Pie" && series.Count > 1) names = series.Select(s => s.Name).ToList();
        var panel = new StackPanel { Background = Brushes.White, Margin = new Thickness(0) };
        panel.Children.Add(new TextBlock { Text = _data!.LegendTitle, FontWeight = FontWeights.Bold, FontSize = 9, Margin = new Thickness(4, 2, 4, 2), HorizontalAlignment = HorizontalAlignment.Center });
        for (var i = 0; i < names.Count; i++)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 2) };
            row.Children.Add(new Rectangle { Width = 14, Height = 7, Fill = new SolidColorBrush(ColorOf(i)), Stroke = Brushes.Gray, StrokeThickness = 0.5, Margin = new Thickness(0, 0, 4, 0) });
            row.Children.Add(new TextBlock { Text = names[i], FontSize = 9 });
            panel.Children.Add(row);
        }
        var border = new Border { Child = panel, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(0.5) };
        border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Place(border, ActualWidth - border.DesiredSize.Width - 10, 40);
        return border.DesiredSize.Width + 10;
    }

    private void DrawPie(List<ChartSeries> series, Rect area)
    {
        var slices = series.Count == 1 ? series[0].Points.ToList() : series.Select(s => (s.Name, s.Points.Sum(p => p.Value))).ToList();
        var total = slices.Sum(s => Math.Max(0, s.Item2));
        var radius = Math.Min(area.Width, area.Height) / 2.6;
        var center = new Point(area.Left + area.Width / 2, area.Top + area.Height / 2);
        var squash = Show3D ? 0.62 : 1.0;
        if (total <= 0) { Place(Text("0.00", 11, Brushes.Black), center.X, center.Y); return; }
        if (Show3D)
        {
            // The pie's side: a darker copy under it.
            var side = new Ellipse { Width = radius * 2, Height = radius * 2 * squash, Fill = new SolidColorBrush(Color.FromRgb(0x2F, 0x5F, 0xA8)) };
            Place(side, center.X - radius, center.Y - radius * squash + 14);
        }
        var angle = -90.0;
        for (var i = 0; i < slices.Count; i++)
        {
            var value = (double)Math.Max(0, slices[i].Item2);
            var sweep = value / (double)total * 360;
            if (sweep <= 0) continue;
            var color = ColorOf(i);
            var path = new System.Windows.Shapes.Path
            {
                Fill = new SolidColorBrush(color), Stroke = Brushes.White, StrokeThickness = 0.5,
                Data = Slice(center, radius, radius * squash, angle, sweep), ToolTip = $"{slices[i].Item1} : {slices[i].Item2:N2}",
            };
            Children.Add(path);
            var mid = (angle + sweep / 2) * Math.PI / 180;
            var labelAt = new Point(center.X + Math.Cos(mid) * radius * (LabelsInside ? 0.6 : 1.25), center.Y + Math.Sin(mid) * radius * squash * (LabelsInside ? 0.6 : 1.35));
            if (!LabelsInside)
                Children.Add(new Line { X1 = center.X + Math.Cos(mid) * radius * 0.9, Y1 = center.Y + Math.Sin(mid) * radius * squash * 0.9, X2 = labelAt.X, Y2 = labelAt.Y, Stroke = Brushes.Black, StrokeThickness = 0.6 });
            var label = Text(slices[i].Item2.ToString("0.##", CultureInfo.CurrentCulture), 9, Brushes.Black);
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Place(label, labelAt.X + (Math.Cos(mid) < 0 ? -label.DesiredSize.Width - 2 : 2), labelAt.Y - 6);
            angle += sweep;
        }
    }

    private static Geometry Slice(Point c, double rx, double ry, double start, double sweep)
    {
        if (sweep >= 359.99) return new EllipseGeometry(c, rx, ry);
        Point At(double a) => new(c.X + rx * Math.Cos(a * Math.PI / 180), c.Y + ry * Math.Sin(a * Math.PI / 180));
        var figure = new PathFigure { StartPoint = c, IsClosed = true };
        figure.Segments.Add(new LineSegment(At(start), true));
        figure.Segments.Add(new ArcSegment(At(start + sweep), new Size(rx, ry), 0, sweep > 180, SweepDirection.Clockwise, true));
        return new PathGeometry([figure]);
    }

    private void DrawFunnel(List<ChartSeries> series, Rect area)
    {
        var points = series[0].Points.OrderByDescending(p => p.Value).ToList();
        var max = Math.Max(1, (double)points.Max(p => p.Value));
        var h = area.Height / points.Count;
        for (var i = 0; i < points.Count; i++)
        {
            var w1 = area.Width * 0.8 * (double)Math.Max(0, points[i].Value) / max;
            var w2 = i + 1 < points.Count ? area.Width * 0.8 * (double)Math.Max(0, points[i + 1].Value) / max : w1 * 0.4;
            var cx = area.Left + area.Width / 2;
            var y = area.Top + i * h;
            var poly = new Polygon
            {
                Points = [new(cx - w1 / 2, y), new(cx + w1 / 2, y), new(cx + w2 / 2, y + h - 2), new(cx - w2 / 2, y + h - 2)],
                Fill = new SolidColorBrush(ColorOf(i)), ToolTip = $"{points[i].Label} : {points[i].Value:N2}",
            };
            Children.Add(poly);
            Place(Text($"{points[i].Label}  {points[i].Value:N2}", 9, Brushes.Black), cx + w1 / 2 + 6, y + h / 2 - 6);
        }
    }

    private (double Max, double Step) Scale(double max)
    {
        if (max <= 0) return (1, 0.2);
        var raw = max / 5;
        var mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        var step = new[] { 1, 2, 2.5, 5, 10 }.Select(f => f * mag).First(s => s >= raw);
        return (Math.Ceiling(max / step) * step, step);
    }

    private void DrawBars(List<ChartSeries> series, Rect area)
    {
        var points = series[0].Points;
        var labelWidth = 70.0;
        var plot = new Rect(area.Left + labelWidth - 30, area.Top, area.Width - labelWidth + 30, area.Height);
        var (max, step) = Scale((double)points.Max(p => p.Value));
        for (var v = 0.0; v <= max + 1e-9; v += step)
        {
            var x = plot.Left + plot.Width * v / max;
            Children.Add(new Line { X1 = x, X2 = x, Y1 = plot.Top, Y2 = plot.Bottom, Stroke = Brushes.Black, StrokeThickness = 0.4 });
            Place(Text(v.ToString("0.##"), 9, Brushes.Black), x - 10, plot.Bottom + 2);
        }
        var band = plot.Height / points.Count;
        for (var i = 0; i < points.Count; i++)
        {
            var y = plot.Top + i * band;
            var w = plot.Width * (double)Math.Max(0, points[i].Value) / max;
            var rect = new Rectangle { Width = Math.Max(1, w), Height = Math.Max(2, band * 0.6), Fill = new SolidColorBrush(Color.FromRgb(0x9E, 0xC1, 0xF2)), Stroke = new SolidColorBrush(Color.FromRgb(0x41, 0x8C, 0xF0)), ToolTip = $"{points[i].Label} : {points[i].Value:N2}" };
            Place(rect, plot.Left, y + band * 0.2);
            var name = Text(points[i].Label, 8, Brushes.Black);
            name.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Place(name, plot.Left - name.DesiredSize.Width - 3, y + band / 2 - 6);
            Place(Text(points[i].Value.ToString("0.##"), 9, Brushes.Black, bold: true), plot.Left + w + 3, y + band / 2 - 6);
        }
    }

    private void Axes(Rect plot, IReadOnlyList<string> labels, double max, double step)
    {
        for (var v = 0.0; v <= max + 1e-9; v += step)
        {
            var y = plot.Bottom - plot.Height * v / max;
            Children.Add(new Line { X1 = plot.Left, X2 = plot.Right, Y1 = y, Y2 = y, Stroke = Brushes.Black, StrokeThickness = 0.4 });
            Place(Text(v.ToString("0.##"), 9, Brushes.Black), plot.Left - 30, y - 6);
        }
        var band = plot.Width / Math.Max(1, labels.Count);
        for (var i = 0; i < labels.Count; i++)
        {
            var t = Text(labels[i], 8, Brushes.Black);
            t.LayoutTransform = new RotateTransform(-90);
            t.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Place(t, plot.Left + i * band + band / 2 - 6, plot.Bottom + 3);
        }
    }

    private void DrawColumns(List<ChartSeries> series, Rect area, bool stacked)
    {
        var labels = series.SelectMany(s => s.Points.Select(p => p.Label)).Distinct().ToList();
        var plot = new Rect(area.Left, area.Top, area.Width, area.Height - 60);
        double Value(ChartSeries s, string label) => (double)s.Points.Where(p => p.Label == label).Sum(p => p.Value);
        var top = stacked ? labels.Max(l => series.Sum(s => Math.Max(0, Value(s, l)))) : series.Max(s => s.Points.Count == 0 ? 0 : (double)s.Points.Max(p => p.Value));
        var (max, step) = Scale(top);
        Axes(plot, labels, max, step);
        var band = plot.Width / Math.Max(1, labels.Count);
        for (var i = 0; i < labels.Count; i++)
        {
            var baseY = plot.Bottom;
            for (var s = 0; s < series.Count; s++)
            {
                var v = Math.Max(0, Value(series[s], labels[i]));
                var h = plot.Height * v / max;
                var w = stacked ? band * 0.6 : band * 0.8 / series.Count;
                var x = plot.Left + i * band + (stacked ? band * 0.2 : band * 0.1 + s * w);
                var y = stacked ? baseY - h : plot.Bottom - h;
                Place(new Rectangle { Width = Math.Max(1, w), Height = Math.Max(0, h), Fill = new SolidColorBrush(ColorOf(s)), ToolTip = $"{series[s].Name} - {labels[i]} : {v:N2}" }, x, y);
                if (stacked) baseY -= h;
            }
        }
    }

    private void DrawArea(List<ChartSeries> series, Rect area)
    {
        var points = series[0].Points;
        var plot = new Rect(area.Left, area.Top, area.Width, area.Height - 60);
        var (max, step) = Scale((double)points.Max(p => p.Value));
        Axes(plot, points.Select(p => p.Label).ToList(), max, step);
        var band = plot.Width / Math.Max(1, points.Count);
        var poly = new Polygon { Fill = new SolidColorBrush(Color.FromArgb(0xC0, 0x6F, 0xA3, 0xE8)), Stroke = new SolidColorBrush(Color.FromRgb(0x41, 0x8C, 0xF0)) };
        poly.Points.Add(new Point(plot.Left + band / 2, plot.Bottom));
        for (var i = 0; i < points.Count; i++)
        {
            var x = plot.Left + i * band + band / 2;
            var y = plot.Bottom - plot.Height * (double)Math.Max(0, points[i].Value) / max;
            poly.Points.Add(new Point(x, y));
        }
        poly.Points.Add(new Point(plot.Left + (points.Count - 1) * band + band / 2, plot.Bottom));
        Children.Add(poly);
        for (var i = 0; i < points.Count; i++)
        {
            var x = plot.Left + i * band + band / 2;
            var y = plot.Bottom - plot.Height * (double)Math.Max(0, points[i].Value) / max;
            Place(Text(points[i].Value.ToString("N2"), 9, Brushes.Black, bold: true), x - 12, y - 14);
        }
    }

    private static TextBlock Text(string text, double size, Brush brush, bool bold = false) =>
        new() { Text = text, FontSize = size, Foreground = brush, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal };

    private void Place(UIElement element, double x, double y)
    {
        SetLeft(element, x);
        SetTop(element, y);
        Children.Add(element);
    }
}

/// <summary>
/// Set Parameter Values (0224): Start Date, End Date, Business Location and Cash Register (with its ... picker, 0225),
/// Preview Report / Cancel.
/// </summary>
public static class GraphParameterWindow
{
    public static GraphParameters? Ask(Window owner, StoreData store, GraphDefinition graph)
    {
        var locations = store.Locations.Select(l => l.ShopName).ToList();
        var registers = store.Locations.SelectMany(l => l.Registers).Select(r => r.Name).ToList();
        var fields = new List<DetailField>
        {
            new("start", "Start Date", DetailField.DateText(DateTime.Today), DetailKind.Date),
            new("end", "End Date", DetailField.DateText(DateTime.Today), DetailKind.Date),
            new("loc", "Business Location", locations[0], DetailKind.Combo) { Options = locations, BoxWidth = 260 },
        };
        if (graph.Source == "RegisterAmounts")
            fields.Add(new DetailField("reg", "Cash Register", registers.FirstOrDefault() ?? "", DetailKind.Combo) { Options = registers, BoxWidth = 260 });
        var form = new DetailFormWindow("Set Parameter Values", [new DetailSection(null, 0, fields.ToArray())], validate: f =>
            f["end"].Date < f["start"].Date ? "End Date cannot be before Start Date." : null, acceptText: "Preview Report") { Owner = owner };
        if (form.ShowDialog() != true) return null;
        return new GraphParameters(form["start"].Date ?? DateTime.Today, form["end"].Date ?? DateTime.Today, form.Text("loc"),
            graph.Source == "RegisterAmounts" ? form.Text("reg") : "");
    }
}

/// <summary>
/// Graph View Setting (0226): print / PDF / mail / export tiles, Display Chart in 3D, Show Labels Inside,
/// Transparency, Rotate X / Y, Back Color, Chart Color, and per series Chart type, Series Label Color, Show Series
/// Label, Hide Series; the chart on the right; Close.
/// </summary>
public sealed class GraphViewWindow : DialogBase
{
    private readonly ChartControl _chart = new();

    public GraphViewWindow(ChartData data, string kind)
    {
        Title = "Graph View Setting";
        Width = 900; Height = 560; SizeToContent = SizeToContent.Manual; ResizeMode = ResizeMode.CanResize; FontSize = 11;
        var tools = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4) };
        foreach (var (icon, tip) in new[] { ("sim_print", "Print Graph"), ("rp_pdf", "Save Graph As PDF"), ("rp_mail_pdf", "Email Graph As PDF"), ("rp_export", "Export Graph Data") })
            tools.Children.Add(FormBits.Tile(icon, tip, (_, _) => MessageWindow.ShowInfo(this, "Information", $"{tip} is not built yet.")));

        var settings = new StackPanel { Width = 230, Margin = new Thickness(4) };
        var show3D = new CheckBox { Content = "Display Chart in 3D", IsChecked = true };
        var inside = new CheckBox { Content = "Show Labels Inside", Margin = new Thickness(10, 0, 0, 0) };
        show3D.Click += (_, _) => { _chart.Show3D = show3D.IsChecked == true; _chart.Draw(); };
        inside.Click += (_, _) => { _chart.LabelsInside = inside.IsChecked == true; _chart.Draw(); };
        settings.Children.Add(FormBits.Line(show3D, inside));
        settings.Children.Add(FormBits.Line(FormBits.Label("Transparency :", 80), FormBits.Box(40, "130")));
        settings.Children.Add(FormBits.Line(FormBits.Label("Rotate X :", 80), FormBits.Box(40, "45"), FormBits.Label("  Rotate Y :"), FormBits.Box(40, "40")));
        var back = new ComboBox { Width = 100, ItemsSource = new[] { "Grey", "White", "Light Blue" }, SelectedIndex = 0 };
        back.SelectionChanged += (_, _) => _chart.Background = back.SelectedIndex switch
        {
            1 => Brushes.White,
            2 => new LinearGradientBrush(Color.FromRgb(0xC6, 0xDB, 0xF5), Colors.White, 90),
            _ => new LinearGradientBrush(Color.FromRgb(0x9E, 0x9E, 0x9E), Colors.White, 90),
        };
        settings.Children.Add(FormBits.Line(FormBits.Label("Back Color :", 80), back));
        foreach (var series in data.Series)
        {
            var box = new StackPanel();
            var kindBox = new ComboBox { Width = 120, ItemsSource = new[] { "Pie", "Bar", "Column", "StackedColumn", "Area", "Funnel" }, SelectedItem = kind };
            kindBox.SelectionChanged += (_, _) => _chart.Show(data, (string)kindBox.SelectedItem);
            var hide = new CheckBox { Content = "Hide Series" };
            var s = series.Name;
            hide.Click += (_, _) => { if (hide.IsChecked == true) _chart.HiddenSeries.Add(s); else _chart.HiddenSeries.Remove(s); _chart.Draw(); };
            box.Children.Add(FormBits.Line(FormBits.Label("Chart :", 90), kindBox));
            box.Children.Add(FormBits.Line(FormBits.Label("", 90), new CheckBox { Content = "Show Series Label", IsChecked = true }));
            box.Children.Add(FormBits.Line(FormBits.Label("", 90), hide));
            settings.Children.Add(new GroupBox { Header = series.Name, Content = box, Margin = new Thickness(0, 6, 0, 0) });
        }

        var close = FormBits.Green("Close", 79, (_, _) => { }, cancel: true);
        close.HorizontalAlignment = HorizontalAlignment.Right;
        close.Margin = new Thickness(6);
        var root = new DockPanel();
        DockPanel.SetDock(tools, Dock.Top);
        DockPanel.SetDock(close, Dock.Bottom);
        DockPanel.SetDock(settings, Dock.Left);
        root.Children.Add(tools);
        root.Children.Add(close);
        root.Children.Add(new ScrollViewer { Content = settings, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        root.Children.Add(new Border { Child = _chart, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(4) });
        Content = root;
        Loaded += (_, _) => _chart.Show(data, kind);
    }

    protected override void Accept() => Close();
}
