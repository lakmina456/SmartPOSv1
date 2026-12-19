# S66 Customer Receipts

- **Id:** S66
- **Caption:** Customer Receipts
- **Set-Up page:** hidden
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** YES

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Customers

Status: **DEEP** (safe probes)  
Page: 1 · Index: 6  
Date: 2026-12-12  
Window title when open: `Customers`

## Toolbar tiles

- [SAFE] Show Filters
- [SAFE] Show Categories List
- [SAFE] Show Filter
- [SAFE] Show Categories Tree
- [SAFE] Show Categories by level
- [SAFE] Show Collection List
- [SKIP] Bulk Edit
- [SKIP] Export Customer
- [SKIP] Convert Store Credit To Cash
- [SKIP] Send SMS
- [SKIP] Send Email
- [SKIP] Send SMS To All Customers With Matching Search Condition
- [SKIP] Send SMS To Selected Customers With Matching Search Condition
- [SAFE] Appointment History
- [SAFE] Invoice History
- [SAFE] Sales Return History
- [SAFE] Item Sales History
- [SAFE] Sold Package History

## Buttons / filters

- ->
- !
- Search
- Show Active
- Also Show InActive
- Show Inactive
- Show Only Customer With Pending Payment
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

- Total Records : 10
- Days
- Total Records : 0
- Collections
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

## Grid / list headers (MSAA sample)



## Safe probes

- MOUSE L @12,11
- CLICK|Show Filters|FRONT=Customers|MSG=
- CLICK|Show Categories List|FRONT=Customers|MSG=
- CLICK|Show Filter|FRONT=Customers|MSG=
- CLICK|Show Categories Tree|FRONT=Customers|MSG=
- CLICK|Show Categories by level|FRONT=Customers|MSG=
- CLICK|Show Collection List|FRONT=Customers|MSG=
- SKIP|Bulk Edit|reason=not_safe_open_use_inventory_only
- SKIP|Export Customer|reason=not_safe_open_use_inventory_only
- SKIP|Convert Store Credit To Cash|reason=not_safe_open_use_inventory_only
- SKIP|Send SMS|reason=not_safe_open_use_inventory_only
- SKIP|Send Email|reason=not_safe_open_use_inventory_only
- SKIP|Send SMS To All Customers With Matching Search Condition|reason=not_safe_open_use_inventory_only
- SKIP|Send SMS To Selected Customers With Matching Search Condition|reason=not_safe_open_use_inventory_only
- CLICK|Appointment History|FRONT=Customers|MSG=
- CLICK|Invoice History|FRONT=Customers|MSG=
- CLICK|Sales Return History|FRONT=Customers|MSG=
- CLICK|Item Sales History|FRONT=Customers|MSG=
- CLICK|Sold Package History|FRONT=Customers|MSG=
- OPEN|!|WIN=Advanced Search

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Customer Receipts`.
