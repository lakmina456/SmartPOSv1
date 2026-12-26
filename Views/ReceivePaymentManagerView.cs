using System.ComponentModel;
using System.Windows.Controls;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Receive Payments in Set-Up (behaviour_map/25_Set_Up/deep/p1_07): the list of saved receive payments in the right
/// pane. Tiles as the deep pass lists them: the first one (unnamed in the reference, toolStripButton1) opens Receive
/// Payment to take a new one, then Delete Receive Payment and Cancel Receive Payment. From Date / To Date with Show In
/// Date Range, the search row, Total Records. Cancel gives the money back and keeps the row as Canceled; Delete also
/// takes the row away. The reference doesn't show the columns, so they are our own choice.
/// </summary>
public sealed class ReceivePaymentManagerView : RecordManagerView
{
    private readonly SetUpContext _context;
    private readonly DatePicker _from, _to;
    private readonly CheckBox _inRange;

    public ReceivePaymentManagerView(SetUpContext context) : base(context.Store, isPicker: false)
    {
        _context = context;
        Register = context.Register;
        UseRights(add: "Receive Payment - Add", open: "Receive Payment - View", delete: "Receive Payment - Delete");
        AddTile("im_add", "Receive Payment (Insert)", (_, _) => Add(), right: "Receive Payment - Add");
        AddTile("sim_delete", "Delete Receive Payment (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Receive Payment - Delete");
        AddTile("sim_cancel", "Cancel Receive Payment", (_, _) => { if (Selected is { } r) Cancel((CustomerReceipt)r); }, needsRow: true, right: "Receive Payment - Delete");

        var row = AddFilterRow();
        AddLabel(row, "From Date :", bold: true, left: 4);
        _from = AddDate(row, DateTime.Today);
        AddLabel(row, "To Date :", bold: true, left: 12);
        _to = AddDate(row, DateTime.Today);
        _inRange = AddCheck(row, "Show In Date Range", left: 8);

        AddColumn("Receive Payment Number", "Number");
        AddColumn("Date", "Date", format: "dd/MM/yyyy hh:mm tt", sorted: ListSortDirection.Descending);
        AddColumn("Customer Name", "CustomerName");
        AddColumn("Received Amount", "Amount", CellKind.Number, "N2");
        AddColumn("Adjusted Amount", "AdjustedAmount", CellKind.Number, "N2");
        AddColumn("Payment Mode", "PaymentMode");
        AddColumn("Invoices", "InvoiceNumbers");
        AddColumn("Status", "Status");
        AddColumn("Cash Register", "RegisterName");
        AddColumn("Note", "Note");
        Reload();
    }

    protected override string Title => "Receive Payments";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<CustomerReceipt> rows = Store.Receipts;
        if (_inRange.IsChecked == true && _from.SelectedDate is { } from && _to.SelectedDate is { } to)
            rows = rows.Where(r => r.Date.Date >= from.Date && r.Date.Date <= to.Date);
        return rows.OrderByDescending(r => r.Date);
    }

    protected override string SearchTextOf(object row)
    {
        var r = (CustomerReceipt)row;
        return $"{r.Number} {r.CustomerName} {r.PaymentMode} {r.InvoiceNumbers} {r.Note}";
    }

    protected override void ResetFilters() => _inRange.IsChecked = false;

    protected override void Add()
    {
        var vm = new ReceivePaymentViewModel(Store, _context.Dialogs, Register ?? Store.Locations[0].Registers[0]);
        if (!_context.Dialogs.ReceivePayment(vm)) return;
        if (vm.SavedMessage is { } message) _context.Messages.Add(message);
        var saved = Store.Receipts.LastOrDefault();
        if (saved is not null && !LoadRows().Contains(saved)) _inRange.IsChecked = false;
        Reload(saved);
    }

    protected override void Open(object row)
    {
        var r = (CustomerReceipt)row;
        new DetailFormWindow("View Receive Payment",
        [
            new DetailSection("Receive Payment", 0,
                new DetailField("number", "Receive Payment Number", r.Number),
                new DetailField("date", "Date", Services.DateFormatting.Stamp(r.Date, "dd/MM/yyyy hh:mm tt")),
                new DetailField("customer", "Customer", r.CustomerName),
                new DetailField("register", "Cash Register", r.RegisterName),
                new DetailField("status", "Status", r.Status)),
            new DetailSection("Payment Detail", 1,
                new DetailField("amount", "Received Amount", r.Amount.ToString("N2")),
                new DetailField("mode", "Payment Mode", r.PaymentMode),
                new DetailField("invoices", "Invoices", string.Join("\n", r.Allocations.Select(a => $"{a.Invoice.Number} : {a.Amount:N2}")), DetailKind.Multiline) { BoxWidth = 240 },
                new DetailField("returnable", r.ReturnableAsAdvance ? "Kept As Advance" : "Returnable", r.Returnable.ToString("N2")),
                new DetailField("note", "Note", r.Note, DetailKind.Multiline) { BoxWidth = 240 }),
        ], readOnly: true, width: 820, height: 480) { Owner = Owner }.ShowDialog();
    }

    protected override void Delete(object row)
    {
        var r = (CustomerReceipt)row;
        if (!MessageWindow.Confirm(Owner, "Delete Receive Payment",
                $"Delete {r.Number} ({r.Amount:N2} from {r.CustomerName})?" + (r.CanceledAt is null ? " Its invoices become pending again." : "")))
            return;
        Try("Delete Receive Payment", () =>
        {
            Store.DeleteReceipt(r);
            Store.LogEvent("RECEIVE_PAYMENT", "Delete Receive Payment", $"{r.Number} ({r.Amount:N2}) deleted.");
        });
        Reload();
    }

    private void Cancel(CustomerReceipt r)
    {
        if (r.CanceledAt is not null)
        {
            MessageWindow.ShowInfo(Owner, Title, $"{r.Number} is already canceled.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Cancel Receive Payment", $"Cancel {r.Number} ({r.Amount:N2} from {r.CustomerName})? Its invoices become pending again."))
            return;
        Try("Cancel Receive Payment", () =>
        {
            Store.CancelReceipt(r);
            Store.LogEvent("RECEIVE_PAYMENT", "Cancel Receive Payment", $"{r.Number} ({r.Amount:N2}) canceled.");
        });
        Reload(r);
    }

    private void Try(string title, Action action)
    {
        try { action(); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, title, ex.Message); }
    }
}
