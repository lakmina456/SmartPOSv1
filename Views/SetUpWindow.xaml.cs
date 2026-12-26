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
    public string AutomationName => $"Set-Up Page {Number}";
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
        // The list pages of 17-20 (SetUpListSpecs) reach the billing register and catalog through this.
        SetUpContextHolder.Context = context;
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
        NavList.Children.Clear();
        foreach (var item in modules.Select(m => new SetUpNavItem(m, m.Id == _selectedId)))
        {
            var button = new Button
            {
                DataContext = item,
                Style = (Style)FindResource("NavTile"),
                Width = 98,
                Height = 76,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
            };
            System.Windows.Automation.AutomationProperties.SetName(button, item.Module.Caption);
            button.Click += NavTile_Click;
            NavList.Children.Add(button);
        }
        PageDots.Visibility = _searchMode ? Visibility.Hidden : Visibility.Visible;
        PageDots.Children.Clear();
        foreach (var i in Enumerable.Range(0, Layout.PageCount))
        {
            var dot = new SetUpPageDot(i + 1, i == Layout.Page);
            var button = new Button
            {
                DataContext = dot,
                Content = dot.Number.ToString(),
                Tag = dot.IsCurrentText,
                ToolTip = dot.ToolTip,
                Style = (Style)FindResource("SetUpPageDot"),
            };
            System.Windows.Automation.AutomationProperties.SetName(button, dot.AutomationName);
            button.Click += PageDot_Click;
            PageDots.Children.Add(button);
        }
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
            case Key.Enter when NavList.Children.Count > 0 && NavList.Children[0] is Button { DataContext: SetUpNavItem first }:
                Open(first.Module);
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
        if (NavList.Children.Count > 0 && NavList.Children[0] is Button button)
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

    private void Reorder_Click(object sender, RoutedEventArgs e) => Reorder();

    /// <summary>The Setup Button Reorder Manager, also opened by Settings > Rearrange (0168).</summary>
    private void Reorder()
    {
        var dialog = new SetupReorderWindow(Layout, _context.Store) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        Layout.CopyFrom(dialog.Result);
        // Kept per login, so it comes back after a restart and another login can copy it (tutorial D468).
        _context.Store.Settings.Set(SetUpLayout.SettingKey(_context.Store.CurrentLogin), Layout.ToText());
        try { _context.Store.PersistSettings(); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(this, "Set-Up", ex.Message); }
        if (_selectedId is not null && !Layout.Order.Contains(_selectedId)) ShowWelcome();
        ShowNav();
    }

    // ================= Opening a function =================

    /// <summary>Opens a function: inside the window when built here, in its own window when built earlier, else a placeholder.</summary>
    public void Open(SetUpModule module)
    {
        if (module.Right.Length > 0 && !Access.Allows(this, _context.Store, module.Right)) return;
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
        id is "categories" or "stock_ledger";

    /// <summary>
    /// Functions whose screen is a window of its own (the pickers of 07_Items and 08_GRN_Purchase, opened here as
    /// managers): Categories (0055) and the Stock Ledger (09/0070) for all items. Tax Management is now the page of
    /// 18_SetUp_Page3/0159, whose Add tile opens the tax manager of 0056.
    /// </summary>
    private bool OpenManagerWindow(string id)
    {
        Window? window = id switch
        {
            "categories" => new CategoryManagerWindow(_context.Store, isPicker: false),
            "stock_ledger" => new StockLedgerWindow(_context, null, null),
            _ => null,
        };
        if (window is null) return false;
        window.Owner = this;
        window.ShowDialog();
        // The page on show may list what the manager changed (an item's category, a GRN's supplier).
        if (Host.Content is ISetUpPage page) page.Refresh();
        return true;
    }

    private FrameworkElement CreatePage(SetUpModule module) => BuildPage(module, _context, OpenById, Reorder);

    /// <summary>
    /// The page of a Set-Up function. Static so the billing screen's tool strip can open one in a window of its own
    /// (Views/PageHostWindow): GRN Manager, Gift Card Manager, Daily Sales Manager and the other catalogue buttons.
    /// </summary>
    public static FrameworkElement BuildPage(SetUpModule module, SetUpContext context, Action<string>? openById = null, Action? reorder = null) => module.Id switch
    {
        "items" => new ItemManagerView(context, openById ?? (_ => { })),
        "grn" => new GrnManagerView(context),
        "manage_stock" => new ManageStockView(context),
        "transfer_stock" => new TransferStockView(context),
        "warehouses" => new WarehouseManagerView(context.Store) { Register = context.Register },
        "cash_registers" => new CashRegisterManagerView(context.Store, isPicker: false, context.Register) { Register = context.Register, Context = context },
        "customers" => new CustomerManagerView(context.Store) { Register = context.Register, Context = context },
        "suppliers" => new SupplierManagerView(context.Store) { Register = context.Register },
        "make_payments" => new MakePaymentsView(context),
        // behaviour_map/25_Set_Up/deep/p1_07: a list of saved receive payments, not the entry window.
        "purchase_returns" => new PurchaseReturnManagerView(context),
        "receive_payments" => new ReceivePaymentManagerView(context),
        "customer_groups" => new CustomerGroupManagerView(context.Store) { Register = context.Register },
        "business_location" => new BusinessLocationManagerView(context.Store) { Register = context.Register },
        "employees" => new EmployeeManagerView(context.Store) { Register = context.Register },
        "access_rights" => new AccessRightsView(context),
        "estimates" => new EstimateManagerView(context),
        "reports" =>new ReportManagerView(context.Store, context) { Register = context.Register },
        "barcode_printing" => new BarcodePrintingView(context),
        // 17_SetUp_Page2 to 20_SetUp_Page4 (F74-F79).
        "item_locations" => new ItemLocationsView(context.Store),
        "cheques" => new ChequesView(context.Store),
        "transfer_cash" => new TransferCashView(context.Store, context.Register),
        "financial_transactions" => new FinancialTransactionsView(context.Store),
        "reorder_manager" => new ReorderManagementView(context.Store),
        "stock_transactions" => new StockTransactionsView(context.Store),
        "credit_card_slips" => new CreditCardSlipsView(context.Store),
        "measuring_units" => new MeasuringUnitsView(context.Store),
        "tax_management" => new TaxManagementView(context.Store),
        "daily_sales" => new DailySalesView(context.Store),
        "profit_loss" => new ItemProfitLossView(context.Store),
        "balance_sheet" => new StatementView(context.Store),
        "collections" => new CollectionsView(context.Store),
        "price_lists" => new PriceListsView(context.Store),
        "graph" => new GraphManagerView(context.Store),
        "settings" => new SettingsHubView(context.Store, reorder ?? (() => { })),
        "advance_bookings" => new TablePageView(context.Store, BookingSpecs.Manager(context)),
        _ when SetUpListSpecs.Get(module.Id) is { } spec => new TablePageView(context.Store, spec),
        // The 20 functions hidden by default (Gift Cards, Coupons, Loyalty Points, Round Offs...): Views/HiddenModuleSpecs.cs.
        _ when HiddenModuleSpecs.Get(module.Id, context.Store) is { } hidden => new TablePageView(context.Store, hidden),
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

    private void Backup_Click(object sender, RoutedEventArgs e) => DatabaseActions.Backup(this, _context.Store);

    private void Restore_Click(object sender, RoutedEventArgs e) => DatabaseActions.Restore(this, _context.Store);

    private void LoadSample_Click(object sender, RoutedEventArgs e) =>
        MessageWindow.ShowInfo(this, "Load Sample Database", "The sample data is already loaded. Restart SmartPOS to load it again.");

    private void Dashboard_Click(object sender, RoutedEventArgs e) =>
        new DashboardWindow(_context.Store) { Owner = this }.ShowDialog();

    private void About_Click(object sender, RoutedEventArgs e) =>
        new AboutWindow { Owner = this }.ShowDialog();

    private void MainScreen_Click(object sender, RoutedEventArgs e) => Close();

    // ================= Keys =================

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (ctrl && e.Key == Key.F)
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
