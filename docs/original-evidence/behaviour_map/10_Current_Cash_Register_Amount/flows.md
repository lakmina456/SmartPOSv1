# 10 Current Cash Register Amount — flows

## Flow A — Open and close

1. Main billing (empty or with items).
2. Toolbar **Current Cash Register Amount** (MSAA Idx 3).
3. Modal **Cash Register Amount Details**; main `IsWindowEnabled` = false.
4. **Close** (mouse or `BM_CLICK`) → main restored and re-enabled.
5. **Esc** also closes → main (**verified** deep; corrects first CLOSED note).

**Verified.**

## Flow B — Print (blocked)

Print (F5) enabled always on open. **Not clicked** (printer / side effects).

## Flow C — With invoice in progress

Tile stays enabled with a line on the invoice. Dialog opens same way. Closing does not clear the invoice. (First pass: test line cancelled afterwards via Cancel Invoice F10 → Confirm Yes.)

**Verified** (first pass).

## Flow D — Total composition

Total = Current Cash + cheque `with amount` + credit-card `with amount` + Current Food Coupon Amount.

Deep sample matched exactly.

**Verified.**
