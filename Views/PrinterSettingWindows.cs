using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Manage Printer Setting (live original, STEP0 bl_printer_setting_picker.png; tutorials D114, D565, D602): the printer settings on the
/// left and the Document Type / Report Format of the selected one on the right, 15 rows to a page. Opened from Edit Business
/// Location, where OK picks the selected setting. A system setting (Default_Laser, Default_Text) cannot be changed.
/// </summary>
public sealed class PrinterSettingWindow : DialogBase
{
    private const int PageSize = 15;
    private readonly StoreData _store;
    private readonly BusinessLocation? _location;
    private readonly SidePane _left = new("", search: true, tiles: true, cellPoints: 15.75f);
    private readonly DataGrid _rightGrid = new() { HeadersVisibility = DataGridHeadersVisibility.Column, SelectionMode = DataGridSelectionMode.Extended };
    private AutoGrid _rightAuto = null!;
    private readonly TextBox _rightSearch = new() { Width = 120, Height = 18 };
    private readonly TextBlock _showing = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 6) };
    private readonly TextBlock _nextPage = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 2) };
    private int _page;

    public PrinterSettingWindow(StoreData store, BusinessLocation? location, string? current)
    {
        _store = store;
        _location = location;
        Title = "Manage Printer Setting";
        Width = 800;
        Height = 585;
        SizeToContent = SizeToContent.Manual;

        // The list sizer takes fixed widths in screen pixels, so scale them (at 150% they came out a third too narrow).
        var scale = System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleX;
        _left.Column("Name", nameof(PrinterSetting.Name), fixedWidth: (int)(132 * scale));
        _left.Column("Is System", nameof(PrinterSetting.IsSystemText), fixedWidth: (int)(122 * scale));
        _left.Grid.SelectionChanged += (_, _) => { _page = 0; ShowFormats(); };
        _left.Tile("im_add", "Add Printer Setting", (_, _) => AddOrEdit(null));
        _left.Tile("sim_edit", "Edit Printer Setting", (_, _) => AddOrEdit(Selected));
        _left.Tile("sim_delete", "Delete Printer Setting", (_, _) => Delete());
        _left.Tile("sim_clone", "Clone Printer Setting", (_, _) => Clone());
        _left.Tile("ps_locations", "Show All Business Location", (_, _) => ShowLocations());

        _rightGrid.SetResourceReference(StyleProperty, "HdListGrid");
        _rightAuto = new AutoGrid(_rightGrid, 15.75f);
        _rightGrid.MouseDoubleClick += (_, _) => EditFormat();
        _rightGrid.PreviewKeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; EditFormat(); } };

        var tiles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        foreach (var (icon, tip, click) in new (string, string, Action)[]
        {
            ("ps_edit_format", "Edit Report Format", EditFormat), ("ps_copy_selected", "Copy Selected To", () => CopyTo(selectedOnly: true)),
            ("ps_copy_all", "Copy All To", () => CopyTo(selectedOnly: false)), ("ps_clear", "Clear Report Format", Clear),
            ("ps_reset_selected", "Reset Selected To Factory", () => Reset(selectedOnly: true)),
            ("ps_reset_all", "Reset All To Factory", () => Reset(selectedOnly: false)),
        })
        {
            var tile = FormBits.Tile(icon, tip, (_, _) => click());
            if (icon == "ps_reset_selected") tile.Margin = new Thickness(24, 0, 3, 0);
            tiles.Children.Add(tile);
        }

        _rightSearch.SetResourceReference(StyleProperty, "FormBox");
        _rightSearch.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _page = 0; ShowFormats(); } };
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(4) };
        searchRow.Children.Add(_rightSearch);
        foreach (var (text, width, clear) in new[] { ("Search", 44.0, false), ("!", 14.0, true) })
        {
            var b = new Button { Content = text, Width = width, Margin = new Thickness(3, 0, 0, 0) };
            b.SetResourceReference(StyleProperty, "WinButton");
            b.Click += (_, _) => { if (clear) _rightSearch.Text = ""; _page = 0; ShowFormats(); };
            searchRow.Children.Add(b);
        }
        var link = new Hyperlink(new Run("Next Page")) { FontWeight = FontWeights.Bold };
        link.Click += (_, _) => { _page++; ShowFormats(); };
        _nextPage.Inlines.Add(link);

        var right = new DockPanel();
        DockPanel.SetDock(tiles, Dock.Top);
        DockPanel.SetDock(searchRow, Dock.Top);
        DockPanel.SetDock(_showing, Dock.Bottom);
        DockPanel.SetDock(_nextPage, Dock.Bottom);
        right.Children.Add(tiles);
        right.Children.Add(searchRow);
        right.Children.Add(_showing);
        right.Children.Add(_nextPage);
        right.Children.Add(_rightGrid);

        var ok = FormBits.Green("OK", 64, Accept_Click);
        var cancel = FormBits.Green("Cancel", 64, (_, _) => { }, cancel: true);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 4, 4) };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(262) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(right, 1);
        body.Children.Add(_left.Root);
        body.Children.Add(right);
        var root = new DockPanel { Margin = new Thickness(6) };
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(body);
        Content = root;

        ShowSettings(_store.PrinterSettings.FirstOrDefault(s => s.Name == current));
        Loaded += (_, _) => _left.Grid.Focus();
    }

    /// <summary>Name of the picked setting after OK.</summary>
    public string? SelectedName { get; private set; }

    private PrinterSetting? Selected => _left.Grid.SelectedItem as PrinterSetting;

    private void ShowSettings(PrinterSetting? keep)
    {
        _left.Show(_store.PrinterSettings.ToList(), o => ((PrinterSetting)o).Name);
        if (keep is not null) _left.Grid.SelectedItem = keep;
    }

    private void ShowFormats()
    {
        var term = _rightSearch.Text.Trim();
        var rows = (Selected?.Formats.Select(f => new PrinterFormatRow(f.Key, f.Value)) ?? [])
            .Where(r => term.Length == 0 || r.DocumentType.Contains(term, StringComparison.OrdinalIgnoreCase)
                || r.ReportFormat.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.DocumentType, StringComparer.OrdinalIgnoreCase).ToList();
        var pages = Math.Max(1, (rows.Count + PageSize - 1) / PageSize);
        if (_page >= pages) _page = 0;
        var shown = rows.Skip(_page * PageSize).Take(PageSize).ToList();
        _rightAuto.Show([new AutoColumn("Document Type", nameof(PrinterFormatRow.DocumentType), Sorted: System.ComponentModel.ListSortDirection.Ascending),
                         new AutoColumn("Report Format", nameof(PrinterFormatRow.ReportFormat), Fill: true)], shown, null);
        _rightGrid.SelectedIndex = shown.Count > 0 ? 0 : -1;
        _nextPage.Visibility = pages > 1 ? Visibility.Visible : Visibility.Collapsed;
        _showing.Text = $"Showing \"{shown.Count}\" Records";
    }

    private IReadOnlyList<string> SelectedTypes => _rightGrid.SelectedItems.OfType<PrinterFormatRow>().Select(r => r.DocumentType).ToList();

    private bool Try(Action change)
    {
        try { change(); return true; }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(this, Title, ex.Message); return false; }
    }

    private void AddOrEdit(PrinterSetting? original)
    {
        if (original is { IsSystem: true })
        {
            MessageWindow.ShowInfo(this, "Information", "You cannot modify a System Printer Setting.");
            return;
        }
        var name = new FormField("Name", original?.Name ?? "", required: true);
        var form = new FieldFormWindow(original is null ? "Add Printer Setting" : "Edit Printer Setting", [name]) { Owner = this };
        if (form.ShowDialog() != true) return;
        string? why = null;
        if (!Try(() => why = _store.SavePrinterSetting(original, name.Value))) return;
        if (why is not null) { MessageWindow.ShowWarning(this, Title, why); return; }
        ShowSettings(_store.PrinterSettings.FirstOrDefault(s => s.Name == name.Value.Trim()));
    }

    private void Delete()
    {
        if (Selected is not { } setting) return;
        if (setting.IsSystem) { MessageWindow.ShowInfo(this, "Information", "You cannot delete a System Printer Setting."); return; }
        if (!MessageWindow.Confirm(this, "Confirm", "Are you sure you want to delete the selected record?")) return;
        string? why = null;
        if (!Try(() => why = _store.DeletePrinterSetting(setting))) return;
        if (why is not null) { MessageWindow.ShowWarning(this, Title, why); return; }
        ShowSettings(null);
    }

    private void Clone()
    {
        if (Selected is not { } setting) return;
        PrinterSetting? copy = null;
        if (Try(() => copy = _store.ClonePrinterSetting(setting))) ShowSettings(copy);
    }

    private void ShowLocations()
    {
        if (Selected is not { } setting) return;
        var names = _store.LocationsUsing(setting).Select(l => new NameRow(l.ShopName)).ToList();
        new PickerWindow("Business Locations", [new ReportColumn("Business Location Name", "Name", 260)], names, o => ((NameRow)o).Name, null) { Owner = this }.ShowDialog();
    }

    private void EditFormat()
    {
        if (Selected is not { } setting || _rightGrid.SelectedItem is not PrinterFormatRow row) return;
        if (PrinterSettingActions.EditFormat(this, _store, setting, row.DocumentType, _location) is { } now)
        {
            ShowSettings(now);
        }
    }

    private void CopyTo(bool selectedOnly)
    {
        if (Selected is not { } from) return;
        var types = selectedOnly ? SelectedTypes : from.Formats.Keys.ToList();
        if (types.Count == 0) return;
        var targets = _store.PrinterSettings.Where(s => !s.IsSystem && !ReferenceEquals(s, from)).ToList();
        if (targets.Count == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "There is no other printer setting to copy to. You cannot copy report format to a System Printer Setting.");
            return;
        }
        var picker = new PickerWindow("Select Printer Setting", [new ReportColumn("Printer Setting", nameof(PrinterSetting.Name), 300)], targets,
            o => ((PrinterSetting)o).Name, null) { Owner = this };
        if (picker.ShowDialog() != true || targets.FirstOrDefault(t => t.Name == picker.SelectedName) is not { } to) return;
        if (Try(() => _store.CopyReportFormats(from, types, to))) MessageWindow.ShowInfo(this, "Information", "Report format is copied.");
    }

    private void Clear()
    {
        if (Selected is not { } setting) return;
        if (setting.IsSystem) { MessageWindow.ShowInfo(this, "Information", "You cannot clear report format in System Printer Setting."); return; }
        var types = SelectedTypes;
        if (types.Count == 0 || !MessageWindow.Confirm(this, "Confirm", "Are you sure to clear \"Report Format\" for selected document type(s)?")) return;
        if (Try(() => _store.ClearReportFormats(setting, types))) ShowFormats();
    }

    private void Reset(bool selectedOnly)
    {
        if (Selected is not { } setting) return;
        if (setting.IsSystem) { MessageWindow.ShowInfo(this, "Information", "You cannot reset report format in System Printer Setting."); return; }
        var types = selectedOnly ? SelectedTypes : setting.Formats.Keys.ToList();
        if (types.Count == 0) return;
        var which = selectedOnly ? "selected document type(s)" : "all document types";
        if (!MessageWindow.Confirm(this, "Confirm", $"Are you sure to reset \"Report Format\" for {which}?")) return;
        if (Try(() => _store.ResetReportFormats(setting, types))) ShowFormats();
    }

    protected override void Accept()
    {
        if (Selected is not { } setting) return;
        SelectedName = setting.Name;
        DialogResult = true;
    }
}

/// <summary>Edit Report Format (live original, STEP0 bl_edit_report_format_267014.png): the document type and its report format.</summary>
public sealed class EditReportFormatWindow : DialogBase
{
    private readonly TextBox _format;

    public EditReportFormatWindow(StoreData store, string documentType, string format)
    {
        Title = "Edit Report Format";
        _format = FormBits.Box(360, format, readOnly: true);
        var dots = FormBits.Dots((_, _) =>
        {
            var picker = new PickerWindow("Select Format", [new ReportColumn("Name", "Name", 330)], PrinterSettingActions.FormatsFor(store, documentType),
                o => ((NameRow)o).Name, _format.Text) { Owner = this };
            if (picker.ShowDialog() == true && picker.SelectedName is { } name) _format.Text = name;
        });
        var type = FormBits.Label("Document Type :", 100);
        var typeValue = new TextBlock { Text = documentType, VerticalAlignment = VerticalAlignment.Center };
        var formatLabel = FormBits.Label("Report Format :", 100);
        var update = FormBits.Green("Update", 80, Accept_Click);
        var cancel = FormBits.Green("Cancel", 80, (_, _) => { }, cancel: true);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        buttons.Children.Add(update);
        buttons.Children.Add(cancel);
        var panel = new StackPanel { Margin = new Thickness(14, 12, 14, 12) };
        panel.Children.Add(FormBits.Line(type, typeValue));
        panel.Children.Add(FormBits.Line(formatLabel, _format, dots));
        panel.Children.Add(buttons);
        Content = panel;
        SizeToContent = SizeToContent.WidthAndHeight;
        Loaded += (_, _) => dots.Focus();
    }

    public string ReportFormat => _format.Text.Trim();

    protected override void Accept() => DialogResult = true;
}

public static class PrinterSettingActions
{
    /// <summary>
    /// Edit Report Format of one document type. A system setting is not changed: the original asks whether to create a new setting
    /// for the current business location instead. Gives the setting that is now shown (the new one), or null when nothing changed.
    /// </summary>
    public static PrinterSetting? EditFormat(Window owner, StoreData store, PrinterSetting setting, string documentType, BusinessLocation? location)
    {
        if (setting.IsSystem)
        {
            // The original shows this Yes / No question with the information icon (STEP0/bl_edit_report_format.png).
            var ask = new MessageWindow("Information",
                "You cannot modify report format in System Printer Setting.\nDo you want to create new setting for current business location ?",
                MessageKind.Info, ["Yes", "No"], 0) { Owner = owner };
            ask.ShowDialog();
            if (ask.Choice != 0) return null;
            try
            {
                setting = location is not null ? store.CreatePrinterSettingFor(location) : store.ClonePrinterSetting(setting);
            }
            catch (InvalidOperationException ex) { MessageWindow.ShowWarning(owner, "Edit Report Format", ex.Message); return null; }
        }
        var form = new EditReportFormatWindow(store, documentType, setting.FormatOf(documentType)) { Owner = owner };
        if (form.ShowDialog() == true)
        {
            try { store.SetReportFormat(setting, documentType, form.ReportFormat); }
            catch (InvalidOperationException ex) { MessageWindow.ShowWarning(owner, "Edit Report Format", ex.Message); }
        }
        return setting;
    }

    /// <summary>The report formats to pick from for a document type: the factory ones of the system settings and, for an invoice, the invoice reports.</summary>
    public static List<NameRow> FormatsFor(StoreData store, string documentType)
    {
        var names = PrinterSetting.SystemSettings().Select(s => s.FormatOf(documentType)).ToList();
        if (documentType == PrinterSetting.SalesInvoice)
            names.AddRange(store.Reports.Reports.Where(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false }).Select(r => r.Name));
        return names.Where(n => n.Length > 0).Distinct().OrderBy(n => n).Select(n => new NameRow(n)).ToList();
    }
}
