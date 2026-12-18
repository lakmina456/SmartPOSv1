using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

var options = ConnectionConfigStore.Load();
if (!options.Enabled)
{
    Console.WriteLine("connection.json Enabled=false — nothing to sync.");
    return 2;
}

var session = DatabaseSession.TryAttach(options)
    ?? throw new InvalidOperationException("TryAttach returned null.");
Console.WriteLine($"SchemaVersion={session.SchemaVersion}");

var store = new StoreData(new ProductCatalog());
MasterDataSync.Sync(session, store);

var hasItems = await session.Items.HasAnyItemsAsync();
Console.WriteLine($"HasItems={hasItems}");
Console.WriteLine($"CatalogCount={store.Catalog.AllForManager().Count}");
Console.WriteLine($"Categories={store.Catalog.ItemCategories.Count}");
Console.WriteLine($"Taxes={TaxCatalog.All.Count}");
Console.WriteLine($"Locations={store.Locations.Count}");
Console.WriteLine($"Employees={store.Employees.Count}");
Console.WriteLine($"Customers={store.Customers.Count}");
Console.WriteLine($"CustomerGroups={store.CustomerGroups.Count}");
Console.WriteLine($"Invoices={store.Invoices.Count}");
Console.WriteLine($"Estimates={store.Estimates.Count}");
Console.WriteLine($"Held={store.HeldInvoices.Count}");
Console.WriteLine($"NextInvoice={store.NextInvoiceNumber}");
Console.WriteLine($"CashTransfers={store.CashTransfers.Count}");
var slips = store.Locations.SelectMany(l => l.Registers).Sum(r => r.CardSlips.Count);
Console.WriteLine($"CardSlips={slips}");
var cash = store.Locations.SelectMany(l => l.Registers).Sum(r => r.Cash);
Console.WriteLine($"RegisterCashTotal={cash:0.##}");
Console.WriteLine($"Returns={store.Returns.Count}");
Console.WriteLine($"NextReturn={store.NextReturnNumber}");
Console.WriteLine($"Suppliers={store.Suppliers.Count}");
Console.WriteLine($"Grns={store.Grns.Count}");
Console.WriteLine($"SupplierPayments={store.SupplierPayments.Count}");
Console.WriteLine($"NextGrn={store.NextGrnNumber}");
Console.WriteLine($"NextSupplierPayment={store.NextSupplierPaymentNumber}");
Console.WriteLine($"StockDocuments={store.StockDocuments.Count}");
Console.WriteLine($"StockMoves={store.Catalog.StockMoves.Count}");
Console.WriteLine($"NextStockTransfer={store.NextStockTransferNumber}");
Console.WriteLine($"NextStockCorrection={store.NextStockCorrectionNumber}");
Console.WriteLine($"Receipts={store.Receipts.Count}");
Console.WriteLine($"NextReceipt={store.NextReceiptNumber}");
Console.WriteLine($"ReportGroups={store.Reports.Groups.Count}");
Console.WriteLine($"Reports={store.Reports.Reports.Count}");
Console.WriteLine($"StickerSheets={store.StickerSheets.Count}");
Console.WriteLine($"Cheques={store.Cheques.Count}");
Console.WriteLine($"Graphs={store.Graphs.Count}");
Console.WriteLine($"SetupTables={store.CaptureSetupMiscSnapshot().Tables.Count}");
return 0;
