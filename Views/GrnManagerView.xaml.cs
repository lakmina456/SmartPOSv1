using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up > GRN (08_GRN_Purchase/0061, 0067): every GRN, newest first, with date range, pending (draft) and held
/// filters and a search. Add GRN opens the New GRN window (0062); a saved GRN lists at the top with Status Saved and,
/// when paid in cash, Payment Status Cleared (0067). Pay Supplier pays a pending GRN from a cash register (0066 picker).
/// Keys: Insert add, Enter view, Delete delete, Ctrl+F search, F3 next match.
/// </summary>
public partial class GrnManagerView : UserControl, ISetUpPage
{
    private readonly SetUpContext _context;
    private readonly AutoGrid _auto;
    private readonly HashSet<string> _hiddenColumns = [];
    private List<Grn> _matches = [];
    private string _searchText = "";

    public GrnManagerView(SetUpContext context)
    {
        InitializeComponent();
        Access.HideDenied(this, context.Store);
        _auto = new AutoGrid(GrnGrid);
        _context = context;
        FromDate.SelectedDate = DateTime.Today;
        ToDate.SelectedDate = DateTime.Today;
        PreviewKeyDown += View_PreviewKeyDown;
        Loaded += (_, _) => FocusList();
    }

    private StoreData Store => _context.Store;
    private Grn? Selected => GrnGrid.SelectedItem as Grn;
    private Window Owner => Window.GetWindow(this)!;

    /// <summary>Runs each time GRN is opened from the side tool bar.</summary>
    public void Refresh() => Reload(Selected);

    // ================= List =================

    /// <summary>Sized to their content (0061, 0067), newest first.</summary>
    private static readonly AutoColumn[] AllColumns =
    [
        new("Business Location", "BusinessLocation"), new("GRN Number", "Number"),
        new("Date", "Date", "dd/MM/yyyy hh:mm tt", Sorted: System.ComponentModel.ListSortDirection.Descending),
        new("GRN Age", "Age"), new("Is Payment By Cash", "IsPaymentByCashText"), new("Item Received Date", "ReceivedOn", "dd/MM/yyyy hh:mm tt"),
        new("Status", "StatusText"), new("Warehouse Name", "Warehouse"), new("Supplier Name", "SupplierName"), new("Payment Status", "PaymentStatus"),
        new("Grand Total", "GrandTotal", "N2", Number: true), new("Total Tax Amount", "TotalTax", "N2", Number: true),
        new("Supplier Invoice Number", "SupplierInvoiceNumber"), new("Pending Amount", "PendingAmount", "N2", Number: true),
        new("Due Date", "DueDate", "dd/MM/yyyy"), new("Receiving Employee", "ReceivingEmployee"),
    ];

    private void Reload(Grn? keep = null)
    {
        IEnumerable<Grn> list = Store.Grns;
        if (RangeCheck.IsChecked == true)
        {
            var from = (FromDate.SelectedDate ?? DateTime.MinValue).Date;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.AddDays(-1)).Date.AddDays(1);
            list = list.Where(g => g.Date >= from && g.Date < to);
        }
        if (PendingCheck.IsChecked == true || HeldCheck.IsChecked == true)
            list = list.Where(g => (PendingCheck.IsChecked == true && g.Status == GrnStatus.Draft) ||
                                   (HeldCheck.IsChecked == true && g.Status == GrnStatus.Held));
        if (_searchText.Length > 0)
            list = list.Where(g => Contains(g.Number) || Contains(g.SupplierName) || Contains(g.SupplierInvoiceNumber) ||
                                   Contains(g.BusinessLocation) || Contains(g.Warehouse));
        _matches = list.OrderByDescending(g => g.Date).ToList();

        _auto.Show(AllColumns.Where(c => !_hiddenColumns.Contains(c.Header)).ToList(), _matches, null);
        GrnGrid.SelectedItem = keep is not null && _matches.Contains(keep) ? keep : _matches.FirstOrDefault();
        RecordsText.Text = $"Total Records : {_matches.Count}";
        UpdateTiles();
    }

    private bool Contains(string text) => text.Contains(_searchText, StringComparison.OrdinalIgnoreCase);

    private void UpdateTiles()
    {
        var grn = Selected;
        ViewTile.IsEnabled = DeleteTile.IsEnabled = EditTile.IsEnabled = NoteTile.IsEnabled = grn is not null;
        HeldTile.IsEnabled = grn is { Status: GrnStatus.Held or GrnStatus.Draft };
        PayTile.IsEnabled = grn is { Status: GrnStatus.Saved, PendingAmount: > 0, Supplier: not null };
    }

    private void FocusList()
    {
        GrnGrid.Focus();
        if (GrnGrid.SelectedItem is null || GrnGrid.Columns.Count == 0) return;
        GrnGrid.ScrollIntoView(GrnGrid.SelectedItem);
        GrnGrid.CurrentCell = new DataGridCellInfo(GrnGrid.SelectedItem, GrnGrid.Columns[0]);
    }

    private void GrnGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    private void Filter_Click(object sender, RoutedEventArgs e) => Reload(Selected);

    private void Date_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && RangeCheck.IsChecked == true) Reload(Selected);
    }

    // ================= Search =================

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _searchText = SearchBox.Text.Trim();
        Reload();
        FocusList();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        Search_Click(sender, e);
        e.Handled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = _searchText = "";
        RangeCheck.IsChecked = PendingCheck.IsChecked = HeldCheck.IsChecked = false;
        Reload();
        FocusList();
    }

    /// <summary>Moves to the next GRN that matches the search box text, wrapping round.</summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (text.Length == 0 || _matches.Count == 0) return;
        var start = Selected is { } current ? _matches.IndexOf(current) : -1;
        for (var i = 1; i <= _matches.Count; i++)
        {
            var g = _matches[(start + i) % _matches.Count];
            if (!(g.Number + " " + g.SupplierName + " " + g.SupplierInvoiceNumber).Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            GrnGrid.SelectedItem = g;
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "GRN", $"No GRN matches \"{text}\".");
    }

    // ================= Tiles =================

    private void Add_Click(object sender, RoutedEventArgs e) => Open(null, GrnWindowMode.New);

    /// <summary>UI shell: pick a purchase order (none stored yet). Lines load when Purchase Orders exist.</summary>
    private void AddFromPo_Click(object sender, RoutedEventArgs e)
    {
        var pick = new PickerWindow("Select Purchase Order",
            [new ReportColumn("PO Number", "Name", 140), new ReportColumn("Supplier / Note", "Name", 220)],
            new List<NameRow>(), o => ((NameRow)o).Name, null,
            emptySelectionMessage: "No purchase orders are available yet. Purchase Order module is not built.")
        { Owner = Owner };
        if (pick.ShowDialog() != true || pick.SelectedName is not { } po)
        {
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "Add GRN From Purchase Order",
            $"PO {po}: loading lines into a new GRN is deferred until Purchase Orders are built.");
        Open(null, GrnWindowMode.New);
    }

    /// <summary>UI shell: pick a GRN template (none defined yet).</summary>
    private void AddByTemplate_Click(object sender, RoutedEventArgs e)
    {
        var pick = new PickerWindow("Select GRN Template",
            [new ReportColumn("Template Name", "Name", 280)],
            new List<NameRow>(), o => ((NameRow)o).Name, null,
            emptySelectionMessage: "No GRN templates are defined yet.")
        { Owner = Owner };
        if (pick.ShowDialog() != true || pick.SelectedName is not { } name)
        {
            FocusList();
            return;
        }
        MessageWindow.ShowInfo(Owner, "Add GRN By Template",
            $"Template '{name}': applying template lines is deferred until templates are built.");
        Open(null, GrnWindowMode.New);
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { } grn) Open(grn, GrnWindowMode.View);
    }

    private void ContinueHeld_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { Status: GrnStatus.Held or GrnStatus.Draft } grn)
        {
            MessageWindow.ShowInfo(Owner, "GRN", "Select a held or draft GRN to continue.");
            return;
        }
        Open(grn, GrnWindowMode.Continue);
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } grn) return;
        Open(grn, grn.Status == GrnStatus.Saved ? GrnWindowMode.Edit : GrnWindowMode.Continue);
    }

    private void Open(Grn? grn, GrnWindowMode mode)
    {
        if (!Access.Allows(Owner, Store, mode switch { GrnWindowMode.View => "GRN - View", GrnWindowMode.Edit => "GRN - Edit", _ => "GRN - Add" })) return;
        var window = new GrnWindow(_context, grn, mode) { Owner = Owner };
        window.ShowDialog();
        Reload(window.SavedGrn ?? grn);
        FocusList();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } grn || !Access.Allows(Owner, Store, "GRN - Delete")) return;
        var what = grn.Status == GrnStatus.Saved
            ? $"Delete {grn.Number}? Its stock is taken back out of the items and its cash payments go back to their cash registers."
            : $"Delete the {grn.StatusText.ToLowerInvariant()} GRN {grn.Number}?";
        if (!MessageWindow.Confirm(Owner, "Delete GRN", what)) return;
        try
        {
            var index = _matches.IndexOf(grn);
            Store.DeleteGrn(grn, _context.Catalog);
            _context.Messages.Add($"GRN {grn.Number} deleted.");
            Reload();
            if (_matches.Count > 0) GrnGrid.SelectedItem = _matches[Math.Min(index, _matches.Count - 1)];
            FocusList();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Delete GRN", ex.Message);
        }
    }

    /// <summary>Pays what is pending on a saved GRN from a cash register picked in Manage Cash Register (0066).</summary>
    private void PaySupplier_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { Status: GrnStatus.Saved, Supplier: not null } grn || grn.PendingAmount <= 0)
        {
            MessageWindow.ShowInfo(Owner, "Pay Supplier", "Select a saved GRN with a pending amount.");
            return;
        }
        var prompt = new TextPromptWindow("Pay Supplier", $"Amount to pay {grn.SupplierName} for {grn.Number} (pending {grn.PendingAmount:N2})",
            grn.PendingAmount.ToString("0.00", CultureInfo.CurrentCulture), numeric: true) { Owner = Owner };
        if (prompt.ShowDialog() != true) return;
        if (!decimal.TryParse(prompt.Value, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
        {
            MessageWindow.ShowWarning(Owner, "Pay Supplier", "Enter an amount more than zero.");
            return;
        }
        var picker = new CashRegisterManagerWindow(Store, isPicker: true, _context.Register) { Owner = Owner };
        if (picker.ShowDialog() != true || picker.SelectedRegister is not { } register) return;
        try
        {
            var payment = Store.PaySupplier(grn, amount, register, DateTime.Now);
            _context.Messages.Add($"{payment.Number}: paid {amount:N2} to {grn.SupplierName} from {register.Name}.");
            Reload(grn);
            MessageWindow.ShowInfo(Owner, "Pay Supplier", $"Paid {amount:N2} to {grn.SupplierName} from {register.Name} ({payment.Number}).");
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(Owner, "Pay Supplier", ex.Message);
        }
    }

    /// <summary>Ticks which grid columns show. The choice lasts while the Set-Up window is open.</summary>
    private void Columns_Click(object sender, RoutedEventArgs e)
    {
        if (AutoGrid.PickColumns(Owner, AllColumns, _hiddenColumns)) Reload(Selected);
    }

    private void Note_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } grn) return;
        var prompt = new TextPromptWindow("GRN Note", $"Note on {grn.Number}", grn.Note) { Owner = Owner };
        if (prompt.ShowDialog() != true) return;
        grn.Note = prompt.Value;
    }

    // ================= Keys =================

    private void GrnGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindRow(source) is null) return;
        if (Selected is { Status: GrnStatus.Held or GrnStatus.Draft } held) Open(held, GrnWindowMode.Continue);
        else View_Click(sender, e);
    }

    private static DataGridRow? FindRow(DependencyObject? node)
    {
        while (node is not null and not DataGridRow) node = System.Windows.Media.VisualTreeHelper.GetParent(node);
        return node as DataGridRow;
    }

    private void GrnGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter: View_Click(sender, e); e.Handled = true; break;
            case Key.Delete: Delete_Click(sender, e); e.Handled = true; break;
        }
    }

    private void View_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Insert && Keyboard.Modifiers == ModifierKeys.None)
        {
            Add_Click(sender, e);
            e.Handled = true;
        }
        else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.F3)
        {
            Next_Click(sender, e);
            e.Handled = true;
        }
    }

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "Shortcut keys",
            "Insert : Add GRN\nEnter : View GRN\nDelete : Delete GRN\nCtrl+F : Search\nF3 : Next matching GRN\n" +
            "Ctrl+PageUp / Ctrl+PageDown : Set-Up pages");

    private void NotBuilt_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(Owner, "GRN", $"{(sender as Button)?.ToolTip} is not built yet.");
}
