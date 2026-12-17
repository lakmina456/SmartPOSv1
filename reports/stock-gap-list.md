# SmartPOSv1 Stock (Set-Up > Manage Stock / Transfer Stock / Warehouses): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/09_Stock/` (0068-0080).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.89 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0068 | Manage Stock (warehouses left, item stock right) | `Views/ManageStockView.xaml(.cs)` (new Set-Up page) |
| 0069 | Stock Drill Down | `Views/StockDrillDownWindow.xaml(.cs)` (new) |
| 0070 | Manage Stock Transaction Ledger | `Views/StockLedgerWindow.xaml(.cs)` (new) |
| 0071-0073 | Stock Correction (confirm, "Warehouse not found.", form) | `Views/StockDocumentWindow.xaml(.cs)` (new, correction mode) |
| 0074, 0080 | Transfer Stock list (empty; after the test transfer) | `Views/TransferStockView.cs` (new Set-Up page) |
| 0075-0079 | Warehouse To Warehouse Stock Transfer, From / To pickers, Change Item Quantity | `Views/StockDocumentWindow.xaml(.cs)` (transfer mode), `Views/WarehouseManagerView.cs` (+ `WarehousePickerWindow`) |
| data | warehouses, stock per warehouse, stock moves, transfer / correction documents | `Models/Inventory.cs`, `Services/StoreData.Inventory.cs`, `Models/Product.cs`, `Services/ProductCatalog.cs` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Manage Stock | Set-Up placeholder | warehouse list with an All Warehouses row (not counted in Total Records, as 0068), search / show all / next; item stock grid with reorder, inactive, negative, expiring (days from / to) and zero-stock filters; 19 tiles in the 0068 groups |
| Stock per warehouse | one stock number per item | stock is kept per warehouse; sales and returns use the register's location warehouse, GRNs the GRN's warehouse, and every change writes a stock move |
| Stock Correction | n/a | asks first; with All Warehouses shows "Warehouse not found." and opens the form without one (0072); Actual Stock is the count, System Stock the counted warehouse, Missing = System - Actual; saving moves the difference into the location's "-Stock Correction" warehouse |
| Stock transfer | n/a | From / To pickers (To leaves out From, 0077), Add All Items, Change Item Quantity (F2, 0078), negative-stock warning with its check box, Hold & Print / Hold (F7) / Save & Print (F5) / Save (F8) / Cancel in the 0079 order; saving moves the stock and shows in 0080 |
| Transfer Stock list | n/a | every transfer and correction, newest first, the four "Show Only" filters; View shows the items or continues a held one; Delete removes a held one only |
| Stock Drill Down | n/a | category tree (All + categories), Show Next level / Show Items Under Selected Group, warehouse box, As on Date with Apply Date (stock worked out from the ledger), totals of the rows shown |
| Stock ledger | n/a | every move of the item between From and To, Stock In / Stock Out / Total Transaction, Opening and Closing Stock, Company and warehouse limits, the three "Show Only" boxes |
| Warehouse Management | n/a | Add / Edit / View / Delete, active / inactive / associated with a customer / all; picker 777 x 471 that refuses an inactive warehouse |
| Icons | n/a | the st_, sd_ and ts_ tiles are redrawn in `Assets/Toolbar/make_icons.py` (`stock_customer_tiles`) in the reference colours, with greyed `_off` copies |

## Still different / guessed
- The Transfer Stock tiles have no tooltips in the reference; all their names are guesses: Add, View, Export Stock Transfers To Excel, Delete, Add Stock Transfer Request (not built), Receive Stock Transfer Request (not built), Add Dump Stock (not built), Continue Held Stock Transfer, Import Stock Transfer From Excel (not built), Export Stock Transfer Items To Excel, Container Transfer / Driver Details.
- Manage Stock tiles that are not built: Import Stock From Excel, Dump Stock, Stock Transfer Request, Purchase Return, Transfer Stock To Another Business Location, Label Designer, Print Labels For Listed Stock. Undo / Redo Stock Correction stay greyed, as in 0068. (13 Dec: Print Barcode Labels opens the sticker sheet form with the selected items; see `barcode-printing-gap-list.md`.)
- Stock form tiles not built: Import Items From Excel, Create New Item, Scan Items With Mobile Phone. Printing and sending a transfer by email are not built.
- Stock Drill Down: Edit Item and Find Item In Item Manager are not built; only the Default category tree exists.
- Warehouse Management: no radio is chosen in 0076; Show All is the default (it matches the 3 rows listed there).
- Scanning an item already on a correction adds 1 to its count (not visible in the reference).
- Stock ledger printing is not built.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: stock correction and stock transfer print a slip on save and print (F120). Sending a transfer by email is still not built.
