using System.Text.Json;
using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>When and how an advance booking is to be delivered (Advance Booking Delivery Details).</summary>
public sealed record BookingDelivery(DateTime By, bool ExactDate, string Mode);

/// <summary>
/// Advance bookings (tutorials D265, D230, D397, D490): an order with money paid ahead. Saving one moves no stock; the
/// money goes into the register and is owed to the customer on "Advance Booking A/c" until the booking is converted to
/// an invoice (which uses it as a tender of mode <see cref="AdvanceBookingMode"/>) or canceled (which pays it back).
/// </summary>
public sealed partial class StoreData
{
    private const string BookingTable = "advance_bookings";
    public const string AdvanceBookingMode = "Advance Booking";
    private const string BookingDocument = "Advance Booking";

    /// <summary>The ways money can be paid ahead; the others spend a balance or leave nothing to pay back.</summary>
    public static readonly string[] BookingTenderModes = ["Cash", "Card", "Bank Transfer", "Food Coupon"];

    public IReadOnlyList<SetUpRecord> AdvanceBookings => Table(BookingTable);

    public SetUpRecord? FindBooking(string number) => Table(BookingTable).FirstOrDefault(r => r.Text("Number") == number);

    public OpenBill BookingBill(SetUpRecord booking) => InvoiceRepository.ReadOpenBill(_catalog, booking.Text("Bill"));

    public IReadOnlyList<InvoicePayment> BookingTenders(SetUpRecord booking) =>
        JsonSerializer.Deserialize<List<InvoicePayment>>(booking.Text("Tenders")) ?? [];

    public bool IsOpenBooking(SetUpRecord booking) => !booking.Flag("IsClosed") && !booking.Flag("IsCancelled");

    /// <summary>
    /// Saves a new booking, or an edited one with the money paid now added to what was paid before.
    /// <paramref name="paid"/> is what the shop keeps of this payment (the change already handed back).
    /// </summary>
    public SetUpRecord SaveBooking(SetUpRecord? existing, OpenBill bill, decimal total, IReadOnlyList<InvoicePayment> paid,
        BookingDelivery delivery, CashRegisterInfo register, DateTime at) =>
        Post(existing is null ? "Sales Invoice - Add" : "Sales Invoice - Delete", "Could not save the advance booking.", () =>
        {
            if (existing is not null && !IsOpenBooking(existing))
                throw new InvalidOperationException($"Advance booking {existing.Text("Number")} is closed or canceled.");
            if (paid.FirstOrDefault(t => !BookingTenderModes.Contains(t.Mode)) is { } other)
                throw new InvalidOperationException($"An advance cannot be paid by {other.Mode}. Use {string.Join(", ", BookingTenderModes)}.");
            var before = existing is null ? [] : BookingTenders(existing);
            var amount = before.Sum(t => t.Amount) + paid.Sum(t => t.Amount);
            if (bill.Lines.Count == 0) throw new InvalidOperationException("Invoice Quantity is zero.");
            if (amount > total)
                throw new InvalidOperationException($"The total {total:N2} cannot be less than the advance already paid {amount:N2}.");
            if (amount == 0 && !Settings.Flag("inv.zero_booking"))
                throw new InvalidOperationException("Enter the amount paid in advance.");

            var customer = FindCustomer(bill.Customer);
            var tenders = before.Concat(paid.Select(t => t with { InRegister = ApplyTender(register, t, customer, at) })).ToList();
            var row = existing;
            if (row is null)
            {
                var number = _numbers.GetValueOrDefault(BookingTable, 1);
                if (_posting) _undoSteps.Add(() => _numbers[BookingTable] = number);
                row = AddRow(BookingTable, ("Number", NextNumber(BookingTable, $"{register.Location.DocumentPrefix}-AB")), ("Date", at),
                    ("IsClosed", false), ("IsCancelled", false), ("InvoiceNumber", ""));
                var added = row;
                if (_posting) _undoSteps.Add(() => Table(BookingTable).Remove(added));
            }
            foreach (var (key, value) in new (string, object?)[]
                     {
                         ("Customer", customer?.Name ?? bill.Customer), ("SalesExecutive", bill.SalesExecutive), ("Total", total), ("Amount", amount),
                         ("DeliverByDate", delivery.By), ("OnExactDate", delivery.ExactDate), ("DeliveryMode", delivery.Mode),
                         ("Register", register.Name), ("BusinessLocation", register.Location.ShopName), ("Login", CurrentLogin),
                         ("Bill", InvoiceRepository.WriteOpenBill(bill)), ("Tenders", JsonSerializer.Serialize(tenders)),
                     })
                ChangeRow(row, key, value);
            PostBooking(row, tenders, at, canceled: false);
            PersistTables(BookingTable);
            PersistRegisterState(register);
            return row;
        });

    /// <summary>Cancel Advance Booking: the advance is paid back out of the booking's register.</summary>
    public void CancelBooking(SetUpRecord booking) => Post("Sales Invoice - Cancel", "Could not cancel the advance booking.", () =>
    {
        if (!IsOpenBooking(booking)) throw new InvalidOperationException($"Advance booking {booking.Text("Number")} is closed or canceled.");
        var tenders = BookingTenders(booking);
        var register = FindRegister(booking.Text("Register"))
            ?? throw new InvalidOperationException($"Cash register {booking.Text("Register")} no longer exists.");
        ReverseRegisterMoney(register, tenders);
        ChangeRow(booking, "IsCancelled", true);
        PostBooking(booking, tenders, DateTime.Now, canceled: true);
        PersistTables(BookingTable);
        PersistRegisterState(register);
    });

    /// <summary>Removes a booking. An open one is canceled first; one made into an invoice stays with its invoice.</summary>
    public void DeleteBooking(SetUpRecord booking) => Post("Sales Invoice - Delete", "Could not delete the advance booking.", () =>
    {
        if (booking.Flag("IsClosed"))
            throw new InvalidOperationException($"Advance booking {booking.Text("Number")} is invoice {booking.Text("InvoiceNumber")}. Delete the invoice first.");
        if (!booking.Flag("IsCancelled")) CancelBooking(booking);
        var table = Table(BookingTable);
        var at = table.IndexOf(booking);
        table.Remove(booking);
        if (_posting) _undoSteps.Add(() => table.Insert(at, booking));
        PersistTables(BookingTable);
    });

    /// <summary>Saves the invoice made from a booking and closes the booking, in one transaction.</summary>
    public SavedInvoice InvoiceBooking(string number, Func<SavedInvoice> save) => Post("Could not save the invoice.", () =>
    {
        var booking = FindBooking(number) is { } found && IsOpenBooking(found)
            ? found
            : throw new InvalidOperationException($"Advance booking {number} is closed or canceled.");
        var invoice = save();
        ChangeRow(booking, "IsClosed", true);
        ChangeRow(booking, "InvoiceNumber", invoice.Number);
        PersistTables(BookingTable);
        return invoice;
    });

    /// <summary>Canceling or deleting the invoice of a booking opens the booking again, with its advance.</summary>
    private void ReopenBookingOf(SavedInvoice invoice)
    {
        if (Table(BookingTable).FirstOrDefault(r => r.Flag("IsClosed") && r.Text("InvoiceNumber") == invoice.Number) is not { } booking) return;
        ChangeRow(booking, "IsClosed", false);
        ChangeRow(booking, "InvoiceNumber", "");
        PersistTables(BookingTable);
    }

    private void PostBooking(SetUpRecord booking, IReadOnlyList<InvoicePayment> tenders, DateTime at, bool canceled)
    {
        var number = booking.Text("Number");
        var shop = booking.Text("BusinessLocation");
        var register = booking.Text("Register");
        var owed = ShopAccount("Advance Booking A/c", "Current Liabilities", shop);
        var list = new EntryList(number, shop, booking.Date("Date") ?? at);
        foreach (var tender in tenders)
        {
            var account = TenderAccount(tender, owed, shop);
            list.Debit(account, tender.Amount, tender.Mode, $"Debited based on {BookingDocument} {number}", register, tender, tender.Date);
            list.Credit(owed, tender.Amount, tender.Mode, $"Credited based on {BookingDocument} {number}", register);
            PostCommission(list, tender, account, shop, number, at: tender.Date);
        }
        if (canceled)
            foreach (var tender in tenders)
            {
                list.Debit(owed, tender.Amount, tender.Mode, $"Debited based on canceled {BookingDocument} {number}", register, at: at);
                list.Debit(TenderAccount(tender, owed, shop), -tender.Amount, tender.Mode, $"Credited based on canceled {BookingDocument} {number}", register, at: at);
                PostCommission(list, tender, TenderAccount(tender, owed, shop), shop, number, sign: -1, at: at);
            }
        PostAccounts(list);
    }
}
