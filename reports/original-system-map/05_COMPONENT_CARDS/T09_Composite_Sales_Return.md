# 09 Composite Sales Return

- **Id:** T09
- **Parent:** Main billing
- **Source note:** `behaviour_map/09_Composite_Sales_Return/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 09 Composite Sales Return

Status: **CLOSED** (parent) + **DEEP** (2026-12-12 night pass)  
Parent entry: Main billing toolbar tile **Composite Sales Return** (MSAA Idx 1; leftmost yellow loop-arrows tile)  
Opened by: toolbar tile click (always enabled on empty invoice in this session)  
Date: 2026-12-12 (initial + deep)  
Verified against: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/`  
Screenshots: `screenshots/` (incl. `100`–`118` deep)  
Probe log: `deep_probes.txt`  
Cross-link shallow audit: `../../button_audit/screenshots/09_Window_Composite_Sales_Return.md`

## Corrections vs older button_audit / first CLOSED note (2026-12-12)

- Tile Idx 1 is **Composite Sales Return**, not “Refresh”. Separate tile **Sales Return** (Idx 8) opens Sales Return Manager.
- `Change Quantity F2` / `Change Price F3` are **not** DB-destructive by themselves; with a selected return line they open dialogs. Empty grid: no dialog (silent no-op).
- `Remove Item F4` opens **Confirm Delete** (in-memory list); Yes would remove line, not post a saved return.
- `View Sales Invoice`: button can stay **enabled** with empty grid; click is **silent no-op** (stays on CSR). Opens **Sales Invoice Details** only with invoice context / lines from invoice.
- `Add All Items from Invoice` enables when **Allow to Return Without Invoice** is unchecked (invoice mode), including when an invoice number is already present.
- **Cancel is dirty-gated:** empty / untouched CSR → Cancel closes **straight to main** (no Confirm). After lines loaded (Add All / items) → **Confirm Exit**. First CLOSED note that Cancel always Confirm-Exit was **wrong for empty**.
- Sales Return Number + Date statics open **Edit Document Number And Date** (same dialog).
- Empty **Accept (F8)** → Information `Please Select at least one item` (does **not** save). Accept && Print still not clicked (print risk).
- Invoice Number `...` and Reference Number `...` both open **Sales Invoice Manager** (same window title).

## 1. Entry

| | |
|---|---|
| From | Main billing (`HDPOS Smart V2`), empty invoice OK |
| Trigger | Toolbar tile MSAA name `Composite Sales Return` |
| Shortcut | None observed on main for this tile |
| Blocks open? | None observed on empty invoice (**verified**) |
| Opens | Modal-ish window titled **Composite Sales Return** |

Default on open (this DB): Business Location = store name (read-only + disabled `...`); Sales Return Number link `Hyp-SR00005`; Date `12/12/2026`; Allow Without Invoice unchecked; Customer empty; Outstanding 0.00; Warehouse = store; refund = Issue StoreCredit; grid empty; totals 0.00.

## 2. Window anatomy

1. **Toolbar** (2 tiles): Edit Sales Return Tax · Change Sales Return Tax · Help `?` (empty-caption button top-right)
2. **Header**: Business Location (locked) · Sales Return Number · Date · Allow to Return Without Invoice
3. **Customer / warehouse**: Customer + `...` · Outstanding Balance · Warehouse + `...` · Email + Send email · Mobile + Send SMS
4. **Select Item** (left group) vs **Select Invoice** (right group) — mutually gated by Allow checkbox
5. **Refund method** radios: StoreCredit · Return Cash · GiftCard · Cheque · BankTransfer · Save Advance Amount
6. **Grid** of return lines
7. **Blue action buttons**: View Sales Invoice · Sales Tax Detail · Change Qty F2 · Change Price F3 · Remove Item F4 · Show/Hide Taxes F11
8. **Charges / notes / executive**: Additional Tax · Freight · Packing · Sales Executive · Notes · Pick Message
9. **Totals**: Total Amount · Round Off · Grand Total · Subsidy · Customer Pending
10. **Accept & Print (F5)** · **Accept (F8)** · **Cancel**

## 3. Control inventory

See [controls.md](controls.md).

## 4. Disabled / conditional (summary)

| Control | Disabled when | Enables when |
|---|---|---|
| Business Location `...` | Always in this session | **UNTESTED** (likely multi-location / permission) |
| Select Item fields + `...` | Allow Without Invoice **off** | Allow **on** |
| Invoice Number / Ref `...`, By Item Name | Allow **on** | Allow **off** |
| Add All Items from Invoice | Allow **on** | Allow **off** |
| View Sales Invoice | No source invoice context | Invoice loaded / items from invoice |
| Sales Tax Detail | No line / no tax context | At least one return line present |
| Send SMS | Always DIS this session (mobile had value) | **UNTESTED** (config / checkbox / gateway) |
| GiftCard / Cheque / BankTransfer / Save Advance | Always DIS this session | **UNTESTED** (payment method setup / customer) |
| Freight / Packing / Additional Tax edits | Read-only / DIS this session | **UNTESTED** |
| Accept / Accept & Print | Enabled even empty | **NOT CLICKED** (persists) |

## 5. Flows

See [flows.md](flows.md).

## 6. Keyboard map

| Key | Action | Works when | Notes |
|---|---|---|---|
| F2 | Change Quantity | Line selected | Opens **Enter Batch Quantity**; empty grid = no-op |
| F3 | Change Price | Line selected | Opens **Change Price**; Cancel safe |
| F4 | Remove Item | Line selected | **Confirm Delete**; No keeps line |
| F5 | Accept & Print | Always enabled visually | **NOT CLICKED** |
| F8 | Accept (also OK in child dialogs) | CSR accept / qty OK | Accept on CSR **NOT CLICKED** |
| F11 | Show/Hide Taxes | Always | Stays on CSR; toggles tax columns (**verified** stay-on-window) |
| Esc | Close some dialogs | Varies | Prefer Cancel/No buttons; some need mouse click |

## 7. Messages catalogue

| Title | Body (exact) | Trigger |
|---|---|---|
| Information | Please select the Item to show the tax details. | Edit Sales Return Tax with no line |
| Information | Please Select at least one item | Accept (F8) with empty grid (**verified** deep) |
| Warning | Item "Amul Pasturised Butter 100g" with Barcode "T00080" has an expiry date of "04/12/2017" this is "3531""days" earlier than today. | Add All Items (expired stock) — punctuation as shown |
| Confirm Delete | Are you sure, you want to remove "Amul Pasturised Butter 100g" from list? | Remove Item F4 |
| Confirm Exit | Are you sure,

## Controls note

# 09 Composite Sales Return — control inventory

Legend: **V** = verified live 2026-12-12 · **S** = skipped safety · **U** = untested enablement

| ID | Region | Caption / name | Type | Shortcut | Enabled on open (empty, Allow off) | Enablement rule | Action result | Risk | Evidence |
|---|---|---|---|---|---|---|---|---|---|
| T1 | Toolbar | Edit Sales Return Tax | tile | — | en | needs selected line for detail | No line → Information; with line → Change Tax Structure Detail For Item | V | `030`/`032`/`067` |
| T2 | Toolbar | Change Sales Return Tax | tile | — | en | always (opens manager) | Tax Manager | V | `033` |
| H1 | Header | Help `?` (empty caption @1427,222) | button | — | en | — | No dialog observed | U | live click |
| BL | Header | Select Business Location + `...` | edit+btn | — | DIS | U | — | V/U | open inventory |
| SR | Header | Sales Return Number | static | — | shows next number | click always | **Edit Document Number And Date** | V | `105`/`112` |
| DT | Header | Date | static | — | shows today | click always | same Edit Document dialog | V | `105`/`113` |
| AW | Header | Allow to Return Without Invoice | check | — | en | toggle | On: enables Select Item, disables invoice side; Off: reverse. View Sales Invoice tends DIS until invoice/items | V | `010`/`011`/`050` |
| CU | Customer | Customer + `...` | edit+btn | — | en | — | Customer Manager | V | `021` |
| OB | Customer | Outstanding Balance | readonly | — | shows 0.00 | customer-driven | Display | V | open |
| WH | Customer | Warehouse + `...` | edit+btn | — | en | — | Select Warehouse (Search/OK/Cancel) | V | `probe_warehouse` |
| EM | Customer | Customer Email + Send email | edit+btn | — | email en; Send email en | S on Send | May send mail | S | — |
| SM | Customer | Mobile + Send SMS | edit+btn | — | mobile en; Send SMS DIS | U | SMS | V/U | mobile had value still DIS |
| BI | Select Item | Barcode / Item Name / Search Code + `...` | edits+btns | Alt hints in labels | DIS on open | Allow ON | `...` → Select Item | V | after Allow |
| IV | Select Invoice | Invoice Number + `...` | edit+btn | — | en on open | Allow OFF | Sales Invoice Manager | V | `051`/`107` |
| RF | Select Invoice | Reference Number + `...` | edit+btn | — | en on open | Allow OFF | Sales Invoice Manager (same as Invoice) | V | `108` |
| BN | Select Invoice | By Item Name | button | — | en when Allow OFF; DIS when Allow ON | Allow OFF | Select Item By Name | V | `069` |
| AA | Select Invoice | Add All Items from Invoice | button | — | DIS when Allow ON; en when Allow OFF | Allow OFF + invoice context | Loads lines; may Warning on expired items; enables Sales Tax Detail / View Sales Invoice | V | `053`/`055`/`060` |
| R1 | Refund | Issue StoreCredit | radio | — | en (default) | — | Selects refund mode; no dialog | V | click |
| R2 | Refund | Return Cash | radio | — | en | — | Selects mode; other modes stayed DIS | V | `068` |
| R3–R6 | Refund | GiftCard / Cheque / BankTransfer / Save Advance | radio | — | DIS | U | — | U | — |
| A1 | Actions | View Sales Invoice | button | — | often **en** even empty; dialog only with invoice context | needs invoice/lines for details | Empty → silent no-op; with invoice → Sales Invoice Details | V | `062`/`106` |
| A2 | Actions | Sales Tax Detail | button | — | DIS empty | needs line | Tax Structure Detail | V | `061` |
| A3 | Actions | Change Quantity F2 | button | F2 | en | line for dialog | Enter Batch Quantity (OK F8 / Cancel); empty = no-op | V | `065` |
| A4 | Actions | Change Price F3 | button | F3 | en | line for dialog | Change Price (Change F8 / Cancel); empty = no-op | V | `066` |
| A5 | Actions | Remove Item F4 | button | F4 | en | line for confirm | Confirm Delete Yes/No | V | `071` |
| A6 | Actions | Show/Hide Taxes F11 | button | F11 | en | — | Stays on CSR; toggles tax columns | V | `063`/`064` |
| CH | Charges | Additional Tax / Freight / Packing | fields | — | DIS/readonly here | U | Display 0.00 | V/U | — |
| SE | Charges | Sales Exe
