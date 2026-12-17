# HDPOS screen coverage check

Date: 15 December 2026. SmartPOSv1 commit 3093525 compared with `HDPOS_Investigation` (screenshots 01 to 21, `behaviour_map`, `button_audit`, the investigation report).

This was a reading of the code only. Nothing was built or run, because .NET can't be built here, so every status below is **unverified** until the app is built and opened on Windows. No app code was changed for this report.

## How to read the statuses

- **Built:** the screen exists, opens from the same place as in HDPOS, and its buttons work as far as the code shows.
- **Partial:** the screen exists, but some buttons or tabs say "not built yet", or a behaviour from the reference is missing. The row says what.
- **Placeholder:** the Set-Up button exists but opens the "This Set-Up function is not built yet in SmartPOS." page.
- **Missing:** no SmartPOSv1 screen for it at all.

Settings dialogs (folder 19) whose values are saved but not yet used anywhere are marked Built, with one note above that table.

## Summary

Every one of the 242 HDPOS screenshots has a SmartPOSv1 screen. None is missing and none opens a placeholder. Most gaps are buttons inside screens that still say "not built yet".

| Group | Built | Partial | Placeholder | Missing | Total |
|---|---|---|---|---|---|
| Screenshots (folders 01 to 21) | 131 | 111 | 0 | 0 | 242 |
| Set-Up modules hidden by default (named in 0052) | 0 | 0 | 20 | 0 | 20 |
| Same, after 17 Dec (built, layout inferred) | 20 | 0 | 0 | 0 | 20 |
| Set-Up module that opens the wrong screen (Receive Payments) | 0 | 0 | 0 | 1 | 1 |
| Dialogs with no screenshot (behaviour map and button audit) | 13 | 3 | 0 | 9 | 25 |

The Receive Payment Manager is counted in both the second-last and last rows; it is one screen.

### Per screenshot folder

| Folder | Built | Partial | Total |
|---|---|---|---|
| 01 Main Billing Screen | 10 | 12 | 22 |
| 02 Sales Invoice Manager | 0 | 4 | 4 |
| 03 Sales Return | 1 | 2 | 3 |
| 04 Receive Payment | 0 | 1 | 1 |
| 05 Test Sale Workflow | 13 | 9 | 22 |
| 06 Set-Up Hub | 7 | 1 | 8 |
| 07 Items | 4 | 4 | 8 |
| 08 GRN / Purchase | 3 | 4 | 7 |
| 09 Stock | 7 | 6 | 13 |
| 10 Cash Registers | 2 | 1 | 3 |
| 11 Customers | 1 | 2 | 3 |
| 12 Suppliers and Payments | 1 | 3 | 4 |
| 13 Business Location and Employees | 1 | 5 | 6 |
| 14 Reports | 15 | 6 | 21 |
| 15 XML4 Invoice Format Test | 21 | 0 | 21 |
| 16 Barcode Printing | 4 | 2 | 6 |
| 17 Set-Up page 2 | 3 | 15 | 18 |
| 18 Set-Up page 3 | 7 | 11 | 18 |
| 19 Settings | 26 | 11 | 37 |
| 20 Set-Up page 4 | 4 | 10 | 14 |
| 21 Dashboard and About | 1 | 2 | 3 |

### The most important gaps

- **Missing pickers on the billing screen:** Sales Executive (Employee Manager) and the Item Manager picker behind Item Name / Search Code `...`.
- **Missing dialogs:** Receive Payment Manager (Set-Up), Credit Card Transaction Detail, Denomination Calculator, Expiry Warning, Invoice Estimate Manager and Print Invoice As Token from Pictorial Billing, Category Tree picker.
- **Save & Print doesn't print** on returns, receive payment, cash transfer, GRN, stock documents and supplier payments.
- **Billing ignores offers, price lists and location tax overrides** even though those Set-Up screens save them.
- **20 hidden Set-Up modules are placeholders**, four of which billing points at: Gift Cards, Coupons, Loyalty Points and Round Offs.

The ranked list at the end gives the full order.

## 01 Main Billing Screen (22 screenshots)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0001 | Main invoice screen | `MainWindow.xaml`, `ViewModels/BillingViewModel.cs` | App start | Partial | Sales Executive `...` says "not built yet" (original opens Employee Manager). Item Name `...` shows SmartPOS's drop-down list and Search Code `...` adds by code; the original opens the Item Manager picker for both. An unknown barcode only shows red status text (ui-review 1.1). "Save & Print Estimate" caption clipped (ui-review 1.3). |
| 0002 | Composite Sales Return | `Views/CompositeSalesReturnWindow.xaml(.cs)`, `ViewModels/SalesReturnViewModel.cs` | Tool strip tile 1 | Partial | Accept & Print / Print, Select Item label, Send Email, Send SMS say "not built yet". F3 above MRP message differs (BM-1); Add All focus and second press differ (BM-2, BM-3); Expiry Warning not built (BM-5). |
| 0003 | Cash Register Amount Details | `Views/CashRegisterAmountWindow.xaml(.cs)` | Tile 2 | Partial | Print (F5) says "not built yet". |
| 0004 | Add New Cash Transfer | `Views/CashTransferWindow.xaml(.cs)` | Tile 3 | Partial | Save & Print does not print (BM-6). Empty-mode `...` to Manage Cash Register missing (BM-7). Show Additional Transaction Detail and its Credit Card Transaction Detail dialog missing. The original has Select All / Unselect All / Invert for cheques and for card slips; SmartPOS has one set plus Find slip. |
| 0005 | Change Cash Register warning (bill open) | `BillingViewModel.EnsureNoInvoiceInProgress` | Tile 4 with a bill open | Built | |
| 0006 | Sales Invoice Manager from tool strip | `Views/SalesInvoiceManagerWindow.xaml(.cs)` | Tile 5 | Partial | See 0007. |
| 0015 | Change Price (F3) | `Views/ChangePriceWindow.xaml(.cs)` | F3 or tile 8 | Partial | Price above MRP gives SmartPOS's own message, not `New MRP cannot be less than New Sales Price.` (BM-1). |
| 0016 | Change Business Location warning (bill open) | `BillingViewModel.EnsureNoInvoiceInProgress` | Tile 9 with a bill open | Built | |
| 0017 | Invoice Item Price (margin check) | `Views/ItemPriceWindow.xaml(.cs)` | Tile 10 (Show Purchase Price) | Built | |
| 0018 | Spot Discount Details | `Views/SpotDiscountWindow.xaml(.cs)` | Tile 11 | Built | |
| 0019 | Pictorial Billing | `Views/PictorialBillingWindow.xaml(.cs)` | Tile 13 | Partial | Tool bar differs from the audit: the original has Sales Invoice, Invoice Estimate, Print Invoice As Token and Sales Return (manager); SmartPOS has Sales Invoice, Current Cash Register Amount, Cash Register Transfer and Composite Sales Return. Sub categories (BM-11), Sales Executive `...` (BM-12), Print Invoice As Token (BM-13) not built. Item `...` filters the tile list instead of opening the Item Manager picker. Category tree `...` (Category Tree Manager) not wired. |
| 0020 | Main screen after Hold (F6) | `MainWindow.xaml` | F6 | Built | Holding does not ask for a Hold Invoice Note, so that column is blank in the manager. |
| 0021 | Change Business Location (after hold) | `Views/ChangeRegisterWindow.xaml(.cs)` (location mode) | Tile 9 | Built | |
| 0022 | Business Location Manager picker | `Views/BusinessLocationManagerView.cs` (`BusinessLocationManagerWindow`) | `...` in Change Business Location | Built | |
| 0023 | Change Cash Register (after hold) | `Views/ChangeRegisterWindow.xaml(.cs)` | Tile 4 | Built | |
| 0024 | Held Invoice list (F7) | `Views/HeldInvoicesWindow.xaml(.cs)` | F7 | Built | |
| 0231 | Manage Tool Strip Button | `Views/ManageToolStripWindow.xaml(.cs)` | Gear tile | Partial | Copy setup layout from another login says "not built yet" (one login in this build). |
| 0232 | Manage Tool Strip, available list (1) | same | Gear tile | Partial | The 37 extra buttons in `Models/ToolStripCatalogue.cs` can be added to the strip, but each one only says "not built yet" when pressed. |
| 0233 | Manage Tool Strip, available list (2) | same | Gear tile | Partial | As 0232. |
| 0234 | Manage Tool Strip, available list (3) | same | Gear tile | Partial | As 0232. |
| 0235 | Manage Tool Strip, available list (4) | same | Gear tile | Partial | As 0232. |
| 0242 | Main screen returned after tests | `MainWindow.xaml` | | Built | |

## 02 Sales Invoice Manager (4)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0007 | Sales Invoice Manager (maximized) | `Views/SalesInvoiceManagerWindow.xaml(.cs)` | Tile 5; Set-Up > Sales Invoices | Partial | Edit Sales Invoice, both Export Invoice Item For GRN tiles, Clear Old Shopping Cart, Change Customer and Show KOTs say "not built yet". Web Order always empty. Hold Invoice Note always blank. |
| 0008 | Sales Invoice Details | `Views/InvoiceDetailsWindow.xaml(.cs)` | Enter, F8 or double-click a row | Partial | Print Delivery Challan (F7), Send email / SMS, both Export for GRN tiles, Return Selected Item, View Composite Sales Return, Show Item Manager, Change Customer, Show KOTs, View Related Time Token, View Customer Item, Business Location and Cash Register `...`, Finance Agency link and both Sales Executive links say "not built yet". |
| 0009 | Show Tax Definition | `Views/TaxDefinitionWindow.xaml(.cs)` | Show Tax Detail, or Enter on a line | Partial | View Tax Definition shows a message, not a tax setup screen. |
| 0010 | View Ledger (customer) | `Views/ViewLedgerWindow.xaml(.cs)` | Customer Ledger tile | Partial | Select Company, Select Business Location and Select Financial Account `...`, Print (F5) and Apply Time Range say "not built yet". |

## 03 Sales Return (3)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0011 | Sales Return Manager | `Views/SalesReturnManagerWindow.xaml(.cs)` | Tile 6; Set-Up > Sales Returns | Built | Columns after Return Amount are guesses (cut off in the reference). |
| 0012 | View Sales Return | `Views/CompositeSalesReturnWindow.xaml(.cs)` (view mode) | View / Enter in the manager | Partial | Print not built. |
| 0013 | New Sales Return | same (new mode) | Add in the manager | Partial | Item and return discount dialogs, printing, Composite Print / Email / SMS not built (BM-8). |

## 04 Receive Payment (1)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0014 | Receive Payment | `Views/ReceivePaymentWindow.xaml(.cs)`, `ViewModels/ReceivePaymentViewModel.cs` | Tile 7 | Partial | Invert Invoice Selection tile missing (BM-9). Save & Print does not print (BM-10). Exchange and Finance tabs say "not built yet". Penalty columns always 0.00. |

## 05 Test Sale Workflow (22)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0025 | Item Name autocomplete | `MainWindow.xaml` suggestion list | Type in Item Name | Partial | The original also fills the rest of the name into the box as selected text. |
| 0026 | Select Item With Batch | `Views/BatchPickerWindow.xaml(.cs)` | Picking a batch item | Partial | Add Batch tile says "not built yet". |
| 0027 | Enter batch quantity (F2) | `Views/QuantityWindow.xaml(.cs)` | F2 | Built | |
| 0028 | Invoice with two lines | `MainWindow.xaml` | | Built | |
| 0029 | Item Stock Details (Show Stock) | `Views/StockDetailsWindow.xaml(.cs)` | Show Stock | Partial | Page buttons "1" and "→" and the taller rows of the reference are missing. |
| 0030 | Show Tax Details | `MainWindow.xaml` (extra columns) | Show Tax Details | Built | Column widths not re-measured. |
| 0031 | Show Offer Details (F12) | `MainWindow.xaml` offer panel | F12 | Partial | The panel is built, but billing never applies offers, so it always says there are none. |
| 0032 | Customer Manager picker | `Views/CustomerManagerView.cs` (`CustomerManagerWindow`) | Customer `...` | Partial | Picking works. Many tiles say "not built yet" (see 0084). |
| 0033 | Wholesale prices applied | `BillingViewModel` repricing | Picking a Wholesale customer | Built | |
| 0034 | Pay Now (F8) | `Views/PayNowWindow.xaml(.cs)`, `ViewModels/PayNowViewModel.cs` | F8 | Partial | Sales Executive `...` disabled (original opens Employee Manager). Pick Message and Denomination Calculator say "not built yet". Send email / SMS to customer not built. |
| 0035 | Pay Now, Card tab | `Views/PaymentTabs.xaml(.cs)` | Card tab | Built | |
| 0036 | Pay Now, Cheque tab | same | Cheque tab | Built | |
| 0037 | Pay Now, Store Credit tab | same | Store Credit tab | Built | |
| 0038 | Pay Now, Advance Amount tab | same | Advance Amount tab | Built | |
| 0039 | Pay Now, Approved Pending tab | same | Approved Pending tab | Partial | Finance agency fields disabled (no finance agencies; the Finance Agencies module is a placeholder). |
| 0040 | Pay Now, Gift Card tab | same | Gift Card tab | Partial | The tab is there, but the Gift Cards module behind it is a placeholder. |
| 0041 | Pay Now, Bank Transfer tab | same | Bank Transfer tab | Built | |
| 0042 | Pay Now, Food Coupon tab | same | Food Coupon tab | Built | |
| 0043 | Pay Now, more tabs | same | ▶ scroll | Partial | Sales Return, Exchange and Finance tabs say "not built yet". |
| 0044 | Pay Now, cash 500 entered | same | | Built | |
| 0045 | Returnable Amount | `Views/ReturnableAmountWindow.xaml(.cs)` | Save Invoice (F8) | Built | |
| 0046 | Main screen after save | `MainWindow.xaml` | | Built | |

## 06 Set-Up Hub (8)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0047 | Set-Up page 1 | `Views/SetUpWindow.xaml(.cs)`, `Models/SetUpModule.cs` | Set-Up button | Partial | Restore Database says "not built yet"; Backup Database writes no file (no database yet). |
| 0048 | Set-Up page 2 | same | Page dot 2 | Built | Modules: see folder 17. |
| 0049 | Set-Up page 3 | same | Page dot 3 | Built | Modules: see folder 18. |
| 0050 | Set-Up page 4 | same | Page dot 4 | Built | Modules: see folder 20. |
| 0051 | Setup Button Reorder Manager | `Views/SetupReorderWindow.xaml(.cs)` | Reorder tile | Built | |
| 0052 | Reorder Manager with hidden modules | same | Show Hidden Buttons | Built | The 20 hidden modules can be shown, but each opens the placeholder page (next table). |
| 0227 | Set-Up search, no result | `Views/SetUpWindow.xaml(.cs)` | Search tile | Built | |
| 0236 | Set-Up reopened | `Models/SetUpModule.cs` (`SetUpLayout`) | Set-Up button again | Built | |

### Set-Up modules that are hidden by default (named in 0052, no screenshot of their own)

Update 17 Dec 2026: all 20 now open list pages (`Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`, `Services/StoreData.HiddenModules.cs`, REVIEW F97 to F106). There is no HDPOS screenshot of any of them, so their layout is inferred.

| Module | Status | Touches billing? |
|---|---|---|
| Coupons | Built, layout inferred, no HDPOS screenshot | Yes: Apply Coupon To Invoice (F122) |
| Gift Cards | Built, layout inferred, no HDPOS screenshot | Yes: Pay Now / Receive Payment Gift Card tab, sales return gift card (F114, F119) |
| Loyalty Points | Built, layout inferred, no HDPOS screenshot | Yes: earning (F116), Redeem / Adjust (F121) |
| Round Offs | Built, layout inferred, no HDPOS screenshot | Yes: applied on save (F115) |
| Exchange Items | Built, layout inferred, no HDPOS screenshot | Exchange tab not built |
| Finance Agencies | Built, layout inferred, no HDPOS screenshot | Finance tab not built |
| Packages | Built, layout inferred, no HDPOS screenshot | Opens from the tool strip; selling on a bill not built |
| Customer Receipts | Built, layout inferred, no HDPOS screenshot | Opens from the tool strip (F123) |
| Dining Tables | Built, layout inferred, no HDPOS screenshot | Restaurant only |
| Appointments | Built, layout inferred, no HDPOS screenshot | No |
| Penalties | Built, layout inferred, no HDPOS screenshot | Not used by Receive Payment yet |
| Make Plans | Built, layout inferred, no HDPOS screenshot | No |
| Customer Items | Built, layout inferred, no HDPOS screenshot | No |
| Make & Break | Built, layout inferred, no HDPOS screenshot | Break Invoice Item not built |
| Notes | Built, layout inferred, no HDPOS screenshot | No |
| Labels | Built, layout inferred, no HDPOS screenshot | Opens from the Add Label tool strip button (F123) |
| CR Sessions | Built, layout inferred, no HDPOS screenshot | Opens from Start / End / Open Cash Register (F123) |
| Wish Lists | Built, layout inferred, no HDPOS screenshot | No |
| Data Movement | Built, layout inferred, no HDPOS screenshot | No |
| Transfer Data | Built, layout inferred, no HDPOS screenshot | No |

### Set-Up modules on pages 1 to 4 that open the wrong screen

| Module | Original (behaviour map `25_Set_Up/deep/p1_07`) | SmartPOS | Status |
|---|---|---|---|
| Receive Payments | A Receive Payments manager list: Add, Delete Receive Payment, Cancel Receive Payment, Show In Date Range, search | `Views/ReceivePaymentManagerView.cs` (F117), columns our own | Built |

## 07 Items (8)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0053 | Item Manager | `Views/ItemManagerView.xaml(.cs)` | Set-Up > Items | Partial | 16 tiles say "not built yet" (Bill Of Material, Send to Weighing Scale, Sort Definition, Upload Items, Item Group, Purchase Return History, Purchase Order History, Label Manager, Item Sales Graph, Merge Items, Item Variants, Variant Groups, Customer Wise Item Price, Item Expiry Report, Upload Item Pictures, Show Items As Tiles). 16 tile names from the deep pass are not found (Create Collection, Show Categories Tree, View Sales Tax Structure and others). No picker mode, so it cannot serve the billing screen's `...` buttons. |
| 0054 | Add New Item | `Views/ItemFormWindow.xaml(.cs)` | Add tile | Partial | Take Picture with Attached Camera, Item Fields, Item Name Template, Group Name Template, Regional Language Settings and Add Item Price say "not built yet". Esc does not close it (ui-review 2.2). |
| 0055 | Category Manager picker | `Views/CategoryManagerWindow.xaml(.cs)` | Category `...` in the item form | Built | |
| 0056 | Tax Manager picker | `Views/TaxManagerWindow.xaml(.cs)` | Tax `...` in the item form | Partial | Lower Tax Rate and Raise Tax Rate say "not built yet". |
| 0057 | Add New Item, filled | `Views/ItemFormWindow.xaml(.cs)` | | Partial | As 0054. |
| 0058 | Item Manager after save | `Views/ItemManagerView.xaml(.cs)` | | Built | |
| 0059 | Bulk Edit | `Views/BulkEditWindow.xaml(.cs)` | Bulk Edit tile | Built | |
| 0060 | Item Sales History | `Views/SalesInvoiceManagerWindow.xaml(.cs)` filtered by item | Item Sales History tile | Built | |

## 08 GRN / Purchase (7)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0061 | GRN Manager | `Views/GrnManagerView.xaml(.cs)` | Set-Up > GRN | Partial | Add GRN From Purchase Order and Add GRN By Template say "not built yet". Not found: Add Simple GRN, Complete Edit GRN, Delete GRN with Matching Search Criteria, Make Payment To Selected Supplier. |
| 0062 | New GRN (empty) | `Views/GrnWindow.xaml(.cs)` | Add GRN tile | Partial | Receive with existing Purchase Order, Calculator, Import Items From Excel, Set Expiry Dates, Item Variants not built. |
| 0063 | New GRN, item added by barcode | same | | Built | |
| 0064 | Supplier Management picker | `Views/SupplierManagerView.cs` (`SupplierManagerWindow`) | Supplier `...` | Partial | Picking works; Mail, Purchase Order History and Merge Suppliers tiles say "not built yet". |
| 0065 | New GRN ready to save | `Views/GrnWindow.xaml(.cs)` | | Partial | Save & Print saves but does not print. |
| 0066 | Manage Cash Register picker | `Views/CashRegisterManagerView.cs` (`CashRegisterManagerWindow`) | Pay In Cash | Built | |
| 0067 | GRN Manager after save | `Views/GrnManagerView.xaml(.cs)` | | Built | |

## 09 Stock (13)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0068 | Manage Stock | `Views/ManageStockView.xaml(.cs)` | Set-Up > Manage Stock | Partial | 7 tiles say "not built yet" (Import Stock From Excel, Dump Stock, Stock Transfer Request, Purchase Return, Transfer Stock To Another Business Location, Label Designer, Print Labels For Listed Stock). Not found: Reset Stock, Batch Wise Stock Detail, Pick Held Stock Correction, Stock Purchase Value and 6 more. |
| 0069 | Stock Drill Down | `Views/StockDrillDownWindow.xaml(.cs)` | Drill Down tile | Partial | Edit Item and Find Item In Item Manager say "not built yet"; only the Default category tree. |
| 0070 | Stock Transaction Ledger | `Views/StockLedgerWindow.xaml(.cs)` | Ledger tile | Partial | Print says "not built yet". |
| 0071 | Stock Correction confirm | `Views/ManageStockView.xaml.cs` | Stock Correction tile | Built | |
| 0072 | "Warehouse not found." | same | With All Warehouses selected | Built | |
| 0073 | Stock Correction form | `Views/StockDocumentWindow.xaml(.cs)` (correction mode) | | Partial | Import Items From Excel, Create New Item, Scan Items With Mobile Phone and printing not built. |
| 0074 | Transfer Stock Manager | `Views/TransferStockView.cs` | Set-Up > Transfer Stock | Partial | Stock transfer request (add / receive / complete), Dump Stock, Import from Excel, View Transit Documents not built. |
| 0075 | Warehouse To Warehouse Stock Transfer | `Views/StockDocumentWindow.xaml(.cs)` (transfer mode) | Add tile | Partial | Printing and sending by email not built; same three form tiles as 0073. |
| 0076 | Warehouse picker (From) | `Views/WarehouseManagerView.cs` (`WarehousePickerWindow`) | From `...` | Built | |
| 0077 | Warehouse picker (To) | same | To `...` | Built | |
| 0078 | Change Item Quantity (F2) | `Views/QuantityWindow.xaml(.cs)` | F2 | Built | |
| 0079 | Transfer filled | `Views/StockDocumentWindow.xaml(.cs)` | | Built | |
| 0080 | Transfer Stock Manager after save | `Views/TransferStockView.cs` | | Built | |

## 10 Cash Registers (3)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0081 | Manage Cash Register | `Views/CashRegisterManagerView.cs` | Set-Up > Cash Registers | Partial | Estimates, Advance Booking and Purchases Returns tiles, Edit Cash Register and Mark as Not In Use not built. Printing the amount not built. |
| 0082 | Cash Register Transaction | `Views/CashRegisterTransactionWindow.xaml(.cs)` | Transactions tile | Built | |
| 0083 | Add New Cash Register | `Views/CashRegisterManagerView.cs` (`DetailFormWindow`) | Add tile | Built | |

## 11 Customers (3)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0084 | Customer Manager | `Views/CustomerManagerView.cs` | Set-Up > Customers | Partial | Not built: Customer Documents, Sales Executive, Redeem and Adjust Loyalty Points, Import Customers, Print Customer Labels, the four email / SMS tiles, Customer Offers, Customer Group Tree, Advanced Filter. Not found: Invoice History, Convert Store Credit To Cash, Appointment History, Sold Package History, Show Filters. |
| 0085 | Add New Customer | same (`DetailFormWindow`) | Add tile | Partial | Take Picture with Attached Camera, Attachments and Customer Fields say "not built yet". |
| 0086 | Loyalty Transaction Details | `Views/LoyaltyTransactionWindow.xaml(.cs)` | Loyalty tile (enrolled customer) | Built | |

## 12 Suppliers and Payments (4)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0087 | Supplier Management | `Views/SupplierManagerView.cs` | Set-Up > Suppliers | Partial | Upload Suppliers, both mail tiles, Purchase Order History and Merge Suppliers not built. Not found: View Credit Notes, View Purchase Returns, Show Filters. |
| 0088 | Supplier Information | same (`DetailFormWindow`) | View / Edit tile | Partial | Send SMS, Send Email, Attachments and Supplier Fields say "not built yet". |
| 0089 | Make Payments Manager | `Views/MakePaymentsView.cs` | Set-Up > Make Payments | Built | |
| 0090 | Make Payment To Supplier | `Views/MakePaymentsView.cs` (`MakePaymentWindow`) | Add tile | Partial | Discount and Credit Notes tabs say "not built yet"; Pick Message and printing the voucher not built. |

## 13 Business Location and Employees (6)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0091 | Business Location Manager | `Views/BusinessLocationManagerView.cs` | Set-Up > Business Location | Built | |
| 0092 | View Business Location Details | same (form) | View tile | Partial | Printer, SMS, Email and Email Template settings, Second Receipt / Invoice / Sales Return report formats, Invoice Printer Settings, Additional Receipt Printers and Attachments say "not built yet". |
| 0093 | Business Location, Document settings | same (form) | | Partial | As 0092. |
| 0094 | Employee Manager | `Views/EmployeeManagerView.cs` | Set-Up > Employees | Partial | Upload, both mail tiles and Merge Employees not built; Show Filters not found. No picker mode, so billing's Sales Executive `...` cannot use it. |
| 0095 | Add New Employee | same (form) | Add tile | Partial | Take Picture, User Fields and Attachments say "not built yet". |
| 0096 | Access Rights | `Views/AccessRightsView.cs` | Set-Up > Access Rights | Partial | Import and Reset template tiles not built. Rules are saved but the billing screen never checks them. |

## 14 Reports (21)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0097 | Report Manager | `Views/ReportManagerView.cs` | Set-Up > Reports | Partial | New Script Report and Linked Folders say "not built yet". |
| 0098 | Report Manager, Sales Invoice group | same | Group list | Built | |
| 0099 | Report Manager, page 2 | same | Next Page | Built | |
| 0100 | Report Manager, page 2 bottom | same | | Built | |
| 0101 | Set Parameter Values | `Views/ReportParameterWindow.cs` | Run Report | Partial | Email Pdf and SMS say "not built yet"; Text works for text reports only. |
| 0102 | Print preview, 3 inch invoice | `Views/PrintPreviewWindow.cs` | Preview | Built | |
| 0103 | Print preview zoom | same | Zoom | Built | |
| 0104 | Modify Report (query) | `Views/ModifyReportWindow.cs` | Modify tile | Partial | Query parts are kept but do not change the rows; every report runs from a fixed SmartPOS source. |
| 0105 | Report Layout Designer | `Views/ReportLayoutDesignerWindow.cs` | Design tile | Partial | Table and Conditional Group elements say "not built yet"; unit fixed to Pixel. |
| 0106 | Report Layout Designer, maximized | same | | Partial | As 0105. |
| 0107 | Designer, page properties | same | | Partial | As 0105. |
| 0108 | Show Layout XML | `Views/LayoutXmlWindow.cs` | Show Layout XML | Built | |
| 0109 | Layout XML, footer and total fields | same | | Built | |
| 0110 | Selected Fields list (1) | `Views/ReportLayoutDesignerWindow.cs` | | Built | |
| 0111 | Selected Fields list (2) | same | | Built | |
| 0112 | Selected Fields list (3) | same | | Built | |
| 0113 | Selected Fields list (4) | same | | Built | |
| 0114 | Selected Fields list (5) | same | | Built | |
| 0131 | Report search error | `Views/ReportManagerView.cs` | Search | Built | The reference shows a bug here; SmartPOS searches without the error on purpose. |
| 0132 | Choose Report Action | `Views/ReportParameterWindow.cs`, `ReportManagerView.cs` | Run a report with no parameters | Built | |
| 0133 | Report result grid (profit analysis) | `Views/ReportResultWindow.cs` | Run | Built | |

## 15 XML4 Invoice Format Test (21)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0115 | Report Manager, clone Sales Invoice | `Views/ReportManagerView.cs` | Clone tile | Built | |
| 0116 | Layout Designer on the copy | `Views/ReportLayoutDesignerWindow.cs` | Design tile | Built | |
| 0117 | Selected Fields list (1) | same | | Built | |
| 0118 | Selected Fields list (2) | same | | Built | |
| 0119 | Selected Fields list (3) | same | | Built | |
| 0120 | Selected Fields list (4) | same | | Built | |
| 0121 | Selected Fields list (5) | same | | Built | |
| 0122 | Layout Xml Input Form | `Views/LayoutXmlWindow.cs` | Set Layout XML | Built | |
| 0123 | Layout Xml Input Form, XML4 pasted | same | | Built | The XML4 text itself is not shipped (it holds a real shop's details); sample layouts are SmartPOS's own. |
| 0124 | Designer, XML4 applied | `Views/ReportLayoutDesignerWindow.cs` | | Built | |
| 0125 | Designer, XML4 bands zoom | same | | Built | |
| 0126 | Modify Report after layout save | `Views/ModifyReportWindow.cs` | | Built | |
| 0127 | Report list, copy renamed | `Views/ReportManagerView.cs` | | Built | |
| 0128 | Set Parameter Values for XML4 | `Views/ReportParameterWindow.cs` | | Built | |
| 0129 | XML4 print preview | `Views/PrintPreviewWindow.cs` | | Built | |
| 0130 | XML4 preview, zoom issues | same | | Built | Overlaps follow the XML, as in the reference. |
| 0237 | Report list, two test copies | `Views/ReportManagerView.cs` | | Built | |
| 0238 | Layout Xml Input Form, corrected | `Views/LayoutXmlWindow.cs` | | Built | |
| 0239 | Designer, corrected XML applied | `Views/ReportLayoutDesignerWindow.cs` | | Built | |
| 0240 | Corrected XML4 preview | `Views/PrintPreviewWindow.cs` | | Built | |
| 0241 | Corrected XML4 preview zoom | same | | Built | |

## 16 Barcode Printing (6)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0134 | Sticker Sheet Settings | `Views/BarcodePrintingView.cs` | Set-Up > Barcode Printing | Partial | Rate Card Mapping tile not found (deep pass). |
| 0135 | Add New Sticker Sheet Setting | `Views/StickerSheetWindow.cs` | Add tile | Partial | Add From Purchase Order not built (no purchase-order receiving). |
| 0136 | Sticker error, no layout | same | | Built | Message wording not compared again in this pass. |
| 0137 | Report Navigator (sticker layouts) | `Views/ReportManagerView.cs` (navigator) | Design `...` | Built | |
| 0138 | Sticker print preview 48x24 | `Views/PrintPreviewWindow.cs` | Preview | Built | |
| 0139 | Sticker preview zoom | same | | Built | |

## 17 Set-Up page 2 (18)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0140 | Warehouses | `Views/WarehouseManagerView.cs` | Set-Up > Warehouses | Built | |
| 0141 | Item Locations | `Views/SetUpPages2.cs` `ItemLocationsView` | Set-Up > Item Locations | Partial | Export and Import Item Location not found. |
| 0142 | Cheques | `Views/SetUpPages2.cs` `ChequesView` | Set-Up > Cheques | Partial | Deposit To Bank, Mark As Received / Cleared / Bounced and Return To Customer not found. |
| 0143 | Transfer Cash | `Views/SetUpPages2.cs` `TransferCashView` | Set-Up > Transfer Cash | Partial | Delete Transfer Document not found. |
| 0144 | Financial Accounts | `Views/SetUpListSpecs.cs` (`TablePageView`) | Set-Up > Financial Accounts | Partial | Import, export and merge say "not built yet"; combined ledgers and category filters not found. |
| 0145 | Financial Transactions (GRN postings) | `Views/SetUpPages2.cs` `FinancialTransactionsView` | Set-Up > Financial Transactions | Partial | Add / Delete FA Transaction, FA Transaction Document, Manage Issued Cheques not found. |
| 0146 | Financial Transactions (sales postings) | same | | Partial | As 0145. |
| 0147 | Sortings | `Views/SetUpListSpecs.cs` | Set-Up > Sortings | Partial | A list of seeded rows; making a sorting is not built. |
| 0148 | Categories | `Views/CategoryManagerWindow.xaml(.cs)` | Set-Up > Categories | Built | |
| 0149 | Reorder Management | `Views/SetUpPages2.cs` `ReorderManagementView` | Set-Up > Reorder Manager | Partial | Export and Import Assign Reorder Quantity not found. |
| 0150 | Stock Transactions | `Views/SetUpPages2.cs` `StockTransactionsView` | Set-Up > Stock Transactions | Partial | Category / collection filter tiles not found. |
| 0151 | Stock Ledger | `Views/StockLedgerWindow.xaml(.cs)` | Set-Up > Stock Ledger | Partial | Print not built. |
| 0152 | Purchase Orders | `Views/SetUpListSpecs.cs`, `Views/SetUpForms.cs` | Set-Up > Purchase Orders | Partial | Create GRN and Cancel PO Item not found; printing a PO not built. |
| 0153 | New General PO | `Views/SetUpForms.cs` | Add tile | Partial | Item Note and Add Item Variants say "not built yet". |
| 0154 | Purchase Returns | `Views/SetUpListSpecs.cs` | Set-Up > Purchase Returns | Partial | A list of seeded rows; making, editing, deleting and converting a purchase return not built. |
| 0155 | Credit Card Slips | `Views/SetUpPages2.cs` `CreditCardSlipsView` | Set-Up > Credit Card Slips | Partial | All 5 tile names not found (Mark As Received, Mark As Transferred, Show Additional Transaction Detail and 2 more). |
| 0156 | Measuring Units | `Views/SetUpPages2.cs` `MeasuringUnitsView` | Set-Up > Measuring Units | Partial | Export, Import and Modify Measuring Unit not found. |
| 0157 | Customer Groups | `Views/CustomerManagerView.cs` `CustomerGroupManagerView` | Set-Up > Customer Groups | Built | |

## 18 Set-Up page 3 (18)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0158 | Offers | `Views/SetUpListSpecs.cs` | Set-Up > Offers | Partial | Clone and Delete Offer not found. Offers are saved but billing never applies them. |
| 0159 | Tax Management | `Views/SetUpPages34.cs` `TaxManagementView` | Set-Up > Tax Management | Partial | Location tax overrides are saved but billing uses the item's own rate. |
| 0160 | Banks | `Views/SetUpListSpecs.cs` | Set-Up > Banks | Partial | Manage Bank Reconciliation not found. |
| 0161 | Add New Offer | `Views/SetUpForms.cs` `OfferWindow` | Add tile | Built | |
| 0162 | Manage Offer Type | `Views/SetUpListSpecs.cs` `OfferTypes()` | Offer Type `...` | Built | |
| 0163 | Manage Offer Type, bottom | same | | Built | |
| 0164 | Bank Accounts | `Views/SetUpListSpecs.cs` | Set-Up > Bank Accounts | Built | |
| 0165 | Daily Sales | `Views/SetUpPages34.cs` `DailySalesView` | Set-Up > Daily Sales | Partial | Print says "not built yet"; Daily Sales Drill Down, View Sales Invoices, View Sales Returns not found. |
| 0166 | Profit and Loss, item wise | `Views/SetUpPages34.cs` `ItemProfitLossView` | Set-Up > Profit & Loss | Built | |
| 0167 | Document Notes | `Views/SetUpListSpecs.cs` | Set-Up > Document Notes | Built | |
| 0205 | Estimates | `Views/EstimateManagerView.xaml(.cs)` | Set-Up > Estimates | Partial | Convert to invoice works; printing, PDF, email and SMS not built. |
| 0206 | Deliveries | `Views/SetUpListSpecs.cs` | Set-Up > Deliveries | Built | |
| 0207 | SMS | `Views/SetUpListSpecs.cs` | Set-Up > SMS | Partial | Sending and Reply not built. |
| 0208 | Databases | `Views/SetUpListSpecs.cs` | Set-Up > Databases | Partial | Switch to selected / current database and Delete not built (no database yet). |
| 0209 | Access Requests | `Views/SetUpListSpecs.cs` | Set-Up > Access Requests | Partial | Approving a request not built. |
| 0210 | Schedules | `Views/SetUpListSpecs.cs` | Set-Up > Schedules | Partial | Running a schedule does not send email or SMS; Clone Scheduler and RunTask not found. |
| 0211 | Tax Structures | `Views/SetUpListSpecs.cs` | Set-Up > Tax Structures | Partial | Clone Tax Structure not found. |
| 0212 | Companies | `Views/SetUpListSpecs.cs` | Set-Up > Companies | Partial | Manage Logins not found. |

## 19 Settings (37)

Every dialog is drawn by `SettingsWindow` from `Views/SettingsDialogs.cs` and opened from the Settings hub (Set-Up > Settings).
Values are saved in `Models/AppSettings.cs`, but most of them change nothing in the app yet (ui-review 4.2). That is noted once
here instead of on every row; a row is Partial only when the dialog itself lacks something.

| Ref | HDPOS screen | Status | What's missing |
|---|---|---|---|
| 0168 | System Settings hub (27 buttons) | Built | |
| 0169 | Invoice Settings, page 1 | Built | |
| 0170 | Invoice Settings, page 2 | Built | |
| 0171 | Invoice Settings, page 3 | Built | |
| 0172 | Invoice Settings, Customer Display | Partial | Only the Idle tab is drawn; In Progress and Complete are not. |
| 0173 | Printer Setting | Built | |
| 0174 | Currency Setting | Built | Formats are saved but screens use the system format. |
| 0175 | Technical Settings, Application | Partial | Install Sql Server and Convert Database To SQL say "not built yet". |
| 0176 | Technical Settings, Database | Partial | As 0175. |
| 0177 | General Settings, Application | Built | |
| 0178 | General Settings, Advance Functionalities | Built | |
| 0179 | General Settings, Item Definition | Built | |
| 0180 | General Settings, All Documents | Built | |
| 0181 | General Settings, Label | Built | |
| 0182 | General Settings, Stock Transfer | Built | |
| 0183 | General Settings, Customer Item | Built | |
| 0184 | General Settings, Employee | Built | |
| 0185 | Date Format Setting | Partial | "Apply date to existing records" not found. |
| 0186 | Backup Setting | Built | No backup file is written (no database). |
| 0187 | Email Setting Manager | Partial | Sending email not built. |
| 0188 | Weighing Scale Setting | Built | |
| 0189 | Code Format | Built | |
| 0190 | Manage FA User Field | Built | |
| 0191 | Manage Item User Field | Built | |
| 0192 | Manage Customer User Field | Built | |
| 0193 | Manage Supplier User Field | Built | |
| 0194 | Manage Customer Item User Field | Built | |
| 0195 | Rearrange Setup (Reorder Manager) | Partial | `Copy setup layout from "login"` not found. |
| 0196 | Cloud Settings (online shop sync) | Partial | Sync not built. |
| 0197 | Pole Display Setting | Built | |
| 0198 | User Interface Setting | Partial | Change Logo and Change Font not built; new colours only apply after a restart, which is not built. |
| 0199 | Online Shop Settings | Partial | eShop buttons not built; the support sentence is left out. |
| 0200 | Financial Account Settings | Built | |
| 0201 | Category Tree Manager | Built | |
| 0202 | Send Sms Setting | Partial | Gateway Password is not stored. |
| 0203 | Additional Licenses | Partial | No licence key is ever accepted. |
| 0204 | Manage TimeToken User Field | Built | |

## 20 Set-Up page 4 (14)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0213 | Balance Sheet / P&L / Trial Balance | `Views/SetUpPages34.cs` `StatementView` | Set-Up > Balance Sheet | Built | |
| 0214 | Profit and Loss statement | same | | Built | "Use FIFO To Get Stock Value" is shown but changes nothing. |
| 0215 | Collections | `Views/SetUpPages34.cs` `CollectionsView` | Set-Up > Collections | Partial | Clone, Export (all / selected) and Import Collection not found. |
| 0216 | Event Logs | `Views/SetUpListSpecs.cs` | Set-Up > Event Logs | Partial | Event Setting not found. |
| 0217 | Price Lists (Wholesale) | `Views/SetUpPages34.cs` `PriceListsView` | Set-Up > Price Lists | Partial | Edit / Delete Item Price, Export and Upload Item Price List not found. Billing only applies the Wholesale group discount, not the lists. |
| 0218 | Time Token | `Views/SetUpListSpecs.cs` | Set-Up > Time Token | Partial | 7 tile names not found (Add, View, Edit, Delete, Mark As Completed and 2 more); invoicing a token not built. |
| 0219 | Credit Note | `Views/SetUpListSpecs.cs` | Set-Up > Credit Note | Partial | View and Cancel Supplier Credit Note not found. |
| 0220 | Supplier Cheque | `Views/SetUpListSpecs.cs` | Set-Up > Supplier Cheque | Partial | 6 tile names not found (Mark As Issued / Cleared / Cancelled, Print Selected Cheque, Cheque History, Apply Issue Date). |
| 0221 | Graph Manager | `Views/SetUpPages34.cs` `GraphManagerView` | Set-Up > Graph | Partial | Clone Graph, Modify Graph, New Graph Group and Remove Graphs From Group not found. |
| 0222 | Time In Time Out | `Views/SetUpListSpecs.cs` | Set-Up > Time In Time Out | Partial | Add, Edit, Delete and View Time In Time Out not found. |
| 0223 | Drill Downs | `Views/SetUpListSpecs.cs` | Set-Up > Drill Downs | Partial | Clone, Modify and New Drill Down not found. |
| 0224 | Graph parameters | `Views/ChartControl.cs` (Set Parameter Values) | Run Graph | Built | |
| 0225 | Select Cash Register picker | same | Cash Register `...` | Built | |
| 0226 | Graph View (pie) | `Views/ChartControl.cs` | | Partial | Print, PDF, mail and export say "not built yet"; Transparency and Rotate X / Y change nothing. |

## 21 Dashboard and About (3)

| Ref | HDPOS screen | SmartPOSv1 file | How it opens | Status | What's missing |
|---|---|---|---|---|---|
| 0228 | DashBoard | `Views/DashboardAboutWindows.cs` `DashboardWindow` | Set-Up footer DashBoard | Partial | Tile icons are probably blank because `FormBits.Tile` passes an Image object where the style wants a path (ui-review 4.1). |
| 0229 | DashBoard, maximized | same | | Partial | As 0228. |
| 0230 | About Us | `DashboardWindow.cs` `AboutWindow` | Set-Up footer About Us | Built | Email and website are placeholders until real ones are given. |

## Dialogs with no screenshot of their own (from the behaviour map and button audit)

| HDPOS dialog | Where the original opens it | SmartPOSv1 | Status | What's missing |
|---|---|---|---|---|
| Employee Manager picker (Select Employee) | Sales Executive `...` on the main screen, Pay Now and Pictorial Billing | see REVIEW | Built (F107) | |
| Item Manager picker (OK F8 / Cancel) | Item Name `...` and Search Code `...` on the main screen; Item `...` in Pictorial Billing | see REVIEW | Built (F108) | |
| Category Tree Manager picker | Category `...` in Pictorial Billing | see REVIEW | Built (F109) | |
| Invoice Estimate Manager | Invoice Estimate tile in Pictorial Billing | see REVIEW | Built (F109) | |
| Print Invoice As Token | Pictorial Billing tool bar | see REVIEW | Built (F109), slip layout our own | |
| Credit Card Transaction Detail | Show Additional Transaction Detail in Cash Transfer and Credit Card Slips | see REVIEW | Built (F110) | |
| Expiry Warning | Adding an expired batch in Composite Sales Return | Not built (BM-5) | Missing | |
| Denomination Calculator | Pay Now | see REVIEW | Built (F112) | |
| Receive Payment Manager | Set-Up > Receive Payments | see REVIEW | Built (F117) | |
| Manage Document Note (picker) | Pick Message in Pay Now and Make Payment | see REVIEW | Built (F111) | |
| Login | Start of the app | SmartPOS has its own login form; one login only | Partial | Copying layouts between logins is not possible. |
| Message boxes | Everywhere | see REVIEW | Built (F88) | |
| Advanced Search | Item Manager and others | `Views/AdvancedSearchWindow.cs` | Built | |
| Missing Sales Invoice Numbers | Sales Invoice Manager | `Views/SalesInvoiceManagerWindow.xaml.cs` | Built | |
| Select Sales Invoice picker | Composite Sales Return | `Views/PickerWindow.cs` | Built | |
| Select Item By Name | Several forms | `Views/SelectItemByNameWindow.cs` | Built | |
| Select Warehouse | Stock forms | `Views/WarehouseManagerView.cs` | Built | |
| Tax Manager from Composite Sales Return | View Tax | `Views/TaxManagerWindow.xaml(.cs)` | Built | |
| Edit Document Number / Date | Stock and GRN forms | `Views/EditDocumentNumberDateWindow.cs` | Built | |
| Currency Denominations | Cash register amount | `Views/CurrencyDenominationsWindow.cs` | Built | |
| Select Bank Branch | Cheque tab | `Views/PickerWindow.cs` | Built | |
| Express Pay Returnable Amount | Express pay | `Views/ExpressReturnableWindow.xaml(.cs)` | Built | |
| Business Location Manager picker | Change Business Location | `Views/BusinessLocationManagerView.cs` | Built | |
| Manage Cash Register picker | Change Cash Register, GRN Pay In Cash | `Views/CashRegisterManagerView.cs` | Built | |
| Customer Manager picker | Customer `...` | `Views/CustomerManagerView.cs` | Built | |

## Buttons that are there but do nothing useful

About 200 buttons show "X is not built yet." when pressed. The biggest groups, by file:

| File | Count (about) | Examples |
|---|---|---|
| `ViewModels/BillingViewModel.cs` + `Models/ToolStripCatalogue.cs` | 7 + 37 | Sales Executive `...`; all 37 extra tool strip buttons |
| `Views/InvoiceDetailsWindow.xaml(.cs)` | 19 | Delivery Challan, Send, Export for GRN, Return Selected Item, Change Customer |
| `Views/BusinessLocationManagerView.cs` | 12 | Printer, SMS, Email settings, report formats, Attachments |
| `Views/ManageStockView.xaml(.cs)` | 10 | Import Stock, Dump Stock, Purchase Return, Print Labels |
| `Views/SettingsDialogs.cs` | 8 | Install SQL Server, Convert Database, Change Logo, Sync |
| `Views/StockDocumentWindow.xaml(.cs)` | 8 | Import From Excel, Create New Item, Scan With Phone, Print |
| `Views/MakePaymentsView.cs` | 7 | Discount and Credit Notes tabs, Pick Message, Print |
| `Views/ItemFormWindow.xaml(.cs)` | 7 | Camera, Item Fields, templates, Add Item Price |
| `Views/ViewLedgerWindow.xaml(.cs)` | 7 | Company / Location / Account `...`, Print, Apply Time Range |
| `Views/SetUpListSpecs.cs` | 6 | Import, export, merge on list pages |
| `Views/CustomerManagerView.cs` | 6+ | Loyalty, import, labels, email / SMS |
| `ViewModels/SalesReturnViewModel.cs` | 5 | Print, Select Item, Send Email, Send SMS |
| `Views/SupplierManagerView.cs` | 5 | Upload, mail, PO history, merge |
| `Views/GrnWindow.xaml(.cs)` | 4 | Receive with PO, Calculator, Import, Expiry Dates |
| `Views/EmployeeManagerView.cs` | 4 | Upload, mail, merge |
| `Views/SetUpForms.cs` | 4 | Item Note, Add Item Variants |
| Others | about 40 | Report Manager (New Script Report, Linked Folders), Report Parameter (Email Pdf), Stock Drill Down (Edit Item, Find Item), Tax Manager (Lower / Raise Tax Rate), Chart (print / pdf / mail / export), Sticker Sheet (Add From PO), Manage Tool Strip (copy layout), Set-Up (Restore) |

Settings: about 120 saved values change nothing in the app yet (ui-review 4.2).

## Update after the billing, dialogs and printing pass (17 Dec 2026)

Compiled on Linux with the Windows Desktop SDK (0 errors, 0 warnings); still not run, so every status stays unverified
until checked on Windows. REVIEW.md F88 to F125 lists each change.

- **Closed from the ranked list:** 1 (Sales Executive picker), 2 (Item Manager picker), 3 (unknown barcode box),
  4 (Save & Print prints on returns, receive payment, cash transfer, GRN, stock documents, payment voucher; the customer
  ledger and Cash Register Amount already printed), 5 (Pick Message, Denomination Calculator; the Sales Return /
  Exchange / Finance tabs and email / SMS are still open), 6 (Receive Payment Manager, Invert Invoice Selection),
  8 (Gift Cards, Coupons, Loyalty Points with Redeem / Adjust, Round Offs), 9 (Pictorial Billing tool bar).
- **Partly closed:** 7 (location tax and price lists now apply; offers do not, because the reference keeps no discount
  rule on an offer), 17 (Customer Manager loyalty tiles), 20 (the other hidden modules are built as list pages, layout
  inferred). 30 of the 37 extra tool strip buttons now open their screen; seven still say "not built yet".
- **Dialogs with no screenshot:** 8 of the 9 missing dialogs are built; Expiry Warning (BM-5) is still missing.
- **Hidden modules row of the summary:** 20 Built (layout inferred, no HDPOS screenshot), 0 Placeholder.
- **Still open, in order:** offers in billing (needs the offer detail screen captured), Composite Sales Return details
  (10), Cash Transfer empty-mode `...` and separate cheque / slip selection (11), Sales Invoice Manager edits (12),
  Invoice Details tiles (13), purchasing from POs (14), cheque and slip actions (15), Item Manager tiles (16), settings
  that change nothing (18), Restore and a database (19).

## What's left to build, ranked (daily-use screens first)

1. **Sales Executive picker (Employee Manager in picker mode).** Main screen, Pay Now and Pictorial Billing all need it; today the buttons say "not built yet".
2. **Item Manager picker from the main screen's `...` buttons** (Item Name and Search Code), and from Pictorial Billing.
3. **Unknown barcode message box** on the main screen (today only red status text).
4. **Printing on Save & Print** for Composite Sales Return, Receive Payment, Cash Transfer, Cash Register Amount, GRN, stock transfer and correction, supplier payments and the customer ledger.
5. **Pay Now gaps:** Pick Message (Manage Document Note), Denomination Calculator, Sales Return / Exchange / Finance tabs, sending the receipt by email / SMS.
6. **Receive Payment Manager** behind Set-Up > Receive Payments, plus Invert Invoice Selection (BM-9).
7. **Offers, price lists and location tax overrides applied in billing** (F12 Offer Details always empty today).
8. **Gift Cards, Coupons, Loyalty Points (with Redeem / Adjust tiles) and Round Offs** modules, which billing points at.
9. **Pictorial Billing tool bar:** Invoice Estimate, Print Invoice As Token, Sales Return manager, sub categories, Category Tree / Item / Employee pickers.
10. **Composite Sales Return details:** BM-1 to BM-3 messages and focus, Expiry Warning, Select Item label.
11. **Cash Transfer:** Credit Card Transaction Detail, empty-mode `...` (BM-7), separate cheque and card-slip selection.
12. **Sales Invoice Manager:** Edit Sales Invoice, Change Customer, hold note on F6 (so the column fills).
13. **Invoice Details tiles** (Delivery Challan, Return Selected Item, Send, Export for GRN and the rest).
14. **Purchasing:** GRN from Purchase Order, Create GRN from a PO, making purchase returns.
15. **Cheque and card slip actions** (deposit, clear, bounce; mark received / transferred).
16. **Item Manager tiles** (16 not built, 16 not found).
17. **Customer Manager tiles** (loyalty, import, labels, email / SMS, filters).
18. **Settings that change nothing** (about 120 values) and the Customer Display In Progress / Complete tabs.
19. **Restore and a real database** (Backup writes no file today).
20. **The other hidden Set-Up modules** (Packages, Exchange Items, Finance Agencies, Penalties, Customer Receipts, Dining Tables, Appointments, Make Plans, Customer Items, Make & Break, Notes, Labels, CR Sessions, Wish Lists, Data Movement, Transfer Data).
