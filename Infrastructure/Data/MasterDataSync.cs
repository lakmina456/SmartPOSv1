using SmartPOSv1.Infrastructure.Data.Repositories;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// Phase 3 slices 2–13: push in-memory masters into an empty DB, or pull DB masters into StoreData.
/// </summary>
public static class MasterDataSync
{
    public static void Sync(DatabaseSession session, StoreData store)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(store);
        SyncAsync(session, store).GetAwaiter().GetResult();
    }

    public static async Task SyncAsync(DatabaseSession session, StoreData store, CancellationToken cancellationToken = default)
    {
        var users = session.Users;
        var registers = session.Registers;
        var items = session.Items;
        var customers = session.Customers;
        var invoices = session.Invoices;
        var cash = session.Cash;
        var salesReturns = session.SalesReturns;
        var purchases = session.Purchases;
        var stock = session.Stock;
        var receivedPayments = session.ReceivedPayments;
        var reports = session.Reports;
        var setupMisc = session.SetupMisc;

        // Seed StoreData already ran invoice/tender effects on registers. Capture before a location pull
        // overwrites cash with possibly stale dbo.CashRegisters rows (pre–slice 7).
        var seedRegisterMoney = CaptureRegisterMoney(store);
        var cashDataExists = await cash.HasAnyCashDataAsync(cancellationToken).ConfigureAwait(false);

        if (!await registers.HasAnyLocationsAsync(cancellationToken).ConfigureAwait(false))
        {
            await registers.ReplaceAllAsync(store.Locations, store.Warehouses, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var (locations, warehouses) = await registers.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            ApplyLocations(store, locations, warehouses);
            if (!cashDataExists)
                RestoreRegisterMoney(store, seedRegisterMoney);
        }

        if (!await users.HasAnyEmployeesAsync(cancellationToken).ConfigureAwait(false))
        {
            await users.ReplaceAllAsync(store.LoginGroups, store.Employees, store.Logins, store.AccessRights, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (groups, employees, logins, rights) =
                await users.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            ApplyUsers(store, groups, employees, logins, rights);
        }

        if (!await items.HasAnyItemsAsync(cancellationToken).ConfigureAwait(false))
        {
            await items.ReplaceAllAsync(store.Catalog.CaptureSnapshot(), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var snapshot = await items.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            store.Catalog.ApplySnapshot(snapshot);
        }

        if (!await customers.HasAnyCustomersAsync(cancellationToken).ConfigureAwait(false))
        {
            await customers.ReplaceAllAsync(store.CustomerGroups, store.Customers, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var (groups, loaded) = await customers.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            ApplyCustomers(store, groups, loaded);
        }

        store.LoadOpenBill(await invoices.LoadOpenBillAsync(Environment.MachineName, cancellationToken).ConfigureAwait(false));

        if (!await invoices.HasAnyDocumentsAsync(cancellationToken).ConfigureAwait(false))
        {
            await invoices.ReplaceAllAsync(store.Invoices, store.Estimates, store.HeldInvoices, cancellationToken)
                .ConfigureAwait(false);
            var prefix = store.Locations.Count > 0 ? store.Locations[0].DocumentPrefix : "SP";
            await invoices.SyncDocumentSeriesAsync(prefix, store.NextInvoiceNumber, store.NextEstimateNumber, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var snapshot = await invoices.LoadAllAsync(store.Catalog, cancellationToken).ConfigureAwait(false);
            ApplySales(store, snapshot);
        }

        if (!cashDataExists)
        {
            var slipRows = store.Locations.SelectMany(l => l.Registers)
                .SelectMany(r => r.CardSlips.Select(s => (r.Name, s)));
            var allRegisters = store.Locations.SelectMany(l => l.Registers).ToList();
            await cash.ReplaceAllAsync(store.CashTransfers, slipRows, allRegisters, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (transfers, slips) = await cash.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            ApplyCash(store, transfers, slips);
        }

        // Returns after sales so InvoiceNumber can rebind to loaded invoices.
        if (!await salesReturns.HasAnyReturnsAsync(cancellationToken).ConfigureAwait(false))
        {
            await salesReturns.ReplaceAllAsync(store.Returns, cancellationToken).ConfigureAwait(false);
            var prefix = store.Locations.Count > 0 ? store.Locations[0].DocumentPrefix : "SP";
            await salesReturns.SyncReturnSeriesAsync(prefix, store.NextReturnNumber, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (loaded, nextReturn) = await salesReturns
                .LoadAllAsync(store.Catalog, store.Invoices, store.Customers, cancellationToken).ConfigureAwait(false);
            ApplyReturns(store, loaded, nextReturn);
        }

        // Purchases after items (line products) and cash (register money already settled in seed).
        if (!await purchases.HasAnyPurchaseDataAsync(cancellationToken).ConfigureAwait(false))
        {
            await purchases.ReplaceAllAsync(store.Suppliers, store.Grns, store.SupplierPayments, cancellationToken)
                .ConfigureAwait(false);
            var prefix = store.Locations.Count > 0 ? store.Locations[0].DocumentPrefix : "SP";
            await purchases.SyncPurchaseSeriesAsync(prefix, store.NextGrnNumber, store.NextSupplierPaymentNumber, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (suppliers, grns, payments, nextGrn, nextPay) = await purchases
                .LoadAllAsync(store.Catalog, cancellationToken).ConfigureAwait(false);
            ApplyPurchases(store, suppliers, grns, payments, nextGrn, nextPay);
        }

        // Stock ledger after masters that seed movements (sales/GRN/returns) so first push includes the sample ledger.
        if (!await stock.HasAnyStockDataAsync(cancellationToken).ConfigureAwait(false))
        {
            await stock.ReplaceAllAsync(store.StockDocuments, store.Catalog.StockMoves, cancellationToken)
                .ConfigureAwait(false);
            var prefix = store.Locations.Count > 0 ? store.Locations[0].DocumentPrefix : "SP";
            await stock.SyncStockSeriesAsync(prefix, store.NextStockTransferNumber, store.NextStockCorrectionNumber, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (documents, moves, nextTransfer, nextCorrection) = await stock
                .LoadAllAsync(store.Catalog, cancellationToken).ConfigureAwait(false);
            ApplyStock(store, documents, moves, nextTransfer, nextCorrection);
        }

        // Receive payments after sales/customers/registers so allocations and drawers rebind.
        if (!await receivedPayments.HasAnyReceiptsAsync(cancellationToken).ConfigureAwait(false))
        {
            await receivedPayments.ReplaceAllAsync(store.Receipts, cancellationToken).ConfigureAwait(false);
            var prefix = store.Locations.Count > 0 ? store.Locations[0].DocumentPrefix : "SP";
            await receivedPayments.SyncReceiptSeriesAsync(prefix, store.NextReceiptNumber, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (loaded, nextReceipt) = await receivedPayments
                .LoadAllAsync(store.Customers, store.Invoices, store.Locations, cancellationToken).ConfigureAwait(false);
            ApplyReceipts(store, loaded, nextReceipt);
        }

        if (!await reports.HasAnyReportDataAsync(cancellationToken).ConfigureAwait(false))
        {
            await reports.ReplaceAllAsync(store.Reports.Groups, store.Reports.Reports, store.StickerSheets, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var (groups, defs, stickers) = await reports.LoadAllAsync(store.Catalog, cancellationToken).ConfigureAwait(false);
            ApplyReports(store, groups, defs, stickers);
        }

        var printerSettings = session.PrinterSettings;
        var printerSettingsStored = await printerSettings.HasAnyAsync(cancellationToken).ConfigureAwait(false);
        if (printerSettingsStored)
        {
            var (settings, additional) = await printerSettings.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            store.ApplyPrinterSettings(settings, additional);
        }
        if (store.EnsurePrinterSettings() || !printerSettingsStored)
            await printerSettings.ReplaceAllAsync(store.PrinterSettings, store.AdditionalReceiptPrinters, store.PrinterAssignments(),
                cancellationToken).ConfigureAwait(false);

        if (!await setupMisc.HasAnySetupMiscAsync(cancellationToken).ConfigureAwait(false))
        {
            await setupMisc.ReplaceAllAsync(store.CaptureSetupMiscSnapshot(), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var snapshot = await setupMisc.LoadAllAsync(cancellationToken).ConfigureAwait(false);
            store.ApplySetupMiscSnapshot(snapshot);
        }

        // After the Set-Up tables, which hold the number series of the plain list page of earlier versions.
        var (purchaseReturns, nextPurchaseReturn) = await session.PurchaseReturns
            .LoadAllAsync(store.Catalog, store.Suppliers, cancellationToken).ConfigureAwait(false);
        store.LoadPurchaseReturns(purchaseReturns, nextPurchaseReturn);

        // After every document and the Set-Up tables: a document without stored account entries is posted here.
        store.LoadAccountEntries(await session.Accounts.LoadAllAsync(cancellationToken).ConfigureAwait(false));

        // Last: the points come from the invoices and from the loyalty settings, which are Set-Up rows.
        store.RefreshLoyaltyPoints();
    }

    private static void ApplyReturns(StoreData store, IReadOnlyList<SalesReturnRecord> returns, int nextReturnNumber)
    {
        store.Returns.Clear();
        store.Returns.AddRange(returns);
        store.SetReturnSeries(nextReturnNumber);
        // Returned quantities already live on InvoiceItems from the sales load — do not RecordReturn again.
    }

    private static void ApplyPurchases(
        StoreData store,
        IReadOnlyList<Supplier> suppliers,
        IReadOnlyList<Grn> grns,
        IReadOnlyList<SupplierPayment> payments,
        int nextGrn,
        int nextPayment)
    {
        store.Suppliers.Clear();
        store.Suppliers.AddRange(suppliers);
        store.Grns.Clear();
        store.Grns.AddRange(grns);
        store.SupplierPayments.Clear();
        store.SupplierPayments.AddRange(payments);
        store.SetPurchaseSeries(nextGrn, nextPayment);
        // Seed stock already includes historical GRN effects — do not ReceiveStock again on pull.
    }

    private static void ApplyStock(
        StoreData store,
        IReadOnlyList<StockDocument> documents,
        IReadOnlyList<StockMove> moves,
        int nextTransfer,
        int nextCorrection)
    {
        store.StockDocuments.Clear();
        store.StockDocuments.AddRange(documents);
        store.Catalog.StockMoves.Clear();
        store.Catalog.StockMoves.AddRange(moves);
        store.SetStockSeries(nextTransfer, nextCorrection);
        // Product.Stock / batches already come from the Items pull — do not re-apply MoveStock.
    }

    private static void ApplyReceipts(StoreData store, IReadOnlyList<CustomerReceipt> receipts, int nextReceipt)
    {
        store.Receipts.Clear();
        store.Receipts.AddRange(receipts);
        store.SetReceiptSeries(nextReceipt);
        // Invoice payments / register / customer balances already come from earlier pulls — do not re-ApplyTender.
    }

    private static void ApplyReports(
        StoreData store,
        IReadOnlyList<ReportGroup> groups,
        IReadOnlyList<ReportDefinition> reports,
        IReadOnlyList<StickerSheetSetting> stickers)
    {
        store.Reports.Groups.Clear();
        store.Reports.Groups.AddRange(groups);
        store.Reports.Reports.Clear();
        store.Reports.Reports.AddRange(reports);
        store.StickerSheets.Clear();
        store.StickerSheets.AddRange(stickers);
    }

    private static Dictionary<string, RegisterMoney> CaptureRegisterMoney(StoreData store)
    {
        var map = new Dictionary<string, RegisterMoney>(StringComparer.OrdinalIgnoreCase);
        foreach (var register in store.Locations.SelectMany(l => l.Registers))
        {
            map[register.Name] = new RegisterMoney(
                register.Cash, register.ChequeCount, register.ChequeAmount, register.FoodCouponAmount,
                register.CardSlips.Select(s => new CardSlip(s.ApprovalNumber, s.Date, s.Amount)).ToList());
        }
        return map;
    }

    private static void RestoreRegisterMoney(StoreData store, Dictionary<string, RegisterMoney> captured)
    {
        foreach (var register in store.Locations.SelectMany(l => l.Registers))
        {
            if (!captured.TryGetValue(register.Name, out var money)) continue;
            register.Cash = money.Cash;
            register.ChequeCount = money.ChequeCount;
            register.ChequeAmount = money.ChequeAmount;
            register.FoodCouponAmount = money.FoodCouponAmount;
            register.CardSlips.Clear();
            register.CardSlips.AddRange(money.Slips);
        }
    }

    private static void ApplyCash(
        StoreData store,
        IReadOnlyList<CashTransferRecord> transfers,
        IReadOnlyDictionary<string, IReadOnlyList<CardSlip>> slipsByRegister)
    {
        store.CashTransfers.Clear();
        store.CashTransfers.AddRange(transfers);
        store.ContinueTransferNumbers();
        foreach (var register in store.Locations.SelectMany(l => l.Registers))
        {
            register.CardSlips.Clear();
            if (slipsByRegister.TryGetValue(register.Name, out var slips))
                register.CardSlips.AddRange(slips);
        }
    }

    private sealed record RegisterMoney(
        decimal Cash, int ChequeCount, decimal ChequeAmount, decimal FoodCouponAmount, List<CardSlip> Slips);

    private static void ApplyLocations(StoreData store, IReadOnlyList<BusinessLocation> locations, IReadOnlyList<Warehouse> warehouses)
    {
        if (locations.Count == 0) return;

        // Keep register object identity for invoices that already reference seed registers by rebuilding
        // locations first, then re-point any cash-register references used by the session through names.
        store.Locations.Clear();
        store.Locations.AddRange(locations);
        store.Warehouses.Clear();
        store.Warehouses.AddRange(warehouses);
        // Every location needs its stock correction warehouse; a database without the row could not open Stock Correction.
        foreach (var location in locations.Where(l => !warehouses.Any(w => w.Location == l && w.IsUsedForStockCorrection)))
            store.Warehouses.Add(new Warehouse { Name = location.ShopName + "-Stock Correction", Location = location, IsUsedForStockCorrection = true });
        if (store.Locations.Count > 0)
            store.Catalog.DefaultWarehouse = store.Locations[0].DefaultWarehouse.Length > 0
                ? store.Locations[0].DefaultWarehouse
                : store.Locations[0].ShopName;
    }

    private static void ApplyUsers(
        StoreData store,
        IReadOnlyList<string> groups,
        IReadOnlyList<Models.Employee> employees,
        IReadOnlyList<Models.LoginAccount> logins,
        IReadOnlyList<Models.AccessRight> rights)
    {
        if (groups.Count > 0)
        {
            store.LoginGroups.Clear();
            store.LoginGroups.AddRange(groups);
        }
        store.Employees.Clear();
        store.Employees.AddRange(employees);
        store.Logins.Clear();
        store.Logins.AddRange(logins);
        store.AccessRights.Clear();
        store.AccessRights.AddRange(rights);
    }

    private static void ApplyCustomers(
        StoreData store,
        IReadOnlyList<CustomerGroup> groups,
        IReadOnlyList<Customer> customers)
    {
        if (groups.Count > 0)
        {
            store.CustomerGroups.Clear();
            store.CustomerGroups.AddRange(groups);
        }
        if (customers.Count == 0) return;

        store.Customers.Clear();
        store.Customers.AddRange(customers);

        // Seed invoices / returns / estimates still hold the old Customer instances — re-point by code or name.
        Customer? Resolve(Customer? old)
        {
            if (old is null) return null;
            return store.Customers.FirstOrDefault(c => c.Code.Equals(old.Code, StringComparison.OrdinalIgnoreCase))
                   ?? store.Customers.FirstOrDefault(c => c.Name.Equals(old.Name, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var invoice in store.Invoices)
            if (invoice.CustomerInfo is { } known)
                invoice.RebindCustomer(Resolve(known));
        foreach (var estimate in store.Estimates)
            if (estimate.CustomerInfo is { } known)
                estimate.RebindCustomer(Resolve(known));
        foreach (var ret in store.Returns)
            if (ret.CustomerInfo is { } known)
                ret.RebindCustomer(Resolve(known));

        store.RefreshLoyaltyPoints();
    }

    private static void ApplySales(StoreData store, SalesDocumentSnapshot snapshot)
    {
        var oldByNumber = store.Invoices.ToDictionary(i => i.Number, StringComparer.OrdinalIgnoreCase);

        store.Invoices.Clear();
        store.Invoices.AddRange(snapshot.Invoices);
        store.Estimates.Clear();
        store.Estimates.AddRange(snapshot.Estimates);
        store.HeldInvoices.Clear();
        store.HeldInvoices.AddRange(snapshot.Held);
        store.SetDocumentSeries(snapshot.NextInvoiceNumber, snapshot.NextEstimateNumber);

        foreach (var invoice in store.Invoices)
        {
            if (invoice.Customer.Length == 0) continue;
            invoice.RebindCustomer(store.FindCustomer(invoice.Customer));
        }
        foreach (var estimate in store.Estimates)
        {
            if (estimate.Customer.Length == 0) continue;
            estimate.RebindCustomer(store.FindCustomer(estimate.Customer));
        }

        foreach (var ret in store.Returns)
        {
            if (ret.Invoice is { } old && oldByNumber.ContainsKey(old.Number))
            {
                var fresh = store.Invoices.FirstOrDefault(i => i.Number.Equals(old.Number, StringComparison.OrdinalIgnoreCase));
                ret.RebindInvoice(fresh);
            }
            if (ret.CustomerInfo is not null || ret.Customer.Length > 0)
                ret.RebindCustomer(store.FindCustomer(ret.CustomerInfo?.Name ?? ret.Customer));
        }
    }
}
