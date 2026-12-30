# Questions to check on the original program

The guides cannot answer these. Each needs someone at a PC with HDPOS Smart V2 (this work had no access to it). Order is by
how much SmartPOS work depends on the answer. Record the answer, the date and a screenshot path next to each question.

## Must answer before building

**Q1 Second start.** With HDPOS running, start it again from the desktop icon.
- Does a second window open, does a message show (exact text and buttons), or does the first window come forward?
- Same with a different Windows user on the same PC, and with the first copy minimised to the tray.
- Is it per PC, per Windows user, or per database / cash register?
- Why: GAPS G1. No guide mentions it (searched all 693 cards).

**Q2 Express Pay printer.** On a till where the Windows default printer is "Microsoft Print to PDF" and a receipt printer is installed:
1. Settings > Invoice > Page1: note "Print Invoice In Express Pay", "Ask For Print Format And Printer On Every Print", "Number of invoices to print".
2. Business Location > Edit > Document Settings > Printer Setting: which profile, and does any screen in it name a physical printer for Sales Invoice?
3. Make an Express Pay (F5) sale. Which printer receives the job? Does any dialog appear?
4. Change the Windows default printer and repeat. Does the target follow the Windows default?
5. Turn on "Ask For Print Format And Printer On Every Print" and repeat: screenshot the "Format And Printer Setting" window and the printer list it offers.
- Why: GAPS G2-G4. Guides show report formats per document type (D114, D690) and tell users to set a PDF printer as Windows default when no printer exists (D033 p16, D677 p17), which suggests the main invoice uses the Windows default; this must be confirmed.

**Q3 Where settings live.** For a setting from each page (Invoice, General, Printer, Pole Display, Weighing Scale), change it on PC1 of a client-server install: does PC2 see the change? Which ones need a restart (message text)?
- Why: GAPS G10; SETTINGS.md "not stated".

**Q4 Second and additional receipt printers.** With "Print second receipt on different printer" on and one additional receipt printer active: order of printing, what "Ask" looks like, copies, and whether Express Pay and reprint from the invoice manager also print them.
- Why: GAPS G5, G6 (D117, D377, D680).

**Q5 Reprint route.** From Sales Invoice Manager, Print Original Invoice: does it open a print dialog or print straight to the same printer as the sale?
- Why: GAPS G7a.

**Q6 Code Format.** For Sales Invoice and Estimate in two business locations: exact number shapes, whether numbers are per location or shared, and what a register prefix adds in disconnected mode.
- Why: GAPS G8 (SETTINGS §6, D570).

## Guide conflicts (settle one way, then write tests)

| Q | Conflict | Check |
|---|---|---|
| Q7 | C1 round off (D007) | Sale of 101.40 with round off on: total shown and printed |
| Q8 | C2 loyalty arithmetic (D021, D103, D334, D335) | Points for 1000 with factor 0.01 and bonus 10; behaviour at exactly the band limit |
| Q9 | C3 GRN edit (D394, D399) | Which fields can be edited on a pending GRN with and without a payment |
| Q10 | C4 tax index char (D328) | Tax amounts for one item under each base letter |
| Q11 | C5 reorder formula (D356, D606) | Reorder quantity with stock 3, max 10 |
| Q12 | C6 FA return sides (D367) | Ledger entries after a sales return and a purchase return |
| Q13 | C7 fiscal year in Code Format (D089, D564) | Default invoice number template on a new database |
| Q14 | C8 supplier balance sides (D116) | Cr/Dr shown for a supplier we owe |
| Q15 | C9 FIFO (D197, D211) | Cost used when selling from two receipts |
| Q16 | C10 auto vs manual batch (D228, D229, D548, D549, D700) | Which batch is picked with two expiries and two prices |
| Q17 | C11 cash payment vs JV (D273, D497) | Document type created for an expense paid in cash |
| Q18 | C12 penalty setting place (D342) | Where the fractional penalty option lives |
| Q19 | C13 commission base (D442) | Commission on an invoice with additional charges |
| Q20 | C14 Save Advance Amount (D580) | Whether a return with "Save Advance Amount" pays any cash |

## Screens to capture (pictures not viewed)
For guides after D315 page 2 the cards come from the text layer only (D565 excepted). Screens that matter most for the
architecture and should be captured from the original: Manage Printer Setting, Edit Report Format, Additional Receipts
Printer Manager, Format And Printer Setting dialog, Code Format window, File Setting window.

## Added by the planning passes (2026-12-27). Each needs a save in the original: ask the owner first

**Q21 End Cash Register.** End a register with a counted amount that differs from the drawer (guide D408).
- Which documents and account entries result, what happens to the difference, and is a session report printed?

**Q22 Open Cash Register.** Take cash out to an expense account (guide D628).
- The window shows a CP number but the guide says a Cash Transfer is created: which documents and entries are made?

**Q23 Two offers on one item.** Make two offers apply to the same line: which wins, and does preference weightage add them?

## Answers recorded from the live original

Evidence folder: `F:\HDPOS_Files\HDPOS_Investigation\live_parity\STEP0\`. Window-targeted posted messages only (`tools/hdpos-audit`).

**Q1 Second start: ANSWERED in part (2026-12-27, same Windows user, window open at billing).**
- Starting the exe again does not open a second window and does not bring the first forward. A new process shows a small
  box with no title text: **"HDPOSsmartV2.SA is already running"** and one **OK** button, then it ends
  (`Q1_02_second_start_window.png`). The first copy stayed at billing, untouched. Note: no full stop in the text.
- Not tested: a different Windows user, the first copy minimised to the tray, and whether the lock is per PC, per user or per
  database. SmartPOS wording "SmartPOS is already running." (owner's choice) keeps the full stop; the original has none.

**Screens captured (read-only, nothing saved):**
- Business Locations > View: `bl_view.png`; Edit: `bl_edit.png`. Document Settings has Invoice Printer Settings,
  Printer / SMS / Email / Email Template Setting pickers ("..."), Additional Receipt Settings, Move Stock Setting, File Setting.
- Additional Receipts Printer Manager (button "Additional Receipt Printers"): `bl_addl_receipt_printers.png`. Filters Active /
  Inactive / Show All; columns Name, Is Active, Print Format, Printer Name, Print Count, Is Printed With Invoice, Is Printed
  With Estimate; one tile "View Printer"; empty in the live data.
- Manage Printer Setting (Printer Setting "..." in Edit Business Location): `bl_printer_setting_picker.png`. Left list: 3
  settings (two system, Is System = Yes, one for the shop). Right list: Document Type / Report Format per setting, 15 rows
  per page, "Next Page" link. Tiles left: add, edit, delete, clone, show all locations; right: Edit Report Format, Copy Selected
  To, Copy All To, Clear Report Format, Reset Selected To Factory, Reset All To Factory.
- Edit Report Format with a system setting selected: box "You cannot modify report format in System Printer Setting. Do you
  want to create new setting for current business location ?" Yes / No (I pressed No). With the shop's own setting: small
  window "Edit Report Format", Document Type (read-only), Report Format with "..." (Report Navigator), Update / Cancel
  (`bl_edit_report_format_267014.png`).
- Code Format and the Settings > Printer page were already captured in `screenshots/19_Settings_Deep` (10_Code_Format, 02_Printer).
- Not found in this pass: a window titled "Format And Printer Setting" (it probably opens from Settings > Invoice or a print
  action) and the File Setting window (it is the File Setting group inside Edit Business Location, no separate window seen).

**Q2 Express Pay printer: ANSWERED in part (2026-12-28, owner approved the live sales).**
- PC has one printer only: "Microsoft Print to PDF", Windows default. So step 4 (change the default) was NOT possible.
- Invoice Settings Page1 live values: Print Invoice In Express Pay ON, Ask For Print Format And Printer On Every Print OFF,
  Number of invoices to print 1, Round off 0.01, Show Express Pay Returnable Amount PopUp ON (`Q2_01_invoice_settings_p1.png`).
- Express Pay (F5) on Amul Butter 40.00: the "Returnable Amount" box opens first (Number, Total Before roundoff, Roundoff
  Amount, Final Total, Received Amount, Returnable Balance; OK (F8) / Cancel). OK with Received empty gives Error
  "Received amount cannot be less than final invoice total." After 40 and OK, a "Printing" box ("Page 1 of Sales Invoice",
  Cancel) and the job goes straight to the Windows default printer. No HDPOS printer or format dialog. Invoice Hyp-I00013,
  receipt `Q2_ExpressPay_Hyp-I00013.pdf` (narrow receipt layout).
- Step 5, Ask ON: Express Pay still prints straight to the default printer with no dialog (Hyp-I00014). Reprint from Sales
  Invoice Manager also prints straight, before and after a restart of the program. Only **Pay Now > Save & Print Invoice (F5)**
  shows the window **"Format And Printer Setting"** (`Q2_15_paynow_print_1.png`): group "Printing Format", three rows of
  radio + "Select Format :" box (Sales Invoice_Laser) with "..." + "Select Printer :" list (installed printers), a fourth
  radio "Do not print", Apply (F8) / Cancel. With "Do not print" + Apply the invoice was saved (Hyp-I00015) and nothing printed.
  Note: the Ask window offers Sales Invoice_Laser while Express Pay printed the narrow receipt layout.
- Settings restored afterwards: Ask OFF, round off 0.01 (`restore_settings.png`).

**Q5 Reprint route: ANSWERED.** Sales Invoice Manager, first printer tile (Print Original Invoice) on Hyp-I00014 prints straight
to the Windows default printer with the "Printing" box, no dialog, even with Ask ON (`Q5_reprint_original_Hyp-I00014.pdf`,
same size as the sale print). Cancel in the Windows save box gives no HDPOS message.

**Q7 Round off: ANSWERED (2026-12-28).** Round off set to 1. Corn Flakes (T00071) price changed for the line to 101.40 (a
"Change Price Warning": "Sales Price is less than the Purchase Price.   Do you want to continue?" Yes / No; answered Yes,
not permanent). Main screen Total stays 101.40. Express Pay Returnable Amount: Total Before roundoff 101.40, Roundoff Amount
-0.40, Final Total 101.00 (`Q7_06_returnable.png`). Receipt prints Grand Total 101.00, line 101.40, no round-off line
(`Q7_ExpressPay_roundoff_Hyp-I00014.pdf`). So .40 rounds DOWN to the step: follow the picture (CONFLICTS C1).

**Q11 Reorder: ANSWERED (2026-12-28, real mouse with the owner's consent).** Set-Up tiles in the original do not react to
posted clicks after a while; a real mouse click opens them (`tools`: click only after checking that the window under the
pointer belongs to the HDPOS process). Reorder Management: Warehouses list on the left and an Items grid (Name, Barcode, Minimum Quantity,
Maximum Quantity, Re Order Quantity, Minimum Quantity Required For Web Shop...), filters "Show items with / without
Reorder Quantity", tiles Assign (+), Remove, Import / Export Assign Reorder Quantity (`Q11_01_reorder_manager.png`).
Assign ReOrder Quantity window (`Q11_04_assign_reorder.png`, `Q11_05_maintain_max_on.png`): "Reorder when stock is less than",
"Maintain Maximum Stock" (on: "Maximum stock to keep" is editable and "Item reorder stock" is greyed; off: the other way round),
"Item reorder stock", "Minimum stock required for eShop"; buttons < Previous, Next >, Update & Continue (F7), OK (F8), Cancel.
Closed with Cancel. Stored in `tbl_DYN_LowWaterMarks` (LowQuantity 10, ReOrderLevel 50, MaximumQuantity 30, PortalLowWaterMark 20
for T00071) per item and warehouse. Manage Stock > "Show only items to be reordered" changes the grid to Name, Barcode, Current
Quantity, Minimum Quantity... and adds "Include quantity from pending PO's"; live result 0 items, because no item is below
its minimum (`Q11_03_items_to_reorder.png`). The case "stock 3, max 10" was not run (it would need 46 sales of one item), so
the shown reorder quantity is **inferred**: maximum − current stock (with pending POs when ticked) when Maintain Maximum Stock
is on, else the fixed "Item reorder stock" (D356). This settles C5.

**Answers from the original's database (2026-12-28, SELECT only; database `HDPOSsmartV3` on `localhost\SQLEXPRESS`).**

- **Q3 Where settings live: ANSWERED from storage.** See `SETTINGS.md` §9: about 190 settings are database-wide (a second PC
  on the same database sees them), 37 are per computer (key prefixed with the computer id, e.g. "Ask For Print Format..." and
  the cash drawer and display settings), 26 are per login (grid layouts). This PC has no second computer, so the client-server
  case itself was not run. Restart: Apply on Invoice Settings showed no message and the changes worked at once.
- **Q6 Code Format: ANSWERED in part.** Code Format window (`19_Settings_Deep/10_Code_Format`): Select Type (Advance Booking,
  Appointment, Bank Branch, Bank Payment, ... Invoice, Invoice Reference Number, KOT, ...), Current Code Format, Select Business
  Location, Business Location Prefix, Select Prefix Template (dd, ddd, MM, MMM, yyyy, CASHREGISTER, FISCAL YEAR), Document Prefix,
  Minimum Code Length, Code Start Number, Sample Code, Apply / Close, and Change (fiscal year). It is set **per document type and
  per business location**. Saved documents store Prefix and AbsNumber apart (Hyp-I + 13); the counter follows the prefix.
  Invoices also store ComputerId and IsCreatedInDisconnectedMode. Not checked: two locations (only one exists), disconnected mode.
- **Q8 Loyalty: ANSWERED in part.** Live setting: Minimum Amount For Loyalty 100, Conversion Factor 1, Referral 0. Hyp-I00003 11775.00
  earned 11775 points, Hyp-I00005 3057.00 earned 3057; a return takes the same points back (Hyp-SR00001 839 gave -839);
  a redeem is a REDEEM row ("Loyalty Transaction added while redeeming 1000 Loyalty Points"). Points = factor × grand total.
  Not tested: the flat bonus and the exact band limit.
- **Q9 GRN edit: ANSWERED for a paid GRN.** Edit GRN on Hyp-R00004 (Cleared): only Supplier Invoice Number and Supplier Invoice
  Date are enabled (`Q9_02_edit_grn_1.png`). Closing gives the Confirm box "Do you want to close this GRN document ?" (answered
  Yes, nothing saved). All four GRNs in the data are Cleared, so the pending case is untested; "Complete Edit GRN" is its own tile.
- **Q10 Tax base: ANSWERED.** Structure elements: A = Basic Price After Discount, B = CGST on A, C = SGST on A, Y = Basic Price
  Before Discount, Z = MRP. 40.00 at GST 18% gives CGST 3.05 and SGST 3.05 on basic 33.898.
- **Q12 Return entries: ANSWERED.** Hyp-SR00001: Sales A/c Dr 798.60, VAT 5.5 - Sales A/c Dr 40.40, Petty Cash Cr 839.00.
  Hyp-PR00001: Purchase A/c Cr 21753.45, VAT - Purchase A/c Cr 1196.44, supplier A/c Dr 22949.89.
- **Q13 Default number: ANSWERED.** No prefix template and no fiscal year by default: Hyp-I00013 = location prefix "Hyp" +
  document prefix "-I" + 5 digits. Financial year start is stored apart (FinancialYearMonth 04, FinancialYearDay 01).
- **Q14 Supplier sides: ANSWERED for the ledger.** A GRN credits the supplier A/c, payments and purchase returns debit it.
  How the Supplier Manager shows the sign was not looked at (every supplier in the data is paid).
- **Q15 Cost on sale: ANSWERED.** The invoice line keeps UnitPurchasePrice = the item's purchase price with tax at the moment
  of sale (Hawkins Kadai 900 in 2016, 1006.63 in 2017 after the tax change), not a FIFO layer.
- **Q16 Batch pick: ANSWERED for manual batch.** All batch items in the data are manual batch; F-key / Enter opens "Select
  Item With Batch" (Batch Number, Expiry Date, Sales Price, MRP, Stock; Show Batches With Zero Stock, Do Not Show Expired
  Batches, Show Purchase Price) and the cashier picks. Auto batch untested (no such item).
- **Q17 Expense paid in cash: ANSWERED (2026-12-28, owner approved the save).** New account "QA Test Expense" (Profit and
  Loss, Indirect Expenses, "Allow Transaction from Billing Screen" ticked; `Q17_03_account_filled.png`). Financial Transactions >
  Add New Financial Account Transaction: the number shows **Hyp-JV00001** while the accounts are empty. Picking Petty Cash as the
  credit account adds "Select Cash Register" and "Cash Register Balance". With an expense as the debit account, the number turns
  into **Hyp-CP00001** (`Q17_11_ready.png`). So the document type follows the accounts: cash or bank on one side gives Cash
  Payment, otherwise JV. Saved with no message. Entries: document type "Cash Payment", Petty Cash A/c Cr 1.00, QA Test Expense
  Dr 1.00, plus a cash register row "Cash Payment" debit 1.00 on 01 - Manager's Drawer. Settles C11.
- **Q18 Penalty option: ANSWERED.** General Settings, Penalty group: "Consider Penalty in Credit Limit", "Consider Fractional
  Days In Penalty Calculation". No penalty definition exists in the data.
- **Q19 Commission base: ANSWERED (setting).** Invoice Settings "Calculate Sales Executive Commission on Grand Total with Additional
  Charges" (ON in live data); "Apply Commission to Sales Invoice" and "Apply Commission only for Items without Item Level Executive"
  sit beside it. No commission row exists in the data, so the amount itself was not checked.
- **Q20 Save Advance Amount: ANSWERED by data shape (inferred).** A sales return stores how it was refunded as separate flags
  (IsReturnMadeByCash, IsAdvanceAmount, IsIssueStoreCredit, IsIssueGiftCard, IsIssueCheque, IsBankTransfer); advance is one of
  them, so it pays no cash. Both returns in the data were cash.
- **Q21 End Cash Register: ANSWERED in part.** Starting a register makes an approved Cash Transfer document with
  StartEndCashRegister = "Started CashRegister" (Hyp-TD00002, 26 Dec 2026, made by `CompleteCashTransferDocumentAndStartCashRegister`).
  The same column holds the end mark, so ending makes a transfer document too (matches D408). The difference handling and the
  session report were not run.

**Live data changed by these checks:** invoices Hyp-I00013 (40.00), Hyp-I00014 (101.00), Hyp-I00015 (40.00, Pay Now, not
printed); stock Amul Pasturised Butter 100g -2, 24 Letter Mantra Organic Corn Flakes -1. Invoice settings restored.

- **Q22 Open Cash Register: ANSWERED (2026-12-28).** The button is not on the default tool strip. I added it through Manage Tool
  Strip Button ("Open Cash Register" in Available Buttons), then took it off again and pressed Apply. Window "Open Cash Register":
  Transaction Number **Hyp-CP00002**, Date, Paying To (...), Cash Amount, Note + Pick Message, Save / Cancel (`Q22_08_ready.png`).
  The Paying To picker lists **only** accounts with "Allow Transaction from Billing Screen" (only QA Test Expense here).
  Save closes with no message and prints nothing. It makes the **same Cash Payment document** as Q17: Petty Cash Cr 1.00,
  expense Dr 1.00, and a register row "Cash Payment" debit 1.00. **No Cash Transfer document is made**, so the note in D628 is wrong
  and the CP number in its picture is right.
- **Q23 Two offers on one item: ANSWERED (2026-12-28).** The Add New Offer form shows "Discount On Item": Offer Type, Offer Name,
  Active, Applicable Only for coupons, Preference Weightage, start / end date, Is Repeated (days and times), business locations,
  customer groups / collections, item grid (Barcode, Item, Search Code), and Set Discount Level: Repeat Discount on Quantity,
  Apply Discount on Basic Price / After Tax, grid Item Quantity / Discount Amount / Is Percent. Save without picking Basic or After
  Tax gives Information "Please select 'Apply Discount on Basic Price' or 'Apply Discount After Tax'.". Offer A (5.00 off one
  Amul Butter, weightage 1) saved. A second Discount On Item offer for the same item and quantity is **refused at save**: Error
  "Barcode "T00080" item "Amul Pasturised Butter 100g" quantity "1" already exist in offer "QA Offer A 5 off Amul"" (with "Send
  Error to Support Team..." and Close; `Q23_12_error_offerB.png`). So two item offers on one line cannot both exist, and
  weightage never has to add them up. Offer A applies the moment the item is scanned: unit price 35.00, Discount Amount 5.00,
  Show Offer Details: "This item has received amount 5 discount under "QA Offer A 5 off Amul"." and "Following offers are applied:
  Received "5.00" off on "Amul Pasturised Butter 10..."" (`Q23_14_offer_details.png`). The bill was cancelled (Confirm "Are you
  sure, you want to cancel the current invoice ?" Yes), and Offer A was set inactive. Not tested: an item offer together with a
  category or invoice offer on the same line.

**Test data left in the live original by these checks:** account "QA Test Expense" (balance Dr 2.00), Cash Payments Hyp-CP00001
and Hyp-CP00002 (1.00 each from 01 - Manager's Drawer), offer "QA Offer A 5 off Amul" (inactive, ends 28/12/2026). The tool
strip is as it was before.

**Still open (each needs a new save in the live database or hardware this PC lacks):** Q1 (other Windows user), Q2 step 4 and Q4
(a second printer; the owner chose to skip Q4), Q8 bonus and band limit, Q9 pending GRN, Q16 auto batch, Q21 difference and report,
Q23 item offer plus category or invoice offer.

## S2 payment checks on the live original (2026-12-29, owner approved the saves)

**Q24 Card and food coupon commission; finance agency. ANSWERED.** Pictures in `HDPOS_Investigation/live_parity/S2/`.
Setting "Collect Credit Card and Food Coupon Commission Expense From Customer" (`CollectCommisionFromCustomer`).

- **Off (card, Hyp-I00016, 149.00 at 2%):** the card amount stays 149.00; "Total Commision Expense" shows 2.98 (03).
  Books: Dr Credit Card A/c 149.00, Cr Sales + tax; Dr CcCommissionExpense 2.98, Cr Credit Card A/c 2.98. Card slip 149.00.
- **On (food coupon, Hyp-I00017, 5%):** the tab gains "Final Total" = amount less commission, and only that counts as paid:
  149.00 counts 141.55 and leaves 7.45 pending (15). Entering 156.84 gives commission 7.84 and Final Total 149.00 (16).
  Payment row: amount 149.00, commission 7.84. Cash register row: 156.84. Books: Dr Food Coupon A/c 149.00, Cr Sales + tax;
  Dr FcCommisionExpense 7.84, Cr Food Coupon A/c 7.84; Dr Food Coupon A/c 7.84, Cr FcCommisionCollection 7.84.
  Card with the setting on was not saved; that it works the same way is inferred (card D479).
- **Finance agency (Hyp-I00018, cash 49 + agency 100):** Pay Now > Approved Pending > Use Finance Agency, Agency Name "...",
  Finance Agency Pending Amount. Customer Pending Amount is greyed unless "Allow Customer Pending Also" is ticked. A customer
  is required ("Please select a 'Customer'."). Choosing the customer inside Pay Now was refused with "You cannot select
  different group customer."; choosing it on the billing screen before the item worked. Books: Dr Petty Cash 49.00, Dr
  "<agency> A/c" 100.00, Cr Sales + tax; nothing on the customer. Invoice: PendingAmount 100, FinanceAgencyPendingAmount 100,
  ReceivedAmount 149. Payment rows: Cash 49, Credit 100.
- Adding an agency creates "<name> A/c" and "<name> Processing Fee Expense A/c".

Left in the original's data: the three invoices, their stock and the agency "QA Test Agency". The setting was put back to off.

## Capture of stored data (2026-12-29, SELECT only and screenshots, no saves)

Folder: `F:\HDPOS_Files\HDPOS_Investigation\live_parity\CAPTURE_1229\` (its README lists the files). The database is the
trial's sample shop, so these are records made by it, not by a new run.

- **Q12 return sides: ANSWERED.** Sales return: Dr Sales A/c, Dr each sales tax account; Cr Petty Cash (refund), Cr Discount A/c.
  Purchase return: Dr supplier; Cr Purchase A/c, Cr each purchase tax account; no cash moves. SmartPOS `EntriesOf` does both the same way.
- **Q13 / Q6 numbers: ANSWERED in part.** Every document number is prefix + 5 digits without a year (Hyp-I00001, -SR, -PR, -R, -RP,
  -SP, -CP, -JV ...). One location only, so numbering across two locations is not seen.
- **Q10 tax index: ANSWERED in part.** Stored elements: Z = MRP, Y = Basic Price Before Discount, A = Basic Price After Discount, then B, C
  as tax elements on A. The arithmetic with Z or Y as base is not seen.
- **Offers (S6):** the fields of all seven offer types are in `object_fields.txt` and each Add form is captured. Which of two offers wins (Q23) is still open.
- **Reports (S14):** the columns, grouping and parameters of all 875 report definitions are in `report_definitions.txt`.
- **Close Database (S18): NOT answered.** `tbl_OM_Objects.YearEndAction` is empty for every object.
- Q15 was already answered above, as was Q23 for two item offers.

## Saves made 2026-12-29 (owner approved). Pictures in `live_parity\CAPTURE_1229\saves\`

- **Q23 item offer + invoice offer: ANSWERED.** They add up. Amul Slim milk 65.00 with a 5.00 item offer and a 10.00 offer on bills
  of 30 or more: line shows 60.00, Total 50.00, Discount Amount 15.00; the panel lists both (`12_both_offers.png`). The bill was cancelled.
- **Offer preference weightage must be unique:** saving a second offer with a used number is refused: "This Preference Weightage
  is already exist." (`07_after_save.png`).
- **Q11 reorder quantity: ANSWERED (observed).** Stock 40, minimum 45, maximum 60: the item is listed under "Show only items to be
  reordered" for that warehouse (not under All Warehouses, total 49), and Generate PO for Selected Item proposes **20** = maximum -
  stock (`29_po.png`). The PO was not saved. The Assign ReOrder Quantity form saves a maximum **or** a fixed reorder quantity, never both.
- **Q9 pending GRN, no payment: ANSWERED (2026-12-30).** Hyp-R00005 (5.00, not paid): the plain **Edit GRN** tile opens only Supplier
  Invoice Number and Supplier Invoice Date, the same as a paid GRN (`35_edit_unpaid.png`). **Complete Edit GRN** opens everything:
  lines, supplier, location, warehouse, dates, discounts (`36_complete_edit_unpaid.png`). SmartPOS today: its Edit changes the whole
  GRN; it has no invoice-details-only edit. Still open: after a part payment.
- **Left in the original (2026-12-30):** unpaid GRN Hyp-R00005 (1 x T00072, Grocery Bazaar, 5.00); no payment saved.
- **Q9 pending GRN and Q16 auto batch (state on 2026-12-29):** New GRN did not accept an item from posted input. No item has auto batch (0 of 77).
- **Left in the original:** offers "QA Offer C bill 10 off 30" and "QA Offer D milk 5 off" (inactive). T00072 reorder values are now
  minimum 10, reorder 50, maximum 0 (before: 10 / 50 / 30).

