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

    /// <summary>How to put back what <see cref="CaptureForUndo"/> does not copy; run in reverse order.</summary>
    private readonly List<Action> _undoSteps = [];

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
        _undoSteps.Clear();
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
            for (var i = _undoSteps.Count - 1; i >= 0; i--) _undoSteps[i]();
            if (ex is InvalidOperationException) throw;
            throw new InvalidOperationException(failure + "\n" + ex.Message, ex);
        }
        finally
        {
            _posting = false;
        }
    }

    /// <summary>As Post, for a login that may use the functionality.</summary>
    private T Post<T>(string functionality, string failure, Func<T> work, params SavedInvoice[] changedInvoices)
    {
        Require(functionality);
        return Post(failure, work, changedInvoices);
    }

    private void Post(string functionality, string failure, Action work, params SavedInvoice[] changedInvoices) =>
        Post(functionality, failure, () => { work(); return true; }, changedInvoices);

    private void Post(string failure, Action work, params SavedInvoice[] changedInvoices) =>
        Post(failure, () => { work(); return true; }, changedInvoices);

    /// <summary>
    /// Copies what the documents change and returns the action that puts it back. The same Grn, Supplier, SavedInvoice,
    /// Customer, CustomerReceipt, StockDocument and CashRegisterInfo objects stay in use, because open windows hold them.
    /// </summary>
    private Action CaptureForUndo(SavedInvoice[] changedInvoices)
    {
        var undoSales = CaptureSales(changedInvoices);
        var undoOthers = CaptureReturnsReceiptsAndTransfers();
        var undoCatalog = _catalog.CaptureForUndo();
        var registers = CaptureRegisterMoney();
        var suppliers = Suppliers.Select(s => (Supplier: s, s.AdvanceAmount, s.OtherPendingAmount, s.OpeningBalance)).ToList();
        var grns = Grns.Select(g => (Grn: g, g.PaidAmount, g.Supplier)).ToList();
        var payments = SupplierPayments.ToList();
        var purchaseReturns = PurchaseReturns.Select(r => (Return: r, r.Supplier)).ToList();
        var (nextGrn, nextPayment, nextPurchaseReturn) = (_nextGrnNo, _nextSupplierPaymentNo, _nextPurchaseReturnNo);
        var openBill = _openBill;
        return () =>
        {
            _openBill = openBill;
            undoSales();
            undoOthers();
            undoCatalog();
            registers();
            foreach (var (supplier, advance, other, opening) in suppliers)
                (supplier.AdvanceAmount, supplier.OtherPendingAmount, supplier.OpeningBalance) = (advance, other, opening);
            Restore(Suppliers, suppliers.Select(s => s.Supplier));
            Grns.Clear();
            foreach (var (grn, paid, supplier) in grns)
            {
                (grn.PaidAmount, grn.Supplier) = (paid, supplier);
                Grns.Add(grn);
            }
            SupplierPayments.Clear();
            SupplierPayments.AddRange(payments);
            foreach (var (entry, supplier) in purchaseReturns) entry.Supplier = supplier;
            Restore(PurchaseReturns, purchaseReturns.Select(r => r.Return));
            (_nextGrnNo, _nextSupplierPaymentNo, _nextPurchaseReturnNo) = (nextGrn, nextPayment, nextPurchaseReturn);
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
    }

    private Action CaptureReturnsReceiptsAndTransfers()
    {
        var returns = Returns.ToList();
        var receipts = Receipts.Select(r => (Receipt: r, r.CanceledAt)).ToList();
        var transfers = CashTransfers.ToList();
        var documents = StockDocuments.Select(d => (Document: d, d.IsContainerTransfer, d.DriverName)).ToList();
        var events = Table("event_logs").ToList();
        var numbers = (_nextReturnNo, _nextReceiptNo, _nextTransferNo, _nextStockTransferNo, _nextStockCorrectionNo);
        return () =>
        {
            Restore(Returns, returns);
            foreach (var (receipt, canceledAt) in receipts) receipt.CanceledAt = canceledAt;
            Restore(Receipts, receipts.Select(r => r.Receipt));
            Restore(CashTransfers, transfers);
            foreach (var (document, container, driver) in documents)
                (document.IsContainerTransfer, document.DriverName) = (container, driver);
            Restore(StockDocuments, documents.Select(d => d.Document));
            Restore(Table("event_logs"), events);
            (_nextReturnNo, _nextReceiptNo, _nextTransferNo, _nextStockTransferNo, _nextStockCorrectionNo) = numbers;
        };
    }

    private static void Restore<T>(List<T> list, IEnumerable<T> before)
    {
        list.Clear();
        list.AddRange(before);
    }

    /// <summary>
    /// Keeps the next numbers of a document type with the document, so the number of a deleted last one is not given out
    /// again after a restart.
    /// </summary>
    private void PersistSeries(Func<DatabaseSession, string, Task> save)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { save(session, Locations[0].DocumentPrefix).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the document numbers to the database.\n" + ex.Message, ex); }
    }

    private void PersistSalesSeries() => PersistSeries((db, prefix) => db.Invoices.SyncDocumentSeriesAsync(prefix, NextInvoiceNumber, NextEstimateNumber));
    private void PersistPurchaseSeries() => PersistSeries((db, prefix) => db.Purchases.SyncPurchaseSeriesAsync(prefix, _nextGrnNo, _nextSupplierPaymentNo));
    private void PersistReturnSeries() => PersistSeries((db, prefix) => db.SalesReturns.SyncReturnSeriesAsync(prefix, _nextReturnNo));
    private void PersistReceiptSeries() => PersistSeries((db, prefix) => db.ReceivedPayments.SyncReceiptSeriesAsync(prefix, _nextReceiptNo));
    private void PersistStockSeries() => PersistSeries((db, prefix) => db.Stock.SyncStockSeriesAsync(prefix, _nextStockTransferNo, _nextStockCorrectionNo));

    /// <summary>Set-Up tables that a sale or return changes: gift cards and the coupon that was used.</summary>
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
