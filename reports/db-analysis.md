# SmartPOS v1 — Database Phase 1 analysis

**Date:** 2026-12-18  
**Scope:** Analysis only. No application code changes. No writes to any database.  
**Target:** SQL Server 2012 SP4 Express (`localhost\SQLEXPRESS`, compat 110).  
**Original catalog (read-only):** `HDPOSsmartV2.2026.11.12`.  
**Workbook:** `F:\HDPOS_Files\HDPOS_Investigation\database_schema.xlsx` (903 tables).

## 1. Executive decisions (recommended)

| Decision | Recommendation | Why |
|---|---|---|
| Provider | `Microsoft.Data.SqlClient` (ADO.NET) | Native for .NET 8; no EF/Dapper |
| Database name | `SmartPOS` (recreate; drop empty leftover `SmartPOSv1`) | User chose drop-and-rebuild; avoid partial 0001 |
| Table naming | Drop `tbl_DYN_` prefix (`dbo.SalesInvoices`); keep original column names | Readable; 1:1 column semantics with investigation docs |
| Keys | `uniqueidentifier` PK (from `char(36)`); add real FKs (original has **0** FKs) | Integrity; OM `OBJREF` is the relationship source |
| Money/qty | `decimal(18,4)`; percent `decimal(9,4)` | Original uses `float`; SmartPOS models already use `decimal` |
| Held / Estimate | Same `SalesInvoices` table, different Status / Estimate* columns | Matches original — no separate tables |
| Subset size | **133 keep** / **770 skip** of 903 | Current SmartPOS features + original link tables (many-to-many). Expect Phase 2 to collapse some links into FK columns. |
| Auth for connection | Windows Integrated (same as original config) | Already works on this machine |

## 2. Environment verified

- SQL Server 2012 (SP4) 11.0.7001 Express on `.\SQLEXPRESS` — **verified**.
- Original DB online, 903 tables, 898 PKs, 0 FKs, 2206+ non-PK indexes, 856 defaults — **verified** (catalog only).
- `tbl_OM_Objects` 298 / `tbl_OM_ObjAttributes` 3164; OBJREF relationships 442 — **verified**.
- Empty leftover DB `SmartPOSv1` (11 tables, migration 0001_master_data.sql, created 2026-12-16) — **verified**; script not in repo; **to be dropped in Phase 3** after backup.
- Original connection string host matches Express; **do not write** to original catalog.
- SmartPOS app still 100% in-memory (`StoreData*`, `ProductCatalog`) — **verified** from source.

## 3. SmartPOS in-memory inventory

- Model types (sealed class/record): **48**
- Public collections on StoreData/ProductCatalog: **65**
- AppSettings keys: **133** (prefixes: bak, code, cur, date, fa, gen, inv, pd, shop, tech, ui, ws)
- Generic SetUp `Table("...")` names: event_logs, fa_manual, offers, price_lists

### Collections

| File | Name | Type |
|---|---|---|
| `StoreData.cs` | `Locations` | `List<BusinessLocation>` |
| `StoreData.cs` | `Invoices` | `List<SavedInvoice>` |
| `StoreData.cs` | `Estimates` | `List<SavedEstimate>` |
| `StoreData.cs` | `Customers` | `List<Customer>` |
| `StoreData.cs` | `CustomerGroups` | `List<CustomerGroup>` |
| `StoreData.cs` | `Returns` | `List<SalesReturnRecord>` |
| `StoreData.cs` | `PendingInvoicesOf` | `IReadOnlyList<SavedInvoice>` |
| `StoreData.cs` | `MissingInvoiceNumbers` | `IReadOnlyList<string>` |
| `StoreData.cs` | `CustomerLedger` | `IReadOnlyList<LedgerEntry>` |
| `StoreData.Customers.cs` | `LoyaltyTransactions` | `IReadOnlyList<LoyaltyTransaction>` |
| `StoreData.HiddenModules.cs` | `HiddenTable` | `List<SetUpRecord>` |
| `StoreData.HiddenModules.cs` | `GiftCardHistory` | `IReadOnlyList<SetUpRecord>` |
| `StoreData.HiddenModules.cs` | `CouponUsage` | `IReadOnlyList<SetUpRecord>` |
| `StoreData.HiddenModules.cs` | `InvoiceRangesOf` | `IReadOnlyList<(decimal Minimum, decimal Factor)>` |
| `StoreData.HiddenModules.cs` | `FlatRangesOf` | `IReadOnlyList<(decimal Minimum, decimal Points)>` |
| `StoreData.HiddenModules.cs` | `GroupsOf` | `IReadOnlyList<string>` |
| `StoreData.HiddenModules.cs` | `PendingExchanges` | `IReadOnlyList<SetUpRecord>` |
| `StoreData.Inventory.cs` | `Warehouses` | `List<Warehouse>` |
| `StoreData.Inventory.cs` | `StockDocuments` | `List<StockDocument>` |
| `StoreData.Inventory.cs` | `CashTransfers` | `List<CashTransferRecord>` |
| `StoreData.Inventory.cs` | `Employees` | `List<Employee>` |
| `StoreData.Inventory.cs` | `EmployeeNames` | `IReadOnlyList<string>` |
| `StoreData.Inventory.cs` | `Departments` | `List<string>` |
| `StoreData.Inventory.cs` | `Designations` | `List<string>` |
| `StoreData.Inventory.cs` | `WorkShifts` | `List<string>` |
| `StoreData.Inventory.cs` | `LoginGroups` | `List<string>` |
| `StoreData.Inventory.cs` | `Logins` | `List<LoginAccount>` |
| `StoreData.Inventory.cs` | `ComputerGroups` | `List<string>` |
| `StoreData.Inventory.cs` | `Computers` | `List<(string Name, string Group)>` |
| `StoreData.Inventory.cs` | `FunctionalityGroups` | `List<string>` |
| `StoreData.Inventory.cs` | `Functionalities` | `List<(string Name, string Group)>` |
| `StoreData.Inventory.cs` | `AccessRights` | `List<AccessRight>` |
| `StoreData.Inventory.cs` | `RegisterTransactions` | `IReadOnlyList<CashRegisterTransaction>` |
| `StoreData.Purchases.cs` | `Suppliers` | `List<Supplier>` |
| `StoreData.Purchases.cs` | `Grns` | `List<Grn>` |
| `StoreData.Purchases.cs` | `SupplierPayments` | `List<SupplierPayment>` |
| `StoreData.Purchases.cs` | `PendingGrnsOf` | `IReadOnlyList<Grn>` |
| `StoreData.Receipts.cs` | `Tenders` | `IReadOnlyList<InvoicePayment>` |
| `StoreData.Receipts.cs` | `Allocations` | `IReadOnlyList<(SavedInvoice Invoice, decimal Amount)>` |
| `StoreData.Receipts.cs` | `Receipts` | `List<CustomerReceipt>` |
| `StoreData.Reports.cs` | `StickerSheets` | `List<StickerSheetSetting>` |
| `StoreData.SetUp.cs` | `Cheques` | `List<ChequeRecord>` |
| `StoreData.SetUp.cs` | `Graphs` | `List<GraphDefinition>` |
| `StoreData.SetUp.cs` | `ItemLocations` | `Dictionary<string, string>` |
| `StoreData.SetUp.cs` | `ReorderExtras` | `Dictionary<string, (decimal Maximum, decimal ReorderQty, decimal WebShopMinimum)>` |
| `StoreData.SetUp.cs` | `UnitExtras` | `Dictionary<string, (int SortIndex, string Color)>` |
| `StoreData.SetUp.cs` | `TaxOverrides` | `Dictionary<string, decimal>` |
| `StoreData.SetUp.cs` | `CardSlipStatus` | `Dictionary<string, string>` |
| `StoreData.SetUp.cs` | `Table` | `List<SetUpRecord>` |
| `StoreData.SetUp.cs` | `SyncCheques` | `IReadOnlyList<ChequeRecord>` |
| `StoreData.SetUp.cs` | `CardSlipRows` | `IReadOnlyList<CardSlipRow>` |
| `StoreData.SetUp.cs` | `FaPostings` | `IReadOnlyList<FaPosting>` |
| `StoreData.SetUp.cs` | `AccountBalances` | `Dictionary<string, decimal>` |
| `StoreData.SetUp.cs` | `ItemSales` | `IReadOnlyList<ItemSalesRow>` |
| `ProductCatalog.cs` | `Units` | `List<MeasuringUnit>` |
| `ProductCatalog.cs` | `ItemCategories` | `IReadOnlyList<ItemCategory>` |
| `ProductCatalog.cs` | `StockMoves` | `List<StockMove>` |
| `ProductCatalog.cs` | `BatchesOf` | `IReadOnlyList<ProductBatch>` |
| `ProductCatalog.cs` | `All` | `IReadOnlyList<Product>` |
| `ProductCatalog.cs` | `ForSale` | `IReadOnlyList<Product>` |
| `ProductCatalog.cs` | `Categories` | `IReadOnlyList<string>` |
| `ProductCatalog.cs` | `AllForManager` | `IReadOnlyList<Product>` |
| `ProductCatalog.cs` | `Brands` | `IReadOnlyList<string>` |
| `ProductCatalog.cs` | `ItemTypes` | `IReadOnlyList<string>` |
| `ProductCatalog.cs` | `Search` | `IReadOnlyList<Product>` |

### Model types

| File | Type |
|---|---|
| `AppSettings.cs` | `AppSettings` |
| `Customer.cs` | `Customer` |
| `Customer.cs` | `CustomerGroup` |
| `Customer.cs` | `InvoicePayment` |
| `Customer.cs` | `LedgerEntry` |
| `Customer.cs` | `TaxComponentLine` |
| `HeldInvoice.cs` | `HeldInvoice` |
| `Inventory.cs` | `Warehouse` |
| `Inventory.cs` | `StockDocumentLine` |
| `Inventory.cs` | `StockDocument` |
| `Inventory.cs` | `CashRegisterTransaction` |
| `Inventory.cs` | `CashTransferRecord` |
| `Inventory.cs` | `Employee` |
| `Inventory.cs` | `AccessRight` |
| `Inventory.cs` | `LoginAccount` |
| `Inventory.cs` | `LoyaltyTransaction` |
| `InvoiceLine.cs` | `InvoiceLine` |
| `ItemSetup.cs` | `TaxDefinition` |
| `ItemSetup.cs` | `ItemCategory` |
| `ItemSetup.cs` | `MeasuringUnit` |
| `ItemSetup.cs` | `StockMove` |
| `Product.cs` | `Product` |
| `Product.cs` | `ProductBatch` |
| `Purchase.cs` | `Supplier` |
| `Purchase.cs` | `Grn` |
| `Purchase.cs` | `GrnLine` |
| `Purchase.cs` | `SupplierPayment` |
| `Reports.cs` | `ReportParameter` |
| `Reports.cs` | `ReportDefinition` |
| `Reports.cs` | `ReportGroup` |
| `Reports.cs` | `StickerLine` |
| `Reports.cs` | `StickerSheetSetting` |
| `SalesReturnRecord.cs` | `ReturnedItem` |
| `SalesReturnRecord.cs` | `SalesReturnRecord` |
| `SavedEstimate.cs` | `SavedEstimate` |
| `SavedInvoice.cs` | `SavedInvoice` |
| `SetUpModule.cs` | `SetUpModule` |
| `SetUpModule.cs` | `SetUpLayout` |
| `SetUpRecords.cs` | `SetUpRecord` |
| `SetUpRecords.cs` | `ChequeRecord` |
| `SetUpRecords.cs` | `FaPosting` |
| `SetUpRecords.cs` | `StatementLine` |
| `SetUpRecords.cs` | `GraphDefinition` |
| `SpotDiscount.cs` | `SpotDiscount` |
| `StoreSetup.cs` | `BusinessLocation` |
| `StoreSetup.cs` | `CashRegisterInfo` |
| `StoreSetup.cs` | `CardSlip` |
| `StoreSetup.cs` | `ToolStripButton` |

## 4. Feature → table map

Full CSV: [`db-feature-map.csv`](db-feature-map.csv). Summary:

### connection_settings

- **SmartPOS:** AppSettings (key/value), connection options (Phase 2)
- **Tables (1):** `tbl_DYN_ConfigSettings`
- **Notes:** Key/value settings. SmartPOS uses AppSettings keys; map to ConfigSettings.SettingName/SettingValue. Do not recreate tbl_OM_Settings.

### users_logins

- **SmartPOS:** LoginAccount, Employee (UserName/PasswordHash), Switch User
- **Tables (19):** `tbl_DYN_Logins`, `tbl_DYN_LoginGroups`, `tbl_DYN_LoginSettings`, `tbl_DYN_ActiveLogins`, `tbl_DYN_Employees`, `tbl_DYN_Employees_BusinessLocations`, `tbl_DYN_Employees_Addresses`, `tbl_DYN_AccessRights`, `tbl_DYN_AccessRights_Logins`, `tbl_DYN_AccessRights_LoginGroups`, `tbl_DYN_AccessRights_Computers`, `tbl_DYN_AccessRights_ComputerGroups`, `tbl_DYN_AccessRights_Functionalities`, `tbl_DYN_AccessRights_FunctionalityGroups`, `tbl_DYN_Computers`, `tbl_DYN_ComputerGroups`, `tbl_DYN_Functionalities`, `tbl_DYN_FunctionalityGroups`, `tbl_DYN_Passwords`
- **Notes:** Do not copy plain Password column; store salted hash. AccessRight model is a flat allow-list.

### business_locations_registers

- **SmartPOS:** BusinessLocation, CashRegisterInfo, CardSlip
- **Tables (7):** `tbl_DYN_BusinessLocations`, `tbl_DYN_CashRegisters`, `tbl_DYN_CashRegisterTraces`, `tbl_DYN_CashRegisterTransactions`, `tbl_DYN_CreditCardSlips`, `tbl_DYN_Addresses`, `tbl_DYN_Warehouses`
- **Notes:** Card slips live with registers. Addresses may be linked via OM OBJECT collections.

### catalogue_items

- **SmartPOS:** Product, ProductBatch, ItemCategory, MeasuringUnit, TaxDefinition, StockMove
- **Tables (19):** `tbl_DYN_Items`, `tbl_DYN_ItemBatchs`, `tbl_DYN_ItemPrices`, `tbl_DYN_ItemPriceDetails`, `tbl_DYN_ItemPriceHistories`, `tbl_DYN_ItemLocations`, `tbl_DYN_AlternateBarcodes`, `tbl_DYN_Categories`, `tbl_DYN_Items_Categories`, `tbl_DYN_Collections`, `tbl_DYN_Items_PurchaseMeasuringUnits`, `tbl_DYN_Taxdefinitions`, `tbl_DYN_TaxStructures`, `tbl_DYN_TaxStructureElements`, `tbl_DYN_TaxOverrides`, `tbl_DYN_TotalTaxLists`, `tbl_DYN_StockTransactions`, `tbl_DYN_StockTraces`, `tbl_DYN_QuickStocks`
- **Notes:** Item categories: Categories + Items_Categories link; Collections is the item-group tree used elsewhere. Taxdefinition spelling matches original.

### customers

- **SmartPOS:** Customer, CustomerGroup, LedgerEntry, LoyaltyTransaction, InvoicePayment (receive)
- **Tables (10):** `tbl_DYN_Customers`, `tbl_DYN_CustomerGroups`, `tbl_DYN_CustomerUserFieldDefinitions`, `tbl_DYN_CustomerUserFieldDatas`, `tbl_DYN_Addresses`, `tbl_DYN_Addresses_Contacts`, `tbl_DYN_ReceivedPayments`, `tbl_DYN_PaymentDetails`, `tbl_DYN_LoyaltySettings`, `tbl_DYN_LoyaltyPointsInvoiceRanges`
- **Notes:** Ledger is derived from invoices/payments/returns; may not need a dedicated ledger table. Loyalty depth deferred beyond enrollment fields.

### billing_invoices

- **SmartPOS:** SavedInvoice, InvoiceLine, HeldInvoice, SpotDiscount, BillingViewModel
- **Tables (22):** `tbl_DYN_SalesInvoices`, `tbl_DYN_InvoiceItems`, `tbl_DYN_InvoiceItemBatchs`, `tbl_DYN_InvoiceItemBatchs_ItemBatchs`, `tbl_DYN_InvoiceItems_InvoiceItemBatchs`, `tbl_DYN_InvoiceItems_Items`, `tbl_DYN_PaymentDetails`, `tbl_DYN_TotalTaxLists`, `tbl_DYN_SalesInvoiceUserFieldDefinitions`, `tbl_DYN_SalesInvoiceUserFieldDatas`, `tbl_DYN_CreditCardSlips`, `tbl_DYN_CreditCardSlips_SalesInvoices`, `tbl_DYN_SalesInvoices_InvoiceItems`, `tbl_DYN_SalesInvoices_Customers`, `tbl_DYN_SalesInvoices_CashRegisters`, `tbl_DYN_SalesInvoices_BusinessLocations`, `tbl_DYN_SalesInvoices_PaymentDetails`, `tbl_DYN_SalesInvoices_SalesExecutives`, `tbl_DYN_SalesInvoices_RoundOffs`, `tbl_DYN_InvoiceItems_SalesExecutives`, `tbl_DYN_InvoiceItems_SalesTaxApplieds`, `tbl_DYN_InvoiceItems_SalesTaxStructureApplieds`
- **Notes:** Held + Estimate are Status/Estimate* columns on SalesInvoices, not separate tables. Original uses link tables (no FK columns). Invoice number: Prefix+AbsNumber indexes exist. Phase 2 may collapse some links into FK columns for simplicity — document if so.

### estimates

- **SmartPOS:** SavedEstimate, Estimate Manager, Convert
- **Tables (2):** `tbl_DYN_SalesInvoices`, `tbl_DYN_InvoiceItems`
- **Notes:** Same tables; Status/InvoiceType/Estimate* columns. No separate Estimates table in original.

### sales_returns

- **SmartPOS:** SalesReturnRecord, ReturnedItem, Composite Sales Return
- **Tables (14):** `tbl_DYN_SalesReturns`, `tbl_DYN_SalesReturns_SalesReturnItems`, `tbl_DYN_SalesReturns_SalesInvoices`, `tbl_DYN_SalesReturns_Customers`, `tbl_DYN_SalesReturns_BusinessLocations`, `tbl_DYN_SalesReturns_SalesExecutives`, `tbl_DYN_SalesReturns_TotalTaxLists`, `tbl_DYN_SalesReturns_RoundOffs`, `tbl_DYN_SalesInvoices_SalesReturns`, `tbl_DYN_InvoiceItems`, `tbl_DYN_SalesInvoices`, `tbl_DYN_PaymentDetails`, `tbl_DYN_StockTransactions`, `tbl_DYN_CashRegisterTransactions`
- **Notes:** OM: SalesReturn.SalesReturnItem is OBJECT of type InvoiceItem (no separate SalesReturnItems table). Link table SalesReturns_SalesReturnItems joins returns to InvoiceItems rows.

### receive_payment

- **SmartPOS:** ReceivePaymentWindow, PaymentTabs, PaymentDetailViewModel
- **Tables (12):** `tbl_DYN_ReceivedPayments`, `tbl_DYN_ReceivedPayments_Customers`, `tbl_DYN_ReceivedPayments_CashRegisters`, `tbl_DYN_ReceivedPayments_BusinessLocations`, `tbl_DYN_PaymentDetails`, `tbl_DYN_PaymentDetails_ReceivedPayments`, `tbl_DYN_Customers`, `tbl_DYN_SalesInvoices`, `tbl_DYN_CashRegisterTransactions`, `tbl_DYN_CreditCardSlips`, `tbl_DYN_CreditCardSlips_ReceivedPayments`, `tbl_DYN_CreditCardSlips_PaymentDetails`
- **Notes:** Shared payment tabs with Pay Now.

### cash_transfers

- **SmartPOS:** CashTransferRecord, Cash Register Amount, Find slip
- **Tables (11):** `tbl_DYN_CashRegisterTransactions`, `tbl_DYN_CashRegisterTraces`, `tbl_DYN_CreditCardSlips`, `tbl_DYN_CashRegisters`, `tbl_DYN_TransferDocuments`, `tbl_DYN_TransferDocumentElements`, `tbl_DYN_TransferDocuments_FromCashRegisters`, `tbl_DYN_TransferDocuments_ToCashRegisters`, `tbl_DYN_TransferDocuments_CreditCardSlips`, `tbl_DYN_TransferDocuments_TransferDocumentElements`, `tbl_DYN_CRSessions`
- **Notes:** Cash transfers map to TransferDocuments (+ elements/link tables). CRSessions for register open/close if needed.

### purchasing_grn

- **SmartPOS:** Supplier, Grn, GrnLine, SupplierPayment
- **Tables (13):** `tbl_DYN_Suppliers`, `tbl_DYN_SupplierUserFieldDefinitions`, `tbl_DYN_SupplierUserFieldDatas`, `tbl_DYN_GRNs`, `tbl_DYN_GRNItems`, `tbl_DYN_GRNBatchs`, `tbl_DYN_GRNPaymentDetails`, `tbl_DYN_SupplierPayments`, `tbl_DYN_PurchaseReturns`, `tbl_DYN_PurchaseReturnItems`, `tbl_DYN_StockTransactions`, `tbl_DYN_ItemBatchs`, `tbl_DYN_ItemPrices`
- **Notes:** PO tables deferred until Purchase Order UI is deep; GRN is live in SmartPOS.

### stock_documents

- **SmartPOS:** Warehouse, StockDocument, StockDocumentLine, StockMove
- **Tables (8):** `tbl_DYN_Warehouses`, `tbl_DYN_StockTransfers`, `tbl_DYN_StockTransferItemLists`, `tbl_DYN_StockTransferItemBatchs`, `tbl_DYN_StockTransitInfos`, `tbl_DYN_StockTransactions`, `tbl_DYN_StockTraces`, `tbl_DYN_CIStockTransactions`
- **Notes:** Stock correction / dump / transfer request share transfer-style docs in original.

### offers_spot

- **SmartPOS:** SpotDiscount, Show Offer Details panel (mostly empty)
- **Tables (3):** `tbl_DYN_Offers`, `tbl_DYN_OfferItems`, `tbl_DYN_OfferExecutions`
- **Notes:** Full offer engine tables deferred; spot discount fields live on invoice/items. Keep Offers stub tables only if Set-Up Offers page needs rows.

### cheques

- **SmartPOS:** ChequeRecord
- **Tables (8):** `tbl_DYN_Cheques`, `tbl_DYN_ChequeInvoices`, `tbl_DYN_ChequeInvoices_SalesInvoices`, `tbl_DYN_Cheques_Customers`, `tbl_DYN_Cheques_CashRegisters`, `tbl_DYN_Cheques_BusinessLocations`, `tbl_DYN_Cheques_ChequeStatuses`, `tbl_DYN_ChequeHistories`
- **Notes:** Cheque manager Set-Up page; status/history for ChequeRecord fields.

### reports_barcode

- **SmartPOS:** ReportDefinition, ReportGroup, StickerSheetSetting, layouts XML
- **Tables (7):** `tbl_DYN_ReportDefs`, `tbl_DYN_ReportGroups`, `tbl_DYN_ReportGroups_ReportDefs`, `tbl_DYN_ReportGroups_ChildReportGroups`, `tbl_DYN_LabelPrintlayoutItems`, `tbl_DYN_CouponPrintlayoutItems`, `tbl_DYN_AdditionalImages`
- **Notes:** SmartPOS currently keeps layouts in code/memory; persist ReportDefs + groups + layout/image blobs. No separate ReportDef user-field tables in original.

### setup_lists_misc

- **SmartPOS:** SetUpRecord generic tables, GraphDefinition, FaPosting, HiddenModules
- **Tables (2):** `tbl_DYN_LookupValues`, `tbl_DYN_EventQueueItems`
- **Notes:** Many Set-Up list pages are generic; start with LookUpValues + dedicated tables as pages deepen. Hidden modules stay sample until built.

## 5. Subset and skipped tables

- Keep: **133** tables — [`db-keep-tables.csv`](db-keep-tables.csv) and list below.
- Skip: **770** — [`db-skipped-tables.csv`](db-skipped-tables.csv).

### Skip reasons (counts)

| Reason | Count |
|---|---|
| Not required by current SmartPOS screens (outside feature subset) | 473 |
| HR / payroll / attendance — not in SmartPOS UI | 66 |
| Manufacturing / BOM / sort — not built | 42 |
| Full offer engine — deferred; spot discount only | 35 |
| Full FA / bank ledger — dashboard stubs only | 23 |
| Customer-owned items / receipts — deferred | 18 |
| Appointments — not built | 17 |
| Purchase orders — GRN without full PO depth | 17 |
| SMS / email — settings UI only, no send pipeline | 15 |
| Advanced logistics — basic stock transfer only | 15 |
| Token printing — not built | 12 |
| Exchange purchase — deferred | 9 |
| Original OM metadata — not required in SmartPOS DB | 8 |
| Access-request / password-approval SMS flow — deferred | 6 |
| AMC — not built | 3 |
| E-invoice / ZATCA — not built | 3 |
| Gift card ledger depth deferred (refund mode exists) | 3 |
| Loyalty engine depth — enrollment fields only for now | 3 |
| Payment gateway / finance agency — deferred | 2 |

### Keep list

- `tbl_DYN_AccessRights` (11 columns)
- `tbl_DYN_AccessRights_ComputerGroups` (9 columns)
- `tbl_DYN_AccessRights_Computers` (9 columns)
- `tbl_DYN_AccessRights_Functionalities` (9 columns)
- `tbl_DYN_AccessRights_FunctionalityGroups` (9 columns)
- `tbl_DYN_AccessRights_LoginGroups` (9 columns)
- `tbl_DYN_AccessRights_Logins` (9 columns)
- `tbl_DYN_ActiveLogins` (15 columns)
- `tbl_DYN_AdditionalImages` (10 columns)
- `tbl_DYN_Addresses` (15 columns)
- `tbl_DYN_Addresses_Contacts` (9 columns)
- `tbl_DYN_AlternateBarcodes` (9 columns)
- `tbl_DYN_BusinessLocations` (51 columns)
- `tbl_DYN_CIStockTransactions` (13 columns)
- `tbl_DYN_CRSessions` (14 columns)
- `tbl_DYN_CashRegisterTraces` (24 columns)
- `tbl_DYN_CashRegisterTransactions` (14 columns)
- `tbl_DYN_CashRegisters` (20 columns)
- `tbl_DYN_Categories` (17 columns)
- `tbl_DYN_ChequeHistories` (11 columns)
- `tbl_DYN_ChequeInvoices` (9 columns)
- `tbl_DYN_ChequeInvoices_SalesInvoices` (9 columns)
- `tbl_DYN_Cheques` (16 columns)
- `tbl_DYN_Cheques_BusinessLocations` (9 columns)
- `tbl_DYN_Cheques_CashRegisters` (9 columns)
- `tbl_DYN_Cheques_ChequeStatuses` (9 columns)
- `tbl_DYN_Cheques_Customers` (9 columns)
- `tbl_DYN_Collections` (18 columns)
- `tbl_DYN_ComputerGroups` (9 columns)
- `tbl_DYN_Computers` (11 columns)
- `tbl_DYN_ConfigSettings` (10 columns)
- `tbl_DYN_CouponPrintlayoutItems` (9 columns)
- `tbl_DYN_CreditCardSlips` (77 columns)
- `tbl_DYN_CreditCardSlips_PaymentDetails` (9 columns)
- `tbl_DYN_CreditCardSlips_ReceivedPayments` (9 columns)
- `tbl_DYN_CreditCardSlips_SalesInvoices` (9 columns)
- `tbl_DYN_CustomerGroups` (10 columns)
- `tbl_DYN_CustomerUserFieldDatas` (8 columns)
- `tbl_DYN_CustomerUserFieldDefinitions` (18 columns)
- `tbl_DYN_Customers` (49 columns)
- `tbl_DYN_Employees` (49 columns)
- `tbl_DYN_Employees_Addresses` (9 columns)
- `tbl_DYN_Employees_BusinessLocations` (9 columns)
- `tbl_DYN_EventQueueItems` (20 columns)
- `tbl_DYN_Functionalities` (16 columns)
- `tbl_DYN_FunctionalityGroups` (9 columns)
- `tbl_DYN_GRNBatchs` (16 columns)
- `tbl_DYN_GRNItems` (70 columns)
- `tbl_DYN_GRNPaymentDetails` (18 columns)
- `tbl_DYN_GRNs` (59 columns)
- `tbl_DYN_InvoiceItemBatchs` (12 columns)
- `tbl_DYN_InvoiceItemBatchs_ItemBatchs` (9 columns)
- `tbl_DYN_InvoiceItems` (116 columns)
- `tbl_DYN_InvoiceItems_InvoiceItemBatchs` (9 columns)
- `tbl_DYN_InvoiceItems_Items` (9 columns)
- `tbl_DYN_InvoiceItems_SalesExecutives` (9 columns)
- `tbl_DYN_InvoiceItems_SalesTaxApplieds` (9 columns)
- `tbl_DYN_InvoiceItems_SalesTaxStructureApplieds` (9 columns)
- `tbl_DYN_ItemBatchs` (17 columns)
- `tbl_DYN_ItemLocations` (8 columns)
- `tbl_DYN_ItemPriceDetails` (17 columns)
- `tbl_DYN_ItemPriceHistories` (15 columns)
- `tbl_DYN_ItemPrices` (11 columns)
- `tbl_DYN_Items` (87 columns)
- `tbl_DYN_Items_Categories` (9 columns)
- `tbl_DYN_Items_PurchaseMeasuringUnits` (9 columns)
- `tbl_DYN_Items_SalesMeasuringUnits` (9 columns)
- `tbl_DYN_Items_SecondaryPurchaseMeasuringUnits` (9 columns)
- `tbl_DYN_LabelPrintlayoutItems` (13 columns)
- `tbl_DYN_LoginGroups` (12 columns)
- `tbl_DYN_LoginSettings` (10 columns)
- `tbl_DYN_Logins` (15 columns)
- `tbl_DYN_LookupValues` (15 columns)
- `tbl_DYN_LoyaltyPointsInvoiceRanges` (10 columns)
- `tbl_DYN_LoyaltySettings` (20 columns)
- `tbl_DYN_OfferExecutions` (19 columns)
- `tbl_DYN_OfferItems` (10 columns)
- `tbl_DYN_Offers` (23 columns)
- `tbl_DYN_Passwords` (10 columns)
- `tbl_DYN_PaymentDetails` (34 columns)
- `tbl_DYN_PaymentDetails_ReceivedPayments` (9 columns)
- `tbl_DYN_PurchaseReturnItems` (55 columns)
- `tbl_DYN_PurchaseReturns` (26 columns)
- `tbl_DYN_QuickStocks` (15 columns)
- `tbl_DYN_ReceivedPayments` (35 columns)
- `tbl_DYN_ReceivedPayments_BusinessLocations` (9 columns)
- `tbl_DYN_ReceivedPayments_CashRegisters` (9 columns)
- `tbl_DYN_ReceivedPayments_Customers` (9 columns)
- `tbl_DYN_ReportDefs` (39 columns)
- `tbl_DYN_ReportGroups` (12 columns)
- `tbl_DYN_ReportGroups_ChildReportGroups` (9 columns)
- `tbl_DYN_ReportGroups_ReportDefs` (9 columns)
- `tbl_DYN_SalesInvoiceUserFieldDatas` (8 columns)
- `tbl_DYN_SalesInvoiceUserFieldDefinitions` (21 columns)
- `tbl_DYN_SalesInvoices` (121 columns)
- `tbl_DYN_SalesInvoices_BusinessLocations` (9 columns)
- `tbl_DYN_SalesInvoices_CashRegisters` (9 columns)
- `tbl_DYN_SalesInvoices_Customers` (9 columns)
- `tbl_DYN_SalesInvoices_InvoiceItems` (9 columns)
- `tbl_DYN_SalesInvoices_PaymentDetails` (9 columns)
- `tbl_DYN_SalesInvoices_RoundOffs` (9 columns)
- `tbl_DYN_SalesInvoices_SalesExecutives` (9 columns)
- `tbl_DYN_SalesInvoices_SalesReturns` (9 columns)
- `tbl_DYN_SalesReturns` (46 columns)
- `tbl_DYN_SalesReturns_BusinessLocations` (9 columns)
- `tbl_DYN_SalesReturns_Customers` (9 columns)
- `tbl_DYN_SalesReturns_RoundOffs` (9 columns)
- `tbl_DYN_SalesReturns_SalesExecutives` (9 columns)
- `tbl_DYN_SalesReturns_SalesInvoices` (9 columns)
- `tbl_DYN_SalesReturns_SalesReturnItems` (9 columns)
- `tbl_DYN_SalesReturns_TotalTaxLists` (9 columns)
- `tbl_DYN_StockTraces` (23 columns)
- `tbl_DYN_StockTransactions` (23 columns)
- `tbl_DYN_StockTransferItemBatchs` (11 columns)
- `tbl_DYN_StockTransferItemLists` (21 columns)
- `tbl_DYN_StockTransfers` (24 columns)
- `tbl_DYN_StockTransitInfos` (11 columns)
- `tbl_DYN_SupplierPayments` (24 columns)
- `tbl_DYN_SupplierUserFieldDatas` (8 columns)
- `tbl_DYN_SupplierUserFieldDefinitions` (18 columns)
- `tbl_DYN_Suppliers` (25 columns)
- `tbl_DYN_TaxOverrides` (9 columns)
- `tbl_DYN_TaxStructureElements` (16 columns)
- `tbl_DYN_TaxStructures` (19 columns)
- `tbl_DYN_Taxdefinitions` (15 columns)
- `tbl_DYN_TotalTaxLists` (10 columns)
- `tbl_DYN_TransferDocumentElements` (11 columns)
- `tbl_DYN_TransferDocuments` (19 columns)
- `tbl_DYN_TransferDocuments_CreditCardSlips` (9 columns)
- `tbl_DYN_TransferDocuments_FromCashRegisters` (9 columns)
- `tbl_DYN_TransferDocuments_ToCashRegisters` (9 columns)
- `tbl_DYN_TransferDocuments_TransferDocumentElements` (9 columns)
- `tbl_DYN_Warehouses` (14 columns)

## 6. Type and key decisions

Column-level map: [`db-table-map.csv`](db-table-map.csv).

| Original | SmartPOS | Rule |
|---|---|---|
| `Id char(36)` | `uniqueidentifier` | PK; prefer `NEWSEQUENTIALID()` default to reduce fragmentation |
| `float` money/qty | `decimal(18,4)` | Match C# `decimal` models |
| `float` percent | `decimal(9,4)` | Tax/commission/discount % |
| `ntext` / `text` | `nvarchar(max)` | Deprecated on 2012+ |
| `varchar` (user text) | `nvarchar(n)` | Unicode names/notes |
| `datetime` | `datetime2(3)` | Allowed on 2012 |
| Link tables (`AId`,`BId`) | composite PK + **FK** + reverse index | Original had no FKs |
| Audit 7 columns | keep `CreationDate`, `ModificationDate`, `UserLoginId`; drop `OMTranDate`, `ClientAddress`, `ClientAction`, `ServerName`; add `RowVersion` | Slim audit |
| `Logins.Password` | `PasswordHash nvarchar(500)` | Never store plaintext |

Type frequency in **keep** set: {'varchar': 533, 'nvarchar': 492, 'datetime': 474, 'float': 311, 'int': 262, 'char': 188, 'ntext': 55, 'bigint': 17, 'text': 14}

### Naming

- **Tables:** `tbl_DYN_SalesInvoices` → `dbo.SalesInvoices` (drop prefix).
- **Columns:** keep original names where kept (e.g. `InvNumber`, `AbsNumber`, `GrandTotal`).
- **Schema:** `dbo` only for v1.
- **Do not** recreate `tbl_OM_*` in SmartPOS.

### Indexes to port (sample from original)

| Table | Index | Type | Unique | Columns |
|---|---|---|---|---|
| `tbl_DYN_CashRegisters` | `IX_NC_tbl_DYN_CashRegisters_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_CashRegisters` | `IX_tbl_DYN_CashRegisters_ClientKey` | NONCLUSTERED | 0 | ClientKey |
| `tbl_DYN_CashRegisters` | `PK_tbl_DYN_CashRegisters` | CLUSTERED | 1 | Id |
| `tbl_DYN_ConfigSettings` | `IX_NC_tbl_DYN_ConfigSettings_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_ConfigSettings` | `PK_tbl_DYN_ConfigSettings` | CLUSTERED | 1 | Id |
| `tbl_DYN_Customers` | `IX_NC_tbl_DYN_Customers_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_Customers` | `IX_tbl_DYN_Customers_CustomerCode` | NONCLUSTERED | 0 | CustomerCode |
| `tbl_DYN_Customers` | `IX_tbl_DYN_Customers_Prefix_AbsNumber_Id` | NONCLUSTERED | 0 | Prefix, AbsNumber, Id |
| `tbl_DYN_Customers` | `PK_tbl_DYN_Customers` | CLUSTERED | 1 | Id |
| `tbl_DYN_GRNs` | `IX_NC_tbl_DYN_GRNs_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_GRNs` | `IX_tbl_DYN_GRNs_date_desc_id` | NONCLUSTERED | 0 | Date, Id |
| `tbl_DYN_GRNs` | `PK_tbl_DYN_GRNs` | CLUSTERED | 1 | Id |
| `tbl_DYN_InvoiceItems` | `IX_NC_tbl_DYN_InvoiceItems_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_InvoiceItems` | `IX_tbl_DYN_InvoiceItems_ItemCreationDate` | NONCLUSTERED | 0 | ItemCreationDate |
| `tbl_DYN_InvoiceItems` | `PK_tbl_DYN_InvoiceItems` | CLUSTERED | 1 | Id |
| `tbl_DYN_ItemBatchs` | `IX_NC_tbl_DYN_ItemBatchs_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_ItemBatchs` | `PK_tbl_DYN_ItemBatchs` | CLUSTERED | 1 | Id |
| `tbl_DYN_Items` | `IX_NC_tbl_DYN_Items_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_Items` | `IX_tbl_DYN_Items_Barcode` | NONCLUSTERED | 0 | Barcode |
| `tbl_DYN_Items` | `IX_tbl_DYN_Items_DisplayIndex` | NONCLUSTERED | 0 | DisplayIndex |
| `tbl_DYN_Items` | `IX_tbl_DYN_Items_Name_Barcode` | NONCLUSTERED | 1 | Name, Barcode |
| `tbl_DYN_Items` | `IX_tbl_DYN_Items_Name_Id` | NONCLUSTERED | 0 | Name, Id |
| `tbl_DYN_Items` | `IX_tbl_DYN_Items_SimpleName` | NONCLUSTERED | 0 | SimpleName |
| `tbl_DYN_Items` | `PK_tbl_DYN_Items` | CLUSTERED | 1 | Id |
| `tbl_DYN_Logins` | `IX_NC_tbl_DYN_Logins_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_Logins` | `IX_tbl_DYN_Logins_Login` | NONCLUSTERED | 1 | Login |
| `tbl_DYN_Logins` | `PK_tbl_DYN_Logins` | CLUSTERED | 1 | Id |
| `tbl_DYN_PaymentDetails` | `IX_NC_tbl_DYN_PaymentDetails_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_PaymentDetails` | `PK_tbl_DYN_PaymentDetails` | CLUSTERED | 1 | Id |
| `tbl_DYN_ReceivedPayments` | `IX_NC_tbl_DYN_ReceivedPayments_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_ReceivedPayments` | `PK_tbl_DYN_ReceivedPayments` | CLUSTERED | 1 | Id |
| `tbl_DYN_SalesInvoices` | `IX_NC_tbl_DYN_SalesInvoices_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_EstimateInvNumber` | NONCLUSTERED | 0 | EstimateInvNumber |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_EstimatePrefix_EstimateAbsNumber` | NONCLUSTERED | 0 | EstimatePrefix, EstimateAbsNumber |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_InvNumber` | NONCLUSTERED | 0 | InvNumber |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_InvoiceRefrenceNumber` | NONCLUSTERED | 0 | InvoiceRefrenceNumber |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_Prefix_AbsNumber_Id` | NONCLUSTERED | 0 | Prefix, AbsNumber, Id |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_RefrencePrefix_RefrenceAbsNumber_Id` | NONCLUSTERED | 0 | RefrencePrefix, RefrenceAbsNumber, Id |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_Status_Creator_Id` | NONCLUSTERED | 0 | Status, Creator, Id |
| `tbl_DYN_SalesInvoices` | `IX_tbl_DYN_SalesInvoices_date_desc_id` | NONCLUSTERED | 0 | Date, Id |
| `tbl_DYN_SalesInvoices` | `PK_tbl_DYN_SalesInvoices` | CLUSTERED | 1 | Id |
| `tbl_DYN_SalesReturns` | `IX_NC_tbl_DYN_SalesReturns_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_SalesReturns` | `IX_tbl_DYN_SalesReturns_date_desc_id` | NONCLUSTERED | 0 | Date, Id |
| `tbl_DYN_SalesReturns` | `PK_tbl_DYN_SalesReturns` | CLUSTERED | 1 | Id |
| `tbl_DYN_StockTransactions` | `IX_NC_tbl_DYN_StockTransactions_ID` | NONCLUSTERED | 0 | Id |
| `tbl_DYN_StockTransactions` | `IX_tbl_DYN_StockTransactions_ModificationDate` | NONCLUSTERED | 0 | ModificationDate |
| `tbl_DYN_StockTransactions` | `PK_tbl_DYN_StockTransactions` | CLUSTERED | 1 | Id |

Full index dump: [`db-metadata/indexes.csv`](db-metadata/indexes.csv).

### FK derivation

Original has **zero** foreign keys. Relationships are in `tbl_OM_ObjAttributes` where `AttributeRefType = OBJREF` (442 rows → [`db-metadata/om_objrefs.csv`](db-metadata/om_objrefs.csv)). Phase 2 DDL must add FKs for every kept OBJREF that points at a kept table (e.g. InvoiceItem→Item, SalesInvoice→Customer/CashRegister/BusinessLocation).

## 7. SQL Server 2012 compatibility matrix

Compat level: **110**. Every migration and repository SQL must run on 2012 SP4 Express.

### Allowed (use freely)

- `SEQUENCE` / `NEXT VALUE FOR` (invoice numbers)
- `OFFSET … FETCH` (paging)
- `THROW`, `TRY/CATCH`, `TRY_CONVERT`, `IIF`, `CONCAT`, `FORMAT`, `EOMONTH`
- `MERGE`, window functions (`ROW_NUMBER`, `SUM() OVER`, ROWS frames)
- Filtered indexes, `datetime2`, `time`, `date`
- `sp_getapplock` for migration mutual exclusion

### Banned (2016+ or later)

- `STRING_AGG`, `STRING_SPLIT`, `TRIM`, `TRANSLATE`, `CONCAT_WS`, `STRING_ESCAPE`
- `JSON_*`, `OPENJSON`, `FOR JSON`
- `DROP IF EXISTS`, `CREATE OR ALTER`
- `SESSION_CONTEXT`, temporal tables, graph, UTF-8 collations as requirement
- Always use `IF OBJECT_ID(N'…', N'U') IS NULL` instead of `DROP IF EXISTS`

### Client / connection notes (`Microsoft.Data.SqlClient`)

- Prefer Windows Integrated auth (matches original `HD.Settings.Config`).
- Driver defaults `Encrypt=True`; SQL 2012 often lacks a trusted cert → make `Encrypt` and `TrustServerCertificate` configurable (LAN default: encrypt on + trust server cert, or encrypt off for pure local). Document trade-off in `docs/database.md` (Phase 2/3).
- Pooling on; command timeout configurable; no secrets in source.

## 8. Integrity hot spots

| Hot spot | Protection |
|---|---|
| Invoice / estimate number per prefix | `SEQUENCE` per prefix **or** counter row with `UPDLOCK, HOLDLOCK`; unique index on `(Prefix, AbsNumber)` (original has `IX_…_Prefix_AbsNumber_Id`) |
| Stock decrement / batch allocation | Single transaction with invoice+items+batches+`StockTransactions`; optional CHECK or app rule for negative stock per `AppSettings.WarnNegativeStock` |
| Cash register balance | Update register + insert `CashRegisterTransactions` in same UoW; `RowVersion` on register |
| Customer credit / store credit / advance | Update customer balances in same payment/return transaction; unique customer code |
| GRN → stock increase | GRN + GRNItems + batches + stock + optional supplier payment — one transaction |
| Sales return effects | Return header + lines + reverse stock + refund mode side-effects + invoice returned qty — one transaction |
| Concurrent terminals | App lock on migrate; optimistic concurrency on masters; no `MAX()+1` |

## 9. Slice plan (Phase 2 design → Phase 3 implement)

| Slice | Migration (indicative) | Tables (indicative) | Repository / wiring |
|---|---|---|---|
| 1 Connection + migrator | `0001_schema_version.sql` | `SchemaVersion`, `ConfigSettings` | `IDbConnectionFactory`, `DbMigrator`, settings load into `AppSettings` |
| 2 Users | `0002_users.sql` | Logins, LoginGroups, Employees, AccessRights* | Switch User; `LoginAccount` |
| 3 Locations / registers | `0003_locations.sql` | BusinessLocations, CashRegisters, Warehouses, Addresses | `StoreData.Locations` |
| 4 Catalogue | `0004_items.sql` | Items, Categories, MeasuringUnits, Tax*, ItemBatchs, ItemPrices, AlternateBarcodes | `ProductCatalog` load/save |
| 5 Customers | `0005_customers.sql` | Customers, CustomerGroups | `StoreData.Customers` |
| 6 Billing | `0006_sales.sql` | SalesInvoices, InvoiceItems, InvoiceItemBatchs, PaymentDetails, sequences | Save/Hold/Pick/Cancel/Estimate/Express Pay |
| 7 Cash / card | `0007_cash.sql` | CashRegisterTransactions, Traces, CreditCardSlips | Register amount, transfers, find-slip |
| 8 Returns | `0008_returns.sql` | SalesReturns (+ line strategy) | Sales Return Manager |
| 9 Purchasing | `0009_grn.sql` | Suppliers, GRNs, GRNItems, GRNBatchs, SupplierPayments | GRN window, supplier manager |
| 10 Stock docs | `0010_stock.sql` | StockTransfers*, StockTransactions | Stock pages |
| 11 Receive payment | `0011_receive.sql` | ReceivedPayments | Receive Payment + ledger queries |
| 12 Reports | `0012_reports.sql` | ReportDefs, sticker settings, images | Replace sample `ReportQueries` |
| 13 Remainder Set-Up | `0013_setup_misc.sql` | LookUpValues, Cheques, sparse stubs | TablePageSpec pages |

## 10. Risks and open questions

1. **Wide tables:** `SalesInvoices` (121 cols) / `InvoiceItems` (116) / `Items` (87). Phase 2 should keep columns SmartPOS reads/writes and stub the rest as NULL-able only if a screen might need them soon; avoid inventing UI for unused cols.
2. **Categories vs Collections:** confirm exact master table for item category tree against OM `Category` / screenshot Item Manager.
3. **Sales return line storage:** confirm whether returns use dedicated line table or InvoiceItems linkage — Phase 2 must read OM SalesReturn attributes (metadata already extracted).
4. **ReportDefs table name:** fuzzy match may be needed; verify before slice 12.
5. **Leftover `SmartPOSv1` DB:** drop only after user OK in Phase 3; take `.bak` first.
6. **Not verified in Phase 1:** live write round-trips, UI regression with DB, actual FK DDL compile on 2012, password hashing choice finalization.

## 11. Metadata artifacts

All under `reports/db-metadata/` (catalog / OM definition only — **no business row data**):

- `columns.csv` (722722 bytes)
- `core_indexes_sample.csv` (4808 bytes)
- `defaults.csv` (70496 bytes)
- `indexes.csv` (331712 bytes)
- `om_attributes.csv` (186057 bytes)
- `om_list_definitions.csv` (271044 bytes)
- `om_objects.csv` (29934 bytes)
- `om_objrefs.csv` (22895 bytes)
- `om_relationships.csv` (158031 bytes)
- `primary_keys.csv` (149847 bytes)
- `tables.csv` (43031 bytes)

## 12. What Phase 1 did NOT do

- No changes under `Infrastructure/`, `Services/`, or views.
- No INSERT/UPDATE/DELETE/DROP against any database.
- No reading of business rows from the original DB.
- No connection dialog, no NuGet package add yet (Phase 2/3).

