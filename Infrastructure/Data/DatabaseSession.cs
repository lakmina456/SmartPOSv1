using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Process-wide database session. Null / disabled until the user configures SQL Server.
/// Phase 2 wires settings only; later slices add repositories here.
/// </summary>
public sealed class DatabaseSession
{
    public static DatabaseSession? Current { get; private set; }

    public DbOptions Options { get; }
    public IDbConnectionFactory Factory { get; }
    public DbMigrator Migrator { get; }
    public ISettingsRepository Settings { get; }
    public IUserRepository Users { get; }
    public IRegisterRepository Registers { get; }
    public IItemRepository Items { get; }
    public ICustomerRepository Customers { get; }
    public IInvoiceRepository Invoices { get; }
    public ICashRepository Cash { get; }
    public ISalesReturnRepository SalesReturns { get; }
    public IGrnRepository Purchases { get; }
    public PurchaseReturnRepository PurchaseReturns { get; }
    public IStockRepository Stock { get; }
    public IReceivePaymentRepository ReceivedPayments { get; }
    public IReportRepository Reports { get; }
    public IPrinterSettingRepository PrinterSettings { get; }
    public ISetupMiscRepository SetupMisc { get; }
    public IAccountEntryRepository Accounts { get; }
    public int SchemaVersion { get; private set; }

    private DatabaseSession(DbOptions options)
    {
        Options = options;
        Factory = new SqlConnectionFactory(options);
        Migrator = new DbMigrator(Factory);
        Settings = new SettingsRepository(Factory);
        Users = new UserRepository(Factory);
        Registers = new RegisterRepository(Factory);
        Items = new ItemRepository(Factory);
        Customers = new CustomerRepository(Factory);
        Invoices = new InvoiceRepository(Factory);
        Cash = new CashRepository(Factory);
        SalesReturns = new SalesReturnRepository(Factory);
        Purchases = new GrnRepository(Factory);
        PurchaseReturns = new PurchaseReturnRepository(Factory);
        Stock = new StockRepository(Factory);
        ReceivedPayments = new ReceivePaymentRepository(Factory);
        Reports = new ReportRepository(Factory);
        PrinterSettings = new PrinterSettingRepository(Factory);
        SetupMisc = new SetupMiscRepository(Factory);
        Accounts = new AccountEntryRepository(Factory);
    }

    public static DatabaseSession? TryAttach(DbOptions options)
    {
        if (options is null || !options.Enabled) return null;
        var session = new DatabaseSession(options);
        session.Migrator.Migrate();
        session.SchemaVersion = session.Migrator.CurrentVersion();
        Current = session;
        return session;
    }

    public static void Clear() => Current = null;

    /// <summary>Overlays ConfigSettings onto <paramref name="appSettings"/> (defaults remain for missing keys).</summary>
    public async Task LoadSettingsIntoAsync(AppSettings appSettings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appSettings);
        var values = await Settings.LoadAllAsync(cancellationToken).ConfigureAwait(false);
        if (values.Count == 0) return;
        appSettings.Apply(values);
    }

    /// <summary>Writes current in-memory settings into ConfigSettings (first-run seed).</summary>
    public async Task SeedSettingsFromAsync(AppSettings appSettings, string? userLoginId = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appSettings);
        var existing = await Settings.LoadAllAsync(cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0) return;
        await Settings.UpsertManyAsync(appSettings.Snapshot(), userLoginId, cancellationToken).ConfigureAwait(false);
    }
}
