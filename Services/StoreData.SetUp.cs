using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Data of Set-Up pages 2 to 4 (folders 17, 18, 20), Settings (19) and the Dashboard (21). Master lists without a
/// model of their own live in <see cref="Table"/>; cheques, card slips, financial transactions, daily sales, profit
/// and the statements are worked out from the invoices, returns, GRNs and stock moves this session already keeps.
/// Persists through SetupMisc when DatabaseSession is attached (Phase 3 slice 13).
/// </summary>
public sealed partial class StoreData
{
    private readonly Dictionary<string, List<SetUpRecord>> _tables = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _numbers = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The Settings dialogs' values (19_Settings).</summary>
    public AppSettings Settings { get; } = new();

    public List<ChequeRecord> Cheques { get; } = [];
    public List<GraphDefinition> Graphs { get; } = [];

    /// <summary>Item Locations (0141): rack / shelf of an item in a warehouse, by "warehouse|item code".</summary>
    public Dictionary<string, string> ItemLocations { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Reorder Management (0149): maximum and re-order quantity by item code (minimum is the item's reorder level).</summary>
    public Dictionary<string, (decimal Maximum, decimal ReorderQty, decimal WebShopMinimum)> ReorderExtras { get; } = [];

    /// <summary>Measuring Units (0156): sort index and colour by unit name.</summary>
    public Dictionary<string, (int SortIndex, string Color)> UnitExtras { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Tax Management (0159): a business location's own value for a tax, by "location|tax".</summary>
    public Dictionary<string, decimal> TaxOverrides { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Credit Card Slips (0155): status of a slip by approval number (Received until deposited).</summary>
    public Dictionary<string, string> CardSlipStatus { get; } = [];

    public List<SetUpRecord> Table(string name)
    {
        if (!_tables.TryGetValue(name, out var list)) _tables[name] = list = [];
        return list;
    }

    /// <summary>Next document number of a list: prefix + 5 digits ("SP-P00001", "B00001").</summary>
    public string NextNumber(string table, string prefix, bool take = true)
    {
        var next = _numbers.TryGetValue(table, out var n) ? n : 1;
        if (take) _numbers[table] = next + 1;
        return $"{prefix}{next:00000}";
    }

    private int? NextValueOf(string table) => _numbers.TryGetValue(table, out var next) ? next : null;

    public SetUpRecord AddRow(string table, params (string Key, object? Value)[] values)
    {
        var row = new SetUpRecord(table);
        foreach (var (k, v) in values) row[k] = v;
        Table(table).Add(row);
        return row;
    }

    /// <summary>The fields a category tree goes down by, top first. An unknown or empty tree counts as Default: Category, Brand, Type.</summary>
    public IReadOnlyList<string> CategoryTreeOrder(string tree) =>
        Table("category_trees").FirstOrDefault(r => string.Equals(r.Text("Name"), tree, StringComparison.OrdinalIgnoreCase))?.List("Order") is { Count: > 0 } order
            ? order : ["Category", "Brand", "Type"];

    // ================= Event log (20_SetUp_Page4/0216) =================

    public void LogEvent(string code, string name, string narration, string login = "Admin")
    {
        Table("event_logs").Insert(0, NewRow("event_logs", ("EventDate", DateTime.Now), ("EventCode", code), ("EventName", name),
            ("Narration", narration), ("Login", login), ("ClientIP", "127.0.0.1"), ("Computer", Environment.MachineName)));
        PersistSetupMisc();
    }

    /// <summary>Seeds hidden-module sample rows when missing, then builds a DB snapshot.</summary>
    public SetupMiscSnapshot CaptureSetupMiscSnapshot()
    {
        PrepareHiddenModulesForSync();
        return new SetupMiscSnapshot(
            Cheques.ToList(),
            Graphs.ToList(),
            _tables.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<SetUpRecord>)kv.Value.ToList(), StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, int>(_numbers, StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, string>(ItemLocations, StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, (decimal, decimal, decimal)>(ReorderExtras, StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, (int, string)>(UnitExtras, StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, decimal>(TaxOverrides, StringComparer.OrdinalIgnoreCase),
            new Dictionary<string, string>(CardSlipStatus, StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>Replaces Set-Up misc masters from the database (Phase 3 sync pull).</summary>
    public void ApplySetupMiscSnapshot(SetupMiscSnapshot snapshot)
    {
        Cheques.Clear();
        Cheques.AddRange(snapshot.Cheques);
        Graphs.Clear();
        Graphs.AddRange(snapshot.Graphs);
        _tables.Clear();
        foreach (var (name, rows) in snapshot.Tables)
            _tables[name] = rows.Select(r => r.Clone()).ToList();
        _numbers.Clear();
        foreach (var (name, next) in snapshot.Numbers)
            _numbers[name] = next;
        ItemLocations.Clear();
        foreach (var (k, v) in snapshot.ItemLocations) ItemLocations[k] = v;
        ReorderExtras.Clear();
        foreach (var (k, v) in snapshot.ReorderExtras) ReorderExtras[k] = v;
        UnitExtras.Clear();
        foreach (var (k, v) in snapshot.UnitExtras) UnitExtras[k] = v;
        TaxOverrides.Clear();
        foreach (var (k, v) in snapshot.TaxOverrides) TaxOverrides[k] = v;
        CardSlipStatus.Clear();
        foreach (var (k, v) in snapshot.CardSlipStatus) CardSlipStatus[k] = v;
        _hiddenSeeded = true;
        LoadAccessRows();
        ItemUserFields.EnsureBuiltIn(this);
    }

    /// <summary>Rewrites cheques, graphs, generic Set-Up lists and extras to the database.</summary>
    public void PersistSetupMisc()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.SetupMisc.ReplaceAllAsync(CaptureSetupMiscSnapshot()).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save Set-Up data to the database.\n" + ex.Message, ex); }
    }

    /// <summary>Rewrites only these Set-Up tables (a sale paid by gift card or with a coupon, a Set-Up page that writes no event log).</summary>
    public void PersistTables(params string[] names)
    {
        if (_seeding || _hiddenSeeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try
        {
            foreach (var name in names) session.SetupMisc.ReplaceTableAsync(name, Table(name), NextValueOf(name)).GetAwaiter().GetResult();
        }
        catch (Exception ex) { throw new InvalidOperationException("Could not save Set-Up data to the database.\n" + ex.Message, ex); }
    }

    /// <summary>Writes AppSettings into ConfigSettings when a database session is attached.</summary>
    public void PersistSettings() => PersistSettings(Settings.Snapshot());

    /// <summary>Saves the values of a Settings window, then uses them. When the save fails, nothing has changed.</summary>
    public void ChangeSettings(IEnumerable<KeyValuePair<string, string>> values)
    {
        Require("Settings - Change");
        var changed = values.ToDictionary(v => AppSettings.KeyFor(v.Key, CurrentLogin), v => v.Value, StringComparer.OrdinalIgnoreCase);
        var all = new Dictionary<string, string>(Settings.Snapshot(), StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in changed) all[key] = value;
        PersistSettings(all);
        Settings.Apply(changed);
    }

    private void PersistSettings(IReadOnlyDictionary<string, string> values)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Settings.UpsertManyAsync(values).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save settings to the database.\n" + ex.Message, ex); }
    }

    private static SetUpRecord NewRow(string table, params (string Key, object? Value)[] values)
    {
        var row = new SetUpRecord(table);
        foreach (var (k, v) in values) row[k] = v;
        return row;
    }

    // ================= Cheques (0142) =================

    /// <summary>Adds a cheque for every cheque payment saved since the last look, so the list follows billing.</summary>
    public IReadOnlyList<ChequeRecord> SyncCheques()
    {
        foreach (var invoice in Invoices)
            foreach (var payment in invoice.Payments.Where(p => p.Mode == "Cheque"))
            {
                var number = payment.ChequeNumber.Length > 0 ? payment.ChequeNumber : $"{invoice.Number}-CHQ";
                if (Cheques.Any(c => c.ChequeNumber == number && c.InvoiceNumber == invoice.Number)) continue;
                Cheques.Add(new ChequeRecord
                {
                    BusinessLocation = invoice.BusinessLocation.Length > 0 ? invoice.BusinessLocation : LocationOfRegister(invoice.CashRegister),
                    CustomerName = invoice.Customer.Length > 0 ? invoice.Customer : "Cash Customer",
                    ChequeNumber = number, ChequeDate = payment.Date.Date, ChequeAmount = payment.Amount,
                    ReceivedBankName = payment.BankName, InvoiceNumber = invoice.Number, LastUpdatedDate = payment.Date,
                    Note = $"- Created for Sales Invoice Reference Number: {invoice.Number}",
                });
            }
        return Cheques;
    }

    private string LocationOfRegister(string register) =>
        Locations.FirstOrDefault(l => l.Registers.Any(r => r.Name == register))?.ShopName ?? Locations[0].ShopName;

    // ================= Credit card slips (0155) =================

    public sealed record CardSlipRow(CardSlip Slip, CashRegisterInfo Register, string CardHolderName, string BankName, string LoginName)
    {
        public string ApprovalNumber => Slip.ApprovalNumber;
        public DateTime Date => Slip.Date;
        public decimal Amount => Slip.Amount;
        public string RegisterNumber => Register.RegisterNumber;
        public string RegisterName => Register.RegisterName;
        public string LocationName => Register.LocationName;
        public string Status { get; set; } = "Received";
    }

    public IReadOnlyList<CardSlipRow> CardSlipRows()
    {
        var holders = Invoices.SelectMany(i => i.Payments.Where(p => p.Mode == "Card").Select(p => (p, i)))
            .GroupBy(x => x.p.Date).ToDictionary(g => g.Key, g => g.First());
        return Locations.SelectMany(l => l.Registers).SelectMany(r => r.CardSlips.Select(s =>
        {
            holders.TryGetValue(s.Date, out var source);
            return new CardSlipRow(s, r, source.p?.CardHolderName is { Length: > 0 } h ? h : source.i?.Customer ?? "",
                source.p?.BankName ?? "", r.Login.Length > 0 ? r.Login : "Admin")
            { Status = CardSlipStatus.TryGetValue(s.ApprovalNumber, out var st) ? st : "Received" };
        })).OrderByDescending(r => r.Date).ToList();
    }

    // ================= Statements (0213, 0214) =================

    /// <summary>
    /// Value of all stock at a moment (Opening / Closing Stock of the statements): at the last purchase price, or with
    /// <paramref name="fifo"/> at what the units still there cost, the oldest having left first (tutorial D197).
    /// </summary>
    public decimal StockValue(DateTime asOn, bool fifo = false, string company = "")
    {
        var inCompany = WarehouseFilter(company);
        var received = fifo
            ? Grns.Where(g => g.Status == GrnStatus.Saved && g.Date <= asOn && inCompany(g.Warehouse)).OrderByDescending(g => g.Date).SelectMany(g => g.Lines).ToLookup(l => l.Product.Code)
            : null;
        var total = 0m;
        foreach (var group in Catalog.StockMoves.Where(m => m.Date <= asOn && inCompany(Catalog.WarehouseOf(m))).GroupBy(m => m.ItemCode))
            if (Catalog.FindByCode(group.Key) is { } product)
            {
                var left = Math.Max(0, group.Sum(m => m.Quantity));
                foreach (var line in received?[group.Key] ?? [])
                {
                    var units = Math.Min(left, line.SalesQuantity);
                    total += units * line.PurchasePriceForItem;
                    left -= units;
                }
                // Units no GRN accounts for (opening stock) have no price of their own.
                total += left * product.Cost;
            }
        return Math.Round(total, 2);
    }

    /// <summary>Test for the business locations of a company; an empty name takes every location.</summary>
    private Func<string, bool> LocationFilter(string company)
    {
        if (company.Length == 0) return _ => true;
        var shops = Locations.Where(l => l.CompanyName == company).Select(l => l.ShopName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return shops.Contains;
    }

    /// <summary>Test for the warehouses of a company's locations; an empty name takes every warehouse. Stock in a warehouse that
    /// is not in the list belongs to the first location, so that no stock is left out.</summary>
    private Func<string, bool> WarehouseFilter(string company)
    {
        if (company.Length == 0) return _ => true;
        var companies = Warehouses.GroupBy(w => w.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Location.CompanyName, StringComparer.OrdinalIgnoreCase);
        return name => companies.GetValueOrDefault(name, Locations[0].CompanyName) == company;
    }

    private const string ProfitLine = "Profit & Loss A/c", OpeningStockMove = "OPENING STOCK";

    /// <summary>Lines of the statements in the order of the live original (E-129). It has no Capital Account or Indirect Incomes figures, so their places are assumed.</summary>
    private static readonly string[] BalanceSheetGroups = ["Capital Account", "Current Liabilities", "Current Assets"],
        ProfitAndLossGroups = ["Direct Expenses", "Indirect Expenses", "Indirect Incomes", "Sales Accounts", "Purchase Accounts"];

    /// <summary>
    /// The statement line an account belongs to: cash, banks and debtors are Current Assets; creditors and taxes are Current
    /// Liabilities. An account without a group stands under its own type.
    /// </summary>
    private static string StatementGroupOf(SetUpRecord account) => account.Text("AccountGroup") switch
    {
        "Bank Accounts" or "Cash-in-hand" or "Sundry Debtors" => "Current Assets",
        "Duties & Taxes" or "Sundry Creditors" => "Current Liabilities",
        "" => account.Text("AccountType") == "Profit And Loss" ? "Indirect Expenses" : "Capital Account",
        var group => group,
    };

    /// <summary>Debit minus credit of each statement group between two moments.</summary>
    private Dictionary<string, decimal> GroupBalances(DateTime from, DateTime to, string company)
    {
        var groups = Table("financial_accounts").GroupBy(a => a.Text("AccountName"), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => StatementGroupOf(g.First()), StringComparer.OrdinalIgnoreCase);
        return AccountBalances(from, to, company).GroupBy(b => groups.GetValueOrDefault(b.Key, "Capital Account"))
            .ToDictionary(g => g.Key, g => g.Sum(b => b.Value));
    }

    /// <summary>Balance of every account between two moments, both included: debit minus credit.</summary>
    public Dictionary<string, decimal> AccountBalances(DateTime from, DateTime to, string company = "")
    {
        var inCompany = LocationFilter(company);
        return FaPostings().Where(p => p.TransactionDate >= from && p.TransactionDate <= to && inCompany(p.BusinessLocation))
            .GroupBy(p => p.AccountName).ToDictionary(g => g.Key, g => g.Sum(p => p.DebitAmount - p.CreditAmount));
    }

    /// <summary>Value of the stock before a period.</summary>
    private decimal StockBefore(DateTime from, bool fifo, string company) => from == DateTime.MinValue ? 0 : StockValue(from.AddTicks(-1), fifo, company);

    /// <summary>Value of the opening stock entered within a period. No account entry covers it.</summary>
    private decimal OpeningStockEntered(DateTime from, DateTime to, string company)
    {
        var inCompany = WarehouseFilter(company);
        return Math.Round(Catalog.StockMoves
            .Where(m => m.DocumentType == OpeningStockMove && m.Date >= from && m.Date <= to && inCompany(Catalog.WarehouseOf(m)))
            .Sum(m => m.Quantity * (Catalog.FindByCode(m.ItemCode)?.Cost ?? 0)), 2);
    }

    /// <summary>Profit And Loss: debit balances and the opening stock left, credit balances and the closing stock right.</summary>
    public Statement ProfitAndLoss(DateTime from, DateTime to, bool fifo = false, string company = "")
    {
        var groups = GroupBalances(from, to, company);
        var lines = GroupLines(groups, ProfitAndLossGroups);
        lines.Add(("Opening Stock", StockBefore(from, fifo, company) + OpeningStockEntered(from, to, company)));
        lines.Add(("Closing Stock", -StockValue(to, fifo, company)));
        return new(Side(lines, 1), Side(lines, -1));
    }

    /// <summary>
    /// Balance Sheet: credit balances left, debit balances right, a profit left and a loss right. The stock counts with its change
    /// in the period, as part of Current Assets or with <paramref name="showStock"/> as the line Closing Stock.
    /// </summary>
    public Statement BalanceSheet(DateTime from, DateTime to, bool fifo = false, bool showStock = false, string company = "")
    {
        var groups = GroupBalances(from, to, company);
        var stock = StockValue(to, fifo, company) - StockBefore(from, fifo, company);
        if (!showStock) groups["Current Assets"] = groups.GetValueOrDefault("Current Assets") + stock;
        var lines = GroupLines(groups, BalanceSheetGroups);
        if (showStock) lines.Add(("Closing Stock", stock));
        var result = ProfitAndLoss(from, to, fifo, company);
        var (left, right) = (Side(lines, -1), Side(lines, 1));
        (result.RightDifference > 0 ? right : left).Add(new(ProfitLine, result.LeftDifference + result.RightDifference));
        return new(left, right);
    }

    /// <summary>Trial Balance: debit balances left, credit balances right; the opening stock entered in the period is in Current Assets.</summary>
    public Statement TrialBalance(DateTime from, DateTime to, string company = "")
    {
        var groups = GroupBalances(from, to, company);
        groups["Current Assets"] = groups.GetValueOrDefault("Current Assets") + OpeningStockEntered(from, to, company);
        var lines = GroupLines(groups, [.. BalanceSheetGroups, .. ProfitAndLossGroups]);
        return new(Side(lines, 1), Side(lines, -1));
    }

    private static List<(string Name, decimal Debit)> GroupLines(Dictionary<string, decimal> groups, string[] order) =>
        order.Select(name => (name, groups.GetValueOrDefault(name))).ToList();

    /// <summary>The lines with a debit (sign 1) or a credit (sign -1) balance.</summary>
    private static List<StatementLine> Side(List<(string Name, decimal Debit)> lines, int sign) =>
        lines.Where(l => l.Debit * sign > 0).Select(l => new StatementLine(l.Name, l.Debit * sign)).ToList();

    /// <summary>
    /// The accounts behind a statement line that had an entry up to <paramref name="to"/>, by name, or null for a stock line.
    /// Profit &amp; Loss A/c stands for all accounts of the Profit And Loss groups.
    /// </summary>
    public IReadOnlyList<SetUpRecord>? AccountsOfLine(string line, DateTime to, string company = "")
    {
        if (line is "Opening Stock" or "Closing Stock") return null;
        string[] groups = line == ProfitLine ? ProfitAndLossGroups : [line];
        var used = AccountBalances(DateTime.MinValue, to, company);
        return Table("financial_accounts").Where(a => groups.Contains(StatementGroupOf(a)) && used.ContainsKey(a.Text("AccountName")))
            .OrderBy(a => a.Text("AccountName"), StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    // ================= Item-wise sales and profit (0165, 0166) =================

    public sealed record ItemSalesRow(Product Item, decimal SalesQuantity, decimal SalesAmount, decimal ReturnQuantity, decimal ReturnAmount,
        decimal ReceivedQuantity, decimal PurchaseAmount, string Warehouse)
    {
        public string Barcode => Item.Barcode;
        public string ItemName => Item.Name;
        public string Name => Item.Name;
        public string SearchCode => Item.SearchCode;
        public string Category => Item.Category;
        public string Brand => Item.Brand;
        public string ItemType => Item.ItemType;
        public string Unit => Item.Unit;
        public decimal TotalAmount => SalesAmount - ReturnAmount;
        public decimal TotalQuantity => SalesQuantity - ReturnQuantity;
        /// <summary>Sale Purchase Difference: net sales against their cost at the item's purchase price.</summary>
        public decimal SalePurchaseDifference => TotalAmount - TotalQuantity * Item.Cost;
        public decimal SalesPrice => SalesQuantity == 0 ? Item.Price : Math.Round(SalesAmount / SalesQuantity, 2);
    }

    /// <param name="withTime">Compare the full date and time against <paramref name="from"/> / <paramref name="to"/>
    /// (Daily Sales Drill Down "Time Range"); otherwise whole days.</param>
    public IReadOnlyList<ItemSalesRow> ItemSales(DateTime from, DateTime to, string? location = null, bool withTime = false)
    {
        bool InRange(DateTime d) => InPeriod(d, from, to, withTime);
        bool AtLocation(string register, string loc) => AtBusinessLocation(register, loc, location);
        var sold = Invoices.Where(i => !i.IsCanceled && InRange(i.SavedAt) && AtLocation(i.CashRegister, i.BusinessLocation))
            .SelectMany(i => i.Lines).GroupBy(l => l.Product.Code)
            .ToDictionary(g => g.Key, g => (Qty: g.Sum(l => l.Quantity), Amount: g.Sum(l => l.LineTotal)));
        var returned = Returns.Where(r => InRange(r.Date) && AtLocation(r.CashRegister, r.BusinessLocation))
            .SelectMany(r => r.Items).GroupBy(i => i.Line.Product.Code)
            .ToDictionary(g => g.Key, g => (Qty: g.Sum(i => i.Line.Quantity), Amount: g.Sum(i => i.Line.LineTotal)));
        var received = Grns.Where(g => g.Status == GrnStatus.Saved && InRange(g.Date) && (location is null || g.BusinessLocation == location))
            .SelectMany(g => g.Lines).GroupBy(l => l.Product.Code)
            .ToDictionary(g => g.Key, g => (Qty: g.Sum(l => l.Quantity * l.Product.SalesUnitsPerPurchaseUnit), Amount: g.Sum(l => l.SubTotalAfterTax)));
        return Catalog.All().Where(p => sold.ContainsKey(p.Code) || returned.ContainsKey(p.Code) || received.ContainsKey(p.Code))
            .Select(p => new ItemSalesRow(p,
                sold.TryGetValue(p.Code, out var s) ? s.Qty : 0, s.Amount,
                returned.TryGetValue(p.Code, out var r) ? r.Qty : 0, r.Amount,
                received.TryGetValue(p.Code, out var g) ? g.Qty : 0, g.Amount, Catalog.DefaultWarehouse))
            .OrderBy(r => r.ItemName).ToList();
    }

    private static bool InPeriod(DateTime d, DateTime from, DateTime to, bool withTime) =>
        withTime ? d >= from && d <= to : d.Date >= from.Date && d.Date <= to.Date;

    private bool AtBusinessLocation(string register, string documentLocation, string? location) =>
        location is null || (documentLocation.Length > 0 ? documentLocation : LocationOfRegister(register)) == location;

    /// <summary>One sold or returned line of an item (Daily Sales Drill Down > View Sales Invoices / View Sales Returns).</summary>
    public sealed record ItemDocumentLine(string Number, string AdvanceBookingNumber, DateTime Date, string Item, decimal Quantity, decimal Amount, string Customer);

    /// <summary>Lines of <paramref name="code"/> on saved invoices in the period, oldest first, one row per invoice line.</summary>
    public IReadOnlyList<ItemDocumentLine> ItemInvoiceLines(string code, DateTime from, DateTime to, string? location, bool withTime) =>
        Invoices.Where(i => !i.IsCanceled && InPeriod(i.SavedAt, from, to, withTime) && AtBusinessLocation(i.CashRegister, i.BusinessLocation, location))
            .OrderBy(i => i.SavedAt)
            .SelectMany(i => i.Lines.Where(l => l.Product.Code == code)
                .Select(l => new ItemDocumentLine(i.Number, "", i.SavedAt, l.Product.Name, l.Quantity, l.LineTotal, i.Customer)))
            .ToList();

    /// <summary>Lines of <paramref name="code"/> on sales returns in the period, oldest first.</summary>
    public IReadOnlyList<ItemDocumentLine> ItemReturnLines(string code, DateTime from, DateTime to, string? location, bool withTime) =>
        Returns.Where(r => InPeriod(r.Date, from, to, withTime) && AtBusinessLocation(r.CashRegister, r.BusinessLocation, location))
            .OrderBy(r => r.Date)
            .SelectMany(r => r.Items.Where(i => i.Line.Product.Code == code)
                .Select(i => new ItemDocumentLine(r.Number, "", r.Date, i.Line.Product.Name, i.Line.Quantity, i.Line.LineTotal, r.Customer)))
            .ToList();

    // ================= Seed =================

    private void SeedSetUpData()
    {
        var today = DateTime.Today;
        var main = Locations[0].ShopName;
        ItemUserFields.EnsureBuiltIn(this);

        // The drawer's cheque (1,175.00) came with Kumari Silva's credit bill.
        var chequeInvoice = Invoices.LastOrDefault(i => i.Customer == "Kumari Silva");
        Cheques.Add(new ChequeRecord
        {
            BusinessLocation = main, CustomerName = "Kumari Silva", ChequeNumber = "004512", ChequeDate = today.AddDays(-1),
            ChequeAmount = 1175m, ReceivedBankName = "Commercial Bank", InvoiceNumber = chequeInvoice?.Number ?? "",
            LastUpdatedDate = today.AddDays(-1).AddHours(17),
            Note = chequeInvoice is null ? "" : $"- Created for Sales Invoice Reference Number: {chequeInvoice.Number}",
        });
        SyncCheques();

        AddRow("banks", ("BankCode", NextNumber("banks", "B")), ("BankName", "Commercial Bank"), ("IFSCCode", "CCEYLKLX"), ("Address1", "No. 21, Sir Razik Fareed Mawatha"),
            ("Address2", ""), ("City", "Colombo 01"), ("State", "Western"), ("Country", "Sri Lanka"), ("MobileNumber", "0112486000"));
        AddRow("banks", ("BankCode", NextNumber("banks", "B")), ("BankName", "Bank of Ceylon"), ("IFSCCode", "BCEYLKLX"), ("Address1", "No. 1, BOC Square"),
            ("Address2", "Bank of Ceylon Mawatha"), ("City", "Colombo 01"), ("State", "Western"), ("Country", "Sri Lanka"), ("MobileNumber", "0112446790"));
        AddRow("bank_accounts", ("BankName", "Commercial Bank"), ("BankAccountNumber", "1000234567"), ("SearchCode", "COMB"), ("Address1", "Union Place"),
            ("Address2", ""), ("City", "Colombo 02"), ("State", "Western"), ("AccountCreationDate", today.AddYears(-2)));

        foreach (var (name, code, type, desc) in new[]
        {
            ("Capital Account", "CAP", "Balance Sheet", "Owner's capital"), ("Cash-in-Hand", "CASH", "Balance Sheet", "Cash kept in the shop"),
            ("Bank Accounts", "BANK", "Balance Sheet", "Balances held in banks"),
            ("Sundry Debtors", "DEBT", "Balance Sheet", "Customers who owe the shop"),
            ("Sundry Creditors", "CRED", "Balance Sheet", "Suppliers the shop owes"),
            ("Duties & Taxes", "TAX", "Balance Sheet", "Taxes collected and paid"),
            ("Fixed Assets", "FIX", "Balance Sheet", "Furniture, fittings and equipment"), ("Loans (Liability)", "LOAN", "Balance Sheet", "Bank and other loans"),
            ("Stock-in-Hand", "STOCK", "Balance Sheet", "Value of goods in stock"),
            ("Direct Expenses", "DEXP", "Profit And Loss", "Freight and carriage inwards"),
            ("Indirect Expenses", "IEXP", "Profit And Loss", "Rent, salaries and utilities"), ("Direct Incomes", "DINC", "Profit And Loss", "Income from trading"),
            ("Indirect Incomes", "IINC", "Profit And Loss", "Interest and other income"),
            ("Discount Received", "DREC", "Profit And Loss", "Discounts received on purchases"),
        })
            AddRow("financial_accounts", ("AccountName", name), ("SearchCode", code), ("AccountType", type), ("Description", desc), ("IsAutoGenerated", true));

        AddRow("sortings", ("DocumentNumber", NextNumber("sortings", "SP-SD")), ("Date", today.AddDays(-9).AddHours(11)), ("Barcode", "8901234500787"),
            ("NeedToPrintBarcodeSticker", true), ("ItemName", "Basmati Rice 1 Kg"), ("SortQuantity", 10m), ("SalesMeasuringUnit", "Pcs"), ("Creator", "Admin"), ("Status", "Saved"));

        AddRow("purchase_orders", ("PONumber", NextNumber("purchase_orders", "SP-P")), ("POStatus", "Complete"), ("POType", "General PO"),
            ("PODate", today.AddDays(-40)), ("SupplierName", Suppliers.FirstOrDefault()?.Name ?? ""), ("CreatedBy", "Admin"), ("AutoGenerated", false));
        AddRow("purchase_orders", ("PONumber", NextNumber("purchase_orders", "SP-P")), ("POStatus", "Active"), ("POType", "General PO"),
            ("PODate", today.AddDays(-2)), ("SupplierName", Suppliers.LastOrDefault()?.Name ?? ""), ("CreatedBy", "Admin"), ("AutoGenerated", false));

        foreach (var type in new[] { "Buy X get Y Free", "Discount On Category", "Discount On Category Quantity Per Quantity", "Discount On Collection Item",
                     "Discount On Invoice Amount", "Discount On Item", "Free Item On Invoice" })
            AddRow("offer_types", ("Name", type), ("SortIndex", 0m), ("Color", ""));
        AddRow("offers", ("OfferName", "Weekend Snacks 10% Off"), ("OfferType", "Discount On Category"), ("OfferStartDate", today.AddDays(-3)),
            ("OfferEndDate", today.AddDays(27).AddHours(23).AddMinutes(59).AddSeconds(59)), ("IsActive", true), ("IsRepeated", true), ("WeekDays", "Saturday, Sunday"),
            ("RepeatedStartTime", "00:00"), ("RepeatedEndTime", "23:59"), ("IsAppliedForCoupon", false), ("PreferenceWeightage", 0m));

        AddRow("document_notes", ("NoteType", "Sales Invoice"), ("NoteText", "Goods once sold are exchanged within 7 days with the bill."));
        AddRow("document_notes", ("NoteType", "Purchase Order"), ("NoteText", "Please deliver before 10.00 a.m. on working days."));

        AddRow("estimates", ("BusinessLocation", main), ("EstimateNumber", NextNumber("estimates", "SP-E")), ("EstimateDate", today.AddDays(-4).AddHours(15)),
            ("GrandTotal", 2450m), ("TaxGrandTotal", 116.67m), ("TotalItemQty", 6m), ("CustomerName", "Ruwan Fernando"), ("MobileNumber", "0759876543"),
            ("BillingMobileNumber", "0759876543"), ("InvoiceNote", ""), ("HoldNote", ""), ("InvoiceStatus", "Estimate"));

        AddRow("databases", ("DatabaseName", "SmartPOS"), ("CreationDate", today.AddDays(-420)), ("Description", "Current database (sample data)"));
        AddRow("sms", ("Box", "In"), ("SmsDateTime", today.AddDays(-2).AddHours(10)), ("FromPhone", "0771234567"), ("SmsTo", "SmartPOS"), ("SmsBody", "SALES"));
        AddRow("access_requests", ("RequestedLogin", "kasun"), ("RequestDate", today.AddDays(-1).AddHours(16)), ("RequestReason", "Customer asked for 15% off"),
            ("FunctionalityName", "Spot Discount Above Limit"), ("PasswordName", "Manager"), ("Status", "Pending"), ("ApproverLogin", ""), ("ResponseDate", null),
            ("ResponseReason", ""), ("SMSCode", ""), ("SMSPhoneNumber", ""));
        AddRow("schedules", ("Code", NextNumber("schedules", "SCH")), ("Name", "Daily Sales Mail"), ("ScheduleType", "Daily"), ("NextScheduledAt", today.AddDays(1).AddHours(21)),
            ("IsActive", false), ("Status", "Waiting"), ("Action", "Email Report"), ("ReceiverName", "Owner"), ("Receiver", ""), ("Receiver2", ""),
            ("ReportName", "Daily Sales Summary"), ("LastRunDateTime", null), ("ErrorInfo", ""));

        foreach (var company in Locations.Select(l => l.CompanyName).Distinct())
        {
            var l = Locations.First(x => x.CompanyName == company);
            AddRow("companies", ("CompanyName", company), ("Address1", l.Address1), ("Address2", l.Address2), ("City", l.City), ("State", l.State),
                ("Country", l.Country), ("ZipCode", l.Pin), ("TelephoneNumber", l.Phone), ("MobileNumber", l.Mobile), ("Email", l.Email));
        }

        foreach (var (type, names) in new[] { ("Item", new[] { "New Arrivals", "Best Sellers" }), ("Customer", new[] { "Regular Buyers" }), ("Supplier", Array.Empty<string>()) })
            foreach (var (name, i) in names.Select((n, i) => (n, i)))
                AddRow("collections", ("ObjectType", type), ("CollectionName", name), ("DisplayIndex", (decimal)i + 1), ("ShowOnWebsite", type == "Item"),
                    ("Description", ""), ("IsQuickCollection", i == 0));

        AddRow("price_lists", ("Name", "Wholesale Pricelist"), ("IsFixedMarginPercentage", true), ("MarginPercent", CustomerGroups.FirstOrDefault(g => g.Name == "Wholesale")?.PriceDiscountPercent ?? 8.5m),
            ("CustomerGroup", "Wholesale"));

        AddRow("time_tokens", ("TokenNumber", NextNumber("time_tokens", "SP-TT")), ("TokenDate", today.AddHours(9).AddMinutes(30)), ("CustomerName", "Sunil Bandara"),
            ("ServiceName", "Gaming Zone"), ("StartTime", "09:30"), ("EndTime", "10:30"), ("Duration", "01:00"), ("TokenAmount", 500m), ("IsInvoiced", false),
            ("IsCancelled", false), ("InvoiceNumber", ""));
        AddRow("credit_notes", ("LocationName", main), ("Number", NextNumber("credit_notes", "SP-CN")), ("Date", today.AddDays(-15)),
            ("Supplier", Suppliers.FirstOrDefault()?.Name ?? ""), ("TotalAmount", 240m), ("AvailableAmount", 240m), ("Status", "Saved"), ("CreatedBy", "Admin"));
        foreach (var p in SupplierPayments.Where(p => p.Mode == "Cheque"))
            AddRow("supplier_cheques", ("BankName", "Commercial Bank"), ("ChequeStatus", "Issued"), ("FromAccount", "1000234567"), ("ChequeNumber", p.Number),
                ("ChequeDate", p.Date.Date), ("IssueDate", p.Date.Date), ("Amount", p.Amount), ("ToAccount", ""), ("TransactionType", "Supplier Payment"),
                ("SupplierName", p.Supplier.Name), ("BusinessLocationName", LocationOfRegister(p.CashRegister)));
        AddRow("time_in_out", ("Employee", Employees.FirstOrDefault()?.Name ?? "Admin"), ("TimeInDate", today.AddDays(-1).AddHours(8).AddMinutes(55)),
            ("TimeOutDate", today.AddDays(-1).AddHours(17).AddMinutes(10)), ("Duration", "08:15"), ("Role", "Cashier"), ("BusinessLocation", main), ("Note", ""));
        AddRow("drill_downs", ("Name", "Item Sales Drill Down"), ("SearchCode", "ISDD"), ("HotKey", ""), ("Description", "Sales of an item by day and invoice"),
            ("ModuleList", "Items, Sales Invoice"), ("UserGroups", "Administrators"));

        // Manage Item / Customer / ... User Field (0190-0194, 0204): the item form's Brand and Type are lookup fields.
        AddRow("item_fields", ("FieldName", "Brand"), ("DisplayText", "Brand"), ("FieldType", "Lookup Value"), ("DisplayIndex", 1m), ("IsNewField", false),
            ("RenameFieldName", ""), ("CurrentVersion", 6m), ("CurrentDefinitionDate", today.AddDays(-60)));
        AddRow("item_fields", ("FieldName", "Type"), ("DisplayText", "Type"), ("FieldType", "Lookup Value"), ("DisplayIndex", 2m), ("IsNewField", false),
            ("RenameFieldName", ""), ("CurrentVersion", 6m), ("CurrentDefinitionDate", today.AddDays(-60)));
        AddRow("email_settings", ("MailType", "System Email"), ("FromEmail", ""), ("FromName", "SmartPOS"), ("SmtpServer", ""), ("Port", 587m), ("UseSsl", true));
        AddRow("email_settings", ("MailType", "Online Product Enquiry Email"), ("FromEmail", ""), ("FromName", "SmartPOS"), ("SmtpServer", ""), ("Port", 587m), ("UseSsl", true));
        AddRow("category_trees", ("Name", "Default"), ("IsUsedForEShop", false), ("Order", CategoryTreeOrder("Default").ToList()));

        // Item Locations and reorder quantities of a few sample items.
        var warehouse = Catalog.DefaultWarehouse;
        foreach (var (code, rack) in new[] { ("T00071", "A1-01"), ("T00073", "A1-02"), ("T00075", "B2-01"), ("T00079", "C1-04") })
            ItemLocations[$"{warehouse}|{code}"] = rack;
        foreach (var p in Catalog.All().Where(p => p.ReorderLevel > 0))
            ReorderExtras[p.Code] = (p.ReorderLevel * 4, p.ReorderLevel * 2, 0);
        for (var i = 0; i < Catalog.Units.Count; i++) UnitExtras[Catalog.Units[i].Name] = (i + 1, "");

        Graphs.AddRange(
        [
            new() { Name = "Brand Wise Sales Report-Bar", Source = "BrandSales", ChartType = "Bar", SearchCode = "BSR" },
            new() { Name = "Brand Wise Stock In Date Range", Source = "BrandStock", ChartType = "Area", SearchCode = "BSD" },
            new() { Name = "Cash Register Amount Details-Pie", Source = "RegisterAmounts", ChartType = "Pie", SearchCode = "CRA" },
            new() { Name = "Category Wise Stock-StackedColumn", Source = "CategoryStock", ChartType = "StackedColumn", SearchCode = "CWS" },
            new() { Name = "Date Wise Profit Analysis Report-Funnel", Source = "DateProfit", ChartType = "Funnel", SearchCode = "DPF" },
            new() { Name = "Date Wise Profit Analysis Report-Pie", Source = "DateProfit", ChartType = "Pie", SearchCode = "DPP" },
        ]);
        foreach (var g in Graphs) g.CreationDate = g.LastUpdateDate = today.AddDays(-30);

        LogEvent("APP_START", "Application Started", $"SmartPOS started with the sample data ({Invoices.Count} invoices, {Grns.Count} GRNs).");
    }
}
