using System.ComponentModel;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Set-Up > Purchase Returns (live original, log E-109; purchase-return/01_purchase_returns.png).</summary>
public sealed class PurchaseReturnManagerView : RecordManagerView
{
    private readonly SetUpContext _context;
    private readonly DatePicker _from, _to;
    private readonly CheckBox _draft, _inRange;

    public PurchaseReturnManagerView(SetUpContext context) : base(context.Store, isPicker: false)
    {
        _context = context;
        Register = context.Register;
        UseRights(add: "Purchase Return - Add", open: "Purchase Return - View", delete: "Purchase Return - Delete");
        AddTile("im_add", "Create Purchase Returns Details (Insert)", (_, _) => Add(), right: "Purchase Return - Add");
        AddTile("sim_edit", "Edit Purchase Return", (_, _) => Edit(), needsRow: true, right: "Purchase Return - Add");
        AddTile("sim_view", "View (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, needsRow: true, right: "Purchase Return - View");
        AddTile("sim_delete", "Delete Purchase Return (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true, right: "Purchase Return - Delete");
        AddGap();
        AddTile("pr_to_draft", "Convert To Draft", (_, _) => ConvertToDraft(), needsRow: true, right: "Purchase Return - Delete");

        var draftRow = AddFilterRow();
        draftRow.Margin = new System.Windows.Thickness(0, 5, 0, 0);
        _draft = AddCheck(draftRow, "Show Only Draft", left: -2);
        var row = AddFilterRow();
        row.Margin = new System.Windows.Thickness(0, 14, 0, 5);
        AddLabel(row, "From Date :", bold: true, left: 12);
        _from = AddDate(row, DateTime.Today);
        AddLabel(row, "To Date :", bold: true, left: 17);
        _to = AddDate(row, DateTime.Today);
        _inRange = AddCheck(row, "Show In Date Range", left: 20);

        AddColumn("Business Location", "BusinessLocation");
        AddColumn("Purchase Return Number", "Number");
        AddColumn("Date", "Date", format: "dd/MM/yyyy hh:mm tt", sorted: ListSortDirection.Descending);
        AddColumn("Created By", "Creator");
        AddColumn("Name", "SupplierName");
        AddColumn("Return Amount", "TotalAmount", CellKind.Number, "N2");
        AddColumn("Status", "StatusText");
        Reload();
    }

    protected override string Title => "Purchase Returns";

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<PurchaseReturn> rows = Store.PurchaseReturns;
        if (_draft.IsChecked == true) rows = rows.Where(r => r.Status == PurchaseReturnStatus.Draft);
        if (_inRange.IsChecked == true && _from.SelectedDate is { } from && _to.SelectedDate is { } to)
            rows = rows.Where(r => r.Date.Date >= from.Date && r.Date.Date <= to.Date);
        return rows.OrderByDescending(r => r.Date);
    }

    protected override string SearchTextOf(object row)
    {
        var r = (PurchaseReturn)row;
        return $"{r.Number} {r.SupplierName} {r.GrnNumber} {r.BusinessLocation} {r.Note}";
    }

    protected override void ResetFilters() => _draft.IsChecked = _inRange.IsChecked = false;

    protected override void Add() => OpenForm(null);

    private void Edit()
    {
        if (Selected is not PurchaseReturn entry) return;
        if (entry.Status == PurchaseReturnStatus.Draft) OpenForm(entry);
        else MessageWindow.ShowInfo(Owner, "Information", "Only Draft status Purchase Return can be edit.");
    }

    private void OpenForm(PurchaseReturn? draft)
    {
        var form = new PurchaseReturnWindow(_context, draft) { Owner = Owner };
        if (form.ShowDialog() != true || form.Saved is not { } saved) return;
        if (!LoadRows().Contains(saved)) ResetFilters();
        Reload(saved);
    }

    protected override void Open(object row) => new PurchaseReturnWindow(_context, (PurchaseReturn)row, view: true) { Owner = Owner }.ShowDialog();

    protected override void Delete(object row)
    {
        var entry = (PurchaseReturn)row;
        if (!MessageWindow.Confirm(Owner, "Information", "Are you sure, you want to delete selected Purchase Return ?")) return;
        if (!Try(() => Store.DeletePurchaseReturn(entry))) return;
        Reload();
        MessageWindow.ShowInfo(Owner, "Information", $"Purchase Return Number \"{entry.Number}\" deleted successfully.");
    }

    private void ConvertToDraft()
    {
        if (Selected is not PurchaseReturn entry) return;
        if (entry.Status == PurchaseReturnStatus.Draft)
        {
            MessageWindow.ShowInfo(Owner, "Information", $"{entry.Number} is already a draft.");
            return;
        }
        if (!MessageWindow.Confirm(Owner, "Information", "Selected Purchase Return will be delete when convert to draft.\nDo you want to delete this Purchase Return ?")) return;
        PurchaseReturn? draft = null;
        Try(() => draft = Store.ConvertPurchaseReturnToDraft(entry));
        Reload(draft ?? entry);
        if (draft is not null) MessageWindow.ShowInfo(Owner, "Information", "Purchase Return successfully deleted and converted to draft.");
    }

    private bool Try(Action action)
    {
        try { action(); return true; }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, Title, ex.Message); return false; }
    }
}
