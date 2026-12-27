# 09 Composite Sales Return — flows

## Flow A — Open / cancel (empty vs dirty)

1. Main billing, empty invoice.
2. Click toolbar tile **Composite Sales Return**.
3. Window **Composite Sales Return** opens with next SR number, today’s date, StoreCredit selected, grid empty.
4. **Empty Cancel:** closes **straight to main** — no Confirm (**verified** deep 2026-12-12).
5. **Dirty Cancel** (after Add All / lines): **Confirm Exit** `Are you sure, you want to cancel composite sales return?` · Yes / No. **Yes** → main. **No** → stay on CSR.

**Verified** both branches.

## Flow B — Allow without invoice (mode switch)

1. On CSR, click **Allow to Return Without Invoice**.
2. Select Item (Barcode / Item Name / Search Code + `...`) become **enabled**.
3. Select Invoice controls (Invoice/Ref `...`, By Item Name) become **disabled**; Add All disabled.
4. Uncheck Allow → reverse: item side disabled, invoice side enabled; Add All enabled.

**Verified.**

## Flow C — Return against invoice (happy path to lines, no Accept)

1. Allow **off**.
2. Invoice Number `...` → **Sales Invoice Manager** → OK (with a listed invoice; this DB had `Hyp-I00024`).
3. **Add All Items from Invoice**.
4. Optional **Warning** for expired item (exact text in README messages). Dismiss OK/continue.
5. Grid fills; Total/Grand update (sample Grand Total `275.00`).
6. **Sales Tax Detail** and **View Sales Invoice** become enabled.
7. Stop before Accept/Print.

**Verified** through step 6. Accept **not** run.

## Flow D — Line edits

1. With a selected line:
   - **F2** → **Enter Batch Quantity** (barcode, name, qty edit, Total Quantity, OK F8, Cancel). Cancel used.
   - **F3** → **Change Price** (old/new price, MRP, % increase/decrease often DIS, reason, Change F8, Cancel). Cancel used.
   - **F4** → **Confirm Delete** with item name. **No** keeps line.
   - **Edit Sales Return Tax** tile → **Change Tax Structure Detail For Item** (prices/tax breakdown).
   - **Change Sales Return Tax** tile → **Tax Manager** (works even without line).
   - **Sales Tax Detail** → **Tax Structure Detail**.
   - **View Sales Invoice** → **Sales Invoice Details**.
   - **F11** → tax column visibility toggle; window stays CSR.

**Verified** (Cancel/No paths).

## Flow E — Lookups (open and cancel)

| Control | Opens | Close |
|---|---|---|
| Customer `...` | Customer Manager | Cancel |
| Warehouse `...` | Select Warehouse | Cancel |
| Item Name / Search Code `...` (Allow on) | Select Item | Cancel |
| Sales Executive `...` | Select Employee | Cancel |
| Pick Message | Manage Document Note | Close/Cancel |
| By Item Name | Select Item By Name | Cancel (mouse click reliable) |
| Invoice / Ref `...` | Sales Invoice Manager | Cancel |

**Verified** open+cancel for each except Ref distinctness left lightly U.

## Flow F — Empty grid action edges

With no lines: F2 / F3 / F4 / View Sales Invoice (when enabled in Allow-on empty) produce **no dialog** (silent). Sales Tax Detail stays DIS. Edit Tax tile → Information about selecting item.

**Verified.**

## Flow G — Refund methods

StoreCredit (default) and Return Cash are selectable. GiftCard / Cheque / BankTransfer / Save Advance stayed disabled with items and Return Cash selected.

**Enablement UNTESTED** beyond “not unlocked by items alone”.

## Flow H — Persist / empty Accept

1. Empty grid **Accept (F8)** → Information `Please Select at least one item` → OK → stay on CSR (**verified** deep). Does not save.
2. Accept with lines / Accept & Print (F5) / Send email / Send SMS: **not clicked** (live DB / print).

## Flow I — Edit document number / date

1. Click Sales Return Number static (`Hyp-SRnnnnn`) **or** Date static → **Edit Document Number And Date**.
2. On open: Prefix combo editable; Number DIS; datetime picker DIS; **OK DIS**; Cancel en.
3. **Change Number** → Number edit + OK enable. **Change Date** → datetime picker + OK enable.
4. Cancel used (OK not clicked).

**Verified** deep.

## Flow J — Invoice vs Reference pickers

Both Invoice Number `...` and Reference Number `...` open **Sales Invoice Manager**. Same title; no distinct ref-only picker observed.

**Verified** deep.
