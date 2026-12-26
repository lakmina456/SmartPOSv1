using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

namespace SmartPOSv1.Views;

/// <summary>
/// Sales Return Manager (03_Sales_Return/0011): lists saved sales returns. Add opens New Sales Return (0013),
/// View (Enter / double-click) opens View Sales Return (0012), Delete removes a return and takes its refund back.
/// </summary>
public partial class SalesReturnManagerWindow : DialogBase
{
    private readonly ProductCatalog _catalog;
    private readonly DialogService _dialogs;
    private readonly StoreData _store;
    private readonly CashRegisterInfo _register;

    private readonly AutoGrid _auto;

    /// <summary>Sized to their content (0011), newest first.</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Sales Return Number", "Number"), new("Date", "Date", "dd/MM/yyyy hh:mm", Sorted: System.ComponentModel.ListSortDirection.Descending),
        new("Inv Number", "InvoiceNumber"), new("Total Item Qty", "TotalItemQty", "N2", Number: true), new("Return Amount", "ReturnAmount", "N2", Number: true),
        new("Customer Name", "Customer"), new("Refund Mode", "RefundMode"), new("Cash Register", "CashRegister"),
    ];

    public SalesReturnManagerWindow(ProductCatalog catalog, DialogService dialogs, StoreData store, CashRegisterInfo register)
    {
        InitializeComponent();
        Access.HideDenied(this, store);
        _auto = new AutoGrid(ReturnGrid);
        _catalog = catalog;
        _dialogs = dialogs;
        _store = store;
        _register = register;
        FromDate.SelectedDate = DateTime.Today;
        ToDate.SelectedDate = DateTime.Today;
        PreviewKeyDown += Window_PreviewKeyDown;
        Loaded += (_, _) =>
        {
            Refresh();
            FocusGrid(ReturnGrid);
        };
    }

    /// <summary>
    /// Set-Up > Items > Sales Return History: only returns of this item, in a restored window (07_Items, like 0060).
    /// </summary>
    public string? ItemCode
    {
        get => _itemCode;
        init
        {
            _itemCode = value;
            if (value is null) return;
            WindowState = WindowState.Normal;
            Width = 800;
            Height = 552;
        }
    }

    private readonly string? _itemCode;

    /// <summary>Manage Cash Register > Cash Registers Sales Returns (0081): only returns refunded from this register.</summary>
    public string? CashRegisterName
    {
        get => _registerName;
        init
        {
            _registerName = value;
            if (value is null) return;
            Title = $"Sales Returns of {value}";
            WindowState = WindowState.Normal;
            Width = 800;
            Height = 552;
        }
    }

    private readonly string? _registerName;

    /// <summary>Status text for the billing screen (last return saved or deleted here).</summary>
    public string? LastMessage { get; private set; }

    private SalesReturnRecord? Selected => ReturnGrid.SelectedItem as SalesReturnRecord;

    /// <summary>F8 views the selected return, as Enter does.</summary>
    protected override void Accept() => View();

    private void Refresh(SalesReturnRecord? select = null)
    {
        IEnumerable<SalesReturnRecord> rows = _store.Returns.OrderByDescending(r => r.Date);
        if (_itemCode is not null) rows = rows.Where(r => r.Items.Any(i => i.Line.Product.Code == _itemCode));
        if (_registerName is not null) rows = rows.Where(r => r.CashRegister == _registerName);
        if (DateRangeCheck.IsChecked == true)
        {
            var from = FromDate.SelectedDate ?? DateTime.MinValue;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.AddDays(-1)).AddDays(1);
            rows = rows.Where(r => r.Date >= from && r.Date < to);
        }
        var text = SearchBox.Text.Trim();
        if (text.Length > 0) rows = rows.Where(r => Matches(r, text));
        var list = rows.ToList();
        _auto.Show(Columns, list, null);
        ReturnGrid.SelectedItem = select is not null && list.Contains(select) ? select : list.FirstOrDefault();
        RecordsText.Text = $"Total Records : {list.Count}";
        UpdateTiles();
    }

    private static bool Matches(SalesReturnRecord r, string text) =>
        r.Number.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        r.InvoiceNumber.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        r.Customer.Contains(text, StringComparison.OrdinalIgnoreCase) ||
        r.CustomerMobile.Contains(text) ||
        r.ReturnAmount.ToString("N2", CultureInfo.CurrentCulture).Contains(text);

    private void UpdateTiles()
    {
        // Original keeps tiles enabled with no row and shows Information on click (behaviour_map 14).
        ViewTile.IsEnabled = true;
        DeleteTile.IsEnabled = true;
    }

    private bool RequireReturn(string message)
    {
        if (Selected is not null) return true;
        MessageWindow.ShowInfo(this, "Information", message);
        return false;
    }

    // ================= Tool bar =================

    private void Add_Click(object sender, RoutedEventArgs e) => Add();
    private void View_Click(object sender, RoutedEventArgs e) => View();
    private void Delete_Click(object sender, RoutedEventArgs e) => Delete();

    private void Add()
    {
        if (!Access.Allows(this, _store, "Sales Return - Add")) return;
        var vm = new SalesReturnViewModel(_catalog, _dialogs, _store, _register, SalesReturnMode.New);
        if (!_dialogs.ShowCompositeSalesReturn(vm) || vm.SavedRecord is not { } saved) return;
        LastMessage = vm.SavedMessage;
        SearchBox.Text = "";
        Refresh(saved);
        if (DateRangeCheck.IsChecked == true && !Equals(ReturnGrid.SelectedItem, saved))
        {
            DateRangeCheck.IsChecked = false;
            Refresh(saved);
        }
        FocusGrid(ReturnGrid);
    }

    private void View()
    {
        if (!Access.Allows(this, _store, "Sales Return - View")) return;
        if (!RequireReturn("Please Select Record to View")) return;
        if (Selected is not { } record) return;
        _dialogs.ShowCompositeSalesReturn(new SalesReturnViewModel(_catalog, _dialogs, _store, _register, record));
        FocusGrid(ReturnGrid);
    }

    private void Delete()
    {
        if (!Access.Allows(this, _store, "Sales Return - Delete")) return;
        if (!RequireReturn("Please Select Record to Delete")) return;
        if (Selected is not { } record) return;
        var refund = record.IsCashRefund
            ? record.Date.Date == DateTime.Today ? $"\n{record.ReturnAmount:N2} goes back into {record.CashRegister}." : ""
            : $"\n{record.ReturnAmount:N2} store credit is taken back from {record.Customer}.";
        if (!MessageWindow.Confirm(this, "Delete Sales Return",
                $"Do you want to delete sales return {record.Number}?" +
                (record.Invoice is null ? "" : $"\nIts items go back on invoice {record.InvoiceNumber}.") + refund))
            return;
        try
        {
            _store.DeleteReturn(record);
            LastMessage = $"Sales return {record.Number} deleted.";
            Refresh();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowInfo(this, Title, ex.Message);
        }
        FocusGrid(ReturnGrid);
    }

    // ================= Search and filters =================

    private void Search_Click(object sender, RoutedEventArgs e) => Refresh();

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        Refresh();
        FocusGrid(ReturnGrid);
    }

    /// <summary>"!" opens Advanced Search (behaviour_map 14). Clear Search resets date/search filters.</summary>
    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        var columns = new[]
        {
            "Sales Return Number", "Date", "Inv Number", "Customer Name", "Return Amount",
            "Total Item Qty", "Refund Mode", "Cash Register",
        };
        var dialog = new AdvancedSearchWindow("Advanced Search", columns, SearchBox.Text) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        if (dialog.Cleared)
        {
            SearchBox.Text = "";
            DateRangeCheck.IsChecked = false;
        }
        else
        {
            SearchBox.Text = dialog.SearchText;
        }
        Refresh();
        FocusGrid(ReturnGrid);
    }

    /// <summary>"->": selects the next return in the list (wraps to the first).</summary>
    private void Next_Click(object sender, RoutedEventArgs e) => SelectNext();

    private void SelectNext()
    {
        if (ReturnGrid.Items.Count == 0) return;
        ReturnGrid.SelectedIndex = (ReturnGrid.SelectedIndex + 1) % ReturnGrid.Items.Count;
        FocusGrid(ReturnGrid);
    }

    private void Filter_Changed(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) Refresh(Selected);
    }

    // ================= Keys =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.F)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.F3)
        {
            SelectNext();
            e.Handled = true;
        }
        else if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Insert)
        {
            Add();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void ReturnGrid_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            View();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete)
        {
            Delete();
            e.Handled = true;
        }
    }

    private void ReturnGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is FrameworkElement { DataContext: SalesReturnRecord }) View();
    }

    private void ReturnGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateTiles();

    private void Help_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Sales Return Manager",
            "Insert : new sales return\n" +
            "Enter, F8 or double-click : view the selected return\n" +
            "Delete : delete the selected return (its refund is taken back)\n" +
            "Ctrl+F : go to the Search box (Enter searches)\n" +
            "F3 or -> : next return\n" +
            "! : Advanced Search\n" +
            "Esc : close");
}
