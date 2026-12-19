# S06 Sales Invoices

- **Id:** S06
- **Caption:** Sales Invoices
- **Set-Up page:** 1
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** NO

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
# Sales Invoices

Status: **DEEP** (safe probes)  
Page: 1 · Index: 5  
Date: 2026-12-12  
Window title when open: `Sales Invoices`

## Toolbar tiles

- [SAFE] View Invoice
- [SKIP] Cancel Invoice
- [DIS] Mark As Delivered
- [SKIP] Mark As Not Delivered
- [SKIP] securedToolStripButton1
- [SKIP] securedToolStripButton2
- [SKIP] Clone Invoice
- [SKIP] Delete Invoice
- [SKIP] Missing Sales Invoice Numbers
- [SKIP] securedToolStripButton1
- [SKIP] Complete Export Item
- [SKIP] Receive Payment For Selected Customer
- [SKIP] Delete Sales Invoice With Matching Condition
- [SKIP] Clear Old Shopping Cart
- [SKIP] Change Customer
- [SAFE] Show Invoice KOTs
- [SAFE] Show All KOTs
- [SKIP] Mark In Progress Invoice As Held
- [SKIP] Download Pdf

## Buttons / filters

- Web Order
- Not Delivered
- Delivered
- Pending
- Cleared
- ->
- !
- Search
- Apply Date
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

- Next Page
- Showing "16" Records
- Show Invoices Only :
- To Date :
- From Date :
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

## Grid / list headers (MSAA sample)



## Safe probes

- OPEN|View Invoice|WIN=Sales Invoice Details|TILES=Sales Return Details, Add Selected Item Label, Show Measuring Denomination , Invoice Delivery Details, Export Invoice Item For GRN, Complete Export Item, Return Selected Item, View Composite Sales Return, View Batch Quantity, Show Item Manager, Change Customer, View Package Definition, toolStripButton2, Show KOTs, View Related time Token, toolStripButton2, View Customer Item|BTNS=... | Send | Print Delivery Challan (F7) | Print as Original Invoice (F8) | Cancel
- SKIP|Cancel Invoice|reason=not_safe_open_use_inventory_only
- DIS|Mark As Delivered
- SKIP|Mark As Not Delivered|reason=not_safe_open_use_inventory_only
- SKIP|securedToolStripButton1|reason=not_safe_open_use_inventory_only
- SKIP|securedToolStripButton2|reason=not_safe_open_use_inventory_only
- SKIP|Clone Invoice|reason=not_safe_open_use_inventory_only
- SKIP|Delete Invoice|reason=not_safe_open_use_inventory_only
- SKIP|Missing Sales Invoice Numbers|reason=not_safe_open_use_inventory_only
- SKIP|securedToolStripButton1|reason=not_safe_open_use_inventory_only
- SKIP|Complete Export Item|reason=not_safe_open_use_inventory_only
- SKIP|Receive Payment For Selected Customer|reason=not_safe_open_use_inventory_only
- SKIP|Delete Sales Invoice With Matching Condition|reason=not_safe_open_use_inventory_only
- SKIP|Clear Old Shopping Cart|reason=not_safe_open_use_inventory_only
- SKIP|Change Customer|reason=not_safe_open_use_inventory_only
- OPEN|Show Invoice KOTs|WIN=HDPOS Smart V2|TILES=Composite Sales Return, Current Cash Register Amount, Cash Register Transfer Document, Change Cash Register, Sales Invoice, Sales Return, Receive Payments, Change Item Price (F3), Change Business Location, Show Purchase Price, Add Spot Discount, Cancel Spot Discount, Pictorial Billing, Switch User|BTNS=... | Pay Now  (F8) | Save && Print  Estimate  (Alt F11) | Estimate  (F11) | Express  Pay  (F5) | Show Stock | Hold     Invoice  F6 | Remove    Item    F4 | Set-Up | Show Offer Details  F12 | Hide Tax Details | Cancel Invoice  F10 | Pick Held Invoice  F7 | Change     Quantity   F2
- CLICK|Show All KOTs|FRONT=HDPOS Smart V2|MSG=
- SKIP|Mark In Progress Invoice As Held|reason=not_safe_open_use_inventory_only
- SKIP|Download Pdf|reason=not_safe_open_use_inventory_only

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `Sales Invoices`.
