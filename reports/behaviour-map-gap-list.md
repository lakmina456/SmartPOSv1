# Behaviour map gap list (HDPOS_Investigation 5fd7380, checked 13 Dec 2026)

Source: `HDPOS_Investigation/behaviour_map/` (entries 09-25, Set-Up deep pass, Settings children) read against
SmartPOSv1 `dcb8967`. **Everything here is unverified:** found by reading code and searching text, not by running
the app (no .NET here). Items are worded as "original does X, SmartPOS does Y".

## 09 Composite Sales Return (new live pass, `live_pass_2026-12-13.md`)

| # | Original | SmartPOS now | Where | Severity |
|---|---|---|---|---|
| BM-1 | F3 Change Price, new price above MRP: Information box `New MRP cannot be less than New Sales Price.`, dialog stays open | Inline error "Price X is more than MRP Y. Raise the MRP first." | `Views/ChangePriceWindow.xaml.cs` (price > mrp branch) | Medium |
| BM-2 | Add All Items moves focus to Barcode | Focus stays on the button (Barcode only gets focus after the invoice box) | `Views/CompositeSalesReturnWindow.xaml.cs`, `SalesReturnViewModel.AddAllItems` | Low |
| BM-3 | Second Add All press is a silent no-op | Clears and re-adds the same lines and shows "Added N item(s)" | `SalesReturnViewModel.AddAllItems` | Low |
| BM-4 | Accept & Print / Print | "Printing is not built yet." | `SalesReturnViewModel` | Known stub |
| BM-5 | Expiry Warning on Add All | Not built; the original's behaviour is still untested too | | Open |

Already matching (checked in code): picking an invoice fills Customer, Email, Mobile and Sales Executive and locks the
executive; F2 above returnable shows `Cannot Return more than "n" quantity.`; F3 above the sold price shows
`Item 'Price' cannot be more than selected Item 'Price'.`; ticking Allow clears the invoice and customer but keeps
email, mobile and executive; Select Item By Name has the live column list and `Total Records :` footer; empty Accept
shows `Please Select at least one item`; Cancel asks the composite-sales-return confirm.

## 10-24 (still open in the map's own gap tables)

| # | Entry | Original | SmartPOS now |
|---|---|---|---|
| BM-6 | 11 Cash Transfer | Save & Print prints | Saves, then "Printing is not built yet." |
| BM-7 | 11 Cash Transfer | Empty mode shows an extra `...` that opens Manage Cash Register | Not there |
| BM-8 | 14 Sales Return | Composite Print / Email / SMS | Stubs |
| BM-9 | 15 Receive Payment | Invert Invoice Selection tile | Not there (no icon drawn yet) |
| BM-10 | 15 Receive Payment | Save & Print prints | "Printing is not built yet." |
| BM-11 | 21 Pictorial Billing | Sub categories | Information "Sub categories are not built yet." |
| BM-12 | 21 Pictorial Billing | Sales Executive `...` opens the employee picker | Not wired |
| BM-13 | 21 Pictorial Billing | Print Invoice As Token | Deferred |
| BM-14 | 13 Sales Invoice | Print / Edit / KOT / PDF / Export GRN / Clear Cart / Change Customer with a row | Shells from E-030; not compared again |

Closed since the map was written (now in the code): Find slip in Cash Transfer, Switch User Yes opens a login,
Estimate and Express Pay empty messages, Pay Now `Invoice Quantity is zero.`, Receive Payment `Please Select 'Customer'.`.

## 25 Set-Up deep pass: toolbar tiles

Method: every `TILE|` and `BTN|` name in `25_Set_Up/deep/p*_*.inv.txt` (navigation buttons left out) was searched,
ignoring case, `&` and trailing colons, in every `.cs` and `.xaml` file of SmartPOSv1. A name that is not found
means the tile is missing **or** its tooltip is worded differently; either way it differs from the original.
"Internal name" tiles are ones the original exposes only as `toolStripButtonN`; check them against the screenshots.

| Module (Set-Up page) | Found / tiles | Tile names not found in SmartPOS source |
|---|---|---|
| Items (p1) | 13/29 | Create Collection; Item Customer Sales History; Item Purchase Return History; Item Sales Return History; Item Sort Definition; Refresh Filters; Send Data to Weighing Scale; Show Batch Detail; Show Categories List; Show Categories Tree; Show Categories by level; Show Collection List; Show Filters; View Purchase Tax Structure; View Sales Price History; View Sales Tax Structure |
| GRN (p1) | 7/11 | Add Simple GRN; Complete Edit GRN; Delete GRN with Matching Search Criteria; Make Payment To Selected Supplier |
| Manage Stock (p1) | 12/22 | Edit Label; Pick Held Stock Correction; Print Barcode Stickers for Stock Items (F12); Reset Stock Of All Items; Reset Stock Of Selected Items; Show Batch Wise Stock Detail; Show Make Document; Show PO History; Stock Correction For Dump Items; Stock Purchase Value |
| Transfer Stock (p1) | 10/15 | Complete Export Item; Complete Stock Transfer Request; Create Excel Template; Pick Held Stock Transfer; View Transit Documents |
| Cash Registers (p1) | 18/19 | Mark as Not In Use |
| Sales Invoices (p1) | 21/25 | Complete Export Item + 3 tile(s) with only an internal name |
| Customers (p1) | 12/23 | Appointment History; Convert Store Credit To Cash; Invoice History; Send SMS To All Customers With Matching Search Condition; Send SMS To Selected Customers With Matching Search Condition; Show Categories List; Show Categories Tree; Show Categories by level; Show Collection List; Show Filters; Sold Package History |
| Receive Payments (p1) | 1/4 | Cancel Receive Payment; Delete Receive Payment + 1 tile(s) with only an internal name |
| Suppliers (p1) | 10/13 | Show Filters; View Credit Notes; View Purchase Returns |
| Make Payments (p1) | 2/2 | none |
| Business Locations (p1) | 0/0 | none |
| Employees (p1) | 8/9 | Show Filters |
| Sales Returns (p1) | 2/2 | none |
| Access Rights (p1) | 4/6 | Import and Add Access Rights Data; Reset and Import Access Rights Template |
| Reports (p1) | 21/21 | none |
| Barcode Printing (p1) | 0/1 | Rate Card Mapping |
| Warehouses (p2) | 4/4 | none |
| Item Locations (p2) | 2/4 | Export Item Location; Import Item Location |
| Cheques (p2) | 6/11 | Deposit To Bank; Mark As Bounced; Mark As Cleared; Mark As Received; Return To Customer |
| Transfer Cash (p2) | 3/4 | Delete Transfer Document |
| Financial Accounts (p2) | 2/8 | Show Categories List; Show Categories Tree; Show Categories by level; Show Filters; View Combined  Ledger; View Combined Ledger of all Accounts |
| Financial Transactions (p2) | 6/10 | Add Financial Account Transaction; Delete FA Transaction; FATransaction Document; Manage Issued Cheques |
| Sortings (p2) | 0/0 | none |
| Categories (p2) | 1/1 | none |
| Reorder Management (p2) | 2/4 | Export Assign Reorder Quantity; Import Assign Reorder Quantity |
| Stock Transactions (p2) | 7/12 | Show Categories List; Show Categories Tree; Show Categories by level; Show Collection List; Show Filters |
| Stock Ledger (p2) | 5/5 | none |
| Purchase Orders (p2) | 6/8 | Cancel PO Item; Create GRN |
| Purchase Returns (p2) | 2/5 | Convert To Draft; Delete Purchase Return; Edit Purchase Return |
| Credit Card Slips (p2) | 0/5 | Mark As Received; Mark As Transferred with Matching Condition; Show Additional Transaction Detail + 2 tile(s) with only an internal name |
| Measuring Units (p2) | 4/7 | Export Measuring Unit; Import Measuring Unit; Modify Measuring Unit |
| Customer Groups (p2) | 0/0 | none |
| Offers (p3) | 3/6 | Clone offer; Delete Offer + 1 tile(s) with only an internal name |
| Tax Management (p3) | 0/1 | 1 tile(s) with only an internal name |
| Banks (p3) | 0/1 | Manage Bank Reconciliation |
| Bank Accounts (p3) | 0/0 | none |
| Daily Sales (p3) | 2/5 | Daily Sales Drill Down; View Sales Invoices; View Sales Returns |
| Profit & Loss (p3) | 1/1 | none |
| Document Notes (p3) | 0/0 | none |
| Settings (p3) | 0/0 | none |
| Estimates (p3) | 6/7 | 1 tile(s) with only an internal name |
| Deliveries (p3) | 0/0 | none |
| SMS (p3) | 7/8 | Reply |
| Databases (p3) | 0/3 | Delete selected Database; Switch to current Database; Switch to selected Database |
| Access Requests (p3) | 9/9 | none |
| Schedules (p3) | 4/6 | Clone Scheduler; RunTask |
| Tax Structures (p3) | 1/3 | Clone Tax Structure + 1 tile(s) with only an internal name |
| Companies (p3) | 0/1 | Manage Logins |
| Balance Sheet (p4) | 6/6 | none |
| Collections (p4) | 4/8 | Clone Collection; Export All Collection; Export Selected Collection; Import Collection |
| Event Logs (p4) | 4/5 | Event Setting |
| Price Lists (p4) | 0/4 | Delete Item Price; Edit Item Price Definition; Export Item Price List; Upload Item Price List |
| Time Token (p4) | 4/11 | Add Time Token; Delete Time Token; Edit Time Token; Mark As Completed; View Time Token + 2 tile(s) with only an internal name |
| Credit Note (p4) | 1/3 | Cancel Supplier Credit Note; View Supplier Credit Note |
| Supplier Cheque (p4) | 2/8 | Apply Issue Date; Cheque History; Mark As Cleared; Mark As Issued; Mark as Cancelled; Print Selected Cheque |
| Graph (p4) | 9/13 | Clone Graph; Modify Graph; New Graph Group; Remove Graphs From Group |
| Time In Time Out (p4) | 0/4 | Add Time In Time Out; Delete Time In Time Out; Edit Time In Time Out; View Time In Time Out |
| Drill Downs (p4) | 4/7 | Clone Drill Down; Modify Drill Down; New Drill Down |

## 25 Settings children (27 dialogs)

All 27 dialog titles are present, and nearly every label from `deep/settings/s*.inv.txt` is found. Not found:
sample values only (`12:42 PM`, `Hyp-AB00001`, number masks, the backup path, `Total Records : n`), the
`HDPayroll` / `HDCRM` licence lines and `Warn To Change HDAdmin Password` (HDPOS branding, left out on purpose),
the Online Shop support sentence, `Copy setup layout from "login"`, `Apply date to existing records` and
`Add all quantity in invoice for total quantity`. Most settings are still saved without effect (see `settings-gap-list.md`).

### Closed or changed upstream (14 Dec 2026, 3093525, unverified here)
- Upstream E-043/E-044 walked Items, Cheques, Credit Card Slips, Measuring Units, Daily Sales, Estimates, Settings (Invoice Settings) and Graph on Windows by UI Automation, and opened Reports, Barcode Printing and DashBoard. That confirms the pages open; it does not close any BM item or missing tile name above.
