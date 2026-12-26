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

    /// <summary>Edit Sales Invoice: opens the invoice on the billing screen. Null where there is no billing screen.</summary>
    public Func<SavedInvoice, bool>? EditInBilling { get; init; }

    /// <summary>Mark In Progress Invoice As Held. Returns true when the bill was held.</summary>
    public Func<bool>? HoldInProgress { get; init; }

    /// <summary>
    /// Set-Up > Items > Item Sales History (07_Items/0060): list only saved invoices that sell this item, in a
    /// restored window. Null for the normal manager.
    /// </summary>
    public string? ItemCode { get; init; }

    /// <summary>
    /// Manage Cash Register > Cash Registers Sales invoices (10_Cash_Registers/0081): list only saved invoices billed
    /// on this register, in the same restored window as the item history. Null for the normal manager.
    /// </summary>
    public string? CashRegisterName { get; init; }

    /// <summary>Customers > Customer Sales Invoices (11_Customers/0084): only this customer's saved invoices.</summary>
    public Customer? Customer { get; init; }

    /// <summary>True when the manager lists one item's, register's or customer's invoices (no held or in-progress bills).</summary>
    public bool IsHistory => ItemCode is not null || CashRegisterName is not null || Customer is not null;

    /// <summary>Clone Invoice: copies the invoice's items into a new bill. Returns true when it was copied.</summary>
    public Func<SavedInvoice, bool>? CloneToBilling { get; init; }
}
