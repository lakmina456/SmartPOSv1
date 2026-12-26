using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Make Payments (12_Suppliers_Payments/0089): payments made to suppliers, newest first. Add opens Make Payment To
/// Supplier (0090); View shows the saved payment; Delete puts its GRNs back to pending, takes back the advance it made
/// and returns cash to the register. From Date / To Date narrow the list only while Show In Date Range is ticked.
/// Rows grow to fit the Note, as in the reference.
/// </summary>
public sealed class MakePaymentsView : RecordManagerView
{
    private readonly SetUpContext _context;
    private readonly DatePicker _from, _to;
    private readonly CheckBox _inRange;

    public MakePaymentsView(SetUpContext context) : base(context.Store, isPicker: false)
    {
        _context = context;
        Register = context.Register;
        UseRights(add: "Make Payment - Add", open: "Make Payment - View", delete: "Make Payment - Delete");
        AddTile("im_add", "Make Payment To Supplier (Insert)", (_, _) => Add(), right: "Make Payment - Add");
        AddTile("sim_view", "View Supplier Payment (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true, right: "Make Payment - View");
        AddTile("sim_delete", "Delete Supplier Payment (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Make Payment - Delete");

        var row = AddFilterRow();
        AddLabel(row, "From Date :", bold: true, left: 4);
        _from = AddDate(row, DateTime.Today);
        AddLabel(row, "To Date :", bold: true, left: 12);
        _to = AddDate(row, DateTime.Today);
        _inRange = AddCheck(row, "Show In Date Range", left: 8);

        AddColumn("Supplier Payment Number", "Number");
        AddColumn("Date", "Date", format: "dd/MM/yyyy hh:mm tt", sorted: ListSortDirection.Descending);
        AddColumn("Creator", "Creator");
        AddColumn("Paid Amount", "Amount", CellKind.Number, "N2");
        AddColumn("Name", "SupplierName");
        AddColumn("Payment Mode", "Mode");
        AddColumn("Note", "Note");
        Reload();
    }

    protected override string Title => "Make Payments";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<SupplierPayment> rows = Store.SupplierPayments;
        if (_inRange.IsChecked == true && _from.SelectedDate is { } from && _to.SelectedDate is { } to)
            rows = rows.Where(p => p.Date.Date >= from.Date && p.Date.Date <= to.Date);
        return rows.OrderByDescending(p => p.Date);
    }

    protected override string SearchTextOf(object row)
    {
        var p = (SupplierPayment)row;
        return $"{p.Number} {p.SupplierName} {p.Mode} {p.Note} {p.Creator}";
    }

    protected override void ResetFilters() => _inRange.IsChecked = false;

    protected override void Add()
    {
        var window = new MakePaymentWindow(Store, Register ?? Store.Locations[0].Registers[0]) { Owner = Owner };
        if (window.ShowDialog() != true || window.Saved is not { } payment) return;
        _context.Messages.Add($"Supplier payment {payment.Number} saved: {payment.Amount:N2} to {payment.SupplierName}");
        if (!LoadRows().Contains(payment)) _inRange.IsChecked = false;
        Reload(payment);
    }

    protected override void Open(object row)
    {
        var p = (SupplierPayment)row;
        var grns = p.Allocations.Count == 0 ? "None" : string.Join("\n", p.Allocations.Select(a => $"{a.GrnNumber} : {a.Amount:N2}"));
        new DetailFormWindow("View Supplier Payment",
        [
            new DetailSection("Supplier Payment Number", 0,
                new DetailField("number", "Payment Number", p.Number),
                new DetailField("date", "Date", Services.DateFormatting.Stamp(p.Date, "dd/MM/yyyy hh:mm tt")),
                new DetailField("location", "Business Location", p.BusinessLocation),
                new DetailField("creator", "Creator", p.Creator)),
            new DetailSection("Supplier Info", 0,
                new DetailField("supplier", "Supplier", p.SupplierName),
                new DetailField("advance", "Current Advance Amount", p.Supplier.AdvanceAmount.ToString("N2")),
                new DetailField("pending", "Total GRN Pending Amount", Store.PendingToSupplier(p.Supplier).ToString("N2"))),
            new DetailSection("Payment Detail", 1,
                new DetailField("amount", "Paid Amount", p.Amount.ToString("N2")),
                new DetailField("mode", "Payment Mode", p.Mode),
                new DetailField("register", "Cash Register", p.CashRegister),
                new DetailField("cheque", "Cheque Number", p.ChequeNumber),
                new DetailField("bank", "Bank Name", p.BankName),
                new DetailField("other", "Other Pending Cleared", p.OtherPendingCleared.ToString("N2")),
                new DetailField("kept", "Advance Amount in Current Payment", p.AdvanceAmount.ToString("N2")),
                new DetailField("grns", "GRNs Cleared", grns, DetailKind.Multiline) { BoxWidth = 240 },
                new DetailField("note", "Note", p.Note, DetailKind.Multiline) { BoxWidth = 240 }),
        ], readOnly: true, width: 820, height: 560) { Owner = Owner }.ShowDialog();
    }

    protected override void Delete(object row)
    {
        var p = (SupplierPayment)row;
        if (!MessageWindow.Confirm(Owner, "Delete Supplier Payment",
                $"Delete {p.Number} ({p.Amount:N2} to {p.SupplierName})? Its GRNs become pending again" +
                (p.Mode == "Cash" ? $" and {p.MoneyPaid:N2} goes back to {p.CashRegister}." : ".")))
            return;
        try { Store.DeleteSupplierPayment(p); }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete Supplier Payment", ex.Message);
            return;
        }
        Reload();
    }
}

/// <summary>A pending GRN in Make Payment To Supplier's GRN Info list.</summary>
public sealed class PayableGrnRow(Grn grn) : INotifyPropertyChanged
{
    private bool _isSelected;
    private decimal _adjusted;

    public Grn Grn { get; } = grn;
    public bool IsSelected { get => _isSelected; set { _isSelected = value; Changed(); SelectionChanged?.Invoke(this, EventArgs.Empty); } }
    public DateTime? DueDate => Grn.DueDate;
    public int DaysDue => Grn.DueDate is { } due ? Math.Max(0, (DateTime.Today - due.Date).Days) : 0;
    public decimal TotalAmount => Grn.GrandTotal;
    public decimal PendingAmount => Grn.PendingAmount;
    public decimal AdjustedAmount { get => _adjusted; set { _adjusted = value; Changed(); Changed(nameof(AdjustedBalance)); } }
    public decimal AdjustedBalance => PendingAmount - AdjustedAmount;
    public DateTime? SupplierInvoiceDate => Grn.SupplierInvoiceDate;
    public string GrnNumber => Grn.Number;
    public DateTime ReceivedOn => Grn.ReceivedOn;
    public string SupplierInvoiceNumber => Grn.SupplierInvoiceNumber;

    public event EventHandler? SelectionChanged;
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>
/// Make Payment To Supplier (12_Suppliers_Payments/0090), 1000 x 735. Supplier Payment Number (business location,
/// payment number, date); Supplier Info (supplier, current advance, total GRN pending, other pending, Clear Other
/// Pending Amount, current payable, email / SMS boxes); GRN Info (select all / adjust / unselect all tiles and the
/// pending GRNs, oldest due first); the coloured totals; the Cash, Cheque, BankTransfer, Financial Account, Discount and
/// Credit Notes tabs; Note with Pick Message; Save &amp; Print (F5), Save (F8), Cancel.
/// The payment clears the selected GRNs in due-date order, then the other pending amount when ticked, and the rest
/// becomes the supplier's advance. One of Cash / Cheque / BankTransfer pays per payment, with the supplier's advance
/// on the Financial Account tab beside it (a guess: the reference shows only the Cash tab).
/// </summary>
public sealed class MakePaymentWindow : DialogBase
{
    private readonly StoreData _store;
    private BusinessLocation _location;
    private CashRegisterInfo? _register;
    private Supplier? _supplier;
    private readonly ObservableCollection<PayableGrnRow> _rows = [];

    private readonly TextBox _locationBox = Box(190, readOnly: true), _supplierBox = Box(190, readOnly: true), _emailBox = Box(130), _smsBox = Box(130);
    private readonly TextBlock _numberText = Link(), _advanceText = Value(), _grnPendingText = Value(), _otherPendingText = Value();
    private readonly DatePicker _date = new() { SelectedDate = DateTime.Today, Width = 104 };
    private readonly CheckBox _clearOther = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBox _currentPayable = Box(110, readOnly: true, right: true);
    private readonly DataGrid _grid = new();
    private readonly TextBlock _totalPending = new(), _selected = new(), _pendingAfter = new(), _pendingInSelected = new(), _allModes = new(), _advanceNow = new();
    private readonly TextBox _registerBox = Box(190, readOnly: true), _cashAmount = Box(190, right: true);
    private readonly TextBox _chequeNo = Box(160), _chequeBank = Box(160), _chequeAmount = Box(160, right: true);
    private readonly TextBox _transferBank = Box(160), _transferRef = Box(160), _transferAmount = Box(160, right: true);
    private readonly TextBox _advanceAmount = Box(160, right: true);
    private readonly TextBlock _advanceAvailable = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
    private readonly TextBox _note = new() { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Visible, Height = 40 };
    private readonly TabControl _tabs = new() { Height = 150 };

    public MakePaymentWindow(StoreData store, CashRegisterInfo register, Supplier? supplier = null)
    {
        _store = store;
        _location = register.Location;
        _register = register;
        Title = "Make Payment To Supplier";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = 1000;
        Height = 735;
        FontSize = 11;
        Content = Build();
        ShowLocation();
        if (supplier is not null) SetSupplier(supplier);
        else Recalculate();
        PreviewKeyDown += OnKey;
        Loaded += (_, _) => _supplierBox.Focus();
    }

    /// <summary>The payment saved with Save or Save &amp; Print.</summary>
    public SupplierPayment? Saved { get; private set; }

    // ================= Layout =================

    private UIElement Build()
    {
        var root = new DockPanel { Margin = new Thickness(8, 2, 8, 8) };

        // ----- Supplier Payment Number -----
        var head = new Grid { Margin = new Thickness(0, 0, 0, 2) };
        foreach (var w in new[] { 150.0, 240, 130, 150, 60, 150, 40 }) head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
        head.RowDefinitions.Add(new RowDefinition { Height = new GridLength(16) });
        head.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
        Put(head, new TextBlock { Text = "Supplier Payment Number", VerticalAlignment = VerticalAlignment.Center }, 0, 0, span: 3);
        Put(head, Label("Select Business Location :"), 1, 0);
        Put(head, WithLookup(_locationBox, PickLocation, "Pick the business location"), 1, 1);
        Put(head, Label("Payment Number :"), 1, 2);
        Put(head, _numberText, 1, 3);
        Put(head, Label("Date :"), 1, 4);
        _date.SetResourceReference(StyleProperty, "HdDatePicker");
        _date.SelectedDateChanged += (_, _) => { if (_date.SelectedDate is null) _date.SelectedDate = DateTime.Today; };
        Put(head, _date, 1, 5);
        var help = new Button { ToolTip = "Shortcut keys", HorizontalAlignment = HorizontalAlignment.Right };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(this, Title,
            "Alt+S : Select the supplier\nCtrl+P : Fill the amount with the pending in selected payable amount\nF5 : Save & Print\nF8 : Save\nEsc : Cancel");
        Put(head, help, 0, 6, rowSpan: 2);
        DockPanel.SetDock(head, Dock.Top);
        root.Children.Add(head);

        // ----- Supplier Info -----
        var info = new Grid();
        foreach (var w in new[] { 160.0, 230, 150, 30, 120, 150, 140, 160 }) info.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
        for (var i = 0; i < 4; i++) info.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
        Put(info, Label("Select the Supplier :"), 0, 0);
        Put(info, WithLookup(_supplierBox, PickSupplier, "Pick the supplier (Alt+S)"), 0, 1);
        Put(info, Label("Current Advance Amount :"), 1, 0);
        Put(info, _advanceText, 1, 1);
        Put(info, Label("Total GRN Pending Amount :"), 2, 0);
        Put(info, _grnPendingText, 2, 1);
        Put(info, Label("Other Pending Amount :"), 3, 0);
        Put(info, _otherPendingText, 3, 1);
        Put(info, Label("Clear Other Pending Amount :"), 1, 2);
        _clearOther.Click += (_, _) => Recalculate();
        Put(info, _clearOther, 1, 3);
        Put(info, Label("Current Payable Amount :"), 2, 2);
        Put(info, _currentPayable, 2, 3, span: 2);
        Put(info, Label("Supplier Email :"), 0, 5);
        Put(info, _emailBox, 0, 6);
        Put(info, Check("Send Email To Supplier"), 0, 7);
        Put(info, Label("Supplier Sms :"), 1, 5);
        Put(info, _smsBox, 1, 6);
        Put(info, Check("Send Sms To Supplier"), 1, 7);
        Put(info, Check("Show Pending Cheques"), 2, 7);
        var infoBox = Section("Supplier Info", info);
        DockPanel.SetDock(infoBox, Dock.Top);
        root.Children.Add(infoBox);

        // ----- Buttons -----
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        buttons.Children.Add(DialogButton("Save & Print (F5)", 120, () => Save(print: true)));
        buttons.Children.Add(DialogButton("Save (F8)", 72, Accept));
        var cancel = DialogButton("Cancel", 80, () => { });
        cancel.IsCancel = true;
        buttons.Children.Add(cancel);
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);

        // ----- Payment part -----
        var pay = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        pay.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        pay.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(360) });
        pay.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
        pay.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        pay.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });

        var totals = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        totals.Children.Add(Label("Total Pending:"));
        totals.Children.Add(AmountBox(_totalPending, "TotalPendingBrush", 128, 34));
        totals.Children.Add(Label("Selected Amount:", left: 10));
        totals.Children.Add(AmountBox(_selected, "ReceivedBrush", 128, 34));
        var after = new StackPanel { Margin = new Thickness(10, -6, 0, 0) };
        after.Children.Add(new TextBlock { Text = "Pending After This Payment", FontSize = 10, HorizontalAlignment = HorizontalAlignment.Center });
        after.Children.Add(AmountBox(_pendingAfter, "RemainingBrush", 116, 18));
        totals.Children.Add(after);
        Put(pay, totals, 0, 0);
        var inSelected = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        inSelected.Children.Add(Label("Pending in Selected Payable Amount :"));
        inSelected.Children.Add(AmountBox(_pendingInSelected, "PendingBrush", 160, 34));
        Put(pay, inSelected, 0, 1);

        _tabs.Items.Add(Tab("Cash", CashTab()));
        _tabs.Items.Add(Tab("Cheque", Fields(("Cheque Number :", _chequeNo), ("Bank Name :", _chequeBank), ("Amount :", _chequeAmount))));
        _tabs.Items.Add(Tab("BankTransfer", Fields(("Bank Name :", _transferBank), ("Reference Number :", _transferRef), ("Amount :", _transferAmount))));
        var advance = Fields(("Use Supplier Advance :", _advanceAmount));
        ((StackPanel)advance.Children[0]).Children.Add(_advanceAvailable);
        _tabs.Items.Add(Tab("Financial Account", advance));
        _tabs.Items.Add(Tab("Discount", NotBuiltTab("Discount")));
        _tabs.Items.Add(Tab("Credit Notes", NotBuiltTab("Credit Notes")));
        foreach (var box in new[] { _cashAmount, _chequeAmount, _transferAmount, _advanceAmount })
        {
            box.Text = "0.00";
            box.TextChanged += (_, _) => Recalculate();
            box.GotKeyboardFocus += (_, _) => box.SelectAll();
        }
        Put(pay, _tabs, 1, 0);

        var right = new Grid { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(16, 0, 0, 0) };
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
        Put(right, Label("Total of All Payment Modes :"), 0, 0);
        Put(right, AmountBox(_allModes, "ReceivedBrush", 160, 30), 0, 1);
        Put(right, Label("Advance Amount in Current Payment :"), 1, 0);
        Put(right, AmountBox(_advanceNow, "CommissionBrush", 160, 30), 1, 1);
        Put(pay, right, 1, 1);

        var note = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
        var noteLabel = Label("Note :");
        noteLabel.VerticalAlignment = VerticalAlignment.Top;
        DockPanel.SetDock(noteLabel, Dock.Left);
        note.Children.Add(noteLabel);
        var pick = new Button { Width = 58, Height = 34, Margin = new Thickness(6, 0, 0, 0), Content = new TextBlock { Text = "Pick\nMessage", TextAlignment = TextAlignment.Center } };
        pick.SetResourceReference(StyleProperty, "WinButton");
        pick.Click += (_, _) => { if (DocumentNoteManagerWindow.Pick(this, _store, "Purchase Order") is { } picked) _note.Text = picked; };
        DockPanel.SetDock(pick, Dock.Right);
        note.Children.Add(pick);
        note.Children.Add(_note);
        Put(pay, note, 2, 0);

        DockPanel.SetDock(pay, Dock.Bottom);
        root.Children.Add(pay);

        // ----- GRN Info -----
        var grnPanel = new DockPanel();
        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Height = 36 };
        tiles.Children.Add(Tile("rp_select_all", "Select All GRNs", () => SelectAll(true)));
        tiles.Children.Add(Tile("rp_adjust", "Adjust Amount Over Selected GRNs", FillAmount));
        tiles.Children.Add(Tile("rp_unselect_all", "Unselect All GRNs", () => SelectAll(false)));
        DockPanel.SetDock(tiles, Dock.Top);
        grnPanel.Children.Add(tiles);
        BuildGrid();
        grnPanel.Children.Add(_grid);
        root.Children.Add(Section("GRN Info", grnPanel));
        return root;
    }

    private UIElement CashTab()
    {
        var panel = Fields(("Select Cash Register :", WithLookup(_registerBox, PickRegister, "Pick the cash register")), ("Amount :", _cashAmount));
        var fill = new Button { Width = 24, Height = 22, Margin = new Thickness(4, 0, 0, 0), ToolTip = "Fill the amount with the pending in selected payable amount (Ctrl+P)" };
        fill.SetResourceReference(StyleProperty, "FillArrowButton");
        fill.Click += (_, _) => FillAmount();
        var amountRow = (StackPanel)panel.Children[1];
        amountRow.Children.Add(fill);
        panel.Children.Add(new TextBlock { Text = "Ctrl+P", Margin = new Thickness(330, 0, 0, 0) }.WithStyle("KeyHintText"));
        return panel;
    }

    private static StackPanel Fields(params (string Label, FrameworkElement Box)[] fields)
    {
        var panel = new StackPanel { Margin = new Thickness(20, 20, 0, 0) };
        foreach (var (label, box) in fields)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            var text = Label(label);
            text.Width = 130;
            row.Children.Add(text);
            row.Children.Add(box);
            panel.Children.Add(row);
        }
        return panel;
    }

    private static UIElement NotBuiltTab(string what) =>
        new TextBlock { Text = $"{what} is not built yet.", Margin = new Thickness(20, 20, 0, 0) };

    private void BuildGrid()
    {
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _grid.ItemsSource = _rows;
        _grid.IsReadOnly = false;
        _grid.RowHeight = 28;
        _grid.FontSize = 13;
        _grid.ColumnHeaderHeight = 54;
        _grid.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
        _grid.Columns.Add(new DataGridCheckBoxColumn
        {
            Header = "Select For Payment", Width = 62,
            Binding = new Binding(nameof(PayableGrnRow.IsSelected)) { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged },
            ElementStyle = (Style)FindResource("GridCheck"), EditingElementStyle = (Style)FindResource("GridEditCheck"),
        });
        void Col(string header, string path, double width, string? format = null, bool number = false) =>
            _grid.Columns.Add(new DataGridTextColumn
            {
                Header = header, Width = width, IsReadOnly = true,
                Binding = new Binding(path) { StringFormat = format },
                ElementStyle = (Style)FindResource(number ? "NumberCell" : "TextCell"),
            });
        // 0090 widths (1019-wide screenshot); the last header is cut at the right edge.
        Col("Payment Due Date", nameof(PayableGrnRow.DueDate), 98, "dd/MM/yyyy");
        Col("Number Of Days Due", nameof(PayableGrnRow.DaysDue), 68, number: true);
        Col("Total Amount", nameof(PayableGrnRow.TotalAmount), 102, "N2", true);
        Col("Pending Amount", nameof(PayableGrnRow.PendingAmount), 102, "N2", true);
        Col("Adjusted Amount", nameof(PayableGrnRow.AdjustedAmount), 100, "N2", true);
        Col("Adjusted Balance", nameof(PayableGrnRow.AdjustedBalance), 100, "N2", true);
        Col("Supplier Invoice Date", nameof(PayableGrnRow.SupplierInvoiceDate), 104, "dd/MM/yyyy");
        Col("GRN Number", nameof(PayableGrnRow.GrnNumber), 110);
        Col("Goods Received Date", nameof(PayableGrnRow.ReceivedOn), 104, "dd/MM/yyyy");
        Col("Supplier Invoice Number", nameof(PayableGrnRow.SupplierInvoiceNumber), 130);
    }

    // ================= Picking =================

    private void PickLocation()
    {
        var picker = new BusinessLocationManagerWindow(_store, isPicker: true, _location.ShopName) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedLocation is not { } location || location == _location) return;
        _location = location;
        if (_register?.Location != location) _register = location.Registers.FirstOrDefault();
        ShowLocation();
    }

    private void ShowLocation()
    {
        _locationBox.Text = _location.ShopName;
        _numberText.Text = _store.PeekSupplierPaymentNumber(_location);
        _registerBox.Text = _register?.Name ?? "";
    }

    private void PickSupplier()
    {
        var picker = new SupplierManagerWindow(_store, isPicker: true, _supplier?.Name) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedSupplier is { } supplier) SetSupplier(supplier);
    }

    private void SetSupplier(Supplier supplier)
    {
        _supplier = supplier;
        _supplierBox.Text = supplier.Name;
        _emailBox.Text = supplier.Email;
        _smsBox.Text = supplier.Mobile;
        _advanceText.Text = Format(supplier.AdvanceAmount);
        _otherPendingText.Text = Format(supplier.OtherPendingAmount);
        _clearOther.IsEnabled = supplier.OtherPendingAmount > 0;
        _clearOther.IsChecked = false;
        _advanceAvailable.Text = $"Available : {Format(supplier.AdvanceAmount)}";
        _rows.Clear();
        foreach (var grn in _store.PendingGrnsOf(supplier))
        {
            var row = new PayableGrnRow(grn);
            row.SelectionChanged += (_, _) => Recalculate();
            _rows.Add(row);
        }
        _grnPendingText.Text = Format(_rows.Sum(r => r.PendingAmount));
        Recalculate();
    }

    private void PickRegister()
    {
        var picker = new CashRegisterManagerWindow(_store, isPicker: true, _register) { Owner = this };
        if (picker.ShowDialog() != true || picker.SelectedRegister is not { } register) return;
        _register = register;
        _registerBox.Text = register.Name;
    }

    // ================= Amounts =================

    private static decimal Amount(TextBox box) => TryParseAmount(box.Text, out var v) ? v : 0;

    private decimal SelectedPayable =>
        _rows.Where(r => r.IsSelected).Sum(r => r.PendingAmount) + (_clearOther.IsChecked == true && _supplier is { } s ? s.OtherPendingAmount : 0);

    private decimal TotalOfModes => Amount(_cashAmount) + Amount(_chequeAmount) + Amount(_transferAmount) + Amount(_advanceAmount);

    /// <summary>Spreads the payment over the selected GRNs, oldest due first, and refreshes the coloured totals.</summary>
    private void Recalculate()
    {
        var total = TotalOfModes;
        var left = total;
        foreach (var row in _rows)
        {
            var part = row.IsSelected ? Math.Min(left, row.PendingAmount) : 0;
            row.AdjustedAmount = part;
            left -= part;
        }
        var other = _clearOther.IsChecked == true && _supplier is { } s ? Math.Min(left, s.OtherPendingAmount) : 0;
        left -= other;
        var totalPending = _rows.Sum(r => r.PendingAmount) + (_supplier?.OtherPendingAmount ?? 0);
        var selected = SelectedPayable;
        _totalPending.Text = Format(totalPending);
        _selected.Text = Format(selected);
        _currentPayable.Text = Format(selected);
        _pendingAfter.Text = Format(totalPending - (total - left));
        _pendingInSelected.Text = Format(Math.Max(0, selected - total));
        _allModes.Text = Format(total);
        _advanceNow.Text = Format(left);
    }

    private void SelectAll(bool selected)
    {
        foreach (var row in _rows) row.IsSelected = selected;
        Recalculate();
    }

    /// <summary>Ctrl+P / the arrow: the open tab's amount becomes what the selection still needs.</summary>
    private void FillAmount()
    {
        if (_supplier is null) { MessageWindow.ShowInfo(this, Title, "Select the supplier first."); return; }
        if (!_rows.Any(r => r.IsSelected) && _clearOther.IsChecked != true) SelectAll(true);
        var box = (_tabs.SelectedIndex switch { 1 => _chequeAmount, 2 => _transferAmount, 3 => _advanceAmount, _ => _cashAmount });
        var others = TotalOfModes - Amount(box);
        var need = Math.Max(0, SelectedPayable - others);
        if (box == _advanceAmount) need = Math.Min(need, _supplier.AdvanceAmount);
        box.Text = Format(need);
        box.Focus();
    }

    // ================= Save =================

    protected override void Accept() => Save(print: false);

    private void Save(bool print)
    {
        string? error = null;
        var paying = new[] { ("Cash", Amount(_cashAmount)), ("Cheque", Amount(_chequeAmount)), ("Bank Transfer", Amount(_transferAmount)) }
            .Where(m => m.Item2 != 0).ToList();
        if (_supplier is null) error = "Select the supplier.";
        else if (paying.Count > 1) error = "Pay by one of Cash, Cheque or Bank Transfer in one payment. Save a second payment for the other mode.";
        else if (TotalOfModes <= 0) error = "Enter the amount to pay.";
        else if (paying.FirstOrDefault().Item1 == "Cheque" && _chequeNo.Text.Trim().Length == 0) error = "Enter the cheque number.";
        else if (paying.FirstOrDefault().Item1 == "Bank Transfer" && _transferBank.Text.Trim().Length == 0) error = "Enter the bank name of the transfer.";
        if (error is not null) { MessageWindow.ShowWarning(this, Title, error); return; }

        var mode = paying.Count == 0 ? "Advance" : paying[0].Item1 switch { "Bank Transfer" => "BankTransfer", var m => m };
        var amount = paying.Count == 0 ? 0 : paying[0].Item2;
        var allocations = _rows.Where(r => r.IsSelected && r.AdjustedAmount > 0).Select(r => (r.Grn, r.AdjustedAmount)).ToList();
        var bank = mode == "Cheque" ? _chequeBank.Text : mode == "BankTransfer" ? $"{_transferBank.Text.Trim()} {_transferRef.Text.Trim()}".Trim() : "";
        var advance = TryParseAmount(_advanceNow.Text, out var advanceNow) ? advanceNow : 0;
        if (advance > 0 && !MessageWindow.Confirm(this, Title, $"{Format(advance)} is more than the selected pending and will be kept as {_supplier!.Name}'s advance. Save?"))
            return;
        try
        {
            var at = (_date.SelectedDate ?? DateTime.Today).Date == DateTime.Today ? DateTime.Now : (_date.SelectedDate ?? DateTime.Today).Date.AddHours(12);
            Saved = _store.MakeSupplierPayment(_supplier!, _location, at, amount, mode, mode == "Cash" ? _register : null,
                allocations, _clearOther.IsChecked == true, _note.Text, _chequeNo.Text, bank, Amount(_advanceAmount));
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
            return;
        }
        if (print) PrintVoucher(Saved!);
        DialogResult = true;
    }

    /// <summary>Save &amp; Print (F5): the payment voucher on the default printer as a slip (Views/DocumentPrint).</summary>
    private void PrintVoucher(SupplierPayment payment)
    {
        var rows = payment.Allocations.Select(a => (IReadOnlyList<string>)[a.GrnNumber, DocumentPrint.Money(a.Amount)]).ToList();
        var totals = new List<(string, string)> { ("Amount Paid", DocumentPrint.Money(payment.Amount)), ("Mode", payment.Mode) };
        if (payment.AdvanceAmount != 0) totals.Add(("Advance", DocumentPrint.Money(payment.AdvanceAmount)));
        DocumentPrint.Print(this, "PAYMENT VOUCHER", payment.Number, payment.Date,
            [("Supplier", payment.SupplierName), ("Business Location", payment.BusinessLocation), ("Cash Register", payment.CashRegister),
             ("Cheque Number", payment.ChequeNumber), ("Bank", payment.BankName)],
            rows.Count > 0 ? new DocumentPrint.SlipTable(["GRN Number", ">Amount"], rows) : null, totals,
            payment.Narration.Length > 0 ? payment.Narration : null);
    }

    private void OnKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5 && Keyboard.Modifiers == ModifierKeys.None) { e.Handled = true; Save(print: true); }
        else if (e.Key == Key.P && Keyboard.Modifiers == ModifierKeys.Control) { e.Handled = true; FillAmount(); }
        else if (e.SystemKey == Key.S && Keyboard.Modifiers == ModifierKeys.Alt) { e.Handled = true; PickSupplier(); }
    }

    // ================= Small builders =================

    private static TextBox Box(double width, bool readOnly = false, bool right = false)
    {
        var box = new TextBox { Width = width, Height = 20, IsReadOnly = readOnly, HorizontalContentAlignment = right ? HorizontalAlignment.Right : HorizontalAlignment.Left };
        box.SetResourceReference(StyleProperty, "FormBox");
        return box;
    }

    private static TextBlock Label(string text, double left = 0) =>
        new() { Text = text, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(left, 0, 8, 0) };

    private static TextBlock Value() => new() { VerticalAlignment = VerticalAlignment.Center, Text = "0.00" };

    private static TextBlock Link()
    {
        var text = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextDecorations = TextDecorations.Underline };
        text.SetResourceReference(TextBlock.ForegroundProperty, "LinkBrush");
        return text;
    }

    private CheckBox Check(string text)
    {
        var check = new CheckBox { Content = text, VerticalAlignment = VerticalAlignment.Center, FlowDirection = FlowDirection.LeftToRight, Margin = new Thickness(12, 0, 0, 0) };
        check.Click += (_, _) =>
        {
            check.IsChecked = false;
            MessageWindow.ShowInfo(this, text, $"{text} is not built yet.");
        };
        return check;
    }

    private static FrameworkElement WithLookup(TextBox box, Action pick, string toolTip)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(box);
        var button = new Button { Height = 20, ToolTip = toolTip };
        button.SetResourceReference(StyleProperty, "LookupButton");
        button.Click += (_, _) => pick();
        box.PreviewKeyDown += (_, e) => { if (e.Key is Key.Enter or Key.F3) { e.Handled = true; pick(); } };
        panel.Children.Add(button);
        return panel;
    }

    private static Border AmountBox(TextBlock text, string brush, double width, double height)
    {
        text.SetResourceReference(StyleProperty, "AmountText");
        if (height < 24) text.FontSize = 10;
        var border = new Border { Width = width, Height = height, Child = text };
        border.SetResourceReference(StyleProperty, "PayAmountBox");
        border.SetResourceReference(Border.BackgroundProperty, brush);
        return border;
    }

    private static GroupBox Section(string header, UIElement content)
    {
        var box = new GroupBox { Header = header, Content = content, Margin = new Thickness(0, 0, 0, 4), Padding = new Thickness(4, 2, 4, 2) };
        box.SetResourceReference(StyleProperty, "SectionBox");
        return box;
    }

    private static TabItem Tab(string header, UIElement content) => new() { Header = header, Content = content };

    private static Button Tile(string icon, string toolTip, Action click)
    {
        var tile = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = toolTip, Width = 36, Height = 36 };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        tile.Click += (_, _) => click();
        return tile;
    }

    private static Button DialogButton(string text, double width, Action click)
    {
        var button = new Button { Content = text, MinWidth = width };
        button.SetResourceReference(StyleProperty, "DialogButton");
        button.Click += (_, _) => click();
        return button;
    }

    private static void Put(Grid grid, UIElement element, int row, int column, int span = 1, int rowSpan = 1)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetColumnSpan(element, span);
        Grid.SetRowSpan(element, rowSpan);
        grid.Children.Add(element);
    }
}

internal static class StyleExtensions
{
    /// <summary>Sets a theme style by key and returns the element, for one-line building.</summary>
    public static T WithStyle<T>(this T element, string key) where T : FrameworkElement
    {
        element.SetResourceReference(FrameworkElement.StyleProperty, key);
        return element;
    }
}
