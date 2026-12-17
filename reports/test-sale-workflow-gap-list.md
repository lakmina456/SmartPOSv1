# SmartPOSv1 test sale workflow: gap list

Compared on 12 Dec 2026 against every image in `HDPOS_Investigation/screenshots/05_Test_Sale_Workflow` (0025–0046).

Not built or run, so **untested** until built on Windows. Shots 0025–0033 and 0045–0046 are 1019 px wide
(1 px ≈ 1.88 WPF units); Pay Now shots 0034–0044 are 1456 px wide (1 px ≈ 1.32).

## The flow, end to end
Type an item name (sample data has no brand names; "Butter" plays the reference's "Amul") → pick the batch item → change quantity (F2) → see stock and tax → pick a Wholesale
customer (prices drop 8.5%) → Pay Now (F8) → enter cash 500 → Save Invoice (F8) → Returnable Amount shows the
change → main screen is empty with the next invoice number.

| Ref | Screen | Status |
|---|---|---|
| 0025 | Item Name autocomplete | Fixed: list shows names only, as wide as the box, first row highlighted blue; item picture in its own 300×300 panel left of the box (`MainWindow.xaml`). Gap: HDPOS also fills the rest of the name into the box as selected text; not built. |
| 0026 | Select Item With Batch | New `Views/BatchPickerWindow.xaml(.cs)`: Item Price Detail, zero-stock / expired / purchase-price checks, grid Batch Number, Expiry Date, Sales Price, MRP, Stock; asks before an expired batch. Opens only for items that have batches (T00080, T00071, T00081 in sample data, guess). Add Batch tile not built. |
| 0027 | Enter batch quantity (F2) | Existing Change Quantity window reused; the line keeps its batch. |
| 0028 | Invoice with 2 lines | Lines merge only when item, batch, price and discount match. |
| 0029 | Item Stock Details | Not changed in this pass. Gap: reference has page buttons "1" "→" and taller rows. |
| 0030 | Show Tax Details | Tax Percent shows "***" for CGST+SGST items (`Product.TaxPercentText`); toggle caption already reads Hide Tax Details. Column widths not re-measured. |
| 0031 | Show Offer Details (F12) | Already built earlier; not changed. |
| 0032 | Customer Manager picker | New `Views/CustomerManagerWindow.xaml(.cs)`: full tool row (redrawn tiles; actions other than pick say "not built yet"), Customer Group pane, Show Images, pending-days filter, Active/Inactive/Both, search, grid with picture, Next Page, record count, OK/Cancel. Search Code column is blank in sample data. |
| 0033 | Wholesale prices applied | Picking a customer re-prices lines with their group's list: Wholesale is 8.5% off (149.00 → 136.34, 40.00 → 36.60). Lines whose price was changed by hand keep it. |
| 0034–0043 | Pay Now and its tabs | New `Views/PayNowWindow.xaml(.cs)`, `ViewModels/PayNowViewModel.cs`, shared `PaymentTabs`: invoice number/date, Customer Info, Invoice Info (gold totals, tax list), Payment Detail tabs Cash, Card, Cheque, Store Credit, Advance Amount, Approved Pending, Gift Card, Bank Transfer, Food Coupon, Sales Return, Exchange with ◀ ▶; Pending, tender lines, Note, Goods Delivered, Total Received, Returnable, F4. Buttons Save & Print Estimate (F11), Save Estimate (F12), Save & Print Invoice (F5), Save Invoice (F8), Cancel, colours sampled from 0044. |
| 0044 | Cash 500 entered | Total Received 500, Returnable = 500 − total. Only cash may be more than the amount due. |
| 0045 | Returnable Amount | New `Views/ReturnableAmountWindow.xaml(.cs)`: Quick Details with invoice number, final total, received, returnable; OK (F8). |
| 0046 | Main after save | Grid, customer and sales executive cleared; invoice number moves to the next one; status line says what was saved. |

## Still different / guessed
- Estimates (F11/F12 in Pay Now), the Denomination Calculator tile, and the delivery challan are not built; they say so. (13 Dec: Pay Now's Print prints the invoice with the default invoice report on the default printer; see `reports-gap-list.md`.)
- Sales Return, Exchange and Finance tabs in Pay Now say "not built yet"; their contents aren't visible.
- Approved Pending finance-agency fields are shown disabled (no finance agencies in sample data).
- Round Off is always 0.00.
- Tile pictures are redrawn shapes, not copies of the HDPOS images.

## Closed upstream (merged 12 Dec 2026)
- Pay Now "Available Credit Limit" was clipped; the user widened its label column to 130 (AGENT_LOG E-003). Kept.
- Pay Now with zero quantity, Express Pay with zero amount and Estimate on an empty bill now open the original's
  message boxes (AGENT_LOG E-004).

### From the coverage check (15 Dec 2026, unverified)
- Pay Now: Denomination Calculator and Pick Message say "not built yet"; Sales Executive `...` is disabled; Sales Return, Exchange and Finance tabs say "not built yet".
- Gift Card tab is drawn, but the Gift Cards module is a placeholder; F12 Offer Details is always empty because billing never applies offers.
Full table: `hdpos-coverage.md`.
