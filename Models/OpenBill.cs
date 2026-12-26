namespace SmartPOSv1.Models;

/// <summary>
/// The unsaved bill on the billing screen. It is stored for this computer as it changes, so a restart or a crash does
/// not lose it (the original keeps it too, seen live, E-155). The cash register is not part of it: as with a held
/// invoice, the bill goes to the register of whoever is signed in.
/// </summary>
public sealed record OpenBill(IReadOnlyList<InvoiceLine> Lines, string Customer, string CustomerCode, string SalesExecutive,
    SpotDiscount? InvoiceDiscount, string? Coupon, string HoldNote, int RemovedItems, string? Number = null, DateTime? Date = null, string? Editing = null,
    string? Booking = null, bool BookingEdit = false);
