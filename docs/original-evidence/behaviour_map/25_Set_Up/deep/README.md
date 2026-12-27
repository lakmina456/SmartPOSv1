# Set-Up deep investigation

Date: 2026-12-12  
Method: `tools/hdpos-audit/setup_deep.ps1` (inventory + selective safe probes)  
Safety: no Save / Delete / Import / Export / Print / Email / SMS / Apply / Restore proceed  
Artifacts: `p{page}_{idx}_{Name}.md` + `.inv.txt` · Settings hub children → `settings/` (in progress)

## Pass status

| Pass | Scope | Status |
|---|---|---|
| A — Sidebar inventory | All **58** modules pages 1–4 | **DONE** (58 `.md` files) |
| B — Safe tile opens | View / Show Filters / History / Stock / Advanced Search `!` | Partial (Items, GRN, Manage Stock…Customers deep; InventoryOnly for rest) |
| C — Settings children | 27 right-pane tiles, Cancel only | **DONE** 2026-12-13 — [settings/](settings/README.md) all 27 Cancel-only |

## Page 1 (16)

| Idx | Module | Deep file | Notes |
|---|---|---|---|
| 0 | Items | [p1_00_Items.md](p1_00_Items.md) | Many View/Show tiles; price/stock history opens |
| 1 | GRN | [p1_01_GRN.md](p1_01_GRN.md) | Edit/Template open editors — Cancel only |
| 2 | Manage Stock | [p1_02_Manage_Stock.md](p1_02_Manage_Stock.md) | |
| 3 | Transfer Stock | [p1_03_Transfer_Stock.md](p1_03_Transfer_Stock.md) | Bulk Warning → Cancel |
| 4 | Cash Registers | [p1_04_Cash_Registers.md](p1_04_Cash_Registers.md) | |
| 5 | Sales Invoices | [p1_05_Sales_Invoices.md](p1_05_Sales_Invoices.md) | Avoid Show Invoice KOTs (can leave Set-Up) |
| 6 | Customers | [p1_06_Customers.md](p1_06_Customers.md) | |
| 7 | Receive Payments | [p1_07_Receive_Payments.md](p1_07_Receive_Payments.md) | |
| 8 | Suppliers | [p1_08_Suppliers.md](p1_08_Suppliers.md) | View GRN / Purchase Returns |
| 9 | Make Payments | [p1_09_Make_Payments.md](p1_09_Make_Payments.md) | |
| 10 | Business Locations | [p1_10_Business_Locations.md](p1_10_Business_Locations.md) | Few MSAA tiles |
| 11 | Employees | [p1_11_Employees.md](p1_11_Employees.md) | |
| 12 | Sales Returns | [p1_12_Sales_Returns.md](p1_12_Sales_Returns.md) | |
| 13 | Access Rights | [p1_13_Access_Rights.md](p1_13_Access_Rights.md) | |
| 14 | Reports | [p1_14_Reports.md](p1_14_Reports.md) | 16 tiles mostly SKIP |
| 15 | Barcode Printing | [p1_15_Barcode_Printing.md](p1_15_Barcode_Printing.md) | Rate Card Mapping |

## Page 2 (16)

Warehouses → Customer Groups: `p2_00` … `p2_15_*.md`

## Page 3 (16)

Offers → Companies: `p3_00` … `p3_15_*.md`  
**Settings** (`p3_07_Settings.md`): right pane = 27 config tiles (labels in statics). Child dialogs Cancel-only.

### Settings hub tiles (order, 3 columns × 9 rows)

| | Col1 | Col2 | Col3 |
|---|---|---|---|
| R0 | Invoice | Printer | Currency |
| R1 | Technical | General | Date Settings |
| R2 | Backup | Email | Weighing Scale |
| R3 | Code Format | FA Fields | Item Fields |
| R4 | Customer Fields | Supplier Fields | Customer Item Fields |
| R5 | Rearrange | Cloud Settings | Pole Display |
| R6 | User Interface | Online Shop | FA Setting |
| R7 | Category Tree | SMS Settings | Appointment Fields |
| R8 | Additional Licenses | Employee Fields | Time Token |

**Invoice Settings** (verified earlier): tabs Page1/Page2/Page3/Customer Display Settings; Apply + Cancel; Express Pay toggles documented in entry 24.

## Page 4 (10)

Balance Sheet → Drill Downs: `p4_00` … `p4_09_*.md`

## Automation notes

- Open Set-Up icons with real double-click (`mouse_event` / Computer Use); pin window TOPMOST `(0,0)` `1008×734` when possible.
- Prefer `Start-Job` + timeout around `[HD]::Click` / `Get-HdKids` — some dialogs hang the PS host.
- Never click footer **DashBoard** (Error on this install) or Backup/Restore proceed.
- Safe-open regex must not match `Show Invoice KOTs` (returns to main toolbar).
