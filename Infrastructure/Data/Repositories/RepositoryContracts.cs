namespace SmartPOSv1.Infrastructure.Data.Repositories;

/// <summary>
/// Repository ports for Phase 3 vertical slices. Implementations land with each migration slice.
/// View-models and StoreData should depend on these interfaces, never on raw SQL.
/// </summary>
public interface IGrnRepository
{
    // Phase 3 slice 9.
}

// Repositories for slices 2–8: RegisterRepository, UserRepository, ItemRepository, CustomerRepository,
// InvoiceRepository, CashRepository, SalesReturnRepository.

public interface IReceivePaymentRepository
{
    // Phase 3 slice 11.
}
