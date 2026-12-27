using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up > Advance Booking (Advance Booking Manager; tutorials D230, D397): view, make into an invoice, change,
/// cancel and delete bookings. A booking is saved from Pay Now; see Services/StoreData.Bookings.cs.
/// </summary>
public static class BookingSpecs
{
    public static TablePageSpec Manager(SetUpContext context)
    {
        const string format = "dd/MM/yyyy hh:mm tt";
        var store = context.Store;
        var s = new TablePageSpec("advance_bookings", "Advance Bookings", "Advance Booking")
        {
            DateRange = ("Date", "Show In Date Range"),
            DateRangeStyle = ("Creation ", DateTime.Today),
            Deliveries = ("DeliverByDate", "OnExactDate"),
        };
        // The tiles in the original's order. Its orange tile after Convert has no name there and is left out.
        s.Tile("sim_edit", "Edit Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => ToBilling(context, v, r!, edit: true))
            .Tile("sim_view", "View Advance Booking", TileAction.View, needsRow: true)
            .Tile("sim_delete", "Delete Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => Change(v, r!,
                $"Delete advance booking {r!.Text("Number")}?" + (v.Store.IsOpenBooking(r) ? $" The advance {r.Number("Amount"):N2} is paid back." : ""),
                v.Store.DeleteBooking))
            .Gap()
            .Tile("sim_book_invoice", "Convert Advance Booking to Invoice", TileAction.Custom, needsRow: true, run: (v, r) => ToBilling(context, v, r!, edit: false))
            .Gap()
            .Tile("sim_invoice_kots", "Show ABD KOTs", needsRow: true)
            .Tile("sim_all_kots", "Show All ABD KOTs")
            .Tile("sim_book_cancel", "Cancel Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => Change(v, r!,
                $"Cancel advance booking {r!.Text("Number")}? The advance {r.Number("Amount"):N2} is paid back.", v.Store.CancelBooking));

        s.Col("Advance Booking Number", "Number", readOnly: true)
            .Col("Is Closed", "IsClosed", edit: DetailKind.Check, readOnly: true)
            .Col("Is Canceled", "IsCancelled", edit: DetailKind.Check, readOnly: true)
            .Col("Deliver By Date", "DeliverByDate", format: format, edit: DetailKind.Date, readOnly: true)
            .Col("Advance Booking Date", "Date", format: format, edit: DetailKind.Date, readOnly: true)
            .Col("Grand Total", "Total", CellKind.Number, "N2", readOnly: true);
        Worked("Tax Grand Total", "TaxTotal", CellKind.Number, "N2", r => store.BookingBill(r).Lines.Sum(l => l.TaxAmount));
        s.Col("Advance Booking Amount", "Amount", CellKind.Number, "N2", readOnly: true);
        Worked("Total Item Qty", "Quantity", CellKind.Number, "0.##", r => store.BookingBill(r).Lines.Sum(l => l.Quantity));
        s.Col("Employee Login", "Login", readOnly: true)
            .Col("Customer Name", "Customer", readOnly: true);
        Worked("Mobile Number", "Mobile", CellKind.Text, null, r => CustomerOf(store, r)?.Mobile ?? "");
        Worked("Email", "Email", CellKind.Text, null, r => CustomerOf(store, r)?.Email ?? "");
        s.Col("Is On Exact Date", "OnExactDate", edit: DetailKind.Check, readOnly: true)
            .Col("Delivery Mode", "DeliveryMode", readOnly: true);
        // SmartPOS has no disconnected mode, so no booking is ever made in one.
        Worked("Is Created In Disconnected Mode", "Disconnected", CellKind.Text, null, _ => false);
        s.Check("Show only Open Booking Documents", store.IsOpenBooking);
        return s;

        void Worked(string header, string key, CellKind kind, string? numberFormat, Func<SetUpRecord, object?> value) =>
            s.Columns.Add(new TableColumn(header, key) { Kind = kind, Format = numberFormat, Edit = null, Value = value });
    }

    private static Customer? CustomerOf(StoreData store, SetUpRecord booking) =>
        store.FindCustomer(store.BookingBill(booking).CustomerCode is { Length: > 0 } code ? code : booking.Text("Customer"));

    /// <summary>Puts the booking on the billing screen and leaves Set-Up, as the original does.</summary>
    private static void ToBilling(SetUpContext context, TablePageView view, SetUpRecord booking, bool edit)
    {
        if (context.BookingToBilling?.Invoke(booking, edit) == true) Window.GetWindow(view)?.Close();
    }

    private static void Change(TablePageView view, SetUpRecord booking, string question, Action<SetUpRecord> change)
    {
        if (!MessageWindow.Confirm(view.Owner, "Advance Booking", question)) return;
        try { change(booking); }
        catch (InvalidOperationException ex) { MessageWindow.ShowWarning(view.Owner, "Advance Booking", ex.Message); }
    }
}
