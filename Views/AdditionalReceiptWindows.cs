using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Additional Receipts Printer Manager (live original, STEP0 bl_addl_receipt_printers.png; tutorial D377): the extra printers of a bill,
/// with the filters Active Receipts / Inactive Receipts / Show All and a search box. Add, Edit and Delete follow the tutorial.
/// </summary>
public sealed class AdditionalReceiptManagerWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly DataGrid _grid = new() { HeadersVisibility = DataGridHeadersVisibility.Column, SelectionMode = DataGridSelectionMode.Single };
    private readonly AutoGrid _auto;
    private readonly CheckBox _active = new() { Content = "Active Receipts", IsChecked = true };
    private readonly CheckBox _inactive = new() { Content = "Inactive Receipts" };
    private readonly CheckBox _all = new() { Content = "Show All" };
    private readonly TextBox _search = FormBits.Box(120);
    private readonly TextBlock _total = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 6) };
    private bool _changing;

    public AdditionalReceiptManagerWindow(StoreData store)
    {
        _store = store;
        Title = "Additional Receipts Printer Manager";
        Width = 940;
        Height = 480;
        SizeToContent = SizeToContent.Manual;

        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4) };
        tiles.Children.Add(FormBits.Tile("im_add", "Add Printer (Insert)", (_, _) => AddOrEdit(null)));
        tiles.Children.Add(FormBits.Tile("sim_edit", "Edit Printer", (_, _) => AddOrEdit(Selected)));
        tiles.Children.Add(FormBits.Tile("sim_delete", "Delete Printer (Delete)", (_, _) => Delete()));

        foreach (var box in new[] { _active, _inactive, _all }) { box.Margin = new Thickness(0, 0, 24, 0); box.VerticalAlignment = VerticalAlignment.Center; }
        _active.Checked += (_, _) => Filter(_active);
        _inactive.Checked += (_, _) => Filter(_inactive);
        _all.Checked += (_, _) => Filter(_all);
        foreach (var box in new[] { _active, _inactive, _all }) box.Unchecked += (_, _) => { if (!_changing && !_active.IsChecked.GetValueOrDefault() && !_inactive.IsChecked.GetValueOrDefault() && !_all.IsChecked.GetValueOrDefault()) Show(); };
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) Show(); };
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        searchRow.Children.Add(_search);
        foreach (var (text, width, clear) in new[] { ("Search", 62.0, false), ("!", 20.0, true) })
        {
            var b = new Button { Content = text, Width = width, Margin = new Thickness(3, 0, 0, 0) };
            b.SetResourceReference(StyleProperty, "WinButton");
            b.Click += (_, _) => { if (clear) _search.Text = ""; Show(); };
            searchRow.Children.Add(b);
        }
        var filters = new DockPanel { Margin = new Thickness(8, 4, 8, 4) };
        DockPanel.SetDock(searchRow, Dock.Right);
        filters.Children.Add(searchRow);
        var checks = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var box in new[] { _active, _inactive, _all }) checks.Children.Add(box);
        filters.Children.Add(checks);

        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _auto = new AutoGrid(_grid, 15.75f);
        _grid.MouseDoubleClick += (_, _) => AddOrEdit(Selected);
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { e.Handled = true; AddOrEdit(Selected); }
            else if (e.Key == Key.Insert) { e.Handled = true; AddOrEdit(null); }
            else if (e.Key == Key.Delete) { e.Handled = true; Delete(); }
        };

        var root = new DockPanel();
        DockPanel.SetDock(tiles, Dock.Top);
        DockPanel.SetDock(filters, Dock.Top);
        DockPanel.SetDock(_total, Dock.Bottom);
        root.Children.Add(tiles);
        root.Children.Add(filters);
        root.Children.Add(_total);
        root.Children.Add(_grid);
        Content = root;
        Show();
        Loaded += (_, _) => _grid.Focus();
    }

    private AdditionalReceiptPrinter? Selected => _grid.SelectedItem as AdditionalReceiptPrinter;

    private void Filter(CheckBox picked)
    {
        if (_changing) return;
        _changing = true;
        foreach (var box in new[] { _active, _inactive, _all }) box.IsChecked = ReferenceEquals(box, picked);
        _changing = false;
        Show();
    }

    private void Show(AdditionalReceiptPrinter? keep = null)
    {
        var term = _search.Text.Trim();
        var rows = _store.AdditionalReceiptPrinters
            .Where(r => _all.IsChecked == true || (_active.IsChecked == true && r.IsActive) || (_inactive.IsChecked == true && !r.IsActive))
            .Where(r => term.Length == 0 || $"{r.Name} {r.PrinterName} {r.PrintFormat}".Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        _auto.Show(
        [
            new AutoColumn("Name", nameof(AdditionalReceiptPrinter.Name), Sorted: System.ComponentModel.ListSortDirection.Ascending),
            new AutoColumn("Is Active", nameof(AdditionalReceiptPrinter.IsActiveText)),
            new AutoColumn("Print Format", nameof(AdditionalReceiptPrinter.PrintFormat)),
            new AutoColumn("Printer Name", nameof(AdditionalReceiptPrinter.PrinterName)),
            new AutoColumn("Print Count", nameof(AdditionalReceiptPrinter.PrintCount), Number: true),
            new AutoColumn("Is Printed With Invoice", nameof(AdditionalReceiptPrinter.IsPrintedWithInvoiceText)),
            new AutoColumn("Is Printed With Estimate", nameof(AdditionalReceiptPrinter.IsPrintedWithEstimateText), Fill: true),
        ], rows, null);
        _grid.SelectedItem = keep is not null && rows.Contains(keep) ? keep : rows.FirstOrDefault();
        _total.Text = $"Total Records : {rows.Count}";
    }

    private void AddOrEdit(AdditionalReceiptPrinter? original)
    {
        var printers = ReportPrinting.Printers().ToList();
        var form = new DetailFormWindow(original is null ? "Add a new printer" : "Edit printer",
        [
            new(null, 0,
                new DetailField("active", "Is Active", (original?.IsActive ?? true).ToString(), DetailKind.Check),
                new DetailField("name", "Simple Name", original?.Name ?? "", DetailKind.Text) { BoxWidth = 260, Required = true },
                new DetailField("printer", "Additional Receipt Printer", original?.PrinterName ?? "", DetailKind.Combo) { BoxWidth = 260, Options = printers },
                new DetailField("format", "Additional Receipt Print Format", original?.PrintFormat ?? "", DetailKind.Lookup)
                    { BoxWidth = 235, Pick = current => PickFormat(current) },
                new DetailField("count", "Number of Additional Receipts To Print", (original?.PrintCount ?? 1).ToString(), DetailKind.Number) { BoxWidth = 60 },
                new DetailField("token", "Print as Token", (original?.IsPrintAsToken ?? false).ToString(), DetailKind.Check),
                new DetailField("invoice", "Print with Invoice", (original?.IsPrintedWithInvoice ?? false).ToString(), DetailKind.Check),
                new DetailField("estimate", "Print with Estimate", (original?.IsPrintedWithEstimate ?? false).ToString(), DetailKind.Check),
                new DetailField("booking", "Print With Advance Booking", (original?.IsPrintedWithAdvanceBooking ?? false).ToString(), DetailKind.Check)),
        ], validate: f =>
        {
            var count = f["count"].Number;
            if (count < 1 || count != Math.Floor(count)) return "Number of Additional Receipts To Print must be a whole number, 1 or more.";
            return null;
        }, acceptText: original is null ? "Create (F8)" : "Update (F8)") { Owner = this };
        if (form.ShowDialog() != true) return;
        var receipt = new AdditionalReceiptPrinter
        {
            Id = original?.Id ?? Guid.NewGuid(), IsActive = form.Checked("active"), Name = form.Text("name"), PrinterName = form.Text("printer"),
            PrintFormat = form.Text("format"), PrintCount = (int)form["count"].Number, IsPrintAsToken = form.Checked("token"),
            IsPrintedWithInvoice = form.Checked("invoice"), IsPrintedWithEstimate = form.Checked("estimate"),
            IsPrintedWithAdvanceBooking = form.Checked("booking"),
        };
        string? why;
        try { why = _store.SaveAdditionalReceiptPrinter(receipt, original); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(this, Title, ex.Message); return; }
        if (why is not null) { MessageWindow.ShowWarning(this, Title, why); return; }
        Show(receipt);
    }

    private string? PickFormat(string current)
    {
        var formats = _store.Reports.Reports.Where(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false })
            .OrderBy(r => r.Name).Select(r => new NameRow(r.Name)).ToList();
        var picker = new PickerWindow("Select Format", [new ReportColumn("Name", "Name", 330)], formats, o => ((NameRow)o).Name, current) { Owner = this };
        return picker.ShowDialog() == true ? picker.SelectedName : null;
    }

    private void Delete()
    {
        if (Selected is not { } receipt) return;
        if (!MessageWindow.Confirm(this, "Confirm", "Are you sure you want to delete the selected record?")) return;
        try { _store.DeleteAdditionalReceiptPrinter(receipt); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(this, Title, ex.Message); return; }
        Show();
    }

    protected override void Accept() => DialogResult = true;
}
