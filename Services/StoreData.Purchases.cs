using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Suppliers, GRNs and supplier payments (Set-Up > GRN, 08_GRN_Purchase).</summary>
public sealed partial class StoreData
{
    private int _nextGrnNo = 1;
    private int _nextSupplierPaymentNo = 1;

    public List<Supplier> Suppliers { get; } = [];
    public List<Grn> Grns { get; } = [];
    public List<SupplierPayment> SupplierPayments { get; } = [];

    public int NextGrnNumber => _nextGrnNo;
    public int NextSupplierPaymentNumber => _nextSupplierPaymentNo;

    /// <summary>Applies GRN / supplier-payment counters loaded from the database (Phase 3 purchases sync).</summary>
    public void SetPurchaseSeries(int nextGrn, int nextPayment)
    {
        if (nextGrn > 0) _nextGrnNo = nextGrn;
        if (nextPayment > 0) _nextSupplierPaymentNo = nextPayment;
    }

    public string PeekGrnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-R{_nextGrnNo:00000}";
    private string TakeGrnNumber(BusinessLocation location) => $"{location.DocumentPrefix}-R{_nextGrnNo++:00000}";
    public string PeekSupplierPaymentNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SP{_nextSupplierPaymentNo:00000}";
    private string TakeSupplierPaymentNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SP{_nextSupplierPaymentNo++:00000}";

    public BusinessLocation LocationNamed(string name) => Locations.FirstOrDefault(l => l.ShopName == name) ?? Locations[0];

    /// <summary>
    /// Saves a GRN. Saved: stock goes up, the item's purchase price, sales price and MRP are updated, and a cash GRN
    /// pays the supplier from the chosen register. Held and Draft GRNs only keep the entry for later.
    /// A held or draft GRN that is saved again keeps its number. An edited GRN first takes back the saved one it
    /// <paramref name="replaces"/>. The save is whole or nothing (Post).
    /// </summary>
    public Grn SaveGrn(Grn grn, ProductCatalog catalog, CashRegisterInfo? cashRegister, Grn? replaces = null) =>
        Post(replaces is null ? "GRN - Add" : "GRN - Edit", "Could not save the GRN.", () =>
        {
            if (replaces is not null) DeleteGrnCore(replaces, catalog);
            return SaveGrnCore(grn, catalog, cashRegister);
        });

    private Grn SaveGrnCore(Grn grn, ProductCatalog catalog, CashRegisterInfo? cashRegister)
    {
        if (grn.PaymentDiscount < 0 || grn.PaymentDiscount > 0 && grn.GrandTotal < 0)
            throw new InvalidOperationException("The discount amount cannot be below zero or more than the amount to pay.");
        if (grn.Status == GrnStatus.Saved && !Settings.GrnDuplicateSupplierInvoiceAllowed && grn.SupplierInvoiceNumber.Length > 0
            && Grns.FirstOrDefault(g => g.Status == GrnStatus.Saved && g.Number != grn.Number
                && g.SupplierName.Equals(grn.SupplierName, StringComparison.OrdinalIgnoreCase)
                && g.SupplierInvoiceNumber.Equals(grn.SupplierInvoiceNumber, StringComparison.OrdinalIgnoreCase)) is { } same)
            throw new InvalidOperationException($"Supplier invoice number {grn.SupplierInvoiceNumber} is already on {same.Number}.");
        var location = LocationNamed(grn.BusinessLocation);
        var existing = Grns.FirstOrDefault(g => g.Number == grn.Number);
        if (existing is { Status: GrnStatus.Saved })
            throw new InvalidOperationException($"{grn.Number} is already saved.");
        var number = existing?.Number ?? (grn.Number == PeekGrnNumber(location) ? TakeGrnNumber(location) : grn.Number);
        var saved = new Grn
        {
            Number = number,
            Date = grn.Date,
            ReceivedOn = grn.ReceivedOn,
            BusinessLocation = grn.BusinessLocation,
            Warehouse = grn.Warehouse,
            Supplier = grn.Supplier,
            SupplierInvoiceNumber = grn.SupplierInvoiceNumber,
            SupplierInvoiceDate = grn.SupplierInvoiceDate,
            PaymentTermsDays = grn.PaymentTermsDays,
            ReceivingEmployee = grn.ReceivingEmployee,
            Note = grn.Note,
            Lines = grn.Lines.Select(l => l.Copy()).ToList(),
            InvoiceDiscountAmount = grn.InvoiceDiscountAmount,
            AdditionalCharges = grn.AdditionalCharges,
            RoundOff = grn.RoundOff,
            PaymentDiscount = grn.PaymentDiscount,
            ChargesSeparate = grn.ChargesSeparate,
            ChargesToSupplier = grn.ChargesToSupplier,
            SupplierAdvanceUsed = grn.SupplierAdvanceUsed,
            IsPaymentByCash = grn.IsPaymentByCash,
            Status = grn.Status,
        };
        if (existing is not null) Grns.Remove(existing);
        Grns.Add(saved);
        if (saved.Status != GrnStatus.Saved)
        {
            PersistGrn(saved);
            PersistPurchaseSeries();
            return saved;
        }

        foreach (var line in saved.Lines.Where(l => l.TotalQuantity > 0))
            line.Product = catalog.ReceiveStock(line.Product, line.SalesQuantity, line.PurchasePriceForItem, line.SalesPrice,
                line.Mrp, saved.Number, saved.Date, saved.Warehouse);
        AutoBreak(saved, saved.Warehouse.Length > 0 ? saved.Warehouse : DefaultWarehouseOf(location).Name);

        if (saved.Supplier is { } supplier && saved.SupplierAdvanceUsed > 0)
            supplier.AdvanceAmount -= saved.SupplierAdvanceUsed;
        SupplierPayment? autoPayment = null;
        if (saved.IsPaymentByCash && cashRegister is not null && saved.Payable > 0)
        {
            cashRegister.Cash -= saved.Payable;
            saved.CashRegister = cashRegister.Name;
            saved.PaidAmount = saved.Payable;
            if (saved.Supplier is not null)
            {
                autoPayment = new SupplierPayment(TakeSupplierPaymentNumber(location), saved.Date, saved.Supplier,
                    saved.Payable, "Cash", cashRegister.Name, CashGrnNarration(saved))
                {
                    Allocations = [(saved.Number, saved.Payable)], BusinessLocation = location.ShopName,
                };
                SupplierPayments.Add(autoPayment);
            }
        }
        PersistGrn(saved);
        PostAccounts(EntriesOf(saved));
        if (saved.Supplier is not null) PersistSupplier(saved.Supplier);
        if (autoPayment is not null)
        {
            PersistPayment(autoPayment);
            PostAccounts(EntriesOf(autoPayment));
        }
        if (cashRegister is not null && saved.IsPaymentByCash) PersistRegisterState(cashRegister);
        PersistPurchaseSeries();
        return saved;
    }

    /// <summary>Deletes a GRN. A saved one takes its stock back out and puts its cash payments back in their registers.</summary>
    public void DeleteGrn(Grn grn, ProductCatalog catalog) =>
        Post("GRN - Delete", "Could not delete the GRN.", () => DeleteGrnCore(grn, catalog));

    private void DeleteGrnCore(Grn grn, ProductCatalog catalog)
    {
        if (PurchaseReturnUsing(grn) is { } user)
            throw new InvalidOperationException($"{grn.Number} is used by purchase return {user.Number}, so it cannot be changed or deleted. Delete the purchase return first.");
        if (grn.Status == GrnStatus.Saved)
        {
            var warehouse = grn.Warehouse.Length > 0 ? grn.Warehouse : DefaultWarehouseOf(LocationNamed(grn.BusinessLocation)).Name;
            CheckCanUnbreak(grn.Number, warehouse);
            CancelAutoMakeBreak("Break", grn.Number, DateTime.Now);
            var short_ = grn.Lines.FirstOrDefault(l => catalog.StockIn(l.Product.Code, warehouse) < l.SalesQuantity);
            if (short_ is not null)
                throw new InvalidOperationException(
                    $"{short_.ItemName} from {grn.Number} has already been sold, so the GRN cannot be deleted.");
            foreach (var line in grn.Lines) catalog.ReverseStock(line.Product.Code, line.SalesQuantity, grn.Number, DateTime.Now, warehouse);
            // Payments made only for this GRN go back (cash to its register). A payment shared with other GRNs keeps
            // its other parts; this GRN's part becomes the supplier's advance.
            foreach (var payment in SupplierPayments.Where(p => p.Allocations.Any(a => a.GrnNumber == grn.Number)).ToList())
            {
                var part = payment.Allocations.Where(a => a.GrnNumber == grn.Number).Sum(a => a.Amount);
                if (IsOnlyFor(payment, grn))
                {
                    if (payment.Mode == "Cash" && FindRegister(payment.CashRegister) is { } register)
                    {
                        register.Cash += payment.MoneyPaid;
                        PersistRegisterState(register);
                    }
                    grn.Supplier!.AdvanceAmount += payment.AdvanceUsed;
                    SupplierPayments.Remove(payment);
                    PersistDeletePayment(payment.Number);
                    RemoveAccounts(payment.Number);
                }
                else if (grn.Supplier is { } owner)
                {
                    owner.AdvanceAmount += part;
                    var index = SupplierPayments.IndexOf(payment);
                    SupplierPayments[index] = payment with
                    {
                        Allocations = payment.Allocations.Where(a => a.GrnNumber != grn.Number).ToList(),
                        AdvanceAmount = payment.AdvanceAmount + part,
                    };
                    PersistPayment(SupplierPayments[index]);
                }
            }
            if (grn.Supplier is { } supplier)
            {
                supplier.AdvanceAmount += grn.SupplierAdvanceUsed;
                PersistSupplier(supplier);
            }
        }
        Grns.Remove(grn);
        PersistDeleteGrn(grn.Number);
        RemoveAccounts(grn.Number);
    }

    /// <summary>True when the payment was made only for this GRN, so deleting the GRN deletes the payment too.</summary>
    private static bool IsOnlyFor(SupplierPayment payment, Grn grn) =>
        payment.Allocations.Count > 0 && payment.Allocations.All(a => a.GrnNumber == grn.Number) &&
        payment.AdvanceAmount == 0 && payment.OtherPendingCleared == 0;

    /// <summary>Cash that a register gets back when a GRN is deleted or edited.</summary>
    public decimal CashReturnedByDeleting(Grn grn, CashRegisterInfo register) =>
        SupplierPayments.Where(p => p.Mode == "Cash" && p.CashRegister == register.Name && IsOnlyFor(p, grn)).Sum(p => p.MoneyPaid);

    /// <summary>
    /// Pays a supplier against a saved GRN (GRN Manager > Pay Supplier). Cash comes out of the chosen register and a
    /// supplier payment is recorded. Returns the payment.
    /// </summary>
    public SupplierPayment PaySupplier(Grn grn, decimal amount, CashRegisterInfo register, DateTime at) =>
        Post("Make Payment - Add", "Could not save the supplier payment.", () => PaySupplierCore(grn, amount, register, at));

    private SupplierPayment PaySupplierCore(Grn grn, decimal amount, CashRegisterInfo register, DateTime at)
    {
        if (grn.Status != GrnStatus.Saved) throw new InvalidOperationException($"{grn.Number} is not saved yet.");
        if (grn.Supplier is null) throw new InvalidOperationException($"{grn.Number} has no supplier.");
        if (amount <= 0) throw new InvalidOperationException("Enter an amount more than zero.");
        if (amount > grn.PendingAmount)
            throw new InvalidOperationException($"Only {grn.PendingAmount:N2} is pending on {grn.Number}.");
        if (amount > register.Cash)
            throw new InvalidOperationException($"{register.Name} has only {register.Cash:N2} in cash.");
        register.Cash -= amount;
        grn.PaidAmount += amount;
        var payment = new SupplierPayment(TakeSupplierPaymentNumber(LocationNamed(grn.BusinessLocation)), at, grn.Supplier,
            amount, "Cash", register.Name, $"GRN paid by cash payment: {grn.Number} : {amount:0.##} against Supplier Invoice Number:{grn.SupplierInvoiceNumber}")
        {
            Allocations = [(grn.Number, amount)], BusinessLocation = grn.BusinessLocation,
        };
        SupplierPayments.Add(payment);
        PersistGrn(grn);
        PersistPayment(payment);
        PostAccounts(EntriesOf(payment));
        PersistRegisterState(register);
        PersistPurchaseSeries();
        return payment;
    }

    /// <summary>Money owed to a supplier on saved GRNs not paid in full.</summary>
    public decimal PendingToSupplier(Supplier supplier) =>
        Grns.Where(g => g.Supplier == supplier).Sum(g => g.PendingAmount);

    /// <summary>"GRN cleared by cash payment: SP-R00005 : 800.1 against Supplier Invoice Number:INV-001" (0089 Note).</summary>
    private static string CashGrnNarration(Grn grn) =>
        $"GRN cleared by cash payment: {grn.Number} : {grn.Payable:0.##} against Supplier Invoice Number:{grn.SupplierInvoiceNumber}";

    /// <summary>Saved GRNs of a supplier that still have money pending, oldest due date first (Make Payment GRN Info).</summary>
    public IReadOnlyList<Grn> PendingGrnsOf(Supplier supplier) =>
        Grns.Where(g => g.Supplier == supplier && g.PendingAmount > 0).OrderBy(g => g.DueDate).ToList();

    /// <summary>
    /// Make Payment To Supplier (0090): pays the selected GRNs in the order given, then the other pending amount when
    /// asked, and keeps the rest as the supplier's advance. Cash comes out of the chosen register; a cheque or bank
    /// transfer moves no register cash. The supplier's advance can also pay (mode "Advance").
    /// </summary>
    public SupplierPayment MakeSupplierPayment(Supplier supplier, BusinessLocation location, DateTime at, decimal amount,
        string mode, CashRegisterInfo? register, IReadOnlyList<(Grn Grn, decimal Amount)> allocations, bool clearOtherPending,
        string note, string chequeNumber = "", string bankName = "", decimal useAdvance = 0) =>
        Post("Make Payment - Add", "Could not save the supplier payment.", () => MakeSupplierPaymentCore(supplier, location, at, amount, mode, register,
            allocations, clearOtherPending, note, chequeNumber, bankName, useAdvance));

    private SupplierPayment MakeSupplierPaymentCore(Supplier supplier, BusinessLocation location, DateTime at, decimal amount,
        string mode, CashRegisterInfo? register, IReadOnlyList<(Grn Grn, decimal Amount)> allocations, bool clearOtherPending,
        string note, string chequeNumber, string bankName, decimal useAdvance)
    {
        if (amount < 0 || useAdvance < 0) throw new InvalidOperationException("Amounts cannot be negative.");
        if (amount + useAdvance <= 0) throw new InvalidOperationException("Enter an amount more than zero.");
        if (useAdvance > supplier.AdvanceAmount)
            throw new InvalidOperationException($"{supplier.Name} has only {supplier.AdvanceAmount:N2} advance.");
        if (mode == "Cash")
        {
            if (register is null) throw new InvalidOperationException("Select the cash register to pay from.");
            if (amount > register.Cash) throw new InvalidOperationException($"{register.Name} has only {register.Cash:N2} in cash.");
        }
        foreach (var (grn, part) in allocations)
            if (part > grn.PendingAmount) throw new InvalidOperationException($"Only {grn.PendingAmount:N2} is pending on {grn.Number}.");
        var total = amount + useAdvance;
        var allocated = allocations.Sum(a => a.Amount);
        if (allocated > total) throw new InvalidOperationException($"The selected GRNs need {allocated:N2}, but the payment is {total:N2}.");
        var left = total - allocated;
        var other = clearOtherPending ? Math.Min(left, supplier.OtherPendingAmount) : 0;
        left -= other;

        foreach (var (grn, part) in allocations.Where(a => a.Amount > 0)) grn.PaidAmount += part;
        supplier.OtherPendingAmount -= other;
        supplier.AdvanceAmount += left - useAdvance;
        if (mode == "Cash") register!.Cash -= amount;
        var grnText = string.Join(", ", allocations.Where(a => a.Amount > 0).Select(a => $"{a.Grn.Number} : {a.Amount:0.##}"));
        var narration = note.Trim().Length > 0 ? note.Trim()
            : grnText.Length > 0 ? $"GRN cleared by {mode.ToLowerInvariant()} payment: {grnText}"
            : $"Advance paid to {supplier.Name}";
        var payment = new SupplierPayment(TakeSupplierPaymentNumber(location), at, supplier, total, useAdvance > 0 && amount == 0 ? "Advance" : mode,
            mode == "Cash" ? register!.Name : "", narration)
        {
            Allocations = allocations.Where(a => a.Amount > 0).Select(a => (a.Grn.Number, a.Amount)).ToList(),
            AdvanceAmount = left,
            AdvanceUsed = useAdvance,
            OtherPendingCleared = other,
            BusinessLocation = location.ShopName,
            ChequeNumber = chequeNumber.Trim(),
            BankName = bankName.Trim(),
        };
        SupplierPayments.Add(payment);
        foreach (var (grn, _) in allocations.Where(a => a.Amount > 0)) PersistGrn(grn);
        PersistSupplier(supplier);
        PersistPayment(payment);
        PostAccounts(EntriesOf(payment));
        if (mode == "Cash" && register is not null) PersistRegisterState(register);
        PersistPurchaseSeries();
        return payment;
    }

    /// <summary>Deletes a supplier payment: its GRNs are pending again, its advance is taken back and cash returns to the register.</summary>
    public void DeleteSupplierPayment(SupplierPayment payment) =>
        Post("Make Payment - Delete", "Could not delete the supplier payment.", () => DeleteSupplierPaymentCore(payment));

    private void DeleteSupplierPaymentCore(SupplierPayment payment)
    {
        if (payment.AdvanceAmount > payment.Supplier.AdvanceAmount)
            throw new InvalidOperationException($"The advance from {payment.Number} has already been used, so it cannot be deleted.");
        var touched = new List<Grn>();
        foreach (var (number, amount) in payment.Allocations)
            if (Grns.FirstOrDefault(g => g.Number == number) is { } grn)
            {
                grn.PaidAmount = Math.Max(0, grn.PaidAmount - amount);
                touched.Add(grn);
            }
        payment.Supplier.AdvanceAmount += payment.AdvanceUsed - payment.AdvanceAmount;
        payment.Supplier.OtherPendingAmount += payment.OtherPendingCleared;
        CashRegisterInfo? register = null;
        if (payment.Mode == "Cash" && FindRegister(payment.CashRegister) is { } found)
        {
            found.Cash += payment.MoneyPaid;
            register = found;
        }
        SupplierPayments.Remove(payment);
        PersistDeletePayment(payment.Number);
        RemoveAccounts(payment.Number);
        foreach (var grn in touched) PersistGrn(grn);
        PersistSupplier(payment.Supplier);
        if (register is not null) PersistRegisterState(register);
    }

    /// <summary>Persists a supplier add/edit (Supplier Manager).</summary>
    public void SaveSupplier(Supplier supplier)
    {
        Require(Suppliers.Contains(supplier) ? "Supplier - Edit" : "Supplier - Add");
        if (!Suppliers.Contains(supplier)) Suppliers.Add(supplier);
        PersistSupplier(supplier);
    }

    /// <summary>Removes a supplier that is unused by GRNs, payments or purchase returns.</summary>
    public void DeleteSupplier(Supplier supplier)
    {
        Require("Supplier - Delete");
        if (Grns.Any(g => g.Supplier == supplier) || SupplierPayments.Any(p => p.Supplier == supplier) || PurchaseReturns.Any(r => r.Supplier == supplier))
            throw new InvalidOperationException($"{supplier.Name} is used on GRNs, payments or purchase returns, so it cannot be deleted.");
        Suppliers.Remove(supplier);
        PersistDeleteSupplier(supplier.Code);
    }

    /// <summary>
    /// Merge Suppliers: everything of the first supplier goes to the second (GRNs, payments, purchase returns, balances, account
    /// lines, preferred supplier of items, Set-Up lists), and the first one is deleted. One save, whole or not at all.
    /// </summary>
    public void MergeSuppliers(Supplier from, Supplier into) => Post("Supplier - Delete", "Could not merge the suppliers.", () =>
    {
        if (from == into || !Suppliers.Contains(from) || !Suppliers.Contains(into)) throw new InvalidOperationException("Select two different suppliers.");
        foreach (var grn in Grns.Where(g => g.Supplier == from)) grn.Supplier = into;
        foreach (var entry in PurchaseReturns.Where(r => r.Supplier == from)) entry.Supplier = into;
        for (var i = 0; i < SupplierPayments.Count; i++)
            if (SupplierPayments[i].Supplier == from) SupplierPayments[i] = SupplierPayments[i] with { Supplier = into };
        into.AdvanceAmount += from.AdvanceAmount;
        into.OtherPendingAmount += from.OtherPendingAmount;
        into.OpeningBalance += from.OpeningBalance;
        Suppliers.Remove(from);
        PersistMergedSupplier(from.Code, into.Code);
        PersistSupplier(into);
        MergeSupplierAccounts(from, into);

        // These keep only the supplier's name, which is unique.
        bool IsFrom(string name) => name.Trim().Equals(from.Name.Trim(), StringComparison.OrdinalIgnoreCase);
        foreach (var item in _catalog.AllForManager().Where(p => IsFrom(p.PreferredSupplier)))
            _catalog.Replace(item, item with { PreferredSupplier = into.Name });
        foreach (var (table, key) in new[] { ("purchase_orders", "SupplierName"), ("supplier_cheques", "SupplierName"), ("credit_notes", "Supplier") })
            foreach (var row in Table(table).Where(r => IsFrom(r.Text(key)))) ChangeRow(row, key, into.Name);
        foreach (var row in HiddenTable(HiddenTables.RoundOffs).Where(r => r.Text("PartyType") == "Supplier" && IsFrom(r.Text("PartyName"))))
            ChangeRow(row, "PartyName", into.Name);
        // Writes every Set-Up list, so the rows above are in this save too.
        LogEvent("SUPPLIER_MERGE", "Merge Suppliers", $"{from.Name} ({from.Code}) merged into {into.Name} ({into.Code}).");
    });

    private void PersistMergedSupplier(string fromCode, string intoCode)
    {
        if (_seeding || DatabaseSession.Current is not { } session) return;
        try { session.Purchases.MergeSupplierAsync(fromCode, intoCode).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not merge the suppliers in the database.\n" + ex.Message, ex); }
    }

    private void PersistSupplier(Supplier supplier)
    {
        if (_seeding) return;
        // An open GRN or payment window can still hold a supplier that was merged or deleted; saving it would bring the supplier back.
        if (!Suppliers.Contains(supplier)) throw new InvalidOperationException($"{supplier.Name} was deleted or merged. Select the supplier again.");
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.UpsertSupplierAsync(supplier).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the supplier to the database.\n" + ex.Message, ex); }
        RenameAccount($"S-{supplier.Code}", SupplierAccount(supplier).Name);
    }

    private void PersistDeleteSupplier(string supplierCode)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.DeleteSupplierAsync(supplierCode).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the supplier from the database.\n" + ex.Message, ex); }
    }

    private void PersistGrn(Grn grn)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.UpsertGrnAsync(grn).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the GRN to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteGrn(string grnNumber)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.DeleteGrnAsync(grnNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the GRN from the database.\n" + ex.Message, ex); }
    }

    private void PersistPayment(SupplierPayment payment)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.UpsertPaymentAsync(payment).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the supplier payment to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeletePayment(string paymentNumber)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Purchases.DeletePaymentAsync(paymentNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the supplier payment from the database.\n" + ex.Message, ex); }
    }

    public string NextSupplierCode() =>
        $"S{Suppliers.Select(x => int.TryParse(x.Code.TrimStart('S'), out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1:00000}";

    /// <summary>Four earlier GRNs and two suppliers, so the GRN Manager starts with realistic data (0061).</summary>
    private void SeedPurchases(ProductCatalog catalog)
    {
        var lanka = new Supplier
        {
            Code = "S00001", Name = "Lanka Wholesale Traders", SearchCode = "LWT", VatNo = "114455667-7000",
            Mobile = "0112 556 677", Email = "orders@lankawholesale.example", City = "Colombo 11", PaymentTermsDays = 7,
            FirstName = "Mahesh", LastName = "Gunasekara", Telephone = "0112 556 600", Address1 = "No. 220, Main Street",
            Address2 = "Pettah", State = "Western", Zip = "01100", IsPreferred = true, TinNo = "114455667", OtherPendingAmount = 1500m,
        };
        var ceylon = new Supplier
        {
            Code = "S00002", Name = "Ceylon Fresh Distributors", SearchCode = "CFD", VatNo = "114899012-7000",
            Mobile = "0812 233 445", Email = "sales@ceylonfresh.example", City = "Kandy", PaymentTermsDays = 14,
            FirstName = "Shirani", LastName = "Abeysekera", Telephone = "0812 233 400", Address1 = "No. 15, Katugastota Road",
            State = "Central", Zip = "20000", TinNo = "114899012",
        };
        var island = new Supplier
        {
            Code = "S00003", Name = "Island Paper & Packaging", SearchCode = "IPP", Mobile = "0332 221 100",
            City = "Gampaha", PaymentTermsDays = 30, IsActive = false,
        };
        Suppliers.AddRange([lanka, ceylon, island]);

        var main = Locations[0];
        var today = DateTime.Today;
        // Old GRNs: stock and cash of those days are already in the sample figures, so they are recorded as-is.
        SeedGrn(catalog, main, today.AddDays(-245).AddHours(10), lanka, cash: false, ("T00073", 50), ("T00074", 30), ("T00082", 40));
        SeedGrn(catalog, main, today.AddDays(-205).AddHours(11).AddMinutes(30), ceylon, cash: true, ("T00080", 40), ("T00081", 60), ("T00072", 24));
        SeedGrn(catalog, main, today.AddDays(-150).AddHours(9).AddMinutes(15), lanka, cash: true, ("T00075", 36), ("T00076", 24), ("T00077", 24), ("T00071", 30));
        SeedGrn(catalog, main, today.AddDays(-34).AddHours(14).AddMinutes(5), ceylon, cash: false, ("T00078", 48), ("T00079", 72));
        // Two GRNs not paid yet, so Make Payment To Supplier has pending GRNs to pay (0090).
        SeedGrn(catalog, main, today.AddDays(-16).AddHours(10).AddMinutes(40), lanka, cash: false, paid: false, ("T00073", 40), ("T00082", 20));
        SeedGrn(catalog, main, today.AddDays(-5).AddHours(16).AddMinutes(20), lanka, cash: false, paid: false, ("T00075", 12), ("T00074", 15));
    }

    private void SeedGrn(ProductCatalog catalog, BusinessLocation location, DateTime at, Supplier supplier, bool cash,
        params (string Code, decimal Qty)[] items) => SeedGrn(catalog, location, at, supplier, cash, true, items);

    private void SeedGrn(ProductCatalog catalog, BusinessLocation location, DateTime at, Supplier supplier, bool cash, bool paid,
        params (string Code, decimal Qty)[] items)
    {
        var grn = new Grn
        {
            Number = TakeGrnNumber(location),
            Date = at,
            ReceivedOn = at.Date,
            BusinessLocation = location.ShopName,
            Warehouse = location.ShopName,
            Supplier = supplier,
            SupplierInvoiceNumber = $"INV-{at:yyMMdd}",
            SupplierInvoiceDate = at.Date,
            PaymentTermsDays = supplier.PaymentTermsDays,
            ReceivingEmployee = "Admin",
            Lines = items.Select(i => new GrnLine(catalog.FindByCode(i.Code)!, i.Qty)).ToList(),
            IsPaymentByCash = cash,
            CashRegister = cash ? location.Registers[0].Name : "",
        };
        for (var i = 0; i < grn.Lines.Count; i++) grn.Lines[i].SerialNo = i + 1;
        Grns.Add(grn);
        if (!paid) return;
        grn.PaidAmount = grn.GrandTotal; // paid in full on their day (cash, or a later supplier payment)
        SupplierPayments.Add(new SupplierPayment(TakeSupplierPaymentNumber(location), cash ? at : at.AddDays(supplier.PaymentTermsDays),
            supplier, grn.GrandTotal, cash ? "Cash" : "Bank Transfer", grn.CashRegister,
            cash ? CashGrnNarration(grn) : $"GRN cleared by bank transfer payment: {grn.Number} : {grn.GrandTotal:0.##}")
        {
            Allocations = [(grn.Number, grn.GrandTotal)], BusinessLocation = location.ShopName,
        });
    }
}
