using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Manage Document Note (behaviour_map/11 021_pick_message.png): opened by Pick Message in Add New Cash Transfer, Pay
/// Now and Make Payment. About 655x433. Four tiles (Add, Edit, View, Delete), the search row at the right (Search, "!",
/// "->"), one "Note Text" column, "Total Records : N" and OK / Close. OK with no row shows Information "Please select
/// note."; double-click or Enter on a row picks it. The notes are the Set-Up > Document Notes list, so a note added here
/// shows there too. Built in code, so it has no XAML file.
/// </summary>
public sealed class DocumentNoteManagerWindow : DialogBase
{
    private const string Table = "document_notes";

    /// <summary>The Note Type of the table numbers and other notes a bill is held with; their list shows no other notes.</summary>
    public const string HoldNote = "Hold Note";

    private readonly StoreData _store;
    private readonly string _noteType;
    private readonly DataGrid _grid;
    private readonly TextBox _search;
    private readonly TextBlock _records;
    private List<SetUpRecord> _shown = [];

    /// <param name="noteType">Note Type given to a note added here (Set-Up > Document Notes keeps one per note).</param>
    public DocumentNoteManagerWindow(StoreData store, string noteType = "Sales Invoice")
    {
        _store = store;
        _noteType = noteType;
        Title = "Manage Document Note";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResize;
        Width = 655;
        Height = 433;

        var tiles = new StackPanel { Orientation = Orientation.Horizontal };
        tiles.Children.Add(Tile("im_add", "Add Document Note (Insert)", (_, _) => Edit(null)));
        tiles.Children.Add(Tile("sim_edit", "Edit Document Note", (_, _) => { if (Selected is { } r) Edit(r); }));
        tiles.Children.Add(Tile("sim_view", "View Document Note", (_, _) => { if (Selected is { } r) View(r); }));
        tiles.Children.Add(Tile("sim_delete", "Delete Document Note (Delete)", (_, _) => Delete()));

        _search = new TextBox { Width = 121, Height = 20, VerticalContentAlignment = VerticalAlignment.Center };
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Filter(); } };
        var searchRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 4, 4) };
        searchRow.Children.Add(_search);
        searchRow.Children.Add(SmallButton("Search", 63, "Search", (_, _) => Filter()));
        searchRow.Children.Add(SmallButton("!", 20, "Show all", (_, _) => { _search.Text = ""; Filter(); }));
        searchRow.Children.Add(SmallButton("->", 22, "Find next", (_, _) => FindNext()));

        _grid = new DataGrid { FontSize = 13, RowHeight = 24, ColumnHeaderHeight = 22 };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _grid.Columns.Add(new DataGridTextColumn
        {
            Header = "Note Text", Width = new DataGridLength(1, DataGridLengthUnitType.Star),
            Binding = new Binding("[NoteText]"), ElementStyle = (Style)FindResource("WrapCell"),
        });
        _grid.MouseDoubleClick += (_, _) => Accept();
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Insert) { e.Handled = true; Edit(null); }
            else if (e.Key == Key.Delete) { e.Handled = true; Delete(); }
        };

        _records = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 4) };
        var ok = new Button { Content = "OK", MinWidth = 79 };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var close = new Button { Content = "Close", MinWidth = 79, IsCancel = true };
        close.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 4, 6) };
        buttons.Children.Add(ok);
        buttons.Children.Add(close);
        var footer = new StackPanel();
        footer.Children.Add(_records);
        footer.Children.Add(buttons);

        var top = new StackPanel { Margin = new Thickness(4, 4, 0, 0) };
        top.Children.Add(tiles);
        top.Children.Add(searchRow);
        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(top);
        root.Children.Add(footer);
        root.Children.Add(_grid);
        Content = root;

        Filter();
        Loaded += (_, _) => FocusGrid(_grid);
    }

    /// <summary>Opens Manage Document Note over <paramref name="owner"/>; the picked note's text, or null.</summary>
    public static string? Pick(Window owner, StoreData store, string noteType = "Sales Invoice")
    {
        var window = new DocumentNoteManagerWindow(store, noteType) { Owner = owner };
        return window.ShowDialog() == true ? window.PickedNote : null;
    }

    /// <summary>Text of the picked note after OK.</summary>
    public string? PickedNote { get; private set; }

    private SetUpRecord? Selected
    {
        get
        {
            if (_grid.SelectedItem is SetUpRecord r) return r;
            MessageWindow.ShowInfo(this, "Information", "Please select note.");
            return null;
        }
    }

    private void Filter()
    {
        var q = _search.Text.Trim();
        _shown = _store.Table(Table).Where(r => _noteType != HoldNote || r.Text("NoteType") == HoldNote)
            .Where(r => q.Length == 0 || r.Text("NoteText").Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        _grid.ItemsSource = _shown;
        _grid.SelectedIndex = _shown.Count > 0 ? 0 : -1;
        _records.Text = $"Total Records : {_shown.Count}";
    }

    private void FindNext()
    {
        var q = _search.Text.Trim();
        if (q.Length == 0 || _shown.Count == 0) return;
        var start = Math.Max(_grid.SelectedIndex, -1);
        for (var i = 1; i <= _shown.Count; i++)
        {
            var row = _shown[(start + i) % _shown.Count];
            if (!row.Text("NoteText").Contains(q, StringComparison.OrdinalIgnoreCase)) continue;
            _grid.SelectedItem = row;
            _grid.ScrollIntoView(row);
            return;
        }
    }

    private void Edit(SetUpRecord? row)
    {
        var prompt = new TextPromptWindow(row is null ? "Add Document Note" : "Edit Document Note", "Note Text :", row?.Text("NoteText") ?? "") { Owner = this };
        if (prompt.ShowDialog() != true) return;
        if (prompt.Value.Length == 0)
        {
            MessageWindow.ShowInfo(this, "Information", "Please enter note text.");
            return;
        }
        if (row is null)
        {
            row = new SetUpRecord(Table);
            row["NoteType"] = _noteType;
            _store.Table(Table).Add(row);
        }
        row["NoteText"] = prompt.Value;
        _store.PersistTables(Table);
        Filter();
        _grid.SelectedItem = row;
        _grid.ScrollIntoView(row);
    }

    private void View(SetUpRecord row) =>
        MessageWindow.ShowInfo(this, "View Document Note", $"Note Type : {row.Text("NoteType")}\nNote Text : {row.Text("NoteText")}");

    private void Delete()
    {
        if (Selected is not { } row) return;
        if (!MessageWindow.Confirm(this, "Delete Document Note", "Do you want to delete the selected note?")) return;
        _store.Table(Table).Remove(row);
        _store.PersistTables(Table);
        Filter();
    }

    protected override void Accept()
    {
        if (_grid.SelectedItem is not SetUpRecord row)
        {
            MessageWindow.ShowInfo(this, "Information", "Please select note.");
            return;
        }
        PickedNote = row.Text("NoteText");
        DialogResult = true;
    }

    private static Button Tile(string icon, string tip, RoutedEventHandler click)
    {
        var tile = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = tip };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        System.Windows.Automation.AutomationProperties.SetName(tile, tip);
        tile.Click += click;
        return tile;
    }

    private static Button SmallButton(string text, double width, string tip, RoutedEventHandler click)
    {
        var b = new Button { Content = text, Width = width, Height = 20, Margin = new Thickness(4, 0, 0, 0), ToolTip = tip };
        b.SetResourceReference(StyleProperty, "PlainButton");
        b.Click += click;
        return b;
    }
}
