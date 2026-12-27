using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>What a tile of a <see cref="TablePageView"/> does.</summary>
public enum TileAction { Add, Edit, View, Delete, NotBuilt, Custom }

/// <summary>A tile of a list page: icon, tool tip and action (Custom runs <see cref="Run"/>).</summary>
public sealed record TableTile(string Icon, string ToolTip, TileAction Action, bool NeedsRow = false, int Strip = 1)
{
    public Action<TablePageView, SetUpRecord?>? Run { get; init; }
    public bool IsGap => Icon.Length == 0;
}

/// <summary>A list column and the form field behind it.</summary>
public sealed record TableColumn(string Header, string Key, CellKind Kind = CellKind.Text, string? Format = null)
{
    /// <summary>How the form edits the value; null keeps it out of the form.</summary>
    public DetailKind? Edit { get; init; } = DetailKind.Text;
    public bool InList { get; init; } = true;
    public bool Required { get; init; }
    public bool ReadOnly { get; init; }
    public IReadOnlyList<string> Options { get; init; } = [];
    public object? Default { get; init; }
    public double BoxWidth { get; init; } = 220;
    /// <summary>Works the value out instead of reading the row's field; such a column is not sortable.</summary>
    public Func<SetUpRecord, object?>? Value { get; init; }
}

/// <summary>A filter of a list page: radios of one group, or check boxes whose rows are OR-ed together.</summary>
public sealed record TableFilter(string Text, Func<SetUpRecord, bool>? Test, bool On = false, bool IsRadio = true, int Row = 0);

/// <summary>
/// Everything a <see cref="TablePageView"/> needs: the list's columns and form, its tiles and filters. The Set-Up
/// pages of folders 17, 18 and 20 that only keep a master list (Banks 0160, Bank Accounts 0164, Document Notes 0167,
/// Schedules 0210 and others) are built from one of these, so they share one tested shape.
/// </summary>
public sealed class TablePageSpec(string table, string title, string singular)
{
    public string TableName { get; } = table;
    public string Title { get; } = title;
    /// <summary>"Bank" of "Add Bank" / "Edit Bank".</summary>
    public string Singular { get; } = singular;
    public List<TableColumn> Columns { get; } = [];
    public List<TableTile> Tiles { get; } = [];
    public List<TableFilter> Filters { get; } = [];
    /// <summary>Key of a date column filtered by From / To with the given check text ("Show In Date Range").</summary>
    public (string Key, string CheckText)? DateRange { get; set; }
    /// <summary>Put before "From Date :" / "To Date :" ("Creation "), and the From date the page opens with (null: a month back).</summary>
    public (string Prefix, DateTime? From) DateRangeStyle { get; set; } = ("", null);
    /// <summary>"Show Deliveries of Date" with "Apply Delivery Date" and "On Exact Date": keys of the due date and of the
    /// row's exact-date flag. The date rows then come above the other filters, as on Advance Bookings.</summary>
    public (string DateKey, string ExactKey)? Deliveries { get; set; }
    /// <summary>Auto number: key and prefix ("PONumber", "SP-P").</summary>
    public (string Key, Func<StoreData, string> Prefix)? AutoNumber { get; set; }
    /// <summary>Rows come from here instead of the table (lists worked out from other data).</summary>
    public Func<StoreData, IEnumerable<SetUpRecord>>? Source { get; set; }
    public Func<SetUpRecord, string?>? Validate { get; set; }
    /// <summary>Why a row cannot be deleted, or null.</summary>
    public Func<SetUpRecord, string?>? CannotDelete { get; set; }
    /// <summary>"Showing "25" Records" with a Next Page link (0144, 0150, 0166): rows per page.</summary>
    public int PageSize { get; set; }
    /// <summary>Cell font and header height (null: as high as its captions need). Columns are sized to their content, the last
    /// one takes the free width, as on every list page of the original (0140 to 0157, 0216 to 0222).</summary>
    public (float CellPoints, int? HeaderHeight) AutoSize { get; set; } = (GridAutoSize.CellPoints, null);
    public string Help { get; set; } = "";
    /// <summary>Add / Edit / View with a form of the page's own (Add New Offer 0161); null result = cancelled.</summary>
    public Func<TablePageView, SetUpRecord, bool, SetUpRecord?>? CustomForm { get; set; }
    /// <summary>A line of text above the list ("Closing Balances as of date").</summary>
    public string Note { get; set; } = "";
    /// <summary>Text under the list in place of "Total Records" (Time Token's totals, 0218).</summary>
    public Func<IReadOnlyList<SetUpRecord>, string>? Caption { get; set; }
    /// <summary>Filled into a new row before its form opens (the left pane's object type, 0215).</summary>
    public Action<TablePageView, SetUpRecord>? OnNew { get; set; }

    public TablePageSpec Col(string header, string key, CellKind kind = CellKind.Text, string? format = null,
        DetailKind? edit = DetailKind.Text, bool required = false, IReadOnlyList<string>? options = null, object? def = null, bool readOnly = false)
    {
        if (kind == CellKind.Number && edit == DetailKind.Text) edit = DetailKind.Number;
        if (options is { Count: > 0 } && edit == DetailKind.Text) edit = DetailKind.Combo;
        Columns.Add(new(header, key, kind, format) { Edit = edit, Required = required, Options = options ?? [], Default = def, ReadOnly = readOnly });
        return this;
    }

    /// <summary>A form field that is not a list column.</summary>
    public TablePageSpec Field(string label, string key, DetailKind edit = DetailKind.Text, object? def = null, IReadOnlyList<string>? options = null)
    {
        Columns.Add(new(label, key) { Edit = edit, InList = false, Default = def, Options = options ?? [] });
        return this;
    }

    public TablePageSpec Std(string? extraVerb = null)
    {
        Tiles.Add(new("im_add", $"Add {Singular} (Insert)", TileAction.Add));
        Tiles.Add(new("sim_edit", $"Edit {Singular}", TileAction.Edit, true));
        Tiles.Add(new("sim_view", $"View {Singular} (Enter)", TileAction.View, true));
        Tiles.Add(new("sim_delete", $"Delete {Singular} (Delete)", TileAction.Delete, true));
        return this;
    }

    public TablePageSpec Tile(string icon, string tip, TileAction action = TileAction.NotBuilt, bool needsRow = false,
        Action<TablePageView, SetUpRecord?>? run = null, int strip = 1)
    {
        Tiles.Add(new(icon, tip, run is null ? action : TileAction.Custom, needsRow, strip) { Run = run });
        return this;
    }

    public TablePageSpec Gap(int strip = 1)
    {
        Tiles.Add(new("", "", TileAction.NotBuilt, Strip: strip));
        return this;
    }

    public TablePageSpec Radio(string text, Func<SetUpRecord, bool>? test, bool on = false, int row = 0)
    {
        Filters.Add(new(text, test, on, true, row));
        return this;
    }

    public TablePageSpec Check(string text, Func<SetUpRecord, bool> test, bool on = false, int row = 0)
    {
        Filters.Add(new(text, test, on, false, row));
        return this;
    }
}

/// <summary>
/// A Set-Up list page built from a <see cref="TablePageSpec"/> on the shared <see cref="RecordManagerView"/> frame:
/// tiles, filters, search, the list and Add / Edit / View / Delete through a <see cref="DetailFormWindow"/>.
/// </summary>
public class TablePageView : RecordManagerView
{
    private readonly List<(TableFilter Filter, ToggleButtonHolder Box)> _filters = [];
    private DatePicker? _from, _to;
    private CheckBox? _inRange, _applyDue, _exactDue;
    private DatePicker? _due;

    public TablePageView(StoreData store, TablePageSpec spec, bool isPicker = false) : base(store, isPicker, spec.AutoSize.CellPoints)
    {
        Spec = spec;
        foreach (var tile in spec.Tiles)
        {
            if (tile.IsGap) { AddGap(tile.Strip); continue; }
            var t = tile;
            if (t.Icon.StartsWith("link:"))
            {
                // Access Requests (18/0209) has text links in place of tiles.
                var link = new Hyperlink(new Run(t.Icon[5..])) { ToolTip = t.ToolTip };
                link.Click += (_, _) => { if (t.NeedsRow && SelectedRecord is null) return; t.Run?.Invoke(this, SelectedRecord); Reload(Selected); };
                ToolRow.Children.Add(new TextBlock(link) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 12, 0), FontSize = 12 });
                continue;
            }
            RoutedEventHandler? click = t.Action switch
            {
                TileAction.Add => (_, _) => Add(),
                TileAction.Edit => (_, _) => { if (SelectedRecord is { } r) ShowForm(r, readOnly: false); },
                TileAction.View => (_, _) => { if (SelectedRecord is { } r) Open(r); },
                TileAction.Delete => (_, _) => { if (SelectedRecord is { } r) Delete(r); },
                TileAction.Custom => (_, _) => { t.Run!(this, SelectedRecord); Reload(Selected); },
                _ => null,
            };
            AddTile(t.Icon, t.ToolTip, click, t.NeedsRow, strip: t.Strip);
        }

        void AddFilters()
        {
            foreach (var group in spec.Filters.GroupBy(f => f.Row).OrderBy(g => g.Key))
            {
                var row = AddFilterRow();
                var first = true;
                foreach (var filter in group)
                {
                    var box = filter.IsRadio
                        ? new ToggleButtonHolder(AddRadio(row, "show", filter.Text, filter.On, left: first ? 14 : 0))
                        : new ToggleButtonHolder(AddCheck(row, filter.Text, filter.On, left: first ? 14 : 0));
                    _filters.Add((filter, box));
                    first = false;
                }
            }
        }
        if (spec.Deliveries is null) AddFilters();
        if (spec.DateRange is { } range)
        {
            var row = AddFilterRow();
            var (prefix, from) = spec.DateRangeStyle;
            AddLabel(row, $"{prefix}From Date :", left: 14);
            _from = AddDate(row, from ?? DateTime.Today.AddMonths(-1));
            AddLabel(row, $"{prefix}To Date :", left: 8);
            _to = AddDate(row, DateTime.Today);
            _inRange = AddCheck(row, range.CheckText, left: 8);
        }
        if (spec.Deliveries is not null)
        {
            var row = AddFilterRow();
            AddLabel(row, "Show Deliveries of Date :", left: 14);
            _due = AddDate(row, DateTime.Today);
            _applyDue = AddCheck(row, "Apply Delivery Date", left: 8);
            _exactDue = AddCheck(row, "On Exact Date", left: 8);
        }
        if (spec.Deliveries is not null) AddFilters();

        if (spec.Note.Length > 0) AddLabel(AddFilterRow(), spec.Note, left: 6);

        var listed = spec.Columns.Where(c => c.InList).ToList();
        HeaderHeight = spec.AutoSize.HeaderHeight;
        UseAutoColumns(listed.Select(c =>
            new AutoColumn(c.Header, $"[{c.Key}]", c.Format, c.Kind == CellKind.Number, Fill: c == listed[^1], Sortable: c.Value is null)
            {
                Value = c.Value is { } value ? row => value((SetUpRecord)row) : null,
            }).ToArray());

        if (spec.PageSize > 0) UsePages(spec.PageSize);
        Reload();
    }

    public TablePageSpec Spec { get; }
    public new StoreData Store => base.Store;
    public SetUpRecord? SelectedRecord => Selected as SetUpRecord;
    public new Window Owner => base.Owner;
    public BusinessLocation Location => CurrentLocation;

    /// <summary>A read-only list in its own window (Financial Account Ledger, Bank Reconciliation).</summary>
    public void ShowListPublic(string title, string heading, IReadOnlyList<ReportColumn> columns, System.Collections.IList rows) =>
        ShowList(title, heading, columns, rows);

    protected override string Title => Spec.Title;
    protected override string HelpText => Spec.Help.Length > 0 ? Spec.Help : base.HelpText;

    protected virtual IEnumerable<SetUpRecord> AllRecords() => Spec.Source?.Invoke(Store) ?? Store.Table(Spec.TableName);

    protected override IEnumerable<object> LoadRows()
    {
        IEnumerable<SetUpRecord> rows = AllRecords();
        foreach (var group in _filters.GroupBy(f => f.Filter.IsRadio))
        {
            if (group.Key)
            {
                var chosen = group.FirstOrDefault(f => f.Box.IsChecked);
                if (chosen.Filter?.Test is { } test) rows = rows.Where(test);
            }
            else
            {
                // Rows matching any ticked box; no box ticked shows every row (Cheques 0142 lists its cheque with none ticked).
                var on = group.Where(f => f.Box.IsChecked).Select(f => f.Filter.Test!).ToList();
                if (on.Count > 0) rows = rows.Where(r => on.Any(t => t(r)));
            }
        }
        if (Spec.DateRange is { } range && _inRange?.IsChecked == true)
        {
            var from = _from?.SelectedDate ?? DateTime.MinValue;
            var to = (_to?.SelectedDate ?? DateTime.MaxValue.Date).AddDays(1);
            rows = rows.Where(r => r.Date(range.Key) is { } d && d >= from && d < to);
        }
        if (Spec.Deliveries is { } due)
        {
            if (_applyDue?.IsChecked == true && _due?.SelectedDate is { } day) rows = rows.Where(r => r.Date(due.DateKey)?.Date == day.Date);
            if (_exactDue?.IsChecked == true) rows = rows.Where(r => r.Flag(due.ExactKey));
        }
        return rows;
    }

    protected override string RecordsCaption(int count) =>
        Spec.Caption is { } caption ? caption(Rows.Cast<SetUpRecord>().ToList()) : base.RecordsCaption(count);

    protected override string SearchTextOf(object row) =>
        string.Join(" ", Spec.Columns.Where(c => c.InList).Select(c => ((SetUpRecord)row).Text(c.Key)));

    protected override void ResetFilters()
    {
        foreach (var (filter, box) in _filters) box.IsChecked = filter.On;
        if (_inRange is not null) _inRange.IsChecked = false;
        if (_applyDue is not null) _applyDue.IsChecked = false;
        if (_exactDue is not null) _exactDue.IsChecked = false;
    }

    protected override void Add()
    {
        if (!Spec.Tiles.Any(t => t.Action == TileAction.Add)) return;
        var row = new SetUpRecord(Spec.TableName);
        foreach (var c in Spec.Columns.Where(c => c.Default is not null)) row[c.Key] = c.Default;
        if (Spec.AutoNumber is { } auto) row[auto.Key] = Store.NextNumber(Spec.TableName, auto.Prefix(Store), take: false);
        Spec.OnNew?.Invoke(this, row);
        ShowForm(row, readOnly: false, isNew: true);
    }

    protected override void Open(object row) => ShowForm((SetUpRecord)row, readOnly: true);

    /// <summary>The Add / Edit / View form: one field per column, in column order.</summary>
    public void ShowForm(SetUpRecord record, bool readOnly, bool isNew = false)
    {
        if (Spec.CustomForm is { } custom)
        {
            if (custom(this, record.Clone(), readOnly) is { } result && !readOnly) Save(record, result, isNew);
            return;
        }
        var verb = isNew ? "Add" : readOnly ? "View" : "Edit";
        var fields = Spec.Columns.Where(c => c.Edit is not null).Select(c => new DetailField(c.Key, c.Header, ValueOf(record, c), c.Edit!.Value)
        {
            Required = c.Required,
            ReadOnly = c.ReadOnly || (Spec.AutoNumber?.Key == c.Key),
            Options = c.Options,
            BoxWidth = c.Edit == DetailKind.Multiline ? 320 : c.BoxWidth,
        }).ToArray();
        var form = new DetailFormWindow($"{verb} {Spec.Singular}", [new DetailSection(null, 0, fields)], readOnly, validate: f =>
        {
            var draft = record.Clone();
            Fill(draft, f);
            return Spec.Validate?.Invoke(draft);
        }) { Owner = Owner };
        if (form.ShowDialog() != true || readOnly) return;
        var edited = record.Clone();
        Fill(edited, form);
        Save(record, edited, isNew);
    }

    public void Save(SetUpRecord record, SetUpRecord edited, bool isNew)
    {
        if (Spec.AutoNumber is { } auto && isNew) edited[auto.Key] = Store.NextNumber(Spec.TableName, auto.Prefix(Store));
        record.CopyFrom(edited);
        if (isNew) Store.Table(Spec.TableName).Add(record);
        Store.LogEvent(isNew ? "RECORD_ADD" : "RECORD_EDIT", $"{(isNew ? "Add" : "Edit")} {Spec.Singular}",
            $"{Spec.Singular} {record.Text(Spec.Columns.First(c => c.InList).Key)} {(isNew ? "added" : "changed")} in Set-Up > {Spec.Title}.");
        Reload(record);
    }

    private static string ValueOf(SetUpRecord record, TableColumn c) => c.Edit switch
    {
        DetailKind.Check => record.Flag(c.Key).ToString(),
        DetailKind.Password => "", // never shown back; left empty keeps the one saved
        DetailKind.Date => DetailField.DateText(record.Date(c.Key)),
        DetailKind.Number => record.Raw(c.Key) is null ? "" : record.Number(c.Key).ToString("0.##"),
        _ => record.Text(c.Key),
    };

    private void Fill(SetUpRecord target, DetailFormWindow form)
    {
        foreach (var c in Spec.Columns.Where(c => c.Edit is not null && !c.ReadOnly))
        {
            var field = form[c.Key];
            if (c.Edit == DetailKind.Password)
            {
                if (field.Value.Length > 0) EmailSender.SetPassword(target, field.Value);
                continue;
            }
            target[c.Key] = c.Edit switch
            {
                DetailKind.Check => (object)field.IsChecked,
                DetailKind.Number => (object)field.Number,
                DetailKind.Date => field.Date is { } d ? (object)(target.Date(c.Key) is { } old ? d.Add(old.TimeOfDay) : d) : null,
                _ => (object)field.Value.Trim(),
            };
        }
    }

    protected override void Delete(object row)
    {
        if (!Spec.Tiles.Any(t => t.Action == TileAction.Delete)) return;
        var record = (SetUpRecord)row;
        var name = record.Text(Spec.Columns.First(c => c.InList).Key);
        if (Spec.CannotDelete?.Invoke(record) is { } reason)
        {
            MessageWindow.ShowWarning(Owner, $"Delete {Spec.Singular}", reason);
            return;
        }
        if (!MessageWindow.Confirm(Owner, $"Delete {Spec.Singular}", $"Delete {Spec.Singular.ToLowerInvariant()} {name}?")) return;
        Store.Table(Spec.TableName).Remove(record);
        Store.LogEvent("RECORD_DELETE", $"Delete {Spec.Singular}", $"{Spec.Singular} {name} deleted in Set-Up > {Spec.Title}.");
        Reload();
    }
}

/// <summary>A radio button or check box seen the same way by the filter code.</summary>
public sealed class ToggleButtonHolder(System.Windows.Controls.Primitives.ToggleButton box)
{
    public bool IsChecked { get => box.IsChecked == true; set => box.IsChecked = value; }
}

/// <summary>A list page in its own window (the Settings managers: Email Setting 0187, user fields 0190-0194).</summary>
public sealed class TablePageWindow : ManagerHostWindow
{
    public TablePageWindow(StoreData store, TablePageSpec spec, double width = 820, double height = 520)
        : base(new TablePageView(store, spec), spec.Title, width, height, isPicker: false) { }

    public TablePageWindow(TablePageView view, double width, double height, bool isPicker)
        : base(view, view.Spec.Title, width, height, isPicker) => View = view;

    public TablePageView? View { get; }
}
