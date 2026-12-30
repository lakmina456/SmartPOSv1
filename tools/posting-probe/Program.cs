// Checks that a purchase, sales, cash or stock document is saved whole or not at all. Runs only on a COPY of the SmartPOS database:
//   dotnet run --project tools/posting-probe -- <copy database name>
// Each check compares three things: the store in memory, the tables, and a second store loaded from the tables (a restart).
using System.Globalization;
using System.IO;
using Microsoft.Data.SqlClient;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using SmartPOSv1.ViewModels;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var saved = ConnectionConfigStore.Load();
if (args.Length != 1 || string.Equals(args[0], saved.Database, StringComparison.OrdinalIgnoreCase) ||
    string.Equals(args[0], "SmartPOS", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Give the name of a copy database. The working database is refused.");
    return 2;
}
saved.Database = args[0];
var session = DatabaseSession.TryAttach(saved) ?? throw new InvalidOperationException("The database is not enabled.");
var failures = 0;
var books = "";

StoreData Load()
{
    var s = new StoreData(new ProductCatalog());
    MasterDataSync.Sync(session, s);
    return s;
}

void Sql(string text)
{
    using var c = session.Factory.CreateOpenConnection();
    using var cmd = new SqlCommand(text, c);
    cmd.ExecuteNonQuery();
}

string Tables()
{
    using var c = session.Factory.CreateOpenConnection();
    var parts = new List<string>();
    // Row ids and time stamps change when a row is written again with the same values, so they are left out.
    foreach (var t in new[] { "Items", "ItemBatchs", "StockTransactions", "Grns", "GrnItems", "SupplierPayments",
                 "SupplierPaymentAllocations", "SupplierReturns", "SupplierReturnItems", "SupplierReturnAllocations", "Suppliers", "CashRegisters", "CreditCardSlips", "DocumentNumberSeries",
                 "SalesInvoices", "InvoiceItems", "InvoicePayments", "Customers", "SetUpTableRows", "SalesReturns", "SalesReturnItems",
                 "ReceivedPayments", "ReceivedPaymentTenders", "ReceivedPaymentAllocations", "StockDocuments", "StockDocumentItems",
                 "CashTransfers", "CashTransferSlips", "AccountEntries", "Cheques" })
    {
        using var cols = new SqlCommand($"SELECT STUFF((SELECT ',' + QUOTENAME(name) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.{t}') " +
            "AND is_identity = 0 AND name NOT IN ('ModificationDate','CreationDate','Id') ORDER BY column_id FOR XML PATH('')),1,1,'')", c);
        using var cmd = new SqlCommand($"SELECT CAST(COUNT(*) AS varchar(9)) + ':' + CAST(ISNULL(CHECKSUM_AGG(CHECKSUM({cols.ExecuteScalar()})),0) AS varchar(12)) FROM dbo.{t}", c);
        parts.Add($"{t}={cmd.ExecuteScalar()}");
    }
    return string.Join("\n", parts);
}

string Memory(StoreData s, bool counters = true)
{
    var lines = new List<string>();
    lines.AddRange(s.Catalog.AllForManager().OrderBy(p => p.Code).Select(p =>
        $"item {p.Code} {p.Stock:0.####} {p.Cost:0.####} {p.LastPurchasePrice:0.####} {p.Price:0.####} {p.Mrp:0.####} {p.PreferredSupplier} " +
        string.Join(";", s.Catalog.BatchesOf(p).Select(b => $"{b.BatchNo}/{b.Stock:0.####}").Order())));
    lines.AddRange(s.Catalog.StockMoves.Select(m => $"move {m.ItemCode} {m.Quantity:0.####} {m.Narration} {m.DocumentNumber}").Order());
    lines.AddRange(s.Grns.Select(g => $"grn {g.Number} {g.Status} {g.PaidAmount:0.##} {g.GrandTotal:0.##} {g.CashRegister} {g.SupplierName} {g.Lines.Count}").Order());
    lines.AddRange(s.SupplierPayments.Select(p => $"pay {p.Number} {p.Supplier.Code} {p.Amount:0.##} {p.Mode} {p.CashRegister} {p.AdvanceAmount:0.##} " +
        string.Join(";", p.Allocations.Select(a => $"{a.GrnNumber}/{a.Amount:0.##}"))).Order());
    lines.AddRange(s.PurchaseReturns.Select(r => $"purchase return {r.Number} {r.Status} {r.GrnNumber} {r.SupplierName} {r.Warehouse} {r.TotalAmount:0.##} " +
        $"{r.InvoiceDiscountAmount:0.##} {r.GrnRoundOff:0.##} {r.AdvanceAmount:0.##} {r.OtherPendingCleared:0.##} {r.CashRegister} {r.Note} " +
        string.Join(";", r.Lines.Select(l => $"{l.Item.Product.Code}/{l.GrnLineIndex}/{l.Item.Quantity:0.###}/{l.Item.FreeQuantity:0.###}/{l.Item.TotalTax:0.##}")) + " " +
        string.Join(";", r.Allocations.Select(a => $"{a.GrnNumber}/{a.Amount:0.##}").Order())).Order());
    lines.AddRange(s.Suppliers.Select(x => $"supplier {x.Code} {x.Name} {x.AdvanceAmount:0.##} {x.OtherPendingAmount:0.##} {x.OpeningBalance:0.##}").Order());
    lines.AddRange(s.Locations.SelectMany(l => l.Registers).Select(r => $"register {r.Name} {r.Cash:0.##} {r.CardSlips.Count}").Order());
    lines.AddRange(s.Invoices.Select(i => $"invoice {i.Number} {i.HoldNote} {i.Total:0.##} {i.RoundOff:0.##} {i.Customer} {i.IsCanceled} {i.IsDelivered} " +
        string.Join(";", i.Lines.Select((l, n) => $"{l.Product.Code}/{l.Quantity:0.###}/{i.ReturnedQuantity(n):0.###}")) + " " +
        string.Join(";", i.Payments.Select(p => $"{p.Mode}/{p.Amount:0.##}/{p.InRegister}"))).Order());
    lines.AddRange(s.Estimates.Select(e => $"estimate {e.Number} {e.Total:0.##} {e.HoldNote}").Order());
    lines.AddRange(s.HeldInvoices.Select(h => $"held {h.HoldKey} {h.ItemCount} {h.HoldNote}").Order());
    lines.AddRange(s.Customers.Select(c => $"customer {c.Code} {c.StoreCredit:0.##} {c.AdvanceAmount:0.##} {c.LoyaltyPoints:0.##}").Order());
    foreach (var t in new[] { StoreData.HiddenTables.GiftCards, StoreData.HiddenTables.GiftCardHistory, StoreData.HiddenTables.Coupons, StoreData.HiddenTables.CouponUsage,
                 "purchase_orders", "supplier_cheques", "credit_notes", "fa_manual" })
        lines.AddRange(s.HiddenTable(t).Select(x => $"{t} " + string.Join(";", x.Keys.Order().Select(k => $"{k}={x.Text(k)}"))).Order());
    lines.AddRange(s.Returns.Select(x => $"return {x.Number} {x.ReturnAmount:0.##} {x.RefundMode} {x.InvoiceNumber} {x.Customer} {x.GiftCardNumber}").Order());
    lines.AddRange(s.Receipts.Select(x => $"receipt {x.Number} {x.CustomerName} {x.Amount:0.##} {x.PaymentMode} {x.InvoiceNumbers} {x.Returnable:0.##} {x.CanceledAt is null}").Order());
    lines.AddRange(s.CashTransfers.Select(x => $"cash transfer {x.Number} {x.FromRegister} {x.ToRegister} {x.Amount:0.##} {x.StartEndRegister} {x.ToBankAccount} {x.CardAmount:0.##}").Order());
    lines.AddRange(s.StockDocuments.Select(x => $"stock document {x.Number} {x.Type} {x.Status} {x.FromWarehouse} {x.ToWarehouse} {x.DriverName} {x.TotalQuantity:0.###}").Order());
    // Rounded as SQL Server stores it: 21:45:48.999 comes back as 21:45:49.000.
    lines.AddRange(s.FaPostings().Select(e => $"entry {e.DocumentNumber} {e.TransactionType} {e.AccountName} Cr {e.CreditAmount:0.00} Dr {e.DebitAmount:0.00} " +
        $"{new System.Data.SqlTypes.SqlDateTime(e.TransactionDate).Value:yyyyMMddHHmmss} {e.CashRegister} {e.ChequeNumber} {e.BankName} {e.BusinessLocation} {e.NarrationText}").Order());
    lines.AddRange(s.Table("financial_accounts").Select(a => $"account {a.Text("AccountName")} {a.Text("AccountGroup")} {a.Text("AccountType")}").Order());
    lines.AddRange(s.Cheques.Select(c => $"cheque {c.InvoiceNumber} {c.ChequeNumber} {c.ChequeStatus} {c.DepositedBankName}").Order());
    lines.AddRange(s.Table("event_logs").Select(x => $"event {x.Text("EventCode")} {x.Text("Narration")}").Order());
    if (counters) lines.Add($"next {s.NextGrnNumber} {s.NextSupplierPaymentNumber} {s.NextPurchaseReturnNumber} {s.NextInvoiceNumber} {s.NextEstimateNumber} " +
        $"{s.NextReturnNumber} {s.NextReceiptNumber} {s.NextStockTransferNumber} {s.NextStockCorrectionNumber} {s.PeekTransferNumber(s.Locations[0])}");
    return string.Join("\n", lines);
}

void Check(string name, bool ok, string detail = "")
{
    if (!ok) failures++;
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}{(ok || detail.Length == 0 ? "" : "\n" + detail)}");
}

string Diff(string a, string b)
{
    var (x, y) = (a.Split('\n'), b.Split('\n'));
    return string.Join("\n", x.Except(y).Take(6).Select(l => "      - " + l).Concat(y.Except(x).Take(6).Select(l => "      + " + l)));
}

void Same(string name, string expected, string actual) => Check(name, expected == actual, Diff(expected, actual));

Grn NewGrn(StoreData s, GrnStatus status, bool cash, params (string Code, decimal Qty)[] items)
{
    var location = s.Locations[0];
    return new Grn
    {
        Number = s.PeekGrnNumber(location), Date = DateTime.Now, ReceivedOn = DateTime.Today, BusinessLocation = location.ShopName,
        Warehouse = s.DefaultWarehouseOf(location).Name, Supplier = s.Suppliers.First(x => x.IsActive), SupplierInvoiceNumber = "PROBE",
        Lines = items.Select((i, n) => new GrnLine(s.Catalog.FindByCode(i.Code)!, i.Qty) { SerialNo = n + 1 }).ToList(),
        IsPaymentByCash = cash, Status = status,
    };
}

// Makes the write of one table fail, runs the action, and checks that nothing changed anywhere.
void MustRollBack(string name, StoreData s, string table, Action action)
{
    var (memory, tables) = (Memory(s), Tables());
    Sql($"CREATE TRIGGER dbo.TR_Probe ON dbo.{table} AFTER INSERT, UPDATE AS BEGIN RAISERROR('probe failure in {table}', 16, 1); ROLLBACK; END");
    var message = "";
    try { action(); }
    catch (InvalidOperationException ex) { message = ex.Message; }
    finally { Sql("DROP TRIGGER dbo.TR_Probe"); }
    Check($"{name} [{table} fails]: the user gets an error", message.Length > 0);
    Same($"{name} [{table} fails]: tables unchanged", tables, Tables());
    Same($"{name} [{table} fails]: memory unchanged", memory, Memory(s));
}

// The accounts against the documents: what stands between them must never change, whatever is saved or deleted.
// Customers: pending invoices and cheques not cleared yet, less the advance. Suppliers: the advance less what the shop owes.
string Books(StoreData s)
{
    var balances = s.AccountBalances(DateTime.MinValue, DateTime.MaxValue.Date);
    decimal Of(Func<string, bool> account) => balances.Where(b => account(b.Key)).Sum(b => b.Value);
    var drawers = s.Locations.SelectMany(l => l.Registers).Sum(r => r.Cash);
    var lines = new List<string> { $"petty cash less drawers {Of(a => a.StartsWith("Petty Cash A/c")) - drawers:0.00}" };
    foreach (var c in s.Customers)
    {
        var invoices = s.Invoices.Where(i => i.CustomerInfo == c && !i.IsCanceled).ToList();
        var cheques = invoices.SelectMany(i => i.Payments).Where(p => p.Mode == "Cheque" && p.ReceiptNumber.Length == 0).Sum(p => p.Amount)
            + s.Receipts.Where(r => r.Customer == c && r.CanceledAt is null).SelectMany(r => r.Tenders).Where(p => p.Mode == "Cheque").Sum(p => p.Amount);
        lines.Add($"customer {c.Code} {Of(a => a == c.LedgerAccount) - invoices.Sum(i => i.PendingAmount) - cheques + c.AdvanceAmount:0.00}");
    }
    foreach (var x in s.Suppliers)
        lines.Add($"supplier {x.Code} {Of(a => a.Contains($"[S-{x.Code}]")) + s.PendingToSupplier(x) + x.OtherPendingAmount - x.AdvanceAmount:0.00}");
    return string.Join("\n", lines);
}

string Unbalanced(StoreData s) => string.Join("\n", s.FaPostings().GroupBy(e => e.DocumentNumber).Where(g => g.Sum(e => e.CreditAmount - e.DebitAmount) != 0)
    .Select(g => $"      {g.Key} {g.Sum(e => e.CreditAmount - e.DebitAmount):0.00}: " + string.Join("; ", g.Select(e => $"{e.AccountName} {e.CreditAmount - e.DebitAmount:0.00}"))));

void MatchesRestart(string name, StoreData s)
{
    Same($"{name}: same after a restart", Memory(s), Memory(Load()));
    Check($"{name}: every document has equal debits and credits", Unbalanced(s).Length == 0, Unbalanced(s));
    Same($"{name}: drawers, customers and suppliers agree with their accounts", books, Books(s));
}

var store = Load();
var untouched = Tables();
store = Load();
Same("Loading the store again writes nothing", untouched, Tables());
Check("Every document already there has account entries", store.Invoices.Where(i => !i.IsCanceled && i.Total > 0).All(i => store.FaPostings().Any(e => e.DocumentNumber == i.Number)));
Check("Every document already there has equal debits and credits", Unbalanced(store).Length == 0, Unbalanced(store));
books = Books(store);
var catalog = store.Catalog;
var drawer = store.Locations[0].Registers[0];
var second = store.Locations[0].Registers.FirstOrDefault(r => r != drawer);
if (second is null)
{
    second = store.AddCashRegister(store.Locations[0], "98", "Probe Drawer", "PB", "", false);
    store.PersistLocations();
}
if (drawer.Cash < 50000) drawer.Cash = 50000;
if (second.Cash < 50000) second.Cash = 50000;
store.PersistRegisterState(drawer);
store.PersistRegisterState(second);
if (store.Locations.Count == 1)
{
    store.AddBusinessLocation(new BusinessLocation
    {
        ShopName = "Probe Shop", DocumentPrefix = "PS", CompanyName = store.Locations[0].CompanyName, Address1 = "", City = "", Phone = "",
    });
    store.PersistLocations();
}
store = Load(); catalog = store.Catalog; // the accounts of a new shop are made when the store is loaded
drawer = store.FindRegister(drawer.Name)!; second = store.FindRegister(second.Name)!;
var batchItem = catalog.AllForManager().FirstOrDefault(catalog.IsBatchItem)?.Code ?? "T00081";
(string, decimal)[] lines = [("T00071", 5), ("T00076", 3), (batchItem, 4)];

books = Books(store); // the drawers were filled by hand above
MatchesRestart("Start", store);

foreach (var table in new[] { "StockTransactions", "Items", "ItemBatchs", "Grns", "GrnItems", "Suppliers", "SupplierPayments", "CashRegisters" })
    MustRollBack("Save cash GRN", store, table, () => store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, lines), catalog, drawer));

var stockBefore = catalog.FindByCode("T00071")!.Stock;
var cashBefore = drawer.Cash;
var first = store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, lines), catalog, drawer);
Check("Save cash GRN: stock up 5, cash down by the total", catalog.FindByCode("T00071")!.Stock == stockBefore + 5 && drawer.Cash == cashBefore - first.GrandTotal);
MatchesRestart("Save cash GRN", store);

var restarted = Load();
try
{
    var next = restarted.SaveGrn(NewGrn(restarted, GrnStatus.Saved, false, ("T00071", 1)), restarted.Catalog, null);
    Check("After a restart: the next GRN gets a new number", next.Number != first.Number);
}
catch (InvalidOperationException ex) { Check("After a restart: the next GRN gets a new number", false, "      " + ex.Message); }
store = Load(); catalog = store.Catalog;
drawer = store.FindRegister(drawer.Name)!; second = store.FindRegister(second.Name)!;

var held = store.SaveGrn(NewGrn(store, GrnStatus.Held, false, ("T00071", 2)), catalog, null);
MatchesRestart("Hold GRN", store);
MustRollBack("Save the held GRN", store, "GrnItems", () =>
{
    var again = NewGrn(store, GrnStatus.Saved, false, ("T00071", 2));
    store.SaveGrn(new Grn { Number = held.Number, Date = again.Date, ReceivedOn = again.ReceivedOn, BusinessLocation = again.BusinessLocation,
        Warehouse = again.Warehouse, Supplier = again.Supplier, Lines = again.Lines, Status = GrnStatus.Saved }, catalog, null);
});
store.DeleteGrn(held, catalog);
MatchesRestart("Delete the held GRN", store);

// "Discount Amount": less to pay the supplier, the same purchase price, and the discount in its own account.
Grn Discounted(decimal discount)
{
    var grn = NewGrn(store, GrnStatus.Saved, false, ("T00071", 2));
    grn.PaymentDiscount = discount;
    return store.SaveGrn(grn, catalog, null);
}
var full = Discounted(0);
var cheaper = Discounted(10);
string PurchaseDebit(Grn g) => store.FaPostings().Where(e => e.DocumentNumber == g.Number && e.AccountName == "Purchase A/c").Sum(e => e.DebitAmount).ToString();
Check("GRN discount: less to pay, same purchase price",
    cheaper.GrandTotal == cheaper.TotalAmount - 10 && cheaper.PendingAmount == cheaper.GrandTotal
    && PurchaseDebit(cheaper) == (cheaper.TotalAmount - cheaper.RoundOff - cheaper.TotalTax).ToString());
Check("GRN discount: credited to Purchase Discount A/c",
    store.FaPostings().Any(e => e.DocumentNumber == cheaper.Number && e.AccountName.StartsWith("Purchase Discount A/c") && e.CreditAmount == 10)
    && store.FaPostings().Where(e => e.DocumentNumber == cheaper.Number).Sum(e => e.DebitAmount - e.CreditAmount) == 0, Entries(cheaper.Number));
var cheaperAgain = Load().Grns.Single(g => g.Number == cheaper.Number);
Check("GRN discount: kept after a restart", cheaperAgain.PaymentDiscount == 10 && cheaperAgain.GrandTotal == cheaper.GrandTotal);
MatchesRestart("GRN with a discount", store);
var tooMuch = "";
try { Discounted(1_000_000); }
catch (InvalidOperationException ex) { tooMuch = ex.Message; }
Check("GRN discount: more than the amount to pay is refused", tooMuch.Length > 0 && Load().Grns.Count == store.Grns.Count);
store.DeleteGrn(cheaper, catalog);
store.DeleteGrn(full, catalog);
MatchesRestart("Delete the discounted GRN", store);

// Additional charges kept out of the totals, and owed to the supplier only when applied to the payment.
Grn Carried(bool separate, bool toSupplier, bool cash = false)
{
    var grn = NewGrn(store, GrnStatus.Saved, cash, ("T00071", 2));
    (grn.AdditionalCharges, grn.ChargesSeparate, grn.ChargesToSupplier) = (20, separate, toSupplier);
    return store.SaveGrn(grn, catalog, cash ? drawer : null);
}
var cashBeforeCharges = drawer.Cash;
var (inTotal, notPaid, applied, paidCash) = (Carried(false, false), Carried(true, false), Carried(true, true), Carried(true, true, true));
Check("GRN charges: a new GRN keeps them out of the total", new Grn { Number = "x", BusinessLocation = "x" }.ChargesSeparate);
Check("GRN charges: an old GRN saved with them in the total keeps them there", inTotal.Payable == inTotal.TotalAmount && inTotal.TotalAmount == inTotal.SubTotal + 20);
Check("GRN charges: out of the total and not owed when not applied", notPaid.Payable == notPaid.SubTotal && notPaid.PendingAmount == notPaid.SubTotal);
Check("GRN charges: owed when applied, on top of the grand total", applied.GrandTotal == applied.SubTotal && applied.PendingAmount == applied.GrandTotal + 20);
Check("GRN charges: debited to Purchase Freight A/c",
    store.FaPostings().Any(e => e.DocumentNumber == applied.Number && e.AccountName == "Purchase Freight A/c" && e.DebitAmount == 20)
    && store.FaPostings().Where(e => e.DocumentNumber == applied.Number).Sum(e => e.DebitAmount - e.CreditAmount) == 0
    && !store.FaPostings().Any(e => e.DocumentNumber == notPaid.Number && e.AccountName == "Purchase Freight A/c"), Entries(applied.Number));
Check("GRN charges: a cash GRN pays them", paidCash.PaidAmount == paidCash.Payable && drawer.Cash == cashBeforeCharges - paidCash.Payable);
var paidAgain = Load().Grns.Single(g => g.Number == applied.Number);
Check("GRN charges: kept after a restart", paidAgain.ChargesSeparate && paidAgain.ChargesToSupplier && paidAgain.PendingAmount == applied.PendingAmount);
MatchesRestart("GRNs with charges", store);
foreach (var carried in new[] { paidCash, applied, notPaid, inTotal }) store.DeleteGrn(carried, catalog);
MatchesRestart("Delete the GRNs with charges", store);

// General Settings "Allow Duplicate Supplier Invoice Number in GRN" off: the same supplier's number is taken once.
store.ChangeSettings([new("gen.grn_duplicate_supplier_no", "False")]);
Grn Numbered(string invoiceNumber)
{
    var basis = NewGrn(store, GrnStatus.Saved, false, ("T00071", 1));
    var grn = new Grn
    {
        Number = basis.Number, Date = basis.Date, ReceivedOn = basis.ReceivedOn, BusinessLocation = basis.BusinessLocation,
        Warehouse = basis.Warehouse, Supplier = basis.Supplier, Status = basis.Status,
        Lines = basis.Lines, SupplierInvoiceNumber = invoiceNumber,
    };
    return store.SaveGrn(grn, catalog, null);
}
var firstNumbered = Numbered("PROBE-77");
var sameNumber = "";
try { Numbered("probe-77"); }
catch (InvalidOperationException ex) { sameNumber = ex.Message; }
Check("GRN: a supplier's invoice number is refused the second time", sameNumber.Contains(firstNumbered.Number) && Load().Grns.Count == store.Grns.Count);
store.ChangeSettings([new("gen.grn_duplicate_supplier_no", "True")]);
var secondNumbered = Numbered("PROBE-77");
Check("GRN: allowed again when the setting is on", store.Grns.Contains(secondNumbered));
store.DeleteGrn(secondNumbered, catalog);
store.DeleteGrn(firstNumbered, catalog);
MatchesRestart("Delete the numbered GRNs", store);

// A GRN on credit, paid later from the second register: deleting it gives the cash back to that register.
var credit = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00076", 2)), catalog, null);
var secondCash = second.Cash;
MustRollBack("Pay supplier", store, "CashRegisters", () => store.PaySupplier(credit, 50, second, DateTime.Now));
store.PaySupplier(credit, 50, second, DateTime.Now);
MatchesRestart("Pay supplier", store);
MustRollBack("Delete GRN", store, "CashRegisters", () => store.DeleteGrn(credit, catalog));
MustRollBack("Delete GRN", store, "Items", () => store.DeleteGrn(credit, catalog));
store.DeleteGrn(credit, catalog);
Check("Delete GRN: cash back in the register that paid", second.Cash == secondCash);
MatchesRestart("Delete GRN", store);

// Editing a saved GRN takes the old one back and saves the new one in the same transaction.
var original = store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 6)), catalog, drawer);
Grn Edited() => new()
{
    Number = original.Number, Date = original.Date, ReceivedOn = original.ReceivedOn, BusinessLocation = original.BusinessLocation,
    Warehouse = original.Warehouse, Supplier = original.Supplier, IsPaymentByCash = true, Status = GrnStatus.Saved,
    Lines = [new GrnLine(catalog.FindByCode("T00071")!, 2)],
};
Check("Edit GRN: cash given back is known before the save", store.CashReturnedByDeleting(original, drawer) == original.GrandTotal);
var (editStock, editCash) = (catalog.FindByCode("T00071")!.Stock, drawer.Cash);
MustRollBack("Edit GRN", store, "SupplierPayments", () => store.SaveGrn(Edited(), catalog, drawer, original));
Check("Edit GRN refused: the old GRN is still there", store.Grns.Contains(original));
var changed = store.SaveGrn(Edited(), catalog, drawer, original);
Check("Edit GRN: stock and cash moved by the difference", catalog.FindByCode("T00071")!.Stock == editStock - 4 &&
    drawer.Cash == editCash + original.GrandTotal - changed.GrandTotal);
MatchesRestart("Edit GRN", store);

// Supplier payment with a part for a GRN and the rest as advance.
var owed = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00076", 1)), catalog, null);
SupplierPayment Pay() => store.MakeSupplierPayment(owed.Supplier!, store.Locations[0], DateTime.Now, owed.GrandTotal + 25, "Cash", second,
    [(owed, owed.GrandTotal)], false, "");
MustRollBack("Make payment", store, "SupplierPaymentAllocations", () => Pay());
var paid = Pay();
MatchesRestart("Make payment", store);
MustRollBack("Delete payment", store, "Suppliers", () => store.DeleteSupplierPayment(paid));
store.DeleteGrn(owed, catalog);
Check("Delete GRN with a shared payment: its part is an advance now", store.SupplierPayments.Single(p => p.Number == paid.Number).AdvanceAmount == paid.Amount);
MatchesRestart("Delete GRN with a shared payment", store);
store.DeleteSupplierPayment(store.SupplierPayments.Single(p => p.Number == paid.Number));
MatchesRestart("Delete payment", store);

// A document saved after a restart must never take the number of one that is already there: the save would replace it.
void NumberSurvives(string name, Func<StoreData, int> count, Func<StoreData, string> save)
{
    var a = Load();
    var (before, number) = (count(a), save(a));
    var b = Load();
    var again = save(b);
    Check($"{name}: a new number after a restart", number != again, $"      {number} was used twice");
    var kept = count(Load());
    Check($"{name}: both documents are kept", kept == before + 2, $"      {before} before, 2 saved, {kept} in the database");
}

NumberSurvives("Sales invoice", s => s.Invoices.Count, s => s.SaveInvoice(
    $"{s.Locations[0].DocumentPrefix}-I{s.NextInvoiceNumber:00000}", [new InvoiceLine(s.Catalog.FindByCode("T00071")!, 1)], 0, "",
    s.Locations[0].Registers[0], "Cash", DateTime.Now).Number);
NumberSurvives("Estimate", s => s.Estimates.Count, s => s.SaveEstimate(
    $"{s.Locations[0].DocumentPrefix}-E{s.NextEstimateNumber:00000}", [new InvoiceLine(s.Catalog.FindByCode("T00071")!, 1)], 0, "",
    s.Locations[0].Registers[0], DateTime.Now).Number);
NumberSurvives("Cash transfer", s => s.CashTransfers.Count, s => s.SaveCashTransfer(s.FindRegister(drawer.Name)!, s.FindRegister(second.Name)!, 1, []));

// The next number is kept with the document.
var last = store.PeekGrnNumber(store.Locations[0]);
Check("After a restart: same next number", Load().PeekGrnNumber(store.Locations[0]) == last);

// ================= Sales =================

store = Load(); catalog = store.Catalog;
drawer = store.FindRegister(drawer.Name)!;
store.Settings.Set("inv.round_off", "1");
var buyer = store.Customers.First(c => c.IsLoyaltyEnrolled);
buyer.StoreCredit += 500; buyer.AdvanceAmount += 500;
store.SaveCustomer(buyer, false);
const string giftCard = "GC24110001";

string InvoiceNo() => $"{store.Locations[0].DocumentPrefix}-I{store.NextInvoiceNumber:00000}";
List<InvoiceLine> Bill() => lines.Select(l => new InvoiceLine(catalog.FindByCode(l.Item1)!, l.Item2)).ToList();
decimal BillTotal() { var total = Bill().Sum(l => l.LineTotal); return total + store.RoundOffFor(total); }

// Every kind of tender at once, so one sale touches the drawer, a slip, a gift card and the customer.
IReadOnlyList<InvoicePayment> Tenders()
{
    var now = DateTime.Now;
    return
    [
        new(now, 20, "Card") { ApprovalNumber = "PROBE" + store.NextInvoiceNumber }, new(now, 10, "Cheque") { ChequeNumber = "1", BankName = "Probe" },
        new(now, 5, "Food Coupon"), new(now, 15, "Store Credit"), new(now, 25, "Advance Amount"),
        new(now, 30, "Gift Card") { GiftCardNumber = giftCard }, new(now, BillTotal() - 105 + 40, "Cash"),
    ];
}

SavedInvoice Express(string customer = "") => store.SaveInvoice(InvoiceNo(), Bill(), 0, customer, drawer, "Cash", DateTime.Now);
SavedInvoice PayNow() => store.SavePaidInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, DateTime.Now, "", Tenders(), 40, false, "", true);

books = Books(store); // the buyer's credit and advance were given by hand above
MatchesRestart("Sales start", store);
foreach (var table in new[] { "SalesInvoices", "InvoiceItems", "InvoicePayments", "StockTransactions", "Items", "ItemBatchs", "CashRegisters" })
    MustRollBack("Express Pay", store, table, () => Express());
foreach (var table in new[] { "SalesInvoices", "InvoicePayments", "StockTransactions", "CashRegisters", "CreditCardSlips", "Customers" })
    MustRollBack("Pay Now", store, table, () => PayNow());

var (saleStock, saleCash) = (catalog.FindByCode("T00071")!.Stock, drawer.Cash);
var express = Express(buyer.Name);
Check("Express Pay: stock down 5, cash up by the total", catalog.FindByCode("T00071")!.Stock == saleStock - 5 && drawer.Cash == saleCash + express.Total);
MatchesRestart("Express Pay", store);
var giftBefore = store.FindGiftCard(giftCard)!.Number("GiftCardBalance");
var mixed = PayNow();
Check("Pay Now: paid in full", mixed.PendingAmount == 0 && mixed.PaidAmount == mixed.Total);
Check("Pay Now: gift card pays 30", store.FindGiftCard(giftCard)!.Number("GiftCardBalance") == giftBefore - 30);
MatchesRestart("Pay Now", store);

MustRollBack("Cancel invoice", store, "CashRegisters", () => store.CancelInvoice(mixed));
MustRollBack("Cancel invoice", store, "SalesInvoices", () => store.CancelInvoice(mixed));
store.CancelInvoice(mixed);
Check("Cancel invoice: gift card has its money back", store.FindGiftCard(giftCard)!.Number("GiftCardBalance") == giftBefore);
MatchesRestart("Cancel invoice", store);
MustRollBack("Delete invoice", store, "CashRegisters", () => store.DeleteInvoice(express));
var usedNumber = store.NextInvoiceNumber;
store.DeleteInvoice(mixed);
store.DeleteInvoice(express);
Check("Delete invoice: stock and cash as before the sale", catalog.FindByCode("T00071")!.Stock == saleStock && drawer.Cash == saleCash);
MatchesRestart("Delete invoice", store);
Check("Delete the last invoice: its number is not given out again after a restart", Load().NextInvoiceNumber == usedNumber);

var onCredit = store.SaveInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, "Credit", DateTime.Now);
MustRollBack("Receive pending amount", store, "CashRegisters", () => store.ReceivePayment(onCredit, 10, drawer, DateTime.Now));
store.ReceivePayment(onCredit, 10, drawer, DateTime.Now);
MatchesRestart("Receive pending amount", store);

store.ReceivePendingPayments([onCredit], drawer, DateTime.Now);
Check("Receive all pending: nothing left", onCredit.PendingAmount == 0);

MustRollBack("Mark as not delivered", store, "SalesInvoices", () => store.SetInvoiceDelivered(onCredit, false));
store.SetInvoiceDelivered(onCredit, false);
MatchesRestart("Mark as not delivered", store);
var other = store.Customers.First(c => c != buyer && c.IsLoyaltyEnrolled);
var customerRefused = false;
try { store.ChangeInvoiceCustomer(onCredit, other); }
catch (InvalidOperationException) { customerRefused = true; }
Check("Change customer: a credit invoice is refused", customerRefused && onCredit.CustomerInfo == buyer);
var paidInCash = store.SaveInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, "Cash", DateTime.Now);
// Missing numbers (tutorial D045): a deleted invoice in the middle of the series, with and without a date range.
var seriesPrefix = store.Locations[0].DocumentPrefix;
var gapFirst = store.SaveInvoice(store.PeekInvoiceNumber(store.Locations[0]), Bill(), 0, "", drawer, "Cash", DateTime.Now);
var gapSecond = store.SaveInvoice(store.PeekInvoiceNumber(store.Locations[0]), Bill(), 0, "", drawer, "Cash", DateTime.Now);
store.DeleteInvoice(gapFirst);
Check("Missing numbers: the deleted one, in a range that holds its neighbours and not in a range before them",
    store.MissingInvoiceNumbers(seriesPrefix + "-I").Contains(gapFirst.Number)
    && store.MissingInvoiceNumbers(seriesPrefix + "-I", DateTime.Today, DateTime.Today).Contains(gapFirst.Number)
    && !store.MissingInvoiceNumbers(seriesPrefix + "-I", null, DateTime.Today.AddDays(-400)).Any());
// Code Format: another invoice prefix starts again at 1, and stays so after a restart (tutorial D570).
var numberBefore = store.PeekInvoiceNumber(store.Locations[0]);
store.RestartInvoiceNumbers("INV");
var newSeries = store.SaveInvoice(store.PeekInvoiceNumber(store.Locations[0]), Bill(), 0, "", drawer, "Cash", DateTime.Now);
Check("Invoice prefix: a new prefix starts at 1", newSeries.Number == $"{seriesPrefix}-INV00001", newSeries.Number);
// The program loads the settings with the store; the probe's Load() does not.
string NextAfterRestart()
{
    var again = Load();
    again.Settings.Apply(session.Settings.LoadAllAsync().GetAwaiter().GetResult());
    return again.PeekInvoiceNumber(again.Locations[0]);
}
Check("Invoice prefix: the next number after a restart of the program", NextAfterRestart() == $"{seriesPrefix}-INV00002", NextAfterRestart());
store.RestartInvoiceNumbers("I");
Check("Invoice prefix: back to the old prefix goes on after its last number", store.PeekInvoiceNumber(store.Locations[0]) == numberBefore
    && NextAfterRestart() == numberBefore, NextAfterRestart());
MustRollBack("Change customer", store, "SalesInvoices", () => store.ChangeInvoiceCustomer(paidInCash, other));
store.ChangeInvoiceCustomer(paidInCash, other);
MatchesRestart("Change customer", store);
var executive = store.Employees.First(e => e.SalesCommissionPercent > 0 || e.Name.Length > 0);
var executivePercent = executive.SalesCommissionPercent;
executive.SalesCommissionPercent = 2;
var expectedCommission = Math.Round((paidInCash.Total - paidInCash.Charges.Total) * 0.02m, 2, MidpointRounding.AwayFromZero);
MustRollBack("Change sales executive", store, "SalesInvoices", () => store.ChangeInvoiceSalesExecutive(paidInCash, executive.Name));
store.ChangeInvoiceSalesExecutive(paidInCash, executive.Name);
var executiveKept = Load().FindInvoice(paidInCash.Number)!;
Check("Change sales executive: kept with its commission after a restart",
    executiveKept.SalesExecutive == executive.Name && executiveKept.SalesCommission == expectedCommission, $"{executiveKept.SalesExecutive} {executiveKept.SalesCommission}");
store.ChangeInvoiceSalesExecutive(paidInCash, "");
executiveKept = Load().FindInvoice(paidInCash.Number)!;
Check("Change sales executive: cleared, so is the commission", executiveKept.SalesExecutive == "" && executiveKept.SalesCommission == 0);
executive.SalesCommissionPercent = executivePercent;
MustRollBack("Delivery details", store, "SetUpTableRows", () => store.DeliverInvoice(onCredit, "Probe driver", DateTime.Today.AddHours(16), "Geeta", "Left next door"));
store.DeliverInvoice(onCredit, "Probe driver", DateTime.Today.AddHours(16), "Geeta", "Left next door");
var delivered = Load();
var deliveredRow = delivered.DeliveryOf(delivered.FindInvoice(onCredit.Number)!);
Check("Delivery details: kept after a restart", delivered.FindInvoice(onCredit.Number)!.IsDelivered && deliveredRow is not null
    && (deliveredRow.Text("Employee"), deliveredRow.Text("ReceiverName"), deliveredRow.Date("DeliveryDate")) == ("Probe driver", "Geeta", DateTime.Today.AddHours(16)));

var coupon = store.HiddenTable(StoreData.HiddenTables.Coupons).First(c => c.Text("CouponStatus") == "Active").Text("CouponNumber");
SavedInvoice WithCoupon() => store.SaveInvoice(InvoiceNo(), Bill(), 0, "", drawer, "Cash", DateTime.Now, coupon: new CouponUse(coupon, 5));
foreach (var table in new[] { "SetUpTableRows", "CashRegisters", "DocumentNumberSeries" })
    MustRollBack("Sale with a coupon", store, table, () => WithCoupon());
WithCoupon();
Check("Sale with a coupon: one use counted", store.CouponUsage(store.FindCoupon(coupon)!).Count == 1);
MatchesRestart("Sale with a coupon", store);
MustRollBack("Pay Now", store, "SetUpTableRows", () => PayNow());

{
    // The unsaved bill (E-156): kept for this computer, brought back after a restart, and gone with the document that saves it.
    var onScreen = Bill();
    onScreen[0].Discount = 1;
    var open = new OpenBill(onScreen, buyer.Name, buyer.Code, "", new SpotDiscount(5, 0, "probe"), "C1", "Table 4", 2);
    string Shown(OpenBill? b) => b is null ? "none" : $"{b.Customer}/{b.CustomerCode}/{b.InvoiceDiscount?.Percent:0.##}/{b.Coupon}/{b.HoldNote}/{b.RemovedItems} " +
        string.Join(";", b.Lines.Select(l => $"{l.Product.Code}/{l.Quantity:0.###}/{l.UnitPrice:0.##}/{l.Discount:0.##}/{l.TaxRate:0.##}/{l.BatchNo}"));
    store.KeepOpenBill(open);
    Same("Open bill: the same after a restart", Shown(open), Shown(Load().OpenBill));
    SavedInvoice SellIt() => store.EndOpenBill(() => store.SaveInvoice(InvoiceNo(), Bill(), 0, "", drawer, "Cash", DateTime.Now));
    MustRollBack("Sale from an open bill", store, "InvoiceItems", () => SellIt());
    Check("Open bill: a failed save keeps it", store.OpenBill is not null && Load().OpenBill is not null);
    var fromOpen = SellIt();
    Check("Open bill: gone with the saved sale", store.OpenBill is null && Load().OpenBill is null);
    store.DeleteInvoice(fromOpen);
    var day = DateTime.Today.AddDays(-2);
    store.KeepOpenBill(open with { Number = "SP-I09000", Date = day });
    Check("Open bill: the chosen number and date are kept", Load().OpenBill is { Number: "SP-I09000" } byHand && byHand.Date == day);
    var next = InvoiceNo();
    var chosen = store.SaveInvoice("SP-I09000", Bill(), 0, "", drawer, "Cash", DateTime.Now);
    Check("Chosen invoice number: the series does not move", InvoiceNo() == next);
    var usedRefused = false;
    try { store.SaveInvoice("SP-I09000", Bill(), 0, "", drawer, "Cash", DateTime.Now); }
    catch (Exception) { usedRefused = true; }
    Check("Chosen invoice number: a used number is refused", usedRefused && store.Invoices.Count(i => i.Number == "SP-I09000") == 1);
    var ahead = $"{store.Locations[0].DocumentPrefix}-I{store.NextInvoiceNumber + 1:00000}";
    var early = store.SaveInvoice(ahead, Bill(), 0, "", drawer, "Cash", DateTime.Now);
    var inTurn = SellIt();
    Check("Chosen invoice number: the series steps over it", InvoiceNo() != ahead && store.FindInvoice(InvoiceNo()) is null);
    foreach (var sale in new[] { inTurn, early, chosen }) store.DeleteInvoice(sale);
    store.KeepOpenBill(open);
    store.KeepOpenBill(null);
    Check("Open bill: an emptied screen keeps nothing", Load().OpenBill is null);
}

{
    // Edit Sales Invoice (E-158): the same number, with the old money, stock and entries taken back in the same transaction.
    var edShop = store.Locations[0];
    var edCode = Bill()[0].Product.Code;
    // The catalog is asked each time: a stock move replaces the product object.
    decimal EdStock() => catalog.FindByCode(edCode)!.Stock;
    var (edStock0, edCash0, edNext0) = (EdStock(), drawer.Cash, InvoiceNo());
    var edFirst = store.SaveInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, "Cash", DateTime.Now);
    var (edStock1, edCash1) = (EdStock(), drawer.Cash);
    List<InvoiceLine> EdDoubled() { var edLines = Bill(); edLines[0].Quantity *= 2; return edLines; }
    SavedInvoice EdReplace(SavedInvoice of) => store.ReplaceInvoice(of, edShop,
        () => store.SaveInvoice(of.Number, EdDoubled(), 0, buyer.Name, drawer, "Cash", of.SavedAt));
    MustRollBack("Edit invoice", store, "InvoiceItems", () => EdReplace(edFirst));
    Check("Edit invoice: a failed save keeps the original", ReferenceEquals(store.FindInvoice(edFirst.Number), edFirst)
        && EdStock() == edStock1 && drawer.Cash == edCash1);
    var edSecond = EdReplace(edFirst);
    var edNumber = edFirst.Number;
    Check("Edit invoice: one invoice under the same number", store.Invoices.Count(i => i.Number == edNumber) == 1
        && ReferenceEquals(store.FindInvoice(edNumber), edSecond) && InvoiceNo() != edNext0);
    Check("Edit invoice: stock follows the new quantity", EdStock() == edStock0 - edSecond.Lines.Where(l => l.Product.Code == edCode).Sum(l => l.Quantity),
        $"      before {edStock0}, sold {edStock1}, edited {EdStock()}");
    Check("Edit invoice: the register holds the new total only", drawer.Cash == edCash0 + edSecond.Total, $"      {edCash0} {edSecond.Total} {drawer.Cash}");
    MatchesRestart("Edit invoice", store);
    var edRefused = false;
    try { EdReplace(edFirst); } catch (InvalidOperationException) { edRefused = true; }
    Check("Edit invoice: a replaced original is refused", edRefused && drawer.Cash == edCash0 + edSecond.Total);
    store.DeleteInvoice(edSecond);
}

var bill = store.HoldInvoice(Bill(), buyer.Name, "", drawer.Name, null, " Table No. 18 ");
Check("Hold note: kept after a restart", Load().HeldInvoices.Single(h => h.HoldKey == bill.HoldKey).HoldNote == "Table No. 18");
MatchesRestart("Hold invoice", store);
MustRollBack("Hold invoice", store, "InvoiceItems", () => store.HoldInvoice(Bill(), "", "", drawer.Name, null));
store.RemoveHeldInvoice(bill);
{
    // Number of days to hold invoice (E-144): older bills are not offered, but they stay stored.
    HeldInvoice HeldAgo(int days) { var h = new HeldInvoice(Bill(), "", "", drawer.Name, null, heldAt: DateTime.Now.AddDays(-days)); store.HeldInvoices.Add(h); return h; }
    var keepDays = store.Settings.Get("inv.hold_days");
    var (today, yesterday, older) = (HeldAgo(0), HeldAgo(1), HeldAgo(2));
    store.Settings.Set("inv.hold_days", "1");
    Check("Hold days: 1 offers today and yesterday", store.PickableHeldInvoices.Contains(today) && store.PickableHeldInvoices.Contains(yesterday)
        && !store.PickableHeldInvoices.Contains(older) && store.HeldInvoices.Contains(older));
    store.Settings.Set("inv.hold_days", "0");
    Check("Hold days: 0 offers all", store.PickableHeldInvoices.Count == store.HeldInvoices.Count);
    store.Settings.Set("inv.hold_days", keepDays);
    store.HeldInvoices.RemoveAll(h => h == today || h == yesterday || h == older);

    // Back date limit (tutorial D474, with its own dates) and unique mobile numbers (D692) (E-145).
    DateTime? First(string mode, string value, DateTime on)
    {
        var s = new AppSettings();
        s.Set("gen.max_back_date", "True"); s.Set("gen.back_mode", mode); s.Set("gen.back_days", value); s.Set("gen.back_day_of_month", value);
        return s.EarliestDocumentDate(on);
    }
    var march = new DateTime(2020, 3, 31);
    Check("Back date: days and day of the month", First("days", "5", march) == new DateTime(2020, 3, 26) && First("month", "14", march) == new DateTime(2020, 3, 14)
        && First("month", "14", new DateTime(2020, 4, 5)) == new DateTime(2020, 3, 14) && First("month", "31", new DateTime(2020, 4, 30)) == new DateTime(2020, 4, 30)
        && First("days", "", march) is null && new AppSettings().EarliestDocumentDate(march) is null);
    var keepLength = store.Settings.Get("gen.phone_length");
    store.Settings.Set("gen.phone_length", "9");
    Customer Phone(string code, string mobile) => new() { Code = code, Name = code, Mobile = mobile };
    var firstPhone = Phone("PROBEP1", "0719998877");
    store.SaveCustomer(firstPhone, isNew: true);
    var duplicate = "";
    try { store.SaveCustomer(Phone("PROBEP2", "+94 71 999 8877"), isNew: true); } catch (InvalidOperationException ex) { duplicate = ex.Message; }
    Check("Mobile number: same last digits refused", duplicate == "Mobile Number already exists with another customer. Customer might be inactive." && store.Customers.All(c => c.Code != "PROBEP2"));
    var secondPhone = Phone("PROBEP2", "+94 71 999 8878");
    store.SaveCustomer(secondPhone, isNew: true);
    var (doneLines, failedLines) = (new List<string>(), new List<string>());
    store.ShortenMobileNumbers(9, doneLines.Add, failedLines.Add);
    Check("Mobile number: update of all", secondPhone.Mobile == "719998878" && failedLines.Count == 0 && Load().Customers.Single(c => c.Code == "PROBEP2").Mobile == "719998878");
    store.DeleteCustomer(firstPhone);
    store.DeleteCustomer(secondPhone);
    store.Settings.Set("gen.phone_length", keepLength);
    var limited = new Customer { Code = "", Name = "", CreditLimit = 500, UseSystemDefaultCreditLimit = true };
    var ownOnly = store.CreditLimitOf(limited);
    store.Settings.Set("gen.credit_limit", "900");
    Check("Credit limit: system default only when set", ownOnly == 500 && store.CreditLimitOf(limited) == 900);
    store.Settings.Set("gen.credit_limit", "0");

    // Measuring denomination (tutorial D659: 1 piece of 1.2 and 2 of 1.3 are 3.8) (E-148).
    var pieces = new MeasuringDenomination(false, [new(1.2m, 1), new(1.3m, 2)]);
    var read = MeasuringDenomination.Parse(pieces.ToText());
    Check("Measuring denomination: total and text", pieces.Total == 3.8m && read.Total == 3.8m && !read.PiecesOnly && read.Rows.Count == 2
        && MeasuringDenomination.Parse(new MeasuringDenomination(true, [new(0, 3)]).ToText()) is { PiecesOnly: true, Total: 3 });
    var measuredLine = new InvoiceLine(store.Catalog.FindByCode("T00071")!, 3.8m) { Denominations = pieces.ToText() };
    var measuredHeld = store.HoldInvoice([measuredLine], "", "", drawer.Name, null);
    Check("Measuring denomination: kept with a held bill", Load().HeldInvoices.Single(h => h.HoldKey == measuredHeld.HoldKey).Lines[0] is { Quantity: 3.8m, Denominations: "1.2x1;1.3x2" });
    store.RemoveHeldInvoice(measuredHeld);

    // Manual discount (tutorial D005): the line's amount and reason are kept with the document (E-160).
    var notedLine = new InvoiceLine(store.Catalog.FindByCode("T00071")!, 2) { Discount = 3.5m, DiscountNote = "Torn packet" };
    var notedHeld = store.HoldInvoice([notedLine], "", "", drawer.Name, null);
    Check("Manual discount: reason kept with a held bill", Load().HeldInvoices.Single(h => h.HoldKey == notedHeld.HoldKey).Lines[0] is { Discount: 3.5m, DiscountNote: "Torn packet" }
        && SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.ReadOpenBill(store.Catalog, SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.WriteOpenBill(new OpenBill([notedLine], "", "", "", null, null, "", 0))).Lines[0].DiscountNote == "Torn packet"
        && SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.ReadOpenBill(store.Catalog, SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.WriteOpenBill(new OpenBill([notedLine], "", "", "", null, null, "", 0)).Replace("\"DiscountNote\":\"Torn packet\"", "\"Old\":0")).Lines[0].DiscountNote == "");
    store.RemoveHeldInvoice(notedHeld);

    // Edit Tax / Change Sales Tax (tutorials D406, D171): one line's tax, kept with the document (E-162).
    var taxedLine = new InvoiceLine(store.Catalog.FindByCode("T00071")!, 2);
    var beforeTaxPrice = taxedLine.BasePrice;
    taxedLine.SetTax(5m, "VAT 5%");
    Check("Line tax: the price before tax stays and the price moves", taxedLine.BasePrice == beforeTaxPrice && taxedLine.UnitPrice == Math.Round(beforeTaxPrice * 1.05m, 2) && taxedLine.TaxName == "VAT 5%");
    var taxedHeld = store.HoldInvoice([taxedLine], "", "", drawer.Name, null);
    var taxedBack = Load().HeldInvoices.Single(h => h.HoldKey == taxedHeld.HoldKey).Lines[0];
    var taxedOpen = SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.ReadOpenBill(store.Catalog,
        SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.WriteOpenBill(new OpenBill([taxedLine], "", "", "", null, null, "", 0))).Lines[0];
    Check("Line tax: name and rate kept with a held bill and the open bill",
        (taxedBack.TaxName, taxedBack.TaxRate, taxedBack.TaxAmount) == ("VAT 5%", 5m, taxedLine.TaxAmount) && (taxedOpen.TaxName, taxedOpen.TaxRate) == ("VAT 5%", 5m));
    store.RemoveHeldInvoice(taxedHeld);

    // Set-Up layout kept per login (tutorial D468, E-166).
    var layout = new SmartPOSv1.Models.SetUpLayout();
    layout.Hide(layout.Order[0]);
    var keptLayout = new SmartPOSv1.Models.SetUpLayout();
    keptLayout.Load(layout.ToText());
    var fromNothing = new SmartPOSv1.Models.SetUpLayout();
    fromNothing.Load("");
    Check("Set-Up layout: kept as text, factory layout when nothing is kept", keptLayout.Order.SequenceEqual(layout.Order) && keptLayout.Hidden.SequenceEqual(layout.Hidden)
        && fromNothing.Order.SequenceEqual(new SmartPOSv1.Models.SetUpLayout().Order));

    // Search with Stock Settings (tutorial D380, E-166).
    var looked = store.Catalog.FindByCode("T00071")!;
    store.Settings.Set("inv.search_with.name_x", "False");
    var byPartBarcode = store.Catalog.SearchWithStock(looked.Barcode[..^2], store.Settings).Any(p => p.Code == looked.Code);
    store.Settings.Set("inv.search_with.exact_match", "True");
    Check("Stock search: a part of a barcode, then only the whole one with Exact Match", byPartBarcode
        && !store.Catalog.SearchWithStock(looked.Barcode[..^2], store.Settings).Any(p => p.Code == looked.Code)
        && store.Catalog.SearchWithStock(looked.Barcode, store.Settings).Any(p => p.Code == looked.Code));
    Check("Stock search: a field that is not ticked is not looked in", !store.Catalog.SearchWithStock(looked.Name, store.Settings).Any(p => p.Code == looked.Code));
    store.Settings.Set("inv.search_with.name_x", "True");
    store.Settings.Set("inv.search_with.exact_match", "False");

    // Price lists (tutorials D127, D131): typed prices for all groups are offered on the bill; a group's list applies by itself (E-161).
    var priced = store.Catalog.FindByCode("T00071")!;
    var everyone = new SmartPOSv1.Models.SetUpRecord("price_lists");
    everyone["Name"] = "Probe retail"; everyone["IsFixedMarginPercentage"] = false; everyone["CustomerGroup"] = "";
    everyone["Items"] = new Dictionary<string, decimal> { [priced.Code] = 118m };
    everyone["Mrps"] = new Dictionary<string, decimal> { [priced.Code] = 150m };
    var forGroup = new SmartPOSv1.Models.SetUpRecord("price_lists");
    forGroup["Name"] = "Probe group"; forGroup["IsFixedMarginPercentage"] = false; forGroup["CustomerGroup"] = "ProbeGroup";
    forGroup["Items"] = new Dictionary<string, decimal> { [priced.Code] = 90m };
    store.Table("price_lists").Add(everyone); store.Table("price_lists").Add(forGroup);
    store.PersistTables("price_lists");
    var reloadedLists = Load();
    Check("Price list: typed prices for all groups are offered, with tax and MRP, after a reload",
        reloadedLists.ListPrices(reloadedLists.Catalog.FindByCode(priced.Code)!) is [{ Name: "Probe retail", SalesPrice: 118m, Mrp: 150m } one] && one.BasicPrice == Math.Round(118m / (1 + priced.TaxRate / 100m), 2));
    Check("Price list: a group's list is not offered but prices its group",
        reloadedLists.PriceListPrice("ProbeGroup", priced.Code) == 90m && reloadedLists.PriceListPrice("Retail", priced.Code) is null);
    store.Table("price_lists").Remove(everyone); store.Table("price_lists").Remove(forGroup);
    store.PersistTables("price_lists");

    // Specify Order To Scan From Barcode (tutorial D582) (E-146).
    var order = new AppSettings().ScanOrder;
    Check("Scan order: barcodes by default, not batch numbers", order.SequenceEqual(["Barcode", "CustomFieldBarcode", "AlternateBarcode"]));
    var batches = store.Catalog.ForSale().SelectMany(p => store.Catalog.BatchesOf(p).Select(b => (p.Code, b.BatchNo)))
        .Where(x => x.BatchNo.Length > 0 && store.Catalog.FindByBarcode(x.BatchNo) is null).GroupBy(x => x.BatchNo, StringComparer.OrdinalIgnoreCase).ToList();
    var own = batches.FirstOrDefault(g => g.Select(x => x.Code).Distinct().Count() == 1);
    Check("Scan order: a batch number of one item", own is not null && store.Catalog.Scan(own.Key, order).Product is null
        && store.Catalog.Scan(own.Key, ["BatchNumber", "Barcode"]) is { Product.Code: var code, Batch.BatchNo: var number } && code == own.First().Code && number.Equals(own.Key, StringComparison.OrdinalIgnoreCase));
    var shared = batches.FirstOrDefault(g => g.Select(x => x.Code).Distinct().Count() > 1);
    if (shared is not null) Check("Scan order: a shared batch number picks no item", store.Catalog.Scan(shared.Key, ["BatchNumber"]) is { Product: null, SharedBy: > 1 });

    // Accept Barcode / Search Code in Item Name.
    var byCode = store.Catalog.Search("T00071");
    Check("Item name search: barcode only when accepted", byCode.Any(p => p.Code == "T00071") && store.Catalog.Search("T00071", byBarcode: false, bySearchCode: false).Count == 0
        && store.Catalog.Search(byCode[0].Name, byBarcode: false, bySearchCode: false).Any(p => p.Code == byCode[0].Code));
}
MatchesRestart("Pick held invoice", store);
var noted = store.SaveInvoice(InvoiceNo(), Bill(), 0, "", drawer, "Cash", DateTime.Now, holdNote: bill.HoldNote);
var notedPaid = store.SavePaidInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, DateTime.Now, "", [], 0, false, "", true, holdNote: "Table 7");
var notedQuote = store.SaveEstimate(store.PeekEstimateNumber(store.Locations[0]), Bill(), 0, buyer.Name, drawer, DateTime.Now, holdNote: "Table 11");
store.CancelInvoice(noted);
MatchesRestart("Hold note on invoices and an estimate", store);
var notedSale = store.ConvertEstimate(notedQuote, drawer, DateTime.Now);
Check("Hold note: goes with the bill", noted.HoldNote == "Table No. 18" && notedPaid.HoldNote == "Table 7" && notedSale.HoldNote == "Table 11"
    && Load().Invoices.Single(i => i.Number == notedSale.Number).HoldNote == "Table 11");

SavedEstimate Quote() => store.SaveEstimate(store.PeekEstimateNumber(store.Locations[0]), Bill(), 0, buyer.Name, drawer, DateTime.Now);
MustRollBack("Save estimate", store, "InvoiceItems", () => Quote());
var quote = Quote();
MatchesRestart("Save estimate", store);
MustRollBack("Convert estimate", store, "StockTransactions", () => store.ConvertEstimate(quote, drawer, DateTime.Now));
store.ConvertEstimate(quote, drawer, DateTime.Now);
Check("Convert estimate: the estimate is gone", !store.Estimates.Contains(quote));
MatchesRestart("Convert estimate", store);

var clock = System.Diagnostics.Stopwatch.StartNew();
for (var n = 0; n < 20; n++) Express();
Console.WriteLine($"      a sale of 3 lines takes {clock.ElapsedMilliseconds / 20.0:0.#} ms");
MatchesRestart("20 sales", store);

// ================= Sales returns =================

second = store.FindRegister(second.Name)!;
var source = Express(buyer.Name);
SalesReturnRecord Return(string refund, decimal quantity, bool withInvoice = true)
{
    var line = source.Lines[0].Clone();
    line.Quantity = quantity;
    return store.SaveReturn(new SalesReturnRecord
    {
        Number = store.PeekReturnNumber(store.Locations[0]), Date = DateTime.Now, Invoice = withInvoice ? source : null,
        Items = [new ReturnedItem(line, withInvoice ? 0 : -1)], RefundMode = refund, CashRegister = drawer.Name,
        BusinessLocation = store.Locations[0].ShopName, Warehouse = store.DefaultWarehouseOf(store.Locations[0]).Name,
        Customer = buyer.Name, CustomerInfo = buyer,
    }, drawer);
}

foreach (var table in new[] { "SalesReturns", "SalesReturnItems", "StockTransactions", "InvoiceItems", "Customers", "CashRegisters" })
    MustRollBack("Sales return", store, table, () => Return("Return Cash", 1));
MustRollBack("Sales return on a gift card", store, "CashRegisters", () => Return("Issue GiftCard", 1));
var taxedReturnLine = new InvoiceLine(store.Catalog.FindByCode("T00071")!, 1);
taxedReturnLine.SetTax(5m, "VAT 5%");
var taxedReturn = store.SaveReturn(new SalesReturnRecord
{
    Number = store.PeekReturnNumber(store.Locations[0]), Date = DateTime.Now, Items = [new ReturnedItem(taxedReturnLine, -1)], RefundMode = "Return Cash",
    CashRegister = drawer.Name, BusinessLocation = store.Locations[0].ShopName, Warehouse = store.DefaultWarehouseOf(store.Locations[0]).Name,
}, drawer);
Check("Sales return: the changed tax is kept with the return", Load().Returns.Single(r => r.Number == taxedReturn.Number).Items[0].Line is { TaxName: "VAT 5%", TaxRate: 5m });
var (returnStock, returnCash) = (catalog.FindByCode("T00071")!.Stock, drawer.Cash);
var cashReturn = Return("Return Cash", 1);
Check("Sales return: stock up 1, cash down by the refund", catalog.FindByCode("T00071")!.Stock == returnStock + 1 && drawer.Cash == returnCash - cashReturn.CashPaidOut);
MatchesRestart("Sales return", store);
MustRollBack("Delete sales return", store, "CashRegisters", () => store.DeleteReturn(cashReturn));
foreach (var refund in new[] { "Issue StoreCredit", "Save Advance Amount", "Issue GiftCard" })
{
    var other1 = Return(refund, 1);
    MatchesRestart($"Sales return, {refund}", store);
    MustRollBack($"Delete sales return, {refund}", store, "StockTransactions", () => store.DeleteReturn(other1));
    store.DeleteReturn(other1);
    MatchesRestart($"Delete sales return, {refund}", store);
}
var nextReturn = store.NextReturnNumber;
store.DeleteReturn(cashReturn);
Check("Delete sales return: stock and cash as before", catalog.FindByCode("T00071")!.Stock == returnStock && drawer.Cash == returnCash);
MatchesRestart("Delete sales return", store);
Check("Delete the last sales return: its number is not given out again after a restart", Load().NextReturnNumber == nextReturn);

// ================= Customer receipts =================

SavedInvoice Owing() => store.SaveInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, "Credit", DateTime.Now);
var (dueOne, dueTwo) = (Owing(), Owing());
CustomerReceipt Receive()
{
    var now = DateTime.Now;
    store.ReceiveCustomerPayment(buyer, [(dueOne, dueOne.PendingAmount), (dueTwo, 50)],
    [
        new(now, 20, "Card") { ApprovalNumber = "RECEIPT" }, new(now, 10, "Cheque") { ChequeNumber = "2", BankName = "Probe" },
        new(now, 5, "Store Credit"), new(now, 5, "Advance Amount"), new(now, 10, "Gift Card") { GiftCardNumber = giftCard },
        new(now, dueOne.PendingAmount + 50 - 50 + 7, "Cash"),
    ], drawer, now, 7, false);
    return store.Receipts[^1];
}

foreach (var table in new[] { "ReceivedPayments", "ReceivedPaymentTenders", "ReceivedPaymentAllocations", "InvoicePayments", "SetUpTableRows", "CashRegisters", "CreditCardSlips", "Customers" })
    MustRollBack("Receive payment", store, table, () => Receive());
var receiptGift = store.FindGiftCard(giftCard)!.Number("GiftCardBalance");
var receiptCash = drawer.Cash;
var receipt = Receive();
Check("Receive payment: first invoice paid, 50 on the second", dueOne.PendingAmount == 0 && dueTwo.PaidAmount == 50);
MatchesRestart("Receive payment", store);
MustRollBack("Cancel receive payment", store, "Customers", () => store.CancelReceipt(receipt));
MustRollBack("Cancel receive payment", store, "ReceivedPayments", () => store.CancelReceipt(receipt));
store.CancelReceipt(receipt);
Check("Cancel receive payment: invoices pending, cash and gift card as before",
    dueOne.PaidAmount == 0 && dueTwo.PaidAmount == 0 && drawer.Cash == receiptCash && store.FindGiftCard(giftCard)!.Number("GiftCardBalance") == receiptGift);
MatchesRestart("Cancel receive payment", store);
var receiptAgain = Receive();
MustRollBack("Delete receive payment", store, "CashRegisters", () => store.DeleteReceipt(receiptAgain));
var nextReceipt = store.NextReceiptNumber;
store.DeleteReceipt(receiptAgain);
MatchesRestart("Delete receive payment", store);
Check("Delete the last receive payment: its number is not given out again after a restart", Load().NextReceiptNumber == nextReceipt);

// ================= Cash transfers =================

drawer.CardSlips.Add(new CardSlip("TRANSFER", DateTime.Now, 33));
store.PersistRegisterState(drawer);
CardSlip Slip() => drawer.CardSlips.First(x => x.ApprovalNumber == "TRANSFER");
foreach (var table in new[] { "CashTransfers", "CashTransferSlips", "CashRegisters", "CreditCardSlips" })
    MustRollBack("Cash transfer", store, table, () => store.SaveCashTransfer(drawer, second, 12, [Slip()]));
var (fromCash, toCash) = (drawer.Cash, second.Cash);
store.SaveCashTransfer(drawer, second, 12, [Slip()]);
Check("Cash transfer: 12 and the slip moved", drawer.Cash == fromCash - 12 && second.Cash == toCash + 12 && second.CardSlips.Any(x => x.ApprovalNumber == "TRANSFER"));
MatchesRestart("Cash transfer", store);
foreach (var table in new[] { "CashTransfers", "CashRegisters" })
    MustRollBack("Start cash register", store, table, () => store.StartCashRegister(second, drawer, 1));
(fromCash, toCash) = (second.Cash, drawer.Cash);
var started = store.StartCashRegister(second, drawer, 1);
Check("Start cash register: 1 moved from the master to the started register", second.Cash == fromCash - 1 && drawer.Cash == toCash + 1);
Check("Start cash register: the transfer is marked, an ordinary one is not",
    store.CashTransfers.Single(t => t.Number == started).StartEndRegister == "Started CashRegister" && store.CashTransfers.Count(t => t.StartEndRegister.Length > 0) == 1);
Check("Cash transfers inside one shop post no account entries, as in the original", store.CashTransfers.All(t => store.FaPostings().All(e => e.DocumentNumber != t.Number)));
MatchesRestart("Start cash register", store);
var withSlip = store.CashTransfers.Single(t => t.Amount == 12);
foreach (var table in new[] { "CashRegisters", "CreditCardSlips" })
    MustRollBack("Delete cash transfer", store, table, () => store.DeleteCashTransfer(withSlip));
(fromCash, toCash) = (drawer.Cash, second.Cash);
store.DeleteCashTransfer(withSlip);
Check("Delete cash transfer: 12 and the slip are back, the row is gone", drawer.Cash == fromCash + 12 && second.Cash == toCash - 12
    && drawer.CardSlips.Any(x => x.ApprovalNumber == "TRANSFER") && !second.CardSlips.Any(x => x.ApprovalNumber == "TRANSFER") && !store.CashTransfers.Contains(withSlip));
MatchesRestart("Delete cash transfer", store);
// To a bank account (tutorial D636): the money leaves the register and the accounts move it to the bank.
var bankNumber = store.Table("bank_accounts").First().Text("BankAccountNumber");
drawer.CardSlips.Add(new CardSlip("TOBANK", DateTime.Today.AddDays(-3), 21));
store.PersistRegisterState(drawer);
CardSlip BankSlip() => drawer.CardSlips.First(x => x.ApprovalNumber == "TOBANK");
foreach (var table in new[] { "CashTransfers", "CashTransferSlips", "CashRegisters", "CreditCardSlips", "AccountEntries" })
    MustRollBack("Cash transfer to a bank", store, table, () => store.SaveCashTransferToBank(drawer, bankNumber, 1, [BankSlip()]));
var (bankFrom, otherCash) = (drawer.Cash, second.Cash);
var toBank = store.SaveCashTransferToBank(drawer, bankNumber, 1, [BankSlip()]);
var posted = store.FaPostings().Where(e => e.DocumentNumber == toBank).ToList();
Check("Cash transfer to a bank: the register is 1 short and the slip is gone, no other register gains",
    drawer.Cash == bankFrom - 1 && second.Cash == otherCash && drawer.CardSlips.All(x => x.ApprovalNumber != "TOBANK"));
Check("Cash transfer to a bank: cash and card are debited to the bank, 22 on each side", posted.Count == 4 && posted.Sum(e => e.DebitAmount) == 22 && posted.Sum(e => e.CreditAmount) == 22
    && posted.Where(e => e.DebitAmount > 0).All(e => e.AccountName.Contains(bankNumber)));
MatchesRestart("Cash transfer to a bank", store);
store.DeleteCashTransfer(store.CashTransfers.Single(t => t.Number == toBank));
Check("Delete bank transfer: cash and the slip with its date are back, the entries are gone", drawer.Cash == bankFrom
    && BankSlip().Date.Date == DateTime.Today.AddDays(-3) && store.FaPostings().All(e => e.DocumentNumber != toBank));
MatchesRestart("Delete bank transfer", store);
var lastTransfer = store.SaveCashTransfer(drawer, second, 1, []);
store.DeleteCashTransfer(store.CashTransfers.Single(t => t.Number == lastTransfer));
Check("Delete cash transfer: the number of the last one is given out again, as in the original", store.PeekTransferNumber(drawer.Location) == lastTransfer);
var refused = false;
try { store.DeleteCashTransfer(store.CashTransfers.Single(t => t.Number == started)); } catch (InvalidOperationException) { refused = true; }
Check("Delete cash transfer: a started register's transfer is refused and stays", refused && store.CashTransfers.Any(t => t.Number == started));

// ================= Stock documents =================

var shop = store.Locations[0];
var main = store.DefaultWarehouseOf(shop).Name;
Check("The shop has a stock correction warehouse", store.CorrectionWarehouseOf(shop).Name == shop.ShopName + "-Stock Correction");
if (!store.Warehouses.Any(w => !w.IsDefault && !w.IsUsedForStockCorrection))
    store.SaveWarehouse(new Warehouse { Name = "Probe Warehouse", Location = shop }, null, "");
var spare = store.Warehouses.First(w => !w.IsDefault && !w.IsUsedForStockCorrection).Name;
var correction = store.Warehouses.First(w => w.IsUsedForStockCorrection).Name;
StockDocument Draft(StockDocumentType type, StockDocumentStatus status, decimal quantity, string? number = null) => new()
{
    Number = number ?? (type == StockDocumentType.StockTransfer ? store.PeekStockTransferNumber(shop) : store.PeekStockCorrectionNumber(shop)),
    Type = type, Date = DateTime.Now, BusinessLocation = shop.ShopName, FromWarehouse = main,
    ToWarehouse = type == StockDocumentType.StockTransfer ? spare : correction, Status = status,
    Lines = [new StockDocumentLine(catalog.FindByCode("T00071")!, quantity, 0), new StockDocumentLine(catalog.FindByCode("T00076")!, quantity, 0)],
};
StockDocument Transfer(StockDocumentStatus status, string? number = null) => store.SaveStockTransfer(Draft(StockDocumentType.StockTransfer, status, 2, number));

foreach (var table in new[] { "StockDocuments", "StockDocumentItems", "StockTransactions" })
    MustRollBack("Stock transfer", store, table, () => Transfer(StockDocumentStatus.Saved));
var spareStock = catalog.StockIn("T00071", spare);
Transfer(StockDocumentStatus.Saved);
Check("Stock transfer: 2 more in the other warehouse", catalog.StockIn("T00071", spare) == spareStock + 2);
MatchesRestart("Stock transfer", store);
var heldTransfer = Transfer(StockDocumentStatus.Held);
MatchesRestart("Hold stock transfer", store);
MustRollBack("Save the held stock transfer", store, "StockTransactions", () => Transfer(StockDocumentStatus.Saved, heldTransfer.Number));
Transfer(StockDocumentStatus.Saved, heldTransfer.Number);
MatchesRestart("Save the held stock transfer", store);
heldTransfer = Transfer(StockDocumentStatus.Held);
MustRollBack("Container transfer", store, "StockDocuments", () => store.SetStockDocumentDriver(heldTransfer, true, "Driver"));
store.SetStockDocumentDriver(heldTransfer, true, "Driver");
MatchesRestart("Container transfer", store);
var nextTransfer = store.NextStockTransferNumber;
store.DeleteStockDocument(heldTransfer);
MatchesRestart("Delete held stock transfer", store);
Check("Delete the last stock transfer: its number is not given out again after a restart", Load().NextStockTransferNumber == nextTransfer);

foreach (var table in new[] { "StockDocuments", "StockTransactions", "Items" })
    MustRollBack("Stock correction", store, table, () => store.SaveStockCorrection(Draft(StockDocumentType.StockCorrection, StockDocumentStatus.Saved, 7)));
store.SaveStockCorrection(Draft(StockDocumentType.StockCorrection, StockDocumentStatus.Saved, 7));
Check("Stock correction: 7 counted, 7 in stock", catalog.StockIn("T00071", main) == 7);
MatchesRestart("Stock correction", store);

// ================= Accounts =================

string Entries(string document, StoreData? s = null) => string.Join("\n", (s ?? store).FaPostings().Where(e => e.DocumentNumber == document)
    .Select(e => $"{e.TransactionType} | {e.AccountName} | {(e.CreditAmount > 0 ? "Cr" : "Dr")} {e.CreditAmount + e.DebitAmount:0.00}").Order());
books = Books(store);
MustRollBack("Express Pay", store, "AccountEntries", () => Express());
MustRollBack("Pay Now", store, "AccountEntries", () => PayNow());
MustRollBack("Save cash GRN", store, "AccountEntries", () => store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 3)), catalog, drawer));
MustRollBack("Sales return", store, "AccountEntries", () => Return("Return Cash", 1));
var otherShop = store.Locations[1].Registers[0];
MustRollBack("Cash transfer to another shop", store, "AccountEntries", () => store.SaveCashTransfer(drawer, otherShop, 5, []));
var toShop = store.SaveCashTransfer(drawer, otherShop, 5, []);
Console.WriteLine($"--- cash transfer to another shop {toShop}\n{Entries(toShop)}");
Check("Cash transfer to another shop: one credit and one debit of Petty Cash", store.FaPostings().Count(e => e.DocumentNumber == toShop) == 2);
MatchesRestart("Cash transfer to another shop", store);
store.DeleteCashTransfer(store.CashTransfers.Single(t => t.Number == toShop));
Check("Delete cash transfer to another shop: its account entries are gone", store.FaPostings().All(e => e.DocumentNumber != toShop));
MatchesRestart("Delete cash transfer to another shop", store);
var unpaid = Owing();
MustRollBack("Receive payment", store, "AccountEntries", () => store.ReceiveCustomerPayment(buyer, [(unpaid, 5)], [new InvoicePayment(DateTime.Now, 5, "Cash")], drawer, DateTime.Now, 0, false));

var cash = Express();
Console.WriteLine($"--- cash sale {cash.Number}\n{Entries(cash.Number)}");
Console.WriteLine($"--- credit sale {unpaid.Number}\n{Entries(unpaid.Number)}");
var every = PayNow();
Console.WriteLine($"--- sale with every tender {every.Number}\n{Entries(every.Number)}");
var bought = store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 3), ("T00080", 2)), catalog, drawer);
var boughtBy = store.SupplierPayments.Last();
Console.WriteLine($"--- cash GRN {bought.Number}\n{Entries(bought.Number)}\n--- its payment {boughtBy.Number}\n{Entries(boughtBy.Number)}");
var back = Return("Return Cash", 1);
Console.WriteLine($"--- cash return {back.Number}\n{Entries(back.Number)}");
MatchesRestart("Accounts of each document", store);

// Withdrawn invoices: credit and advance go back to the customer, and money that stayed or left keeps its lines.
var (creditHeld, advanceHeld) = (buyer.StoreCredit, buyer.AdvanceAmount);
store.CancelInvoice(every);
Check("Cancel a sale paid with 15 store credit and 25 advance: both are back", buyer.StoreCredit == creditHeld + 15 && buyer.AdvanceAmount == advanceHeld + 25);
MatchesRestart("Cancel a sale with every tender", store);
var kept = store.SavePaidInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, DateTime.Now, "",
    [new InvoicePayment(DateTime.Now, BillTotal() + 40, "Cash")], 40, true, "", true);
Console.WriteLine($"--- cash sale, 40 change kept as advance {kept.Number}\n{Entries(kept.Number)}");
MatchesRestart("Sale with the change kept as advance", store);
store.CancelInvoice(kept);
MatchesRestart("Cancel the sale with the change kept as advance", store);
var receiptPaid = Owing();
var receiptOf = store.ReceiveCustomerPayment(buyer, [(receiptPaid, 50)], [new InvoicePayment(DateTime.Now, 50, "Cash")], drawer, DateTime.Now, 0, false);
Console.WriteLine($"--- receipt {receiptOf}\n{Entries(receiptOf)}");
store.CancelInvoice(receiptPaid);
Console.WriteLine($"--- its invoice canceled {receiptPaid.Number}\n{Entries(receiptPaid.Number)}");
MatchesRestart("Cancel an invoice that a receipt paid", store);
MustRollBack("Delete invoice", store, "Customers", () => store.DeleteInvoice(PaidByCredit()));
SavedInvoice PaidByCredit() => store.Invoices.Last(i => !i.IsCanceled && !i.HasReturns && i.Payments.Any(p => p.Mode == "Store Credit") && i.CustomerInfo == buyer);

// Pay Now's Freight, Packing and Additional Tax: on the bill and in the books, but not given back by a return.
var charges = new SalesCharges(100, 50, "Probe@10", 20);
SavedInvoice Charged(SalesCharges c)
{
    var total = Bill().Sum(l => l.LineTotal) + c.Total;
    return store.SavePaidInvoice(InvoiceNo(), Bill(), 0, "", drawer, DateTime.Now, "",
        [new InvoicePayment(DateTime.Now, total + store.RoundOffFor(total), "Cash")], 0, false, "", true, charges: c);
}
decimal SalesCredit(SavedInvoice i) => store.FaPostings().Where(e => e.DocumentNumber == i.Number && e.AccountName.StartsWith("Sales")).Sum(e => e.CreditAmount);
var (uncharged, charged) = (Charged(SalesCharges.None), Charged(charges));
var goods = Bill().Sum(l => l.LineTotal);
Check("Charges: added to the total before round off", charged.Total == goods + 170 + store.RoundOffFor(goods + 170) && charged.PendingAmount == 0, $"{charged.Total}");
Check("Charges: credited to the sales account", SalesCredit(charged) - SalesCredit(uncharged) == 170, Entries(charged.Number));
Check("Charges: a return does not give them back", charged.NetUnitPrice(0) == Math.Round(charged.Lines[0].LineTotal * (charged.Total - 170) / goods / charged.Lines[0].Quantity, 2), $"{charged.NetUnitPrice(0)}");
var reread = Load().Invoices.Single(i => i.Number == charged.Number);
Check("Charges: kept after a restart", reread.Charges == charges && reread.Total == charged.Total && reread.NetUnitPrice(0) == charged.NetUnitPrice(0));
MatchesRestart("Sale with charges", store);
MustRollBack("Sale with charges", store, "AccountEntries", () => Charged(charges));
// S2: s2Card and food s2Coupon commission, with the figures measured on the original (QUESTIONS_FOR_ORIGINAL Q24).
{
    PaymentDetailViewModel S2Pay(bool collect, Action<PaymentDetailViewModel> fill)
    {
        var pay = new PaymentDetailViewModel { Payable = 149, CollectCommission = collect };
        fill(pay);
        return pay;
    }
    var s2Off = S2Pay(false, v => { v.CardAmountText = "149"; v.CardCommissionText = "2"; });
    Check("Commission off: the card amount counts in full, 2.98 is the expense",
        s2Off.PendingAmount == 0 && s2Off.CardCommission == 2.98m && s2Off.BuildTenders(DateTime.Now).Single() is { Amount: 149, CommissionAmount: 2.98m, CommissionCollected: false, Gross: 149 });
    var shortPay = S2Pay(true, v => { v.FoodCouponText = "149"; v.FoodCouponCommissionText = "5"; });
    Check("Commission on: a 149.00 coupon at 5% counts 141.55 and leaves 7.45 pending", shortPay.FoodCouponNet == 141.55m && shortPay.PendingAmount == 7.45m);
    var s2Full = S2Pay(true, v => { v.FoodCouponText = "156.84"; v.FoodCouponCommissionText = "5"; });
    Check("Commission on: 156.84 counts 149.00 with 7.84 commission",
        s2Full.PendingAmount == 0 && s2Full.BuildTenders(DateTime.Now).Single() is { Amount: 149, CommissionAmount: 7.84m, Gross: 156.84m });
    Check("Commission: a percent of 100 or more is refused", S2Pay(false, v => { v.CardAmountText = "149"; v.CardCommissionText = "100"; }).Validate() is not null);

    var s2Due = Bill().Sum(l => l.LineTotal);
    s2Due += store.RoundOffFor(s2Due);
    SavedInvoice Sold(InvoicePayment t) => store.SavePaidInvoice(InvoiceNo(), Bill(), 0, "", drawer, DateTime.Now, "", [t], 0, false, "", true);
    decimal Net(SavedInvoice i, string account) => store.FaPostings().Where(e => e.DocumentNumber == i.Number && e.AccountName.StartsWith(account)).Sum(e => e.DebitAmount - e.CreditAmount);
    var (slips, coupons) = (drawer.CardAmount, drawer.FoodCouponAmount);
    var s2Card = Sold(new InvoicePayment(DateTime.Now, s2Due, "Card") { ApprovalNumber = "S2-CARD", CommissionAmount = 3 });
    Check("Commission off: card account keeps the sale less the commission, expense booked, nothing collected",
        Net(s2Card, "Credit Card A/c") == s2Due - 3 && Net(s2Card, "CcCommissionExpense") == 3 && Net(s2Card, "CcCommissionCollection") == 0, Entries(s2Card.Number));
    var s2Coupon = Sold(new InvoicePayment(DateTime.Now, s2Due, "Food Coupon") { CommissionAmount = 7.84m, CommissionCollected = true });
    Check("Commission on: coupon account keeps the sale, expense and collection both booked",
        Net(s2Coupon, "Food Coupon A/c") == s2Due && Net(s2Coupon, "FcCommissionExpense") == 7.84m && Net(s2Coupon, "FcCommissionCollection") == -7.84m, Entries(s2Coupon.Number));
    Check("Commission: the register gets what the customer handed over", drawer.CardAmount == slips + s2Due && drawer.FoodCouponAmount == coupons + s2Due + 7.84m);
    Check("Commission: kept after a restart", Load().Invoices.Single(i => i.Number == s2Coupon.Number).Payments.Single() is { CommissionAmount: 7.84m, CommissionCollected: true });
    MatchesRestart("Sale with commission", store);
    store.CancelInvoice(s2Coupon);
    Check("Commission: a cancel takes the gross back out of the register and posts no commission",
        drawer.FoodCouponAmount == coupons && Net(s2Coupon, "FcCommissionExpense") == 0, Entries(s2Coupon.Number));
    MatchesRestart("Cancel with commission", store);
    store.CancelInvoice(s2Card); // gives the stock back to the checks that follow
}

// S2: finance agency (live original, Q24: cash 49 + agency 100 on a bill of 149).
{
    store.AddRow(StoreData.HiddenTables.FinanceAgencies, ("Name", "Probe Agency"), ("CreditLimit", 1000000m), ("IsConsiderCreditLimit", true));
    store.PersistTables(StoreData.HiddenTables.FinanceAgencies);
    var faBuyer = store.Customers.First(c => c.Code == "C00002");
    var faView = new PaymentDetailViewModel { Payable = 149, Customer = faBuyer, FinanceAllowed = true, AgencyCheck = store.FinanceAgencyProblem };
    faView.UseFinanceAgency = true;
    faView.AgencyName = "Probe Agency";
    faView.AgencyAmountText = "100";
    faView.CashText = "49";
    Check("Agency: the bill is covered, total received 149, customer pending greyed",
        faView.PendingAmount == 0 && faView.TotalReceived == 149 && !faView.CustomerPendingAllowed && faView.Validate() is null, faView.Validate() ?? "");
    Check("Agency: an unknown agency and too much for the limit are refused",
        store.FinanceAgencyProblem("Nobody", 1) is not null && store.FinanceAgencyProblem("Probe Agency", 1000001) is not null);
    faView.Customer = null;
    Check("Agency: a customer is required", faView.Validate() == "Please select a 'Customer'.");

    var faDue = Bill().Sum(l => l.LineTotal);
    faDue += store.RoundOffFor(faDue);
    var (faOwed, faCash) = (store.PendingInvoicesOf(faBuyer).Sum(i => i.PendingAmount), drawer.Cash);
    var faSale = store.SavePaidInvoice(InvoiceNo(), Bill(), 0, faBuyer.Name, drawer, DateTime.Now, "",
        [new InvoicePayment(DateTime.Now, 49, "Cash"), new InvoicePayment(DateTime.Now, faDue - 49, StoreData.FinanceAgencyMode) { FinanceAgency = "Probe Agency" }],
        0, false, "", true);
    decimal FaNet(string account) => store.FaPostings().Where(e => e.DocumentNumber == faSale.Number && e.AccountName.StartsWith(account)).Sum(e => e.DebitAmount - e.CreditAmount);
    Check("Agency: its account owes its share, petty cash the cash, the customer nothing",
        FaNet("Probe Agency A/c") == faDue - 49 && FaNet("Petty Cash A/c") == 49 && FaNet(faBuyer.LedgerAccount) == 0
        && faSale.PendingAmount == 0 && store.PendingInvoicesOf(faBuyer).Sum(i => i.PendingAmount) == faOwed && drawer.Cash == faCash + 49, Entries(faSale.Number));
    Check("Agency: what it owes counts against its limit", store.FinanceAgencyProblem("Probe Agency", 1000000 - (faDue - 49) + 1) is not null);
    Check("Agency: kept after a restart", Load().Invoices.Single(i => i.Number == faSale.Number).Payments.Any(p => p.Mode == StoreData.FinanceAgencyMode && p.FinanceAgency == "Probe Agency"));
    MatchesRestart("Sale through an agency", store);
    store.CancelInvoice(faSale);
    Check("Agency: a cancel takes its debt off again", store.FaPostings().Where(e => e.AccountName == "Probe Agency A/c").Sum(e => e.DebitAmount - e.CreditAmount) == 0);
    MatchesRestart("Cancel through an agency", store);
}

// S2: several cards, a card terminal's account, several food coupons (tutorials D479, D481, D483).
{
    store.AddRow("card_terminals", ("Name", "Probe Terminal"), ("IsActive", true), ("AccountName", "Probe Terminal Bank A/c"));
    store.PersistTables("card_terminals");
    var mc = new PaymentDetailViewModel { Payable = 316, MultipleCards = true, MultipleCoupons = true, CollectCommission = true };
    mc.Cards.Add(new CardEntry(150, 2.25m, "A", "SBI", "336", "Probe Terminal"));
    mc.Cards.Add(new CardEntry(166, 2.49m, "B", "Axis", "258", ""));
    Check("Several cards: amounts and commissions add up, only the net counts", mc.CardGross == 316 && mc.CardCommission == 4.74m && mc.CardNet == 311.26m && mc.PendingAmount == 4.74m);
    mc.CollectCommission = false;
    mc.Cards.RemoveAt(0);
    mc.Cards.Add(new CardEntry(150, 2.25m, "A", "SBI", "336", "Probe Terminal"));
    var mcTenders = mc.BuildTenders(DateTime.Now);
    Check("Several cards: one payment each, with its own terminal and commission",
        mc.PendingAmount == 0 && mcTenders.Count == 2 && mcTenders.Any(t => t is { Amount: 150, CommissionAmount: 2.25m, Terminal: "Probe Terminal", ApprovalNumber: "336" }));
    var cp = new PaymentDetailViewModel { Payable = 100, MultipleCoupons = true };
    cp.Coupons.Add(new CouponEntry("HDcoupon", 60, 3));
    cp.Coupons.Add(new CouponEntry("Sodexo", 40, 0));
    Check("Several food coupons: one payment each by name",
        cp.PendingAmount == 0 && cp.BuildTenders(DateTime.Now).Select(t => (t.CouponName, t.Amount)).SequenceEqual([("HDcoupon", 60m), ("Sodexo", 40m)]));

    var mcDue = Bill().Sum(l => l.LineTotal);
    mcDue += store.RoundOffFor(mcDue);
    var mcBefore = drawer.CardAmount;
    var mcSale = store.SavePaidInvoice(InvoiceNo(), Bill(), 0, "", drawer, DateTime.Now, "",
        [new InvoicePayment(DateTime.Now, 10, "Card") { ApprovalNumber = "S2-T", Terminal = "Probe Terminal" },
         new InvoicePayment(DateTime.Now, mcDue - 10, "Card") { ApprovalNumber = "S2-N" }], 0, false, "", true);
    decimal McNet(string account) => store.FaPostings().Where(e => e.DocumentNumber == mcSale.Number && e.AccountName.StartsWith(account)).Sum(e => e.DebitAmount - e.CreditAmount);
    Check("Card terminal: its card goes to the terminal's account, the other to the card account",
        McNet("Probe Terminal Bank A/c") == 10 && McNet("Credit Card A/c") == mcDue - 10 && drawer.CardAmount == mcBefore + mcDue, Entries(mcSale.Number));
    Check("Card terminal: kept after a restart", Load().Invoices.Single(i => i.Number == mcSale.Number).Payments.Count(p => p.Terminal == "Probe Terminal") == 1);
    MatchesRestart("Sale with two cards", store);
    store.CancelInvoice(mcSale);
    Check("Several cards: a cancel takes both slips out", drawer.CardAmount == mcBefore);
    MatchesRestart("Cancel with two cards", store);
}

// S3b: Open Cash Register, a cash payment out of the drawer (live original, Q22).
{
    store.AddRow("financial_accounts", ("AccountName", "Probe Expense"), ("AccountGroup", "Indirect Expenses"), ("AccountType", "Profit And Loss"), ("AllowFromBilling", true));
    store.PersistTables("financial_accounts");
    Check("Cash payment: only accounts ticked for the billing screen are offered",
        store.BillingPayoutAccounts().Contains("Probe Expense") && store.BillingPayoutAccounts().All(a => a == "Probe Expense"));
    string PayRefused(Action act) { try { act(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    var s3bCash = drawer.Cash;
    Check("Cash payment: more than the drawer holds, a zero amount and an unknown account are refused",
        PayRefused(() => store.SaveCashPayment(drawer, "Probe Expense", drawer.Cash + 1, "", DateTime.Now)).Length > 0
        && PayRefused(() => store.SaveCashPayment(drawer, "Probe Expense", 0, "", DateTime.Now)).Length > 0
        && PayRefused(() => store.SaveCashPayment(drawer, "No Such Account", 5, "", DateTime.Now)).Length > 0 && drawer.Cash == s3bCash);
    var cp = store.SaveCashPayment(drawer, "Probe Expense", 250, "Internet bill", DateTime.Now);
    decimal Paid(StoreData s, string account) => s.FaPostings().Where(e => e.DocumentNumber == cp && e.AccountName.StartsWith(account)).Sum(e => e.DebitAmount - e.CreditAmount);
    Check("Cash payment: CP number, drawer down 250, expense debited, petty cash credited, listed for the register",
        cp.Contains("-CP") && drawer.Cash == s3bCash - 250 && Paid(store, "Probe Expense") == 250 && Paid(store, "Petty Cash A/c") == -250
        && store.RegisterTransactions(drawer).Any(t => t.DocumentNumber == cp && t.Debit == 250 && t.Type == "Cash Payment"), cp);
    var s3bLoaded = Load();
    Check("Cash payment: kept after a restart", Paid(s3bLoaded, "Probe Expense") == 250 && s3bLoaded.FindRegister(drawer.Name)!.Cash == drawer.Cash
        && s3bLoaded.PeekCashPaymentNumber(drawer.Location) == store.PeekCashPaymentNumber(drawer.Location));
    MatchesRestart("Cash payment", store);
    MustRollBack("Cash payment", store, "SetUpTableRows", () => store.SaveCashPayment(store.FindRegister(drawer.Name)!, "Probe Expense", 5, "", DateTime.Now));
    store.DeleteCashPayment(cp);
    Check("Cash payment: delete puts the cash back and removes the entries", store.FindRegister(drawer.Name)!.Cash == s3bCash && !store.FaPostings().Any(e => e.DocumentNumber == cp));
    MatchesRestart("Cash payment deleted", store);
}

var bills = store.Invoices.Count;
var chargeError = "";
try { Charged(new SalesCharges(-1, 0, "", 0)); }
catch (InvalidOperationException ex) { chargeError = ex.Message; }
Check("Charges: below zero is refused and nothing is saved", chargeError.Length > 0 && store.Invoices.Count == bills && Load().Invoices.Count == bills);
// The three printed bills show the charges, and only on a bill that has them.
string Printed(string layout, SavedInvoice i)
{
    var words = new System.Text.StringBuilder();
    var thread = new Thread(() =>
    {
        void Walk(object node)
        {
            if (node is System.Windows.Controls.TextBlock t) words.AppendLine(t.Text);
            if (node is System.Windows.DependencyObject d)
                foreach (var child in System.Windows.LogicalTreeHelper.GetChildren(d)) Walk(child);
        }
        foreach (var page in SmartPOSv1.Services.ReportRenderer.Render(SmartPOSv1.Services.LayoutDocument.Parse(layout),
                     SmartPOSv1.Services.ReportQueries.InvoiceRecords(store, i), "Probe")) Walk(page);
    });
    thread.SetApartmentState(ApartmentState.STA);
    thread.Start();
    thread.Join();
    return words.ToString();
}
foreach (var (layoutName, layout) in new[] { ("3 inch", SmartPOSv1.Services.ReportLayouts.Grocery3Inch), ("Loyalty 3 inch", SmartPOSv1.Services.ReportLayouts.LoyaltyMrp3Inch), ("A4", SmartPOSv1.Services.ReportLayouts.A4Invoice), ("Text", SmartPOSv1.Services.ReportLayouts.TextInvoice) })
{
    var (with, without) = (Printed(layout, charged), Printed(layout, uncharged));
    if (layoutName != "Text")
        Check($"Charges: {layoutName} bill prints them", with.Contains("Charges :") && with.Contains("170.00") && !without.Contains("Charges :"), with);
}
// The executive's commission: on the total with the charges, or without them (D442).
var seller = store.Employees.First();
var percentBefore = seller.SalesCommissionPercent;
seller.SalesCommissionPercent = 2;
SavedInvoice SoldBy(bool withCharges)
{
    store.ChangeSettings([new("inv.exec_commission_with_charges", withCharges.ToString())]);
    var total = Bill().Sum(l => l.LineTotal) + 170;
    return store.SavePaidInvoice(InvoiceNo(), Bill(), 0, "", drawer, DateTime.Now, seller.Name,
        [new InvoicePayment(DateTime.Now, total + store.RoundOffFor(total), "Cash")], 0, false, "", true, charges: charges);
}
var (onAll, onGoods) = (SoldBy(true), SoldBy(false));
Check("Commission: 2% of the total with the charges", onAll.SalesCommission == Math.Round(onAll.Total * 0.02m, 2, MidpointRounding.AwayFromZero), $"{onAll.Total} {onAll.SalesCommission}");
Check("Commission: without the charges when the setting is off", onGoods.SalesCommission == Math.Round((onGoods.Total - 170) * 0.02m, 2, MidpointRounding.AwayFromZero), $"{onGoods.Total} {onGoods.SalesCommission}");
Check("Commission: nothing without an executive", charged.SalesCommission == 0 && uncharged.SalesCommission == 0);
Check("Commission: kept after a restart", Load().Invoices.Single(i => i.Number == onAll.Number).SalesCommission == onAll.SalesCommission);
MatchesRestart("Sales with commission", store);
store.ChangeSettings([new("inv.exec_commission_with_charges", "True")]);
seller.SalesCommissionPercent = percentBefore;
store.DeleteInvoice(onAll);
store.DeleteInvoice(onGoods);

// Express Pay rounds off like Pay Now.
store.ChangeSettings([new("inv.round_off", "10")]);
var roundedSale = Express();
var unrounded = roundedSale.Lines.Sum(l => l.LineTotal);
Check("Round off: Express Pay saves and takes the rounded total",
    roundedSale.Total % 10 == 0 && roundedSale.Total == unrounded + roundedSale.RoundOff && roundedSale.PendingAmount == 0, $"{unrounded} {roundedSale.Total}");
MatchesRestart("Express Pay with round off", store);
store.DeleteInvoice(roundedSale);
store.ChangeSettings([new("inv.round_off", "0.01")]);

// Puts the stock back for the later checks.
store.DeleteInvoice(charged);
store.DeleteInvoice(uncharged);
MatchesRestart("Delete a sale with charges", store);

// Clearing a cheque pays the customer's account from the bank.
var cheque = store.SavePaidInvoice(InvoiceNo(), Bill(), 0, buyer.Name, drawer, DateTime.Now, "",
    [new InvoicePayment(DateTime.Now, BillTotal(), "Cheque") { ChequeNumber = "PROBE-1", BankName = "Probe Bank" }], 0, false, "", true);
Console.WriteLine($"--- cheque sale {cheque.Number}\n{Entries(cheque.Number)}");
var paper = store.SyncCheques().Single(c => c.ChequeNumber == "PROBE-1");
var bank = store.Table("bank_accounts").Select(a => $"{a.Text("BankName")} - {a.Text("BankAccountNumber")}").First();
store.SetChequeStatus(paper, "Deposited To Bank", bank);
MustRollBack("Clear cheque", store, "AccountEntries", () => store.SetChequeStatus(paper, "Cleared", bank));
store.SetChequeStatus(paper, "Cleared", bank);
Console.WriteLine($"--- cleared cheque\n{Entries($"{cheque.Number}/PROBE-1")}");
Same("Clear cheque: same after a restart", Memory(store), Memory(Load()));
Check("Clear cheque: equal debits and credits", Unbalanced(store).Length == 0, Unbalanced(store));

NumberSurvives("Sales return", s => s.Returns.Count, s => s.SaveReturn(new SalesReturnRecord
{
    Number = s.PeekReturnNumber(s.Locations[0]), Date = DateTime.Now, Items = [new ReturnedItem(new InvoiceLine(s.Catalog.FindByCode("T00071")!, 1), -1)],
    RefundMode = "Return Cash", CashRegister = s.Locations[0].Registers[0].Name,
}, s.Locations[0].Registers[0]).Number);
NumberSurvives("Receive payment", s => s.Receipts.Count, s =>
{
    var customer = s.Customers.First(c => s.PendingInvoicesOf(c).Any(i => i.PendingAmount > 5));
    return s.ReceiveCustomerPayment(customer, [(s.PendingInvoicesOf(customer).First(i => i.PendingAmount > 5), 1)],
        [new InvoicePayment(DateTime.Now, 1, "Cash")], s.Locations[0].Registers[0], DateTime.Now, 0, false);
});
NumberSurvives("Stock transfer", s => s.StockDocuments.Count, s => s.SaveStockTransfer(new StockDocument
{
    Number = s.PeekStockTransferNumber(s.Locations[0]), Type = StockDocumentType.StockTransfer, Date = DateTime.Now, BusinessLocation = shop.ShopName,
    FromWarehouse = main, ToWarehouse = spare, Lines = [new StockDocumentLine(s.Catalog.FindByCode("T00071")!, 1, 0)],
}).Number);

store = Load();
catalog = store.Catalog;
drawer = store.FindRegister(drawer.Name)!;
// Advance used in a supplier payment is not cash: deleting the payment gives both back as they were.
var supplier = store.Suppliers.First(x => x.IsActive);
store.MakeSupplierPayment(supplier, store.Locations[0], DateTime.Now, 30, "Cash", drawer, [], false, "advance");
var toPay = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00071", 5)), catalog, drawer);
var (drawerBefore, advanceBefore) = (drawer.Cash, supplier.AdvanceAmount);
var half = store.MakeSupplierPayment(supplier, store.Locations[0], DateTime.Now, 10, "Cash", drawer, [(toPay, 30)], false, "", useAdvance: 20);
Check("Payment with 20 advance: 10 left the drawer", drawer.Cash == drawerBefore - 10 && half.MoneyPaid == 10 && supplier.AdvanceAmount == advanceBefore - 20);
var reloaded = Load();
var again = reloaded.SupplierPayments.Single(p => p.Number == half.Number);
reloaded.DeleteSupplierPayment(again);
Check("Delete it after a restart: 10 back in the drawer, 20 back as advance",
    reloaded.FindRegister(drawer.Name)!.Cash == drawerBefore && reloaded.Suppliers.Single(x => x.Code == supplier.Code).AdvanceAmount == advanceBefore);
store = reloaded;

// A new name keeps one account.
var renamed = store.Customers.First(c => c.Code == buyer.Code);
var (oldAccount, count) = (renamed.LedgerAccount, store.FaPostings().Count(e => e.AccountName == renamed.LedgerAccount));
renamed.Name += " Probe";
store.SaveCustomer(renamed, isNew: false);
Check("Rename customer: the entries follow", count > 0 && store.FaPostings().Count(e => e.AccountName == renamed.LedgerAccount) == count &&
    store.FaPostings().All(e => e.AccountName != oldAccount));
Same("Rename customer: same after a restart", Memory(store), Memory(Load()));

// ================= Purchase returns =================

store = Load();
catalog = store.Catalog;
drawer = store.FindRegister(drawer.Name)!;
books = Books(store); // the customer renamed above has another ledger key
void Refused(string name, string part, Action action)
{
    var (memory, tables) = (Memory(store), Tables());
    var message = "";
    try { action(); }
    catch (InvalidOperationException ex) { message = ex.Message; }
    Check($"{name}: refused", message.Contains(part), $"      got \"{message}\"");
    Same($"{name}: tables unchanged", tables, Tables());
    Same($"{name}: memory unchanged", memory, Memory(store));
}
PurchaseReturn Back(Grn? grn, PurchaseReturnStatus status, string number, params (string Code, decimal Paid, decimal Free)[] items)
{
    var from = store.Suppliers.First(x => x.IsActive);
    var goods = grn?.Warehouse ?? main;
    return new PurchaseReturn
    {
        Number = number, Date = DateTime.Now, BusinessLocation = shop.ShopName, Warehouse = goods, GrnNumber = grn?.Number ?? "", Supplier = from,
        CashRegister = drawer.Name, Note = "probe", Status = status,
        Lines = items.Select(i =>
        {
            var index = grn?.Lines.FindIndex(l => l.Product.Code == i.Code) ?? -1;
            var line = store.NewPurchaseReturnLine(goods, grn?.Lines[index] ?? new GrnLine(catalog.FindByCode(i.Code)!, 0), grn, index);
            (line.Item.Quantity, line.Item.FreeQuantity) = (i.Paid, i.Free);
            return line;
        }).ToList(),
    };
}
decimal StockOf(string code) => catalog.StockIn(code, main);
decimal BatchOf(string code, string batch) => catalog.BatchesOf(catalog.FindByCode(code)!).Where(b => b.BatchNo == batch).Sum(b => b.Stock);

var from = store.Suppliers.First(x => x.IsActive);
var received = NewGrn(store, GrnStatus.Saved, false, ("T00071", 10), ("T00077", 4), ("T00080", 6));
received.Lines[1].FreeQuantity = 2;
(received.InvoiceDiscountAmount, received.RoundOff) = (12, 0.40m);
var goodsIn = store.SaveGrn(received, catalog, drawer);
var owedGrn = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00071", 1)), catalog, drawer);
MatchesRestart("Return start", store);
var startState = Memory(store);

Refused("Return more than was received", "Cannot Return more than \"10\" quantity.", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Saved, "", ("T00071", 11, 0))));
Refused("Return more free than was received", "Cannot Return more than \"2\" free quantity.", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Saved, "", ("T00077", 0, 3))));
Refused("Return with a quantity of 0", "Enter the return quantity", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Saved, "", ("T00071", 0, 0))));
Refused("Clear more than the return is worth", "more than the returnable", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Saved, "", ("T00071", 1, 0)), [(goodsIn, goodsIn.PendingAmount)]));

var goodsBefore = (StockOf("T00071"), StockOf("T00077"), StockOf("T00080"));
var draftNumber = store.PeekPurchaseReturnNumber(shop);
MustRollBack("Save return draft", store, "SupplierReturnItems", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Draft, "", ("T00071", 3, 0))));
var draft = store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Draft, "", ("T00071", 3, 0)));
Check("Return draft: takes the next number, moves no stock, posts nothing", draft.Number == draftNumber && Entries(draft.Number).Length == 0 &&
    goodsBefore == (StockOf("T00071"), StockOf("T00077"), StockOf("T00080")));
MatchesRestart("Return draft", store);

PurchaseReturn Whole(string number = "") => Back(goodsIn, PurchaseReturnStatus.Saved, number, ("T00071", 10, 0), ("T00077", 4, 2), ("T00080", 6, 0));
foreach (var table in new[] { "SupplierReturns", "SupplierReturnAllocations", "StockTransactions", "Items", "ItemBatchs", "Grns", "Suppliers", "AccountEntries", "DocumentNumberSeries" })
    MustRollBack("Save purchase return", store, table, () => store.SavePurchaseReturn(Whole(draft.Number), [(owedGrn, 20)]));
var (advanceStart, otherPendingStart, drawerStart) = (from.AdvanceAmount, owedGrn.PendingAmount, drawer.Cash);
var sentBack = store.SavePurchaseReturn(Whole(draft.Number), [(owedGrn, 20)]);
Console.WriteLine($"--- purchase return of the whole credit GRN {goodsIn.Number} ({goodsIn.TotalAmount:0.00})\n{Entries(sentBack.Number)}");
Check("Purchase return: a saved draft keeps its number", sentBack.Number == draft.Number && store.PurchaseReturns.Count(r => r.Number == draft.Number) == 1);
Check("Purchase return of a whole GRN: the same total as the GRN", sentBack.TotalAmount == goodsIn.TotalAmount, $"      {sentBack.TotalAmount} and {goodsIn.TotalAmount}");
Check("Purchase return: paid and free goods left the warehouse", (goodsBefore.Item1 - 10, goodsBefore.Item2 - 6, goodsBefore.Item3 - 6) == (StockOf("T00071"), StockOf("T00077"), StockOf("T00080")));
Check("Purchase return: the GRN's own batch is empty", BatchOf("T00080", goodsIn.Number) == 0);
Check("Purchase return: 20 cleared the ticked GRN, the rest is advance, the drawer is the same",
    owedGrn.PendingAmount == otherPendingStart - 20 && from.AdvanceAmount == advanceStart + sentBack.TotalAmount - 20 && drawer.Cash == drawerStart);
MatchesRestart("Purchase return", store);
Refused("Return the GRN again", "Cannot Return more than \"0\" quantity.", () => store.SavePurchaseReturn(Back(goodsIn, PurchaseReturnStatus.Saved, "", ("T00071", 1, 0))));
Refused("Delete a GRN that has a return", sentBack.Number, () => store.DeleteGrn(goodsIn, catalog));
Refused("Delete a GRN that a return cleared", sentBack.Number, () => store.DeleteGrn(owedGrn, catalog));
Refused("Edit a GRN that has a return", sentBack.Number, () => store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00071", 1)), catalog, drawer, goodsIn));

from.AdvanceAmount -= sentBack.AdvanceAmount;
Refused("Delete a return whose advance was used", "has already been used", () => store.DeletePurchaseReturn(sentBack));
from.AdvanceAmount += sentBack.AdvanceAmount;

foreach (var table in new[] { "SupplierReturns", "Items", "Grns", "Suppliers", "StockTransactions" })
    MustRollBack("Convert return to draft", store, table, () => store.ConvertPurchaseReturnToDraft(sentBack));
var asDraft = store.ConvertPurchaseReturnToDraft(sentBack);
Check("Convert to draft: goods, pending amount and advance are back", goodsBefore == (StockOf("T00071"), StockOf("T00077"), StockOf("T00080")) &&
    BatchOf("T00080", goodsIn.Number) == 6 && owedGrn.PendingAmount == otherPendingStart && from.AdvanceAmount == advanceStart && Entries(asDraft.Number).Length == 0);
MatchesRestart("Convert to draft", store);
store.DeletePurchaseReturn(asDraft);
string WithoutMoves(string memory) => string.Join("\n", memory.Split('\n').Where(l => !l.StartsWith("move ") && !l.StartsWith("next ") && !l.StartsWith("account ")));
Same("Delete the draft: everything as before the return", WithoutMoves(startState), WithoutMoves(Memory(store)));
MatchesRestart("Delete return draft", store);

var paidGrn = store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 5)), catalog, drawer);
var cashBack = store.SavePurchaseReturn(Back(paidGrn, PurchaseReturnStatus.Saved, "", ("T00071", 2, 0)));
Console.WriteLine($"--- purchase return of a cash GRN\n{Entries(cashBack.Number)}");
Check("Return of a cash GRN: type Purchase Return without a register, all of it advance", cashBack.AdvanceAmount == cashBack.TotalAmount &&
    store.FaPostings().Where(e => e.DocumentNumber == cashBack.Number).All(e => e.TransactionType == "Purchase Return" && e.CashRegister.Length == 0));
var noGrn = store.SavePurchaseReturn(Back(null, PurchaseReturnStatus.Saved, "", ("T00071", 1, 0), ("T00077", 1, 0)), [(owedGrn, 5)]);
Console.WriteLine($"--- purchase return without a GRN\n{Entries(noGrn.Number)}");
MatchesRestart("Return of a cash GRN, and one without a GRN", store);
Refused("Return more than the stock without a GRN", "Cannot Return more than", () => store.SavePurchaseReturn(Back(null, PurchaseReturnStatus.Saved, "", ("T00071", 100000, 0))));
store.DeletePurchaseReturn(noGrn);
store.DeletePurchaseReturn(cashBack);
store.DeleteGrn(paidGrn, catalog);
MatchesRestart("Delete returns and their GRN", store);

// A renamed warehouse keeps its GRNs, so goods can still be returned to the supplier.
var warehouse = store.FindWarehouse(main)!;
warehouse.Name = "Probe Store";
store.SaveWarehouse(warehouse, warehouse, main);
Check("Rename warehouse: its GRNs can still be returned", goodsIn.Warehouse == "Probe Store" && store.PurchaseReturnLimits("Probe Store", goodsIn.Lines[0].Product, goodsIn, 0).Paid == 10);
warehouse.Name = main;
store.SaveWarehouse(warehouse, warehouse, "Probe Store");
Same("Rename warehouse: same after a restart", Memory(store), Memory(Load()));

NumberSurvives("Purchase return", s => s.PurchaseReturns.Count, s =>
{
    var line = s.NewPurchaseReturnLine(main, new GrnLine(s.Catalog.FindByCode("T00071")!, 0), null);
    line.Item.Quantity = 1;
    return s.SavePurchaseReturn(new PurchaseReturn { Number = "", Date = DateTime.Now, BusinessLocation = shop.ShopName, Warehouse = main, Supplier = s.Suppliers[0], Lines = [line] }).Number;
});
store = Load();
Check("Books after all purchase returns", books == Books(store), Diff(books, Books(store)));

// ================= Merge suppliers =================

catalog = store.Catalog;
drawer = store.FindRegister(drawer.Name)!;
from = store.Suppliers.First(x => x.IsActive);
var into = store.Suppliers.First(x => x != from);
var bystander = new Supplier { Code = store.NextSupplierCode(), Name = "Probe Bystander" };
store.SaveSupplier(bystander);
(from.OpeningBalance, into.OpeningBalance) = (30, 12);
(from.AdvanceAmount, from.OtherPendingAmount) = (from.AdvanceAmount + 25, from.OtherPendingAmount + 40);
store.SaveSupplier(from);
store.SaveSupplier(into);
var mergeGrn = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00071", 5)), catalog, drawer);
store.PaySupplier(mergeGrn, 20, drawer, DateTime.Now);
var intoOwn = NewGrn(store, GrnStatus.Saved, false, ("T00071", 2));
intoOwn.Supplier = into;
store.SaveGrn(intoOwn, catalog, drawer);
store.SaveGrn(NewGrn(store, GrnStatus.Held, false, ("T00071", 1)), catalog, drawer);
store.SavePurchaseReturn(Back(mergeGrn, PurchaseReturnStatus.Saved, "", ("T00071", 1, 0)));
var preferring = catalog.FindByCode("T00077")!;
catalog.Replace(preferring, preferring with { PreferredSupplier = from.Name });
var fromAccount = store.Table("financial_accounts").Select(a => a.Text("AccountName")).First(a => a.Contains($"[S-{from.Code}]"));
store.AddRow("fa_manual", ("AccountName", fromAccount), ("Narration", "probe"));
store.AddRow("purchase_orders", ("PONumber", "PROBE-1"), ("SupplierName", from.Name));
store.AddRow("supplier_cheques", ("ChequeNumber", "PROBE-1"), ("SupplierName", from.Name));
store.AddRow("credit_notes", ("Number", "PROBE-1"), ("Supplier", from.Name));
store.PersistSetupMisc();
books = Books(store);
MatchesRestart("Merge start", store);

Refused("Merge a supplier into itself", "two different suppliers", () => store.MergeSuppliers(from, from));
foreach (var table in new[] { "Grns", "SupplierPayments", "SupplierReturns", "Suppliers", "AccountEntries", "Items", "SetUpTableRows" })
    MustRollBack("Merge suppliers", store, table, () => store.MergeSuppliers(from, into));
decimal BookOf(string text, Supplier s) => decimal.Parse(text.Split('\n').First(l => l.StartsWith($"supplier {s.Code} ")).Split(' ')[^1]);
decimal BalanceOf(Supplier s) => store.AccountBalances(DateTime.MinValue, DateTime.MaxValue.Date).Where(b => b.Key.Contains($"[S-{s.Code}]")).Sum(b => b.Value);
var (oldBooks, bothBalances, fromCounts) = (Books(store), BalanceOf(from) + BalanceOf(into),
    (store.Grns.Count(g => g.Supplier == from || g.Supplier == into), store.SupplierPayments.Count(p => p.Supplier == from || p.Supplier == into), store.PurchaseReturns.Count(r => r.Supplier == from || r.Supplier == into)));
var (advances, others, openings) = (from.AdvanceAmount + into.AdvanceAmount, from.OtherPendingAmount + into.OtherPendingAmount, from.OpeningBalance + into.OpeningBalance);
store.MergeSuppliers(from, into);
Check("Merge: the first supplier is gone and the balances are added", !store.Suppliers.Contains(from) &&
    (advances, others, openings) == (into.AdvanceAmount, into.OtherPendingAmount, into.OpeningBalance));
Check("Merge: every GRN, payment and return belongs to the second", fromCounts ==
    (store.Grns.Count(g => g.Supplier == into), store.SupplierPayments.Count(p => p.Supplier == into), store.PurchaseReturns.Count(r => r.Supplier == into)));
Check("Merge: one account with both balances", BalanceOf(into) == bothBalances && BalanceOf(from) == 0 &&
    !store.Table("financial_accounts").Any(a => a.Text("AccountName").Contains($"[S-{from.Code}]")));
Check("Merge: the books add up", BookOf(Books(store), into) == BookOf(oldBooks, from) + BookOf(oldBooks, into));
Check("Merge: items, orders, cheques, credit notes and journal lines name the second", catalog.FindByCode("T00077")!.PreferredSupplier == into.Name &&
    store.Table("purchase_orders").First(r => r.Text("PONumber") == "PROBE-1").Text("SupplierName") == into.Name &&
    store.Table("supplier_cheques").First(r => r.Text("ChequeNumber") == "PROBE-1").Text("SupplierName") == into.Name &&
    store.Table("credit_notes").First(r => r.Text("Number") == "PROBE-1").Text("Supplier") == into.Name &&
    store.Table("fa_manual").First(r => r.Text("Narration") == "probe").Text("AccountName").Contains($"[S-{into.Code}]"));
books = Books(store);
MatchesRestart("Merge suppliers", store);
var stale = NewGrn(store, GrnStatus.Saved, false, ("T00071", 1));
stale.Supplier = from;
Refused("Save a GRN of a supplier that was merged away", "deleted or merged", () => store.SaveGrn(stale, catalog, drawer));

store.MergeSuppliers(into, bystander);
Check("Merge into a supplier without an account: the account takes its name", BalanceOf(bystander) == bothBalances);
books = Books(store);
MatchesRestart("Merge into a new supplier", store);

foreach (var start in new[] { DateTime.MinValue, new DateTime(2026, 6, 1), new DateTime(2026, 12, 1), DateTime.Today })
    foreach (var fifo in new[] { false, true })
    {
        // Rules measured on the live original (E-129): only opening stock entered in the period has no account entry behind it.
        var name = $"from {start:dd/MM/yyyy}{(fifo ? ", FIFO" : "")}";
        var entered = Math.Round(catalog.StockMoves.Where(m => m.DocumentType == "OPENING STOCK" && m.Date >= start).Sum(m => m.Quantity * (catalog.FindByCode(m.ItemCode)?.Cost ?? 0)), 2);
        var before = start == DateTime.MinValue ? 0 : store.StockValue(start.AddTicks(-1), fifo);
        decimal Line(Statement s, string line) => s.Right.Where(l => l.Name == line).Sum(l => l.Amount) - s.Left.Where(l => l.Name == line).Sum(l => l.Amount);
        var pl = store.ProfitAndLoss(start, DateTime.MaxValue, fifo);
        Check($"Profit And Loss {name}: opening stock is the stock before plus what was entered", -Line(pl, "Opening Stock") == before + entered);
        if (!fifo) Check($"Trial Balance {name}: the difference is the opening stock entered", store.TrialBalance(start, DateTime.MaxValue).RightDifference == entered);
        var (hidden, shown) = (store.BalanceSheet(start, DateTime.MaxValue, fifo), store.BalanceSheet(start, DateTime.MaxValue, fifo, showStock: true));
        Check($"Balance Sheet {name}: the difference is the opening stock entered", hidden.LeftDifference == entered && shown.LeftDifference == entered);
        Check($"Balance Sheet {name}: Closing Stock is the change of the stock", Line(shown, "Closing Stock") == store.StockValue(DateTime.MaxValue, fifo) - before &&
            Line(hidden, "Current Assets") == Line(shown, "Current Assets") + Line(shown, "Closing Stock"));
        Check($"Balance Sheet {name}: profit left, loss right", Line(shown, "Profit & Loss A/c") == pl.RightDifference - pl.LeftDifference);
    }
foreach (var line in store.TrialBalance(DateTime.MinValue, DateTime.MaxValue) is var all ? all.Left.Concat(all.Right) : [])
{
    var accounts = store.AccountsOfLine(line.Name, DateTime.MaxValue)!;
    var balances = store.AccountBalances(DateTime.MinValue, DateTime.MaxValue);
    var sum = Math.Abs(accounts.Sum(a => balances[a.Text("AccountName")]) + (line.Name == "Current Assets" ? all.RightDifference : 0));
    Check($"Accounts of {line.Name} add up to the line", sum == line.Amount, $"{sum} / {line.Amount}");
}
// Select Company (E-134): each company has its own locations and warehouses, and the companies add up to the whole.
{
    var secondShop = store.Locations[^1];
    var (home, own) = (store.Locations[0].CompanyName, secondShop.CompanyName);
    secondShop.CompanyName = "PROBE company";
    decimal Net(Statement s) => s.Left.Sum(l => l.Amount) - s.Right.Sum(l => l.Amount);
    var (begin, end) = (DateTime.MinValue, DateTime.MaxValue);
    Check("Company: two locations to split", store.Locations.Count > 1, $"{store.Locations.Count}");
    // Negative stock counts as nothing in its own company, so the stock values need not add up to the whole.
    decimal CompanyStock(bool second) => Math.Round(catalog.StockMoves.Where(m => second == store.Warehouses.Any(w => w.Location == secondShop && w.Name == catalog.WarehouseOf(m)))
        .GroupBy(m => m.ItemCode).Sum(g => Math.Max(0, g.Sum(m => m.Quantity)) * (catalog.FindByCode(g.Key)?.Cost ?? 0)), 2);
    Check("Company: stock value of each", store.StockValue(end, false, home) == CompanyStock(false) && store.StockValue(end, false, "PROBE company") == CompanyStock(true));
    decimal NetWithoutStock(string company) => Net(store.ProfitAndLoss(begin, end, false, company)) + store.StockValue(end, false, company);
    var parts = new[] { home, "PROBE company" }.Select(c => store.AccountBalances(begin, end, c)).ToList();
    Check("Company: account balances add up", store.AccountBalances(begin, end).All(b => b.Value == parts.Sum(p => p.GetValueOrDefault(b.Key))));
    Check("Company: Trial Balances add up", Net(store.TrialBalance(begin, end)) == Net(store.TrialBalance(begin, end, home)) + Net(store.TrialBalance(begin, end, "PROBE company")));
    Check("Company: Profit And Loss add up", NetWithoutStock("") == NetWithoutStock(home) + NetWithoutStock("PROBE company"));
    Check("Company: the split is real", store.AccountBalances(begin, end, home).Count > 0 && store.StockValue(end, false, "PROBE company") != store.StockValue(end));
    Check("Company without locations: empty statements", store.TrialBalance(begin, end, "PROBE none") is { Left.Count: 0, Right.Count: 0 } && store.StockValue(end, true, "PROBE none") == 0);
    secondShop.CompanyName = own;
}
Check("Accounts of a stock line: none", store.AccountsOfLine("Closing Stock", DateTime.MaxValue) is null);

// Tutorial D197: 2 units bought at 100, then 1 at 110. FIFO (2 x 100) + (1 x 110), otherwise 3 at the last price, 110.
var (plainBefore, fifoBefore) = (store.StockValue(DateTime.MaxValue), store.StockValue(DateTime.MaxValue, fifo: true));
var fifoItem = catalog.Add(catalog.FindByCode("T00071")! with { Code = "PROBE-F", Barcode = "PROBE-F", Name = "Probe FIFO", SalesUnitsPerPurchaseUnit = 1 }, 0);
foreach (var (quantity, price) in new[] { (2m, 100m), (1m, 110m) })
{
    var layer = NewGrn(store, GrnStatus.Saved, false, (fifoItem.Code, quantity));
    (layer.Lines[0].TaxRate, layer.Lines[0].UnitPriceBeforeTax, layer.Lines[0].SalesPrice) = (0, price, 0);
    store.SaveGrn(layer, catalog, drawer);
}
(decimal, decimal) Added() => (store.StockValue(DateTime.MaxValue) - plainBefore, store.StockValue(DateTime.MaxValue, fifo: true) - fifoBefore);
Check("Stock value: 330 at the last price, 310 with FIFO", Added() == (330, 310), Added().ToString());
catalog.StockMoves.Add(new StockMove(DateTime.Now, fifoItem.Code, -1, "probe"));
Check("Stock value: one sold, the oldest leaves first", Added() == (220, 210), Added().ToString());
catalog.StockMoves.Add(new StockMove(DateTime.Now, fifoItem.Code, 2, "probe"));
Check("Stock value: units no GRN accounts for take the last price", Added() == (440, 420), Added().ToString());

// Set-Up rows that hold lists come back whole after a restart (E-132).
{
    const string lost = "PROBE lost list";
    Check("Category tree Default: Category, Brand, Type", store.CategoryTreeOrder("Default").SequenceEqual(["Category", "Brand", "Type"]));
    store.AddRow("category_trees", ("Name", "PROBE tree"), ("Order", new List<string> { "Supplier", "Unit", "Category" }));
    store.AddRow("price_lists", ("Name", "PROBE prices"), ("Items", new Dictionary<string, decimal> { ["T00071"] = 12.345m }));
    store.AddRow("collections", ("CollectionName", "PROBE members, one"), ("Members", new List<string> { "T00071", "a, b" }));
    store.AddRow("purchase_orders", ("PONumber", "PROBE"), ("Lines", new List<PoLine> { new() { ItemCode = "T00071", ItemName = "Tea <&> \"x\"", PaidQty = 2.5m, UnitPrice = 100, TaxPercent = 8 } }));
    store.AddRow("wish_lists", ("Name", "PROBE"), ("Lines", new List<DocLine> { new() { ItemCode = "T00071", Quantity = 3, UnitPrice = 9.99m, AddedOn = new DateTime(2026, 12, 26, 9, 30, 0), Selected = false } }));
    store.AddRow("loyalty_probe", ("Name", "PROBE"), ("InvoiceRanges", new List<(decimal, decimal)> { (0m, 0.01m), (1000m, 0.02m) }));
    var tables = new[] { "category_trees", "price_lists", "collections", "purchase_orders", "wish_lists", "loyalty_probe" };
    store.PersistTables(tables);
    var fresh = Load();
    SetUpRecord Row(StoreData s, string table, string key, string value) => s.Table(table).Single(r => r.Text(key) == value);
    Check("Restart: category tree order", fresh.CategoryTreeOrder("PROBE tree").SequenceEqual(["Supplier", "Unit", "Category"]));
    Check("Restart: price list prices", Row(fresh, "price_lists", "Name", "PROBE prices").Raw("Items") is Dictionary<string, decimal> { Count: 1 } prices && prices["T00071"] == 12.345m);
    Check("Restart: collection members", Row(fresh, "collections", "CollectionName", "PROBE members, one").List("Members").SequenceEqual(["T00071", "a, b"]));
    Check("Restart: purchase order lines", Row(fresh, "purchase_orders", "PONumber", "PROBE").Raw("Lines") is List<PoLine> { Count: 1 } po
        && po[0] is { ItemName: "Tea <&> \"x\"", PaidQty: 2.5m, SubTotal: 270 });
    Check("Restart: document lines", Row(fresh, "wish_lists", "Name", "PROBE").Raw("Lines") is List<DocLine> { Count: 1 } doc
        && doc[0] is { Quantity: 3, UnitPrice: 9.99m, Selected: false, AddedOn.Hour: 9 });
    Check("Restart: loyalty ranges", StoreData.InvoiceRangesOf(Row(fresh, "loyalty_probe", "Name", "PROBE")).SequenceEqual([(0m, 0.01m), (1000m, 0.02m)]));

    // A row written before E-132 holds the type name in place of the list.
    store.AddRow("category_trees", ("Name", lost), ("Order", new List<string>().ToString() ?? ""));
    store.PersistTables("category_trees");
    fresh = Load();
    Check("Restart: a list lost by an older version is empty", Row(fresh, "category_trees", "Name", lost).Raw("Order") is List<string> { Count: 0 }
        && fresh.CategoryTreeOrder(lost).Count == 3);
    var listRefused = false;
    store.AddRow("loyalty_probe", ("Name", "PROBE 2"), ("Unknown", new List<int> { 1 }));
    try { store.PersistTables("loyalty_probe"); } catch (InvalidOperationException) { listRefused = true; }
    Check("A list with no stored form is refused, not written as text", listRefused && Load().Table("loyalty_probe").Count == 1);
    foreach (var t in tables) store.Table(t).RemoveAll(r => r.Text(t == "purchase_orders" ? "PONumber" : t == "collections" ? "CollectionName" : "Name").StartsWith("PROBE"));
    store.PersistTables(tables);
}

// Access Rights: rules, groups and computers are saved, and the export files come back (E-136, D2-038).
{
    const string price = "Sales Invoice - Change Price", spot = "Sales Invoice - Spot Discount";
    string Rights(StoreData s) => string.Join("\n",
        s.LoginGroups.Order().Concat(s.Logins.Select(l => $"{l.Name}>{l.Group}").Order()).Concat(s.ComputerGroups.Order()).Concat(s.Computers.Select(c => c.ToString()).Order())
        .Concat(s.FunctionalityGroups.Select(g => $"{g.Name}:{string.Join(",", g.Members.Order())}").Order())
        .Concat(s.AccessRights.Select(r => $"{r.Login}|{r.LoginGroup}|{r.ComputerName}|{r.ComputerGroupName}|{r.FunctionalityName}|{r.FunctionalityGroupName}|{r.Access}").Order()));
    bool Kept(StoreData s) => Rights(s) == Rights(Load());
    bool Denied(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } }
    bool DeniedTo(string login, Action action)
    {
        store.CurrentLogin = login;
        try { return Denied(action); }
        finally { store.CurrentLogin = ""; }
    }
    var folder = Directory.CreateTempSubdirectory("smartpos-probe-").FullName;
    var (template, data, atStart) = (Path.Combine(folder, "a.SPART"), Path.Combine(folder, "a.SPARD"), Path.Combine(folder, "start.SPARD"));
    AccessRightsFile.Save(store, atStart, withData: true);
    var startRights = Rights(store);

    store.SaveEmployee(new Employee { Code = "PROBE1", FirstName = "Probe", UserName = "probe1", Designation = "Cashier" }, isNew: true, "");
    store.AddAccessGroup(AccessGroupKind.Login, "PROBE staff");
    store.SetLoginGroup("probe1", "PROBE staff");
    store.AddAccessGroup(AccessGroupKind.Computer, "PROBE tills");
    store.AddComputer(new AccessComputer("PROBE-PC", "", "Till", "10.0.0.5"));
    store.SetComputerGroup("PROBE-PC", "PROBE tills");
    store.AddAccessGroup(AccessGroupKind.Functionality, "PROBE prices");
    store.AddToFunctionalityGroup("PROBE prices", [price, spot]);
    Check("Access: groups, computer and login group saved", Kept(store) && Load().Logins.Single(l => l.Name == "probe1").Group == "PROBE staff");
    Check("Access: no rule allows", store.IsAllowed("probe1", "PROBE-PC", spot));
    store.SetAccessRight("", "PROBE staff", "", "", "", "PROBE prices", false);
    Check("Access: a functionality group denied to a login group", !store.IsAllowed("probe1", "PROBE-PC", spot) && !store.IsAllowed("probe1", "", price) && store.IsAllowed("probe1", "", "GRN - Add"));
    store.SetAccessRight("probe1", "", "", "", spot, "", true);
    Check("Access: the login's own rule wins", store.IsAllowed("probe1", "PROBE-PC", spot) && !store.IsAllowed("probe1", "", price));
    var forComputer = store.SetAccessRight("", "", "", "PROBE tills", "GRN - Add", "", false);
    Check("Access: a rule for a computer group only", !store.IsAllowed("probe1", "PROBE-PC", "GRN - Add") && store.IsAllowed("probe1", "OTHER", "GRN - Add") && Kept(store));
    store.RemoveAccessRight(forComputer);
    Check("Access: a removed rule stays away after a restart", Load().AccessRights.All(r => r.FunctionalityName != "GRN - Add") && Kept(store));
    Check("Access: Admin cannot be restricted, Administrators cannot go",
        Denied(() => store.SetAccessRight("Admin", "", "", "", price, "", false)) && Denied(() => store.DeleteAccessGroup(AccessGroupKind.Login, "Administrators"))
        && DeniedTo("nadeesha", () => store.SetLoginGroup("probe1", "Administrators")) && Denied(() => store.SetLoginGroup("Admin", "PROBE staff"))
        && Denied(() => store.AddAccessGroup(AccessGroupKind.Login, "probe STAFF")) && Kept(store));
    var probeEmployee = store.Employees.Single(e => e.Code == "PROBE1");
    store.SaveEmployee(probeEmployee, isNew: false, probeEmployee.Name, "Cashier");
    Check("Access: saving the employee keeps the login group", store.Logins.Single(l => l.Name == "probe1").Group == "PROBE staff" && Kept(store));

    AccessRightsFile.Save(store, template, withData: false);
    AccessRightsFile.Save(store, data, withData: true);
    Check("Export: no password or hash in the files", store.Employees.Where(e => e.PasswordHash.Length > 0).All(e => !File.ReadAllText(data).Contains(e.PasswordHash))
        && !File.ReadAllText(template).Contains("probe1") && !File.ReadAllText(template).Contains("PROBE-PC"));
    var withProbe = Rights(store);
    var admins = store.Logins.Count(l => l.Group == "Administrators");
    store.ImportAccessRights(AccessRightsFile.Load(template, withData: false), reset: true);
    Check("Reset and import template: groups only", store.AccessRights.Count == 0 && store.LoginGroups.Contains("PROBE staff") && store.Logins.Single(l => l.Name == "probe1").Group == ""
        && store.FunctionalityGroups.Single(g => g.Name == "PROBE prices").Members.Count == 2 && store.Logins.Count(l => l.Group == "Administrators") == admins && Kept(store));
    var leftOut = store.ImportAccessRights(AccessRightsFile.Load(data, withData: true), reset: false);
    Check("Import data: all back", leftOut.Count == 0 && Rights(store) == withProbe && Kept(store));
    store.ImportAccessRights(AccessRightsFile.Load(data, withData: true), reset: false);
    Check("Import data twice: nothing doubled", Rights(store) == withProbe && Kept(store));

    // Bad files change nothing.
    var bad = Path.Combine(folder, "bad.SPARD");
    var text = File.ReadAllText(data);
    var badFiles = new[] { "", "{", "null", "[]", "{}", text[..(text.Length / 2)], text.Replace("\"PROBE staff\"", "null"), text.Replace("\"Rules\": [", "\"Rules\": [ null,"), text.Replace("\"Version\": 1", "\"Version\": 9"), File.ReadAllText(template) };
    Check("Import: damaged, newer and wrong files are refused", badFiles.All(t => { File.WriteAllText(bad, t); return Denied(() => AccessRightsFile.Load(bad, withData: true)); }) && Rights(store) == withProbe);
    File.WriteAllText(bad, text.Replace("\"Name\": \"probe1\",\r\n      \"Group\": \"PROBE staff\"", "\"Name\": \"probe1\",\r\n      \"Group\": \"Administrators\"")
        .Replace("\"Login\": \"probe1\"", "\"Login\": \"nobody\"").Replace("\"Name\": \"Admin\"", "\"Name\": \"ADMIN\""));
    store.CurrentLogin = "nadeesha";
    var leftOut2 = store.ImportAccessRights(AccessRightsFile.Load(bad, withData: true), reset: false);
    store.CurrentLogin = "";
    Check("Import: no new administrator, a rule of an unknown login is left out", leftOut2.Contains("login probe1") && leftOut2.Contains($"rule {spot}") && Rights(store) == withProbe && Kept(store));

    // A failure in the middle of the save.
    Sql("CREATE TRIGGER dbo.trg_probe ON dbo.AccessRights AFTER INSERT AS THROW 50000, 'probe', 1");
    var blocked = Denied(() => store.ImportAccessRights(AccessRightsFile.Load(data, withData: true), reset: true));
    var blockedRule = Denied(() => store.SetAccessRight("probe1", "", "", "", "GRN - Edit", "", false));
    var blockedDelete = Denied(() => store.DeleteAccessGroup(AccessGroupKind.Functionality, "Sales"));
    Sql("DROP TRIGGER dbo.trg_probe");
    Check("Access: a failed save changes nothing", blocked && blockedRule && blockedDelete && Rights(store) == withProbe && Kept(store));
    store.ImportAccessRights(AccessRightsFile.Load(data, withData: true), reset: true);
    Check("Reset and import data: all back", Rights(store) == withProbe && Kept(store));

    store.RenameAccessGroup(AccessGroupKind.Login, "PROBE staff", "PROBE team");
    store.RenameAccessGroup(AccessGroupKind.Functionality, "PROBE prices", "PROBE cost");
    Check("Access: a renamed group keeps its logins and rules", !store.IsAllowed("probe1", "", price) && Kept(store));
    probeEmployee.UserName = "probe2";
    store.SaveEmployee(probeEmployee, isNew: false, probeEmployee.Name, "Cashier");
    Check("Access: rules follow a renamed login", store.AccessRights.Any(r => r.Login == "probe2") && store.AccessRights.All(r => r.Login != "probe1") && Kept(store));
    var groupRules = store.AccessRights.Count(r => r.Login.Length == 0);
    store.DeleteEmployee(probeEmployee);
    Check("Access: deleting an employee takes only that login's rules", store.AccessRights.Count(r => r.Login.Length == 0) == groupRules && store.AccessRights.All(r => r.Login != "probe2")
        && Load().Employees.All(e => e.Code != "PROBE1") && Kept(store));
    store.DeleteComputer("PROBE-PC");
    store.ImportAccessRights(AccessRightsFile.Load(atStart, withData: true), reset: true);
    Check("Access: back as at the start", Rights(store) == startRights && Kept(store));

    // A rule for nobody in particular is the default for everybody (E-140).
    store.SetAccessRight("", "", "", "", "GRN - Add", "", false);
    Check("Default: blocked for everybody but the administrator, also after a restart",
        !Load().IsAllowed("nadeesha", "", "GRN - Add") && DeniedTo("nadeesha", () => store.Require("GRN - Add")) && !DeniedTo("Admin", () => store.Require("GRN - Add")));
    store.SetAccessRight("nadeesha", "", "", "", "GRN - Add", "", true);
    Check("Default: a login's own rule wins", store.IsAllowed("nadeesha", "", "GRN - Add") && !store.IsAllowed("kasun", "", "GRN - Add"));
    foreach (var rule in store.AccessRights.Where(r => r.FunctionalityName == "GRN - Add" && r.LoginGroup == "" && r.ComputerName == "" && r.ComputerGroupName == "").ToList()) store.RemoveAccessRight(rule);
    Check("Default: removed again", Rights(store) == startRights && Kept(store));

    // Functionalities newer than the saved rows or the file join their group; one taken out by the user stays out (E-143).
    Check("New functionality: in its group", store.FunctionalityGroups.Single(g => g.Name == "Set-Up").Members.Contains("Settings - Change"));
    store.RemoveFromFunctionalityGroup("Set-Up", "Settings - Change");
    Check("New functionality: taken out stays out after a restart", !Load().FunctionalityGroups.Single(g => g.Name == "Set-Up").Members.Contains("Settings - Change") && Kept(store));
    var oldFile = AccessRightsFile.Load(atStart, withData: true);
    oldFile.Functionalities.Clear();
    foreach (var g in oldFile.FunctionalityGroups) g.Functionalities.RemoveAll(m => m == "Settings - Change" || m.StartsWith("Estimate - ") || m.StartsWith("Tax - "));
    store.ImportAccessRights(oldFile, reset: true);
    Check("New functionality: added after an import of an older file", Rights(store) == startRights && Kept(store));

    // Startup Windows is kept for each login; a failed or refused save changes nothing.
    var startBefore = store.Settings.StartupWindow("nadeesha");
    store.CurrentLogin = "kasun";
    store.ChangeSettings([new("gen.startup", "Setup Window")]);
    store.CurrentLogin = "";
    AppSettings SavedSettings() { var s = new AppSettings(); s.Apply(session.Settings.LoadAllAsync().GetAwaiter().GetResult()); return s; }
    Check("Startup window: own value for a login", SavedSettings().StartupWindow("Kasun") == "Setup Window" && SavedSettings().StartupWindow("nadeesha") == startBefore);
    Sql("CREATE TRIGGER dbo.trg_probe ON dbo.ConfigSettings AFTER INSERT, UPDATE AS THROW 50000, 'probe', 1");
    var panelBefore = store.Settings.ShowHoldNotePanel;
    var settingBlocked = Denied(() => store.ChangeSettings([new("inv.hold_note_panel", (!store.Settings.ShowHoldNotePanel).ToString())]));
    Sql("DROP TRIGGER dbo.trg_probe");
    Check("Settings: a failed save changes nothing", settingBlocked && store.Settings.ShowHoldNotePanel == panelBefore && SavedSettings().ShowHoldNotePanel == panelBefore);

    // The rules are enforced by the store itself (E-137): a denied login saves and deletes nothing.
    store.SaveEmployee(new Employee { Code = "PROBE3", FirstName = "Denied", UserName = "probe3", Designation = "Cashier" }, isNew: true, "");
    store = Load(); catalog = store.Catalog; shop = store.Locations[0];
    drawer = store.FindRegister(drawer.Name)!; second = store.FindRegister(second.Name)!;
    books = Books(store);
    buyer = store.Customers.First(c => c.Code == buyer.Code);
    source = Express(buyer.Name);
    var owing = Owing();
    var toReturn = Return("Return Cash", 1);
    var grnIn = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, ("T00071", 2)), catalog, drawer);
    var grnPaid = store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 2)), catalog, drawer);
    var paidOut = store.SupplierPayments[^1];
    store.ReceiveCustomerPayment(buyer, [(owing, 5)], [new(DateTime.Now, 5, "Cash")], drawer, DateTime.Now, 0, false);
    var taken = store.Receipts[^1];
    var moved = Transfer(StockDocumentStatus.Saved);
    var corrected = store.SaveStockCorrection(Draft(StockDocumentType.StockCorrection, StockDocumentStatus.Saved, 1));
    store.SaveCashTransfer(drawer, second, 1, []);
    var cashMoved = store.CashTransfers[^1];
    var goneBack = store.SavePurchaseReturn(Back(grnIn, PurchaseReturnStatus.Saved, store.PeekPurchaseReturnNumber(shop), ("T00071", 1, 0)));
    var adminEmployee = store.Employees.Single(e => e.Code == store.Logins.Single(l => l.Name == "Admin").EmployeeCode);
    var plain = store.Employees.Single(e => e.Code == "PROBE3");
    var heldBill = store.HoldInvoice(Bill(), "", "", drawer.Name, null);
    SavedEstimate Offer() => store.SaveEstimate(store.PeekEstimateNumber(shop), Bill(), 0, buyer.Name, drawer, DateTime.Now);
    var offer = Offer();
    (string Right, Action Try)[] guarded =
    [
        ("Sales Invoice - Add", () => Express()), ("Sales Invoice - Add", () => PayNow()),
        ("Sales Invoice - Cancel", () => store.CancelInvoice(owing)), ("Sales Invoice - Delete", () => store.DeleteInvoice(owing)),
        ("Sales Return - Add", () => Return("Return Cash", 1)), ("Sales Return - Delete", () => store.DeleteReturn(toReturn)),
        ("Receive Payment - Add", () => store.ReceivePayment(owing, 1, drawer, DateTime.Now)),
        ("Receive Payment - Add", () => store.ReceiveCustomerPayment(buyer, [(owing, 1)], [new(DateTime.Now, 1, "Cash")], drawer, DateTime.Now, 0, false)),
        ("Receive Payment - Delete", () => store.DeleteReceipt(taken)), ("Receive Payment - Delete", () => store.CancelReceipt(taken)),
        ("GRN - Add", () => store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 1)), catalog, drawer)),
        ("GRN - Edit", () => store.SaveGrn(NewGrn(store, GrnStatus.Saved, true, ("T00071", 1)), catalog, drawer, grnPaid)), ("GRN - Delete", () => store.DeleteGrn(grnPaid, catalog)),
        ("Make Payment - Add", () => store.PaySupplier(grnIn, 1, drawer, DateTime.Now)),
        ("Make Payment - Add", () => store.MakeSupplierPayment(store.Suppliers[0], shop, DateTime.Now, 1, "Cash", drawer, [], false, "")),
        ("Make Payment - Delete", () => store.DeleteSupplierPayment(paidOut)),
        ("Purchase Return - Add", () => store.SavePurchaseReturn(Back(grnIn, PurchaseReturnStatus.Saved, store.PeekPurchaseReturnNumber(shop), ("T00071", 1, 0)))),
        ("Purchase Return - Delete", () => store.DeletePurchaseReturn(goneBack)), ("Purchase Return - Delete", () => store.ConvertPurchaseReturnToDraft(goneBack)),
        ("Stock Transfer - Add", () => Transfer(StockDocumentStatus.Saved)), ("Stock Transfer - Delete", () => store.DeleteStockDocument(moved)),
        ("Manage Stock - Stock Correction", () => store.SaveStockCorrection(Draft(StockDocumentType.StockCorrection, StockDocumentStatus.Saved, 1))),
        ("Manage Stock - Stock Correction", () => store.DeleteStockDocument(corrected)),
        ("Cash Register - Cash Transfer", () => store.SaveCashTransfer(drawer, second, 1, [])), ("Cash Register - Cash Transfer", () => store.DeleteCashTransfer(cashMoved)),
        ("Cash Register - Add", () => store.AddCashRegister(shop, "97", "Denied Drawer", "DD", "", false)),
        ("Business Location - Add", () => store.AddBusinessLocation(new BusinessLocation { ShopName = "Denied Shop", DocumentPrefix = "DS", CompanyName = "", Address1 = "", City = "", Phone = "" })),
        ("Business Location - Delete", () => store.DeleteBusinessLocation(store.Locations[^1], null)),
        ("Customer - Add", () => store.SaveCustomer(new Customer { Code = "PROBEC", Name = "Denied" }, isNew: true)), ("Customer - Edit", () => store.SaveCustomer(buyer, isNew: false)),
        ("Customer - Delete", () => store.DeleteCustomer(buyer)),
        ("Supplier - Add", () => store.SaveSupplier(new Supplier { Code = "PROBES", Name = "Denied" })), ("Supplier - Edit", () => store.SaveSupplier(store.Suppliers[0])),
        ("Supplier - Delete", () => store.DeleteSupplier(store.Suppliers[0])), ("Supplier - Delete", () => store.MergeSuppliers(store.Suppliers[0], store.Suppliers[1])),
        ("Employee - Add", () => store.SaveEmployee(new Employee { Code = "PROBE4", FirstName = "Denied" }, isNew: true, "")),
        ("Held Invoice - Add", () => store.HoldInvoice(Bill(), "", "", drawer.Name, null)), ("Held Invoice - Pick", () => store.RemoveHeldInvoice(heldBill)),
        ("Estimate - Add", () => Offer()), ("Estimate - Delete", () => store.DeleteEstimate(offer)), ("Sales Invoice - Add", () => store.ConvertEstimate(offer, drawer, DateTime.Now)),
        ("Settings - Change", () => store.ChangeSettings([new("gen.startup", "Dashboard")])),
        ("Employee - Edit", () => store.SaveEmployee(plain, isNew: false, plain.Name, plain.Designation)), ("Employee - Delete", () => store.DeleteEmployee(plain)),
    ];
    foreach (var right in guarded.Select(g => g.Right).Distinct()) store.SetAccessRight("probe3", "", "", "", right, "", false);
    var (memoryThen, tablesThen, rightsThen) = (Memory(store), Tables(), Rights(store));
    foreach (var (right, attempt) in guarded)
    {
        var message = "";
        store.CurrentLogin = "probe3";
        try { attempt(); }
        catch (InvalidOperationException ex) { message = ex.Message; }
        finally { store.CurrentLogin = ""; }
        Check($"Enforced: {right}", message == StoreData.NoAccess(right), $"      got \"{message}\"");
    }
    Same("Enforced: tables unchanged", tablesThen, Tables());
    Same("Enforced: memory unchanged", memoryThen, Memory(store));
    Check("Enforced: employees, logins and rules unchanged", rightsThen == Rights(store) && Kept(store) && Load().Employees.Count == store.Employees.Count);

    Check("Enforced: settings unchanged", store.Settings.StartupWindow("probe3") != "Dashboard" && SavedSettings().StartupWindow("probe3") != "Dashboard");
    foreach (var rule in store.AccessRights.Where(r => r.Login == "probe3" && r.FunctionalityName != "Estimate - Delete").ToList()) store.RemoveAccessRight(rule);
    store.CurrentLogin = "probe3";
    var fromOffer = store.ConvertEstimate(offer, drawer, DateTime.Now);
    store.CurrentLogin = "";
    Check("Enforced: converting an estimate needs no right to delete estimates", store.Estimates.All(q => q.Number != offer.Number) && store.Invoices.Contains(fromOffer));
    store.RemoveHeldInvoice(heldBill);
    foreach (var rule in store.AccessRights.Where(r => r.Login == "probe3").ToList()) store.RemoveAccessRight(rule);
    store.CurrentLogin = "probe3";
    var allowedSale = Express();
    store.DeleteInvoice(allowedSale);
    store.DeletePurchaseReturn(goneBack);
    store.DeleteReturn(toReturn);
    Check("Enforced: without a rule the login works", store.Invoices.All(i => i != allowedSale));
    Check("Enforced: only an administrator touches an administrator's employee",
        Denied(() => store.SaveEmployee(adminEmployee, isNew: false, adminEmployee.Name, adminEmployee.Designation)) && Denied(() => store.DeleteEmployee(adminEmployee))
        && Denied(() => store.SaveEmployee(new Employee { Code = "PROBE5", FirstName = "Boss", UserName = "probe5", Designation = "Manager" }, isNew: true, "")));
    store.CurrentLogin = "Admin";
    store.SaveEmployee(adminEmployee, isNew: false, adminEmployee.Name, adminEmployee.Designation);
    store.DeleteEmployee(plain);
    store.CurrentLogin = "";
    MatchesRestart("Enforced", store);
    Check("Enforced: rights as at the start", Rights(store) == startRights && Kept(store));
    Directory.Delete(folder, recursive: true);
}

// ---- Backup and restore (E-138) ----
{
    var folder = Directory.CreateTempSubdirectory("smartpos-backup-").FullName;
    string Try(Action action) { try { action(); return ""; } catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or SqlException) { return ex.Message; } }
    string Databases()
    {
        using var c = session.Factory.CreateOpenMasterConnection();
        using var cmd = new SqlCommand("SELECT name FROM sys.databases WHERE LEFT(name, LEN(@n)) = @n ORDER BY name", c);
        cmd.Parameters.AddWithValue("@n", saved.Database);
        var names = new List<string>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) names.Add(reader.GetString(0));
        return string.Join(",", names);
    }
    void Master(string sql, string file)
    {
        using var c = session.Factory.CreateOpenMasterConnection();
        using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddWithValue("@f", file);
        cmd.ExecuteNonQuery();
    }

    var good = Path.Combine(folder, "good.bak");
    var before = Tables();
    DatabaseBackup.Save(session, good);
    Check("Backup: the file is written", new FileInfo(good).Length > 100_000 && Directory.GetFiles(folder).Length == 1);
    File.WriteAllText(Path.Combine(folder, "old.txt"), "keep");
    Check("Backup: a folder that cannot be written is refused", Try(() => DatabaseBackup.Save(session, Path.Combine(folder, "old.txt", "x.bak"))).Length > 0);
    foreach (var day in new[] { "2026-01-01", "2026-01-02", "2026-01-03" }) File.WriteAllText(Path.Combine(folder, $"{saved.Database} - {day} 00-00-00-000.bak"), "old");
    File.WriteAllText(Path.Combine(folder, $"{saved.Database}_mine.bak"), "mine");
    var dated = DatabaseBackup.SaveDated(session, folder, 2);
    Check("Backup on close: keeps the newest two and other files", File.Exists(dated) && File.Exists(good) && File.Exists(Path.Combine(folder, $"{saved.Database}_mine.bak"))
        && Directory.GetFiles(folder, $"{saved.Database} - *.bak").Length == 2 && !File.Exists(Path.Combine(folder, $"{saved.Database} - 2026-01-02 00-00-00-000.bak")));

    Sql("UPDATE dbo.Customers SET Name = Name + N' changed'");
    var edited = Tables();
    var safetyFolder = Path.Combine(folder, "safety");
    File.WriteAllText(Path.Combine(folder, "text.bak"), "this is not a backup");
    Check("Restore: a file that is no backup is refused", Try(() => DatabaseBackup.Restore(session, Path.Combine(folder, "text.bak"), safetyFolder)).Length > 0);
    Check("Restore: a missing file is refused", Try(() => DatabaseBackup.Restore(session, Path.Combine(folder, "none.bak"), safetyFolder)).Length > 0);
    var exchange = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPOSv1", "Backup");
    var foreign = Path.Combine(exchange, "probe-model.bak");
    Master("BACKUP DATABASE model TO DISK = @f WITH COPY_ONLY, INIT", foreign);
    var refusal = Try(() => DatabaseBackup.Restore(session, foreign, safetyFolder));
    File.Delete(foreign);
    Check("Restore: another program's database is refused", refusal == "The file is not a SmartPOS database backup.", refusal);
    Sql("INSERT dbo.SchemaVersion (Version, Name) VALUES (9999, N'probe')");
    var newer = Path.Combine(folder, "newer.bak");
    DatabaseBackup.Save(session, newer);
    Sql("DELETE dbo.SchemaVersion WHERE Version = 9999");
    refusal = Try(() => DatabaseBackup.Restore(session, newer, safetyFolder));
    Check("Restore: a newer SmartPOS is refused", refusal.StartsWith("The backup was made by a newer version"), refusal);
    Check("Restore: a folder for the safety backup that cannot be used is refused", Try(() => DatabaseBackup.Restore(session, good, Path.Combine(folder, "old.txt"))).Length > 0);
    using (var till = new SqlConnection(new SqlConnectionStringBuilder(session.Factory.CreateOpenConnection().ConnectionString) { WorkstationID = "OTHER-TILL", Pooling = false }.ConnectionString))
    {
        till.Open();
        refusal = Try(() => DatabaseBackup.Restore(session, good, safetyFolder));
        Check("Restore: refused while another till is open", refusal == "SmartPOS is also open on OTHER-TILL. Close it there first.", refusal);
    }
    Same("Restore: refused files change nothing", edited, Tables());
    Check("Restore: no database is left over", Databases() == saved.Database, Databases());

    var safety = DatabaseBackup.Restore(session, good, safetyFolder);
    Same("Restore: the tables are those of the backup", before, Tables());
    Check("Restore: one database, open to everyone", Databases() == saved.Database, Databases());
    DatabaseBackup.Restore(session, safety, safetyFolder);
    Same("Restore: the safety backup brings the replaced data back", edited, Tables());
    Check("Restore: nothing left in the exchange folder", Directory.GetFiles(exchange).Length == 0);
    Check("Restore: the store loads", Load().Customers.All(c => c.Name.EndsWith(" changed")));
    Directory.Delete(folder, recursive: true);
}

// Bill of material: make and break, auto make on a sale, auto break on a GRN (tutorials D152, D153, D320; E-168).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    books = Books(store);
    var free = catalog.AllForManager().Where(p => !catalog.IsBatchItem(p) && !p.UsesMeasuringDenomination && p.IsSellable).Take(3).ToList();
    var (whole, partA, partB) = (free[0].Code, free[1].Code, free[2].Code);
    var shelf = store.DefaultWarehouseOf(drawer.Location).Name;
    string Refusal(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    void Flags(ItemFlags flags) => catalog.Replace(catalog.FindByCode(whole)!, catalog.FindByCode(whole)! with { Flags = ItemFlags.Default | flags });
    decimal In(string code) => catalog.StockIn(code, shelf);
    (decimal, decimal, decimal) Stocks() => (In(whole), In(partA), In(partB));
    SavedInvoice Sell(decimal quantity) =>
        store.SaveInvoice(InvoiceNo(), [new InvoiceLine(catalog.FindByCode(whole)!, quantity)], 0, "", drawer, "Cash", DateTime.Now);

    Flags(ItemFlags.HasBom);
    var bom = new ItemBom([new BomLine(partA, 2), new BomLine(partB, 0.5m)], 10, 5);
    store.SaveBom(whole, bom, "Item - Edit");
    var reread2 = Load().BomOf(whole);
    Check("BOM: reread2 with the making cost", reread2.Lines.SequenceEqual(bom.Lines) && reread2.Labour == 10 && reread2.Packaging == 5);
    MustRollBack("Save BOM", store, "SetUpTableRows", () => store.SaveBom(whole, bom with { Labour = 99 }, "Item - Edit"));

    var start = Stocks();
    var made = store.RecordMakeBreak("Make", catalog.FindByCode(whole)!, 4, shelf, "probe", "", DateTime.Now);
    Check("Make: adds the item, takes the components", Stocks() == (start.Item1 + 4, start.Item2 - 8, start.Item3 - 2), Stocks().ToString());
    MustRollBack("Cancel make", store, "SetUpTableRows", () => store.CancelMakeBreak(made, DateTime.Now));
    store.CancelMakeBreak(made, DateTime.Now);
    Check("Make cancelled: stock as before", Stocks() == start, Stocks().ToString());
    MustRollBack("Make", store, "SetUpTableRows", () => store.RecordMakeBreak("Make", catalog.FindByCode(whole)!, 1, shelf, "probe", "", DateTime.Now));
    MatchesRestart("Make and cancel", store);

    Flags(ItemFlags.HasBom | ItemFlags.IsAutoMake);
    start = Stocks();
    var over = Math.Max(0, start.Item1) + 2;
    var sale = Sell(over);
    Check("Auto make: only what the shelf is short of", Stocks() == (start.Item1 + 2 - over, start.Item2 - 4, start.Item3 - 1), Stocks().ToString());
    MustRollBack("Cancel an auto-made sale", store, "SetUpTableRows", () => store.CancelInvoice(sale));
    store.CancelInvoice(sale);
    Check("Auto make: cancelling the invoice unmakes", Stocks() == start, Stocks().ToString());
    sale = Sell(over);
    store.DeleteInvoice(sale);
    Check("Auto make: deleting the invoice unmakes", Stocks() == start, Stocks().ToString());
    MustRollBack("Auto-made sale", store, "SetUpTableRows", () => Sell(over));
    Flags(ItemFlags.IsAutoMake); // HasBOM unticked
    sale = Sell(over);
    Check("Auto make: nothing without HasBOM", In(partA) == start.Item2);
    store.DeleteInvoice(sale);
    MatchesRestart("Auto make", store);

    Flags(ItemFlags.HasBom | ItemFlags.IsAutoBreak);
    start = Stocks();
    var broken = store.SaveGrn(NewGrn(store, GrnStatus.Saved, false, (whole, 3)), catalog, drawer);
    var units = broken.Lines.Sum(l => l.SalesQuantity);
    Check("Auto break: a received pack becomes its pieces", Stocks() == (start.Item1, start.Item2 + 2 * units, start.Item3 + 0.5m * units), Stocks().ToString());
    MustRollBack("Delete an auto-broken GRN", store, "SetUpTableRows", () => store.DeleteGrn(broken, catalog));
    var gone = In(partA) - 1;
    catalog.MoveStock(partA, -gone, shelf, DateTime.Now, "probe", "probe", "probe");
    var (memoryBefore, tablesBefore) = (Memory(store), Tables());
    var message = Refusal(() => store.DeleteGrn(broken, catalog));
    Check("Auto break: GRN delete refused once a piece is sold", message.Contains("already been sold"), message);
    Same("Auto break refusal: tables unchanged", tablesBefore, Tables());
    Same("Auto break refusal: memory unchanged", memoryBefore, Memory(store));
    catalog.MoveStock(partA, gone, shelf, DateTime.Now, "probe", "probe", "probe");
    store.DeleteGrn(broken, catalog);
    Check("Auto break: deleting the GRN takes the pieces back", Stocks() == start, Stocks().ToString());
    Check("BOM: a component knows its whole", store.BomUsing(partA)?.Code == whole);
    MatchesRestart("Auto break", store);
}

// Add Invoice Item Note (tutorial D074) stays with its line, saved or not (E-169).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    var noteLines = Bill();
    noteLines[0].Note = "Issued on special promotion";
    var noted2 = store.SaveInvoice(InvoiceNo(), noteLines, 0, "", drawer, "Cash", DateTime.Now);
    Check("Item note: kept with the saved line", Load().Invoices.First(i => i.Number == noted2.Number).Lines[0].Note == noteLines[0].Note);
    var stored = SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.WriteOpenBill(
        new OpenBill(noteLines, "", "", "", null, null, "", 0, null, null, null));
    Check("Item note: kept with the unsaved bill",
        SmartPOSv1.Infrastructure.Data.Repositories.InvoiceRepository.ReadOpenBill(catalog, stored).Lines[0].Note == noteLines[0].Note);
    var file = Path.Combine(Path.GetTempPath(), "probe-invoice.csv");
    var barcode = noteLines[0].Product.Barcode;
    File.WriteAllText(file, $"Barcode,Quantity\n{barcode},3\nNOPE,1\n{barcode},x\n");
    var errors = new List<string>();
    var rows = ItemImport.ReadInvoiceRows(catalog, file, errors);
    File.Delete(file);
    Check("Invoice from file: good rows read, bad rows told", rows.Count == 1 && rows[0].Quantity == 3 && errors.Count == 2,
        string.Join("; ", errors));
}

// Add Labels (tutorial D144): label numbers follow the sale (E-170).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    List<InvoiceLine> Labelled(decimal quantity, string numbers)
    {
        var line = new InvoiceLine(Bill()[0].Product, quantity) { Labels = numbers };
        return [line];
    }
    SavedInvoice Sale(List<InvoiceLine> sold) => store.SaveInvoice(InvoiceNo(), sold, 0, "", drawer, "Cash", DateTime.Now);
    string SaleRefusal(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }

    MustRollBack("Sale with new labels", store, "SetUpTableRows", () => Sale(Labelled(2, "IMEI-1\nIMEI-2")));
    var labelled = Sale(Labelled(2, "IMEI-1\nIMEI-2"));
    Check("Labels: a new number is added and marked sold",
        store.FindLabel("IMEI-1")?.Text("LabelStatus") == "Sold" && store.FindLabel("imei-2")?.Flag("IsCreatedAtTheTimeOfInvoice") == true);
    Check("Labels: kept with the saved line", Load().Invoices.First(i => i.Number == labelled.Number).Lines[0].LabelList.SequenceEqual(["IMEI-1", "IMEI-2"]));
    Check("Labels: a sold number cannot be sold again", SaleRefusal(() => Sale(Labelled(1, "IMEI-1"))).Contains("already sold"));
    Check("Labels: more numbers than pieces is refused", SaleRefusal(() => Sale(Labelled(1, "IMEI-3\nIMEI-4"))).Contains("label numbers"));
    store.CancelInvoice(labelled);
    Check("Labels: cancel puts them back in stock", store.FindLabel("IMEI-1")?.Text("LabelStatus") == "In Stock"
        && store.LabelsInStock(labelled.Lines[0].Product.Name, store.DefaultWarehouseOf(store.LocationNamed(labelled.BusinessLocation)).Name).Contains("IMEI-2"));
    var resold = Sale(Labelled(1, "IMEI-1"));
    store.DeleteInvoice(resold);
    Check("Labels: delete puts them back in stock", store.FindLabel("IMEI-1")?.Text("LabelStatus") == "In Stock");
    MatchesRestart("Labels", store);
}

// End Cash Register (tutorial D408) and Empty Cash Register with an adjustment register (tutorial D407).
{
    store = Load();
    var shopHere = store.Locations[0];
    decimal DrawerTotal() => store.Locations.SelectMany(l => l.Registers).Sum(r => r.Cash);
    var drawersAtStart = DrawerTotal();
    var day = store.FindRegister(second.Name)!;
    var master = shopHere.Registers.First(r => r.IsMaster || r == shopHere.Registers[0]);
    var (masterBefore, dayBefore) = (master.Cash, day.Cash);
    day.Cash += 50;
    var counted = Math.Min(day.Cash, 30m);
    var ended = store.EndCashRegister(day, master == day ? store.FindRegister(drawer.Name)! : master, counted, "Submitted for the day");
    var endRecord = store.CashTransfers.First(t => t.Number == ended);
    Check("End Cash Register: the counted cash moves and the document is marked", endRecord.StartEndRegister == CashTransferRecord.Ended
        && endRecord.Amount == counted && endRecord.Note == "Submitted for the day" && day.Cash == dayBefore + 50 - counted);
    var s3Back = Load();
    Check("End Cash Register: same after a restart", s3Back.CashTransfers.First(t => t.Number == ended) is { Note: "Submitted for the day", StartEndRegister: CashTransferRecord.Ended });
    Check("End Cash Register: a transfer inside one shop posts no account entries", !store.FaPostings().Any(e => e.DocumentNumber == ended));

    var adjust = store.AddCashRegister(shopHere, "96", "Probe Adjustment", "PA", "", true);
    store.PersistLocations();
    var s3Source = store.FindRegister(second.Name)!;
    var target = store.FindRegister(drawer.Name)!;
    var slip = new CardSlip("PROBE-EMPTY-1", DateTime.Today, 25m);
    var slip2 = new CardSlip("PROBE-EMPTY-2", DateTime.Today, 40m);
    s3Source.Cash = 100m; s3Source.CardSlips.Add(slip); s3Source.CardSlips.Add(slip2);
    var (targetCash, adjustCash) = (target.Cash, adjust.Cash);
    var docs = store.CashTransfers.Count;
    slip.IsSelected = true;
    var emptied = store.SaveCashTransfer(s3Source, target, 60m, [slip], "Empty probe", adjust);
    Check("Empty register: the sent cash and ticked slip go to the target", target.Cash == targetCash + 60 && target.CardSlips.Contains(slip));
    Check("Empty register: the missing cash and the unticked slip go to the adjustment register",
        adjust.Cash == adjustCash + 40 && adjust.CardSlips.Contains(slip2) && s3Source.Cash == 0 && s3Source.CardSlips.Count == 0);
    Check("Empty register: two documents, the second says missing", store.CashTransfers.Count == docs + 2
        && store.CashTransfers[^1].ToRegister == adjust.Name && store.CashTransfers[^1].Note.StartsWith("Missing amount."));
    var s3Again = Load();
    Check("Empty register: same after a restart", s3Again.FindRegister(adjust.Name)!.Cash == adjust.Cash && s3Again.FindRegister(s3Source.Name)!.Cash == 0
        && s3Again.FindRegister(adjust.Name)!.CardSlips.Any(s => s.ApprovalNumber == "PROBE-EMPTY-2"));
    string S3Refused(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    Check("Empty register: a register that is not an adjustment register is refused",
        S3Refused(() => store.SaveCashTransfer(target, s3Source, 1, [], "", store.FindRegister(drawer.Name)!.Location.Registers.First(r => !r.IsAdjustment && r != target))).Length > 0);
    // The cash above was put in by hand: take it out again so the drawers agree with the accounts.
    store.FindRegister(drawer.Name)!.Cash -= DrawerTotal() - drawersAtStart;
    store.PersistRegisterState(store.FindRegister(drawer.Name)!);
}

// Business Location: the File Setting and registration fields survive a restart (migration 0036; they were lost before).
{
    store = Load();
    var at = store.Locations[0];
    (at.SaveInvoiceAsFile, at.InvoiceReportFormat, at.InvoiceFilePathTemplate) = (true, "F1", @"C:\x\Invoice[InvNumber]");
    (at.SaveSalesReturnAsFile, at.SalesReturnReportFormat, at.SalesReturnFilePathTemplate) = (true, "F2", @"C:\x\Return[InvNumber].xml");
    (at.EsicNo, at.LbtNo, at.CstNo, at.PtRegistrationNo, at.Fax, at.ServiceTaxNo, at.UdyamRegNo, at.FssaiNo) = ("E", "L", "C", "P", "F", "S", "U", "I");
    store.PersistLocations();
    var p1 = Load().Locations[0];
    Check("Location: File Setting is kept over a restart", p1 is { SaveInvoiceAsFile: true, InvoiceReportFormat: "F1", InvoiceFilePathTemplate: @"C:\x\Invoice[InvNumber]",
        SaveSalesReturnAsFile: true, SalesReturnReportFormat: "F2", SalesReturnFilePathTemplate: @"C:\x\Return[InvNumber].xml" });
    Check("Location: registration numbers are kept over a restart", p1 is { EsicNo: "E", LbtNo: "L", CstNo: "C", PtRegistrationNo: "P", Fax: "F", ServiceTaxNo: "S", UdyamRegNo: "U", FssaiNo: "I" });
}
// S1: weighing scale labels (tutorial D391): 2 + 5 + 5 + 1 layout, 3 decimals.
{
    var s1 = Load();
    var cat = s1.Catalog;
    var baseItem = cat.ForSale().First();
    var scaled = cat.Add(baseItem with { Code = "PROBE-W", Barcode = "5710120", Name = "Probe Weighed", SearchCode = "",
        Flags = ItemFlags.Default | ItemFlags.MeasuredAtSale | ItemFlags.WeighingScale }, 5);
    var plain = cat.Add(baseItem with { Code = "PROBE-P", Barcode = "5710121", Name = "Probe Plain", SearchCode = "", Flags = ItemFlags.Default }, 5);
    foreach (var (k, v) in new[] { ("gen.scale_prefix_len", "2"), ("gen.scale_item_len", "5"), ("gen.scale_qty_len", "5"), ("gen.scale_qty_decimals", "3"),
        ("gen.scale_checksum", "1"), ("gen.scale_includes_prefix", "True") }) s1.Settings.Set(k, v);
    var hit = cat.ScaleLabel("5710120100235", s1.Settings);
    Check("Scale label: 5710120 + 10023 + check 5 gives the item with 10.023", hit is { Item.Code: "PROBE-W", Weight: 10.023m });
    Check("Scale label: an item not on the scale, a wrong length and an unknown item are not labels",
        cat.ScaleLabel("5710121100235", s1.Settings) is null && cat.ScaleLabel("571012010023", s1.Settings) is null && cat.ScaleLabel("5799999100235", s1.Settings) is null);
    s1.Settings.Set("gen.scale_includes_prefix", "False");
    scaled = cat.Add(baseItem with { Code = "PROBE-W2", Barcode = "10120", Name = "Probe Weighed 2", SearchCode = "",
        Flags = ItemFlags.Default | ItemFlags.MeasuredAtSale | ItemFlags.WeighingScale }, 5);
    Check("Scale label: without the prefix in the item barcode the five digits after the prefix are the item", cat.ScaleLabel("5710120100235", s1.Settings) is { Item.Code: "PROBE-W2", Weight: 10.023m });
}

// S1: the Item Name box suggests names that start with the text only (live original, live_parity/S1).
{
    var s1 = Load();
    var some = s1.Catalog.ForSale().First(p => p.Name.Contains(' '));
    var word = some.Name[(some.Name.LastIndexOf(' ') + 1)..];
    var prefix = s1.Catalog.Search(some.Name[..3], byBarcode: false, bySearchCode: false, nameStartsWith: true);
    var inside = s1.Catalog.Search(word, byBarcode: false, bySearchCode: false, nameStartsWith: true);
    Check("S1: Item Name suggestions start with the typed text", prefix.Contains(some)
        && prefix.All(p => p.Name.StartsWith(some.Name[..3], StringComparison.OrdinalIgnoreCase))
        && inside.All(p => p.Name.StartsWith(word, StringComparison.OrdinalIgnoreCase)));
}

// P1b: Printer Settings and Additional Receipt Printers (migration 0037; tutorials D114, D565, D602, D603, D377).
{
    store = Load();
    var loc = store.Locations[0];
    var laser = store.PrinterSettings.First(x => x.Name == PrinterSetting.DefaultLaser);
    var text = store.PrinterSettings.First(x => x.Name == PrinterSetting.DefaultText);
    string P1bRefused(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    Check("Printer setting: the two system settings hold the original's 38 and 35 document types",
        laser is { IsSystem: true } && laser.Formats.Count == 38 && text is { IsSystem: true } && text.Formats.Count == 35
        && laser.FormatOf("Advance Booking") == "Advance Booking Laser" && text.FormatOf("Estimate") == "Estimate Slip_Text");
    Check("Printer setting: every location has its own setting, a copy of Default_Laser that prints invoices with the default report",
        store.Locations.All(l => store.PrinterSettingOf(l) is { IsSystem: false } own && own.Name == StoreData.OwnPrinterSettingName(l)
            && own.FormatOf(PrinterSetting.SalesInvoice) == ReportCatalog.DefaultInvoiceReport && own.Formats.Count == 38));
    var own1 = store.PrinterSettingOf(loc)!;
    Check("Printer setting: a system setting's report format cannot be changed, cleared or reset",
        P1bRefused(() => store.SetReportFormat(laser, "Estimate", "X")).Length > 0 && P1bRefused(() => store.ClearReportFormats(laser, ["Estimate"])).Length > 0
        && P1bRefused(() => store.ResetReportFormats(text, ["Estimate"])).Length > 0 && laser.FormatOf("Estimate") == "Estimate Slip_Laser");
    store.SetReportFormat(own1, "Estimate", "My Estimate");
    store.ClearReportFormats(own1, ["Cheque"]);
    var p1bAgain = Load();
    var ownAgain = p1bAgain.PrinterSettingOf(p1bAgain.Locations[0])!;
    Check("Printer setting: an edited and a cleared format are kept over a restart",
        ownAgain.FormatOf("Estimate") == "My Estimate" && ownAgain.Formats.TryGetValue("Cheque", out var cleared) && cleared == "" && p1bAgain.PrinterSettings.Count == store.PrinterSettings.Count);
    store.ResetReportFormats(own1, ["Estimate", "Cheque"]);
    Check("Printer setting: Reset to factory brings back the Default_Laser formats",
        own1.FormatOf("Estimate") == "Estimate Slip_Laser" && own1.FormatOf("Cheque") == laser.FormatOf("Cheque"));
    var clone = store.ClonePrinterSetting(own1);
    store.SetReportFormat(clone, "Estimate", "Other Estimate");
    store.CopyReportFormats(clone, ["Estimate"], own1);
    Check("Printer setting: clone is a separate copy, and Copy Selected To copies a format to another setting",
        clone.Name == $"Copy of {own1.Name}" && own1.FormatOf("Estimate") == "Other Estimate" && P1bRefused(() => store.CopyReportFormats(own1, ["Estimate"], laser)).Length > 0);
    Check("Printer setting: a setting a location uses, and a system setting, cannot be deleted",
        store.DeletePrinterSetting(own1) is { Length: > 0 } && store.DeletePrinterSetting(laser) is { Length: > 0 });
    var created = store.CreatePrinterSettingFor(loc);
    Check("Printer setting: Edit Report Format on a system setting makes a new setting for the location, which then uses it",
        loc.PrinterSettingId == created.Id && !created.IsSystem && Load().Locations[0].PrinterSettingId == created.Id);
    Check("Printer setting: the old setting is free to delete now", store.DeletePrinterSetting(own1) is null && Load().PrinterSettings.All(x => x.Id != own1.Id));
    store.SetReportFormat(created, PrinterSetting.SalesInvoice, "Not An Invoice Report");
    var picked = SmartPOSv1.Views.ReportRunner.InvoiceReport(store, loc.ShopName);
    Check("Printer setting: an invoice prints with the Sales Invoice format of the location's setting, else the default report",
        picked?.Name == ReportCatalog.DefaultInvoiceReport);
    var altInvoice = store.Reports.Reports.First(r => r is { IsActive: true, HasLayout: true, Source: "invoice", IsText: false } && r.Name != ReportCatalog.DefaultInvoiceReport);
    store.SetReportFormat(created, PrinterSetting.SalesInvoice, altInvoice.Name);
    Check("Printer setting: setting the Sales Invoice format changes the report the location prints with", SmartPOSv1.Views.ReportRunner.InvoiceReport(store, loc.ShopName)?.Name == altInvoice.Name);
    store.SetReportFormat(created, PrinterSetting.SalesInvoice, ReportCatalog.DefaultInvoiceReport);

    var extra = new AdditionalReceiptPrinter { Name = "Kitchen", PrinterName = "P1", PrintFormat = ReportCatalog.DefaultInvoiceReport, PrintCount = 2, IsPrintedWithInvoice = true };
    Check("Additional receipt printer: a printer without a name, printer or format is refused",
        store.SaveAdditionalReceiptPrinter(new AdditionalReceiptPrinter { Name = "" }, null) is { Length: > 0 }
        && store.SaveAdditionalReceiptPrinter(new AdditionalReceiptPrinter { Name = "A", PrintFormat = "F" }, null) is { Length: > 0 });
    Check("Additional receipt printer: saved, and the name must be unique", store.SaveAdditionalReceiptPrinter(extra, null) is null
        && store.SaveAdditionalReceiptPrinter(new AdditionalReceiptPrinter { Name = "kitchen", PrinterName = "P", PrintFormat = "F" }, null) is { Length: > 0 });
    var token = new AdditionalReceiptPrinter { Name = "KOT", PrinterName = "P2", PrintFormat = "F", IsPrintAsToken = true, IsPrintedWithInvoice = true, IsActive = false };
    store.SaveAdditionalReceiptPrinter(token, null);
    var p1bReloaded = Load();
    Check("Additional receipt printer: kept over a restart; Print as Token turns the invoice tick off",
        p1bReloaded.AdditionalReceiptPrinters.Count == 2 && p1bReloaded.AdditionalReceiptPrinters.First(x => x.Name == "Kitchen") is { PrintCount: 2, IsPrintedWithInvoice: true, IsActive: true, PrinterName: "P1" }
        && p1bReloaded.AdditionalReceiptPrinters.First(x => x.Name == "KOT") is { IsPrintAsToken: true, IsPrintedWithInvoice: false, IsActive: false });
    store.DeleteAdditionalReceiptPrinter(token);
    Check("Additional receipt printer: delete is kept over a restart", Load().AdditionalReceiptPrinters.Count == 1);

    var added = new BusinessLocation { ShopName = "Probe Branch", DocumentPrefix = "PB", DocumentStartNumber = 1, CompanyName = "", Address1 = "", City = "", Phone = "" };
    store.AddBusinessLocation(added);
    var addedAgain = Load().Locations.First(l => l.ShopName == "Probe Branch");
    Check("Printer setting: a new location gets its own setting, kept over a restart",
        added.PrinterSettingId is not null && addedAgain.PrinterSettingId == added.PrinterSettingId && Load().PrinterSettings.Any(x => x.Name == "Probe Branch_Printer Setting"));
}
// A service item keeps no stock (tutorial D072), and labels of another warehouse (tutorial D126).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    var here = store.DefaultWarehouseOf(drawer.Location).Name;
    var service = catalog.Add(catalog.FindByCode(Bill()[0].Product.Code)! with
    {
        Code = "PROBE-SVC", Barcode = "PROBE-SVC", Name = "Probe Service", SearchCode = "", Flags = ItemFlags.IsServiceItem,
    }, 7);
    var moves = catalog.StockMoves.Count;
    SavedInvoice Sale() => store.SaveInvoice(InvoiceNo(), [new InvoiceLine(catalog.FindByCode("PROBE-SVC")!, 3)], 0, "", drawer, "Cash", DateTime.Now);
    var served = Sale();
    Check("Service item: no opening stock and none moved by a sale",
        catalog.FindByCode("PROBE-SVC")!.Stock == 0 && catalog.StockMoves.Count == moves && Load().Catalog.FindByCode("PROBE-SVC")!.Stock == 0);
    store.CancelInvoice(served);
    Check("Service item: none moved by a cancel", catalog.FindByCode("PROBE-SVC")!.Stock == 0 && catalog.StockMoves.Count == moves);

    var label = new SetUpRecord(StoreData.HiddenTables.Labels);
    label["LabelNumber"] = "PROBE-L1";
    label["ItemName"] = "Probe Service";
    label["Warehouse"] = "Elsewhere";
    label["LabelStatus"] = "In Stock";
    store.HiddenTable(StoreData.HiddenTables.Labels).Add(label);
    Check("Labels: another warehouse's label is offered while the setting is off", store.LabelsInStock("Probe Service", here).Contains("PROBE-L1"));
    store.ChangeSettings(new Dictionary<string, string> { ["gen.label_current_warehouse"] = bool.TrueString });
    Check("Labels: not offered when only the current warehouse is allowed",
        !store.LabelsInStock("Probe Service", here).Contains("PROBE-L1") && store.LabelElsewhere(label, here) == "Elsewhere"
        && store.LabelElsewhere(label, "Elsewhere") is null);
    store.ChangeSettings(new Dictionary<string, string> { ["gen.label_current_warehouse"] = bool.FalseString });
}

// Allow To Associate Customer With Warehouse (tutorial D139, E-171).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    var client = store.Customers.First(c => c.Name.Length > 0);
    var item = Bill()[0].Product.Code;
    var own = new Warehouse { Name = "Probe Customer Warehouse", Location = drawer.Location, CustomerCode = client.Code };
    store.SaveWarehouse(own, null, "");
    Check("Customer warehouse: kept with its customer", Load().Warehouses.First(w => w.Name == own.Name).CustomerCode == client.Code);
    Check("Customer warehouse: not used while the setting is off", store.CustomerWarehouse(client.Name, drawer.Location) is null);
    store.ChangeSettings(new Dictionary<string, string> { ["gen.customer_warehouse"] = bool.TrueString });
    Check("Customer warehouse: found when the setting is on", store.CustomerWarehouse(client.Name, drawer.Location) == own);
    var mainStore = store.DefaultWarehouseOf(drawer.Location).Name;
    SavedInvoice Sale() => store.SaveInvoice(InvoiceNo(), [new InvoiceLine(catalog.FindByCode(item)!, 2)], 0, client.Name, drawer, "Cash", DateTime.Now);
    string WhyNot(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    Check("Customer warehouse: an item not in it is refused", WhyNot(() => Sale()).Contains("has no stock in"));
    catalog.MoveStock(item, 5, own.Name, DateTime.Now, "probe", "probe", "probe");
    var (inShop, inOwn) = (catalog.StockIn(item, mainStore), catalog.StockIn(item, own.Name));
    var theirs = Sale();
    Check("Customer warehouse: the sale takes its stock", catalog.StockIn(item, own.Name) == inOwn - 2 && catalog.StockIn(item, mainStore) == inShop);
    store.ChangeSettings(new Dictionary<string, string> { ["gen.customer_warehouse"] = bool.FalseString });
    store.CancelInvoice(theirs);
    Check("Customer warehouse: cancel returns the stock there, setting off or not", catalog.StockIn(item, own.Name) == inOwn && catalog.StockIn(item, mainStore) == inShop);
    MatchesRestart("Customer warehouse", store);
}

// Advance Booking (tutorials D265, D230, D397, E-174).
{
    store = Load(); catalog = store.Catalog;
    drawer = store.FindRegister(drawer.Name)!;
    // Its own customer: those of the earlier blocks were renamed in memory only, so their old invoices do not follow them.
    var abClient = new Customer { Code = "PROBEAB", Name = "Probe Booker" };
    store.SaveCustomer(abClient, isNew: true, checkMobile: false);
    var abItem = Bill()[0].Product.Code;
    var abDelivery = new BookingDelivery(DateTime.Today.AddDays(3).AddHours(14), true, "Courier");
    OpenBill Order(decimal qty) => new([new InvoiceLine(catalog.FindByCode(abItem)!, qty)], abClient.Name, abClient.Code, "", null, null, "", 0);
    decimal Value(OpenBill o) => o.Lines.Sum(l => l.LineTotal);
    InvoicePayment Money(decimal amount, string mode = "Cash") => new(DateTime.Now, amount, mode);
    decimal Liability() => store.FaPostings().Where(p => p.AccountName.StartsWith("Advance Booking A/c")).Sum(p => p.CreditAmount - p.DebitAmount);
    SetUpRecord Book(SetUpRecord? existing, OpenBill o, params InvoicePayment[] paid) =>
        store.SaveBooking(existing, o, Value(o), paid, abDelivery, drawer, DateTime.Now);
    string Declined(Action action) { try { action(); return ""; } catch (InvalidOperationException ex) { return ex.Message; } }
    var abStore = store.DefaultWarehouseOf(drawer.Location).Name;
    catalog.MoveStock(abItem, 20, abStore, DateTime.Now, "probe", "probe", "probe");
    books = Books(store);
    var (abCash, abStock, abOwed, abAhead) = (drawer.Cash, catalog.StockIn(abItem, abStore), Liability(), 10m);

    var abOrder = Order(4);
    MustRollBack("Save booking", store, "AccountEntries", () => Book(null, abOrder, Money(abAhead)));
    Check("Booking: more than the total is refused", Declined(() => Book(null, abOrder, Money(Value(abOrder) + 1))).Length > 0);
    var booking = Book(null, abOrder, Money(abAhead));
    var abNumber = booking.Text("Number");
    Check("Booking: the money is in the drawer, the stock untouched", drawer.Cash == abCash + abAhead && catalog.StockIn(abItem, abStore) == abStock);
    Check("Booking: owed on Advance Booking A/c", Liability() - abOwed == abAhead, $"{Liability() - abOwed}");
    MatchesRestart("Booking", store);
    var abReload = Load();
    var abStored = abReload.FindBooking(abNumber);
    Check("Booking: the order and delivery are kept", abStored is not null && abReload.BookingBill(abStored).Lines.Single().Quantity == 4
        && abReload.BookingBill(abStored).CustomerCode == abClient.Code && abStored.Text("DeliveryMode") == "Courier"
        && abStored.Date("DeliverByDate") == abDelivery.By && abReload.BookingTenders(abStored).Sum(t => t.Amount) == abAhead);

    var abLarger = Order(5);
    Book(booking, abLarger, Money(5, "Card"));
    booking = store.FindBooking(abNumber)!;
    Check("Booking edit: same number, money added", store.AdvanceBookings.Count(b => b.Text("Number") == abNumber) == 1
        && booking.Number("Amount") == abAhead + 5 && store.BookingBill(booking).Lines.Single().Quantity == 5);
    Check("Booking edit: a total below the advance is refused",
        Declined(() => store.SaveBooking(booking, Order(1), 1, [], abDelivery, drawer, DateTime.Now)).Length > 0);
    Check("Booking edit: liability follows", Liability() - abOwed == abAhead + 5, $"{Liability() - abOwed}");
    MatchesRestart("Booking edit", store);
    Check("Booking: the next number is kept", Load().NextNumber("advance_bookings", "", take: false) == store.NextNumber("advance_bookings", "", take: false));

    var abTotal = Value(abLarger);
    var abAdvance = booking.Number("Amount");
    SavedInvoice Invoiced() => store.InvoiceBooking(abNumber, () => store.SavePaidInvoice(InvoiceNo(), store.BookingBill(store.FindBooking(abNumber)!).Lines, 0,
        abClient.Name, drawer, DateTime.Now, "", [Money(abTotal - abAdvance), Money(abAdvance, StoreData.AdvanceBookingMode)], 0, false, "", true));
    MustRollBack("Invoice booking", store, "SetUpTableRows", () => Invoiced());
    var abTill = drawer.Cash;
    var abInvoice = Invoiced();
    booking = store.FindBooking(abNumber)!;
    Check("Booking to invoice: closed, with the invoice number", booking.Flag("IsClosed") && booking.Text("InvoiceNumber") == abInvoice.Number);
    Check("Booking to invoice: only the balance comes in, the stock goes out", drawer.Cash == abTill + abTotal - abAdvance
        && catalog.StockIn(abItem, abStore) == abStock - 5);
    Check("Booking to invoice: nothing left on Advance Booking A/c", Liability() == abOwed, $"{Liability() - abOwed}");
    Check("Booking to invoice: cannot be invoiced twice", Declined(() => Invoiced()).Length > 0);
    Check("Booking to invoice: the invoice cannot be edited", store.EditRefusal(abInvoice, drawer.Location) is not null);
    MatchesRestart("Booking to invoice", store);

    store.CancelInvoice(abInvoice);
    booking = store.FindBooking(abNumber)!;
    Check("Booking: cancelling its invoice reopens it", store.IsOpenBooking(booking) && booking.Text("InvoiceNumber") == ""
        && Liability() - abOwed == abAdvance);
    MatchesRestart("Booking reopened", store);

    var abDeleted = Invoiced();
    store.DeleteInvoice(abDeleted);
    booking = store.FindBooking(abNumber)!;
    Check("Booking: deleting its invoice reopens it", store.IsOpenBooking(booking) && Liability() - abOwed == abAdvance);
    MatchesRestart("Booking reopened by delete", store);

    MustRollBack("Cancel booking", store, "AccountEntries", () => store.CancelBooking(store.FindBooking(abNumber)!));
    var abRefundFrom = drawer.Cash;
    var abInCash = store.BookingTenders(booking).Where(t => t.Mode == "Cash").Sum(t => t.Amount);
    store.CancelBooking(store.FindBooking(abNumber)!);
    Check("Booking cancel: the advance goes back", drawer.Cash == abRefundFrom - abInCash && Liability() == abOwed);
    Check("Booking cancel: twice is refused", Declined(() => store.CancelBooking(store.FindBooking(abNumber)!)).Length > 0);
    MatchesRestart("Booking cancel", store);

    var abSecond = Book(null, Order(2), Money(1)).Text("Number");
    store.DeleteBooking(store.FindBooking(abSecond)!);
    Check("Booking delete: gone, money back", store.FindBooking(abSecond) is null && Liability() == abOwed);
    MatchesRestart("Booking delete", store);
}

// Item level sales executive (guide D128). Settings are only changed in memory.
{
    var people = store.Employees.Take(2).ToList();
    var (p1, p2) = (people[0].SalesCommissionPercent, people[1].SalesCommissionPercent);
    (people[0].SalesCommissionPercent, people[1].SalesCommissionPercent) = (2, 4);
    var twoLines = Bill().Concat(Bill()).ToList();
    twoLines[0].SalesExecutive = people[1].Name;
    var itemSale = store.SavePaidInvoice(store.PeekInvoiceNumber(store.Locations[0]), twoLines, 0, "", drawer, DateTime.Now, people[0].Name,
        [new InvoicePayment(DateTime.Now, twoLines.Sum(l => l.LineTotal), "Cash")], 0, false, "", true);
    decimal Share(int i, decimal percent) => Math.Round(itemSale.NetUnitPrice(i) * itemSale.Lines[i].Quantity * percent / 100m, 2, MidpointRounding.AwayFromZero);
    var itemKept = Load().FindInvoice(itemSale.Number)!;
    Check("Item executive: the line, its commission and the invoice's commission are kept",
        itemKept.Lines[0].SalesExecutive == people[1].Name && itemKept.Lines[0].SalesCommission == Share(0, 4)
        && itemKept.Lines[1].SalesExecutive == "" && itemKept.Lines[1].SalesCommission == 0 && itemKept.SalesCommission > 0,
        $"{itemKept.Lines[0].SalesExecutive} {itemKept.Lines[0].SalesCommission} {itemKept.SalesCommission}");
    foreach (var key in new[] { "inv.exec_item_panel", "inv.exec_invoice_level", "inv.exec_commission_items" }) store.Settings.Set(key, "True");
    MustRollBack("Change item executive", store, "InvoiceItems", () => store.ChangeItemSalesExecutive(itemSale, 1, people[1].Name));
    store.ChangeInvoiceSalesExecutive(itemSale, people[0].Name);
    itemKept = Load().FindInvoice(itemSale.Number)!;
    Check("Items without an executive only: the empty line takes the invoice's, the invoice earns nothing",
        itemKept.Lines[1].SalesExecutive == people[0].Name && itemKept.Lines[1].SalesCommission == Share(1, 2) && itemKept.SalesCommission == 0,
        $"{itemKept.Lines[1].SalesExecutive} {itemKept.Lines[1].SalesCommission} {itemKept.SalesCommission}");
    foreach (var key in new[] { "inv.exec_item_panel", "inv.exec_invoice_level", "inv.exec_commission_items" }) store.Settings.Set(key, "False");
    (people[0].SalesCommissionPercent, people[1].SalesCommissionPercent) = (p1, p2);
}

// A cash return pays off what the customer still owes first (guide D124).
{
    var d124Debtor = store.Customers.First(c => store.CustomerPending(c) == 0);
    var d124Credit = store.SaveInvoice(store.PeekInvoiceNumber(store.Locations[0]), Bill(), 0, d124Debtor.Name, drawer, "Credit", DateTime.Now);
    var d124Owed = d124Credit.PendingAmount;
    var d124CashBefore = drawer.Cash;
    SalesReturnRecord d124Draft() => new()
    {
        Number = store.PeekReturnNumber(store.Locations[0]), Date = DateTime.Now, Invoice = d124Credit,
        Items = [new ReturnedItem(d124Credit.Lines[0].Clone(), 0)], RefundMode = "Return Cash", CashRegister = drawer.Name,
        BusinessLocation = d124Credit.BusinessLocation, Customer = d124Debtor.Name, CustomerInfo = d124Debtor,
    };
    MustRollBack("Cash return against a debt", store, "SalesReturns", () => store.SaveReturn(d124Draft(), drawer));
    var d124Back = store.SaveReturn(d124Draft(), drawer);
    var d124PaidOff = Math.Min(d124Owed, d124Back.ReturnAmount);
    var d124Reread = Load();
    var d124RereadReturn = d124Reread.Returns.First(r => r.Number == d124Back.Number);
    Check("Cash return: pays off the debt, only the rest leaves the drawer",
        d124Back.PendingAdjusted == d124PaidOff && d124RereadReturn.PendingAdjusted == d124PaidOff
        && drawer.Cash == d124CashBefore - (d124Back.ReturnAmount - d124PaidOff) && d124Reread.FindInvoice(d124Credit.Number)!.PendingAmount == d124Owed - d124PaidOff,
        $"owed {d124Owed}, return {d124Back.ReturnAmount}, adjusted {d124Back.PendingAdjusted}, drawer {d124CashBefore} -> {drawer.Cash}");
    var d124Refused = false;
    try { store.DeleteInvoice(d124Credit); } catch (InvalidOperationException) { d124Refused = true; }
    Check("Cash return: the invoice it paid cannot be deleted first", d124Refused && store.FindInvoice(d124Credit.Number) is not null, "");
    store.DeleteReturn(d124Back);
    Check("Cash return deleted: the debt is back and so is the cash",
        drawer.Cash == d124CashBefore && Load().FindInvoice(d124Credit.Number)!.PendingAmount == d124Owed, $"{drawer.Cash} {d124Credit.PendingAmount}");
}

// A bank transfer refund leaves the picked account (guide D509).
{
    var account = store.Table("bank_accounts").FirstOrDefault(a => a.Text("BankAccountNumber").Length > 0)?.Text("BankAccountNumber") ?? "000";
    var byCheque = store.SaveReturn(new SalesReturnRecord
    {
        Number = store.PeekReturnNumber(store.Locations[0]), Date = DateTime.Now, Items = [new ReturnedItem(Bill()[0], -1)],
        RefundMode = "Issue Cheque", CashRegister = drawer.Name, BusinessLocation = store.Locations[0].ShopName,
        Warehouse = store.DefaultWarehouseOf(store.Locations[0]).Name, BankAccountNumber = account, ChequeNumber = "778899", ChequeDate = DateTime.Today,
    }, drawer);
    var chequeKept = Load().Returns.Single(r => r.Number == byCheque.Number);
    Check("Cheque return: the account and cheque are kept",
        chequeKept.BankAccountNumber == account && chequeKept.ChequeNumber == "778899" && chequeKept.ChequeDate == DateTime.Today);
}

// Offers on a bill (guides D318, D319, D347; the arithmetic of the original's 65.00 milk with 5 off the item and 10 off the bill).
{
    var offerLine = Bill()[0];
    offerLine.Quantity = 1;
    offerLine.UnitPrice = 65m;
    var offerSecond = Bill()[0];
    offerSecond.Quantity = 1;
    offerSecond.UnitPrice = 40m;
    SetUpRecord Offer(string name, string type, string tiers, decimal weight, params (string, object?)[] more)
    {
        var offer = new SetUpRecord("offers");
        offer["OfferName"] = name;
        offer["OfferType"] = type;
        offer["Tiers"] = tiers;
        offer["PreferenceWeightage"] = weight;
        offer["IsActive"] = true;
        foreach (var (key, value) in more) offer[key] = value;
        return offer;
    }
    var onItem = Offer("Probe item", OfferEngine.OnItem, "1|5|0", 1, ("OfferItems", new List<string> { offerLine.Product.Code }));
    var onBill = Offer("Probe bill", OfferEngine.OnInvoice, "30|10|0", 2);
    var place = store.Locations[0].ShopName;
    OfferEngine.Apply([offerLine], [onItem, onBill], DateTime.Now, place, null);
    Check("Offers: item and bill offers add up (65.00 gives 50.00)", offerLine.LineTotal == 50m && offerLine.OfferDiscount == 15m
        && offerLine.OfferName == "Probe item, Probe bill", $"{offerLine.LineTotal} {offerLine.OfferDiscount} {offerLine.OfferName}");
    offerLine.Discount = 3m;
    OfferEngine.Apply([offerLine], [onItem, onBill], DateTime.Now, place, null);
    Check("Offers: a hand discount stays beside the offer and is not counted twice",
        offerLine.ManualDiscount == 3m && offerLine.Discount == 18m && offerLine.Clone() is { Discount: 18m, ManualDiscount: 3m }, $"{offerLine.Discount}");
    offerLine.Discount = 0;
    var tenPercent = Offer("Probe ten", OfferEngine.OnCategory, "0|10|1", 3, ("OfferCategories", new List<string> { offerLine.Product.Category }));
    offerSecond = Bill()[0];
    offerSecond.Quantity = 2;
    offerSecond.UnitPrice = 40m;
    OfferEngine.Apply([offerSecond], [tenPercent], DateTime.Now, place, null);
    Check("Offers: percent off a category", offerSecond.OfferDiscount == 8m, $"{offerSecond.OfferDiscount}");
    var repeated = Offer("Probe repeat", OfferEngine.OnItem, "2|5|0", 1, ("OfferItems", new List<string> { offerSecond.Product.Code }), ("IsRepeatDiscountOnQuantity", true));
    offerSecond.Quantity = 5;
    OfferEngine.Apply([offerSecond], [repeated, tenPercent], DateTime.Now, place, null);
    Check("Offers: repeat on quantity, and a line takes only the first fitting offer", offerSecond.OfferDiscount == 10m && offerSecond.OfferName == "Probe repeat", $"{offerSecond.OfferDiscount} {offerSecond.OfferName}");
    OfferEngine.Apply([offerSecond], [Offer("Old", OfferEngine.OnInvoice, "0|10|0", 1, ("OfferEndDate", DateTime.Today.AddDays(-1)))], DateTime.Now, place, null);
    Check("Offers: an expired offer gives nothing and clears the old one", offerSecond.OfferDiscount == 0 && offerSecond.OfferName == "");

    OfferEngine.Apply([offerLine], [onItem, onBill], DateTime.Now, place, null);
    var offerSale = store.SaveInvoice(store.PeekInvoiceNumber(store.Locations[0]), [offerLine], 0, "", drawer, "Cash", DateTime.Now);
    var offerKept = Load().FindInvoice(offerSale.Number)!.Lines[0];
    Check("Offers: the saved line keeps what the offer gave", offerKept.Discount == 15m && offerKept.OfferDiscount == 15m && offerKept.ManualDiscount == 0 && offerKept.OfferName == offerLine.OfferName,
        $"{offerKept.Discount} {offerKept.OfferDiscount}");
}

// Buy X get Y and a free item on the bill amount (guides D316, D337).
{
    var free = Bill()[0];
    free.UnitPrice = 40m;
    var code = free.Product.Code;
    SetUpRecord FreeOffer(string type, params (string, object?)[] more)
    {
        var offer = new SetUpRecord("offers");
        offer["OfferName"] = type;
        offer["OfferType"] = type;
        offer["IsActive"] = true;
        foreach (var (key, value) in more) offer[key] = value;
        return offer;
    }
    var twoPlusOne = FreeOffer(OfferEngine.BuyGetFree, ("BuyItem", code), ("BuyQuantity", 2m), ("FreeItem", code), ("FreeQuantity", 1m));
    var place = store.Locations[0].ShopName;
    free.Quantity = 2;
    var due = OfferEngine.Apply([free], [twoPlusOne], DateTime.Now, place, null);
    Check("Buy 2 get 1: two pieces leave one free piece due", free.OfferDiscount == 0 && due is [{ Quantity: 1m }], $"{free.OfferDiscount}");
    free.Quantity = 7;
    due = OfferEngine.Apply([free], [twoPlusOne], DateTime.Now, place, null);
    Check("Buy 2 get 1: seven pieces give two free", free.OfferDiscount == 80m && due.Count == 0, $"{free.OfferDiscount}");
    var gift = new InvoiceLine(store.Catalog.All().First(p => p.Code != code && p.Price > 0), 1);
    var onAmount = FreeOffer(OfferEngine.FreeOnInvoice, ("InvoiceTotal", 100m), ("FreeItem", gift.Product.Code), ("FreeQuantity", 1m));
    free.Quantity = 3;
    due = OfferEngine.Apply([free, gift], [onAmount], DateTime.Now, place, null);
    Check("Free item on 100: the scanned item is free", gift.LineTotal == 0 && free.OfferDiscount == 0 && due.Count == 0, $"{gift.LineTotal} {free.OfferDiscount}");
    due = OfferEngine.Apply([free], [onAmount], DateTime.Now, place, null);
    Check("Free item on 100: not scanned yet, so due", due is [{ Quantity: 1m }]);
    free.Quantity = 2;
    due = OfferEngine.Apply([free, gift], [onAmount], DateTime.Now, place, null);
    Check("Free item on 100: below the amount the item is charged", gift.OfferDiscount == 0 && due.Count == 0);
}

// Export and upload of a manual price list (guide D364).
{
    var list = new SetUpRecord("price_lists");
    list["Name"] = "Probe prices";
    list["IsFixedMarginPercentage"] = false;
    list["CustomerGroup"] = "";
    store.Table("price_lists").Add(list);
    var two = store.Catalog.All().Where(p => p.Barcode.Length > 0 && p.Price > 10 && p.Mrp >= p.Price).Take(3).ToList();
    var file = Path.Combine(Path.GetTempPath(), "probe-prices.xlsx");
    ItemImport.WritePriceList(file, [(two[0], two[0].Price - 1, two[0].Mrp), (two[1], two[1].Price, two[1].Mrp), (two[2], two[2].Mrp + 5, two[2].Mrp)]);
    var errors = new List<string>();
    var rows = ItemImport.ReadPriceList(store.Catalog, file, errors);
    File.Delete(file);
    var pricesSaved = store.UploadPriceList(list, rows);
    var pricesKept = Load().Table("price_lists").First(l => l.Text("Name") == "Probe prices").Raw("Items") as Dictionary<string, decimal>;
    Check("Price list upload: changed price kept, untouched item left off, price above MRP refused",
        pricesSaved == 1 && errors.Count == 1 && pricesKept is { Count: 1 } && pricesKept[two[0].Code] == two[0].Price - 1,
        $"saved {pricesSaved}, errors {string.Join(" / ", errors)}");
}

// Loyalty redemption survives a restart, and store credit paid out in cash (guides D233, D235).
{
    var loyal = store.Customers.First(c => c.Name != "");
    if (!loyal.IsLoyaltyEnrolled) loyal.IsLoyaltyEnrolled = true;
    store.RefreshLoyaltyPoints(loyal);
    var pointsBefore = loyal.LoyaltyPoints;
    store.AdjustLoyaltyPoints(loyal, 5000, "probe", DateTime.Now);
    var creditBefore = loyal.StoreCredit;
    MustRollBack("Redeem loyalty points", store, "AccountEntries", () => store.RedeemLoyaltyPoints(loyal, 2000, DateTime.Now));
    var got = store.RedeemLoyaltyPoints(loyal, 2000, DateTime.Now);
    var loyalAgain = Load().Customers.First(c => c.Code == loyal.Code);
    Check("Loyalty: redeemed points stay redeemed after a restart",
        loyalAgain.LoyaltyPoints == pointsBefore + 3000 && loyalAgain.StoreCredit == creditBefore + got,
        $"{pointsBefore} -> {loyalAgain.LoyaltyPoints}, credit {loyalAgain.StoreCredit}");
    var cashInDrawer = drawer.Cash;
    var paidOut = Math.Min(got, drawer.Cash);
    var voucher = store.ConvertStoreCredit(loyal, paidOut, drawer, DateTime.Now);
    Check("Store credit to cash: credit and drawer both down", Load().Customers.First(c => c.Code == loyal.Code).StoreCredit == creditBefore + got - paidOut
        && drawer.Cash == cashInDrawer - paidOut, $"{cashInDrawer} -> {drawer.Cash}");
    store.DeleteCashPayment(voucher);
    Check("Store credit to cash deleted: both come back", Load().Customers.First(c => c.Code == loyal.Code).StoreCredit == creditBefore + got && drawer.Cash == cashInDrawer);
}

// Upload Customers (guides D085, D086, D113).
{
    var csv = Path.Combine(Path.GetTempPath(), "probe-customers.csv");
    var known = store.Customers[0];
    var (knownName, knownCity) = (known.Name, known.City);
    File.WriteAllText(csv, "CUSTOMERCODE,FIRSTNAME,LASTNAME,CUSTOMERGROUP,ISENROLLEDFORLOYALTY,LOYALTYPOINTSOPENINGBALANCE,CITY\n"
        + ",Probe,Imported,,1,250,Kandy\n"
        + $"{known.Code},,,,,,Galle\n"
        + $"{known.Code},Renamed,,NoSuchGroup,,,Jaffna\n"
        + ",,,,,,Matara\n");
    var bad = new List<string>();
    var uploadRows = ItemImport.Read(csv, out _);
    var counts = store.ImportCustomers(uploadRows, _ => { }, bad.Add);
    var made = Load().Customers.SingleOrDefault(c => c.Name == "Probe Imported");
    Check("Customer upload: adds with a new code and opening points, updates by code",
        counts == (1, 1) && made is { City: "Kandy", LoyaltyPoints: 250 } && Load().Customers.First(c => c.Code == known.Code) is { City: "Galle" } k && k.Name == knownName,
        $"{counts} {made?.LoyaltyPoints} {string.Join(" / ", bad)}");
    Check("Customer upload: a bad row changes nothing", bad.Count == 2 && known.Name == knownName && known.City == "Galle", $"{bad.Count} {known.Name} {known.City}");
    store.ImportCustomers([new Dictionary<string, string> { ["customercode"] = made!.Code, ["loyaltypointsopeningbalance"] = "250" }], _ => { }, bad.Add);
    Check("Customer upload: opening points are given once", Load().Customers.First(c => c.Code == made.Code).LoyaltyPoints == 250);
    var book = Path.Combine(Path.GetTempPath(), "probe-customers.xlsx");
    ItemImport.WriteCustomerList(book, store.Customers);
    var exportedAgain = store.ImportCustomers(ItemImport.Read(book, out _), _ => { }, bad.Add);
    Check("Customer upload: the exported file uploads back", exportedAgain.Added == 0 && exportedAgain.Updated > 0, $"{exportedAgain} {string.Join(" / ", bad.Skip(2).Take(3))}");
    File.Delete(csv);
    File.Delete(book);
}

// Shift numbers to fill the missing ones (guide D520). Last: the store in memory is stale afterwards.
{
    var shiftStore = Load();
    var stem = shiftStore.Locations[0].DocumentPrefix + "-I";
    var far = (From: DateTime.Today.AddYears(-5), To: DateTime.Today.AddDays(1));
    int NumberOf(string n) => int.TryParse(n[stem.Length..], out var v) ? v : 0;
    var before = shiftStore.MissingInvoiceNumbers(stem);
    Check("Shift numbers: there are gaps to fill", before.Count > 0, before.Count.ToString());
    var one = shiftStore.PlanInvoiceShift(stem, NumberOf(before[0]), up: false, far.From, far.To);
    Check("Shift selected down: the run above starts at the missing number", one.Count > 0 && one[0].New == before[0] && NumberOf(one[0].Old) > NumberOf(before[0]));
    var oldNumber = one[0].Old;
    var shiftedFrom = shiftStore.FindInvoice(oldNumber)!;
    var (movedTotal, movedLines, movedPayments) = (shiftedFrom.Total, shiftedFrom.Lines.Count, shiftedFrom.Payments.Count);
    var shiftRows = string.Join("|", Tables().Split('\n').Where(t => !t.StartsWith("DocumentNumberSeries") && !t.StartsWith("SetUpTableRows")).Select(t => t.Split(':')[0]));
    var all = shiftStore.PlanInvoiceShift(stem, null, up: false, far.From, far.To);
    shiftStore.ShiftInvoiceNumbers(all, up: false);
    var shiftAfter = Load();
    Check("Shift all down: no gap is left", shiftAfter.MissingInvoiceNumbers(stem).Count == 0, string.Join(",", shiftAfter.MissingInvoiceNumbers(stem)));
    var shiftRowsNow = string.Join("|", Tables().Split('\n').Where(t => !t.StartsWith("DocumentNumberSeries") && !t.StartsWith("SetUpTableRows")).Select(t => t.Split(':')[0])); Check("Shift all down: no row is lost", shiftRows == shiftRowsNow, string.Join(" ", shiftRows.Split('|').Except(shiftRowsNow.Split('|'))) + " now " + string.Join(" ", shiftRowsNow.Split('|').Except(shiftRows.Split('|'))));
    Check("Shift all down: every delivery row names a saved invoice it belongs to", shiftAfter.Table("deliveries").Where(r => all.Any(m => m.Old == r.Text("InvNumber") && all.All(x => x.New != m.Old))).Any() == false);
    var shiftedTo = all.First(m => m.Old == oldNumber).New;
    var shiftedKept = shiftAfter.FindInvoice(shiftedTo)!;
    Check("Shift all down: the invoice keeps its content and remembers its old number",
        (shiftedKept.Total, shiftedKept.Lines.Count, shiftedKept.Payments.Count, shiftedKept.ReferenceNumber) == (movedTotal, movedLines, movedPayments, oldNumber), $"{shiftedKept.ReferenceNumber} {shiftedKept.Total}");
    var highest = shiftAfter.Invoices.Where(i => i.Number.StartsWith(stem)).Max(i => NumberOf(i.Number));
    Check("Shift all down: the next invoice follows the last one", NumberOf(shiftAfter.PeekInvoiceNumber(shiftAfter.Locations[0])) == highest + 1, shiftAfter.PeekInvoiceNumber(shiftAfter.Locations[0]));
}

Console.WriteLine(failures == 0 ? "ALL PASS" : $"{failures} FAILED");
return failures == 0 ? 0 : 1;
