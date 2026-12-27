# D2-004 Item Batch Manager: live parity proof (21 Dec 2026)

## Original
- `original.png` (= `reports/doc2-live-check/orig_batch_manager.png`): Set-Up > Items > select a batch item >
  Show Batch Detail. Window 739 x 554 (capture), client = capture - (8, 31).
- Tiles (40 x 40, y 3): Update Batch details, View, Delete | Sales History, Sales Return History |
  Purchase History, Purchase Return History.
- Dates show `21/12/2026` (the Date Format setting `dd/MM/yyyy`).
- Grid: 1 px black frame (2 px on top, then a grey and a white line), header 74 px + 1 px line, rows 31 px + 1 px line,
  Verdana bold 24, header 16 bold, wrapped (Total / Quantity, Sales / Measuring Unit). Sorted by Expiry Date (glyph shown).

## SmartPOS
- `smartpos.png`: Set-Up > Items > search "Corn" > T00071 > Show Batch Detail (UIA, SmartPOS window only).
- `side_by_side.png`: original left, SmartPOS right.

## Measured (capture pixels, original / SmartPOS)
| Feature | Original | SmartPOS |
|---|---|---|
| Grid top lines (black, grey, white) | 264-265, 266, 267 | 264-265, 266, 267 |
| Header band | 268-341, line 342 | 268-341, line 342 |
| First row | 343-373, line 374 | 343-373, line 374 |
| Grid side frame | x 8 and 730 black | x 8 and 730 black |
| Bottom line | 472 | 472 |
| Column lines | 154 / 318 / 462 / 582 / 702 | 155 / 319 / 463 / 583 / 703 |
| Header ink col 2 / col 3 | 162-289 x 289-322 / 326-392 x 289-319 | 162-290 x 289-322 / 327-393 x 289-319 |
| Search / ! / -> left border | 610 / 677 / 700 | 610 / 677 / 700 |
| Apply Creation Date ink | 444-536 x 182-192 | 444-536 x 182-192 |
| Show Batches With Zero Stock ink | 135-282 x 200-208 | 135-282 x 200-208 |
| Total Records ink | 329-407 x 497-505 | 329-408 x 497-505 |
| Close top-left | 647, 517 | 647, 517 |
| Date text | 21/12/2026 | 21/12/2026 |

All within 1 px.

## Fixed on the way
- `date.format` was never applied: every WPF DatePicker showed the US format. `Services/DateFormatting.cs` now sets
  the app culture's short date / time patterns from the settings (and follows changes). Ledger row LIVE-G04.

## Known look differences (ledger rows, not this gap)
- DatePicker button: WPF calendar "15" button vs the WinForms drop-down with a calendar glyph (LIVE-G05).
- Horizontal scroll bar (WPF arrows vs Win11 thin bar) and the header sort glyph at the right edge (LIVE-G06).
- White Win11 buttons vs grey WinButton (LIVE-G01).
- Data differs (the original's test item has 1 batch, SmartPOS's Corn Flakes has 2), so the alternate row colour
  could not be compared.
