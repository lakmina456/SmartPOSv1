# SmartPOSv1 main billing screen: gap list

Compared on 11 Dec 2026 against every image in `HDPOS_Investigation/screenshots/01_Main_Billing_Screen`
(plus the main-screen states in `05_Test_Sale_Workflow`). Changes are local only, not committed.

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Toolbar icons | Glossy tiles, round corners; several drawings off (receive payment, change price, refresh, register transfer/change, location, purchase price, spot/cancel spot, switch user) | 14 tiles redrawn in `make_icons.py`: flat tiles with small corners, gold coin piles, loop arrows for refresh, scalloped spot stickers, grey cancel spot, new tile colours |
| Toolbar size | 42px tiles, 26px group gap, gear 24px centred | 41px tiles, 28px gap, gear 28px top-aligned |
| Change price tile | Faded on an empty invoice | Live on an empty invoice, as in the reference |
| Header | Rows 20/25/25/25, 22px boxes, Held counter, help tile `#1F4E8C`, address 15pt, logo 66 | Rows 22/24/24/24, 20px boxes, no Held counter, help tile `#0F4F8A`, address 14.67pt, logo 62, Date fixed position |
| Invoice grid | Header 62px / font 16, rows 33px, column widths off | Header 58px / font 14.67, rows 32px, widths 44/181/*/79/100/189/171/150 |
| Show Offer Details (F12) | Opened a message box | Toggles an offer panel under the grid (message line + 3 empty boxes) and the button reads Hide Offer Details |
| Right panel buttons | Margins gave uneven gaps, grid 204px, Set-Up 16pt | 86×66 buttons with 5/4px gaps, grid 210px, Set-Up 15pt |
| Totals | Equal-width boxes | Total 186×36, Discount 145×22, Quantity 163×22, right-aligned with reference gaps |
| Customer / Sales Executive | 21px boxes, rows 24 | 140×20 boxes, rows 28 apart, 22px lookup |
| Pay buttons | 104px block, 12.5–13pt captions | 88px block, 11pt captions, "Save & Print / Estimate" on two lines |

## Still differs, and why
- **Icon art is our own drawing, not a copy.** AGENTS.md section 2 forbids copying the reference's images, so the
  tiles match colour, shape and layout but not pixel for pixel.
- **Dialog glyph tiles were not regenerated.** They need Windows' Segoe MDL2 Assets font; run
  `python Assets\Toolbar\make_icons.py` on Windows to refresh them (the main 14 tiles are already written).
- **Dialogs not re-audited in this pass** (Change Price, Spot Discount, Held Invoice, Manage Tool Strip, etc.).
  They exist in `Views/`, but only the main screen was compared line by line.
- **Fonts on screen may differ slightly**: sizes were measured from downscaled screenshots.
- **Not built or run.** The .NET SDK download host is blocked in the build container, so neither the
  compile nor the look has been checked. XAML files were checked as well-formed XML only.

## Not part of this pass
- About 100 PNGs under `Assets/` and `obj/` already showed as modified before this work started; they were left as they were.
