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
    /// A Post inside a Post belongs to the outer one.
    /// </summary>
    private T Post<T>(string failure, Func<T> work)
    {
        if (_posting) return work();
        var undo = CaptureForUndo();
        var session = _seeding ? null : DatabaseSession.Current;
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

    private void Post(string failure, Action work) => Post(failure, () => { work(); return true; });

    /// <summary>
    /// Copies what purchase documents change and returns the action that puts it back. The same Grn, Supplier and
    /// CashRegisterInfo objects stay in use, because open windows hold them.
    /// </summary>
    private Action CaptureForUndo()
    {
        var undoCatalog = _catalog.CaptureForUndo();
        var registers = CaptureRegisterMoney();
        var suppliers = Suppliers.Select(s => (Supplier: s, s.AdvanceAmount, s.OtherPendingAmount)).ToList();
        var grns = Grns.Select(g => (Grn: g, g.PaidAmount)).ToList();
        var payments = SupplierPayments.ToList();
        var (nextGrn, nextPayment) = (_nextGrnNo, _nextSupplierPaymentNo);
        return () =>
        {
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
