using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// What the Sales Invoice Manager needs from the billing screen: the store data, the held bills, the
/// current cash register, and the billing actions it can start (hold the bill in progress, clone an invoice).
/// </summary>
public sealed class SalesInvoiceManagerContext(StoreData store, IReadOnlyList<HeldInvoice> held, CashRegisterInfo register)
{
    public StoreData Store { get; } = store;

    /// <summary>The billing screen's held bills (a live list, so a bill held from the manager shows at once).</summary>
    public IReadOnlyList<HeldInvoice> Held { get; } = held;

    public CashRegisterInfo Register { get; } = register;

    /// <summary>Snapshot of the bill being entered on the billing screen, or null when it is empty.</summary>
    public Func<HeldInvoice?>? InProgress { get; init; }

    /// <summary>Mark In Progress Invoice As Held. Returns true when the bill was held.</summary>
    public Func<bool>? HoldInProgress { get; init; }

    /// <summary>Clone Invoice: copies the invoice's items into a new bill. Returns true when it was copied.</summary>
    public Func<SavedInvoice, bool>? CloneToBilling { get; init; }
}
