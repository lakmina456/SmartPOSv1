# S77 Transfer Data

- **Id:** S77
- **Caption:** Transfer Data
- **Set-Up page:** hidden
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** YES

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Transfer Stock

Status: **DEEP** (safe probes)  
Page: 1 · Index: 3  
Date: 2026-12-12  
Window title when open: `Transfer Stock`

## Toolbar tiles

- [SKIP] Add Stock Transfer
- [SAFE] View Stock Transfer
- [SKIP] Stock Transfer
- [SKIP] Delete Stock Transfer
- [SKIP] Add Stock Transfer Request
- [DIS] Complete Stock Transfer Request
- [SAFE] Pick Held Stock Transfer
- [SKIP] Create Excel Template
- [SKIP] Export Item
- [SKIP] Complete Export Item
- [SAFE] View Transit Documents

## Buttons / filters

- Show Only Stock Transfer Request
- Show Only Dump Stock Correction
- Show Only Stock Transfer
- Show Only Stock Correction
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

- Total Records : 3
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

- MOUSE L @40,12
- MOUSE L @12,11
- SKIP|Add Stock Transfer|reason=not_safe_open_use_inventory_only
- CLICK|View Stock Transfer|FRONT=Transfer Stock|MSG=
- SKIP|Stock Transfer|reason=not_safe_open_use_inventory_only
- SKIP|Delete Stock Transfer|reason=not_safe_open_use_inventory_only
- SKIP|Add Stock Transfer Request|reason=not_safe_open_use_inventory_only
- DIS|Complete Stock Transfer Request
- OPEN|Pick Held Stock Transfer|WIN=Held Stock Transfer|TILES=|BTNS=OK | Cancel | Show Also In Progress Stock Transfer Document | -> | ! | Search
- SKIP|Create Excel Template|reason=not_safe_open_use_inventory_only
- SKIP|Export Item|reason=not_safe_open_use_inventory_only
- SKIP|Complete Export Item|reason=not_safe_open_use_inventory_only
- OPEN|View Transit Documents|WIN=Stock Transit Documents|TILES=Add Stock Transfer, View Stock Transfer, Stock Transfer, Delete Stock Transfer, Add Stock Transfer Request, Complete Stock Transfer Request, Pick Held Stock Transfer, Create Excel Template, Export Item, Complete Export Item|BTNS=Close | ... | -> | ! | Search
- OPEN|!|WIN=Advanced Search

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Transfer Data`.
