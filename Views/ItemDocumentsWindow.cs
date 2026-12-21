using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// "Sales Invoices For  Item" / "Sales Returns For Item" (Daily Sales Drill Down > View Sales Invoices / View Sales Returns,
/// live original 21 Dec 2026, live_parity/D2-002): 659 x 440, search row at the top right, one auto-sized row per document
/// line of the item, Close. The invoice title has two spaces, as in the original.
/// </summary>
public sealed class ItemDocumentsWindow : DialogBase
{
    private static readonly AutoColumn[] InvoiceColumns =
    [
        new("Inv Number", "Number"), new("Advance Booking Number", "AdvanceBookingNumber"), new("Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 140),
        new("Item", "Item"), new("Quantity", "Quantity", "0.###"), new("Amount", "Amount", "N2", Number: true), new("Customer", "Customer"),
    ];

    private static readonly AutoColumn[] ReturnColumns =
    [
        new("Number", "Number"), new("Date", "Date", "dd/MM/yyyy hh:mm tt", FixedWidth: 140), new("Item", "Item"), new("Quantity", "Quantity", "0.###"),
        new("Amount", "Amount", "N2", Number: true), new("Customer", "Customer"),
    ];

    private readonly IReadOnlyList<StoreData.ItemDocumentLine> _all;
    private readonly AutoColumn[] _columns;
    private readonly DataGrid _grid;
    private readonly AutoGrid _auto;
    private readonly TextBox _search;

    public ItemDocumentsWindow(bool returns, IReadOnlyList<StoreData.ItemDocumentLine> lines)
    {
        Title = returns ? "Sales Returns For Item" : "Sales Invoices For  Item";
        Width = 659;
        Height = 440;
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        FontSize = 11;
        _all = lines;
        _columns = returns ? ReturnColumns : InvoiceColumns;

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(37) });
        root.RowDefinitions.Add(new RowDefinition());
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(37) });

        // Live original: box 396..516, Search 522 (66), ! 589 (21), -> 610 (24), all 20 high at client y 7.
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(396, 7, 0, 0) };
        _search = new TextBox { Width = 121 };
        _search.SetResourceReference(StyleProperty, "FormBox");
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Filter(); } };
        bar.Children.Add(_search);
        bar.Children.Add(Small("Search", 66, 5, (_, _) => Filter()));
        bar.Children.Add(Small("!", 21, 1, (_, _) => { _search.Text = ""; Filter(); }));
        bar.Children.Add(Small("->", 24, 0, (_, _) => NextMatch()));
        root.Children.Add(bar);

        _grid = new DataGrid { BorderThickness = new Thickness(0), HorizontalScrollBarVisibility = ScrollBarVisibility.Visible, CanUserSortColumns = true };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        var frame = new ContentControl { Content = _grid };
        frame.SetResourceReference(StyleProperty, "GridFrame");
        Grid.SetRow(frame, 1);
        root.Children.Add(frame);
        _auto = new AutoGrid(_grid);

        var close = new Button { Content = "Close", Width = 81, Height = 22, MinWidth = 0, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 12, 4, 0) };
        close.SetResourceReference(StyleProperty, "DialogButton");
        Grid.SetRow(close, 2);
        root.Children.Add(close);
        Content = root;

        Filter();
        Loaded += (_, _) => _search.Focus();
    }

    private static Button Small(string text, double width, double left, RoutedEventHandler click)
    {
        var button = new Button { Content = text, Width = width, Height = 20, Margin = new Thickness(left, 0, 0, 0) };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += click;
        return button;
    }

    private static bool Matches(StoreData.ItemDocumentLine line, string text) =>
        $"{line.Number} {line.Item} {line.Customer}".Contains(text, StringComparison.OrdinalIgnoreCase);

    private void Filter()
    {
        var text = _search.Text.Trim();
        var rows = _all.Where(l => text.Length == 0 || Matches(l, text)).ToList();
        _auto.Show(_columns, rows, fixedHeaderHeight: null);
        _grid.SelectedItem = rows.FirstOrDefault();
    }

    private void NextMatch()
    {
        var text = _search.Text.Trim();
        if (text.Length == 0 || _grid.ItemsSource is not List<StoreData.ItemDocumentLine> rows || rows.Count == 0) return;
        var start = _grid.SelectedItem is StoreData.ItemDocumentLine s ? rows.IndexOf(s) : -1;
        for (var i = 1; i <= rows.Count; i++)
        {
            var row = rows[(start + i) % rows.Count];
            if (!Matches(row, text)) continue;
            _grid.SelectedItem = row;
            _grid.ScrollIntoView(row);
            return;
        }
    }

    protected override void Accept() => Close();
}
