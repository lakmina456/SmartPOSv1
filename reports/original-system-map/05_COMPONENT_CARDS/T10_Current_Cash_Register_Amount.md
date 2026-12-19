# 10 Current Cash Register Amount

- **Id:** T10
- **Parent:** Main billing
- **Source note:** `behaviour_map/10_Current_Cash_Register_Amount/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 10 Current Cash Register Amount

Status: **CLOSED** + **DEEP** (2026-12-12 night)  
Parent entry: Main billing toolbar tile **Current Cash Register Amount** (MSAA Idx 3)  
Opened by: toolbar tile  
Date: 2026-12-12 (initial + deep)  
Verified against: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/`  
Screenshots: `screenshots/` (incl. `100`–`105` deep)  
Probe log: `deep_probes.txt`  
Cross-link: `../../button_audit/screenshots/10_Window_Cash_Register_Amount_Details.md`

## Corrections vs older notes

- Window title is **Cash Register Amount Details**.
- **Close** closes the dialog (`BM_CLICK` or mouse `[HD]::Click`); older button_audit “nothing changed” was wrong.
- Dialog is **modal**: while open, main `HDPOS Smart V2` is disabled (`IsWindowEnabled` = false) (**verified** deep).
- **Esc closes the dialog** (**verified** deep, twice). First CLOSED note that Esc does **not** close was **wrong**.
- Only interactive controls: **Print (F5)** and **Close**. All amounts are static labels (no EDIT).
- Button order on footer: **Close** left (@991), **Print (F5)** right (@1078) in this session’s layout.
- **Total** = Current Cash + cheque amount + credit-card amount + food coupon (**verified** arithmetically deep).

## 1. Entry

| | |
|---|---|
| From | Main billing |
| Trigger | Toolbar tile `Current Cash Register Amount` |
| Enabled | Empty invoice **and** invoice-with-item (**verified** both, first pass) |
| Blocks open? | None observed |
| Opens | **Cash Register Amount Details** (modal) |

## 2. Window anatomy (read-only summary)

Values change with live DB. Deep session sample:

| Label (verbatim) | Value seen (deep) |
|---|---|
| Business Location: | Hyper Drive Grocery Store |
| Cash Register Number : | 01 - Manager's Drawer |
| Current Cash : | 87,18,053.46 |
| Number of Cheques : | 1 · with amount: 11,775.00 |
| Number of credit card slips : | 5 · with amount: 6,998.76 |
| Current Food Coupon Amount : | 0.00 |
| Total : | 87,36,827.22 |

Check: `8718053.46 + 11775.00 + 6998.76 + 0.00 = 8736827.22` (**match**).

Layout: location + register · current cash · cheques count/amount · card slips count/amount · food coupon · footer Total + Close + Print (F5).

No toolbar tiles. No editable fields. No grid. No child dialogs on open/close/Esc.

## 3–4. Controls / disabled

See [controls.md](controls.md). Print and Close always enabled on open. No conditional disable observed.

## 5. Flows

See [flows.md](flows.md).

## 6. Keyboard

| Key | Action | Notes |
|---|---|---|
| F5 | Print | **NOT CLICKED** (print/spooler risk) |
| Esc | Close dialog | **Does close** (**verified** deep) → main |

## 7. Messages

None for open / Esc / Close. Print path untested.

## 8. Children

None.

## 9. Not clicked

| Control | Why | Purpose |
|---|---|---|
| Print (F5) | May print / hit printer spooler | Print current register amount summary |

## 10. Unknowns

- Exact Print destination (printer dialog vs silent / report preview).
- Multi-register values after Change Cash Register (depends on entry 12 / live register).

## 11. Close criteria

- [x] Inventory complete (labels verbatim)  
- [x] Close verified (mouse)  
- [x] Esc verified (closes)  
- [x] Modal main-disable verified  
- [x] Total arithmetic verified  
- [x] Enablement empty + with-item (first pass)  
- [x] Print skipped with reason  
- [x] Back on main  

## Parity hint

SmartPOS cash-register amount dialog: modal read-only summary, matching labels (watch trailing spaces on `Cash Register Number :` / `Current Cash :`), Total = cash + cheques + cards + coupons, **Print (F5)** + **Close**, **Esc closes**, Close left of Print in reference layout. Not an editable form.

## Print (F5) — live check 2026-12-13 (user approved one click)
- Print button and F5 both open the Windows print dialog titled "HDPOSsmartV2.SA - Print" (no preview). Cancel returns to the open, enabled dialog.
- Esc closes the dialog. The printed page was NOT inspected (Print inside the dialog never pressed). Shots: screenshots/200..203_*.png.


## Controls note

# 10 Current Cash Register Amount — controls

Legend: **V** = verified live · **S** = skipped safety · deep = 2026-12-12 night

| ID | Region | Caption | Type | Shortcut | Enabled on open | Action | Risk | Evidence |
|---|---|---|---|---|---|---|---|---|
| L1 | Body | Business Location: + value | static | — | — | display | V | `101` |
| L2 | Body | Cash Register Number : + value | static | — | — | display (note space before `:`) | V | `101` |
| L3 | Body | Current Cash : + amount | static | — | — | display | V | `101` |
| L4 | Body | Number of Cheques : + count + with amount: + amt | static | — | — | display | V | `101` |
| L5 | Body | Number of credit card slips : + count + with amount: + amt | static | — | — | display | V | `101` |
| L6 | Body | Current Food Coupon Amount : + amount | static | — | — | display | V | `101` |
| L7 | Footer | Total : + amount | static | — | — | = cash+chq+card+coupon (**V** arith) | V | `101` |
| B1 | Footer | Close | button | Esc also | en | closes modal → main | V | `105` / Esc `103` |
| B2 | Footer | Print (F5) | button | F5 | en | **NOT CLICKED** | S | — |

