using System.Windows;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Pick Held Invoice (F7): list of held invoices with date and text filters.</summary>
public partial class HeldInvoicesWindow : DialogBase
{
    private readonly IReadOnlyList<HeldInvoice> _all;
    private bool _ready;

    public HeldInvoicesWindow(IReadOnlyList<HeldInvoice> heldInvoices)
    {
        InitializeComponent();
        _all = heldInvoices;
        FromDate.SelectedDate = DateTime.Today;
        ToDate.SelectedDate = DateTime.Today;
        _ready = true;
        ApplyFilter();
        InvoiceGrid.SelectedIndex = InvoiceGrid.Items.Count - 1;
        Loaded += (_, _) => FocusSelectedRow();
    }

    public HeldInvoice? SelectedInvoice => InvoiceGrid.SelectedItem as HeldInvoice;

    protected override void Accept()
    {
        if (SelectedInvoice is not null) DialogResult = true;
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        if (!_ready) return;
        IEnumerable<HeldInvoice> rows = _all;
        if (ApplyDateCheck.IsChecked == true)
        {
            var from = FromDate.SelectedDate ?? DateTime.MinValue;
            var to = (ToDate.SelectedDate ?? DateTime.MaxValue.AddDays(-1)).AddDays(1);
            rows = rows.Where(h => h.HeldAt >= from && h.HeldAt < to);
        }
        var text = SearchBox.Text.Trim();
        if (text.Length > 0)
            rows = rows.Where(h => h.Customer.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                   h.SalesExecutive.Contains(text, StringComparison.OrdinalIgnoreCase));
        var list = rows.ToList();
        InvoiceGrid.ItemsSource = list;
        RecordsText.Text = $"Total Records : {list.Count}";
    }

    private void FocusSelectedRow()
    {
        if (InvoiceGrid.SelectedItem is null) return;
        InvoiceGrid.Focus();
        InvoiceGrid.CurrentCell = new System.Windows.Controls.DataGridCellInfo(InvoiceGrid.SelectedItem, InvoiceGrid.Columns[0]);
    }

    private void InvoiceGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Accept();

    private void InvoiceGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (PickOnSelectionCheck.IsChecked == true && Mouse.LeftButton == MouseButtonState.Pressed) Accept();
    }
}
