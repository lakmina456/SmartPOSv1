using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Access Rights (13_Business_Location_Employees/0096). Six tiles (three key tiles, three database tiles), then the
/// panes Login Groups | Logins over Computer Groups | Computers, Functionality Groups, Functionalities and Password,
/// then the search box and the rules list (Login, Login Group, Computer Name, Computer Group Name, Functionality
/// Name, Functionality Group Name, Access) with Total Records under it.
/// How a rule is made is not shown in the reference (a guess): pick a login or a login group, optionally a computer
/// or a computer group, then right-click functionalities and choose Allow or Deny (double-click or Space switches
/// one). A functionality denied for the login or group picked is shown in red, as one is in 0096. The tile names are
/// guesses taken from the "Access Rights - ..." functionalities listed in 0096.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class AccessRightsView : UserControl, ISetUpPage
{
    private readonly StoreData _store;
    private readonly ListBox _loginGroups, _computerGroups, _computers, _functionalityGroups, _functionalities;
    private readonly TreeView _logins;
    private readonly StackPanel _passwordPane;
    private readonly DataGrid _grid;
    private readonly TextBox _search;
    private readonly TextBlock _records;
    private List<AccessRight> _rows = [];
    private bool _filling;

    public AccessRightsView(SetUpContext context)
    {
        _store = context.Store;
        FontFamily = (FontFamily)FindResource("UiFont");
        FontSize = 11;
        Background = Brushes.White;
        Focusable = true;

        // ----- tiles -----
        var help = new Button { ToolTip = "Shortcut keys" };
        help.SetResourceReference(StyleProperty, "HelpTile");
        help.Click += (_, _) => MessageWindow.ShowInfo(Owner, "Access Rights",
            "Pick a login or a login group, and a computer or computer group if the rule is for one computer.\n" +
            "Right-click functionalities and choose Allow or Deny. Double-click or Space switches one.\n" +
            "Delete removes the rule picked in the list. Ctrl+F searches the list, F3 finds the next match.");
        var tiles = new StackPanel { Orientation = Orientation.Horizontal };
        tiles.Children.Add(Tile("ar_key_export", "Export Access Rights Data", (_, _) => ExportData()));
        tiles.Children.Add(Tile("ar_key_template", "Export Access Rights Template", (_, _) => ExportTemplate()));
        tiles.Children.Add(Tile("ar_key_import", "Import Access Rights Data", null));
        tiles.Children.Add(new Rectangle { Width = 23 });
        tiles.Children.Add(Tile("ar_db_import", "Import Access Rights Template", null));
        tiles.Children.Add(Tile("ar_db_template", "Reset and Import Access Rights", null));
        tiles.Children.Add(Tile("ar_db_export", "Reset and Import Access Rights Data", null));
        var strip = new DockPanel { Height = 40, Margin = new Thickness(2, 6, 6, 0) };
        DockPanel.SetDock(help, Dock.Right);
        strip.Children.Add(help);
        strip.Children.Add(tiles);

        // ----- panes -----
        _loginGroups = PaneList();
        _logins = new TreeView { BorderThickness = new Thickness(0) };
        _computerGroups = PaneList();
        _computers = PaneList();
        _functionalityGroups = PaneList();
        _functionalities = PaneList();
        _functionalities.SelectionMode = SelectionMode.Extended;
        _passwordPane = new StackPanel { Margin = new Thickness(6) };

        _loginGroups.SelectionChanged += (_, _) =>
        {
            if (_filling) return;
            FillLogins(keep: null);
            SelectionMoved();
        };
        _logins.SelectedItemChanged += (_, _) => { if (!_filling) SelectionMoved(); };
        _computerGroups.SelectionChanged += (_, _) =>
        {
            if (_filling) return;
            FillComputers(keep: null);
            SelectionMoved();
        };
        _computers.SelectionChanged += (_, _) => { if (!_filling) SelectionMoved(); };
        _functionalityGroups.SelectionChanged += (_, _) => { if (!_filling) { FillFunctionalities(); ReloadRows(); } };
        _functionalities.SelectionChanged += (_, _) => { if (!_filling) ReloadRows(); };
        _functionalities.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject d && ItemsControl.ContainerFromElement(_functionalities, d) is ListBoxItem) Toggle();
        };
        _functionalities.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Space) { Toggle(); e.Handled = true; }
        };
        var menu = new ContextMenu();
        foreach (var (text, allowed) in new[] { ("Allow", (bool?)true), ("Deny", false), ("Remove Rule", null) })
        {
            var item = new MenuItem { Header = text };
            item.Click += (_, _) => Apply(allowed);
            menu.Items.Add(item);
        }
        _functionalities.ContextMenu = menu;

        // 0096 proportions: the five pane columns are 122 / 124 / 220 / 215 / 222 px wide; the left block is split
        // 121 / 239 px high.
        var panes = new Grid { Margin = new Thickness(0, 2, 0, 0) };
        foreach (var w in new[] { 122, 124, 220, 215, 222 }) panes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
        panes.RowDefinitions.Add(new RowDefinition { Height = new GridLength(121, GridUnitType.Star) });
        panes.RowDefinitions.Add(new RowDefinition { Height = new GridLength(239, GridUnitType.Star) });
        Place(panes, Pane("Login Groups", _loginGroups), 0, 0);
        Place(panes, Pane("Logins", _logins), 0, 1);
        Place(panes, Pane("Computer Groups", _computerGroups), 1, 0);
        Place(panes, Pane("Computers", _computers), 1, 1);
        Place(panes, Pane("Functionality Groups", _functionalityGroups), 0, 2, rowSpan: 2);
        Place(panes, Pane("Functionalities", _functionalities), 0, 3, rowSpan: 2);
        Place(panes, Pane("Password", new ScrollViewer { Content = _passwordPane, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }), 0, 4, rowSpan: 2);

        // ----- search and rules list -----
        _search = new TextBox { Width = 120, ToolTip = "Search (Ctrl+F)" };
        _search.SetResourceReference(StyleProperty, "FormBox");
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Search(); } };
        var search = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Height = 20, Margin = new Thickness(0, 6, 6, 6) };
        search.Children.Add(_search);
        search.Children.Add(WinButton("Search", 63, "Search", (_, _) => Search()));
        search.Children.Add(WinButton("!", 17, "Show all (clear the search)", (_, _) => { _search.Text = ""; ReloadRows(); }));
        search.Children.Add(WinButton("->", 21, "Next match (F3)", (_, _) => NextMatch()));

        _grid = new DataGrid
        {
            FontSize = 22, ColumnHeaderHeight = 30, RowHeight = 32, IsReadOnly = true, AutoGenerateColumns = false,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            SelectionMode = DataGridSelectionMode.Single, Margin = new Thickness(0, 0, 4, 0),
        };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        // 0096 widths.
        AddColumn("Login", "Login", 81, sorted: true);
        AddColumn("Login Group", "LoginGroup", 126);
        AddColumn("Computer Name", "ComputerName", 304);
        AddColumn("Computer Group Name", "ComputerGroupName", 300);
        AddColumn("Functionality Name", "FunctionalityName", 304);
        AddColumn("Functionality Group Name", "FunctionalityGroupName", 300);
        AddColumn("Access", "Access", 302);
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Delete && _grid.SelectedItem is AccessRight rule) { RemoveRule(rule); e.Handled = true; }
        };
        _records = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(362, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(110, GridUnitType.Star), MinHeight = 90 });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        foreach (var (element, row) in new (UIElement, int)[] { (strip, 0), (panes, 1), (search, 2), (_grid, 3), (_records, 4) })
        {
            Grid.SetRow(element, row);
            root.Children.Add(element);
        }
        Content = root;

        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control) { _search.Focus(); _search.SelectAll(); e.Handled = true; }
            else if (e.Key == Key.F3 && Keyboard.Modifiers == ModifierKeys.None) { NextMatch(); e.Handled = true; }
        };
        Refresh();
    }

    private Window Owner => Window.GetWindow(this)!;

    // ================= Building =================

    private static Button Tile(string icon, string toolTip, RoutedEventHandler? click)
    {
        var tile = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = toolTip };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        tile.Click += click ?? ((s, _) => MessageWindow.ShowInfo(Window.GetWindow((DependencyObject)s)!, "Access Rights", $"{toolTip} is not built yet."));
        return tile;
    }

    private static Button WinButton(string text, double width, string toolTip, RoutedEventHandler click)
    {
        var button = new Button { Content = text, Width = width, Margin = new Thickness(4, 0, 0, 0), ToolTip = toolTip };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += click;
        return button;
    }

    private static ListBox PaneList() => new() { BorderThickness = new Thickness(0) };

    /// <summary>A pane: its caption over a bordered box, as in 0096.</summary>
    private static FrameworkElement Pane(string caption, UIElement body)
    {
        var border = new Border { BorderThickness = new Thickness(1), Child = body };
        border.SetResourceReference(Border.BorderBrushProperty, "PanelBorderBrush");
        var dock = new DockPanel { Margin = new Thickness(2, 0, 2, 2) };
        var header = new TextBlock { Text = caption, Margin = new Thickness(1, 0, 0, 1) };
        DockPanel.SetDock(header, Dock.Top);
        dock.Children.Add(header);
        dock.Children.Add(border);
        return dock;
    }

    private static void Place(Grid grid, FrameworkElement element, int row, int column, int rowSpan = 1)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetRowSpan(element, rowSpan);
        grid.Children.Add(element);
    }

    private void AddColumn(string header, string path, double width, bool sorted = false)
    {
        var column = new DataGridTextColumn { Header = header, Binding = new Binding(path), Width = width, SortMemberPath = path };
        if (sorted) column.SortDirection = System.ComponentModel.ListSortDirection.Ascending;
        _grid.Columns.Add(column);
    }

    // ================= Filling =================

    public void Refresh()
    {
        var group = _loginGroups.SelectedItem as string;
        var computerGroup = _computerGroups.SelectedItem as string;
        var functionalityGroup = _functionalityGroups.SelectedItem as string;
        var login = SelectedLogin?.Name;
        var computer = _computers.SelectedItem as string;
        _filling = true;
        _loginGroups.ItemsSource = _store.LoginGroups.ToList();
        _loginGroups.SelectedItem = group;
        _computerGroups.ItemsSource = _store.ComputerGroups.ToList();
        _computerGroups.SelectedItem = computerGroup;
        _functionalityGroups.ItemsSource = _store.FunctionalityGroups.ToList();
        _functionalityGroups.SelectedItem = functionalityGroup;
        _filling = false;
        FillLogins(login);
        FillComputers(computer);
        SelectionMoved();
    }

    private void FillLogins(string? keep)
    {
        _filling = true;
        _logins.Items.Clear();
        var group = _loginGroups.SelectedItem as string;
        foreach (var login in _store.Logins.Where(l => group is null || l.Group == group).OrderBy(l => l.Name))
        {
            var header = new StackPanel { Orientation = Orientation.Horizontal };
            header.Children.Add(new Image { Source = Icon("ar_login"), Width = 16, Height = 16, Margin = new Thickness(0, 0, 4, 0) });
            header.Children.Add(new TextBlock { Text = login.Name, VerticalAlignment = VerticalAlignment.Center });
            var item = new TreeViewItem { Header = header, Tag = login, IsSelected = login.Name == keep };
            _logins.Items.Add(item);
        }
        _filling = false;
    }

    private void FillComputers(string? keep)
    {
        _filling = true;
        var group = _computerGroups.SelectedItem as string;
        _computers.ItemsSource = _store.Computers.Where(c => group is null || c.Group == group).Select(c => c.Name).OrderBy(n => n).ToList();
        _computers.SelectedItem = keep;
        _filling = false;
    }

    /// <summary>The functionalities of the group picked (all when none is), A to Z; those denied for the login or group picked are red.</summary>
    private void FillFunctionalities()
    {
        var selected = SelectedFunctionalities.ToHashSet();
        _filling = true;
        _functionalities.Items.Clear();
        var group = _functionalityGroups.SelectedItem as string;
        var (login, loginGroup, computer, computerGroup) = Who();
        foreach (var f in _store.Functionalities.Where(f => group is null || f.Group == group).OrderBy(f => f.Name))
        {
            var rule = _store.AccessRights.FirstOrDefault(a => a.FunctionalityName == f.Name && a.Login == login
                && a.LoginGroup == (login.Length > 0 ? "" : loginGroup) && a.ComputerName == computer
                && a.ComputerGroupName == (computer.Length > 0 ? "" : computerGroup));
            var denied = login.Length > 0 ? !_store.IsAllowed(login, computer, f.Name) : rule is { Allowed: false };
            var square = new Border { Width = 13, Height = 13, CornerRadius = new CornerRadius(1), Margin = new Thickness(0, 0, 4, 0),
                Child = new TextBlock { Text = "R", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
            square.SetResourceReference(Border.BackgroundProperty, "FunctionalityIconBrush");
            var text = new TextBlock { Text = f.Name, VerticalAlignment = VerticalAlignment.Center };
            if (denied) text.SetResourceReference(TextBlock.ForegroundProperty, "DeniedTextBrush");
            var line = new StackPanel { Orientation = Orientation.Horizontal };
            line.Children.Add(square);
            line.Children.Add(text);
            var item = new ListBoxItem
            {
                Content = line, Tag = f.Name, IsSelected = selected.Contains(f.Name),
                ToolTip = rule is null ? (denied ? "Denied by a group or wider rule" : "No rule: allowed") : $"{rule.Access} ({f.Group})",
            };
            _functionalities.Items.Add(item);
        }
        _filling = false;
    }

    private LoginAccount? SelectedLogin => (_logins.SelectedItem as TreeViewItem)?.Tag as LoginAccount;
    private IEnumerable<string> SelectedFunctionalities => _functionalities.SelectedItems.OfType<ListBoxItem>().Select(i => (string)i.Tag);

    /// <summary>Who and where a rule is for: the login (or else the login group) and the computer (or else the computer group).</summary>
    private (string Login, string LoginGroup, string Computer, string ComputerGroup) Who() =>
        (SelectedLogin?.Name ?? "", SelectedLogin?.Group ?? _loginGroups.SelectedItem as string ?? "",
         _computers.SelectedItem as string ?? "",
         _computers.SelectedItem is string c ? _store.Computers.FirstOrDefault(x => x.Name == c).Group ?? "" : _computerGroups.SelectedItem as string ?? "");

    private void SelectionMoved()
    {
        FillFunctionalities();
        FillPassword();
        ReloadRows();
    }

    // ================= Rules =================

    private void Apply(bool? allowed)
    {
        var (login, loginGroup, computer, computerGroup) = Who();
        if (login.Length == 0 && loginGroup.Length == 0)
        {
            MessageWindow.ShowInfo(Owner, "Access Rights", "Pick a login or a login group first.");
            return;
        }
        var names = SelectedFunctionalities.ToList();
        if (names.Count == 0)
        {
            MessageWindow.ShowInfo(Owner, "Access Rights", "Pick one or more functionalities first.");
            return;
        }
        if (allowed == false && login == "Admin" && names.Contains("Access Rights - Change"))
        {
            MessageWindow.ShowWarning(Owner, "Access Rights", "Admin cannot be denied Access Rights - Change, or nobody could change access rights again.");
            return;
        }
        foreach (var name in names)
        {
            if (allowed is { } value) _store.SetAccessRight(login, loginGroup, computer, computerGroup, name, value);
            else _store.AccessRights.RemoveAll(a => a.FunctionalityName == name && a.Login == login
                && a.LoginGroup == (login.Length > 0 ? "" : loginGroup) && a.ComputerName == computer
                && a.ComputerGroupName == (computer.Length > 0 ? "" : computerGroup));
        }
        FillFunctionalities();
        ReloadRows();
    }

    /// <summary>Double-click or Space: a functionality that is allowed now gets a Deny rule, a denied one an Allow rule.</summary>
    private void Toggle()
    {
        if (_functionalities.SelectedItem is not ListBoxItem { Tag: string name }) return;
        var (login, loginGroup, computer, computerGroup) = Who();
        var rule = _store.AccessRights.FirstOrDefault(a => a.FunctionalityName == name && a.Login == login
            && a.LoginGroup == (login.Length > 0 ? "" : loginGroup) && a.ComputerName == computer
            && a.ComputerGroupName == (computer.Length > 0 ? "" : computerGroup));
        var allowedNow = login.Length > 0 ? _store.IsAllowed(login, computer, name) : rule?.Allowed ?? true;
        Apply(!allowedNow);
    }

    private void RemoveRule(AccessRight rule)
    {
        if (!MessageWindow.Confirm(Owner, "Access Rights", $"Remove the rule {rule.Access} {rule.FunctionalityName} for {(rule.Login.Length > 0 ? rule.Login : rule.LoginGroup)}?")) return;
        _store.AccessRights.Remove(rule);
        FillFunctionalities();
        ReloadRows();
    }

    /// <summary>The rules for what is picked: the login (with its group's rules) or group, the computer or group, and the functionalities.</summary>
    private void ReloadRows()
    {
        var (login, loginGroup, computer, computerGroup) = Who();
        var functionalityGroup = _functionalityGroups.SelectedItem as string;
        var names = SelectedFunctionalities.ToHashSet();
        IEnumerable<AccessRight> rows = _store.AccessRights;
        if (login.Length > 0) rows = rows.Where(a => a.Login == login || (a.Login.Length == 0 && a.LoginGroup == loginGroup));
        else if (loginGroup.Length > 0) rows = rows.Where(a => a.LoginGroup == loginGroup || _store.Logins.Any(l => l.Name == a.Login && l.Group == loginGroup));
        if (computer.Length > 0) rows = rows.Where(a => a.ComputerName == computer || (a.ComputerName.Length == 0 && (a.ComputerGroupName == computerGroup || a.ComputerGroupName.Length == 0)));
        else if (computerGroup.Length > 0) rows = rows.Where(a => a.ComputerGroupName == computerGroup || _store.Computers.Any(c => c.Name == a.ComputerName && c.Group == computerGroup));
        if (functionalityGroup is not null) rows = rows.Where(a => a.FunctionalityGroupName == functionalityGroup);
        if (names.Count > 0) rows = rows.Where(a => names.Contains(a.FunctionalityName));
        var term = _search.Text.Trim();
        if (term.Length > 0) rows = rows.Where(a => Matches(a, term));
        _rows = rows.OrderBy(a => a.Login).ThenBy(a => a.LoginGroup).ThenBy(a => a.FunctionalityName).ToList();
        _grid.ItemsSource = _rows;
        _records.Text = $"Total Records : {_rows.Count}";
    }

    private static bool Matches(AccessRight a, string term) =>
        $"{a.Login} {a.LoginGroup} {a.ComputerName} {a.ComputerGroupName} {a.FunctionalityName} {a.FunctionalityGroupName} {a.Access}"
            .Contains(term, StringComparison.OrdinalIgnoreCase);

    private void Search()
    {
        ReloadRows();
        if (_rows.Count == 0 && _search.Text.Trim().Length > 0)
            MessageWindow.ShowInfo(Owner, "Access Rights", $"No rule matches {_search.Text.Trim()}.");
    }

    private void NextMatch()
    {
        var term = _search.Text.Trim();
        if (term.Length == 0 || _rows.Count == 0) return;
        var start = _grid.SelectedIndex;
        for (var i = 1; i <= _rows.Count; i++)
        {
            var index = (start + i) % _rows.Count;
            if (!Matches(_rows[index], term)) continue;
            _grid.SelectedIndex = index;
            _grid.ScrollIntoView(_rows[index]);
            return;
        }
    }

    // ================= Password =================

    /// <summary>
    /// The Password pane (empty in 0096, where no login is picked): the login picked, its employee, whether a password
    /// is set, and New Password / Confirm Password with Set Password. What 0096 shows here is not known (a guess).
    /// </summary>
    private void FillPassword()
    {
        _passwordPane.Children.Clear();
        if (SelectedLogin is not { } login) return;
        var employee = _store.Employees.FirstOrDefault(e => e.Code == login.EmployeeCode);
        _passwordPane.Children.Add(new TextBlock { Text = $"Login : {login.Name}", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 4) });
        _passwordPane.Children.Add(new TextBlock { Text = $"Login Group : {login.Group}" });
        _passwordPane.Children.Add(new TextBlock { Text = $"Employee : {employee?.Name ?? "(none)"}" });
        _passwordPane.Children.Add(new TextBlock { Text = employee?.HasPassword == true ? "A password is set." : "No password is set yet.", Margin = new Thickness(0, 4, 0, 8) });
        if (employee is null) return;
        var first = new PasswordBox { Width = 150, Height = 20, HorizontalAlignment = HorizontalAlignment.Left };
        var second = new PasswordBox { Width = 150, Height = 20, HorizontalAlignment = HorizontalAlignment.Left };
        _passwordPane.Children.Add(new TextBlock { Text = "New Password :" });
        _passwordPane.Children.Add(first);
        _passwordPane.Children.Add(new TextBlock { Text = "Confirm Password :", Margin = new Thickness(0, 4, 0, 0) });
        _passwordPane.Children.Add(second);
        var set = new Button { Content = "Set Password", MinWidth = 90, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 0) };
        set.SetResourceReference(StyleProperty, "WinButton");
        set.Click += (_, _) =>
        {
            if (first.Password.Length < 4) { MessageWindow.ShowWarning(Owner, "Set Password", "The password must have at least 4 characters."); return; }
            if (first.Password != second.Password) { MessageWindow.ShowWarning(Owner, "Set Password", "The two passwords are not the same."); return; }
            employee.SetPassword(first.Password);
            _store.PersistEmployee(employee);
            MessageWindow.ShowInfo(Owner, "Set Password", $"The password of {login.Name} is changed.");
            FillPassword();
        };
        _passwordPane.Children.Add(set);
    }

    // ================= Tiles =================

    private static readonly IReadOnlyList<ReportColumn> RuleColumns =
    [
        new("Login", "Login", 0), new("Login Group", "LoginGroup", 0), new("Computer Name", "ComputerName", 0),
        new("Computer Group Name", "ComputerGroupName", 0), new("Functionality Name", "FunctionalityName", 0),
        new("Functionality Group Name", "FunctionalityGroupName", 0), new("Access", "Access", 0),
    ];

    private void ExportData() => CsvExport.Save(Owner, "Export Access Rights Data", "AccessRights.csv", RuleColumns, _store.AccessRights);

    /// <summary>Every functionality on its own line with Login, groups and Access left empty, to fill in a spreadsheet.</summary>
    private void ExportTemplate() =>
        CsvExport.Save(Owner, "Export Access Rights Template", "AccessRightsTemplate.csv", RuleColumns,
            _store.Functionalities.Select(f => new AccessRight { FunctionalityName = f.Name, FunctionalityGroupName = f.Group })
                .Select(r => new { r.Login, r.LoginGroup, r.ComputerName, r.ComputerGroupName, r.FunctionalityName, r.FunctionalityGroupName, Access = "" })
                .ToList());

    private static ImageSource Icon(string name) =>
        new System.Windows.Media.Imaging.BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{name}.png"));
}
