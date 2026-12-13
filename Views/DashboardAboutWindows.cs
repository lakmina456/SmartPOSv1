using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// DashBoard (21_Dashboard_About/0228, 0229): three tiles on top (panel graphs, period, refresh) and a scrolling 2 x 2
/// of panels. Three panels show a graph (Brand Wise Stock area, Date Wise Profit Analysis pie, Brand Wise Sales bar),
/// each with view / chart type / copy / 3D tiles; the fourth lists item sales by warehouse. Every figure comes from the
/// store's own sales and stock. Resizable and can be maximised (0229).
/// </summary>
public sealed class DashboardWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly GraphDefinition?[] _graphs = new GraphDefinition?[3];
    private readonly string[] _kinds = new string[3];
    private readonly ChartControl[] _charts = [new(), new(), new()];
    private readonly TextBlock[] _titles = [new(), new(), new()];
    private readonly DataGrid _grid = new() { AutoGenerateColumns = false, IsReadOnly = true, HeadersVisibility = DataGridHeadersVisibility.Column };
    private DateTime _from = DateTime.Today.AddDays(-29), _to = DateTime.Today;

    public DashboardWindow(StoreData store)
    {
        _store = store;
        Title = "DashBoard";
        Width = 900; Height = 640;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        string[] defaults = ["BrandStock", "DateProfit", "BrandSales"];
        for (var i = 0; i < 3; i++)
        {
            _graphs[i] = store.Graphs.FirstOrDefault(g => g.IsActive && g.Source == defaults[i]);
            _kinds[i] = _graphs[i]?.ChartType ?? "Bar";
        }

        var tools = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4) };
        tools.Children.Add(FormBits.Tile("db_report", "Choose Panel Graphs", (_, _) => ChooseGraphs()));
        tools.Children.Add(FormBits.Tile("db_gear", "DashBoard Period", (_, _) => ChoosePeriod()));
        tools.Children.Add(FormBits.Tile("db_refresh", "Refresh (F5)", (_, _) => Draw()));

        var panels = new UniformGrid { Rows = 2, Columns = 2, MinHeight = 760, MinWidth = 700 };
        for (var i = 0; i < 3; i++) panels.Children.Add(ChartPanel(i));
        panels.Children.Add(GridPanel());

        var root = new DockPanel();
        DockPanel.SetDock(tools, Dock.Top);
        root.Children.Add(tools);
        root.Children.Add(new ScrollViewer { Content = panels, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = root;
        KeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.F5) { e.Handled = true; Draw(); }
            else if (e.Key == System.Windows.Input.Key.Escape) { e.Handled = true; Close(); }
        };
        Loaded += (_, _) => Draw();
    }

    private Border ChartPanel(int i)
    {
        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        tiles.Children.Add(FormBits.Tile("db_zoom", "View Graph", (_, _) => ViewLarge(i)));
        tiles.Children.Add(FormBits.Tile("sim_edit", "Change Chart Type", (_, _) => ChangeKind(i)));
        tiles.Children.Add(FormBits.Tile("db_copy", "Copy Figures", (_, _) => CopyFigures(i)));
        tiles.Children.Add(FormBits.Tile("db_layout", "Display Chart in 3D On / Off", (_, _) => { _charts[i].Show3D = !_charts[i].Show3D; _charts[i].Draw(); }));
        _titles[i].FontWeight = FontWeights.Bold;
        _titles[i].Margin = new Thickness(6, 0, 0, 0);
        _titles[i].VerticalAlignment = VerticalAlignment.Center;
        tiles.Children.Add(_titles[i]);
        var dock = new DockPanel();
        DockPanel.SetDock(tiles, Dock.Top);
        dock.Children.Add(tiles);
        dock.Children.Add(_charts[i]);
        return new Border { Child = dock, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(3) };
    }

    private Border GridPanel()
    {
        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        tiles.Children.Add(FormBits.Tile("sim_edit", "Export To Excel", (_, _) => CsvExport.Save(this, "DashBoard", "DashBoard.csv", Columns, (System.Collections.IEnumerable)(_grid.ItemsSource ?? Array.Empty<object>()))));
        tiles.Children.Add(FormBits.Tile("db_layout", "Fit Columns", (_, _) => { foreach (var c in _grid.Columns) c.Width = DataGridLength.Auto; }));
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        foreach (var c in Columns)
        {
            var binding = new Binding(c.Path);
            if (c.Format is not null) binding.StringFormat = c.Format;
            _grid.Columns.Add(new DataGridTextColumn { Header = c.Header, Binding = binding, Width = c.Width });
        }
        var dock = new DockPanel();
        DockPanel.SetDock(tiles, Dock.Top);
        dock.Children.Add(tiles);
        dock.Children.Add(_grid);
        return new Border { Child = dock, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(3) };
    }

    private static readonly IReadOnlyList<ReportColumn> Columns =
    [
        new("TOTALVALUE", "TotalAmount", 80, true, "N2"), new("WAREHOUSENAME", "Warehouse", 120), new("SALESQTY", "SalesQuantity", 60, true, "0.###"),
        new("SALESPRICE", "SalesPrice", 70, true, "N2"), new("NAME", "Name", 160), new("SMESUNIT", "Unit", 60), new("CNAME", "Category", 100), new("BARCODE", "Barcode", 100),
    ];

    private GraphParameters Parameters => new(_from, _to, "", "");

    private void Draw()
    {
        for (var i = 0; i < 3; i++)
        {
            if (_graphs[i] is not { } g) { _titles[i].Text = "(no graph)"; continue; }
            _titles[i].Text = g.Name;
            _charts[i].Show(GraphEngine.Build(_store, g, Parameters), _kinds[i]);
        }
        _grid.ItemsSource = _store.ItemSales(_from, _to).Where(r => r.SalesQuantity != 0).OrderByDescending(r => r.TotalAmount).ToList();
    }

    private void ViewLarge(int i)
    {
        if (_graphs[i] is not { } g) return;
        new GraphViewWindow(GraphEngine.Build(_store, g, Parameters), _kinds[i]) { Owner = this }.ShowDialog();
    }

    private void ChangeKind(int i)
    {
        var form = new DetailFormWindow("Change Chart Type",
            [new DetailSection(null, 0, new DetailField("kind", "Chart Type", _kinds[i], DetailKind.Combo) { Options = ["Bar", "Column", "StackedColumn", "Area", "Pie", "Funnel"] })],
            acceptText: "OK (F8)") { Owner = this };
        if (form.ShowDialog() != true) return;
        _kinds[i] = form.Text("kind");
        Draw();
    }

    private void CopyFigures(int i)
    {
        if (_graphs[i] is not { } g) return;
        var data = GraphEngine.Build(_store, g, Parameters);
        var text = new StringBuilder(string.Join(Environment.NewLine, data.Titles)).AppendLine();
        foreach (var s in data.Series)
            foreach (var (label, value) in s.Points) text.AppendLine($"{s.Name}\t{label}\t{value:0.##}");
        Clipboard.SetText(text.ToString());
        MessageWindow.ShowInfo(this, "Information", "The figures of this graph are copied. Paste them into a spreadsheet.");
    }

    private void ChooseGraphs()
    {
        var names = _store.Graphs.Where(g => g.IsActive).Select(g => g.Name).ToList();
        var form = new DetailFormWindow("Choose Panel Graphs",
        [
            new DetailSection(null, 0,
                new DetailField("g0", "Top Left", _graphs[0]?.Name ?? "", DetailKind.Combo) { Options = names, BoxWidth = 260 },
                new DetailField("g1", "Top Right", _graphs[1]?.Name ?? "", DetailKind.Combo) { Options = names, BoxWidth = 260 },
                new DetailField("g2", "Bottom Left", _graphs[2]?.Name ?? "", DetailKind.Combo) { Options = names, BoxWidth = 260 }),
        ], acceptText: "OK (F8)") { Owner = this };
        if (form.ShowDialog() != true) return;
        for (var i = 0; i < 3; i++)
        {
            _graphs[i] = _store.Graphs.FirstOrDefault(g => g.Name == form.Text($"g{i}"));
            _kinds[i] = _graphs[i]?.ChartType ?? "Bar";
        }
        Draw();
    }

    private void ChoosePeriod()
    {
        var form = new DetailFormWindow("DashBoard Period",
        [
            new DetailSection(null, 0, new DetailField("from", "From", DetailField.DateText(_from), DetailKind.Date), new DetailField("to", "To", DetailField.DateText(_to), DetailKind.Date)),
        ], validate: f => f["to"].Date < f["from"].Date ? "To cannot be before From." : null, acceptText: "OK (F8)") { Owner = this };
        if (form.ShowDialog() != true) return;
        _from = form["from"].Date ?? _from;
        _to = form["to"].Date ?? _to;
        Draw();
    }

    protected override void Accept() => Close();
}

/// <summary>
/// About Us (21_Dashboard_About/0230): the product header (logo, name, copyright, All Rights Reserved), the License
/// Agreement button, the company name, Email and Website links, Product Version, Computer Id and the copyright
/// warning. SmartPOS's own names only.
/// </summary>
public sealed class AboutWindow : DialogBase
{
    private const string Company = "SmartPOS";
    private const string Email = "support@smartpos.example";
    private const string Website = "https://www.smartpos.example";

    public AboutWindow()
    {
        Title = "About Us";
        Width = 345; Height = 230;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.NoResize;
        FontSize = 8;

        var header = new Grid { Height = 60, Background = Brushes.White };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
        var logo = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        logo.Children.Add(new Image { Source = (ImageSource)FindResource("LogoImage"), Height = 34 });
        logo.Children.Add(new TextBlock { Text = "SmartPOS v1", FontSize = 7, HorizontalAlignment = HorizontalAlignment.Center });
        header.Children.Add(logo);
        var lines = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        lines.Children.Add(new TextBlock { Text = "SmartPOS v1 for single cash register" });
        lines.Children.Add(new TextBlock { Text = $"© {DateTime.Today.Year} {Company}" });
        lines.Children.Add(new TextBlock { Text = "All Rights Reserved" });
        Grid.SetColumn(lines, 1);
        header.Children.Add(lines);
        var mark = new Image { Source = (ImageSource)FindResource("LogoImage"), Height = 40, Opacity = 0.85 };
        Grid.SetColumn(mark, 2);
        header.Children.Add(mark);

        var license = new Button { Width = 82, Height = 20, Margin = new Thickness(4, 8, 4, 0), VerticalAlignment = VerticalAlignment.Top, Background = new SolidColorBrush(Color.FromRgb(0x2E, 0x86, 0xC1)), Foreground = Brushes.White };
        var licenseContent = new StackPanel { Orientation = Orientation.Horizontal };
        licenseContent.Children.Add(new CheckBox { IsChecked = true, IsHitTestVisible = false, Margin = new Thickness(0, 0, 3, 0) });
        licenseContent.Children.Add(new TextBlock { Text = "License Agreement", Foreground = Brushes.White });
        license.Content = licenseContent;
        license.Click += (_, _) => MessageWindow.ShowInfo(this, "License Agreement",
            "SmartPOS v1 is licensed for use by the business that installed it, on the computer it was installed on. " +
            "It may not be copied, resold or passed to another business without the written permission of SmartPOS.");

        var details = new Grid { Margin = new Thickness(4, 8, 4, 4) };
        details.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
        details.ColumnDefinitions.Add(new ColumnDefinition());
        var row = 0;
        void Add(string label, UIElement value)
        {
            details.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var l = new TextBlock { Text = label, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 2, 6, 2) };
            Grid.SetRow(l, row);
            Grid.SetRow(value, row);
            Grid.SetColumn(value, 1);
            details.Children.Add(l);
            details.Children.Add(value);
            row++;
        }
        var name = new TextBlock { Text = Company, FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 8) };
        details.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetColumnSpan(name, 2);
        name.HorizontalAlignment = HorizontalAlignment.Center;
        details.Children.Add(name);
        row++;
        Add("Email :", Link(Email, "mailto:" + Email));
        Add("Website :", Link(Website, Website));
        Add("Product Version :", new TextBlock { Text = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0.0", Margin = new Thickness(0, 2, 0, 2) });
        Add("Computer Id :", new TextBlock { Text = ComputerId(), Margin = new Thickness(0, 2, 0, 2) });
        details.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var warning = new Border
        {
            BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(0, 6, 0, 0), Padding = new Thickness(3),
            Child = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 7,
                Text = "Warning: This computer program is protected by copyright law and international treaties. Unauthorized reproduction or " +
                       "distribution of this program, or any portion of it, may result in severe civil and criminal penalties, and will be prosecuted " +
                       "to the maximum extent possible under the law.",
            },
        };
        Grid.SetRow(warning, row);
        Grid.SetColumnSpan(warning, 2);
        details.Children.Add(warning);

        var body = new DockPanel { Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0)) };
        DockPanel.SetDock(license, Dock.Left);
        body.Children.Add(license);
        body.Children.Add(new Border { Child = details, Background = Brushes.White, Margin = new Thickness(4) });
        var root = new DockPanel();
        DockPanel.SetDock(header, Dock.Top);
        root.Children.Add(header);
        root.Children.Add(body);
        Content = root;
        KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape) { e.Handled = true; Close(); } };
    }

    private static TextBlock Link(string text, string target)
    {
        var link = new Hyperlink(new Run(text)) { NavigateUri = new Uri(target) };
        link.RequestNavigate += (_, e) =>
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); }
            catch (Exception) { /* no mail program or browser: nothing to open */ }
            e.Handled = true;
        };
        return new TextBlock(link) { Margin = new Thickness(0, 2, 0, 2) };
    }

    /// <summary>A short id of this computer (from its name), like the reference's 10-character code.</summary>
    public static string ComputerId()
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(Environment.MachineName.ToUpperInvariant()));
        const string letters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        return new string(hash.Take(10).Select(b => letters[b % letters.Length]).ToArray());
    }

    protected override void Accept() => Close();
}
