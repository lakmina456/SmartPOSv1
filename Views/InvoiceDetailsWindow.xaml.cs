using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>One line of the Sales Invoice Details grid.</summary>
public sealed class InvoiceDetailLine
{
    public InvoiceDetailLine(InvoiceLine line, int serialNo)
    {
        Line = line;
        SerialNo = serialNo;
    }

    public InvoiceLine Line { get; }
    public int SerialNo { get; }
    public string Barcode => Line.Product.Barcode;
    public string ItemName => Line.Product.Name;
    public decimal BasicPrice => Line.BasePrice;
    public decimal UnitTaxAmount => Line.UnitTaxAmount;
    public string TaxType => Line.TaxName;

    /// <summary>"***" when the tax has several components (CGST + SGST), as in the reference.</summary>
    public string TaxPercent => Line.TaxBreakdown().Count > 1 ? "***" : Line.TaxRate.ToString("0.00", CultureInfo.CurrentCulture);

    public decimal UnitPrice => Line.UnitPrice;
    public decimal Quantity => Line.Quantity;
    public string Unit => Line.Product.Unit;
    public decimal Discount => Line.Discount;
    public string SpotDiscountReason => "";
    public decimal Total => Line.LineTotal;
    public decimal TotalTax => Line.TaxAmount;
}

/// <summary>
/// Sales Invoice Details (02_Sales_Invoice_Manager/0008): a maximized, read-only view of one saved invoice,
/// opened with View from the Sales Invoice Manager or Composite Sales Return. Shows the header, the lines,
/// the payments and the totals, and opens Show Tax Definition and View Ledger.
/// </summary>
public partial class InvoiceDetailsWindow : DialogBase
{
    private readonly SavedInvoice _invoice;
    private readonly StoreData _store;
    private readonly CashRegisterInfo _register;

    public InvoiceDetailsWindow(SavedInvoice invoice, StoreData store, CashRegisterInfo register)
    {
        InitializeComponent();
        Access.HideDenied(this, store);
        _invoice = invoice;
        _store = store;
        _register = register;

        LineGrid.ItemsSource = invoice.Lines.Select((l, i) => new InvoiceDetailLine(l, i + 1)).ToList();
        LineGrid.SelectedIndex = invoice.Lines.Count > 0 ? 0 : -1;
        ShowInvoice();
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) => FocusGrid(LineGrid);
    }

    /// <summary>F8 = Print as Original Invoice, as on the reference button.</summary>
    protected override void Accept() => ReportRunner.PrintInvoice(this, _store, _invoice);

    private InvoiceDetailLine? SelectedLine => LineGrid.SelectedItem as InvoiceDetailLine;

    /// <summary>Fills every field from the invoice. Called again after a payment or a delivery change.</summary>
    private void ShowInvoice()
    {
        var i = _invoice;
        var culture = CultureInfo.CurrentCulture;

        LocationBox.Text = i.BusinessLocation;
        PaymentStatusText.Text = i.PaymentStatus;
        PaymentStatusText.Foreground = (System.Windows.Media.Brush)FindResource(
            i.PaymentStatus == "Cleared" ? "GoodBrush" : "ErrorBrush");
        NumberText.Text = i.Number;
        EstimateText.Text = "";
        AbdText.Text = "";
        CustomerText.Text = i.Customer;
        FinanceText.Text = string.Join(", ", i.Payments.Select(p => p.FinanceAgency).Where(a => a.Length > 0).Distinct());

        var days = (DateTime.Today - i.SavedAt.Date).Days;
        DateText.Text = $"{i.SavedAt.ToString("dd/MM/yyyy", culture)} ({days} {(days == 1 ? "Day" : "Days")})";
        DeliveredCheck.IsChecked = i.IsDelivered && !i.IsCanceled;
        ReferenceText.Text = i.ReferenceNumber;

        RegisterBox.Text = i.CashRegister;
        PaymentTypeText.Text = i.PaymentMode;
        EmailBox.Text = i.CustomerEmail;
        SmsBox.Text = i.CustomerMobile;
        ClearedDateText.Text = i.PaymentClearedDate?.ToString("dd/MM/yyyy", culture) ?? "";

        var executive = i.SalesExecutive.Length == 0 ? "-----" : i.SalesExecutive;
        ShowLineExecutive();
        InvoiceExecutiveText.Text = executive;
        InvoiceCommissionText.Text = Format(i.SalesCommission);
        SpotReasonText.Text = "";
        SpotAmountText.Text = Format(i.InvoiceDiscount);
        CreatorText.Text = i.CreatorName;
        NoteText.Text = i.IsCanceled && i.CanceledAt is { } at
            ? $"Canceled on {Services.DateFormatting.Stamp(at, "dd/MM/yyyy hh:mm tt")}"
            : i.Note;

        PaymentGrid.ItemsSource = i.Payments.ToList();
        PaymentGrid.SelectedIndex = i.Payments.Count > 0 ? 0 : -1;
        PendingText.Text = Format(i.PendingAmount);
        ReturnedText.Text = Format(i.ReturnedAmount);

        AdditionalTaxText.Text = Format(i.Charges.AdditionalTax);
        FreightText.Text = Format(i.Charges.Freight);
        PackingText.Text = Format(i.Charges.Packing);
        TaxIncludedText.Text = Format(i.TaxTotal);
        DiscountText.Text = Format(i.DiscountTotal);
        RoundOffText.Text = Format(i.RoundOff);
        TotalText.Text = Format(i.Total);
        QuantityText.Text = i.QuantityTotal.ToString("0.###", culture);
        ItemCountText.Text = i.ItemCount.ToString(culture);

        // Reference: Mark as Delivered is grey on a delivered invoice; nothing changes on a canceled one.
        DeliveredTile.IsEnabled = !i.IsCanceled && !i.IsDelivered;
        NotDeliveredTile.IsEnabled = !i.IsCanceled && i.IsDelivered;
        ReceiveTile.IsEnabled = !i.IsCanceled;   // live on a cleared invoice too (reference); the click says nothing is pending
        ChangeCustomerTile.IsEnabled = !i.IsCanceled;
        ReturnItemTile.IsEnabled = !i.IsCanceled && SelectedLine is not null;
        TaxTile.IsEnabled = SelectedLine is not null;
    }

    private void ShowLineExecutive()
    {
        var line = SelectedLine?.Line;
        ItemExecutiveText.Text = line is { SalesExecutive.Length: > 0 } ? line.SalesExecutive : "-----";
        ItemCommissionText.Text = Format(line?.SalesCommission ?? 0);
    }

    private void LineGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ShowLineExecutive();
        TaxTile.IsEnabled = SelectedLine is not null;
        MeasuringTile.IsEnabled = SelectedLine is { Line.Denominations.Length: > 0 };
        ReturnItemTile.IsEnabled = !_invoice.IsCanceled && SelectedLine is not null;
    }

    private void Measuring_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is { Line: var line })
            new MeasuringDenominationWindow(line.Product.Name, MeasuringDenomination.Parse(line.Denominations), readOnly: true) { Owner = this }.ShowDialog();
    }

    private void LineGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(LineGrid, e.OriginalSource as DependencyObject) is DataGridRow) ShowTaxDetail();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Handled || Keyboard.Modifiers != ModifierKeys.None) return;
        if (e.Key == Key.F7)
        {
            PrintChallan_Click(this, e);
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && LineGrid.IsKeyboardFocusWithin)
        {
            ShowTaxDetail();
            e.Handled = true;
        }
    }

    // ================= Tool bar =================

    /// <summary>Receives the whole pending amount in cash into the current cash register.</summary>
    private void ReceivePayment_Click(object sender, RoutedEventArgs e)
    {
        if (_invoice.PendingAmount <= 0)
        {
            MessageWindow.ShowInfo(this, "Receive Payment", $"Invoice {_invoice.Number} has no pending amount.");
            return;
        }
        var amount = _invoice.PendingAmount;
        if (!MessageWindow.Confirm(this, "Receive Payment",
                $"Receive the pending {Format(amount)} for invoice {_invoice.Number} in cash into cash register {_register.Name}?"))
            return;
        try
        {
            _store.ReceivePayment(_invoice, amount, _register, DateTime.Now);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, "Receive Payment", ex.Message);
        }
        ShowInvoice();
    }

    private void Ledger_Click(object sender, RoutedEventArgs e)
    {
        if (_invoice.CustomerInfo is not { } customer)
        {
            MessageWindow.ShowWarning(this, "Customer Ledger",
                "This invoice has no registered customer, so it has no customer ledger.");
            return;
        }
        new ViewLedgerWindow(customer, _store, _invoice.SavedAt.Date) { Owner = this }.ShowDialog();
    }

    private void ReturnDetails_Click(object sender, RoutedEventArgs e)
    {
        var returned = _invoice.Lines
            .Select((l, index) => (l.Product.Name, Qty: _invoice.ReturnedQuantity(index)))
            .Where(r => r.Qty > 0)
            .ToList();
        var text = returned.Count == 0
            ? $"Nothing has been returned from invoice {_invoice.Number}."
            : $"Returned from invoice {_invoice.Number} (value {Format(_invoice.ReturnedAmount)}):\n" +
              string.Join("\n", returned.Select(r => $"{r.Name} : {r.Qty.ToString("0.###", CultureInfo.CurrentCulture)}"));
        MessageWindow.ShowInfo(this, "Sales Return Details", text);
    }

    private void MarkDelivered_Click(object sender, RoutedEventArgs e) => SetDelivered(true);

    private void MarkNotDelivered_Click(object sender, RoutedEventArgs e) => SetDelivered(false);

    private void SetDelivered(bool delivered)
    {
        try
        {
            if (delivered) DeliveryDetailsWindow.Deliver(this, _store, _invoice);
            else _store.SetInvoiceDelivered(_invoice, false);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
        ShowInvoice();
    }

    private void DeliveryDetails_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Invoice Delivery Details",
            _invoice.IsCanceled ? $"Invoice {_invoice.Number} is canceled."
            : _invoice.IsDelivered ? $"The goods of invoice {_invoice.Number} were handed over at the counter."
            : $"The goods of invoice {_invoice.Number} are not delivered yet. No delivery address or time slot is recorded.");

    private void ChangeCustomer_Click(object sender, RoutedEventArgs e)
    {
        var picker = new CustomerManagerWindow(_store) { Owner = this };
        if (picker.ShowDialog() != true || picker.Picked is not { } customer) return;
        Change(() => _store.ChangeInvoiceCustomer(_invoice, customer));
    }

    private void ItemSalesExecutive_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line) return;
        if (_invoice.IsCanceled)
        {
            MessageWindow.ShowInfo(this, "Change Sales Executive", $"Invoice {_invoice.Number} is canceled.");
            return;
        }
        var dialog = new ChangeSalesExecutiveWindow(_store, _invoice, line.Line.SalesExecutive) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        var index = line.SerialNo - 1;
        Change(() => _store.ChangeItemSalesExecutive(_invoice, index, dialog.Executive));
    }

    private void SalesExecutive_Click(object sender, RoutedEventArgs e)
    {
        if (_invoice.IsCanceled)
        {
            MessageWindow.ShowInfo(this, "Change Sales Executive", $"Invoice {_invoice.Number} is canceled.");
            return;
        }
        var dialog = new ChangeSalesExecutiveWindow(_store, _invoice) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        Change(() => _store.ChangeInvoiceSalesExecutive(_invoice, dialog.Executive));
    }

    /// <summary>Runs a store change, shows its refusal and shows the invoice again.</summary>
    private void Change(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
        ShowInvoice();
    }

    private void ReturnItem_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is not { } line || !Access.Allows(this, _store, "Sales Return - Add")) return;
        var dialogs = new DialogService();
        var vm = new SalesReturnViewModel(_store.Catalog, dialogs, _store, _register, SalesReturnMode.New);
        vm.StartReturn(_invoice, line.SerialNo - 1);
        dialogs.ShowCompositeSalesReturn(vm);
        ShowInvoice();
    }

    /// <summary>The sales return saved against this invoice, in view mode; the user picks one when there are several.</summary>
    private void ViewReturn_Click(object sender, RoutedEventArgs e)
    {
        if (!Access.Allows(this, _store, "Sales Return - View")) return;
        var returns = _store.Returns.Where(r => r.Invoice == _invoice).ToList();
        if (returns.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", $"Invoice {_invoice.Number} has no sales return.");
            return;
        }
        var record = returns[0];
        if (returns.Count > 1)
        {
            var picker = new PickerWindow("View Composite Sales Return",
                [new ReportColumn("Sales Return Number", "Number", 180), new ReportColumn("Date", "Date", 110, false, "dd/MM/yyyy"),
                 new ReportColumn("Return Amount", "ReturnAmount", 120, true, "N2")],
                returns, r => ((SalesReturnRecord)r).Number, null) { Owner = this };
            if (picker.ShowDialog() != true) return;
            record = returns.First(r => r.Number == picker.SelectedName);
        }
        var dialogs = new DialogService();
        dialogs.ShowCompositeSalesReturn(new SalesReturnViewModel(_store.Catalog, dialogs, _store, _register, record));
    }

    /// <summary>Item Manager, searched for the barcode of the selected line, as in the original.</summary>
    private void ItemManager_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedLine is { } line) new DialogService().PickItem(_store, _store.Catalog, line.Barcode);
    }

    private void FinanceAgency_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Finance Agency", FinanceText.Text.Length == 0
            ? "No finance agency paid for this invoice."
            : string.Join("\n", _invoice.Payments.Where(p => p.FinanceAgency.Length > 0).Select(p => $"{p.FinanceAgency} : {Format(p.Amount)}")));

    private void TaxDetail_Click(object sender, RoutedEventArgs e) => ShowTaxDetail();

    private void ShowTaxDetail()
    {
        if (SelectedLine is not { } line)
        {
            MessageWindow.ShowInfo(this, "Show Tax Definition", "Select an item first.");
            return;
        }
        new TaxDefinitionWindow(line.Line) { Owner = this }.ShowDialog();
    }

    // ================= Links and buttons =================

    private void CustomerLink_Click(object sender, RoutedEventArgs e)
    {
        if (_invoice.CustomerInfo is not { } c)
        {
            MessageWindow.ShowInfo(this, "Customer", "This invoice has no registered customer.");
            return;
        }
        MessageWindow.ShowInfo(this, "Customer",
            $"{c.Name}\nCode : {c.Code}\nMobile : {c.Mobile}\nEmail : {c.Email}\nAccount : {c.LedgerAccount}");
    }

    private void QuantityLink_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Quantity Total",
            string.Join("\n", _invoice.Lines.Select(l =>
                $"{l.Product.Name} : {l.Quantity.ToString("0.###", CultureInfo.CurrentCulture)} {l.Product.Unit}")));

    private void Send_Click(object sender, RoutedEventArgs e) =>
        NotBuilt((sender as Button)?.ToolTip?.ToString() ?? "Send");

    private void PrintChallan_Click(object sender, RoutedEventArgs e) =>
        InvoicePrint.ShowDialog(this, "Print Delivery Challan", _invoice);

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Sales Invoice Details",
            "Enter or double-click an item : Show Tax Definition\n" +
            "F7 : Print Delivery Challan\n" +
            "F8 : Print as Original Invoice\n" +
            "Esc : close");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        NotBuilt((sender as FrameworkElement)?.ToolTip?.ToString() ?? "This action");

    private void NotBuilt(string action) => MessageWindow.ShowInfo(this, Title, $"{action} is not built yet.");
}
