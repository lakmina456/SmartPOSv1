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
| Confirm Exit | Are you sure, you want to cancel composite sales return? | Cancel **only when dirty** (lines present) |

## 8. Children

| Child | Opened by | Deep note |
|---|---|---|
| **Edit Document Number And Date** | Sales Return Number or Date static | **Deep:** Prefix combo (`Hyp-SR`), Number edit (DIS until Change Number), datetime picker (DIS until Change Date), Change Number / Change Date, Sample Code, OK (DIS until a Change* unlock), Cancel. OK not clicked. Shots `105`/`112`/`113` |
| Customer Manager | Customer `...` | `button_audit/..._Customer_Manager.md` |
| Select Warehouse | Warehouse `...` | open-level here |
| Select Item | Item Name / Search Code `...` (allow-without mode) | open-level; OK can return to CSR |
| Select Employee | Sales Executive `...` | open-level |
| Manage Document Note | Pick Message | open-level / audit |
| Sales Invoice Manager | Invoice **or** Ref `...` | same window for both (**verified** deep) |
| Select Item By Name | By Item Name | open-level |
| Tax Manager | Change Sales Return Tax tile | open-level / audit |
| Change Tax Structure Detail For Item | Edit Sales Return Tax (with line) | open-level |
| Tax Structure Detail | Sales Tax Detail | open-level |
| Sales Invoice Details | View Sales Invoice (with invoice context) | empty click = silent |
| Enter Batch Quantity | F2 | open-level |
| Change Price | F3 | open-level |
| Confirm Delete / Confirm Exit / Information / Warning | as above | messages captured |

## 9. Not clicked (safety)

| Control | Why | Inferred purpose |
|---|---|---|
| Accept (F8) with lines | Would save sales return | Persist return (empty Accept **was** probed → Information only) |
| Accept && Print (F5) | Save + print | Persist + print |
| Send email | May send / queue email | Customer email |
| Send SMS | Disabled anyway | Customer SMS |
| OK inside Edit Document Number And Date | Would change SR#/date | Document identity |
| Change (F8) inside Change Price | Would alter line price | Price override |
| OK (F8) inside Enter Batch Quantity after edit | Would change qty | Qty change (Cancel used) |
| Yes on Confirm Delete | Would remove line | In-memory remove (No used) |

## 10. Unknowns / UNTESTED (remaining)

- Help `?` button: no top-level dialog (**verified**); may open external help — still UNTESTED further.
- Exact enablement for GiftCard / Cheque / BankTransfer / Save Advance Amount (still DIS with lines + Return Cash).
- Exact enablement for Send SMS (mobile populated still DIS).
- Whether Freight/Packing/Additional Tax edits unlock under settings (still DIS/readonly).
- Business Location `...` (still DIS this session).
- Without-invoice: select row in Select Item → line totals → Accept path (OK without row selection did not clearly add a priced line).
- Accept && Print empty-message (skipped; likely same as Accept or then print).

## 11. Close criteria checklist

- [x] Visible controls inventoried
- [x] Safe clickables exercised (or explained)
- [x] Disabled explained or marked UNTESTED with reason
- [x] Child windows documented at open-level / cross-linked; Edit Document deep
- [x] Returned to clean main (`HDPOS Smart V2`) — empty Cancel direct; dirty Cancel → Confirm Exit → Yes
- [ ] Full deep re-crawl of every Customer Manager tile — deferred to existing `button_audit` + future pass if needed

## Parity hint (observation only)

SmartPOS must treat leftmost main toolbar tile as **Composite Sales Return** (not refresh); keep separate **Sales Return** manager. Match Allow mutual exclusion, dirty-gated Confirm Exit, empty Accept Information wording, Edit Document Number And Date from SR#/Date, Invoice+Ref both → Sales Invoice Manager, silent empty View Sales Invoice, expiry Warning on Add All, F2/F3/F4/F11.
