using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Select Item By Name (Composite Sales Return, behaviour_map 09 shot 069): find the sales invoice an item was sold on.
/// Pick the item by Barcode, Item Name or Search Code (or their "..." lists); the grid then lists the saved invoices
/// made in the last N days that contain it, and OK hands the chosen invoice back to the return.
/// Grid columns and footer copied from the live original (13/12/2026); the empty-OK message is still ours. Built in code.
/// </summary>
public sealed class SelectItemByNameWindow : DialogBase
{
    private sealed record InvoiceRow(SavedInvoice Invoice, decimal Quantity)
    {
        public string Number => Invoice.Number;
        public string InvoiceStatus => Invoice.InvoiceStatus;
        public string PaymentStatus => Invoice.PaymentStatus;
        public string DeliveryStatus => Invoice.IsDelivered ? "Delivered" : "Not Delivered";
        public decimal Total => Invoice.Total;
        public DateTime SavedAt => Invoice.SavedAt;
        public string EmployeeLogin => Invoice.CreatorName;
        public string Customer => Invoice.Customer;
    }

    private readonly StoreData _store;
    private readonly ProductCatalog _catalog;
    private readonly DialogService _dialogs;
    private readonly TextBox _barcode = Box();
    private readonly TextBox _name = Box();
    private readonly TextBox _code = Box();
    private readonly TextBox _days = new() { Text = "100", Width = 40, Height = 20, TextAlignment = TextAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly DataGrid _grid = new() { FontSize = 13, RowHeight = 24, ColumnHeaderHeight = 44 };
    private readonly TextBlock _records = new() { Text = "Total Records : 0", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private Product? _product;

    public SelectItemByNameWindow(StoreData store, ProductCatalog catalog, DialogService dialogs)
    {
        _store = store;
        _catalog = catalog;
        _dialogs = dialogs;
        Title = "Select Item By Name";
        SizeToContent = SizeToContent.Manual;
        Width = 640;
        Height = 480;

        var form = new Grid { Margin = new Thickness(12, 12, 12, 0) };
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
        for (var i = 0; i < 3; i++) form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
        AddRow(form, 0, "Barcode :", _barcode, null);
        AddRow(form, 1, "Item Name :", _name, PickFromList);
        AddRow(form, 2, "SearchCode :", _code, PickFromList);
        _barcode.KeyDown += (_, e) => Resolve(e, p => p.Barcode.Equals(_barcode.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                                      p.Code.Equals(_barcode.Text.Trim(), StringComparison.OrdinalIgnoreCase), _barcode);
        _name.KeyDown += (_, e) => Resolve(e, p => p.Name.Contains(_name.Text.Trim(), StringComparison.OrdinalIgnoreCase), _name);
        _code.KeyDown += (_, e) => Resolve(e, p => p.SearchCode.Equals(_code.Text.Trim(), StringComparison.OrdinalIgnoreCase), _code);

        var daysRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
        daysRow.Children.Add(new TextBlock { Text = "Show Sales Invoice List Made In Last :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        daysRow.Children.Add(_days);
        daysRow.Children.Add(new TextBlock { Text = "days", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) });
        _days.TextChanged += (_, _) => Refresh();
        var listLabel = new TextBlock { Text = "Sales Invoice List :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 6, 0, 2) };

        var top = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };
        top.Children.Add(form);
        top.Children.Add(new Border { Margin = new Thickness(12, 0, 12, 0), Child = daysRow });
        top.Children.Add(new Border { Margin = new Thickness(12, 0, 12, 0), Child = listLabel });

        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _grid.Columns.Add(Column("Inv Number", "Number", 140, false, null));
        _grid.Columns.Add(Column("Invoice Status", "InvoiceStatus", 110, false, null));
        _grid.Columns.Add(Column("Payment Status", "PaymentStatus", 110, false, null));
        _grid.Columns.Add(Column("Delivery Status", "DeliveryStatus", 120, false, null));
        _grid.Columns.Add(Column("Total Item Qty", "Quantity", 90, true, "0.###"));
        _grid.Columns.Add(Column("Grand Total", "Total", 100, true, "N2"));
        _grid.Columns.Add(Column("Invoice Date", "SavedAt", 130, false, "dd/MM/yyyy HH:mm"));
        _grid.Columns.Add(Column("Employee Login", "EmployeeLogin", 120, false, null));
        _grid.Columns.Add(Column("Customer Name", "Customer", 150, false, null));
        _grid.MouseDoubleClick += (_, _) => Accept();

        var ok = new Button { Content = "OK", MinWidth = 64 };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += (_, _) => Accept();
        var cancel = new Button { Content = "Cancel", MinWidth = 64, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 12, 8) };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        var footer = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Right);
        _records.Margin = new Thickness(12, 0, 0, 0);
        footer.Children.Add(buttons);
        footer.Children.Add(_records);

        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(top);
        root.Children.Add(footer);
        root.Children.Add(_grid);
        Content = root;
        Loaded += (_, _) => _barcode.Focus();
    }

    public SavedInvoice? SelectedInvoice { get; private set; }
    public Product? SelectedItem => _product;

    private static TextBox Box() => new() { Height = 22, VerticalContentAlignment = VerticalAlignment.Center };

    private static DataGridTextColumn Column(string header, string path, double width, bool number, string? format) => new()
    {
        Header = header,
        Width = width,
        Binding = new Binding(path) { StringFormat = format },
        ElementStyle = (Style)Application.Current.FindResource(number ? "NumberCell" : "TextCell"),
    };

    private static void AddRow(Grid form, int row, string label, TextBox box, Action? pick)
    {
        var text = new TextBlock { Text = label, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
        Grid.SetRow(text, row);
        Grid.SetRow(box, row);
        Grid.SetColumn(box, 1);
        box.Margin = new Thickness(0, 2, 0, 2);
        form.Children.Add(text);
        form.Children.Add(box);
        if (pick is null) return;
        var dots = new Button { Content = "...", Height = 22, Width = 24, Margin = new Thickness(4, 2, 0, 2) };
        dots.SetResourceReference(StyleProperty, "LookupButton");
        dots.Click += (_, _) => pick();
        Grid.SetRow(dots, row);
        Grid.SetColumn(dots, 2);
        form.Children.Add(dots);
    }

    /// <summary>Enter in an entry box: one match is taken, several open the Select Item list, none shows Information.</summary>
    private void Resolve(KeyEventArgs e, Func<Product, bool> match, TextBox box)
    {
        if (e.Key != Key.Enter || box.Text.Trim().Length == 0) return;
        e.Handled = true;
        var matches = _catalog.All().Where(match).ToList();
        if (matches.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", $"No item found for \"{box.Text.Trim()}\".");
            box.SelectAll();
            return;
        }
        SetProduct(matches.Count == 1 ? matches[0] : _dialogs.PickItem(matches));
    }

    private void PickFromList() => SetProduct(_dialogs.PickItem(_catalog.All()));

    private void SetProduct(Product? product)
    {
        if (product is null) return;
        _product = product;
        _barcode.Text = product.Barcode;
        _name.Text = product.Name;
        _code.Text = product.SearchCode;
        Refresh();
        _grid.Focus();
    }

    private void Refresh()
    {
        if (_product is null) return;
        var days = int.TryParse(_days.Text, out var d) && d >= 0 ? d : 0;
        var since = DateTime.Now.AddDays(-days);
        var code = _product.Code;
        var rows = _store.Invoices
            .Where(i => !i.IsCanceled && i.SavedAt >= since && i.Lines.Any(l => l.Product.Code == code))
            .OrderByDescending(i => i.SavedAt)
            .Select(i => new InvoiceRow(i, i.Lines.Where(l => l.Product.Code == code).Sum(l => l.Quantity)))
            .ToList();
        _grid.ItemsSource = rows;
        _records.Text = $"Total Records : {rows.Count}";
        _grid.SelectedIndex = rows.Count > 0 ? 0 : -1;
    }

    protected override void Accept()
    {
        if (_grid.SelectedItem is not InvoiceRow row)
        {
            MessageWindow.ShowInfo(this, "Information", "Please select an invoice.");
            return;
        }
        SelectedInvoice = row.Invoice;
        DialogResult = true;
    }
}
