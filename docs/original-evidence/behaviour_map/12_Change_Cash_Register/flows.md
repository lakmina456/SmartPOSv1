# 12 Change Cash Register — flows

## Flow A — Open / Esc / Cancel

1. Main → toolbar **Change Cash Register**.
2. Modal **Change Cash Register**; Location locked; Register editable.
3. **Esc** → main, no Confirm (**verified** deep 2026-12-13).
4. Reopen → **Cancel** → main, no Confirm (**verified**).

## Flow B — Register lookup

1. Cash Register `...` → **Manage Cash Register** (Show General / Adjusted / All; Total Records).
2. **Cancel** → back on Change Cash Register (**verified**).

## Flow C — Invoice in progress

With a line on the bill, Change Cash Register should open **Change Business Location Warning Message**
(`There is an Invoice in progress.Please cancel or hold current invoice.` + Hold / Cancel Invoice / Do Nothing).
**UNTESTED** this deep pass (barcode edit not reached via automation). Cross-check: AGENTS.md / E-004 / SmartPOS `EnsureNoInvoiceInProgress`.

## Flow D — OK

**NOT CLICKED** (would change the live register).
