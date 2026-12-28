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

**Q11 Reorder: NOT ANSWERED.** Set-Up tiles stopped opening from posted clicks (Reorder Management on page 2, via the Set-Up
search too, and Business Locations which opened the day before). Needs the real mouse or the owner's click.

**Live data changed by these checks:** invoices Hyp-I00013 (40.00), Hyp-I00014 (101.00), Hyp-I00015 (40.00, Pay Now, not
printed); stock Amul Pasturised Butter 100g -2, 24 Letter Mantra Organic Corn Flakes -1. Invoice settings restored.

**Still open, each needs a save or a sale in the live database (ask the owner first):** Q3, Q4, Q6, Q8 to Q23; Q1 other users.
