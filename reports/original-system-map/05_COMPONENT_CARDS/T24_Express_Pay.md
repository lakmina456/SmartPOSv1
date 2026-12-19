# 24 Express Pay

- **Id:** T24
- **Parent:** Main billing
- **Source note:** `behaviour_map/24_Express_Pay/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 24 Express Pay (F5)

Status: **CLOSED** (open-level + save path observed)  
Toolbar / main: **Express Pay (F5)** lime pay button  
Primary window after success: main billing (new empty invoice)  
Date: 2026-12-12  
Verified: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/` + real mouse where needed  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
EMPTY|OPENS|Information|MSG|Invoice amount is zero.
WITH_ITEM|OPENS|Returnable Amount|MSG|136.34 || 0.00 || Received  Amount  : || Ctrl+P || Returnable Balance : || Final Total : || Roundoff Amount  : || 0.00 || Total  Before roundoff : || 136.34 || Hyp-I00025 || Number :
INVOICE_BEFORE|Hyp-I00025|AFTER|Hyp-I00025
RETURNABLE_OK|OPENS|Error|MSG|Received amount cannot be less than final invoice total.
FINAL_INVOICE|Hyp-I00025
EP_COMPLETE|FRONT|Save Print Output As|MSG|0.00 || Quantity Total : || 3 || Total : || Discount Amount  : || 409.01 || &Customer : || &Sales Executive : || Alt+T || Date : || 12/12/2026 || Hyp-I00025 || Invoice # : || Search with S&tock : || Search C&ode : || Alt+I || &Item Name : || Alt+B || &Barcode : || 01 - Manager's Drawer|RECV|409.01
FINAL|inv=Hyp-I00026|qty=0
```

## Summary (verified)

| Condition | Result |
|---|---|
| Empty invoice (amount 0) | **Information**: `Invoice amount is zero.` (one OK). No save. |
| Invoice with line(s) | Opens **Returnable Amount** (same family as Pay Now / Receive Payment returnable UI). Shows Final Total, Received Amount, Returnable Balance, Roundoff, Total Before roundoff, invoice Number. |
| Returnable Amount OK with Received &lt; Final Total | **Error**: `Received amount cannot be less than final invoice total.` Invoice number unchanged. |
| Received Amount = Final Total, then OK | Completes sale **without a separate Confirm**. Invoice advances (e.g. Hyp-I00025 → Hyp-I00026); main returns empty qty=0. May surface **Save Print Output As** when print-on-express is on. |
| Confirmation before save | **None** — Express Pay commits once Returnable Amount accepts. |

## Settings that gate this UI (from Set-Up → Settings → Invoice)

Opened live under **Invoice Settings** (Page1), Cancel only (no Apply):

- Payment: **Show Returnable Amount PopUp** checked.
- **Invoice Express Pay Settings:**
  - Show Express Pay Button — checked
  - Show Invoice Express Pay Warning — unchecked
  - Print Invoice In Express Pay — checked
  - Default payment mode of Express Pay — Cash
  - Show Express Pay Returnable Amount PopUp — checked

## SmartPOS parity notes

- AGENTS.md already: Express Pay saves at once without confirmation — **matches** original after Returnable Amount OK.
- Empty message should be modal **Information** `Invoice amount is zero.` (not status-only).
- Enforce Received ≥ Final Total with the exact Error text above.
- Do not invent a Yes/No Confirm between Returnable Amount and commit.

## Not checked

- Express Pay with customer / credit / non-cash default mode.
- Behaviour when “Show Invoice Express Pay Warning” is on.
- Behaviour when Returnable Amount popups are unchecked in Invoice Settings.
- Print dialog contents beyond seeing **Save Print Output As** (cancelled / dismissed; live DB already advanced one invoice).

## DEEP (2026-12-13 Wave 1) — empty only

F5 empty → Information `Invoice amount is zero.` (**re-verified**).  
With-item Returnable Amount → **Wave 2**.

## DEEP (2026-12-13 Wave 2) — with-item Returnable

Implemented from prior live map (E-008 / 020_returnable_amount) — **no new original save** this wave.

| Step | Original | SmartPOS |
|---|---|---|
| F5 with lines | Returnable Amount (editable Received, Ctrl+P fill) | `ExpressReturnableWindow` |
| Received &lt; Final + OK | Error `Received amount cannot be less than final invoice total.` | same Error modal; dialog stays |
| Cancel / Esc | no save | no save |
| Received ≥ Final + OK | save cash, no Confirm; may print | save cash, no Confirm; print still stub |

