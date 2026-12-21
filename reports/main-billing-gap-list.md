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

## Closed upstream (user's commits 14f7685 and b251f71, merged 12 Dec 2026)
Built and checked on Windows by the user's agent (AGENT_LOG E-003, E-004), against the live original:
- Refused actions (no item, empty bill, zero amount) open a modal `Information` or `Error` box with OK, not only
  the status text: Change Quantity, Change Price, Show Stock, Show Purchase Price, Remove Item, Hold, Quantity
  Total, Express Pay ("Invoice amount is zero."), Pay Now ("Invoice Quantity is zero."), Pick Held with none held.
- Remove Item and Cancel Invoice ask a `Confirm` Yes/No question first; Cancel Invoice on an empty bill does nothing.
- Change Cash Register / Change Business Location with a bill open use the title "Change Business Location Warning
  Message" and the original's text (no space after the full stop).
- Estimate (F11, Alt+F11) refuses an empty bill ("There is no invoice in progress."), then says "not built yet".
- Switch User asks "Confirm?" first, then says "not built yet".
- Set-Up opens even with a bill in progress (the merge also removed the local in-progress check in `OpenSetUp`).
- Still open from the user's log: re-drive screens 01 to 08 in SmartPOS after these fixes; compare Show Tax Details
  and Show Offer Details with the audit shots `006` and `008` in `HDPOS_Investigation/button_audit/`.

### From the behaviour map (13 Dec 2026, unverified)
- Pictorial Billing: Sub categories, Sales Executive `...` and Print Invoice As Token are not built (BM-11 to BM-13). Switch User, Estimate and Express Pay empty paths now match the map. Details in `behaviour-map-gap-list.md`.

### Closed or changed upstream (14 Dec 2026, 3093525, unverified here)
- Switch User: Yes opens the login, and logging in as `kasun` changes the header (E-044, verified on Windows). The login window is SmartPOS's own form, not yet compared with the original login.
- Estimate (F11) saves estimates that show in Set-Up > Estimates and can be converted to an invoice.

### From the coverage check (15 Dec 2026, unverified)
- Missing: Sales Executive picker (Employee Manager has no picker mode) and the Item Manager picker behind Item Name / Search Code `...`.
- Missing: Credit Card Transaction Detail (Show Additional Transaction Detail in Cash Transfer); Cash Transfer has one select set where the original has one for cheques and one for card slips.
- The 37 extra tool strip buttons can be added but each says "not built yet".
- Holding (F6) asks for no Hold Invoice Note, so that column stays blank in the manager.
Full table: `hdpos-coverage.md`.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Sales Executive picker (F107), Item Manager picker behind Item Name / Search Code `...` (F108), unknown barcode box (F89), Save & Print Estimate caption (F91), Credit Card Transaction Detail (F110), Pictorial Billing sub categories / Sales Executive / Print Invoice As Token / Invoice Estimate (F109).
- Closed: 30 of the 37 extra tool strip buttons now open their screen (F123). Still "not built yet": Add Invoice Item Note, Add Money To Cash Register, Create Invoice From Excel, Additional Licenses, Break Invoice Item, Currency Calculator, Apply Offer on Complete Sales Invoice.
- Closed: location tax override (F113), price lists for the customer's group (F124), gift card payment (F114), round off (F115), coupons (F122, the discount is typed on Spot Discount).
- Still open: offers are not applied and F12 Offer Details stays empty. The reference keeps no discount rule on an offer (Add New Offer 0161 has type, dates and weightage only), so there is nothing to compute from; capture the offer detail screen to build it.
- Still open: a held invoice (F6) drops an applied coupon; Hold Invoice Note is still not asked.
- Our own layout: the printed slips (DocumentPrint) and the coupon number form; the reference shows neither.

## From the doc2 help-PDF audit (20 Dec 2026)

Full rows in `reports/reference-docs2-full-gap-list.md`. Billing-screen items (MainWindow.xaml stays locked; these are dialogs and commands):
- D2-001 Quantity Total link opens a message box, not the Quantity Drill Down window (WRONG_SCREEN).
- D2-003 Use Measuring Denomination items do not open the denomination popup at sale (SETTING_DEAD).
- D2-014 Alternate Barcode scans with several matches have no picker (PARTIAL).
- D2-020 Start Cash Register dialog and denomination link differ (WRONG_SCREEN).
- D2-021 Wrong-password, reset and change-password prompts differ in wording and steps (PARTIAL).
- D2-362 Employee spot-discount limit is stored but never checked at Spot Discount OK (SETTING_DEAD; deep pass).
- D2-363 Item-not-found box: live original 2026-12-21 shows Information `Item not found with barcode "<code>". Do you want to add this item ?` Yes/No. SmartPOS shows Information `Item with barcode "<code>" not found.` OK. The PDF "Item Not Found." / OK (F8) text is not what this install does (PARTIAL).
- D2-365 Admin password start-up prompt should ask Yes / No and open Password Change (PARTIAL; deep pass).
- D2-364 (Pay Now) Additional Charges and Additional Tax are missing although the settings exist (SETTING_DEAD; deep pass).
