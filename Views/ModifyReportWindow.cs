using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Linq;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Modify Report (14_Reports/0104; 15_XML4_Invoice_Format_Test/0126): Report Name, Format with "Define Layout" and
/// Change, Search Code, Hot Key, Report Description, the Multiple Result Sets / Distinct Values / Load Report in Data
/// Pages checks; the data objects tree at the left with Primary Object, Secondary Objects and Dynamic Objects; and the
/// query lists Select Columns, Parameters, Search Conditions, Sort Order, Secondary Join, GroupBy Clause and Having
/// Clause; Update / Cancel at the bottom. Double-click a column in the tree to add it to the list that has the focus
/// (Select Columns at first); Delete removes the selected entry. F8 = Update.
/// SmartPOS runs each report from its own store query, so the query parts are kept with the report and shown here but
/// do not change the rows. Built in code, so it has no XAML file.
/// </summary>
public sealed class ModifyReportWindow : DialogBase
{
    /// <summary>The data objects of the tree, with their columns (SmartPOS's own names; the reference's database is not shown in full).</summary>
    private static readonly (string Name, string[] Columns)[] Objects =
    [
        ("SalesInvoice", ["SalesInvoiceNumber", "InvoiceDate", "CustomerName", "GrandTotal", "TaxTotal", "DiscountTotal", "PaidAmount", "PendingAmount", "PaymentMode", "CashRegister", "IsCanceled"]),
        ("SalesInvoiceItem", ["ItemCode", "ItemName", "Quantity", "Price", "MRP", "Discount", "ItemTotal", "TaxAmount", "BatchNumber", "ExpiryDate"]),
        ("Company", ["ShopName", "CompanyName", "Address1", "Address2", "City", "State", "Country", "Pin", "Phone", "Mobile", "Email", "TinNo"]),
        ("Item", ["ItemCode", "Barcode", "ItemName", "Category", "Brand", "MeasuringUnit", "SalesPrice", "PurchasePrice", "MRP", "Stock", "ReorderLevel", "TaxName"]),
        ("Customer", ["CustomerCode", "CustomerName", "Mobile", "Email", "CustomerGroup", "LoyaltyPoints"]),
        ("Supplier", ["SupplierCode", "SupplierName", "Mobile", "Email"]),
        ("GRN", ["GrnNumber", "GrnDate", "SupplierName", "GrandTotal", "PendingAmount"]),
        ("SalesReturn", ["ReturnNumber", "ReturnDate", "InvoiceNumber", "CustomerName", "ReturnAmount"]),
        ("CashRegister", ["RegisterName", "BusinessLocation", "Cash", "CardAmount", "ChequeAmount", "FoodCouponAmount"]),
        ("Tax", ["TaxName", "TaxRate", "TaxableAmount", "TaxAmount"]),
    ];

    private static readonly string[] HotKeys =
        ["", .. Enumerable.Range(1, 12).Select(i => $"Ctrl+Shift+F{i}")];

    private readonly ReportCatalog _catalog;
    private readonly ReportDefinition _report;
    private readonly StoreData _store;
    private readonly bool _isNew;
    private string _layout;
    private readonly TextBox _name, _searchCode, _description, _primary, _join, _groupBy, _having;
    private readonly ComboBox _hotKey;
    private readonly CheckBox _defineLayout, _multiple, _distinct, _dataPages;
    private readonly ListBox _secondary, _dynamic, _columns, _parameters, _conditions, _sort;
    private readonly TreeView _tree = new() { BorderThickness = new Thickness(0) };
    private ListBox _target;

    public ModifyReportWindow(StoreData store, ReportDefinition report, bool isNew)
    {
        _store = store;
        _catalog = store.Reports;
        _report = report;
        _isNew = isNew;
        _layout = report.LayoutXml;
        Title = isNew ? "New Report" : "Modify Report";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResizeWithGrip;
        Width = 595;
        Height = 545;
        MinWidth = 520;
        MinHeight = 460;

        // ----- header -----
        _name = Box(report.Name);
        _searchCode = Box(report.SearchCode, 120);
        _description = Box(report.Description);
        _description.Height = 40;
        _description.AcceptsReturn = true;
        _description.TextWrapping = TextWrapping.Wrap;
        _description.VerticalContentAlignment = VerticalAlignment.Top;
        _hotKey = new ComboBox { Width = 130, Height = 20, ItemsSource = HotKeys, SelectedItem = HotKeys.Contains(report.HotKey) ? report.HotKey : "" };
        _defineLayout = new CheckBox { Content = "Define Layout", IsChecked = report.HasLayout, VerticalAlignment = VerticalAlignment.Center };
        _defineLayout.Click += (_, _) => { if (_defineLayout.IsChecked == true && _layout.Trim().Length == 0) EditLayout(); };
        _multiple = new CheckBox { Content = "Multiple Result Sets", IsChecked = report.MultipleResultSets, Margin = new Thickness(0, 0, 12, 0) };
        _distinct = new CheckBox { Content = "Distinct Values", IsChecked = report.DistinctValues, Margin = new Thickness(0, 0, 12, 0) };
        _dataPages = new CheckBox { Content = "Load Report in Data Pages", IsChecked = report.LoadInDataPages };

        var head = new Grid { Margin = new Thickness(0, 0, 0, 4) };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(118) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < 5; i++) head.RowDefinitions.Add(new RowDefinition { Height = new GridLength(i == 4 ? 44 : 25) });
        AddRow(head, 0, "Report Name :", _name);
        var format = new StackPanel { Orientation = Orientation.Horizontal };
        format.Children.Add(_defineLayout);
        format.Children.Add(SmallButton("Change", (_, _) => EditLayout(), 60));
        format.Children.Add(SmallButton("Define Layout", (_, _) => EditLayout(), 86));
        format.Children.Add(SmallButton("Add Image", (_, _) => AddImage(), 70));
        AddRow(head, 1, "Format :", format);
        var codes = new StackPanel { Orientation = Orientation.Horizontal };
        codes.Children.Add(_searchCode);
        codes.Children.Add(new TextBlock { Text = "Hot Key :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 6, 0) });
        codes.Children.Add(_hotKey);
        AddRow(head, 2, "Search Code :", codes);
        var checks = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        checks.Children.Add(_multiple);
        checks.Children.Add(_distinct);
        checks.Children.Add(_dataPages);
        AddRow(head, 3, "", checks);
        AddRow(head, 4, "Report Description :", _description);

        // ----- objects -----
        _tree.SetResourceReference(StyleProperty, "WinTree");
        _tree.Resources["TreeIcon"] = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/Assets/Toolbar/tree_object.png"));
        foreach (var (name, columns) in Objects)
        {
            var node = new TreeViewItem { Header = name, Tag = name };
            foreach (var column in columns) node.Items.Add(new TreeViewItem { Header = column, Tag = $"{name}.{column}" });
            _tree.Items.Add(node);
        }
        _tree.MouseDoubleClick += (_, _) => AddFromTree();
        _tree.KeyDown += (_, e) => { if (e.Key == Key.Enter) { AddFromTree(); e.Handled = true; } };

        _primary = Box(report.PrimaryObject);
        _primary.IsReadOnly = true;
        _primary.ToolTip = "Double-click an object in the tree while this box has the focus to make it the primary object";
        _primary.GotFocus += (_, _) => _primaryFocus = true;
        _secondary = List(report.SecondaryObjects);
        _dynamic = List(report.DynamicObjects);
        _columns = List(report.SelectColumns);
        _parameters = List(report.Parameters.Select(p => $"{p.Name} = {p.Field}"));
        _conditions = List(report.SearchConditions);
        _conditions.Items.Insert(0, "⊞ Search Condition (AND)");
        _sort = List(report.SortOrder);
        _join = Box(report.SecondaryJoin);
        _groupBy = Box(report.GroupBy);
        _having = Box(report.Having);
        _target = _columns;

        var objects = new StackPanel();
        objects.Children.Add(Label("Primary Object"));
        objects.Children.Add(_primary);
        objects.Children.Add(Label("Secondary Objects"));
        objects.Children.Add(Sized(_secondary, 44));
        objects.Children.Add(Label("Dynamic Objects"));
        objects.Children.Add(Sized(_dynamic, 32));

        var query = new Grid();
        query.ColumnDefinitions.Add(new ColumnDefinition());
        query.ColumnDefinitions.Add(new ColumnDefinition());
        for (var i = 0; i < 4; i++) query.RowDefinitions.Add(new RowDefinition { Height = i < 3 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        Cell(query, 0, 0, "Select Columns", _columns);
        Cell(query, 0, 1, "Parameters", _parameters);
        Cell(query, 1, 0, "Search Conditions", _conditions);
        Cell(query, 1, 1, "Sort Order", _sort);
        var clauses = new StackPanel();
        clauses.Children.Add(Label("Secondary Join"));
        clauses.Children.Add(_join);
        clauses.Children.Add(Label("GroupBy Clause"));
        clauses.Children.Add(_groupBy);
        clauses.Children.Add(Label("Having Clause"));
        clauses.Children.Add(_having);
        Grid.SetRow(clauses, 2);
        Grid.SetColumnSpan(clauses, 2);
        query.Children.Add(clauses);

        var middle = new Grid { Margin = new Thickness(0, 4, 0, 0) };
        middle.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        middle.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        middle.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var tree = new Border { BorderThickness = new Thickness(1), Child = _tree, Margin = new Thickness(0, 0, 4, 0) };
        tree.SetResourceReference(Border.BorderBrushProperty, "PanelBorderBrush");
        middle.Children.Add(tree);
        Grid.SetColumn(objects, 1);
        objects.Margin = new Thickness(0, 0, 4, 0);
        middle.Children.Add(objects);
        Grid.SetColumn(query, 2);
        middle.Children.Add(query);

        // ----- buttons -----
        var update = new Button { Content = "Update", MinWidth = 79 };
        update.SetResourceReference(StyleProperty, "DialogButton");
        update.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 79, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 0) };
        buttons.Children.Add(update);
        buttons.Children.Add(cancel);

        var root = new DockPanel { Margin = new Thickness(8) };
        DockPanel.SetDock(head, Dock.Top);
        root.Children.Add(head);
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(middle);
        Content = root;
        Loaded += (_, _) => { _name.Focus(); _name.SelectAll(); };
    }

    private bool _primaryFocus;

    protected override void Accept()
    {
        if (_defineLayout.IsChecked != true && _report.HasLayout &&
            !MessageWindow.Confirm(this, Title, "\"Define Layout\" is not ticked, so the report's layout will be removed. Go on?"))
            return;
        var check = new ReportDefinition { Name = _name.Text.Trim(), HotKey = _hotKey.SelectedItem as string ?? "" };
        if (_catalog.Validate(check, _isNew ? null : _report) is { } error)
        {
            MessageWindow.ShowWarning(this, Title, error);
            _name.Focus();
            return;
        }
        _report.Name = check.Name;
        _report.HotKey = check.HotKey;
        _report.SearchCode = _searchCode.Text.Trim();
        _report.Description = _description.Text.Trim();
        _report.MultipleResultSets = _multiple.IsChecked == true;
        _report.DistinctValues = _distinct.IsChecked == true;
        _report.LoadInDataPages = _dataPages.IsChecked == true;
        _report.PrimaryObject = _primary.Text.Trim();
        _report.SecondaryJoin = _join.Text.Trim();
        _report.GroupBy = _groupBy.Text.Trim();
        _report.Having = _having.Text.Trim();
        Replace(_report.SecondaryObjects, _secondary);
        Replace(_report.DynamicObjects, _dynamic);
        Replace(_report.SelectColumns, _columns);
        Replace(_report.SearchConditions, _conditions, skip: 1);
        Replace(_report.SortOrder, _sort);
        _report.Parameters.Clear();
        foreach (var text in _parameters.Items.OfType<string>())
        {
            var parts = text.Split(" = ", 2);
            _report.Parameters.Add(new ReportParameter(parts[0].Trim(), parts.Length > 1 ? parts[1].Trim() : ""));
        }
        _report.LayoutXml = _defineLayout.IsChecked == true ? _layout : "";
        if (_report.Kind == ReportKind.Table && _report.HasLayout && _report.Source == "invoice") _report.Kind = ReportKind.Layout;
        DialogResult = true;
    }

    private void EditLayout()
    {
        var fields = ReportQueries.ColumnsOf(_store, _report);
        ReportLayoutDesignerWindow designer;
        try
        {
            designer = new ReportLayoutDesignerWindow(_name.Text.Trim(), _layout, fields, _report.IsLaser) { Owner = this };
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(this, Title, $"The report's layout could not be opened. {ex.Message}");
            return;
        }
        if (designer.ShowDialog() == true) _layout = designer.LayoutXml;
        _defineLayout.IsChecked = _layout.Trim().Length > 0;
    }

    /// <summary>Add Image (0126): a picture placed at the top of the layout, such as the shop's logo.</summary>
    private void AddImage()
    {
        if (_layout.Trim().Length == 0)
        {
            MessageWindow.ShowInfo(this, Title, "Define the layout first, then add the image.");
            return;
        }
        var dialog = new OpenFileDialog { Title = "Add Image", Filter = "Pictures (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var layout = LayoutDocument.Parse(_layout);
            var band = layout.PageHeader?.Container ?? layout.CompositeHeader?.Container ?? layout.Item?.Container;
            if (band is null) return;
            var width = Math.Min(120, layout.PageWidth);
            band.AddFirst(new XElement("ImageElement",
                new XAttribute("Source", dialog.FileName),
                new XAttribute("PositionRect", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{Math.Round((layout.PageWidth - width) / 2)},0,{width},60"))));
            _layout = layout.ToXml();
            MessageWindow.ShowInfo(this, Title, "The image was added at the top of the layout. Use Change to move it.");
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
    }

    private void AddFromTree()
    {
        if (_tree.SelectedItem is not TreeViewItem { Tag: string tag }) return;
        var isObject = !tag.Contains('.');
        if (_primaryFocus && isObject)
        {
            _primary.Text = tag;
            _primaryFocus = false;
            return;
        }
        if (isObject)
        {
            var list = _target == _dynamic ? _dynamic : _secondary;
            if (!list.Items.Contains(tag) && tag != _primary.Text) list.Items.Add(tag);
            return;
        }
        if (_target == _parameters) _parameters.Items.Add($"{tag[(tag.IndexOf('.') + 1)..]} = {tag}");
        else if (_target == _conditions) _conditions.Items.Add($"{tag} = ");
        else if (!_target.Items.Contains(tag)) _target.Items.Add(tag);
    }

    // ================= Helpers =================

    private ListBox List(IEnumerable<string> items)
    {
        var list = new ListBox { BorderThickness = new Thickness(1) };
        list.SetResourceReference(BorderBrushProperty, "PanelBorderBrush");
        foreach (var item in items) list.Items.Add(item);
        list.GotFocus += (_, _) => { _target = list; _primaryFocus = false; };
        list.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Delete || list.SelectedItem is not string item) return;
            if (list == _conditions && list.SelectedIndex == 0) return;
            list.Items.Remove(item);
            e.Handled = true;
        };
        return list;
    }

    private static void Replace(List<string> target, ListBox source, int skip = 0)
    {
        target.Clear();
        target.AddRange(source.Items.OfType<string>().Skip(skip));
    }

    private static TextBox Box(string text, double width = double.NaN)
    {
        var box = new TextBox { Text = text, Width = width, VerticalContentAlignment = VerticalAlignment.Center };
        box.SetResourceReference(StyleProperty, "FormBox");
        return box;
    }

    private static TextBlock Label(string text) => new() { Text = text, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 4, 0, 1) };

    private static FrameworkElement Sized(FrameworkElement element, double height)
    {
        element.Height = height;
        return element;
    }

    private static void Cell(Grid grid, int row, int column, string caption, ListBox list)
    {
        var panel = new DockPanel { Margin = new Thickness(column == 0 ? 0 : 4, 0, 0, 0) };
        var label = Label(caption);
        DockPanel.SetDock(label, Dock.Top);
        panel.Children.Add(label);
        panel.Children.Add(list);
        Grid.SetRow(panel, row);
        Grid.SetColumn(panel, column);
        grid.Children.Add(panel);
    }

    private static void AddRow(Grid grid, int row, string caption, UIElement content)
    {
        var label = new TextBlock { Text = caption, VerticalAlignment = row == 4 ? VerticalAlignment.Top : VerticalAlignment.Center, Margin = new Thickness(0, row == 4 ? 3 : 0, 4, 0) };
        Grid.SetRow(label, row);
        grid.Children.Add(label);
        if (content is FrameworkElement fe) fe.Margin = new Thickness(0, 2, 0, 2);
        Grid.SetRow(content, row);
        Grid.SetColumn(content, 1);
        grid.Children.Add(content);
    }

    private static Button SmallButton(string text, RoutedEventHandler click, double width)
    {
        var button = new Button { Content = text, Width = width, Margin = new Thickness(6, 0, 0, 0) };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += click;
        return button;
    }
}
