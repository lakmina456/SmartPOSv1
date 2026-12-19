# S05 Cash Registers

- **Id:** S05
- **Caption:** Cash Registers
- **Set-Up page:** 1
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** NO

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Cash Registers

Status: **DEEP** (safe probes)  
Page: 1 · Index: 4  
Date: 2026-12-12  
Window title when open: `Cash Registers`

## Toolbar tiles

- [SKIP] Add Cash Register
- [SKIP] Edit Cash Register
- [SAFE] View Cash Register
- [SKIP] Delete Cash Register
- [SAFE] Cash Register Amount Details
- [SAFE] View Cash Register Transaction
- [SKIP] Transfer Cash
- [SKIP] Mark as Not In Use
- [SKIP] Cash Registers Sales invoices
- [SKIP] Cash Registers Sales Returns
- [SKIP] Cash Registers Estimates
- [SKIP] Cash Registers Advance Booking
- [SKIP] Cash Register Receive Payment
- [SKIP] Cash Register Purchases
- [SKIP] Cash Register Purchases Returns
- [SKIP] Cash Register Payment To Supplier

## Buttons / filters

- Show All
- Show Adjusted Cash Register
- Show General Cash Register
- ->
- !
- Search
- DashBoard
- Go Back To Main Screen
- Backup Database
- Restore Database
- About Us
- 1
- 2
- 3
- 4

## Radios



## Checks



## Edit boxes

Count: 1

## Right-pane static / labels (sample)

- Total Records : 2
- Warehouses
- Item Locations
- Cheques
- Transfer Cash
- Financial Accounts
- Financial Transactions
- Sortings
- Categories
- Reorder Management
- Stock Transactions
- Stock Ledger
- Purchase Orders
- Purchase Returns
- Credit Card Slips
- Measuring Units
- Customer Groups
- Offers
- Tax Management
- Banks
- Bank Accounts
- Daily Sales
- Profit && Loss
- Document Notes
- Settings
- Estimates
- Deliveries
- SMS
- Databases
- Access Requests
- Schedules
- Tax Structures
- Companies
- Balance Sheet
- Collections
- Event Logs
- Price Lists
- Time Token
- Credit Note
- Supplier Cheque

## Grid / list headers (MSAA sample)



## Safe probes

- MOUSE L @37,11
- MOUSE L @12,11
- SKIP|Add Cash Register|reason=not_safe_open_use_inventory_only
- SKIP|Edit Cash Register|reason=not_safe_open_use_inventory_only
- CLICK|View Cash Register|FRONT=Cash Registers|MSG=
- SKIP|Delete Cash Register|reason=not_safe_open_use_inventory_only
- OPEN|Cash Register Amount Details|WIN=Cash Register Amount Details|TILES=|BTNS=Print (F5) | Close
- OPEN|View Cash Register Transaction|WIN=Cash Register Transaction|TILES=|BTNS=-> | ! | Search | Close | ... | View Details
- SKIP|Transfer Cash|reason=not_safe_open_use_inventory_only
- SKIP|Mark as Not In Use|reason=not_safe_open_use_inventory_only
- SKIP|Cash Registers Sales invoices|reason=not_safe_open_use_inventory_only
- SKIP|Cash Registers Sales Returns|reason=not_safe_open_use_inventory_only
- SKIP|Cash Registers Estimates|reason=not_safe_open_use_inventory_only
- SKIP|Cash Registers Advance Booking|reason=not_safe_open_use_inventory_only
- SKIP|Cash Register Receive Payment|reason=not_safe_open_use_inventory_only
- SKIP|Cash Register Purchases|reason=not_safe_open_use_inventory_only
- SKIP|Cash Register Purchases Returns|reason=not_safe_open_use_inventory_only
- SKIP|Cash Register Payment To Supplier|reason=not_safe_open_use_inventory_only
- OPEN|!|WIN=Advanced Search

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Cash Registers`.
