using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Access Rights (13_Business_Location_Employees/0096; tutorials D082, D285, D296, D422, D439). Six tiles (export, reset and
/// import, import: the template with key pictures, the data with database pictures), then the panes Login Groups | Logins over
/// Computer Groups | Computers, Functionality Groups, Functionalities and Password, then the search box and the list of every
/// rule with Total Records under it.
/// As in the original a login, a computer or a functionality is dragged onto a group to put it in, and a functionality (or a
/// group of them) onto a login, a computer or one of their groups to make a rule, which starts as allowed (Access 1). The menus
/// do the same from the keyboard: pick the login and / or computer, then right-click (or Shift+F10) functionalities.
/// A functionality denied for the login or group picked is shown in red.
/// Built in code, so it has no XAML file.
/// </summary>
public sealed class AccessRightsView : UserControl, ISetUpPage
{
    private readonly StoreData _store;
    private readonly TreeView _loginGroups, _logins, _computerGroups, _computers, _functionalityGroups;
    private readonly ListBox _functionalities;
    private readonly StackPanel _passwordPane;
    private readonly DataGrid _grid;
    private readonly AutoGrid _auto;

    /// <summary>Sized to their content; the wide ones share the free room (0096, an empty list).</summary>
    private static readonly AutoColumn[] Columns =
    [
        new("Login", "Login", Sorted: System.ComponentModel.ListSortDirection.Ascending), new("Login Group", "LoginGroup"),
        new("Computer Name", "ComputerName", Fill: true), new("Computer Group Name", "ComputerGroupName", Fill: true),
        new("Functionality Name", "FunctionalityName", Fill: true), new("Functionality Group Name", "FunctionalityGroupName", Fill: true),
        new("Access", "Access", Fill: true),
    ];
    private readonly TextBox _search;
    private readonly TextBlock _records;
    private List<AccessRight> _rows = [];
    private bool _filling;

    /// <summary>What a line of a pane stands for: a login, computer or functionality, or a group of them.</summary>
    private sealed record Node(AccessGroupKind Kind, string Name, bool IsGroup, string InGroup = "");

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
            "Right-click a pane to create a group or a computer. Drag a login, a computer or a functionality onto a group to add it.\n" +
            "Drag a functionality or a functionality group onto a login, a computer or a group of them to make a rule.\n" +
            "Or pick the login and / or computer, then right-click functionalities (Shift+F10). Double-click or Space switches one.\n" +
            "Right-click a rule in the list to change it. Delete removes it. Ctrl+F searches the list, F3 finds the next match.");
        var tiles = new StackPanel { Orientation = Orientation.Horizontal };
        tiles.Children.Add(Tile("ar_key_export", "Export Access Rights Template", () => Export(withData: false)));
        tiles.Children.Add(Tile("ar_key_template", "Reset and Import Access Rights", () => Import(withData: false, reset: true)));
        tiles.Children.Add(Tile("ar_key_import", "Import Access Rights Template", () => Import(withData: false, reset: false)));
        tiles.Children.Add(new Rectangle { Width = 23 });
        tiles.Children.Add(Tile("ar_db_import", "Export Access Rights Data", () => Export(withData: true)));
        tiles.Children.Add(Tile("ar_db_template", "Reset and Import Access Rights Data", () => Import(withData: true, reset: true)));
        tiles.Children.Add(Tile("ar_db_export", "Import Access Rights Data", () => Import(withData: true, reset: false)));
        var strip = new DockPanel { Height = 40, Margin = new Thickness(2, 6, 6, 0) };
        DockPanel.SetDock(help, Dock.Right);
        strip.Children.Add(help);
        strip.Children.Add(tiles);

        // ----- panes -----
        _loginGroups = PaneTree(AccessGroupKind.Login, isGroups: true);
        _logins = PaneTree(AccessGroupKind.Login, isGroups: false);
        _computerGroups = PaneTree(AccessGroupKind.Computer, isGroups: true);
        _computers = PaneTree(AccessGroupKind.Computer, isGroups: false);
        _functionalityGroups = PaneTree(AccessGroupKind.Functionality, isGroups: true);
        // A login is picked in one of its two panes, a computer too.
        foreach (var (tree, other) in new[] { (_loginGroups, _logins), (_logins, _loginGroups), (_computerGroups, _computers), (_computers, _computerGroups) })
            tree.SelectedItemChanged += (_, _) =>
            {
                if (_filling) return;
                _filling = true;
                if (tree.SelectedItem is not null) Unselect(other);
                _filling = false;
                FillFunctionalities();
                FillPassword();
            };
        _functionalities = new ListBox { BorderThickness = new Thickness(0), SelectionMode = SelectionMode.Extended };
        _functionalities.SetResourceReference(FontFamilyProperty, "GridFont");
        _passwordPane = new StackPanel { Margin = new Thickness(6) };
        _functionalities.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject d && ItemsControl.ContainerFromElement(_functionalities, d) is ListBoxItem) Toggle();
        };
        _functionalities.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Space) { Toggle(); e.Handled = true; }
        };
        _functionalities.ContextMenu = new ContextMenu();
        _functionalities.ContextMenuOpening += (_, _) => FunctionalityMenu(_functionalities.ContextMenu.Items);
        StartsDrag(_functionalities, () => _functionalities.SelectedItem is ListBoxItem { Tag: string name } ? new Node(AccessGroupKind.Functionality, name, IsGroup: false) : null);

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
            IsReadOnly = true, AutoGenerateColumns = false,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            SelectionMode = DataGridSelectionMode.Single, BorderThickness = new Thickness(0), CanUserSortColumns = true,
        };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _auto = new AutoGrid(_grid);
        var gridFrame = new ContentControl { Content = _grid, Margin = new Thickness(0, 0, 4, 0) };
        gridFrame.SetResourceReference(StyleProperty, "GridFrame");
        _grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Delete && _grid.SelectedItem is AccessRight rule) { Change(() => _store.RemoveAccessRight(rule)); e.Handled = true; }
        };
        _grid.PreviewMouseRightButtonDown += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject d && ItemsControl.ContainerFromElement(_grid, d) is DataGridRow row) row.IsSelected = true;
        };
        _grid.ContextMenu = new ContextMenu();
        _grid.ContextMenuOpening += (_, e) =>
        {
            _grid.ContextMenu.Items.Clear();
            if (_grid.SelectedItem is not AccessRight rule) { e.Handled = true; return; }
            Item(_grid.ContextMenu.Items, rule.Allowed ? "Do Not Allow Access" : "Allow Access", () => _store.AllowAccessRight(rule, !rule.Allowed));
            Item(_grid.ContextMenu.Items, "Remove This Access Rule", () => _store.RemoveAccessRight(rule));
        };
        _records = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 6) };

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(362, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(110, GridUnitType.Star), MinHeight = 90 });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        foreach (var (element, row) in new (UIElement, int)[] { (strip, 0), (panes, 1), (search, 2), (gridFrame, 3), (_records, 4) })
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

    private static Button Tile(string icon, string toolTip, Action click)
    {
        var tile = new Button { Content = $"/Assets/Toolbar/{icon}.png", Tag = $"/Assets/Toolbar/{icon}_off.png", ToolTip = toolTip };
        tile.SetResourceReference(StyleProperty, "WindowToolTile");
        tile.Click += (_, _) => click();
        return tile;
    }

    private static Button WinButton(string text, double width, string toolTip, RoutedEventHandler click)
    {
        var button = new Button { Content = text, Width = width, Margin = new Thickness(4, 0, 0, 0), ToolTip = toolTip };
        button.SetResourceReference(StyleProperty, "WinButton");
        button.Click += click;
        return button;
    }

    private TreeView PaneTree(AccessGroupKind kind, bool isGroups)
    {
        var tree = new TreeView { BorderThickness = new Thickness(0), AllowDrop = true, Background = Brushes.White, ContextMenu = new ContextMenu() };
        tree.SetResourceReference(StyleProperty, "WinTree");
        tree.SetResourceReference(FontFamilyProperty, "GridFont");
        // A right-click picks the line under it, or no line on the free room, before the menu is made.
        tree.PreviewMouseRightButtonDown += (_, e) =>
        {
            if (LineAt(e.OriginalSource) is { } line) line.IsSelected = true;
            else Unselect(tree);
        };
        tree.ContextMenuOpening += (_, e) =>
        {
            var items = tree.ContextMenu.Items;
            items.Clear();
            if (isGroups) GroupMenu(items, kind, Picked(tree));
            else MemberMenu(items, kind, Picked(tree));
            if (items.Count == 0) e.Handled = true;
        };
        StartsDrag(tree, () => Picked(tree));
        tree.DragOver += (_, e) =>
        {
            e.Effects = e.Data.GetData(typeof(Node)) is Node dragged && LineAt(e.OriginalSource)?.Tag is Node target && DropAction(dragged, target) is not null
                ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        tree.Drop += (_, e) =>
        {
            e.Handled = true;
            if (e.Data.GetData(typeof(Node)) is Node dragged && LineAt(e.OriginalSource)?.Tag is Node target && DropAction(dragged, target) is { } action)
                Dispatcher.BeginInvoke(() => Change(action));
        };
        return tree;
    }

    private static TreeViewItem? LineAt(object source)
    {
        var at = source as DependencyObject;
        while (at is not null and not TreeViewItem and not TreeView)
            at = at is Visual ? VisualTreeHelper.GetParent(at) : LogicalTreeHelper.GetParent(at);
        return at as TreeViewItem;
    }

    private static Node? Picked(TreeView tree) => (tree.SelectedItem as TreeViewItem)?.Tag as Node;

    private static void Unselect(TreeView tree)
    {
        if (tree.SelectedItem is TreeViewItem item) item.IsSelected = false;
    }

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

    // ================= Drag and drop =================

    private void StartsDrag(ItemsControl pane, Func<Node?> picked)
    {
        Point? start = null;
        pane.PreviewMouseLeftButtonDown += (_, e) =>
            start = ItemsControl.ContainerFromElement(pane, e.OriginalSource as DependencyObject ?? pane) is not null ? e.GetPosition(pane) : null;
        pane.PreviewMouseMove += (_, e) =>
        {
            if (start is not { } from || e.LeftButton != MouseButtonState.Pressed) return;
            var by = e.GetPosition(pane) - from;
            if (Math.Abs(by.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(by.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            start = null;
            if (picked() is { } node) DragDrop.DoDragDrop(pane, new DataObject(typeof(Node), node), DragDropEffects.Copy);
        };
    }

    /// <summary>What dropping one line on another does: into a group of its own kind, or a rule. Null when it does nothing.</summary>
    private Action? DropAction(Node dragged, Node target)
    {
        if (dragged.Kind == target.Kind)
        {
            var group = target.IsGroup ? target.Name : target.InGroup;
            return dragged.IsGroup || group.Length == 0 ? null : () => AddToGroup(dragged.Kind, group, [dragged.Name]);
        }
        if (dragged.Kind != AccessGroupKind.Functionality || target.Kind == AccessGroupKind.Functionality) return null;
        return () => SetRule(target.Kind == AccessGroupKind.Login ? target : null, target.Kind == AccessGroupKind.Computer ? target : null, dragged, true);
    }

    private void AddToGroup(AccessGroupKind kind, string group, IReadOnlyList<string> names)
    {
        if (kind == AccessGroupKind.Login) _store.SetLoginGroup(names[0], group);
        else if (kind == AccessGroupKind.Computer) _store.SetComputerGroup(names[0], group);
        else _store.AddToFunctionalityGroup(group, names);
    }

    private void SetRule(Node? who, Node? where, Node what, bool allowed) =>
        _store.SetAccessRight(who is { IsGroup: false } ? who.Name : "", who is { IsGroup: true } ? who.Name : "",
            where is { IsGroup: false } ? where.Name : "", where is { IsGroup: true } ? where.Name : "",
            what.IsGroup ? "" : what.Name, what.IsGroup ? what.Name : "", allowed);

    // ================= Menus =================

    /// <summary>Runs a change, says why when it is refused, and shows the page again.</summary>
    private void Change(Action action)
    {
        if (!Access.Allows(Owner, _store, "Access Rights - Change")) return;
        try { action(); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(Owner, "Access Rights", ex.Message); }
        Refresh();
    }

    private MenuItem Item(ItemCollection items, string text, Action action)
    {
        var item = new MenuItem { Header = new TextBlock { Text = text } };
        System.Windows.Automation.AutomationProperties.SetName(item, text);
        item.Click += (_, e) => { e.Handled = true; Change(action); };
        items.Add(item);
        return item;
    }

    /// <summary>Create New Group on the free room; on a group also its other actions (D285, D393).</summary>
    private void GroupMenu(ItemCollection items, AccessGroupKind kind, Node? node)
    {
        if (node is { IsGroup: false })
        {
            Item(items, "Remove From Group", () =>
            {
                if (kind == AccessGroupKind.Functionality) _store.RemoveFromFunctionalityGroup(node.InGroup, node.Name);
                else AddToGroup(kind, "", [node.Name]);
            });
            return;
        }
        Item(items, "Create New Group", () => CreateGroup(kind));
        if (node is null) return;
        if (kind == AccessGroupKind.Functionality)
        {
            items.Add(new Separator());
            DefaultItems(items, [node]);
        }
        Item(items, "Rename", () =>
        {
            if (AskName(kind, "Rename", node.Name) is { } name) _store.RenameAccessGroup(kind, node.Name, name);
        });
        Item(items, "Delete", () =>
        {
            if (MessageWindow.Confirm(Owner, "Confirm", $"Do you want to delete the group {node.Name} and the access rules made for it?"))
                _store.DeleteAccessGroup(kind, node.Name);
        });
        if (kind != AccessGroupKind.Functionality) return;
        items.Add(new Separator());
        Item(items, "Paste", () => _store.AddToFunctionalityGroup(node.Name, Access.Copied)).IsEnabled = Access.Copied.Count > 0;
        items.Add(new Separator());
        RuleItems(items, [node]);
    }

    private void MemberMenu(ItemCollection items, AccessGroupKind kind, Node? node)
    {
        if (kind == AccessGroupKind.Computer) Item(items, "Create New Computer", CreateComputer);
        if (node is null) return;
        AddToGroupItem(items, kind, [node.Name]);
        if (kind == AccessGroupKind.Computer)
            Item(items, "Delete", () =>
            {
                if (MessageWindow.Confirm(Owner, "Confirm", $"Do you want to delete the computer {node.Name} and the access rules made for it?"))
                    _store.DeleteComputer(node.Name);
            });
    }

    private void FunctionalityMenu(ItemCollection items)
    {
        items.Clear();
        var names = SelectedFunctionalities.ToList();
        var nodes = names.Select(n => new Node(AccessGroupKind.Functionality, n, IsGroup: false)).ToList();
        DefaultItems(items, nodes);
        items.Add(new Separator());
        RuleItems(items, nodes);
        items.Add(new Separator());
        AddToGroupItem(items, AccessGroupKind.Functionality, names);
    }

    /// <summary>A rule for every login and computer; a rule made for one of them is more exact and wins (D048, D393).</summary>
    private void DefaultItems(ItemCollection items, IReadOnlyList<Node> what)
    {
        void Default(string text, bool allowed) => Item(items, text, () =>
        {
            foreach (var node in what)
                _store.SetAccessRight("", "", "", "", node.IsGroup ? "" : node.Name, node.IsGroup ? node.Name : "", allowed);
        }).IsEnabled = what.Count > 0;
        Default("Allow Access By Default", true);
        Default("Block Access By Default", false);
    }

    /// <summary>The keyboard's way to do what dragging onto a login or computer does, for the ones picked.</summary>
    private void RuleItems(ItemCollection items, IReadOnlyList<Node> what)
    {
        Item(items, "Allow Access", () => Apply(what, true));
        Item(items, "Do Not Allow Access", () => Apply(what, false));
        Item(items, "Remove This Access Rule", () => Apply(what, null));
    }

    private void AddToGroupItem(ItemCollection items, AccessGroupKind kind, IReadOnlyList<string> names)
    {
        var add = new MenuItem { Header = "Add To Group", IsEnabled = names.Count > 0 && _store.AccessGroupNames(kind).Any() };
        foreach (var group in _store.AccessGroupNames(kind).ToList()) Item(add.Items, group, () => AddToGroup(kind, group, names));
        items.Add(add);
    }

    private void CreateGroup(AccessGroupKind kind)
    {
        if (AskName(kind, "Create", "") is { } name) _store.AddAccessGroup(kind, name);
    }

    private string? AskName(AccessGroupKind kind, string action, string name)
    {
        var label = kind == AccessGroupKind.Computer ? "Group Name" : $"{kind} Group";
        var form = new FieldFormWindow($"{action} {kind} Group", [new FormField(label, name, required: true)], acceptText: "Save (F8)") { Owner = Owner };
        return form.ShowDialog() == true ? form.Fields[0].Value : null;
    }

    private void CreateComputer()
    {
        var form = new FieldFormWindow("Create Computer", [new FormField("Name", required: true), new FormField("Description"), new FormField("IP Address")],
            validate: f => f[2].Value.Length > 0 && !System.Net.IPAddress.TryParse(f[2].Value, out _) ? "IP Address is not valid." : null,
            acceptText: "Save (F8)") { Owner = Owner };
        if (form.ShowDialog() == true) _store.AddComputer(new AccessComputer(form.Fields[0].Value, "", form.Fields[1].Value, form.Fields[2].Value));
    }

    // ================= Filling =================

    public void Refresh()
    {
        _filling = true;
        FillGroups(_loginGroups, AccessGroupKind.Login, "ar_login_group", "ar_login", g => _store.Logins.Where(l => l.Group == g).Select(l => l.Name).Order());
        FillMembers(_logins, AccessGroupKind.Login, "ar_login", _store.Logins.Select(l => l.Name));
        FillGroups(_computerGroups, AccessGroupKind.Computer, "ar_computer_group", "ar_computer", g => _store.Computers.Where(c => c.Group == g).Select(c => c.Name).Order());
        FillMembers(_computers, AccessGroupKind.Computer, "ar_computer", _store.Computers.Select(c => c.Name));
        FillGroups(_functionalityGroups, AccessGroupKind.Functionality, "ar_functionality", "ar_functionality",
            g => _store.FunctionalityGroups.First(x => x.Name == g).Members.Order());
        _filling = false;
        FillFunctionalities();
        FillPassword();
        ReloadRows();
    }

    private static TreeViewItem Line(Node node, string icon, Node? picked)
    {
        var line = new TreeViewItem { Header = node.Name, Tag = node, IsSelected = node == picked };
        line.Resources["TreeIcon"] = Icon(icon);
        return line;
    }

    private void FillGroups(TreeView tree, AccessGroupKind kind, string groupIcon, string memberIcon, Func<string, IEnumerable<string>> members)
    {
        var picked = Picked(tree);
        var open = tree.Items.OfType<TreeViewItem>().Where(i => i.IsExpanded).Select(i => (string)i.Header).ToHashSet();
        var counts = tree.Items.OfType<TreeViewItem>().ToDictionary(i => (string)i.Header, i => i.Items.Count);
        tree.Items.Clear();
        foreach (var group in _store.AccessGroupNames(kind))
        {
            var line = Line(new Node(kind, group, IsGroup: true), groupIcon, picked);
            foreach (var member in members(group)) line.Items.Add(Line(new Node(kind, member, IsGroup: false, group), memberIcon, picked));
            // A group opens when something is put into it.
            line.IsExpanded = open.Contains(group) || (counts.TryGetValue(group, out var before) && line.Items.Count > before);
            tree.Items.Add(line);
        }
    }

    private static void FillMembers(TreeView tree, AccessGroupKind kind, string icon, IEnumerable<string> names)
    {
        var picked = Picked(tree);
        tree.Items.Clear();
        foreach (var name in names.Order()) tree.Items.Add(Line(new Node(kind, name, IsGroup: false), icon, picked));
    }

    /// <summary>Every functionality, A to Z; those denied for the login, group or computer picked are red.</summary>
    private void FillFunctionalities()
    {
        var selected = SelectedFunctionalities.ToHashSet();
        var (who, where) = (Who, Where);
        _functionalities.Items.Clear();
        foreach (var name in _store.Functionalities.Select(f => f.Name).Order())
        {
            var rule = RuleOf(who, where, new Node(AccessGroupKind.Functionality, name, IsGroup: false));
            var denied = !AllowedNow(who, where, name);
            var text = new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center };
            if (denied) text.SetResourceReference(TextBlock.ForegroundProperty, "DeniedTextBrush");
            var line = new StackPanel { Orientation = Orientation.Horizontal };
            line.Children.Add(new Image { Source = Icon("ar_functionality"), Width = 13, Height = 13, Margin = new Thickness(0, 0, 4, 0) });
            line.Children.Add(text);
            var item = new ListBoxItem
            {
                Content = line, Tag = name, IsSelected = selected.Contains(name),
                ToolTip = rule is null ? denied ? "Denied by a group or wider rule" : "Allowed" : rule.Allowed ? "Allowed by a rule" : "Denied by a rule",
            };
            System.Windows.Automation.AutomationProperties.SetName(item, name);
            _functionalities.Items.Add(item);
        }
    }

    private Node? Who => Picked(_logins) ?? Picked(_loginGroups);
    private Node? Where => Picked(_computers) ?? Picked(_computerGroups);
    private LoginAccount? SelectedLogin => Who is { IsGroup: false } who ? _store.Logins.FirstOrDefault(l => l.Name == who.Name) : null;
    private IEnumerable<string> SelectedFunctionalities => _functionalities.SelectedItems.OfType<ListBoxItem>().Select(i => (string)i.Tag);

    // ================= Rules =================

    private AccessRight? RuleOf(Node? who, Node? where, Node what)
    {
        var key = new AccessRight
        {
            Login = who is { IsGroup: false } ? who.Name : "", LoginGroup = who is { IsGroup: true } ? who.Name : "",
            ComputerName = where is { IsGroup: false } ? where.Name : "", ComputerGroupName = where is { IsGroup: true } ? where.Name : "",
            FunctionalityName = what.IsGroup ? "" : what.Name, FunctionalityGroupName = what.IsGroup ? what.Name : "",
        };
        return _store.AccessRights.FirstOrDefault(key.IsSameRule);
    }

    /// <summary>What the rules say for a login; for a group only its own rule counts.</summary>
    private bool AllowedNow(Node? who, Node? where, string functionality) =>
        who is { IsGroup: false } ? _store.IsAllowed(who.Name, where is { IsGroup: false } ? where.Name : "", functionality)
        : RuleOf(who, where, new Node(AccessGroupKind.Functionality, functionality, IsGroup: false))?.Allowed ?? true;

    /// <summary>Sets (or, with null, removes) the rule of the login and / or computer picked for some functionalities.</summary>
    private void Apply(IReadOnlyList<Node> what, bool? allowed)
    {
        if (what.Count == 0) throw new InvalidOperationException("Pick one or more functionalities first.");
        if (Who is null && Where is null) throw new InvalidOperationException("Pick a login, a login group, a computer or a computer group first.");
        var (who, where) = (Who, Where);
        foreach (var node in what)
        {
            if (allowed is { } value) SetRule(who, where, node, value);
            else if (RuleOf(who, where, node) is { } rule) _store.RemoveAccessRight(rule);
        }
    }

    /// <summary>Double-click or Space: a functionality that is allowed now gets a rule that denies it, a denied one a rule that allows it.</summary>
    private void Toggle()
    {
        if (_functionalities.SelectedItem is not ListBoxItem { Tag: string name }) return;
        Change(() => Apply([new Node(AccessGroupKind.Functionality, name, IsGroup: false)], !AllowedNow(Who, Where, name)));
    }

    /// <summary>Every rule, whatever is picked above (D422), or those that match the search.</summary>
    private void ReloadRows()
    {
        var term = _search.Text.Trim();
        _rows = _store.AccessRights.Where(a => term.Length == 0 || Matches(a, term))
            .OrderBy(a => a.Login).ThenBy(a => a.LoginGroup).ThenBy(a => a.FunctionalityName).ToList();
        _auto.Show(Columns, _rows, null);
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
            if (!Access.Allows(Owner, _store, "Access Rights - Change")) return;
            if (first.Password.Length < 4) { MessageWindow.ShowWarning(Owner, "Set Password", "The password must have at least 4 characters."); return; }
            if (LoginService.IsSuperUser(_store, login.Name) && !_store.ActsAsAdministrator) { MessageWindow.ShowWarning(Owner, "Set Password", "Only an administrator can change the password of an administrator."); return; }
            if (first.Password != second.Password) { MessageWindow.ShowWarning(Owner, "Set Password", "The two passwords are not the same."); return; }
            employee.SetPassword(first.Password);
            _store.PersistEmployee(employee);
            MessageWindow.ShowInfo(Owner, "Set Password", $"The password of {login.Name} is changed.");
            FillPassword();
        };
        _passwordPane.Children.Add(set);
    }

    // ================= Tiles =================

    /// <summary>Export Access Rights Template / Data (D422): the groups, or the groups with their logins, computers and rules.</summary>
    private void Export(bool withData)
    {
        var what = withData ? "Access Rights Data" : "Access Rights Template";
        var dialog = new SaveFileDialog { FileName = withData ? "ACCESSRIGHTS.SPARD" : "ACCESSRIGHTS.SPART", Filter = FileFilter(withData) };
        if (dialog.ShowDialog(Owner) != true) return;
        try
        {
            AccessRightsFile.Save(_store, dialog.FileName, withData);
            MessageWindow.ShowInfo(Owner, "Success", $"{what} are saved in \"{dialog.FileName}\" file.");
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            MessageWindow.ShowWarning(Owner, "Error", $"The file could not be written: {ex.Message}");
        }
    }

    private static string FileFilter(bool withData) => withData ? "Access Rights Data(*.SPARD)|*.SPARD" : "Access Rights Template(*.SPART)|*.SPART";

    private void Import(bool withData, bool reset) => Change(() =>
    {
        if (!MessageWindow.ConfirmBulkChange(Owner, _store)) return;
        var dialog = new OpenFileDialog { Title = $"Select Access Rights {(withData ? "Data" : "Template")} file to import", Filter = FileFilter(withData) };
        if (dialog.ShowDialog(Owner) != true) return;
        var left = _store.ImportAccessRights(AccessRightsFile.Load(dialog.FileName, withData), reset);
        MessageWindow.ShowInfo(Owner, "Information", "Access rights import successfully."
            + (left.Count == 0 ? "" : $"\n\nLeft out, because SmartPOS does not have them here or they are not allowed ({left.Count}):\n"
                + string.Join("\n", left.Take(10)) + (left.Count > 10 ? "\n..." : "")));
    });

    private static ImageSource Icon(string name) =>
        new System.Windows.Media.Imaging.BitmapImage(new Uri($"pack://application:,,,/Assets/Toolbar/{name}.png"));
}
