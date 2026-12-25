// Checks that a purchase or sales document is saved whole or not at all. Runs only on a COPY of the SmartPOS database:
//   dotnet run --project tools/posting-probe -- <copy database name>
// Each check compares three things: the store in memory, the tables, and a second store loaded from the tables (a restart).
using System.Globalization;
using Microsoft.Data.SqlClient;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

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
                 "SupplierPaymentAllocations", "Suppliers", "CashRegisters", "CreditCardSlips", "DocumentNumberSeries",
                 "SalesInvoices", "InvoiceItems", "InvoicePayments", "Customers", "SetUpTableRows" })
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
        $"item {p.Code} {p.Stock:0.####} {p.Cost:0.####} {p.LastPurchasePrice:0.####} {p.Price:0.####} {p.Mrp:0.####} " +
        string.Join(";", s.Catalog.BatchesOf(p).Select(b => $"{b.BatchNo}/{b.Stock:0.####}").Order())));
    lines.AddRange(s.Catalog.StockMoves.Select(m => $"move {m.ItemCode} {m.Quantity:0.####} {m.Narration} {m.DocumentNumber}").Order());
    lines.AddRange(s.Grns.Select(g => $"grn {g.Number} {g.Status} {g.PaidAmount:0.##} {g.GrandTotal:0.##} {g.CashRegister} {g.SupplierName} {g.Lines.Count}").Order());
    lines.AddRange(s.SupplierPayments.Select(p => $"pay {p.Number} {p.Amount:0.##} {p.Mode} {p.CashRegister} {p.AdvanceAmount:0.##} " +
        string.Join(";", p.Allocations.Select(a => $"{a.GrnNumber}/{a.Amount:0.##}"))).Order());
    lines.AddRange(s.Suppliers.Select(x => $"supplier {x.Code} {x.AdvanceAmount:0.##} {x.OtherPendingAmount:0.##}").Order());
    lines.AddRange(s.Locations.SelectMany(l => l.Registers).Select(r => $"register {r.Name} {r.Cash:0.##} {r.CardSlips.Count}").Order());
    lines.AddRange(s.Invoices.Select(i => $"invoice {i.Number} {i.Total:0.##} {i.RoundOff:0.##} {i.Customer} {i.IsCanceled} {i.IsDelivered} " +
        string.Join(";", i.Lines.Select((l, n) => $"{l.Product.Code}/{l.Quantity:0.###}/{i.ReturnedQuantity(n):0.###}")) + " " +
        string.Join(";", i.Payments.Select(p => $"{p.Mode}/{p.Amount:0.##}/{p.InRegister}"))).Order());
    lines.AddRange(s.Estimates.Select(e => $"estimate {e.Number} {e.Total:0.##}").Order());
    lines.AddRange(s.HeldInvoices.Select(h => $"held {h.HoldKey} {h.ItemCount}").Order());
    lines.AddRange(s.Customers.Select(c => $"customer {c.Code} {c.StoreCredit:0.##} {c.AdvanceAmount:0.##} {c.LoyaltyPoints:0.##}").Order());
    foreach (var t in new[] { StoreData.HiddenTables.GiftCards, StoreData.HiddenTables.GiftCardHistory, StoreData.HiddenTables.Coupons, StoreData.HiddenTables.CouponUsage })
        lines.AddRange(s.HiddenTable(t).Select(x => $"{t} " + string.Join(";", x.Keys.Order().Select(k => $"{k}={x.Text(k)}"))).Order());
    if (counters) lines.Add($"next {s.NextGrnNumber} {s.NextSupplierPaymentNumber} {s.NextInvoiceNumber} {s.NextEstimateNumber}");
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

void MatchesRestart(string name, StoreData s) => Same($"{name}: same after a restart", Memory(s), Memory(Load()));

var untouched = Tables();
var store = Load();
Same("Loading the store writes nothing", untouched, Tables());
var catalog = store.Catalog;
var drawer = store.Locations[0].Registers[0];
var second = store.Locations.SelectMany(l => l.Registers).FirstOrDefault(r => r != drawer);
if (second is null)
{
    second = store.AddCashRegister(store.Locations[0], "98", "Probe Drawer", "PB", "", false);
    store.PersistLocations();
}
if (drawer.Cash < 50000) drawer.Cash = 50000;
if (second.Cash < 50000) second.Cash = 50000;
store.PersistRegisterState(drawer);
store.PersistRegisterState(second);
var batchItem = catalog.AllForManager().FirstOrDefault(catalog.IsBatchItem)?.Code ?? "T00081";
(string, decimal)[] lines = [("T00071", 5), ("T00076", 3), (batchItem, 4)];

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
MustRollBack("Change customer", store, "SalesInvoices", () => store.ChangeInvoiceCustomer(onCredit, other));
store.ChangeInvoiceCustomer(onCredit, other);
MatchesRestart("Change customer", store);

var coupon = store.HiddenTable(StoreData.HiddenTables.Coupons).First(c => c.Text("CouponStatus") == "Active").Text("CouponNumber");
SavedInvoice WithCoupon() => store.SaveInvoice(InvoiceNo(), Bill(), 0, "", drawer, "Cash", DateTime.Now, coupon: new CouponUse(coupon, 5));
foreach (var table in new[] { "SetUpTableRows", "CashRegisters", "DocumentNumberSeries" })
    MustRollBack("Sale with a coupon", store, table, () => WithCoupon());
WithCoupon();
Check("Sale with a coupon: one use counted", store.CouponUsage(store.FindCoupon(coupon)!).Count == 1);
MatchesRestart("Sale with a coupon", store);
MustRollBack("Pay Now", store, "SetUpTableRows", () => PayNow());

var bill = store.HoldInvoice(Bill(), buyer.Name, "", drawer.Name, null);
MatchesRestart("Hold invoice", store);
MustRollBack("Hold invoice", store, "InvoiceItems", () => store.HoldInvoice(Bill(), "", "", drawer.Name, null));
store.RemoveHeldInvoice(bill);
MatchesRestart("Pick held invoice", store);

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

Console.WriteLine(failures == 0 ? "ALL PASS" : $"{failures} FAILED");
return failures == 0 ? 0 : 1;
