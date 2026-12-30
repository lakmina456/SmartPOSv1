using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Warehouses, stock transfers and corrections, the stock that sales take out, cash register transactions,
/// employees, logins and access rights (Set-Up folders 09 to 13).
/// </summary>
public sealed partial class StoreData
{
    private readonly ProductCatalog _catalog;
    private bool _seeding = true;
    private int _nextStockTransferNo = 1;
    private int _nextStockCorrectionNo = 1;
    private int _nextCashTransferRecordNo = 1;

    public int NextStockTransferNumber => _nextStockTransferNo;
    public int NextStockCorrectionNumber => _nextStockCorrectionNo;

    /// <summary>Applies stock document counters loaded from the database (Phase 3 stock sync).</summary>
    public void SetStockSeries(int nextTransfer, int nextCorrection)
    {
        if (nextTransfer > 0) _nextStockTransferNo = nextTransfer;
        if (nextCorrection > 0) _nextStockCorrectionNo = nextCorrection;
    }

    public List<Warehouse> Warehouses { get; } = [];

    /// <summary>Stock transfers and stock corrections (Transfer Stock, 09_Stock/0074).</summary>
    public List<StockDocument> StockDocuments { get; } = [];

    /// <summary>Cash moved between registers from the billing screen (Cash Register Transaction, 0082).</summary>
    public List<CashTransferRecord> CashTransfers { get; } = [];

    /// <summary>Employees (13_Business_Location_Employees/0094).</summary>
    public List<Employee> Employees { get; } = [];

    /// <summary>Names offered as Receiving Employee, Corrected By and Received By: active employees.</summary>
    public IReadOnlyList<string> EmployeeNames => Employees.Where(e => e.IsActive && !e.NotAnEmployee).Select(e => e.Name).ToList();

    public List<string> Departments { get; } = ["Management", "Sales", "Stores", "Accounts"];
    public List<string> Designations { get; } = ["Manager", "Cashier", "Store Keeper", "Sales Assistant", "Accountant"];
    public List<string> WorkShifts { get; } = ["Morning (8 AM - 4 PM)", "Evening (2 PM - 10 PM)", "Full Day (9 AM - 6 PM)"];

    // ================= Warehouses =================

    public Warehouse DefaultWarehouseOf(BusinessLocation location) =>
        Warehouses.FirstOrDefault(w => w.Location == location && w.IsDefault)
        ?? Warehouses.First(w => w.Location == location && !w.IsUsedForStockCorrection);

    public Warehouse CorrectionWarehouseOf(BusinessLocation location) =>
        Warehouses.First(w => w.Location == location && w.IsUsedForStockCorrection);

    public Warehouse? FindWarehouse(string name) => Warehouses.FirstOrDefault(w => w.Name == name);

    /// <summary>Warehouses whose stock is part of an item's stock (not the stock correction ones).</summary>
    public IEnumerable<Warehouse> StockWarehouses => Warehouses.Where(w => !w.IsUsedForStockCorrection);

    /// <summary>Adds a warehouse (Warehouse Management > Add). A new default replaces the location's old default.</summary>
    /// <summary>
    /// The customer's own warehouse at a location, when Settings > General allows one (tutorial D139); null otherwise.
    /// The customer's invoices sell only what is in it.
    /// </summary>
    public Warehouse? CustomerWarehouse(string customer, BusinessLocation location) =>
        Settings.CustomerWarehouses && FindCustomer(customer) is { } known
            ? Warehouses.FirstOrDefault(w => w.IsActive && w.Location == location && w.CustomerCode == known.Code)
            : null;

    /// <summary>
    /// The warehouse an invoice takes its stock from. Taking it back (cancel, delete) returns it where the sale took it,
    /// even when the customer's warehouse has changed since.
    /// </summary>
    private string InvoiceWarehouse(SavedInvoice invoice, int sign)
    {
        if (sign > 0 && _catalog.StockMoves.LastOrDefault(m => m.DocumentType == "SALES" && m.DocumentNumber == invoice.Number) is { } sold)
            return _catalog.WarehouseOf(sold);
        var location = LocationNamed(invoice.BusinessLocation);
        if (sign > 0 || CustomerWarehouse(invoice.Customer, location) is not { } own) return DefaultWarehouseOf(location).Name;
        if (invoice.Lines.FirstOrDefault(l => !l.Product.IsServiceItem && _catalog.StockIn(l.Product.Code, own.Name) <= 0) is { } missing)
            throw new InvalidOperationException($"{missing.Product.Name} has no stock in {own.Name}, the customer's warehouse.");
        return own.Name;
    }

    public void SaveWarehouse(Warehouse warehouse, Warehouse? original, string oldName)
    {
        if (warehouse.Name.Trim().Length == 0) throw new InvalidOperationException("Warehouse Name cannot be empty.");
        if (Warehouses.Any(w => w != original && w.Name.Equals(warehouse.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A warehouse named {warehouse.Name.Trim()} already exists.");
        warehouse.Name = warehouse.Name.Trim();
        if (warehouse.IsAssociatedWithCustomer && (warehouse.IsDefault || warehouse.IsUsedForStockCorrection))
            throw new InvalidOperationException("The default and the stock correction warehouse cannot belong to a customer.");
        if (warehouse.IsAssociatedWithCustomer && Warehouses.Any(w => w != original && w != warehouse && w.Location == warehouse.Location && w.CustomerCode == warehouse.CustomerCode))
            throw new InvalidOperationException("This customer already has a warehouse at this business location.");
        if (warehouse.IsDefault)
            foreach (var w in Warehouses.Where(w => w.Location == warehouse.Location && w != warehouse)) w.IsDefault = false;
        if (original is null) Warehouses.Add(warehouse);
        else if (oldName != warehouse.Name)
        {
            // Rename the warehouse on its stock moves and documents so its stock follows it.
            for (var i = 0; i < _catalog.StockMoves.Count; i++)
                if (_catalog.WarehouseOf(_catalog.StockMoves[i]) == oldName)
                    _catalog.StockMoves[i] = _catalog.StockMoves[i] with { Warehouse = warehouse.Name };
            foreach (var d in StockDocuments)
            {
                if (d.FromWarehouse == oldName) d.FromWarehouse = warehouse.Name;
                if (d.ToWarehouse == oldName) d.ToWarehouse = warehouse.Name;
            }
            if (_catalog.DefaultWarehouse == oldName) _catalog.DefaultWarehouse = warehouse.Name;
            RenameWarehouseOnPurchases(oldName, warehouse.Name);
            PersistStockSnapshot();
        }
        PersistWarehouses();
    }

    /// <summary>Deletes a warehouse that holds no stock and no document uses.</summary>
    public void DeleteWarehouse(Warehouse warehouse)
    {
        if (warehouse.IsDefault) throw new InvalidOperationException($"{warehouse.Name} is the default warehouse of {warehouse.LocationName}, so it cannot be deleted.");
        if (warehouse.IsUsedForStockCorrection) throw new InvalidOperationException($"{warehouse.Name} is used for stock correction, so it cannot be deleted.");
        if (warehouse.IsAssociatedWithCustomer) throw new InvalidOperationException($"{warehouse.Name} belongs to a customer. Remove the customer from it first.");
        if (_catalog.StockMoves.Any(m => _catalog.WarehouseOf(m) == warehouse.Name))
            throw new InvalidOperationException($"{warehouse.Name} has stock transactions, so it cannot be deleted. Mark it inactive instead.");
        Warehouses.Remove(warehouse);
        PersistWarehouses();
    }

    // ================= Stock transfers and corrections =================

    public string PeekStockTransferNumber(BusinessLocation location) => $"{location.DocumentPrefix}-ST{_nextStockTransferNo:00000}";
    public string PeekStockCorrectionNumber(BusinessLocation location) => $"{location.DocumentPrefix}-SC{_nextStockCorrectionNo:00000}";

    /// <summary>
    /// Saves a warehouse to warehouse transfer (0075-0080). Saved: each line moves out of the From warehouse and into
    /// the To warehouse (the item's total stock stays the same). Held: kept for later, no stock moves.
    /// </summary>
    public StockDocument SaveStockTransfer(StockDocument draft) =>
        Post("Stock Transfer - Add", "Could not save the stock transfer.", () => SaveStockTransferCore(draft));

    private StockDocument SaveStockTransferCore(StockDocument draft)
    {
        if (draft.FromWarehouse.Length == 0 || draft.ToWarehouse.Length == 0)
            throw new InvalidOperationException("Warehouse not found.");
        if (draft.FromWarehouse == draft.ToWarehouse)
            throw new InvalidOperationException("From Warehouse and To Warehouse cannot be the same.");
        if (draft.Lines.Count == 0 || draft.Lines.All(l => l.Quantity <= 0))
            throw new InvalidOperationException("Add at least one item with a quantity above 0.");
        var saved = Store(draft, isTransfer: true);
        if (saved.Status != StockDocumentStatus.Saved) return saved;
        var toCounts = FindWarehouse(saved.ToWarehouse)?.IsUsedForStockCorrection != true;
        var fromCounts = FindWarehouse(saved.FromWarehouse)?.IsUsedForStockCorrection != true;
        foreach (var line in saved.Lines.Where(l => l.Quantity > 0))
        {
            _catalog.MoveStock(line.Product.Code, -line.Quantity, saved.FromWarehouse, saved.Date,
                $"STOCK TRANSFER based on {saved.Number} to {saved.ToWarehouse}", "STOCK TRANSFER", saved.Number, fromCounts);
            _catalog.MoveStock(line.Product.Code, line.Quantity, saved.ToWarehouse, saved.Date,
                $"STOCK TRANSFER based on {saved.Number} from {saved.FromWarehouse}", "STOCK TRANSFER", saved.Number, toCounts);
        }
        PersistStockDocument(saved);
        return saved;
    }

    /// <summary>
    /// Saves a stock correction (0073). Each line's difference (actual - system) is put into (or taken out of) the
    /// counted warehouse, and the opposite goes to the location's stock correction warehouse, so the item's stock
    /// becomes the actual stock counted.
    /// </summary>
    public StockDocument SaveStockCorrection(StockDocument draft) =>
        Post("Manage Stock - Stock Correction", "Could not save the stock correction.", () => SaveStockCorrectionCore(draft));

    private StockDocument SaveStockCorrectionCore(StockDocument draft)
    {
        if (draft.Lines.Count == 0) throw new InvalidOperationException("Add at least one item to correct.");
        if (draft.FromWarehouse.Length == 0 || draft.ToWarehouse.Length == 0) throw new InvalidOperationException("Warehouse not found.");
        var saved = Store(draft, isTransfer: false);
        if (saved.Status != StockDocumentStatus.Saved) return saved;
        foreach (var line in saved.Lines)
        {
            // System stock is read again at save: sales made since the line was added are counted.
            line.SystemStock = _catalog.StockIn(line.Product.Code, saved.FromWarehouse);
            var difference = line.Quantity - line.SystemStock; // actual - system = -Missing Stock
            if (difference == 0) continue;
            _catalog.MoveStock(line.Product.Code, difference, saved.FromWarehouse, saved.Date,
                $"STOCK CORRECTION based on {saved.Number}", "STOCK CORRECTION", saved.Number);
            _catalog.MoveStock(line.Product.Code, -difference, saved.ToWarehouse, saved.Date,
                $"STOCK CORRECTION based on {saved.Number}", "STOCK CORRECTION", saved.Number, countsInStock: false);
        }
        PersistStockDocument(saved);
        return saved;
    }

    /// <summary>Takes the next number (or keeps a held document's number) and replaces the held copy.</summary>
    private StockDocument Store(StockDocument draft, bool isTransfer)
    {
        var location = LocationNamed(draft.BusinessLocation);
        var existing = StockDocuments.FirstOrDefault(d => d.Number == draft.Number);
        if (existing is { Status: StockDocumentStatus.Saved }) throw new InvalidOperationException($"{draft.Number} is already saved.");
        string number;
        if (existing is not null) number = existing.Number;
        else if (isTransfer && draft.Number == PeekStockTransferNumber(location)) { number = draft.Number; _nextStockTransferNo++; }
        else if (!isTransfer && draft.Number == PeekStockCorrectionNumber(location)) { number = draft.Number; _nextStockCorrectionNo++; }
        else number = draft.Number;
        var saved = new StockDocument
        {
            Number = number,
            Type = draft.Type,
            Date = draft.Date,
            BusinessLocation = draft.BusinessLocation,
            FromWarehouse = draft.FromWarehouse,
            ToWarehouse = draft.ToWarehouse,
            Employee = draft.Employee,
            Comment = draft.Comment,
            DriverName = draft.DriverName,
            IsContainerTransfer = draft.IsContainerTransfer,
            Status = draft.Status,
            Lines = draft.Lines.Select(l => l.Copy()).ToList(),
        };
        for (var i = 0; i < saved.Lines.Count; i++) saved.Lines[i].SerialNo = i + 1;
        if (existing is not null) StockDocuments.Remove(existing);
        StockDocuments.Add(saved);
        if (saved.Status == StockDocumentStatus.Held)
            PersistStockDocument(saved);
        PersistStockSeries();
        return saved;
    }

    /// <summary>Deletes a held stock document. Saved ones have moved stock and stay.</summary>
    public void DeleteStockDocument(StockDocument document)
    {
        Require(document.Type == StockDocumentType.StockCorrection ? "Manage Stock - Stock Correction" : "Stock Transfer - Delete");
        if (document.Status == StockDocumentStatus.Saved)
            throw new InvalidOperationException($"{document.Number} is saved and has moved stock, so it cannot be deleted.");
        Post("Could not delete the stock document.", () =>
        {
            StockDocuments.Remove(document);
            PersistDeleteStockDocument(document.Number);
        });
    }

    /// <summary>Container Transfer (Transfer Stock): the driver who takes the goods.</summary>
    public void SetStockDocumentDriver(StockDocument document, bool isContainerTransfer, string driverName) =>
        Post("Could not save the container transfer.", () =>
        {
            document.IsContainerTransfer = isContainerTransfer;
            document.DriverName = driverName;
            PersistStockDocument(document);
        });

    private void PersistStockDocument(StockDocument document)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Stock.UpsertDocumentAsync(document).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the stock document to the database.\n" + ex.Message, ex); }
    }

    private void PersistDeleteStockDocument(string documentNumber)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Stock.DeleteDocumentAsync(documentNumber).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not delete the stock document from the database.\n" + ex.Message, ex); }
    }

    private void PersistStockSnapshot()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Stock.ReplaceAllAsync(StockDocuments, _catalog.StockMoves).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not update stock in the database.\n" + ex.Message, ex); }
    }

    private void PersistWarehouses()
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Registers.ReplaceAllAsync(Locations, Warehouses).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save warehouses to the database.\n" + ex.Message, ex); }
    }

    // ================= Stock taken by sales =================

    /// <summary>
    /// Moves the stock of an invoice: sign -1 takes it out (sale), +1 puts it back (cancel, delete). Nothing moves
    /// while the sample data is being built (its stock is already in the sample figures).
    /// </summary>
    private void MoveInvoiceStock(SavedInvoice invoice, int sign, string what, DateTime at)
    {
        if (_seeding) return;
        var warehouse = InvoiceWarehouse(invoice, sign);
        if (sign < 0) AutoMake(invoice, warehouse, at);
        MoveInvoiceLabels(invoice, warehouse, sold: sign < 0, at);
        for (var i = 0; i < invoice.Lines.Count; i++)
        {
            var line = invoice.Lines[i];
            var qty = sign < 0 ? line.Quantity : line.Quantity - invoice.ReturnedQuantity(i);
            if (qty <= 0 || _catalog.FindByCode(line.Product.Code) is null) continue;
            _catalog.MoveStock(line.Product.Code, sign * qty, warehouse, at, $"{what} based on {invoice.Number}",
                what, invoice.Number, batchNo: line.BatchNo);
        }
        if (sign > 0) CancelAutoMakeBreak("Make", invoice.Number, at);
    }

    /// <summary>Puts returned items back in stock (+1) or takes them out again when the return is deleted (-1).</summary>
    private void MoveReturnStock(SalesReturnRecord record, int sign, DateTime at)
    {
        if (_seeding) return;
        var warehouse = FindWarehouse(record.Warehouse)?.Name ?? DefaultWarehouseOf(LocationNamed(record.BusinessLocation)).Name;
        foreach (var item in record.Items)
        {
            if (item.Line.Quantity <= 0 || _catalog.FindByCode(item.Line.Product.Code) is null) continue;
            _catalog.MoveStock(item.Line.Product.Code, sign * item.Line.Quantity, warehouse, at,
                sign > 0 ? $"SALES RETURN based on {record.Number}" : $"SALES RETURN DELETED {record.Number}",
                "SALES RETURN", record.Number, batchNo: item.Line.BatchNo);
        }
    }

    // ================= Cash register transactions =================

    public string TakeCashTransferRecordNumber(BusinessLocation location) => $"{location.DocumentPrefix}-CT{_nextCashTransferRecordNo++:00000}";

    /// <summary>
    /// Every money movement of a register (Cash Register Transaction, 0082): sales and payments received into it
    /// (credit), and cancels, cash refunds, cash paid to suppliers and transfers out (debit). Read from the documents,
    /// so it always agrees with them.
    /// </summary>
    public IReadOnlyList<CashRegisterTransaction> RegisterTransactions(CashRegisterInfo register)
    {
        var list = new List<CashRegisterTransaction>();
        foreach (var invoice in Invoices.Where(i => i.CashRegister == register.Name))
        {
            foreach (var p in invoice.Payments.Where(p => p.InRegister))
            {
                var type = p.ReceiptNumber.Length > 0 ? "Receive Payment" : p.Narration.Length > 0 ? "Receive Payment" : "Sales";
                list.Add(new(p.Date, type, CurrencyOf(p.Mode), SubTypeOf(p), p.Gross, 0,
                    $"{type} {invoice.Number}", p.ReceiptNumber.Length > 0 ? p.ReceiptNumber : invoice.Number));
            }
            if (invoice.CanceledAt is { } at)
                foreach (var p in invoice.Payments.Where(p => p.InRegister))
                    list.Add(new(at, "Sales Cancel", CurrencyOf(p.Mode), SubTypeOf(p), 0, p.Gross,
                        $"Sales invoice {invoice.Number} canceled", invoice.Number));
        }
        foreach (var r in Returns.Where(r => r.CashPaidOut > 0 && r.CashRegister == register.Name))
            list.Add(new(r.Date, "Sales Return", "Cash", "", 0, r.CashPaidOut, $"Cash refund for {r.Number}", r.Number));
        foreach (var p in SupplierPayments.Where(p => p.Mode == "Cash" && p.CashRegister == register.Name))
            list.Add(new(p.Date, p.Allocations.Count > 0 ? "made GRN payment" : "Supplier Payment", "Cash", "", 0, p.MoneyPaid,
                p.Narration, p.Number));
        foreach (var t in CashTransfers)
        {
            if (t.FromRegister == register.Name)
                list.Add(new(t.Date, "Cash Transfer", "Cash", "", 0, t.Amount, $"Cash transfer {t.Number} to {t.ToRegister}", t.Number));
            if (t.ToRegister == register.Name)
                list.Add(new(t.Date, "Cash Transfer", "Cash", "", t.Amount, 0, $"Cash transfer {t.Number} from {t.FromRegister}", t.Number));
        }
        foreach (var row in Table("fa_manual").Where(r => r.Text("TransactionType") == CashPaymentType
                     && r.Text("CashRegister") == register.Name && IsPettyCash(r.Text("AccountName"))))
            list.Add(new(row.Date("TransactionDate") ?? DateTime.Today, CashPaymentType, "Cash", "", 0, row.Number("CreditAmount"),
                row.Text("NarrationText"), row.Text("DocumentNumber")));
        return list.OrderBy(t => t.Date).ToList();
    }

    private static string CurrencyOf(string mode) => mode switch
    {
        "Card" => "Card",
        "Cheque" => "Cheque",
        "Food Coupon" => "Food Coupon",
        _ => "Cash",
    };

    private static string SubTypeOf(InvoicePayment p) => p.Mode switch
    {
        "Card" => p.ApprovalNumber.Length > 0 ? $"Approval {p.ApprovalNumber}" : "",
        "Cheque" => p.BankName,
        _ => "",
    };

    /// <summary>
    /// Cash Transfer (billing screen tool strip, and Transfer Cash on Manage Cash Register 0081): moves cash and card
    /// slips from one register to another and records it, so both registers' transaction lists show it (0082).
    /// Returns the transfer document number.
    /// </summary>
    public string SaveCashTransfer(CashRegisterInfo from, CashRegisterInfo to, decimal cash, IReadOnlyList<CardSlip> slips, string note = "",
        CashRegisterInfo? adjustment = null) =>
        Post("Cash Register - Cash Transfer", "Could not save the cash transfer.", () => SaveWithMissing(from, to, "", cash, slips, note, adjustment));

    /// <summary>Cash Transfer with "Transfer To Cash Register" off: the money leaves the register for a bank account.</summary>
    public string SaveCashTransferToBank(CashRegisterInfo from, string bankAccount, decimal cash, IReadOnlyList<CardSlip> slips, string note = "",
        CashRegisterInfo? adjustment = null) =>
        Post("Cash Register - Cash Transfer", "Could not save the cash transfer.", () =>
            Table("bank_accounts").Any(a => a.Text("BankAccountNumber") == bankAccount && bankAccount.Length > 0)
                ? SaveWithMissing(from, null, bankAccount, cash, slips, note, adjustment)
                : throw new InvalidOperationException("Select the bank account the money goes to."));

    /// <summary>
    /// Save of Start Cash Register: the opening balance moves from the master register as a cash transfer that Transfer Cash
    /// marks "Started CashRegister" (live original 26 Dec 2026, ledger D2-020).
    /// </summary>
    public string StartCashRegister(CashRegisterInfo master, CashRegisterInfo register, decimal openingBalance) =>
        Post("Could not start the cash register.", () => SaveCashTransferCore(master, register, "", openingBalance, [], CashTransferRecord.Started, ""));

    /// <summary>
    /// Save of End Cash Register (tutorial D408): the counted cash moves to the location's master register as a cash transfer
    /// that keeps the note and that Transfer Cash marks "Ended CashRegister". What is not counted stays in the register.
    /// </summary>
    public string EndCashRegister(CashRegisterInfo register, CashRegisterInfo master, decimal countedCash, string note) =>
        Post("Could not end the cash register.", () => SaveCashTransferCore(register, master, "", countedCash, [], CashTransferRecord.Ended, note));

    /// <summary>
    /// Cash Transfer with "Empty Cash Register" (tutorial D407): what is sent goes where it was asked; the cash that was not
    /// counted in and the card slips that were not ticked are the missing amounts and go to the adjustment register as a second
    /// cash transfer, so the register ends empty. Without an adjustment register this is an ordinary transfer.
    /// </summary>
    private string SaveWithMissing(CashRegisterInfo from, CashRegisterInfo? to, string bankAccount, decimal cash,
        IReadOnlyList<CardSlip> slips, string note, CashRegisterInfo? adjustment)
    {
        if (adjustment is null) return SaveCashTransferCore(from, to, bankAccount, cash, slips, "", note);
        if (!adjustment.IsAdjustment) throw new InvalidOperationException($"{adjustment.Name} is not an adjustment cash register.");
        if (ReferenceEquals(adjustment, from)) throw new InvalidOperationException("The adjustment cash register cannot be the register that is emptied.");
        var sent = cash > 0 || slips.Count > 0;
        var number = sent ? SaveCashTransferCore(from, to, bankAccount, cash, slips, "", note) : "";
        var (missingCash, missingSlips) = (from.Cash, from.CardSlips.ToList());
        if (missingCash > 0 || missingSlips.Count > 0)
        {
            var missing = SaveCashTransferCore(from, adjustment, "", missingCash, missingSlips, "",
                note.Length > 0 ? $"Missing amount. {note}" : "Missing amount.");
            if (number.Length == 0) number = missing;
        }
        if (number.Length == 0) throw new InvalidOperationException("Enter a cash amount or select card slips to transfer.");
        return number;
    }

    private string SaveCashTransferCore(CashRegisterInfo from, CashRegisterInfo? to, string bankAccount, decimal cash,
        IReadOnlyList<CardSlip> slips, string startEndRegister, string note)
    {
        if (ReferenceEquals(from, to)) throw new InvalidOperationException("Cash cannot be transferred to the same cash register.");
        if (cash < 0) throw new InvalidOperationException("The cash amount cannot be negative.");
        if (cash > from.Cash) throw new InvalidOperationException($"{from.Name} holds only {from.Cash:N2} in cash.");
        if (cash == 0 && slips.Count == 0) throw new InvalidOperationException("Enter a cash amount or select card slips to transfer.");
        from.Cash -= cash;
        if (to is not null) to.Cash += cash;
        foreach (var slip in slips.ToList())
        {
            from.CardSlips.Remove(slip);
            slip.IsSelected = false;
            to?.CardSlips.Add(slip);
        }
        var documentNo = TakeTransferNumber(from.Location);
        var record = new CashTransferRecord(documentNo, DateTime.Now, from.Name, to?.Name ?? "", cash, startEndRegister)
        {
            ToBankAccount = bankAccount, CardAmount = slips.Sum(s => s.Amount), Note = note.Trim(),
        };
        CashTransfers.Add(record);
        PersistCashTransfer(record, slips);
        PostAccounts(EntriesOf(record));
        PersistRegisterState(from);
        if (to is not null) PersistRegisterState(to);
        return documentNo;
    }

    /// <summary>
    /// Delete Transfer Document: the cash and card slips go back and the transfer is gone (live original 26 Dec 2026, log
    /// E-114). The number of a deleted last transfer is given out again, as in the original.
    /// </summary>
    public void DeleteCashTransfer(CashTransferRecord transfer) =>
        Post("Cash Register - Cash Transfer", "Could not delete the cash transfer.", () => DeleteCashTransferCore(transfer));

    private void DeleteCashTransferCore(CashTransferRecord transfer)
    {
        if (transfer.StartEndRegister.Length > 0)
            throw new InvalidOperationException("You can not delete this document.This Document was created in older version.");
        var bank = transfer.ToBankAccount.Length > 0;
        var to = bank ? null : FindRegister(transfer.ToRegister);
        if (FindRegister(transfer.FromRegister) is not { } from || (!bank && to is null))
            throw new InvalidOperationException($"A cash register of {transfer.Number} does not exist any more.");
        if (to is not null && transfer.Amount > to.Cash) throw new InvalidOperationException($"{to.Name} holds only {to.Cash:N2} in cash.");
        if (!CashTransfers.Remove(transfer)) throw new InvalidOperationException($"{transfer.Number} is deleted already.");
        var slips = DatabaseSession.Current is { } session ? session.Cash.DeleteTransferAsync(transfer.Number).GetAwaiter().GetResult() : [];
        foreach (var (approval, amount, date) in slips)
        {
            if (to is null)
            {
                from.CardSlips.Add(new CardSlip(approval, date, amount));
                continue;
            }
            var slip = to.CardSlips.FirstOrDefault(s => s.ApprovalNumber == approval && s.Amount == amount)
                ?? throw new InvalidOperationException($"Card slip {approval} is not in {to.Name} any more.");
            to.CardSlips.Remove(slip);
            from.CardSlips.Add(slip);
        }
        if (to is not null) to.Cash -= transfer.Amount;
        from.Cash += transfer.Amount;
        RemoveAccounts(transfer.Number);
        PersistRegisterState(from);
        if (to is not null) PersistRegisterState(to);
        ContinueTransferNumbers();
    }

    /// <summary>Writes one register's money and card slips to the database when a session is attached.</summary>
    public void PersistRegisterState(CashRegisterInfo register)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Cash.SaveRegisterStateAsync(register).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the cash register to the database.\n" + ex.Message, ex); }
    }

    private void PersistCashTransfer(CashTransferRecord transfer, IReadOnlyList<CardSlip> slips)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Cash.UpsertTransferAsync(transfer, slips).GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the cash transfer to the database.\n" + ex.Message, ex); }
    }

    /// <summary>Adds a cash register (Add New Cash Register, 0083). The first register of a location is its main one.</summary>
    public CashRegisterInfo AddCashRegister(BusinessLocation location, string number, string name, string prefix, string login,
        bool isAdjustment)
    {
        Require("Cash Register - Add");
        return AddCashRegisterCore(location, number, name, prefix, login, isAdjustment);
    }

    private CashRegisterInfo AddCashRegisterCore(BusinessLocation location, string number, string name, string prefix, string login,
        bool isAdjustment)
    {
        number = number.Trim();
        name = name.Trim();
        if (number.Length == 0) throw new InvalidOperationException("Cash Register Number cannot be empty.");
        if (name.Length == 0) throw new InvalidOperationException("Cash Register Name cannot be empty.");
        if (location.Registers.Any(r => r.RegisterNumber == number))
            throw new InvalidOperationException($"{location.ShopName} already has cash register number {number}.");
        // Invoices, returns and payments keep the register by its full name, so names stay unique across locations.
        if (FindRegister($"{number} - {name}") is not null)
            throw new InvalidOperationException($"A cash register named {number} - {name} already exists.");
        var register = new CashRegisterInfo
        {
            Name = $"{number} - {name}", Location = location, Prefix = prefix.Trim(), Login = login.Trim(), IsAdjustment = isAdjustment,
        };
        location.Registers.Add(register);
        return register;
    }

    // ================= Business locations =================

    /// <summary>
    /// Adds a business location (Add Business Location, 13_Business_Location_Employees/0092): its default warehouse,
    /// its stock correction warehouse and its first cash register "01 - {prefix} Main Drawer", so billing can open there.
    /// </summary>
    public void AddBusinessLocation(BusinessLocation location)
    {
        Require("Business Location - Add");
        location.ShopName = location.ShopName.Trim();
        location.DocumentPrefix = location.DocumentPrefix.Trim();
        if (LocationProblem(null, location.ShopName, location.DocumentPrefix, location.DocumentStartNumber) is { } why)
            throw new InvalidOperationException(why);
        Locations.Add(location);
        Warehouses.Add(new Warehouse { Name = location.ShopName, Location = location, IsDefault = true });
        Warehouses.Add(new Warehouse { Name = location.ShopName + "-Stock Correction", Location = location, IsUsedForStockCorrection = true });
        if (location.DefaultWarehouse.Length == 0) location.DefaultWarehouse = location.ShopName;
        AddCashRegisterCore(location, "01", $"{location.DocumentPrefix} Main Drawer", location.DocumentPrefix, "", isAdjustment: false);
        EnsurePrinterSettings();
        PersistLocations();
        PersistPrinterSettings();
    }

    /// <summary>Checks a location before it is added or saved: shop name, prefix and start number.</summary>
    public void CheckLocation(BusinessLocation location)
    {
        if (LocationProblem(location, location.ShopName, location.DocumentPrefix, location.DocumentStartNumber) is { } why)
            throw new InvalidOperationException(why);
    }

    /// <summary>Why these values cannot be saved for <paramref name="existing"/> (null for a new location), or null when they can.</summary>
    public string? LocationProblem(BusinessLocation? existing, string shopName, string prefix, int startNumber)
    {
        shopName = shopName.Trim();
        prefix = prefix.Trim();
        if (shopName.Length == 0) return "Shop Name cannot be empty.";
        if (prefix.Length == 0) return "Prefix for Documents cannot be empty.";
        if (startNumber < 1) return "Start Number for all documents must be 1 or more.";
        if (Locations.Any(l => l != existing && l.ShopName.Equals(shopName, StringComparison.OrdinalIgnoreCase)))
            return $"A business location named {shopName} already exists.";
        if (Locations.Any(l => l != existing && l.DocumentPrefix.Equals(prefix, StringComparison.OrdinalIgnoreCase)))
            return $"The prefix {prefix} is already used by another location, so document numbers would repeat.";
        if (existing is null && Warehouses.Any(w => w.Name.Equals(shopName, StringComparison.OrdinalIgnoreCase)))
            return $"A warehouse named {shopName} already exists, so the location's default warehouse cannot take that name.";
        if (existing is null && FindRegister($"01 - {prefix} Main Drawer") is not null)
            return $"A cash register named 01 - {prefix} Main Drawer already exists, so the new location's first register cannot take that name.";
        return null;
    }

    /// <summary>
    /// Deletes a business location that was never used: no invoices, returns, GRNs, payments or stock documents,
    /// no money in its registers and no stock in its warehouses. The last location cannot be deleted.
    /// </summary>
    public void DeleteBusinessLocation(BusinessLocation location, CashRegisterInfo? inUse)
    {
        Require("Business Location - Delete");
        var name = location.ShopName;
        string? why = Locations.Count == 1 ? "The last business location cannot be deleted."
            : inUse?.Location == location ? $"Billing is using {inUse.Name} of {name}. Change the business location on the billing screen first."
            : Invoices.Any(i => i.BusinessLocation == name || location.Registers.Any(r => r.Name == i.CashRegister)) ||
              Returns.Any(r => r.BusinessLocation == name || location.Registers.Any(c => c.Name == r.CashRegister)) ? $"{name} has sales invoices or returns."
            : Grns.Any(g => g.BusinessLocation == name) || SupplierPayments.Any(p => p.BusinessLocation == name) ? $"{name} has GRNs or supplier payments."
            : PurchaseReturns.Any(r => r.BusinessLocation == name) ? $"{name} has purchase returns."
            : StockDocuments.Any(d => d.BusinessLocation == name) ? $"{name} has stock transfers or corrections."
            : location.Registers.Any(r => r.Total != 0) ? $"A cash register of {name} still holds money."
            : Warehouses.Where(w => w.Location == location).Any(w => _catalog.StockMoves.Any(m => _catalog.WarehouseOf(m) == w.Name))
                ? $"A warehouse of {name} has stock movements." : null;
        if (why is not null) throw new InvalidOperationException(why + (Locations.Count == 1 ? "" : " It cannot be deleted."));
        Warehouses.RemoveAll(w => w.Location == location);
        Locations.Remove(location);
        PersistLocations();
    }

    // ================= Employees =================

    public string NextEmployeeCode() =>
        $"E{Employees.Select(e => int.TryParse(e.Code.TrimStart('E'), out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1:00000}";

    /// <summary>
    /// Adds or updates an employee. A user name gives the employee a login (Access Rights > Logins). The designation picks
    /// the login group of a new login; an old login keeps the group given in Access Rights until the designation changes.
    /// </summary>
    public void SaveEmployee(Employee employee, bool isNew, string oldName, string? oldDesignation = null)
    {
        Require(isNew ? "Employee - Add" : "Employee - Edit");
        if (AdministratorProblem(isNew ? null : employee, employee.UserName, employee.Designation, oldDesignation) is { } why) throw new InvalidOperationException(why);
        if (employee.FirstName.Trim().Length == 0) throw new InvalidOperationException("First Name cannot be empty.");
        if (Employees.Any(e => e != employee && e.Code.Equals(employee.Code, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Employee code {employee.Code} is already used.");
        if (employee.UserName.Length > 0 &&
            Logins.Any(l => l.Name.Equals(employee.UserName, StringComparison.OrdinalIgnoreCase) && l.EmployeeCode != employee.Code))
            throw new InvalidOperationException($"User name {employee.UserName} is already used.");
        if (isNew) Employees.Add(employee);
        var before = Logins.FirstOrDefault(l => l.EmployeeCode == employee.Code);
        Logins.RemoveAll(l => l.EmployeeCode == employee.Code);
        if (employee.UserName.Length > 0)
        {
            var group = LoginGroupOf(before, employee.UserName, employee.Designation, oldDesignation);
            Logins.Add(new LoginAccount(employee.UserName, LoginGroups.Contains(group) ? group : "", employee.Code, employee.IsActive, SameName(employee.UserName, "Admin")));
        }
        if (!isNew && oldName != employee.Name)
            foreach (var d in StockDocuments.Where(d => d.Employee == oldName)) d.Employee = employee.Name;
        PersistEmployee(employee);
        // The rules of a login follow its new name, and go when the login goes.
        if (before is not null && !SameName(before.Name, employee.UserName) && AccessRights.Any(a => SameName(a.Login, before.Name)))
            ChangeAccess(() =>
            {
                if (employee.UserName.Length == 0) AccessRights.RemoveAll(a => SameName(a.Login, before.Name));
                foreach (var rule in AccessRights.Where(a => SameName(a.Login, before.Name))) rule.Login = employee.UserName;
            });
    }

    /// <summary>The designation picks the group of a new login; an old one keeps its group until the designation changes.</summary>
    private static string LoginGroupOf(LoginAccount? before, string userName, string designation, string? oldDesignation) =>
        before is not null && oldDesignation == designation ? before.Group
        : designation == "Manager" || SameName(userName, "Admin") ? Administrators
        : designation == "Store Keeper" ? "Store Keepers" : "Cashiers";

    /// <summary>
    /// Why the signed-in login may not save this employee, or null: only an administrator may make, change (password
    /// included) or delete the employee of an administrator.
    /// </summary>
    public string? AdministratorProblem(Employee? employee, string userName, string designation, string? oldDesignation)
    {
        if (ActsAsAdministrator) return null;
        var before = employee is null ? null : Logins.FirstOrDefault(l => l.EmployeeCode == employee.Code);
        return (before is not null && LoginService.IsSuperUser(this, before.Name))
            || (userName.Length > 0 && LoginGroupOf(before, userName, designation, oldDesignation) == Administrators)
            ? "Only an administrator can add, change or delete the login of an administrator." : null;
    }

    public void DeleteEmployee(Employee employee)
    {
        Require("Employee - Delete");
        if (AdministratorProblem(employee, "", "", null) is { } why) throw new InvalidOperationException(why);
        if (Grns.Any(g => g.ReceivingEmployee == employee.Name) || StockDocuments.Any(d => d.Employee == employee.Name))
            throw new InvalidOperationException($"{employee.Name} is on GRNs or stock documents, so the employee cannot be deleted. Mark the employee inactive instead.");
        ChangeAccess(() =>
        {
            Employees.Remove(employee);
            AccessRights.RemoveAll(a => Logins.Any(l => l.EmployeeCode == employee.Code && SameName(l.Name, a.Login)));
            Logins.RemoveAll(l => l.EmployeeCode == employee.Code);
            DatabaseSession.Current?.Users.DeleteEmployeeAsync(employee.Code).GetAwaiter().GetResult();
        });
    }

    public void PersistEmployee(Employee employee)
    {
        if (_seeding) return;
        var session = DatabaseSession.Current;
        if (session is null) return;
        try { session.Users.UpsertEmployeeAsync(employee, Logins.FirstOrDefault(l => l.EmployeeCode == employee.Code)?.Group ?? "").GetAwaiter().GetResult(); }
        catch (Exception ex) { throw new InvalidOperationException("Could not save the employee to the database.\n" + ex.Message, ex); }
    }

    /// <summary>Writes locations, warehouses and registers after onboard or a location edit.</summary>
    public void PersistLocations()
    {
        PersistWarehouses();
    }

    // ================= Sample data =================

    /// <summary>The default and stock correction warehouses of each location, and two sub-warehouses of the main store.</summary>
    private void SeedWarehouses()
    {
        foreach (var location in Locations)
        {
            Warehouses.Add(new Warehouse { Name = location.ShopName, Location = location, IsDefault = true });
            Warehouses.Add(new Warehouse { Name = location.ShopName + "-Stock Correction", Location = location, IsUsedForStockCorrection = true });
        }
        var main = Locations[0];
        Warehouses.Add(new Warehouse { Name = "Nugegoda Warehouse", Location = main });
        Warehouses.Add(new Warehouse { Name = "Maharagama Warehouse", Location = main });
        _catalog.DefaultWarehouse = main.ShopName;
        foreach (var location in Locations) location.DefaultWarehouse = location.ShopName;
    }

    private void SeedEmployees()
    {
        Employees.AddRange(
        [
            new Employee
            {
                Code = "E00001", FirstName = "Admin", SearchCode = "ADMIN", Department = "Management", Designation = "Manager",
                BusinessLocation = Locations[0].ShopName, UserName = "Admin", JoiningDate = DateTime.Today.AddYears(-3),
                CanHaveAppointment = false, City = "Colombo 03", Mobile = "0770000001",
            },
            new Employee
            {
                Code = "E00002", FirstName = "Kasun", LastName = "Wijeratne", SearchCode = "KASUN", Department = "Sales",
                Designation = "Cashier", BusinessLocation = Locations[0].ShopName, UserName = "kasun", Gender = "Male",
                JoiningDate = DateTime.Today.AddYears(-1).AddDays(-45), CanHaveAppointment = true, WorkShift = "Morning (8 AM - 4 PM)",
                City = "Nugegoda", Mobile = "0771122334", HourRate = 450m, SalesCommissionPercent = 1m,
            },
            new Employee
            {
                Code = "E00003", FirstName = "Nadeesha", LastName = "Herath", SearchCode = "NADEE", Department = "Stores",
                Designation = "Store Keeper", BusinessLocation = Locations[0].ShopName, UserName = "nadeesha", Gender = "Female",
                JoiningDate = DateTime.Today.AddMonths(-8), WorkShift = "Full Day (9 AM - 6 PM)", City = "Maharagama",
                Mobile = "0715566778", HourRate = 420m,
            },
        ]);
        foreach (var e in Employees) SaveEmployee(e, isNew: false, e.Name);
        // One sample rule: cashiers cannot change prices on the bill (shown in red under Functionalities, as in 0096).
        AccessRights.Add(new AccessRight
        {
            LoginGroup = "Cashiers", FunctionalityName = "Sales Invoice - Change Price", Allowed = false,
        });
    }

    /// <summary>
    /// Builds the stock ledger of the sample data: an opening stock, the sample GRNs, sales and returns, one stock
    /// correction for stock that went missing and two transfers to the sub-warehouses. The sample stock figures are the
    /// result, so the opening stock is worked out backwards from them.
    /// </summary>
    private void SeedStockLedger()
    {
        var moves = _catalog.StockMoves;
        var main = Locations[0];
        var mainWarehouse = DefaultWarehouseOf(main).Name;
        var today = DateTime.Today;
        foreach (var grn in Grns.Where(g => g.Status == GrnStatus.Saved))
            foreach (var line in grn.Lines)
                moves.Add(new StockMove(grn.Date, line.Product.Code, line.SalesQuantity, $"PURCHASE based on {grn.Number}")
                { Warehouse = grn.Warehouse, DocumentType = "PURCHASE", DocumentNumber = grn.Number });
        foreach (var invoice in Invoices)
        {
            var warehouse = DefaultWarehouseOf(LocationNamed(invoice.BusinessLocation)).Name;
            foreach (var line in invoice.Lines)
            {
                moves.Add(new StockMove(invoice.SavedAt, line.Product.Code, -line.Quantity, $"SALES based on {invoice.Number}")
                { Warehouse = warehouse, DocumentType = "SALES", DocumentNumber = invoice.Number });
                if (invoice.CanceledAt is { } at)
                    moves.Add(new StockMove(at, line.Product.Code, line.Quantity, $"SALES CANCEL based on {invoice.Number}")
                    { Warehouse = warehouse, DocumentType = "SALES CANCEL", DocumentNumber = invoice.Number });
            }
        }
        foreach (var record in Returns)
            foreach (var item in record.Items)
                moves.Add(new StockMove(record.Date, item.Line.Product.Code, item.Line.Quantity, $"SALES RETURN based on {record.Number}")
                { Warehouse = mainWarehouse, DocumentType = "SALES RETURN", DocumentNumber = record.Number });

        // Two transfers to the sub-warehouses (total stock unchanged).
        SeedTransfer(today.AddDays(-30).AddHours(10), "Nugegoda Warehouse", "Restocking the Nugegoda branch store", ("T00073", 20), ("T00074", 10), ("T00082", 10));
        SeedTransfer(today.AddDays(-12).AddHours(15), "Maharagama Warehouse", "Household items for Maharagama", ("T00079", 24), ("T00083", 6));

        // Opening stock: what the sample stock needs after the moves above. Where more was sold than bought, the
        // opening is 0 and the difference was written off by a stock correction (expired dairy and bread).
        var opening = today.AddDays(-300);
        var correctionDate = today.AddDays(-90).AddHours(18);
        var correction = new StockDocument
        {
            Number = PeekStockCorrectionNumber(main), Type = StockDocumentType.StockCorrection, Date = correctionDate,
            BusinessLocation = main.ShopName, FromWarehouse = mainWarehouse, ToWarehouse = CorrectionWarehouseOf(main).Name,
            Employee = "Nadeesha Herath", Comment = "Expired stock written off",
        };
        foreach (var product in _catalog.AllForManager())
        {
            var moved = moves.Where(m => m.ItemCode == product.Code).Sum(m => m.Quantity);
            var start = product.Stock - moved;
            if (start >= 0)
            {
                if (start > 0)
                    moves.Add(new StockMove(opening, product.Code, start, "OPENING STOCK")
                    { Warehouse = mainWarehouse, DocumentType = "OPENING STOCK", DocumentNumber = product.Code });
                continue;
            }
            // start < 0: stock went missing. Open with 12 units and write off the shortfall plus those 12, so the
            // moves end at the sample stock: 12 + moved - writeOff = Stock.
            const decimal openingUnits = 12;
            var writeOff = -start + openingUnits;
            moves.Add(new StockMove(opening, product.Code, openingUnits, "OPENING STOCK")
            { Warehouse = mainWarehouse, DocumentType = "OPENING STOCK", DocumentNumber = product.Code });
            var system = moves.Where(m => m.ItemCode == product.Code && _catalog.WarehouseOf(m) == mainWarehouse && m.Date < correctionDate)
                .Sum(m => m.Quantity);
            correction.Lines.Add(new StockDocumentLine(product, system - writeOff, system) { SerialNo = correction.Lines.Count + 1 });
            moves.Add(new StockMove(correctionDate, product.Code, -writeOff, $"STOCK CORRECTION based on {correction.Number}")
            { Warehouse = mainWarehouse, DocumentType = "STOCK CORRECTION", DocumentNumber = correction.Number });
            moves.Add(new StockMove(correctionDate, product.Code, writeOff, $"STOCK CORRECTION based on {correction.Number}")
            { Warehouse = correction.ToWarehouse, DocumentType = "STOCK CORRECTION", DocumentNumber = correction.Number });
        }
        if (correction.Lines.Count > 0)
        {
            StockDocuments.Add(correction);
            _nextStockCorrectionNo++;
        }
    }

    private void SeedTransfer(DateTime at, string to, string comment, params (string Code, decimal Qty)[] items)
    {
        var main = Locations[0];
        var from = DefaultWarehouseOf(main).Name;
        var doc = new StockDocument
        {
            Number = PeekStockTransferNumber(main), Type = StockDocumentType.StockTransfer, Date = at, BusinessLocation = main.ShopName,
            FromWarehouse = from, ToWarehouse = to, Employee = "Nadeesha Herath", Comment = comment, DriverName = "Ruwan Kumara",
        };
        _nextStockTransferNo++;
        foreach (var (code, qty) in items)
        {
            var product = _catalog.FindByCode(code)!;
            doc.Lines.Add(new StockDocumentLine(product, qty, 0) { SerialNo = doc.Lines.Count + 1 });
            _catalog.StockMoves.Add(new StockMove(at, code, -qty, $"STOCK TRANSFER based on {doc.Number} to {to}")
            { Warehouse = from, DocumentType = "STOCK TRANSFER", DocumentNumber = doc.Number });
            _catalog.StockMoves.Add(new StockMove(at, code, qty, $"STOCK TRANSFER based on {doc.Number} from {from}")
            { Warehouse = to, DocumentType = "STOCK TRANSFER", DocumentNumber = doc.Number });
        }
        StockDocuments.Add(doc);
    }
}
