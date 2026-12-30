using System.Globalization;
using SmartPOSv1.Infrastructure.Data;

namespace SmartPOSv1.Services;

/// <summary>Missing Sales Invoice Numbers > Shift Numbers (guide D520).</summary>
public sealed partial class StoreData
{
    /// <summary>
    /// The new numbers, in the order they must be applied. With <paramref name="selected"/> only the unbroken run of
    /// invoices just above it moves down to start there (or just below it moves up to end there); without it every
    /// invoice dated in the range is closed up, down towards the start of the series or up towards its last number.
    /// </summary>
    public IReadOnlyList<(string Old, string New)> PlanInvoiceShift(string stem, int? selected, bool up, DateTime from, DateTime to)
    {
        var all = Invoices.Where(i => i.Number.StartsWith(stem, StringComparison.OrdinalIgnoreCase))
            .Select(i => (Number: int.TryParse(i.Number[stem.Length..], NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0, i.SavedAt.Date, Invoice: i))
            .Where(i => i.Number > 0).OrderBy(i => i.Number).ToList();
        bool InRange(DateTime date) => date >= from.Date && date <= to.Date;
        var moves = new List<(string, string)>();
        void Move((int Number, DateTime Date, Models.SavedInvoice Invoice) invoice, int number)
        {
            if (number != invoice.Number) moves.Add((invoice.Invoice.Number, $"{stem}{number.ToString("00000", CultureInfo.InvariantCulture)}"));
        }

        if (selected is { } gap)
        {
            var side = up ? all.Where(i => i.Number < gap).Reverse().ToList() : all.Where(i => i.Number > gap).ToList();
            for (var k = 0; k < side.Count; k++)
            {
                if (k > 0 && Math.Abs(side[k].Number - side[k - 1].Number) != 1) break;
                if (!InRange(side[k].Date))
                    throw new InvalidOperationException($"Invoice {side[k].Invoice.Number} would have to move, but it is outside the selected date range.");
                Move(side[k], up ? gap - k : gap + k);
            }
            return moves;
        }

        var range = all.Where(i => InRange(i.Date)).ToList();
        if (range.Count == 0) return moves;
        if (up)
        {
            var next = range[^1].Number;
            foreach (var invoice in Enumerable.Reverse(range)) Move(invoice, next--);
        }
        else
        {
            var next = all.Where(i => i.Date < from.Date).Select(i => i.Number).DefaultIfEmpty(0).Max() + 1;
            foreach (var invoice in range) Move(invoice, next++);
        }
        // A range that skips dates in the middle of the series could land on an invoice that stays.
        var staying = all.Where(i => moves.All(m => m.Item1 != i.Invoice.Number)).Select(i => i.Invoice.Number).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (moves.Any(m => staying.Contains(m.Item2)))
            throw new InvalidOperationException("The numbers cannot be shifted in this date range: an invoice outside the range already has one of them.");
        return moves;
    }

    /// <summary>
    /// Applies a plan to the database. The invoices in memory keep their old numbers, so the caller must close the app
    /// at once (as after Restore Database).
    /// </summary>
    public void ShiftInvoiceNumbers(IReadOnlyList<(string Old, string New)> moves, bool up)
    {
        Require("Sales Invoice - Delete");
        if (_openBill is not null) throw new InvalidOperationException("There is an Invoice in progress.Please cancel or hold current invoice.");
        var session = DatabaseSession.Current ?? throw new InvalidOperationException("The database is not connected.");
        try { session.Invoices.RenumberAsync(moves, restartSeries: !up).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not shift the invoice numbers. Nothing was changed.\n" + ex.Message, ex); }
        LogEvent("INVOICE", "Shift Invoice Numbers", string.Join(", ", moves.Select(m => $"{m.Old} -> {m.New}")));
    }
}
