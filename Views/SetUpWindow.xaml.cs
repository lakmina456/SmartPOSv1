using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>A Set-Up function opened inside the Set-Up window (Items, GRN...). Refresh runs each time it is shown.</summary>
public interface ISetUpPage
{
    void Refresh();
}

/// <summary>A function tile of the side tool bar.</summary>
public sealed record SetUpNavItem(SetUpModule Module, bool IsSelected);

/// <summary>A page button (1-4, or 5 when more functions are shown). IsCurrentText is "True" for the page on show.</summary>
public sealed record SetUpPageDot(int Number, bool IsCurrent)
{
    public string IsCurrentText => IsCurrent ? "True" : "False";
    public string ToolTip => $"Page {Number} (Ctrl+PageUp / Ctrl+PageDown)";
}

/// <summary>
/// Set-Up (06_SetUp_Hub): the side functions tool bar in pages of 16 with search and the Setup Button Reorder Manager,
/// and the open function on the right. Items and GRN open inside the window (07_Items/0053, 08_GRN_Purchase/0061);
/// functions built earlier open their own window; the rest show a "not built yet" page. The layout, the page and the
/// window state are kept for the session (0236: reopened as it was left).
/// </summary>
public partial class SetUpWindow : Window
{
    private readonly SetUpContext _context;
    private readonly Dictionary<string, FrameworkElement> _openedPages = [];
    private string? _selectedId;
    private bool _searchMode;

    public SetUpWindow(SetUpContext context)
    {
        InitializeComponent();
        _context = context;
        WindowState = context.Layout.Maximized ? WindowState.Maximized : WindowState.Normal;
        PreviewKeyDown += Window_PreviewKeyDown;
        Closing += (_, _) => _context.Layout.Maximized = WindowState == WindowState.Maximized;
        Loaded += (_, _) => ShowNav();
    }

    private SetUpLayout Layout => _context.Layout;

    // ================= Side tool bar =================

    private void ShowNav()
    {
        Layout.Page = Math.Clamp(Layout.Page, 0, Layout.PageCount - 1);
        IReadOnlyList<SetUpModule> modules = _searchMode ? Matches(SearchBox.Text) : Layout.PageItems(Layout.Page);
        NavList.ItemsSource = modules.Select(m => new SetUpNavItem(m, m.Id == _selectedId)).ToList();
        PageDots.Visibility = _searchMode ? Visibility.Hidden : Visibility.Visible;
        PageDots.ItemsSource = Enumerable.Range(0, Layout.PageCount).Select(i => new SetUpPageDot(i + 1, i == Layout.Page)).ToList();
    }

    /// <summary>Search looks at the shown functions only (0227: "loyalty" finds nothing while Loyalty Points is hidden).</summary>
    private IReadOnlyList<SetUpModule> Matches(string text)
    {
        var key = text.Trim();
        var shown = Layout.Order.Select(SetUpModules.Get);
        return key.Length == 0 ? shown.ToList()
            : shown.Where(m => m.Caption.Contains(key, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void PageDot_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: SetUpPageDot dot }) return;
        Layout.Page = dot.Number - 1;
        ShowNav();
    }

    private void TurnPage(int step)
    {
        Layout.Page = (Layout.Page + step + Layout.PageCount) % Layout.PageCount;
        ShowNav();
    }

    private void NavTile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: SetUpNavItem item }) Open(item.Module);
    }

    private void SearchTile_Click(object sender, RoutedEventArgs e) => SetSearchMode(!_searchMode);

    private void SetSearchMode(bool on)
    {
        _searchMode = on;
        SearchBox.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        if (on)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
        }
        ShowNav();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_searchMode) ShowNav();
    }

    private void SearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                SetSearchMode(false);
                e.Handled = true;
                break;
            case Key.Enter when NavList.ItemsSource is IList<SetUpNavItem> { Count: > 0 } items:
                Open(items[0].Module);
                e.Handled = true;
                break;
            case Key.Down:
                FocusFirstTile();
                e.Handled = true;
                break;
        }
    }

    private void FocusFirstTile()
    {
        if (NavList.ItemContainerGenerator.ContainerFromIndex(0) is ContentPresenter presenter &&
            VisualTreeHelperFirst<Button>(presenter) is { } button)
            button.Focus();
    }

    private static T? VisualTreeHelperFirst<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T match) return match;
            if (VisualTreeHelperFirst<T>(child) is { } deeper) return deeper;
        }
        return null;
    }

    private void Reorder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SetupReorderWindow(Layout) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        Layout.CopyFrom(dialog.Result);
        if (_selectedId is not null && !Layout.Order.Contains(_selectedId)) ShowWelcome();
        ShowNav();
    }

    // ================= Opening a function =================

    /// <summary>Opens a function: inside the window when built here, in its own window when built earlier, else a placeholder.</summary>
    public void Open(SetUpModule module)
    {
        // Loader only on first open of a function (or external window). Re-selecting an already-open page is instant.
        var needsAccessCheck = _context.OpenExisting.ContainsKey(module.Id)
            || IsManagerWindow(module.Id)
            || !_openedPages.ContainsKey(module.Id);
        if (needsAccessCheck)
            InitializingWindow.FlashAccess(this, $"Set-Up - {AccessAreaName(module)}");

        if (_context.OpenExisting.TryGetValue(module.Id, out var openWindow))
        {
            openWindow();
            return;
        }
        if (OpenManagerWindow(module.Id)) return;
        if (!_openedPages.TryGetValue(module.Id, out var page))
        {
            page = CreatePage(module);
            _openedPages[module.Id] = page;
        }
        // The billing screen's register can change while Set-Up is open (Business Location), so pages get it again.
        if (page is RecordManagerView manager) manager.Register = _context.Register;
        if (page is ISetUpPage setUpPage) setUpPage.Refresh();
        _selectedId = module.Id;
        Host.Content = page;
        Title = module.Caption;
        ShowNav();
        page.Focus();
    }

    /// <summary>Access-check label for the loader. Databases uses the longer original phrasing from the reference shot.</summary>
    private static string AccessAreaName(SetUpModule module) => module.Id switch
    {
        "databases" => "Database Management",
        _ => module.Caption,
    };

    private static bool IsManagerWindow(string id) =>
        id is "categories" or "tax_management" or "stock_ledger";

    /// <summary>
    /// Functions whose screen is a window of its own (the pickers of 07_Items and 08_GRN_Purchase, opened here as
    /// managers): Categories (0055), Tax Management (0056) and the Stock Ledger (09/0070) for all items.
    /// </summary>
    private bool OpenManagerWindow(string id)
    {
        if (!IsManagerWindow(id)) return false;
        Window window = id switch
        {
            "categories" => new CategoryManagerWindow(_context.Catalog, isPicker: false),
            "tax_management" => new TaxManagerWindow(_context.Catalog, false),
            _ => new StockLedgerWindow(_context, null, null),
        };
        window.Owner = this;
        window.ShowDialog();
        // The page on show may list what the manager changed (an item's category, a GRN's supplier).
        if (Host.Content is ISetUpPage page) page.Refresh();
        return true;
    }

    private FrameworkElement CreatePage(SetUpModule module) => module.Id switch
    {
        "items" => new ItemManagerView(_context, OpenById),
        "grn" => new GrnManagerView(_context),
        "manage_stock" => new ManageStockView(_context),
        "transfer_stock" => new TransferStockView(_context),
        "warehouses" => new WarehouseManagerView(_context.Store) { Register = _context.Register },
        "cash_registers" => new CashRegisterManagerView(_context.Store, isPicker: false, _context.Register) { Register = _context.Register, Context = _context },
        "customers" => new CustomerManagerView(_context.Store) { Register = _context.Register, Context = _context },
        "suppliers" => new SupplierManagerView(_context.Store) { Register = _context.Register },
        "make_payments" => new MakePaymentsView(_context),
        "customer_groups" => new CustomerGroupManagerView(_context.Store) { Register = _context.Register },
        "business_location" => new BusinessLocationManagerView(_context.Store) { Register = _context.Register },
        "employees" => new EmployeeManagerView(_context.Store) { Register = _context.Register },
        "access_rights" => new AccessRightsView(_context),
        "estimates" => new EstimateManagerView(_context),
        "reports" => new ReportsManagerView(_context),
        "barcode_printing" => new BarcodePrintingView(_context),
        "settings" => new SettingsHubView(_context),
        _ => new SetUpPlaceholderView(module),
    };

    private void OpenById(string id) => Open(SetUpModules.Get(id));

    private void ShowWelcome()
    {
        _selectedId = null;
        Host.Content = WelcomePage;
        Title = "Set-Up";
        ShowNav();
    }

    // ================= Footer =================

    private void Back_Click(object sender, RoutedEventArgs e) => ShowWelcome();

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        InitializingWindow.While(this, BusyKind.Backup, () => { }, holdMs: 450);
        MessageWindow.ShowInfo(this, "Backup Database",
            "SmartPOS keeps this session's data in memory, so there is no database file to write yet. Backup will save a real file once a database is connected.");
    }

    private void Restore_Click(object sender, RoutedEventArgs e)
    {
        InitializingWindow.While(this, BusyKind.Restore, () => { }, holdMs: 450);
        MessageWindow.ShowInfo(this, "Restore Database", "Restoring a database backup is not built yet.");
    }

    private void LoadSample_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Load Sample Database", "The sample data is already loaded. Restart SmartPOS to load it again.");

    private void Dashboard_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "DashBoard", "DashBoard is not built yet.");

    private void About_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "About Us", "SmartPOS v1\nPoint of sale for retail stores.");

    private void MainScreen_Click(object sender, RoutedEventArgs e) => Close();

    // ================= Keys =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (ctrl && e.Key == Key.F && Host.Content == WelcomePage)
        {
            SetSearchMode(true);
            e.Handled = true;
        }
        else if (ctrl && e.Key == Key.PageDown && !_searchMode)
        {
            TurnPage(1);
            e.Handled = true;
        }
        else if (ctrl && e.Key == Key.PageUp && !_searchMode)
        {
            TurnPage(-1);
            e.Handled = true;
        }
    }
}
