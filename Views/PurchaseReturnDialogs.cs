using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Select GRN (live original, purchase-return/03_grn_picker.png): saved GRNs, newest first.</summary>
public sealed class GrnPickerWindow : ManagerHostWindow
{
    private readonly GrnPickerView _view;

    public GrnPickerWindow(StoreData store, IReadOnlyList<Grn> grns) : this(new GrnPickerView(store, grns)) { }

    private GrnPickerWindow(GrnPickerView view) : base(view, "Select GRN", 879, 687, isPicker: true)
    {
        _view = view;
        Buttons.Margin = new Thickness(0, 14, 25, 8);
        foreach (Button button in Buttons.Children)
        {
            button.SetResourceReference(StyleProperty, "WhiteButton");
            button.MinWidth = 73;
            button.Height = 21;
            button.Margin = new Thickness(8, 0, 0, 0);
        }
    }

    public Grn? Selected => _view.SelectedGrn;

    private sealed class GrnPickerView : RecordManagerView
    {
        private readonly IReadOnlyList<Grn> _grns;

        public GrnPickerView(StoreData store, IReadOnlyList<Grn> grns) : base(store, isPicker: true, lines: 4, lineHeight: 25)
        {
            _grns = grns;
            ((FrameworkElement)ToolRow.Parent).Visibility = Visibility.Collapsed;
            FilterArea.MinHeight = 32;
            Grid.ColumnHeaderHeight = 58;
            AddColumn("GRNNumber", "Number", 161);
            AddColumn("Date", "Date", 140, format: "dd/MM/yyyy hh:mm tt").SortDirection = ListSortDirection.Descending;
            AddColumn("GRN Age", "Age", 102);
            AddColumn("Item Received Date", "ReceivedOn", 140, format: "dd/MM/yyyy hh:mm tt");
            AddColumn("Is Payment By Cash", "IsPaymentByCashText", 151);
            AddColumn("Status", "StatusText", 89);
            AddColumn("Warehouse Name", "Warehouse", 119);
            AddColumn("Supplier Name", "SupplierName", 120);
            AddColumn("Payment Status", "PaymentStatus", 157);
            AddColumn("Grand Total", "GrandTotal", 152, CellKind.Number, "N2");
            AddColumn("Total Tax Amount", "TotalTax", 174, CellKind.Number, "N2");
            AddColumn("Supplier Invoice Number", "SupplierInvoiceNumber", 170);
            AddColumn("Supplier Invoice Date", "SupplierInvoiceDate", 140, format: "dd/MM/yyyy");
            AddColumn("Created By", "ReceivingEmployee", 150);
            Reload();
        }

        public Grn? SelectedGrn => Selected as Grn;
        protected override string Title => "Select GRN";
        protected override IEnumerable<object> LoadRows() => _grns;
        protected override string SearchTextOf(object row) =>
            row is Grn g ? $"{g.Number} {g.SupplierName} {g.SupplierInvoiceNumber} {g.Warehouse}" : "";
    }
}

/// <summary>Change Item Quantity (F2) of a purchase return (purchase-return/05_change_quantity.png).</summary>
public sealed class PurchaseReturnQuantityWindow : DialogBase
{
    private readonly TextBox _quantity;
    private readonly Func<string, bool> _accept;

    /// <param name="accept">Takes the typed quantity, or shows why not and returns false.</param>
    public PurchaseReturnQuantityWindow(PurchaseReturnLine line, Func<string, bool> accept)
    {
        _accept = accept;
        Title = "Change Item Quantity";
        FontSize = 11;
        var canvas = new Canvas { Width = 248, Height = 122, Background = Brushes.White };
        void Put(FrameworkElement element, double left, double top)
        {
            Canvas.SetLeft(element, left);
            Canvas.SetTop(element, top);
            canvas.Children.Add(element);
        }
        void Row(string label, string text, double top)
        {
            Put(new TextBlock { Text = label, Width = 58, TextAlignment = TextAlignment.Right }, 1, top);
            if (text.Length > 0) Put(new TextBlock { Text = text }, 64, top);
        }
        Row("Code :", line.Item.Product.Code, 12);
        Row("Name :", line.Item.ItemName, 37);
        Row("Quantity :", "", 62);
        _quantity = new TextBox { Text = line.Item.Quantity.ToString("0.###"), Width = 105, Height = 20, TextAlignment = TextAlignment.Right };
        _quantity.SetResourceReference(StyleProperty, "WinEntryBox");
        Put(_quantity, 62, 59);
        Put(new TextBlock { Text = line.Item.MeasuringUnit }, 171, 62);
        var change = new Button { Content = "Change (F8)", Width = 76, Height = 24, IsDefault = true };
        change.SetResourceReference(StyleProperty, "GreenBevelButton");
        change.Click += Accept_Click;
        Put(change, 90, 90);
        var cancel = new Button { Content = "Cancel", Width = 76, Height = 24, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "GreenBevelButton");
        Put(cancel, 171, 90);
        Content = canvas;
        Loaded += (_, _) => { _quantity.Focus(); _quantity.SelectAll(); };
    }

    protected override void Accept()
    {
        if (_accept(_quantity.Text)) DialogResult = true;
        else _quantity.SelectAll();
    }
}

/// <summary>
/// Adjust Pending GRN (tutorial D374, p. 8): the supplier's pending GRNs, oldest due first. The returnable amount clears
/// the ticked ones in that order, then the other pending amount when it is ticked; the rest becomes the supplier's advance.
/// </summary>
public sealed class AdjustPendingGrnWindow : DialogBase
{
    private readonly ObservableCollection<PayableGrnRow> _rows;
    private readonly decimal _returnable;
    private readonly decimal _otherPendingAmount;
    private readonly CheckBox _clearOther = new();
    private readonly TextBox _otherBox = new() { Text = "0.00", Width = 80, Height = 19, IsEnabled = false };
    private readonly TextBlock _adjusted, _left;

    public AdjustPendingGrnWindow(StoreData store, Supplier supplier, decimal returnable)
    {
        _returnable = returnable;
        _otherPendingAmount = supplier.OtherPendingAmount;
        _rows = [.. store.PendingGrnsOf(supplier).Select(g => new PayableGrnRow(g))];
        Title = "Adjust Pending GRN";
        FontSize = 11;
        var canvas = new Canvas { Width = 720, Height = 496, Background = Brushes.White };
        void Put(FrameworkElement element, double left, double top)
        {
            Canvas.SetLeft(element, left);
            Canvas.SetTop(element, top);
            canvas.Children.Add(element);
        }
        void Label(string text, double right, double top) =>
            Put(new TextBlock { Text = text, Width = 180, TextAlignment = TextAlignment.Right }, right - 180, top);

        Label("Other Pending Amount :", 153, 15);
        Put(new TextBlock { Text = Format(_otherPendingAmount), FontWeight = FontWeights.Bold }, 168, 15);
        Label("Clear Other Pending Amount :", 153, 35);
        _clearOther.IsEnabled = _otherPendingAmount > 0;
        void OtherTicked(object sender, RoutedEventArgs e)
        {
            _otherBox.IsEnabled = _clearOther.IsChecked == true;
            _otherBox.Text = Format(_otherBox.IsEnabled ? Math.Min(_otherPendingAmount, _returnable - _rows.Sum(r => r.AdjustedAmount)) : 0);
        }
        _clearOther.Checked += OtherTicked;
        _clearOther.Unchecked += OtherTicked;
        Put(_clearOther, 165, 35);
        Label("Current Payable Amount :", 313, 35);
        _otherBox.SetResourceReference(StyleProperty, "WinNumberBox");
        _otherBox.TextChanged += (_, _) => Share();
        Put(_otherBox, 316, 32);
        Put(new TextBlock { Text = "Invoice Info", FontSize = 10 }, 7, 57);

        var grid = new DataGrid { Width = 715, Height = 338, FontSize = 11, ColumnHeaderHeight = 46, RowHeight = 25, ItemsSource = _rows, FontWeight = FontWeights.Normal };
        grid.SetResourceReference(StyleProperty, "HdListGrid");
        grid.SetResourceReference(DataGrid.CellStyleProperty, "PickGridCell");
        var header = new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader), (Style)FindResource("HdGridHeader"));
        header.Setters.Add(new Setter(FontSizeProperty, 10.0));
        var caption = new FrameworkElementFactory(typeof(TextBlock));
        caption.SetBinding(TextBlock.TextProperty, new Binding());
        caption.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
        caption.SetValue(TextBlock.LineHeightProperty, 11.0);
        caption.SetValue(TextBlock.LineStackingStrategyProperty, LineStackingStrategy.BlockLineHeight);
        header.Setters.Add(new Setter(ContentControl.ContentTemplateProperty, new DataTemplate { VisualTree = caption }));
        header.Setters.Add(new Setter(PaddingProperty, new Thickness(5, 0, 1, 0)));
        grid.ColumnHeaderStyle = header;
        var tick = new FrameworkElementFactory(typeof(CheckBox));
        tick.SetBinding(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty,
            new Binding("IsSelected") { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        tick.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
        tick.SetValue(FocusableProperty, false);
        grid.Columns.Add(new DataGridTemplateColumn { Header = "Select Pending GRN", Width = 82, CellTemplate = new DataTemplate { VisualTree = tick } });
        void Column(string caption, string? path, double width, string? format = "N2")
        {
            // SmartPOS keeps no pending freight, so the two freight columns are 0.00.
            var binding = path is null ? new Binding { Source = 0m, StringFormat = format } : new Binding(path) { StringFormat = format };
            grid.Columns.Add(new DataGridTextColumn
            {
                Header = caption, Width = width, IsReadOnly = true, Binding = binding,
                ElementStyle = (Style)FindResource(format == "N2" ? "NumberCell" : "TextCell"),
            });
        }
        Column("GRN Number", "GrnNumber", 186, null);
        Column("Date", "Grn.Date", 122, "dd/MM/yyyy");
        Column("Pending Amount", "PendingAmount", 81);
        Column("Adjusted Amount", "AdjustedAmount", 78);
        Column("Pending Freight Charges Amount", null, 81);
        Column("Adjusted Freight Charges Amount", null, 81);
        grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != System.Windows.Input.Key.Space || grid.SelectedItem is not PayableGrnRow row) return;
            row.IsSelected = !row.IsSelected;
            e.Handled = true;
        };
        Put(grid, 2, 71);

        TextBlock Total(string label, double labelRight, double left, double top, Brush colour)
        {
            Label(label, labelRight, top + 3);
            var text = new TextBlock { Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 13, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0) };
            Put(new Border { Background = colour, Width = 117, Height = 20, Child = text }, left, top);
            return text;
        }
        Total("Current Returnable Amount :", 302, 309, 420, Brushes.Olive).Text = Format(returnable);
        var dark = new SolidColorBrush(Color.FromRgb(0x46, 0x34, 0x34));
        _adjusted = Total("Adjusted Amount:", 584, 594, 417, dark);
        _left = Total("Adjusted Returnable Amount :", 584, 594, 443, dark);
        var ok = new Button { Content = "OK", Width = 68, Height = 22 };
        ok.SetResourceReference(StyleProperty, "GreenBevelButton");
        ok.Click += Accept_Click;
        Put(ok, 643, 470);
        Content = canvas;

        foreach (var row in _rows) row.SelectionChanged += (_, _) => Share();
        Share();
        grid.SelectedIndex = _rows.Count > 0 ? 0 : -1;
        Loaded += (_, _) => FocusGrid(grid);
        PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape) Close(); };
    }

    public IReadOnlyList<(Grn Grn, decimal Amount)> Adjusted => _rows.Where(r => r.AdjustedAmount > 0).Select(r => (r.Grn, r.AdjustedAmount)).ToList();
    public decimal OtherPending { get; private set; }

    private void Share()
    {
        if (_left is null) return;
        OtherPending = _clearOther.IsChecked == true && TryParseAmount(_otherBox.Text, out var other) ? other : 0;
        var left = _returnable - OtherPending;
        foreach (var row in _rows)
        {
            row.AdjustedAmount = row.IsSelected ? Math.Clamp(row.PendingAmount, 0, Math.Max(0, left)) : 0;
            left -= row.AdjustedAmount;
        }
        _adjusted.Text = Format(_returnable - left);
        _left.Text = Format(left);
    }

    protected override void Accept()
    {
        if (_clearOther.IsChecked == true &&
            (!TryParseAmount(_otherBox.Text, out var other) || other < 0 || other > Math.Min(_otherPendingAmount, _returnable)))
        {
            MessageWindow.ShowInfo(this, "Information", $"Enter an amount from 0 to {Format(Math.Min(_otherPendingAmount, _returnable))}.");
            _otherBox.Focus();
            return;
        }
        DialogResult = true;
    }
}
