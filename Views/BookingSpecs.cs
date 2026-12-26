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
        var s = new TablePageSpec("advance_bookings", "Advance Booking Manager", "Advance Booking") { DateRange = ("Date", "Show In Date Range") };
        s.Tile("sim_view", "View Advance Booking", TileAction.View, needsRow: true)
            .Tile("sim_clone", "Convert Advance Booking to Invoice", TileAction.Custom, needsRow: true, run: (v, r) => ToBilling(context, v, r!, edit: false))
            .Tile("sim_edit", "Edit Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => ToBilling(context, v, r!, edit: true))
            .Gap()
            .Tile("sim_cancel", "Cancel Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => Change(v, r!,
                $"Cancel advance booking {r!.Text("Number")}? The advance {r.Number("Amount"):N2} is paid back.", v.Store.CancelBooking))
            .Tile("sim_delete", "Delete Advance Booking", TileAction.Custom, needsRow: true, run: (v, r) => Change(v, r!,
                $"Delete advance booking {r!.Text("Number")}?" + (v.Store.IsOpenBooking(r) ? $" The advance {r.Number("Amount"):N2} is paid back." : ""),
                v.Store.DeleteBooking));
        s.Col("Advance Booking Number", "Number", readOnly: true)
            .Col("Is Closed", "IsClosed", edit: DetailKind.Check, readOnly: true)
            .Col("Is Canceled", "IsCancelled", edit: DetailKind.Check, readOnly: true)
            .Col("Deliver By Date", "DeliverByDate", format: format, edit: DetailKind.Date, readOnly: true)
            .Col("Advance Booking Date", "Date", format: format, edit: DetailKind.Date, readOnly: true)
            .Col("Grand Total", "Total", CellKind.Number, "N2", readOnly: true)
            .Col("Booking Amount", "Amount", CellKind.Number, "N2", readOnly: true)
            .Col("Customer", "Customer", readOnly: true)
            .Col("Delivery Mode", "DeliveryMode", readOnly: true)
            .Col("Invoice Number", "InvoiceNumber", readOnly: true)
            .Col("Sales Executive", "SalesExecutive", readOnly: true);
        s.Check("Show only Open Booking Documents", context.Store.IsOpenBooking);
        return s;
    }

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
