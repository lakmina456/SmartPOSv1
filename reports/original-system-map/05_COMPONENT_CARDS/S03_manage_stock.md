# S03 Manage Stock

- **Id:** S03
- **Caption:** Manage Stock
- **Set-Up page:** 1
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** NO

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Manage Stock

Status: **DEEP** (safe probes)  
Page: 1 · Index: 2  
Date: 2026-12-12  
Window title when open: `Manage Stock`

## Toolbar tiles

- [SKIP] Stock Correction
- [SKIP] Stock Correction For Dump Items
- [SAFE] Pick Held Stock Correction
- [DIS] Reset Stock Of Selected Items
- [DIS] Reset Stock Of All Items
- [SKIP] Print Barcode Stickers for Stock Items (F12)
- [SAFE] Show Batch Wise Stock Detail
- [SKIP] Stock Drill Down
- [SAFE] Stock Ledger
- [SKIP] Stock Purchase Value
- [SAFE] Show Item Manager
- [SKIP] Edit Label
- [SAFE] Label Manager
- [SAFE] Show PO History
- [SAFE] Show Make Document

## Buttons / filters

- ->
- !
- Search
- Do Not Show Stock Correction Warehouses
- Show only items to be reordered
- Show Negative stock only
- Show Stock Expiring from
- Do not Show Zero Stock
- Show Inactive items only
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

- Total Records : 4
- List of Warehouses
- Next Page
- Showing "16" Records
- to
- Days
- Warehouse Wise Item Stock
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

## Grid / list headers (MSAA sample)



## Safe probes

- MOUSE L @32,11
- MOUSE L @12,11
- SKIP|Stock Correction|reason=not_safe_open_use_inventory_only
- SKIP|Stock Correction For Dump Items|reason=not_safe_open_use_inventory_only
- OPEN|Pick Held Stock Correction|WIN=Held Stock Correction|TILES=|BTNS=OK | Cancel | Show Also In Progress Stock Correction Document | -> | ! | Search
- DIS|Reset Stock Of Selected Items
- DIS|Reset Stock Of All Items
- SKIP|Print Barcode Stickers for Stock Items (F12)|reason=not_safe_open_use_inventory_only
- CLICK|Show Batch Wise Stock Detail|FRONT=Manage Stock|MSG=
- SKIP|Stock Drill Down|reason=not_safe_open_use_inventory_only
- OPEN|Stock Ledger|WIN=Manage Stock Transaction Ledger|TILES=|BTNS=-> | ! | Search | Show Only Stock Transfer Transactions | Show Only Dump Stock Transactions | Show Only Stock Correction Transactions | ... | View Details | Print (F5)
- SKIP|Stock Purchase Value|reason=not_safe_open_use_inventory_only
- OPEN|Show Item Manager|WIN=Print Barcode Stickers For Stock Items|TILES=Remove Item (F4), Select GRN (F6), Change Quantity (F2) , Change Packaging Date, Change Batch Number, Create Excel Template, Import Items, Rate Card Mapping|BTNS=Fill Field1 With Rate Card Text | Print each page as a separate Print Job | Ask for batch when adding the item | ... | Save (F8) | Cancel | Print | Print Preview (F5)
- SKIP|Edit Label|reason=not_safe_open_use_inventory_only
- OPEN|Label Manager|WIN=Print Barcode Stickers For Stock Items|TILES=Remove Item (F4), Select GRN (F6), Change Quantity (F2) , Change Packaging Date, Change Batch Number, Create Excel Template, Import Items, Rate Card Mapping|BTNS=Fill Field1 With Rate Card Text | Print each page as a separate Print Job | Ask for batch when adding the item | ... | Save (F8) | Cancel | Print | Print Preview (F5)
- OPEN|Show PO History|WIN=Print Barcode Stickers For Stock Items|TILES=Remove Item (F4), Select GRN (F6), Change Quantity (F2) , Change Packaging Date, Change Batch Number, Create Excel Template, Import Items, Rate Card Mapping|BTNS=Fill Field1 With Rate Card Text | Print each page as a separate Print Job | Ask for batch when adding the item | ... | Save (F8) | Cancel | Print | Print Preview (F5)
- OPEN|Show Make Document|WIN=Print Barcode Stickers For Stock Items|TILES=Remove Item (F4), Select GRN (F6), Change Quantity (F2) , Change Packaging Date, Change Batch Number, Create Excel Template, Import Items, Rate Card Mapping|BTNS=Fill Field1 With Rate Card Text | Print each page as a separate Print Job | Ask for batch when adding the item | ... | Save (F8) | Cancel | Print | Print Preview (F5)
- OPEN|!|WIN=Advanced Search

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Manage Stock`.
