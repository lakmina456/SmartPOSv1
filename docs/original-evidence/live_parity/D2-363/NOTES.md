# D2-363 Item not found box, and every SmartPOS message box: parity proof (2026-12-21)

Original evidence: `original_unknown.png` (E-085), `original_pick_held_with_line.png` (today), button_audit
01/001, 01/004, 02/012, 02/014. SmartPOS: the `smartpos_*.png` files. All pairs: `side_by_side.png`.

## Measured (visible window, y from the caption bottom)

| Box | Original | SmartPOS |
| --- | --- | --- |
| Information, no item to change quantity | 312 x 78, text x 23-278 | 311 x 78, text x 23-278 |
| Information + Yes/No, item not found (2 lines) | 320 x 91, line 1 x 51-285, line 2 x 9-223 | 319 x 91, same |
| Error, no held invoices | 193 x 78, text x 8-158 | 193 x 78, text x 8-158 |
| Confirm, cancel invoice | 389 x 78, text x 9-358 | 388 x 78, text x 9-358 |
| Error, invoice in progress (one line) | 709 wide, text x ..-674 | 709 wide, text x 8-674 |
| Change Business Location Warning Message | buttons at x 97 / 178 / 286, text 393 px | buttons at x 97 / 178 / 286, text 393 px |

Message font: Verdana 11 px, 13 px line pitch. Caption: small, no icon, no close button (the Warning Message keeps
the app icon and X). Buttons 62 x 21 (Warning Message: 73 / 100 / 73 x 21).

## Behaviour found live today (observe only, nothing saved)

- Original, a line on the bill, no held invoices, F7: Error "There is already an invoice in progress. Please cancel
  or hold the current invoice before picking another held invoice." The in-progress check comes first. SmartPOS
  checked the held list first; fixed in `BillingViewModel.PickHeldInvoice`.
- Steps in the original: restored without activation, barcode T00001 (weighed item: Get Weight, 1 Kg), F7, OK,
  F10, Yes (bill cancelled), minimized again. SQL row counts of all 278 non-empty tables identical before and after.

## Still different (ledger LIVE-G01)

Button face: white Windows 11 style with a blue focus border in the original; grey with a dotted focus rectangle
in SmartPOS.
