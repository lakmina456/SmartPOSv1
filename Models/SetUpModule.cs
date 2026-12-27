namespace SmartPOSv1.Models;

/// <summary>One function of the Set-Up side tool bar (06_SetUp_Hub). Icon = Assets/Toolbar/su_{Id}.png.</summary>
public sealed record SetUpModule(string Id, string Caption)
{
    public string Icon => $"/Assets/Toolbar/su_{Id}.png";

    /// <summary>The functionality that opens it (Access Rights), or empty: most rights stop an action, not the page.</summary>
    public string Right => Id switch { "manage_stock" => "Manage Stock - View", "settings" => "Settings - Change", _ => "" };
}

/// <summary>
/// All Set-Up functions in factory order: four pages of 16 (2 columns x 8 rows; page 4 has 11), then the ones
/// hidden by default. Captions as in 06_SetUp_Hub/0047-0050 and 0052.
/// </summary>
public static class SetUpModules
{
    public const int PageSize = 16;

    public static IReadOnlyList<SetUpModule> All { get; } =
    [
        // Page 1 (0047)
        new("items", "Items"), new("grn", "GRN"),
        new("manage_stock", "Manage Stock"), new("transfer_stock", "Transfer Stock"),
        new("cash_registers", "Cash Registers"), new("sales_invoices", "Sales Invoices"),
        new("customers", "Customers"), new("receive_payments", "Receive Payments"),
        new("suppliers", "Suppliers"), new("make_payments", "Make Payments"),
        new("business_location", "Business Location"), new("employees", "Employees"),
        new("sales_returns", "Sales Returns"), new("access_rights", "Access Rights"),
        new("reports", "Reports"), new("barcode_printing", "Barcode Printing"),
        // Page 2 (0048)
        new("warehouses", "Warehouses"), new("item_locations", "Item Locations"),
        new("cheques", "Cheques"), new("transfer_cash", "Transfer Cash"),
        new("financial_accounts", "Financial Accounts"), new("financial_transactions", "Financial Transactions"),
        new("sortings", "Sortings"), new("categories", "Categories"),
        new("reorder_manager", "Reorder Manager"), new("stock_transactions", "Stock Transactions"),
        new("stock_ledger", "Stock Ledger"), new("purchase_orders", "Purchase Orders"),
        new("purchase_returns", "Purchase Returns"), new("credit_card_slips", "Credit Card Slips"),
        new("measuring_units", "Measuring Units"), new("customer_groups", "Customer Groups"),
        // Page 3 (0049)
        new("offers", "Offers"), new("tax_management", "Tax Management"),
        new("banks", "Banks"), new("bank_accounts", "Bank Accounts"),
        new("daily_sales", "Daily Sales"), new("profit_loss", "Profit & Loss"),
        new("document_notes", "Document Notes"), new("settings", "Settings"),
        new("estimates", "Estimates"), new("deliveries", "Deliveries"),
        new("sms", "SMS"), new("databases", "Databases"),
        new("access_requests", "Access Requests"), new("schedules", "Schedules"),
        new("tax_structures", "Tax Structures"), new("companies", "Companies"),
        // Page 4 (0050)
        new("balance_sheet", "Balance Sheet"), new("collections", "Collections"),
        new("event_logs", "Event Logs"), new("price_lists", "Price Lists"),
        new("time_token", "Time Token"), new("credit_note", "Credit Note"),
        new("supplier_cheque", "Supplier Cheque"), new("graph", "Graph"),
        new("advance_bookings", "Advance Bookings"), new("time_in_out", "Time In Time Out"), new("drill_downs", "Drill Downs"),
        // Hidden by default (0052)
        new("packages", "Packages"), new("exchange_items", "Exchange Items"),
        new("finance_agencies", "Finance Agencies"), new("penalties", "Penalties"),
        new("coupons", "Coupons"), new("appointments", "Appointments"),
        new("dining_tables", "Dining Tables"), new("customer_receipts", "Customer Receipts"),
        new("make_plans", "Make Plans"), new("customer_items", "Customer Items"),
        new("data_movement", "Data Movement"), new("gift_cards", "Gift Cards"),
        new("make_break", "Make & Break"), new("loyalty_points", "Loyalty Points"),
        new("notes", "Notes"), new("labels", "Labels"),
        new("cr_sessions", "CR Sessions"), new("wish_lists", "Wish Lists"),
        new("transfer_data", "Transfer Data"), new("round_offs", "Round Offs"),
    ];

    /// <summary>Number of functions shown on the four pages before anything is hidden or moved.</summary>
    public const int DefaultVisibleCount = 59;

    public static SetUpModule Get(string id) => All.First(m => m.Id == id);
}

/// <summary>
/// The Set-Up side tool bar layout for this session: the order of the shown functions (cut into pages of 16) and the
/// hidden ones. Reorder Manager edits a copy and saves it back; reopening Set-Up keeps it until the app closes.
/// </summary>
public sealed class SetUpLayout
{
    public List<string> Order { get; } = [];
    public List<string> Hidden { get; } = [];

    /// <summary>Window state Set-Up was left in (06_SetUp_Hub/0236 reopens restored after it was restored).</summary>
    public bool Maximized { get; set; } = true;
    public int Page { get; set; }

    public SetUpLayout() => Reset();

    public int PageCount => Math.Max(1, (Order.Count + SetUpModules.PageSize - 1) / SetUpModules.PageSize);

    public IReadOnlyList<SetUpModule> PageItems(int page) =>
        Order.Skip(page * SetUpModules.PageSize).Take(SetUpModules.PageSize).Select(SetUpModules.Get).ToList();

    public void Reset()
    {
        Order.Clear();
        Hidden.Clear();
        Order.AddRange(SetUpModules.All.Take(SetUpModules.DefaultVisibleCount).Select(m => m.Id));
        Hidden.AddRange(SetUpModules.All.Skip(SetUpModules.DefaultVisibleCount).Select(m => m.Id));
    }

    public SetUpLayout Clone()
    {
        var copy = new SetUpLayout { Maximized = Maximized, Page = Page };
        copy.CopyFrom(this);
        return copy;
    }

    public void CopyFrom(SetUpLayout other)
    {
        Order.Clear();
        Order.AddRange(other.Order);
        Hidden.Clear();
        Hidden.AddRange(other.Hidden);
        Page = Math.Min(Page, PageCount - 1);
    }

    /// <summary>The stored form: shown ids, then hidden ids.</summary>
    public string ToText() => $"{string.Join(',', Order)}|{string.Join(',', Hidden)}";

    /// <summary>Takes a stored layout; the factory one when nothing is stored. A button added since stays where the factory puts it.</summary>
    public void Load(string stored)
    {
        Reset();
        var parts = stored.Split('|');
        if (parts.Length != 2) return;
        var known = SetUpModules.All.Select(m => m.Id).ToHashSet();
        List<string> Read(string text) => text.Split(',', StringSplitOptions.RemoveEmptyEntries).Where(known.Contains).Distinct().ToList();
        var (shown, hidden) = (Read(parts[0]), Read(parts[1]));
        if (shown.Count == 0) return;
        var added = known.Except(shown).Except(hidden).ToHashSet();
        shown.AddRange(Order.Where(added.Contains));
        hidden.AddRange(Hidden.Where(added.Contains));
        Order.Clear();
        Order.AddRange(shown);
        Hidden.Clear();
        Hidden.AddRange(hidden);
    }

    /// <summary>The setting that keeps a login's layout.</summary>
    public static string SettingKey(string login) => "ui.setup." + login;

    public void Hide(string id)
    {
        if (!Order.Remove(id)) return;
        Hidden.Add(id);
    }

    /// <summary>Shows a hidden function again at the end of the last page.</summary>
    public void Unhide(string id)
    {
        if (!Hidden.Remove(id)) return;
        Order.Add(id);
    }

    /// <summary>Interchange (Alt): the two functions swap places.</summary>
    public void Interchange(string a, string b)
    {
        int i = Order.IndexOf(a), j = Order.IndexOf(b);
        if (i < 0 || j < 0 || i == j) return;
        (Order[i], Order[j]) = (Order[j], Order[i]);
    }

    /// <summary>Insert (Shift): the moved function takes the target's place and the rest shift along.</summary>
    public void Insert(string moved, string target)
    {
        var to = Order.IndexOf(target);
        if (to < 0 || moved == target || !Order.Remove(moved)) return;
        Order.Insert(Math.Min(to, Order.Count), moved);
    }

    /// <summary>Grouping (Ctrl): the moved function goes right after the target, so related functions sit together.</summary>
    public void Group(string moved, string target)
    {
        if (moved == target || !Order.Remove(moved)) return;
        var to = Order.IndexOf(target);
        Order.Insert(to + 1, moved);
    }
}
