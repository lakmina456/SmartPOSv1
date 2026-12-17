# SmartPOSv1 Set-Up page 2: gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/17_SetUp_Page2/` (0140-0157).

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).
Tiles are redrawn shapes in `Assets/Toolbar/make_icons.py` (sections `setup2` and earlier ones), never copied.

| Ref | Screen | SmartPOSv1 file | State |
|---|---|---|---|
| 0140 | Warehouses | `Views/WarehouseManagerView` (built earlier) | unchanged in this pass |
| 0141 | Item Locations | `Views/SetUpPages2.cs` `ItemLocationsView` | new |
| 0142 | Cheques | `Views/SetUpPages2.cs` `ChequesView` | new |
| 0143 | Transfer Cash | `Views/SetUpPages2.cs` `TransferCashView` | new |
| 0144 | Financial Accounts | `Views/SetUpListSpecs.cs` `FinancialAccounts()` on `TablePageView` | new |
| 0145, 0146 | Financial Transactions (auto-posted GRN, sales postings) | `Views/SetUpPages2.cs` `FinancialTransactionsView` | new |
| 0147 | Sortings | `SetUpListSpecs.Sortings()` | new |
| 0148 | Categories | `CategoryManagerWindow` (built earlier, opens as a window) | unchanged |
| 0149 | Reorder Management | `Views/SetUpPages2.cs` `ReorderManagementView` | new |
| 0150 | Stock Transactions | `Views/SetUpPages2.cs` `StockTransactionsView` | new |
| 0151 | Stock Ledger | `StockLedgerWindow` (built earlier, opens as a window) | unchanged |
| 0152, 0153 | Purchase Orders and New General PO | `SetUpListSpecs.PurchaseOrders()`, `Views/SetUpForms.cs` `PurchaseOrderWindow` | new |
| 0154 | Purchase Returns | `SetUpListSpecs.PurchaseReturns()` | new |
| 0155 | Credit Card Slips | `Views/SetUpPages2.cs` `CreditCardSlipsView` | new |
| 0156 | Measuring Units | `Views/SetUpPages2.cs` `MeasuringUnitsView` | new |
| 0157 | Customer Groups | `CustomerGroupManagerView` (built earlier) | unchanged |

## Fixed
| Area | Was | Now |
|---|---|---|
| Page 2 functions | "not built yet" page | each opens its own page inside Set-Up (routing in `Views/SetUpWindow.xaml.cs` `CreatePage`) |
| Item Locations (0141) | n/a | warehouse list on the left, items with their location per warehouse, With / Without Location checks, Set Location form |
| Cheques (0142) | n/a | cheques taken on sales invoices (from the invoices' cheque payments), status checks (Deposited To Bank, Returned To Customer, Received, Cleared, Bounced, Lost), six status tiles that allow only the moves a cheque can make |
| Transfer Cash (0143) | n/a | the cash transfers saved from the billing screen; Add opens the same Cash Transfer dialog |
| Financial Accounts (0144) | n/a | 28 seeded accounts, two tile strips, ledger tile, FA Setting tile (opens Settings > FA Setting) |
| Financial Transactions (0145, 0146) | n/a | postings worked out from saved invoices and GRNs, plus manual journal entries (JV numbers) |
| Reorder Management (0149) | n/a | minimum (the item's reorder level), maximum, reorder and web shop quantities per item; With / Without Reorder Quantity checks |
| Stock Transactions (0150) | n/a | every stock move with its document type, item and warehouse; date range and type checks narrow the list |
| Purchase Orders (0152, 0153) | n/a | list with status; New General PO form with supplier, item lines and totals |
| Credit Card Slips (0155) | n/a | card payments of saved invoices as slips with their status |
| Measuring Units (0156) | n/a | the catalog's units with Sort Index and Color; add / edit / delete refused when an item uses the unit |

## Still different / guessed
- Tile pictures are redrawn: Cheques' six tiles, Financial Accounts' import / export / ledger / merge tiles and the bank reconciliation tile are guesses at the shapes in the shots.
- Financial Accounts import, export and merge say "not built yet".
- Sortings and Purchase Returns are lists with seeded rows; making a sorting or a purchase return from them is not built.
- Purchase orders do not create a GRN yet.
- Columns cut off at the right edge of 0145 / 0146 and 0150 are guesses (marked in the view files).
- Item Locations and Reorder Management values live only for the session, like all data.

### From the behaviour map (13 Dec 2026, unverified)
- Set-Up deep pass, page 2: tile names not found for Cheques (5 actions), Credit Card Slips (all 5), Financial Accounts (6), Financial Transactions (4), Stock Transactions (5), Purchase Returns (3), Measuring Units (3) and others. Full table in `behaviour-map-gap-list.md`.
