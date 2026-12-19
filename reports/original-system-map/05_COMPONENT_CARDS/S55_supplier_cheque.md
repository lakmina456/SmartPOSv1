# S55 Supplier Cheque

- **Id:** S55
- **Caption:** Supplier Cheque
- **Set-Up page:** 4
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** NO

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Suppliers

Status: **DEEP** (safe probes)  
Page: 1 · Index: 8  
Date: 2026-12-12  
Window title when open: `Suppliers`

## Toolbar tiles

- [SAFE] Show Filters
- [SAFE] View Ledger
- [SKIP] Export Suppliers
- [SKIP] Send SMS
- [SKIP] Send Email
- [SAFE] View GRN
- [SAFE] View Purchase Returns
- [SAFE] View Credit Notes

## Buttons / filters

- ->
- !
- Search
- Show Active
- Show All
- Show Inactive
- Show Supplier have Pending Payment within
- Show Images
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
- Days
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

## Grid / list headers (MSAA sample)



## Safe probes

- MOUSE L @34,12
- CLICK|Show Filters|FRONT=Suppliers|MSG=
- CLICK|View Ledger|FRONT=Suppliers|MSG=
- SKIP|Export Suppliers|reason=not_safe_open_use_inventory_only
- SKIP|Send SMS|reason=not_safe_open_use_inventory_only
- SKIP|Send Email|reason=not_safe_open_use_inventory_only
- OPEN|View GRN|WIN=View GRN|TILES=|BTNS=-> | ! | Search
- OPEN|View Purchase Returns|WIN=View Purchase Return Entries|TILES=|BTNS=-> | ! | Search
- CLICK|View Credit Notes|FRONT=HDPOS Smart V2|MSG=

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Supplier Cheque`.
