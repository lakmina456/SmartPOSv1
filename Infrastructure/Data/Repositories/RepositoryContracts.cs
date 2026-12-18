namespace SmartPOSv1.Infrastructure.Data.Repositories;

/// <summary>
/// Repository ports for Phase 3 vertical slices. Implementations land with each migration slice.
/// View-models and StoreData should depend on these interfaces, never on raw SQL.
/// </summary>
public interface IInvoiceRepository
{
    // Phase 3 slice 6 — save / hold / pick held / cancel / estimate.
}

public interface IItemRepository
{
    // Phase 3 slice 4 — items, batches, prices, categories, taxes.
}

public interface ICustomerRepository
{
    // Phase 3 slice 5.
}

public interface IGrnRepository
{
    // Phase 3 slice 9.
}

public interface IRegisterRepository
{
    // Phase 3 slices 3 and 7 — locations, registers, cash movements.
}

public interface IUserRepository
{
    // Phase 3 slice 2 — logins / switch user.
}

public interface ISalesReturnRepository
{
    // Phase 3 slice 8.
}

public interface IReceivePaymentRepository
{
    // Phase 3 slice 11.
}
