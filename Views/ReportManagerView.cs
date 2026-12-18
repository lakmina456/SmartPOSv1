using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>A row of the Report Manager list: the report and its Report Format picture for "Show Images".</summary>
public sealed class ReportRow(ReportDefinition report)
{
    public ReportDefinition Report { get; } = report;
    public string Name => Report.Name;
    public string Description => Report.Description;
    public string SearchCode => Report.SearchCode;
    public string HotKey => Report.HotKey;
    public string Format => Report.Format;
    public string LastRun => Report.LastRunText;
    public bool IsActive => Report.IsActive;

    public string Picture => Report.Format switch
    {
        "Sticker" => "pack://application:,,,/Assets/Toolbar/bp_designer.png",
        "Text" => "pack://application:,,,/Assets/Toolbar/rp_txt.png",
        "Laser" => "pack://application:,,,/Assets/Toolbar/rp_pdf.png",
        "Roll" => "pack://application:,,,/Assets/Toolbar/rp_preview_print.png",
        _ => "pack://application:,,,/Assets/Toolbar/rp_excel.png",
    };
}

/// <summary>
/// Set-Up > Reports, the Report Manager (14_Reports/0097 to 0100, 15_XML4_Invoice_Format_Test/0115, 0127, 0237).
/// Tile groups as measured on 0097 (4 | 1 | 2 | 4 | 2 | 1 | 2): New, Modify, Delete, Clone | Run | Export, Import |
/// New Group, Modify Group, Remove Group, Remove Reports From Group (greyed while "All" is selected) | Activate,
/// Deactivate | New Script Report | Reload System Reports, Linked Folders; "?" at the right.
/// At the left the "Report Def Groups" tree: All and the 27 groups. Filters: Show Inactive Reports Also, Show All
/// Reports Under report group, Show Only Text Reports, Show Only Laser Printer Reports, Show Images. The list (Name,
/// Description, Search Code, Hot Key, Report Format, Last Run Date) shows 27 reports a page, with Previous Page /
/// Next Page and `Showing "27" Records` under it; a search looks through every page and shows "Total Records : n".
/// Enter or double-click runs the report; a report's Hot Key runs it from this page.
/// The same page, narrowed to one group and showing Name / Description only, is the Report Navigator picker
/// (16_Barcode_Printing/0137). Built in code, so it has no XAML file.
/// </summary>
public sealed class ReportManagerView : RecordManagerView
{
    private const int PageSize = 27;
    private const string AllGroups = "All";
    private readonly TreeView _tree = new() { BorderThickness = new Thickness(0) };
    private readonly CheckBox _inactive, _underGroup, _textOnly, _laserOnly, _images;
    private readonly DataGridColumn _pictureColumn;
    private readonly TextBlock _previous, _next;
    private readonly SetUpContext? _context;
    private int _page;
    private string _group;

    public ReportManagerView(StoreData store, SetUpContext? context = null, bool isPicker = false, string? group = null)
        : base(store, isPicker, lines: isPicker ? 1 : 4)
    {
        _context = context;
        _group = group ?? AllGroups;
        // Rows grow with their text, up to four lines (0097).
        Grid.RowHeight = double.NaN;
        Grid.MinRowHeight = isPicker ? 22 : 32;
        if (isPicker) Grid.FontSize = 12;

        if (!isPicker)
        {
            AddTile("im_add", "New Report (Insert)", (_, _) => Add());
            AddTile("sim_edit", "Modify Report", (_, _) => { if (SelectedReport is { } r) Modify(r); }, needsRow: true);
            AddTile("sim_delete", "Delete Report (Delete)", (_, _) => { if (Selected is { } r) Delete(r); }, needsRow: true);
            AddTile("rp_clone", "Clone Report", (_, _) => Clone(), needsRow: true);
            AddGap();
            AddTile("rp_run", "Run Report (Enter)", (_, _) => { if (Selected is { } r) Open(r); }, enabled: row => row is ReportRow { IsActive: true });
            AddGap();
            AddTile("rp_export", "Export Report", (_, _) => Export(), needsRow: true);
            AddTile("rp_import", "Import Report", (_, _) => Import());
            AddGap();
            AddTile("rp_group_new", "New Report Group", (_, _) => EditGroup(null));
            _modifyGroup = AddTile("rp_group_edit", "Modify Report Group", (_, _) => EditGroup(SelectedGroup));
            _removeGroup = AddTile("rp_group_remove", "Remove Report Group", (_, _) => RemoveGroup());
            _removeFromGroup = AddTile("rp_remove_from_group", "Remove Reports From Group", (_, _) => RemoveFromGroup());
            AddGap();
            AddTile("rp_activate", "Activate Report", (_, _) => SetActive(true), enabled: row => row is ReportRow { IsActive: false });
            AddTile("rp_deactivate", "Deactivate Report", (_, _) => SetActive(false), enabled: row => row is ReportRow { IsActive: true });
            AddGap();
            AddTile("rp_script", "New Script Report", NotBuilt_Click);
            AddGap();
            AddTile("rp_reload", "Reload System Reports", (_, _) => ReloadSystem());
            AddTile("rp_linked", "Linked Folders", NotBuilt_Click);
        }

        // ----- Report Def Groups -----
        var pane = new DockPanel();
        var header = new TextBlock { Text = "Report Def Groups", FontWeight = FontWeights.Bold, Margin = new Thickness(4, 3, 0, 3) };
        DockPanel.SetDock(header, Dock.Top);
        pane.Children.Add(header);
        pane.Children.Add(_tree);
        _tree.SelectedItemChanged += (_, _) =>
        {
            if (_tree.SelectedItem is TreeViewItem { Tag: string name } && name != _group)
            {
                _group = name;
                _page = 0;
                UpdateGroupTiles();
                Reload();
            }
        };
        LeftPane.Width = isPicker ? 150 : 210;
        LeftPane.Child = pane;
        LeftPane.Visibility = Visibility.Visible;

        // ----- filters -----
        var row1 = AddFilterRow();
        _inactive = AddCheck(row1, "Show Inactive Reports Also", left: 4);
        _underGroup = AddCheck(row1, "Show All Reports Under report group", isChecked: true);
        var row2 = AddFilterRow();
        _textOnly = AddCheck(row2, "Show Only Text Reports", left: 4);
        _laserOnly = AddCheck(row2, "Show Only Laser Printer Reports");
        _images = AddCheck(row2, "Show Images");
        _images.Click += (_, _) => _pictureColumn!.Visibility = _images.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

        // ----- list (widths measured on 0097) -----
        _pictureColumn = AddImageColumn("Picture", 50);
        _pictureColumn.Visibility = Visibility.Collapsed;
        AddColumn("Name", "Name", isPicker ? 190 : 230);
        AddColumn("Description", "Description", isPicker ? 220 : 300);
        if (!isPicker)
        {
            AddColumn("Search Code", "SearchCode", 120);
            AddColumn("Hot Key", "HotKey", 110);
            AddColumn("Report Format", "Format", 130);
            AddColumn("Last Run Date", "LastRun", 210);
            Grid.FontSize = 16;
        }

        // ----- Previous Page / Next Page under the list -----
        _previous = PageLink("Previous Page", () => Turn(-1));
        _next = PageLink("Next Page", () => Turn(1));
        Body.Children.Remove(RecordsText);
        var footer = new DockPanel { Margin = new Thickness(4, 0, 8, 0) };
        DockPanel.SetDock(_previous, Dock.Left);
        DockPanel.SetDock(_next, Dock.Right);
        footer.Children.Add(_previous);
        footer.Children.Add(_next);
        footer.Children.Add(RecordsText);
        DockPanel.SetDock(footer, Dock.Bottom);
        Body.Children.Insert(0, footer);

        BuildTree();
        UpdateGroupTiles();
        PreviewKeyDown += HotKey_PreviewKeyDown;
        Reload();
    }

    private readonly Button? _modifyGroup, _removeGroup, _removeFromGroup;

    protected override string Title => IsPicker ? "Report Navigator" : "Reports";

    public ReportDefinition? SelectedReport => (Selected as ReportRow)?.Report;
    private ReportCatalog Reports => Store.Reports;
    private ReportGroup? SelectedGroup => Reports.Groups.FirstOrDefault(g => string.Equals(g.Name, _group, StringComparison.OrdinalIgnoreCase));

    protected override string HelpText => IsPicker
        ? base.HelpText
        : "Insert : New Report\nEnter : Run Report\nDelete : Delete Report\nCtrl+F : Search\nF3 : Next match\nA report's Hot Key runs it";

    // ================= Data =================

    private IEnumerable<ReportDefinition> Filtered()
    {
        var reports = Reports.Reports.AsEnumerable();
        if (_group != AllGroups)
        {
            reports = _underGroup.IsChecked == true
                ? reports.Where(r => r.Groups.Contains(_group))
                : reports.Where(r => r.Groups.Count == 1 && r.Groups.Contains(_group));
        }
        else if (_underGroup.IsChecked != true)
        {
            reports = reports.Where(r => r.Groups.Count == 0);
        }
        if (_inactive.IsChecked != true || IsPicker) reports = reports.Where(r => r.IsActive);
        if (_textOnly.IsChecked == true) reports = reports.Where(r => r.IsText);
        if (_laserOnly.IsChecked == true) reports = reports.Where(r => r.IsLaser);
        return reports;
    }

    protected override IEnumerable<object> LoadRows()
    {
        var all = Filtered().Select(r => new ReportRow(r)).ToList();
        // A search looks through every page; otherwise one page of 27.
        if (SearchTerm.Length > 0 || IsPicker)
        {
            UpdatePaging(all.Count, showAll: true);
            return all;
        }
        var pages = Math.Max(1, (all.Count + PageSize - 1) / PageSize);
        _page = Math.Clamp(_page, 0, pages - 1);
        UpdatePaging(all.Count, showAll: false);
        return all.Skip(_page * PageSize).Take(PageSize);
    }

    protected override string RecordsCaption(int count) =>
        SearchTerm.Length > 0 || IsPicker ? $"Total Records : {count}" : $"Showing \"{count}\" Records";

    protected override string SearchTextOf(object row) =>
        row is ReportRow r ? $"{r.Name} {r.Description} {r.SearchCode}" : "";

    protected override string? CannotPick(object row) =>
        row is ReportRow { IsActive: false } ? "This report is not active." : null;

    protected override void ResetFilters()
    {
        _inactive.IsChecked = _textOnly.IsChecked = _laserOnly.IsChecked = false;
        _underGroup.IsChecked = true;
        _page = 0;
    }

    protected override void FilterChanged()
    {
        _page = 0;
        base.FilterChanged();
    }

    public override void Refresh()
    {
        BuildTree();
        base.Refresh();
    }

    public void SelectReport(string name) => SelectWhere(r => r is ReportRow row && string.Equals(row.Name, name, StringComparison.OrdinalIgnoreCase));

    private void UpdatePaging(int total, bool showAll)
    {
        var more = !showAll && (_page + 1) * PageSize < total;
        _previous.Visibility = !showAll && _page > 0 ? Visibility.Visible : Visibility.Hidden;
        _next.Visibility = more ? Visibility.Visible : Visibility.Hidden;
    }

    private void Turn(int step)
    {
        _page += step;
        Reload();
        FocusList();
    }

    private void BuildTree()
    {
        var keep = _group;
        _tree.Items.Clear();
        var root = TreeNode(AllGroups);
        root.IsExpanded = true;
        _tree.Items.Add(root);
        foreach (var group in Reports.Groups.OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase))
            root.Items.Add(TreeNode(group.Name));
        var select = root.Items.OfType<TreeViewItem>().FirstOrDefault(i => string.Equals((string)i.Tag, keep, StringComparison.OrdinalIgnoreCase)) ?? root;
        _group = (string)select.Tag;
        select.IsSelected = true;
    }

    private static TreeViewItem TreeNode(string name)
    {
        var icon = new Image { Width = 16, Height = 16, Margin = new Thickness(0, 0, 4, 0), Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Toolbar/sd_folder.png")) };
        var header = new StackPanel { Orientation = Orientation.Horizontal };
        header.Children.Add(icon);
        header.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center });
        var item = new TreeViewItem { Header = header, Tag = name };
        item.Selected += (_, e) =>
        {
            if (e.OriginalSource == item) icon.Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Toolbar/sd_folder_open.png"));
        };
        item.Unselected += (_, e) =>
        {
            if (e.OriginalSource == item) icon.Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Toolbar/sd_folder.png"));
        };
        return item;
    }

    private void UpdateGroupTiles()
    {
        var isGroup = _group != AllGroups;
        if (_modifyGroup is not null) _modifyGroup.IsEnabled = isGroup;
        if (_removeGroup is not null) _removeGroup.IsEnabled = isGroup;
        if (_removeFromGroup is not null) _removeFromGroup.IsEnabled = isGroup;
    }

    // ================= Tiles =================

    /// <summary>Enter / double-click / Run: Set Parameter Values (0101) or Choose Report Action (0132).</summary>
    protected override void Open(object row)
    {
        if (row is not ReportRow { Report: var report }) return;
        if (!report.IsActive)
        {
            MessageWindow.ShowWarning(Owner, Title, "This report is not active. Activate it to run it.");
            return;
        }
        ReportRunner.Run(Owner, Store, report, _context?.Register ?? Register);
        Reload(Selected);
    }

    protected override void Add()
    {
        if (IsPicker) return;
        var report = new ReportDefinition { Name = "", Kind = ReportKind.Table };
        if (_group != AllGroups) report.Groups.Add(_group);
        if (new ModifyReportWindow(Store, report, isNew: true) { Owner = Owner }.ShowDialog() != true) return;
        Reports.Reports.Add(report);
        Store.PersistReport(report);
        Reload();
        SelectReport(report.Name);
        FocusList();
    }

    private void Modify(ReportDefinition report)
    {
        if (new ModifyReportWindow(Store, report, isNew: false) { Owner = Owner }.ShowDialog() != true) return;
        Store.PersistReport(report);
        Reload(Selected);
        SelectReport(report.Name);
    }

    protected override void Delete(object row)
    {
        if (IsPicker || row is not ReportRow { Report: var report }) return;
        var note = report.IsSystem ? "\nReload System Reports brings it back." : "";
        if (!MessageWindow.Confirm(Owner, Title, $"Delete the report \"{report.Name}\"?{note}")) return;
        Reports.Reports.Remove(report);
        Store.PersistDeleteReport(report.Name);
        Reload();
        FocusList();
    }

    /// <summary>Clone Report (0115): the copy is listed right after the report and selected.</summary>
    private void Clone()
    {
        if (SelectedReport is not { } report) return;
        var copy = Reports.Clone(report);
        Store.PersistReport(copy);
        Reload();
        if (!Rows.OfType<ReportRow>().Any(r => r.Report == copy))
        {
            // The copy may sit on the next page.
            _page = Filtered().ToList().IndexOf(copy) / PageSize;
            Reload();
        }
        SelectReport(copy.Name);
        FocusList();
    }

    private void Export()
    {
        if (SelectedReport is not { } report) return;
        var dialog = new SaveFileDialog { Title = "Export Report", FileName = $"{report.Name}.xml", Filter = "SmartPOS report (*.xml)|*.xml" };
        if (dialog.ShowDialog(Owner) != true) return;
        try
        {
            ReportCatalog.Export(report, dialog.FileName);
            MessageWindow.ShowInfo(Owner, Title, $"\"{report.Name}\" was exported to {dialog.FileName}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(Owner, Title, $"The file could not be written: {ex.Message}");
        }
    }

    private void Import()
    {
        var dialog = new OpenFileDialog { Title = "Import Report", Filter = "SmartPOS report (*.xml)|*.xml" };
        if (dialog.ShowDialog(Owner) != true) return;
        try
        {
            var report = Reports.Import(dialog.FileName);
            Store.PersistReportCatalog();
            BuildTree();
            Reload();
            SelectReport(report.Name);
            MessageWindow.ShowInfo(Owner, Title, $"\"{report.Name}\" was imported.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or LayoutException)
        {
            MessageWindow.ShowWarning(Owner, Title, $"The report could not be imported. {ex.Message}");
        }
    }

    private void EditGroup(ReportGroup? group)
    {
        var fields = new[]
        {
            new FormField("Name", group?.Name ?? "", required: true),
            new FormField("Description", group?.Description ?? ""),
        };
        string? Validate(IReadOnlyList<FormField> f)
        {
            var name = f[0].Value.Trim();
            if (name.Equals(AllGroups, StringComparison.OrdinalIgnoreCase)) return "\"All\" cannot be used as a group name.";
            return Reports.Groups.Any(g => g != group && string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase))
                ? $"A report group named \"{name}\" already exists." : null;
        }
        var form = new FieldFormWindow(group is null ? "New Report Group" : "Modify Report Group", fields, validate: Validate) { Owner = Owner };
        if (form.ShowDialog() != true) return;
        var newName = fields[0].Value.Trim();
        if (group is null)
        {
            Reports.Groups.Add(new ReportGroup { Name = newName, Description = fields[1].Value.Trim() });
        }
        else
        {
            foreach (var report in Reports.Reports.Where(r => r.Groups.Remove(group.Name))) report.Groups.Add(newName);
            group.Name = newName;
            group.Description = fields[1].Value.Trim();
        }
        Store.PersistReportCatalog();
        _group = newName;
        BuildTree();
        Reload();
    }

    private void RemoveGroup()
    {
        if (SelectedGroup is not { } group) return;
        var count = Reports.Reports.Count(r => r.Groups.Contains(group.Name));
        if (!MessageWindow.Confirm(Owner, Title, $"Remove the report group \"{group.Name}\"? Its {count} report(s) stay under All.")) return;
        foreach (var report in Reports.Reports) report.Groups.Remove(group.Name);
        Reports.Groups.Remove(group);
        Store.PersistReportCatalog();
        _group = AllGroups;
        BuildTree();
        Reload();
    }

    private void RemoveFromGroup()
    {
        if (_group == AllGroups || SelectedReport is not { } report) return;
        if (!MessageWindow.Confirm(Owner, Title, $"Remove \"{report.Name}\" from the group \"{_group}\"? The report stays under All.")) return;
        report.Groups.Remove(_group);
        Store.PersistReport(report);
        Reload();
    }

    private void SetActive(bool active)
    {
        if (SelectedReport is not { } report) return;
        report.IsActive = active;
        Store.PersistReport(report);
        Reload(Selected);
        if (!active && _inactive.IsChecked != true)
            MessageWindow.ShowInfo(Owner, Title, $"\"{report.Name}\" is deactivated. Tick \"Show Inactive Reports Also\" to see it.");
    }

    private void ReloadSystem()
    {
        if (!MessageWindow.Confirm(Owner, Title, "Reload the system reports? Deleted system reports come back; your own reports and changes stay.")) return;
        var added = Reports.ReloadSystemReports();
        if (added > 0) Store.PersistReportCatalog();
        BuildTree();
        Reload();
        MessageWindow.ShowInfo(Owner, Title, added == 0 ? "All system reports are already here." : $"{added} system report(s) reloaded.");
    }

    private void HotKey_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (IsPicker || Keyboard.Modifiers != (ModifierKeys.Control | ModifierKeys.Shift)) return;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key < Key.F1 || key > Key.F12) return;
        var text = $"Ctrl+Shift+{key}";
        if (Reports.Reports.FirstOrDefault(r => r.IsActive && string.Equals(r.HotKey, text, StringComparison.OrdinalIgnoreCase)) is not { } report) return;
        e.Handled = true;
        ReportRunner.Run(Owner, Store, report, _context?.Register ?? Register);
        Reload(Selected);
    }

    private static TextBlock PageLink(string text, Action click)
    {
        var link = new Hyperlink(new Run(text));
        link.Click += (_, _) => click();
        return new TextBlock(link) { Margin = new Thickness(0, 4, 0, 6), Visibility = Visibility.Hidden };
    }
}

/// <summary>
/// Report Navigator (16_Barcode_Printing/0137): picks a report of one group, the sticker design of a Sticker Sheet
/// Setting. OK (F8 / Enter) and Cancel.
/// </summary>
public sealed class ReportNavigatorWindow : ManagerHostWindow
{
    private readonly ReportManagerView _view;

    public ReportNavigatorWindow(StoreData store, string group, string? current)
        : this(new ReportManagerView(store, isPicker: true, group: group), current) { }

    private ReportNavigatorWindow(ReportManagerView view, string? current) : base(view, "Report Navigator", 640, 420, isPicker: true)
    {
        _view = view;
        if (current is not null) Loaded += (_, _) => _view.SelectReport(current);
    }

    public ReportDefinition? SelectedReport => _view.SelectedReport;
}
