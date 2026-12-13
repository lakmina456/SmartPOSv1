# SmartPOSv1 Sales Invoice Manager screens: gap list

Compared on 12 Dec 2026 against every image in `HDPOS_Investigation/screenshots/02_Sales_Invoice_Manager`:

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0007 | Sales Invoice Manager (maximized) | `Views/SalesInvoiceManagerWindow.xaml(.cs)` |
| 0008 | Sales Invoice Details | `Views/InvoiceDetailsWindow.xaml(.cs)` |
| 0009 | Show Tax Definition | `Views/TaxDefinitionWindow.xaml(.cs)` (new) |
| 0010 | View Ledger (customer ledger) | `Views/ViewLedgerWindow.xaml(.cs)` (new) |

Not built or run. The .NET SDK can't be used in the container, so every item below is **untested** until it is
built on Windows. XAML was checked as well-formed XML, and event handler names were checked against the code.
Measurements: 0007/0008 are 1456 px wide (1 px ≈ 1.32 WPF units), 0009/0010 are 1019 px wide (1 px ≈ 1.88).

## 0007 Sales Invoice Manager

### Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Window | 880×560 fixed dialog | Maximized, resizable window titled "Sales Invoice Manager", opened by the Sales Invoice tile on the billing screen |
| Tool bar | 17 small 26px tiles (`dlg_*`), a "more" menu tile, wrong order | 21 tiles of 40px on a 44px pitch in groups 4 / 3 / 7 / 4 / 3, in the reference order, with tooltips in the reference wording; navy "?" help tile top right |
| Tile art | Glyph tiles | New `sim_*.png` drawings (`make_icons.py sim`): magnifier, grey X, delivery trucks, three printers, clone, minus, pencil, "?!" missing numbers, two GRN sheets, coin pile, delete-matching, cart, change customer, KOT, held, PDF |
| Disabled tiles | Faded colour | Light grey drawing with a white picture (`_off` files), as in the reference |
| Which tiles are grey | All live | With the In Progress row selected: Cancel, both Delivered, Clone, Delete, Edit and Change Customer are grey, as in the reference |
| Filter rows | Rough spacing | From Date / To Date / Apply Date and the "Show Invoices Only" ticks at the reference x positions (8, 82, 218, 277, 402 / 115, 181, 245, 318, 409), 11pt |
| Search row | "Search", "1", "→" disabled | Right-aligned box 121 + Search 63 + "!" 19 + "->" 21, all working |
| Grid | Header 62 / font 16, rows 34 / font 16 | Header 58 (grey Verdana 14.67, wraps), rows 61 with 22pt bold Verdana that wraps onto two lines and is cut off like the reference ("10/12/20 / 11:08", "01 - Manager's / Drawer") |
| Columns | 11 columns, wrong names and widths | Hold Invoice Note 172, Inv Number 178, Invoice Date 140, Grand Total 133, Tax Grand Total 161, Total Item Qty 119, Payment Status 157, Invoice Status 154, Invoice Pending Amount 223, Cash Register 290, Customer Name 120, Mobile Number 190 |
| Sort | None | Newest first with the sort arrow on Invoice Date; click any heading to sort |
| In Progress row | Not shown | The bill on the billing screen is the first row: no number, payment status blank, "In Progress", pending 0.00 |
| Footer | "Total Records" left | "Total Records : N" centred |
| Data | 3 invoices from today | 11 invoices over seven months: cleared, part paid, credit, canceled, not delivered, five customers with mobiles |

### Behaviour built (cashier view)
- **Enter, F8 or double-click a row:** opens Sales Invoice Details. A double-click on a heading does nothing.
- **Delete key or Delete tile:** asks first (No is the default), then deletes. The number then shows under Missing Sales Invoice Numbers. An invoice with sales returns is refused.
- **Cancel Invoice:** asks first, marks it Canceled (payment and invoice status), and takes this session's cash or card slip back out of the register. Refused when the invoice has returns.
- **Mark As Delivered / Not Delivered:** only the tile that changes something is live.
- **Clone Invoice:** copies the items, customer and sales executive into a new bill on the billing screen and closes the manager. If a bill is in progress, the usual "Hold / Cancel / Do Nothing" warning comes first.
- **Mark In Progress Invoice As Held:** holds the bill in progress; it then shows as a "Held" row.
- **Missing Sales Invoice Numbers:** lists the gaps in the current location's series.
- **Receive Payment For Selected Customer:** shows what the selected row's customer owes across all their invoices and receives it in cash after a Yes.
- **Delete Sales Invoice With Matching Condition:** deletes the saved invoices the current filters show, after a Yes with the count. It refuses to run with no filter, so one click can't empty the list.
- **Filters:** ticks in one group widen (Cleared or Pending), the two groups narrow each other (Pending and Not Delivered). Status ticks hide the In Progress and Held rows. Date filter only with Apply Date.
- **Search:** Enter or Search filters by invoice number, customer, mobile, register, status, payment mode, executive or amount, then moves focus to the first match. "!" clears search and filters. "->" or F3 moves to the next row. Ctrl+F jumps to the Search box. Esc closes.
- **"?" tile:** lists these keys.
- **Picker mode** (Composite Sales Return): normal-size window "Select Sales Invoice" with OK (F8) / Cancel, saved invoices only. Picking a canceled invoice is refused on the return screen.

### Still differs, and why
- **Edit, Export for GRN, Clear Old Shopping Cart, Change Customer, KOTs:** show "… is not built yet." There is no KOT or web-cart module yet. (13 Dec: Print Original Invoice and Download Pdf now print with the default invoice report; see `reports-gap-list.md`.)
- **Web Order** always gives an empty list: there are no web orders in this build.
- **Hold Invoice Note** is blank: holding a bill doesn't ask for a note yet.
- **Assumed columns past Mobile Number:** the reference is cut off after Mobile Number. Payment Mode, Sales Executive and Business Location were added as likely extras. Remove them if the real screen differs.
- **Assumed enabling rules for saved rows:** the reference only shows the In Progress row selected. For a saved row all tiles are live except the Delivered tile that would change nothing; for a canceled row Cancel, Delivered, Edit and Change Customer are grey.
- **Held rows** show "Held" as Invoice Status (no reference image of one).
- **Search semantics** ("!" = show all, "->" = next row) are a best guess from the button captions.
- **Sort arrow** sits where the Windows theme draws it (top centre of the heading); the reference draws it at the right.
- **Invoice Date** uses a 12-hour clock without AM/PM, like the reference ("03:14").

## 0008 Sales Invoice Details

### Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Window | 760×440 dialog with a few fields | Maximized "Sales Invoice Details" |
| Tool bar | None | 20 tiles in groups 3 / 12 / 2 / 2 / 1 with reference tooltips; Add Selected Item Label, Show Measuring Denomination, View Batch Quantity and View Package Definition are grey, Mark as Delivered is grey on a delivered invoice |
| Header | Number, date, customer, register, total | Three columns at the reference positions: Business Location (grey box + "..."), Payment Status (green Cleared, red Pending/Canceled), Invoice Number (blue), Estimate Number, ABD Number, Customer Name (link), Finance Agency (link) · Invoice Date in blue with "(N Days)", Goods Delivered (disabled tick), Reference Number, Loyalty Points Given · Cash Register (grey box + "..."), Payment Type, Email Invoice and Sms Invoice boxes with Send, Payment Cleared Date |
| Lines grid | Small grid | 14 columns at the reference widths (S No. … Total Tax Amount), rows 33 with 22pt bold, "***" in Tax Percent for a two-part tax |
| Lower left | None | Sales executive, commission, spot discount, creator and note fields; additional tax, freight, packing, delivery date/slot, CC/FC commission fields, at the reference positions |
| Payments | None | Payments grid (Date, Amount, Payment Mode, Bank Name, Cheque Number, Gift Card Number, Narration, Card Holder name, Approval Number) and the "Pending" box with Pending Amount and Returned Amount in Sales Return |
| Totals | One line | Offers box, Tax Included `#CB853D`, Discount Amount `#4482B3`, RoundOff Amount `#7F8000`, Total gold box 185×29, Quantity Total (link) and Number of Items grey boxes |
| Footer | OK | Print Delivery Challan (F7), Print as Original Invoice (F8), Cancel |

### Behaviour built
- **Receive Payment:** receives the pending amount in cash after a Yes; the payments grid, Pending box and status update at once. With nothing pending it says so.
- **Customer Ledger:** opens View Ledger for the invoice's customer (warns when there is no registered customer).
- **Sales Return Details:** lists what was returned from this invoice.
- **Mark as Delivered / Not Delivered:** toggles Goods Delivered.
- **Invoice Delivery Details:** says whether the goods are delivered.
- **Show Tax Detail, Enter or double-click a line:** opens Show Tax Definition for that line.
- **Customer Name link:** shows the customer's code, mobile, email and ledger account. **Quantity Total link:** quantity per item.
- **Esc / Cancel** closes. The manager list refreshes afterwards, so a payment or delivery change shows there.

### Still differs, and why
- **Print Delivery Challan (F7), Send (email/SMS), Export for GRN, Return Selected Item, View Composite Sales Return, Show Item Manager, Change Customer, KOTs, time token, customer item:** "not built yet". (13 Dec: Print as Original Invoice (F8) now opens Set Parameter Values for the invoice.)
- **Estimate Number, ABD Number, Finance Agency, Loyalty Points, commissions, freight/packing, delivery slot:** shown empty or 0.00, because the app doesn't record them.
- **Item Sales Executive** shows the invoice's sales executive (no per-item executive yet).
- **Offers box** always says there are no offers (no offer engine yet).
- **Tax names:** our sample items use GST split into CGST and SGST, so every taxed line shows "***"; the reference also has single-rate VAT lines.

## 0009 Show Tax Definition

### Built (new window)
- 780×429 dialog: Item Name and Barcode, a separator, Total Price Before Tax / Total Tax / Total Price After Tax, the "View Tax Definition" button (173×30), a grid with Base Amount 99, Tax Name 300, Tax Base 199, Tax Percent 82, Tax Amount, and a green Close button.
- One grid row per tax component (CGST and SGST, or Exempt). Only the clicked cell is highlighted, like the reference. Tax Base and Tax Percent show without trailing zeros ("34.7", "5.5"), as in the reference.
- View Tax Definition explains the tax, for example "GST 18% is made of CGST 9% and SGST 9%".

### Still differs
- The reference item has one VAT line; ours has two GST parts, so the grid has two rows.
- "View Tax Definition" opens a short message, not a tax setup screen (no tax setup module yet).

## 0010 View Ledger

### Built (new window)
- About 904×568, resizable. Verdana bold labels ending at x181: Select Company, Select Business Location, Select Financial Account (bold "Name[C-C00001] A/c"), From / To date pickers, View Details, Apply Time Range, Opening / Closing Balance (green), Credit / Debit / Net Total with "Cr." and "Db.".
- Grid: Transaction Date 141, Credit Amount 126, Debit Amount 121, Narration Text 130, Document Type 155, GSTNumber. "Total Records : N" centred, Print (F5) and Close.
- Dates start on the invoice date, as in the reference. Opening balance = debits less credits before From; closing = opening + debits − credits. Each invoice is a debit, each payment a credit, a cancel credits the invoice back and debits any refund.

### Still differs
- **Select Company / Business Location and their "..." buttons, Print (F5), Apply Time Range:** not built.
- **No running-balance column**, because the reference grid has none.

## Assumptions recorded
1. The first manager row is the billing screen's current bill, as in the reference ("In Progress", payment status blank).
2. Sample customers, mobiles and emails are made up (`example.com`), not taken from the reference.
3. Older sample invoices were paid on their own day, so they don't add to today's cash drawer; today's three bills still do (cash-up numbers unchanged).
4. The invoice number is now a counter, so a deleted invoice leaves a gap that Missing Sales Invoice Numbers finds.
5. Card payments get a made-up approval number and the customer's name as card holder.
6. Cloning copies items, customer and sales executive but not an invoice-level spot discount.
7. Today's sample invoices are now numbered SP-I00009 to SP-I00011 (eight older ones come first), so the first new bill is SP-I00012.
