using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Posting: a document changes stock, cash, balances and numbers together. <see cref="Post{T}"/> writes all of it in
/// one database transaction, and puts the store in memory back as it was when any part fails.
/// </summary>
public sealed partial class StoreData
{
    private bool _posting;

    /// <summary>
    /// Runs one document save or delete whole or not at all. Everything <paramref name="work"/> persists joins one
    /// transaction. A failure undoes the tables and the store, and reaches the caller as an InvalidOperationException.
    /// A Post inside a Post belongs to the outer one. Name every saved invoice that <paramref name="work"/> changes in
    /// <paramref name="changedInvoices"/>, so it can be put back too (copying all of them would slow down each sale).
    /// </summary>
    private T Post<T>(string failure, Func<T> work, params SavedInvoice[] changedInvoices)
    {
        if (_posting || _seeding) return work();
        var undo = CaptureForUndo(changedInvoices);
        var session = DatabaseSession.Current;
        _posting = true;
        try
        {
            using var transaction = session is null ? null : UnitOfWork.BeginShared(session.Factory);
            var result = work();
            transaction?.Commit();
            return result;
        }
        catch (Exception ex)
        {
            undo();
            if (ex is InvalidOperationException) throw;
            throw new InvalidOperationException(failure + "\n" + ex.Message, ex);
        }
        finally
        {
            _posting = false;
        }
    }

    private void Post(string failure, Action work, params SavedInvoice[] changedInvoices) =>
        Post(failure, () => { work(); return true; }, changedInvoices);

    /// <summary>
    /// Copies what purchase and sales documents change and returns the action that puts it back. The same Grn, Supplier,
    /// SavedInvoice, Customer and CashRegisterInfo objects stay in use, because open windows hold them.
    /// </summary>
    private Action CaptureForUndo(SavedInvoice[] changedInvoices)
    {
        var undoSales = CaptureSales(changedInvoices);
        var undoCatalog = _catalog.CaptureForUndo();
        var registers = CaptureRegisterMoney();
        var suppliers = Suppliers.Select(s => (Supplier: s, s.AdvanceAmount, s.OtherPendingAmount)).ToList();
        var grns = Grns.Select(g => (Grn: g, g.PaidAmount)).ToList();
        var payments = SupplierPayments.ToList();
        var (nextGrn, nextPayment) = (_nextGrnNo, _nextSupplierPaymentNo);
        return () =>
        {
            undoSales();
            undoCatalog();
            registers();
            foreach (var (supplier, advance, other) in suppliers)
                (supplier.AdvanceAmount, supplier.OtherPendingAmount) = (advance, other);
            Grns.Clear();
            foreach (var (grn, paid) in grns)
            {
                grn.PaidAmount = paid;
                Grns.Add(grn);
            }
            SupplierPayments.Clear();
            SupplierPayments.AddRange(payments);
            (_nextGrnNo, _nextSupplierPaymentNo) = (nextGrn, nextPayment);
        };
    }

    private Action CaptureSales(SavedInvoice[] changedInvoices)
    {
        var changes = changedInvoices.Select(i => i.CaptureForUndo()).ToList();
        var invoices = Invoices.ToList();
        var estimates = Estimates.ToList();
        var held = HeldInvoices.ToList();
        var customers = Customers.Select(c => (Customer: c, c.StoreCredit, c.AdvanceAmount, c.LoyaltyPoints)).ToList();
        var tables = SalesTables.Select(name => (Table: HiddenTable(name), Rows: HiddenTable(name).Select(r => (Row: r, Copy: r.Clone())).ToList())).ToList();
        var (nextInvoice, nextEstimate) = (NextInvoiceNumber, NextEstimateNumber);
        return () =>
        {
            foreach (var undo in changes) undo();
            Restore(Invoices, invoices);
            Restore(Estimates, estimates);
            Restore(HeldInvoices, held);
            foreach (var (customer, credit, advance, points) in customers)
                (customer.StoreCredit, customer.AdvanceAmount, customer.LoyaltyPoints) = (credit, advance, points);
            foreach (var (table, rows) in tables)
            {
                foreach (var (row, copy) in rows) row.CopyFrom(copy);
                Restore(table, rows.Select(r => r.Row));
            }
            (NextInvoiceNumber, NextEstimateNumber) = (nextInvoice, nextEstimate);
        };

        static void Restore<T>(List<T> list, IEnumerable<T> before)
        {
            list.Clear();
            list.AddRange(before);
        }
    }

    /// <summary>Set-Up tables that a sale changes: the gift cards that pay and the coupon that was used.</summary>
    private static readonly string[] SalesTables =
        [HiddenTables.GiftCards, HiddenTables.GiftCardHistory, HiddenTables.Coupons, HiddenTables.CouponUsage];

    private Action CaptureRegisterMoney()
    {
        var money = Locations.SelectMany(l => l.Registers)
            .Select(r => (Register: r, r.Cash, r.ChequeCount, r.ChequeAmount, r.FoodCouponAmount, Slips: r.CardSlips.ToList())).ToList();
        return () =>
        {
            foreach (var (register, cash, cheques, chequeAmount, coupons, slips) in money)
            {
                (register.Cash, register.ChequeCount, register.ChequeAmount, register.FoodCouponAmount) = (cash, cheques, chequeAmount, coupons);
                register.CardSlips.Clear();
                register.CardSlips.AddRange(slips);
            }
        };
    }
}
