# 25 Set-Up

Status: **CLOSED** (hub) · **DEEP IN PROGRESS** (`deep/` — all 58 sidebar modules inventoried)  
Entry: main right **Set-Up** (red)  
Primary window: **Set-Up** (title becomes active module name, e.g. `Offers`, `Settings`, `Cash Registers`)  
Date: 2026-12-12  
Verified: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/` + Computer Use / `mouse_event` double-clicks  
Artifacts: `probes.txt`, `inventory/inv_*.txt`, `screenshots/live_*.png`

## Shell behaviour

- Opens from main **Set-Up** (may flash **Initializing**).
- Left: 4 page circles (**1–4**); active page circle is red. Icons for that page only.
- Double-click an icon: window **title = module name**; right pane = that module’s manager UI. Posted Win32 mouse often fails; real `mouse_event` / Computer Use works. Put window TOPMOST at `(0,0)` size `1008×734` for stable physical coords.
- Footer (all modules): purple ← · **Backup Database** · **Restore Database** · **DashBoard** · **Go Back To Main Screen** · **About Us**.
- Header small controls: page reorder → **Setup Button Reorder Manager** (not fully walked).

## Footer probes (verified)

| Control | Result |
|---|---|
| About Us | About dialog (copyright / version / support URLs — do **not** copy HDPOS branding into SmartPOS) |
| Backup Database | Save-as backup dialog — **Cancel only** (safety) |
| Restore Database | **Database Restore Warning** then proceed — **Cancel only** |
| DashBoard | **Error**: `Could not fill the object list for object "Item"  Error while executing database command` (this install) |
| Go Back To Main Screen | Returns to main billing |

## Page icon map (58 modules)

### Page 1 (16)

Items · GRN · Manage Stock · Transfer Stock · Cash Registers · Sales Invoices · Customers · Receive Payments · Suppliers · Make Payments · Business Locations · Employees · Sales Returns · Access Rights · Reports · Barcode Printing

### Page 2 (16)

Warehouses · Item Locations · Cheques · Transfer Cash · Financial Accounts · Financial Transactions · Sortings · Categories · Reorder Management · Stock Transactions · Stock Ledger · Purchase Orders · Purchase Returns · Credit Card Slips · Measuring Units · Customer Groups

### Page 3 (16)

Offers · Tax Management · Banks · Bank Accounts · Daily Sales · Profit & Loss · Document Notes · Settings · Estimates · Deliveries · SMS · Databases · Access Requests · Schedules · Tax Structures · Companies

### Page 4 (10)

Balance Sheet · Collections · Event Logs · Price Lists · Time Token · Credit Note · Supplier Cheque · Graph · Time In Time Out · Drill Downs

## Right-pane samples (tiles / filters)

Deeper tile lists live in `probes.txt` (`MOD|…|TILES|…`) and `inventory/inv_*.txt`. Highlights:

| Module | Right-pane notes |
|---|---|
| Cash Registers | Add/Edit/View/Delete CR, Amount Details, Transfer Cash, Mark Not In Use, many CR document tiles; filters Show All / Adjusted / General |
| Items | Filters, categories tree/list, stock/batch/price history; Show Variants / Purchase Price / Inactive / Images |
| Sales Invoices | View/Cancel/Clone/Delete, delivery marks, Receive Payment; filter chips Web Order / Delivered / Pending / Cleared |
| GRN | Add Simple / By Template, Pick Held, Edit/Delete; Show Only Held / Pending |
| Manage Stock | Stock Correction, Reset Stock, Barcode Stickers F12, Drill Down, Ledger |
| Offers | Show All / Current / Expired; grid Offer Name/Type/Start/End/Active/Repeated; Add/Edit/View/Delete toolbar |
| Reports | New/Modify/Delete/Clone/Run/Export/Import groups; laser vs text filters |
| Barcode Printing | Rate Card Mapping |
| Employees / Customers / Suppliers | Show Filters, SMS/Email, Active/Inactive filters |
| Access Rights | Export/Import template and data tiles |
| Transfer Stock | Add/View/Request/Complete/Pick Held/Excel export |
| Receive / Make Payments | Delete (and Cancel Receive); Show In Date Range |

Pages 2–4 managers mostly share: Search, `!` (advanced), `->`, page circles 1–4, plus module-specific Show-* radios. See each `inventory/inv_*.txt`.

## Settings (page 3) — right pane hub

Opening **Settings** replaces the right pane with a **3×9 button grid** (27 tiles), Cancel/Apply only inside children:

| Col 1 | Col 2 | Col 3 |
|---|---|---|
| Invoice | Printer | Currency |
| Technical | General | Date Settings |
| Backup | Email | Weighing Scale |
| Code Format | FA Fields | Item Fields |
| Customer Fields | Supplier Fields | Customer Item Fields |
| Rearrange | Cloud Settings | Pole Display |
| User Interface | Online Shop | FA Setting |
| Category Tree | SMS Settings | Appointment Fields |
| Additional Licenses | Employee Fields | Time Token |

### Settings children (Cancel-only, 2026-12-13 Wave 3)

All **27** tiles opened and closed with Cancel/Close/Esc — see [deep/settings/README.md](deep/settings/README.md).  
**Invoice Settings** still the richest sample (Express Pay toggles → entry **24**). Apply never clicked.

## Automation gotchas

- `BM_CLICK` on page circles often does **not** flip icons; use real click on the green circle until it turns red.
- Double-click too far right of a sidebar icon can hit Offers grid → **View Offer** (Esc/Close, never Save).
- Settings physical open (window at 0,0): ~`(155,360)` worked for the Settings gear on page 3.
- Cascades (Advanced Search, Select Item, Select Warehouse): Cancel/Esc; warehouse cancel may leave an Error → OK.
- Closing cluttered Item Manager / DashBoard errors: close all extras, reopen Set-Up.

## SmartPOS parity notes

- SmartPOS Set-Up **hub is built** (built managers + placeholders). Settings **children** stay deferred except overlaps already built (Reorder, Category Manager).
- Never copy About Us HDPOS/Hyper Drive strings or logos.
- Footer Backup/Restore should warn like the original; do not auto-run restore in tests.

## Deep pass (`deep/`)

See [deep/README.md](deep/README.md). Every sidebar module has `p*_*.md` + `.inv.txt` (toolbar tiles, filters, buttons).  
Safe tile opens done for several page-1 modules; rest inventory-only. Settings children Cancel-pass **complete** (`deep/settings/`).

## Not checked / open depth

- Apply inside any Settings child (live DB / config persist).
- Full safe-probe pass on pages 2–4 View/Show tiles.
- Save/Delete/Add inside module managers (live DB).
