using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// What the Set-Up window needs from the billing screen: the catalog, the store, the dialogs, the current cash register,
/// the session's side tool bar layout, and the screens built earlier that Set-Up functions open (Sales Invoices,
/// Sales Returns, Receive Payments...).
/// </summary>
public sealed class SetUpContext(ProductCatalog catalog, StoreData store, DialogService dialogs, CashRegisterInfo register, SetUpLayout layout)
{
    public ProductCatalog Catalog { get; } = catalog;
    public StoreData Store { get; } = store;
    public DialogService Dialogs { get; } = dialogs;
    /// <summary>The billing screen's cash register (changes when Business Location switches it).</summary>
    public CashRegisterInfo Register { get; set; } = register;
    public SetUpLayout Layout { get; } = layout;

    /// <summary>Functions that open a screen built earlier, by module id. Anything else not built shows a placeholder.</summary>
    public Dictionary<string, Action> OpenExisting { get; } = [];

    /// <summary>Puts an advance booking on the billing screen, to change it (true) or to invoice it; false when refused.</summary>
    public Func<SetUpRecord, bool, bool>? BookingToBilling { get; set; }

    /// <summary>Messages for the billing screen's status line (an item added, a GRN saved...).</summary>
    public List<string> Messages { get; } = [];
}
