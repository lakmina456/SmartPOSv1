namespace SmartPOSv1.Infrastructure.Data.Repositories;

/// <summary>
/// Repository ports for Phase 3 vertical slices. Implementations land with each migration slice.
/// View-models and StoreData should depend on these interfaces, never on raw SQL.
/// </summary>
/// <remarks>
/// Slices 2–13: RegisterRepository, UserRepository, ItemRepository, CustomerRepository,
/// InvoiceRepository, CashRepository, SalesReturnRepository, GrnRepository, StockRepository,
/// ReceivePaymentRepository, ReportRepository, SetupMiscRepository.
/// </remarks>
