using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Purchase returns (Set-Up > Purchase Returns; live original, log E-109).</summary>
public sealed partial class StoreData
{
    private int _nextPurchaseReturnNo = 1;

    public List<PurchaseReturn> PurchaseReturns { get; } = [];
    public int NextPurchaseReturnNumber => _nextPurchaseReturnNo;

    public string PeekPurchaseReturnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-PR{_nextPurchaseReturnNo:00000}";

    /// <summary>
    /// Takes over the returns read from the database, after the Set-Up tables: numbers go on after those that the plain
    /// list page of earlier versions gave out.
    /// </summary>
    public void LoadPurchaseReturns(IReadOnlyList<PurchaseReturn> saved, int next)
    {
        PurchaseReturns.Clear();
        PurchaseReturns.AddRange(saved);
        _nextPurchaseReturnNo = Math.Max(next, _numbers.GetValueOrDefault("purchase_returns", 1));
    }

    /// <summary>
    /// How much of an item can go back, in purchase units: the stock of the warehouse (of the GRN's own batch for a batch
    /// item), and no more paid and free units than the GRN line received less what was returned before.
    /// </summary>
    public (decimal Stock, decimal Paid, decimal Free) PurchaseReturnLimits(string warehouse, Product product, Grn? grn, int grnLineIndex)
    {
        var stock = _catalog.StockIn(product.Code, warehouse);
        if (grn is not null && _catalog.IsBatchItem(product) && _catalog.BatchesOf(product).FirstOrDefault(b => b.BatchNo == grn.Number) is { } batch)
            stock = Math.Min(stock, batch.Stock);
        stock = Math.Max(0, Math.Floor(stock / product.SalesUnitsPerPurchaseUnit * 1000) / 1000);
        // A service item keeps no stock, so only what the GRN received limits its return.
        if (product.IsServiceItem && grn is not null) stock = grn.Lines[grnLineIndex].Quantity + grn.Lines[grnLineIndex].FreeQuantity;
        if (grn is null) return (stock, stock, stock);
        var received = grn.Lines[grnLineIndex];
        var returned = PurchaseReturns.Where(r => r.GrnNumber == grn.Number && r.Status == PurchaseReturnStatus.Saved)
            .SelectMany(r => r.Lines).Where(l => l.GrnLineIndex == grnLineIndex).ToList();
        return (stock, Math.Clamp(received.Quantity - returned.Sum(l => l.Item.Quantity), 0, stock),
            Math.Clamp(received.FreeQuantity - returned.Sum(l => l.Item.FreeQuantity), 0, stock));
    }

    /// <summary>A line of the return form for one GRN line (or for an item without a GRN), with its limits and nothing returned yet.</summary>
    public PurchaseReturnLine NewPurchaseReturnLine(string warehouse, GrnLine source, Grn? grn, int grnLineIndex = -1)
    {
        var (stock, paid, free) = PurchaseReturnLimits(warehouse, source.Product, grn, grnLineIndex);
        var item = source.Copy();
        (item.Quantity, item.FreeQuantity) = (0, 0);
        return new PurchaseReturnLine(item, grnLineIndex) { AvailableStock = stock, MaximumPaid = paid, MaximumFree = free };
    }

    /// <summary>
    /// Saves a purchase return. Saved: the goods leave the warehouse, the amount clears the pending GRNs given in
    /// <paramref name="adjust"/> and the supplier's other pending amount, and the rest becomes the supplier's advance.
    /// Draft: only the entry is kept. A draft that is saved again keeps its number. The save is whole or nothing (Post).
    /// </summary>
    public PurchaseReturn SavePurchaseReturn(PurchaseReturn entry, IReadOnlyList<(Grn Grn, decimal Amount)>? adjust = null, decimal otherPending = 0) =>
        Post("Purchase Return - Add", "Could not save the purchase return.", () => SavePurchaseReturnCore(entry, (adjust ?? []).Where(a => a.Amount > 0).ToList(), otherPending));

    private PurchaseReturn SavePurchaseReturnCore(PurchaseReturn entry, List<(Grn Grn, decimal Amount)> adjust, decimal otherPending)
    {
        var location = LocationNamed(entry.BusinessLocation);
        var existing = PurchaseReturns.FirstOrDefault(r => r.Number == entry.Number);
        if (existing is { Status: PurchaseReturnStatus.Saved }) throw new InvalidOperationException($"{entry.Number} is already saved.");
        if (entry.Lines.Count == 0) throw new InvalidOperationException("Add an item to the purchase return.");
        var grn = entry.GrnNumber.Length == 0 ? null
            : Grns.FirstOrDefault(g => g.Number == entry.GrnNumber && g.Status == GrnStatus.Saved)
              ?? throw new InvalidOperationException($"{entry.GrnNumber} is not a saved GRN.");
        var isDraft = entry.Status == PurchaseReturnStatus.Draft;
        if (!isDraft) CheckPurchaseReturn(entry, grn);
        var total = entry.WithSharesOf(grn).TotalAmount;
        if (!isDraft && total < 0) throw new InvalidOperationException("The total amount of the return cannot be less than zero.");
        var cleared = adjust.Sum(a => a.Amount) + otherPending;
        if (!isDraft) CheckAdjusted(entry.Supplier!, adjust, otherPending, total - cleared);

        var number = existing?.Number ?? PeekPurchaseReturnNumber(location);
        if (existing is null) _nextPurchaseReturnNo++;
        else PurchaseReturns.Remove(existing);
        var saved = Copy(entry, number, entry.Status, isDraft ? [] : adjust.Select(a => (a.Grn.Number, a.Amount)).ToList(),
            isDraft ? 0 : otherPending, isDraft ? 0 : total - cleared);
        PurchaseReturns.Add(saved);
        PersistPurchaseReturn(saved);
        PersistSeries((db, prefix) => db.PurchaseReturns.SyncSeriesAsync(prefix, _nextPurchaseReturnNo));
        if (isDraft) return saved;

        foreach (var line in saved.Lines)
            _catalog.MoveStock(line.Item.Product.Code, -line.Item.SalesQuantity, saved.Warehouse, saved.Date,
                $"PURCHASE RETURN based on {number}", "PURCHASE RETURN", number, batchNo: saved.GrnNumber);
        ChangeSupplierBalances(saved, 1);
        PostAccounts(EntriesOf(saved));
        return saved;
    }

    private void CheckPurchaseReturn(PurchaseReturn entry, Grn? grn)
    {
        if (entry.Supplier is null)
            throw new InvalidOperationException(grn is null ? "Select the supplier." : $"{grn.Number} has no supplier to return the goods to.");
        if (FindWarehouse(entry.Warehouse) is not { IsUsedForStockCorrection: false }) throw new InvalidOperationException("Select the warehouse.");
        foreach (var line in entry.Lines.Where(l => l.Item.TotalQuantity <= 0))
            throw new InvalidOperationException($"Enter the return quantity of {line.Item.ItemName}, or remove the item.");
        foreach (var same in entry.Lines.GroupBy(l => (l.Item.Product.Code, l.GrnLineIndex)))
        {
            var (_, paid, free) = PurchaseReturnLimits(entry.Warehouse, same.First().Item.Product, grn, same.Key.GrnLineIndex);
            if (same.Sum(l => l.Item.Quantity) > paid)
                throw new InvalidOperationException($"{same.First().Item.ItemName}: Cannot Return more than \"{paid:0.###}\" quantity.");
            if (same.Sum(l => l.Item.FreeQuantity) > free)
                throw new InvalidOperationException($"{same.First().Item.ItemName}: Cannot Return more than \"{free:0.###}\" free quantity.");
        }
        foreach (var item in entry.Lines.GroupBy(l => l.Item.Product.Code))
        {
            // Paid and free units, and two GRN lines of one item, share the same stock.
            var first = item.First();
            var stock = PurchaseReturnLimits(entry.Warehouse, first.Item.Product, grn, first.GrnLineIndex).Stock;
            if (item.Sum(l => l.Item.TotalQuantity) > stock)
                throw new InvalidOperationException($"{first.Item.ItemName} has only {stock:0.###} in {entry.Warehouse}.");
        }
    }

    private static void CheckAdjusted(Supplier supplier, List<(Grn Grn, decimal Amount)> adjust, decimal otherPending, decimal left)
    {
        foreach (var (pending, amount) in adjust)
        {
            if (pending.Supplier != supplier) throw new InvalidOperationException($"{pending.Number} is not a GRN of {supplier.Name}.");
            if (amount > pending.PendingAmount) throw new InvalidOperationException($"Only {pending.PendingAmount:N2} is pending on {pending.Number}.");
        }
        if (otherPending < 0 || otherPending > supplier.OtherPendingAmount)
            throw new InvalidOperationException($"{supplier.Name} has only {supplier.OtherPendingAmount:N2} of other pending amount.");
        if (left < 0) throw new InvalidOperationException("The adjusted amount is more than the returnable amount.");
    }

    /// <summary>Pays (1) or takes back (-1) what a return cleared: its GRNs, the other pending amount and the advance.</summary>
    private void ChangeSupplierBalances(PurchaseReturn entry, int sign)
    {
        foreach (var (number, amount) in entry.Allocations)
        {
            var pending = Grns.First(g => g.Number == number);
            pending.PaidAmount += sign * amount;
            PersistGrn(pending);
        }
        entry.Supplier!.OtherPendingAmount -= sign * entry.OtherPendingCleared;
        entry.Supplier.AdvanceAmount += sign * entry.AdvanceAmount;
        PersistSupplier(entry.Supplier);
    }

    /// <summary>Deletes a purchase return. A saved one puts its goods back and makes the amounts it cleared pending again.</summary>
    public void DeletePurchaseReturn(PurchaseReturn entry) =>
        Post("Purchase Return - Delete", "Could not delete the purchase return.", () => DeletePurchaseReturnCore(entry));

    /// <summary>Convert To Draft: takes the saved return back and keeps its entry, under the same number, as a draft.</summary>
    public PurchaseReturn ConvertPurchaseReturnToDraft(PurchaseReturn entry) =>
        Post("Purchase Return - Delete", "Could not convert the purchase return to a draft.", () =>
        {
            if (entry.Status == PurchaseReturnStatus.Draft) throw new InvalidOperationException($"{entry.Number} is already a draft.");
            DeletePurchaseReturnCore(entry);
            var draft = Copy(entry, entry.Number, PurchaseReturnStatus.Draft, [], 0, 0);
            PurchaseReturns.Add(draft);
            PersistPurchaseReturn(draft);
            return draft;
        });

    private void DeletePurchaseReturnCore(PurchaseReturn entry)
    {
        if (entry.Status == PurchaseReturnStatus.Saved)
        {
            if (entry.AdvanceAmount > entry.Supplier!.AdvanceAmount)
                throw new InvalidOperationException($"The advance from {entry.Number} has already been used, so it cannot be deleted.");
            foreach (var line in entry.Lines)
                _catalog.MoveStock(line.Item.Product.Code, line.Item.SalesQuantity, entry.Warehouse, DateTime.Now,
                    $"PURCHASE RETURN DELETED {entry.Number}", "PURCHASE RETURN DELETE", entry.Number, batchNo: entry.GrnNumber);
            ChangeSupplierBalances(entry, -1);
            RemoveAccounts(entry.Number);
        }
        PurchaseReturns.Remove(entry);
        PersistPurchases("delete the purchase return from", db => db.PurchaseReturns.DeleteAsync(entry.Number));
    }

    /// <summary>The first purchase return, saved or draft, that uses a GRN; the GRN must then stay as it is.</summary>
    private PurchaseReturn? PurchaseReturnUsing(Grn grn) =>
        PurchaseReturns.FirstOrDefault(r => r.GrnNumber == grn.Number || r.Allocations.Any(a => a.GrnNumber == grn.Number));

    private static PurchaseReturn Copy(PurchaseReturn entry, string number, PurchaseReturnStatus status,
        IReadOnlyList<(string GrnNumber, decimal Amount)> allocations, decimal otherPending, decimal advance)
    {
        var lines = entry.Lines.Select((l, i) => new PurchaseReturnLine(l.Item.Copy(), l.GrnLineIndex) { SerialNo = i + 1 }).ToList();
        return new PurchaseReturn
        {
            Number = number, Date = entry.Date, BusinessLocation = entry.BusinessLocation, Warehouse = entry.Warehouse,
            GrnNumber = entry.GrnNumber, Supplier = entry.Supplier, Lines = lines, RoundOff = entry.RoundOff, Adjustment = entry.Adjustment,
            Allocations = allocations, OtherPendingCleared = otherPending, AdvanceAmount = advance, CashRegister = entry.CashRegister,
            Creator = entry.Creator, Note = entry.Note, Status = status,
        }.WithShares(entry.InvoiceDiscountAmount, entry.GrnRoundOff);
    }

    private void PersistPurchaseReturn(PurchaseReturn entry) =>
        PersistPurchases("save the purchase return to", db => db.PurchaseReturns.UpsertAsync(entry));

    private void PersistPurchases(string what, Func<DatabaseSession, Task> save)
    {
        if (_seeding || DatabaseSession.Current is not { } session) return;
        try { save(session).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException($"Could not {what} the database.\n" + ex.Message, ex); }
    }

    /// <summary>A renamed warehouse keeps its GRNs and purchase returns, so their goods are still found in it.</summary>
    private void RenameWarehouseOnPurchases(string oldName, string newName)
    {
        foreach (var grn in Grns.Where(g => g.Warehouse == oldName))
        {
            grn.Warehouse = newName;
            PersistGrn(grn);
        }
        foreach (var entry in PurchaseReturns.Where(r => r.Warehouse == oldName))
        {
            entry.Warehouse = newName;
            PersistPurchaseReturn(entry);
        }
    }
}
