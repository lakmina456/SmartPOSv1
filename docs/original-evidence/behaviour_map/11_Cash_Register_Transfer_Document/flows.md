# 11 Add New Cash Transfer — flows

## Flow A — Open / Cancel / Esc

1. Main billing → toolbar **Cash Register Transfer Document**.
2. Modal **Add New Cash Transfer**; main disabled.
3. **Cancel** → main, **no Confirm**.
4. **Esc** → main, **no Confirm** (**verified** deep).

**Verified.**

## Flow B — Mode destinations

1. On open: To Cash Register `...` → **Select To Cash Register** (Cancel).
2. **Empty Cash Register**: extra `...` → **Manage Cash Register** (Cancel; OK skipped).
3. Toggle **Transfer To Cash Register** until To Bank `...` enabled → **Select Bank Branch** (Cancel).
4. Select Bank Account `...` enable-after-branch: **UNTESTED** (OK skipped).

**Verified** open paths; account unlock U.

## Flow C — Document number / date

Click Cash Transfer Number or Date → **Edit Document Number And Date** → Cancel.

**Verified** deep.

## Flow D — Select Denomination

Click **Select Denomination** → **Currency Denominations** (notes/coins qty edits, Clear, OK, Cancel). Cancel used.

**Verified** deep.

## Flow E — Pick Message

Pick Message → Manage Document Note. OK with no selection → Information `Please select note.` Close dismisses picker.

**Verified** (first pass).

## Flow F — Card detail tile

Show Additional Transaction Detail → Credit Card Transaction Detail. Select All / Unselect / Invert stay on parent.

**Verified.**

## Flow G — Save validation (no persist)

Save (F8) without destination → Information `Please specify 'Adjustment Cash Register'.` → OK → stay on transfer window.

Save with valid destination / Save & Print: **not clicked**.

**Verified** empty path deep.
