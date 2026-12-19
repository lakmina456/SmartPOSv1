# Help-PDF UI/UX gap list

Date: 19 December 2026. Investigation only. No app screen, XAML, ViewModel, theme, or icon was changed.

Primary source: `F:\HDPOS_Files\HDPOS_Investigation\referance_document` — **203 PDFs**, **1150 pages**, **5616 images**. Companion text: `F:\HDPOS_Files\HDPOS_Investigation\ref_text`. Catalogue: `reports/reference-docs-pdf-catalogue.md`. Working extracts: `reports/reference-docs-extract/` (not app assets).

Authority used this pass: PDF text and PDF screenshots, then investigation screenshots / `button_audit` / `behaviour_map`, then **current** SmartPOS source. Live original was **not** opened. SmartPOS was opened only for the high-impact main-screen spot checks listed under Verification.

Status values: `PARITY_OK`, `PARTIAL`, `PLACEHOLDER`, `MISSING`, `WRONG_SCREEN`, `SETTING_DEAD`, `UNVERIFIED`, `OUT_OF_APP_SCOPE`, `UNREADABLE`.

**No row is PARITY_OK.** Code-only matches stay UNVERIFIED. Brand names from the PDFs stay in this report only.

`NEW_FROM_HELP_PDF` means the PDF adds a screen, field, key, child dialog, or exact message that the older `reports/*-gap-list.md` files did not record. `ALREADY_KNOWN` cites an older gap id or report line. Older reports from 11–17 Dec are a checklist, not current truth. Mapping is against today’s source.

## Counts

Catalogue status (one per PDF):

| Status | PDFs |
|---|---:|
| PARITY_OK | 0 |
| PARTIAL | 63 |
| PLACEHOLDER | 10 |
| MISSING | 42 |
| WRONG_SCREEN | 14 |
| SETTING_DEAD | 7 |
| UNVERIFIED | 57 |
| OUT_OF_APP_SCOPE | 10 |
| UNREADABLE | 0 |
| **Total** | **203** |

Gap rows below: **DOC-001 to DOC-073**. Several PDFs share one screen gap. UNVERIFIED PDFs are listed after the gap rows; they are not claimed as parity.

## Top 30

1. **DOC-001** Edit Sales Invoice opens Invoice Details, not the Main Invoice Screen (PDF 007).
2. **DOC-002** Offers save, but billing never applies them. F12 panel stays empty (PDFs 096–098, 100, 102, 103, 108).
3. **DOC-003** GRN `Receive Items with existing Purchase Order` unchecks and says it is not built yet (PDF 072).
4. **DOC-004** CR Sessions use Start/End Session and Open/Closed. PDF uses Login Pending / Active / Logged Out and Close Cash Register Session (PDF 016).
5. **DOC-005** Billing Start / Open / End Cash Register open the CR Sessions list, not the PDF denomination / payout / close-count screens (PDFs 019, 180, 198).
6. **DOC-006** Selling a gift-card item does not open Gift Card Number / Get Code / Print Gift Card (PDF 080).
7. **DOC-007** Pay Now Gift Card Add inserts a blank grid row. PDF opens Add Gift Card For Payment with Refresh and Amount to be Used (PDF 181).
8. **DOC-008** Use Multiple Types of Credit Cards is unused. Card tab is one card, not Add Card for Payment (PDF 147).
9. **DOC-009** Use Multiple Types of Food Coupons is unused. Food Coupon tab is one amount (PDFs 148, 149).
10. **DOC-010** Labels Add / Missing / Print do not match the PDF label manager (PDFs 018, 026, 027, 101, 160, 183, 191).
11. **DOC-011** Make Plan has no Needed/Make Quantity, Show Raw Material Stock, or Create PO/GRN/Transfer (PDFs 066, 077).
12. **DOC-012** Transfer Data is location send/receive, not Tally Export Company / Account / Transactions (PDF 172).
13. **DOC-013** Lock Screen is not in the tool-strip catalogue (PDF 145).
14. **DOC-014** F1 / ? opens Keyboard Shortcuts. PDF 134 says Help opens the tutorials site. Investigation click on ? showed no window. Conflict.
15. **DOC-015** Invoice-level In State / Out State tax controls are missing (PDF 012).
16. **DOC-016** Break Invoice Item is a tool-strip NotBuilt action (PDF 058).
17. **DOC-017** Dump Stock is not built (PDF 154).
18. **DOC-018** Receive Stock From Transit and In Transit tracking are missing (PDFs 165, 182).
19. **DOC-019** Banks > Bank Reconciliation opens a cheque list, not the PDF reconcile window (PDF 002).
20. **DOC-020** Purchase Returns is a list form, not Purchase Return Details (PDFs 031, 119, 125).
21. **DOC-021** Make Payment Credit Notes tab says Credit Notes is not built yet (PDF 192).
22. **DOC-022** GRN Add Labels / Ctrl+L is missing (PDF 028). Investigation Edit GRN tile list includes Add Labels Ctrl+L or Alt+L.
23. **DOC-023** Customer / supplier / employee Excel import tiles are stubs (PDFs 040, 047, 115, 118).
24. **DOC-024** Salary rule, deduction, and statement screens are missing (PDFs 053, 104, 131).
25. **DOC-025** Business Location Invoice Printer Settings says it is not built yet (PDF 176).
26. **DOC-026** Email Pdf says sending a report by e-mail is not built yet (PDF 174).
27. **DOC-027** Item form has Is Gift Card, not Gift Card Value / Has Expiry / Expiry Days (PDFs 080, 194).
28. **DOC-028** Create Default Tax Structure is missing (PDF 088). Item-level In State / Out State tax pair is missing (PDF 095).
29. **DOC-029** Stock Transfer Request and Generate PO from reorder are missing (PDFs 075, 130).
30. **DOC-030** Apply Translation exists. Alt+middle-click Translation Term Form is missing (PDF 186).

## Gap rows

Each row: Original (PDF) → SmartPOS today → change needed.

### Billing / invoice

**DOC-001** `WRONG_SCREEN` · PDF 007 · `ALREADY_KNOWN` (`reports/sales-invoice-manager-gap-list.md` still says Edit is not built; today’s source opens details)
- Original: Edit Sales Invoice opens the saved invoice on the Main Invoice Screen with the same number. Cashier can add/remove items, change qty/price/customer, then Pay Now.
- SmartPOS today: `Edit_Click` opens `InvoiceDetailsWindow`. Empty Edit uses `Please Select Invoice to Clone`.
- Change needed: load the saved invoice onto the billing screen for in-place edit, as the PDF describes. Keep `MainWindow.xaml` look locked unless the user asks.

**DOC-002** `PLACEHOLDER` · PDFs 096, 097, 098, 100, 102, 103, 108 · `ALREADY_KNOWN` (`reports/main-billing-gap-list.md`: offers not applied, F12 empty)
- Original: define offer types (Free Item on Invoice Amount, Discount on Category, Discount on Invoice Amount, Buy X get Y Free, collection offers, Discount on Item). Applied offers show on the bill and in offer details.
- SmartPOS today: Offers can be saved. Save message: `Offers are saved here. Applying them to bills on the billing screen is not built yet.` F12 panel text is always `There are no offers applied to this invoice.` / `There are no offers applied to the selected item.` Apply Offer on Complete Sales Invoice is tool-strip NotBuilt.
- Change needed: apply saved offers on the bill and fill the F12 panel. Offer-type forms still need a field-level open check (`UNVERIFIED` layout).

**DOC-006** `MISSING` · PDF 080 · `NEW_FROM_HELP_PDF`
- Original: after Express Pay of a gift-card item, Gift Card Number screen: Get Code, type, or scan; Print Gift Card; OK. Returnable Amount shows Gift Card Number / Generate Code / Value.
- SmartPOS today: sale save does not call `IssueGiftCard`. Issue happens from Set-Up Gift Cards and from sales-return gift-card refund.
- Change needed: after paying a gift-card item, open the Gift Card Number dialog and issue the card.

**DOC-007** `PARTIAL` · PDF 181 · `ALREADY_KNOWN` in part (`reports/test-sale-workflow-gap-list.md` gift-card tab; PDF adds the child dialog)
- Original: Pay Now > Gift Card > Add opens `Add Gift Card For Payment`. Enter or scan number, Refresh, Gift Card Amount, Amount to be Used, OK.
- SmartPOS today: Gift Card tab has Add / Remove and a grid. Add inserts a blank `GiftCardRow`. No Refresh dialog.
- Change needed: Add should open the PDF child dialog, then write the used amount onto the payment grid.

**DOC-008** `SETTING_DEAD` · PDF 147 · `NEW_FROM_HELP_PDF`
- Original: Settings `Use Multiple Types of Credit Cards`. Card tab Add opens `Add Card for Payment` for several cards, with commission from customer.
- SmartPOS today: setting key `gen.card_types` is on the settings form only. Card tab is one Amount / holder / bank / approval / commission.
- Change needed: when the setting is on, Card tab uses a multi-card grid and Add Card for Payment.

**DOC-009** `SETTING_DEAD` · PDFs 148, 149 · `NEW_FROM_HELP_PDF`
- Original: `Use Multiple Types of Food Coupons`. Food Coupon tab Add opens Add Food Coupon for Payment. Commission variant exists.
- SmartPOS today: `gen.coupon_types` is unused. Food Coupon tab is one amount plus commission fields.
- Change needed: multi-coupon grid when the setting is on.

**DOC-013** `MISSING` · PDF 145 · `NEW_FROM_HELP_PDF`
- Original: add Lock Screen to the main tool strip. Click Lock Screen, then unlock with password.
- SmartPOS today: `ToolStripCatalogue` has no Lock Screen id.
- Change needed: add the tool-strip button and a lock/unlock screen.

**DOC-014** `WRONG_SCREEN` · PDF 134 · conflict, see Conflicts
- Original PDF: Help `?` or F1 opens the tutorials section of the vendor website in the default browser.
- SmartPOS today (**verified** 19 Dec): F1 opens `Keyboard Shortcuts`. Help tile tooltip is `Keyboard shortcuts (F1)`.
- Change needed: decide after a live-original check. Do not copy vendor URLs or names into the app. A SmartPOS help page is the brand-safe path if F1 should leave the shortcuts box.

**DOC-015** `MISSING` · PDF 012 · `NEW_FROM_HELP_PDF`
- Original: GST / invoice tax: Use Invoice Level Tax; In State / Out State radios; Invoice Level Tax lookup; Apply To Complete Sales Invoice.
- SmartPOS today: no invoice-level In State / Out State controls on the billing screen.
- Change needed: add the invoice-level tax controls and apply path. Main screen look stays locked unless the user asks.

**DOC-016** `MISSING` · PDF 058 · `ALREADY_KNOWN` (`reports/main-billing-gap-list.md`: Break Invoice Item not built)
- Original: after selling a HasBOM item, Break Invoice Item on the main tool strip.
- SmartPOS today: `break_item` falls through to NotBuilt. Status: `Break Invoice Item is not built yet.`
- Change needed: break the sold BOM item using Make & Break stock movement.

**DOC-031** `MISSING` · PDF 056 · `NEW_FROM_HELP_PDF`
- Original: item-level sales executive commission panel; Commission Quick Position.
- SmartPOS today: no commission panel on the Main Invoice Screen.
- Change needed: item-level commission UI and totals. Main screen look stays locked unless the user asks.

**DOC-032** `SETTING_DEAD` · PDF 133 · `NEW_FROM_HELP_PDF`
- Original: Invoice Settings apply additional charges; commission on grand total including those charges.
- SmartPOS today: settings exist. Billing does not apply commission.
- Change needed: wire commission to the saved invoice settings.

**DOC-033** `MISSING` · PDF 030 · `NEW_FROM_HELP_PDF`
- Original: type a mobile number in the billing customer field. Message: `Do you want to create customer with this Mobile Number?`
- SmartPOS today: no mobile-only create prompt found.
- Change needed: billing customer lookup offers that Yes/No create path.

**DOC-034** `SETTING_DEAD` · PDFs 168, 169 · `NEW_FROM_HELP_PDF`
- Original: Specify Order To Scan From Barcode. Scan Batch Number or Label Number in the barcode field. Label path uses Ctrl+L to verify.
- SmartPOS today: the settings link/label exists. Billing barcode scan does not follow batch/label order.
- Change needed: honour the scan-order setting on the bill.

**DOC-035** `UNVERIFIED` · PDFs 003, 008, 011, 083, 170, 171, 179, 193 · mixed known billing
- Clone Invoice copies items into a new bill (`ALREADY_KNOWN`, SIM gap list). First bill, print, pending/Approved Pending, batch sell, switch register red-current rule, and Store Credit tab were not opened this pass.
- Change needed: open those flows before calling them parity.

**DOC-036** `PARTIAL` · PDF 021 · `ALREADY_KNOWN` in part (`reports/receive-payment-gap-list.md`)
- Original: Receive Payment > Adjust Balance for a partial Amount Received.
- SmartPOS today: tile `Adjust Amount Over Selected Invoices` and column `Adjust Balance` exist. PDF dialog wording was not opened.
- Change needed: confirm the adjust dialog against the PDF, then match captions.

**DOC-037** `MISSING` · PDF 162 extras · `ALREADY_KNOWN` (`reports/main-billing-gap-list.md`)
- Original: Manage Tool Strip Button lists available buttons, Add Blank, copy layout, factory defaults, Alt-drag.
- SmartPOS today: Manage Tool Strip exists. Copy layout is not built. Several available buttons remain NotBuilt: Add Invoice Item Note, Create Invoice From Excel, Break Invoice Item, Apply Offer on Complete Sales Invoice.
- Change needed: remaining catalogue buttons and copy-layout.

### Cash register

**DOC-004** `WRONG_SCREEN` · PDF 016 · `ALREADY_KNOWN` as inferred hidden module (`reports/setup-hub-gap-list.md`); PDF is now the visual spec (`NEW_FROM_HELP_PDF` fields/messages)
- Original: Manage Cash Register Session. Add Cash Register Session. Status Login Pending, then Active, then Logged Out. Close Cash Register Session. Confirmation: `Are you sure, you want to close the selected cash register session?` Close screen transfers drawer balance to another register, with cash / card / food coupon / cheque.
- SmartPOS today: list page CR Sessions. Tiles Start Session / End Session. Status Open / Closed. End confirm: `End session {n} on {register}? The drawer now holds {amount}.`
- Change needed: rebuild CR Sessions to the PDF manager, statuses, close confirmation, and close-transfer screen.

**DOC-005** `WRONG_SCREEN` · PDFs 019, 180, 198 · `ALREADY_KNOWN` (`reports/cash-registers-gap-list.md`: Start/End/Open open CR Sessions)
- Original: Start Cash Register with denominations and Master Cash Register. Open Cash Register is a payout with payable account and Note. End Cash Register counts cash and transfers to Master Cash Register.
- SmartPOS today: `start_register` / `open_register` / `end_register` all call `Page("cr_sessions")`.
- Change needed: each tool-strip action opens its PDF screen.

**DOC-038** `PARTIAL` · PDFs 023, 156, 184 · `ALREADY_KNOWN` in part (cash-register gap list)
- Original: cash transfer From/To; Cash / Card / Food Coupon / Cheque; Select All / Unselect All / Invert Selection. Empty Cash Register. Adjustment Cash Register. Missing amounts. Uncheck Transfer To Cash Register for bank.
- SmartPOS today: Add New Cash Transfer exists. Card/cheque selection tiles, mismatch adjustment, and bank path were not opened this pass. Source shows Empty Cash Register and Transfer To Cash Register.
- Change needed: open the transfer window and match the PDF selection and mismatch screens.

**DOC-039** `UNVERIFIED` · PDFs 046, 055, 082
- Cash register manager, login associate, and opening-balance path exist in source or settings. Not opened.

### Items / labels / batch / BOM / make / weighing

**DOC-010** `WRONG_SCREEN` / `MISSING` / `PLACEHOLDER` · PDFs 018, 026, 027, 045, 101, 160, 183, 191 · `ALREADY_KNOWN` as inferred Labels page; PDF screens are `NEW_FROM_HELP_PDF`
- Original: Has Label and Label Headings on the item. Labels > Add Label with Company / Warehouse / Item / Quantity / Create Label. Excel add and bulk upload. Missing Label Numbers scans labels, Show Missing Labels, Mark as Missing. Print Selected / Print All Labels. Move Labels between warehouses.
- SmartPOS today: Labels list. Add Labels is Item / Warehouse / Prefix / Starting Number / Number Of Labels. Find Missing Label Numbers reports numeric gaps in one Information box. Print Label tile: `Print Label is not built yet.` No Upload Labels, Move Labels, or Label Headings box. Item form has Has Label only.
- Change needed: replace the inferred Labels page with the PDF manager and child windows.

**DOC-011** `WRONG_SCREEN` · PDFs 066, 077 · `NEW_FROM_HELP_PDF` (Make Plans was inferred)
- Original: Add New Make Plan. Needed Quantity / Make Quantity. Show Raw Material Stock Available. Make Plan Item Stock Details with Current / Required / Short Quantity. Create PO, Create GRN, Create Stock Transfer, Create Stock Transfer Request.
- SmartPOS today: Make Plans document has Customer, Warehouse, Made By, Status, item Quantity. No raw-material window.
- Change needed: Make Plan document and stock-details window from the PDF.

**DOC-027** `PARTIAL` · PDFs 080, 194 · `ALREADY_KNOWN` in part (setup-hub: sample catalog has no Is Gift Card item)
- Original: checking Is Gift Card shows Gift Card Value. Has Expiry shows Expiry Days. Expired card message on pay.
- SmartPOS today: Is Gift Card checkbox only. Data layer can refuse `Gift card {n} expired on {date}.` Item form has no value/expiry fields.
- Change needed: show Gift Card Value / Has Expiry / Expiry Days when Is Gift Card is checked.

**DOC-040** `WRONG_SCREEN` · PDF 060 · `NEW_FROM_HELP_PDF`
- Original: New Make > Add BOM Item; Change Quantity (F2); Change Item Quantity.
- SmartPOS today: Manual Make is a short form, not New Make / Add BOM Item.
- Change needed: New Make window with BOM lines and F2 quantity.

**DOC-041** `PARTIAL` · PDFs 059, 093, 146, 153 · mixed
- HasBOM, Is Auto Make, Is Auto Break exist. BOM Management / labour-packaging / garment Break document not confirmed. Make & Break has Manual Make; Add New Break missing.
- Change needed: BOM manager and Break document.

**DOC-042** `MISSING` · PDFs 033, 090, 173, 195 · `NEW_FROM_HELP_PDF` except camera (`items` camera not built)
- Additional Images dialog missing. Create Collection / Quick Collection missing. Send Data to Weighing Scale missing. Alternate Barcode EAN picker missing.
- Change needed: those item screens.

**DOC-043** `PARTIAL` · PDFs 025, 042, 150, 190 · `ALREADY_KNOWN` in part (Upload Items)
- Item excel upload tile exists. Template wizard, HSN, Add Image vs camera not fully opened. Camera: `Take Picture with Attached Camera is not built yet.`
- Change needed: open upload wizard and item image path.

**DOC-044** `UNVERIFIED` · PDFs 006, 036, 037, 041, 057, 076, 081, 085, 196, 200
- Item form, categories, packaging, secondary unit, batches, weighing-scale item flag exist in source. Screens not opened.

### Purchasing / GRN / PO / returns / supplier pay

**DOC-003** `PLACEHOLDER` · PDF 072 · `ALREADY_KNOWN` (`reports/grn-purchase-gap-list.md`: purchase orders not built; Add GRN From Purchase Order not built)
- Original: New GRN, tick `Receive Items with existing Purchase Order`, pick PO, Add All Items, receive paid qty, leave remainder for a later GRN.
- SmartPOS today: checkbox exists. Click unchecks it and shows `Receiving items with an existing purchase order is not built yet.`
- Change needed: PO picker, Add All Items, and partial receive.

**DOC-020** `WRONG_SCREEN` · PDFs 031, 119, 125 · `ALREADY_KNOWN` (`reports/setup-page2-gap-list.md`: making a purchase return from the list is not built)
- Original: Purchase Return Manager > Create Purchase Returns Details; Select GRN; barcode/name/search. Edit after Convert to Draft. Excel upload without GRN.
- SmartPOS today: Purchase Returns list form. No Purchase Return Details editor. Excel upload missing.
- Change needed: Purchase Return Details window and excel path.

**DOC-021** `PLACEHOLDER` · PDF 192 · `NEW_FROM_HELP_PDF` as Make Payment tab
- Original: Make Payment > Credit Notes tab; Supplier Credit Note Manager.
- SmartPOS today: Credit Notes tab text `Credit Notes is not built yet.`
- Change needed: Credit Notes payment tab.

**DOC-022** `MISSING` · PDF 028 · `NEW_FROM_HELP_PDF`
- Original: GRN Add Labels / Ctrl+L; Add Item Label; Save.
- SmartPOS today: GRN window has no Add Labels tile. Investigation `behaviour_map` Edit GRN probe lists `Add Labels Ctrl+L or Alt+L`.
- Change needed: GRN label tile and dialog.

**DOC-045** `MISSING` · PDFs 020, 189 · `ALREADY_KNOWN` (`reports/grn-purchase-gap-list.md`: Excel import not built)
- Original: PO Create Template / Import Items from Excel. GRN Create Excel Template / Upload Items for GRN.
- SmartPOS today: those tiles are grey or not built.
- Change needed: PO and GRN excel template/upload.

**DOC-046** `MISSING` · PDF 038 · `NEW_FROM_HELP_PDF`
- Original: Edit GRN > Attachments > Manage Attachments > Add Attachments.
- SmartPOS today: GRN attachments not built. Item form Attachments also not built.
- Change needed: GRN attachments window.

**DOC-047** `SETTING_DEAD` · PDFs 032, 052 · `NEW_FROM_HELP_PDF`
- Original: Allow to Pay Additional Charges in GRN to Supplier; GRN discount with No Effect on purchase price.
- SmartPOS today: setting keys exist. GRN apply paths not confirmed; treated as dead until billing/GRN reads them.
- Change needed: GRN and supplier-payment honour the settings.

**DOC-048** `PARTIAL` · PDFs 068, 069, 152, 157, 161 · mixed
- Make Payment exists. Other Pending Amount labels exist on Receive Payment and Make Payment; Clear Other Pending Amount checkbox from PDF 068 not found. Financial Account tab is supplier advance. Cheque tab has number/bank/amount; Print Cheque missing. Supplier cheque History / Print / Issued path incomplete. Bank cheque print format missing.
- Change needed: Other Pending clear, cheque print, supplier-cheque history.

**DOC-049** `UNVERIFIED` · PDFs 039, 044, 048, 049, 051, 073, 074, 084, 109, 123, 124, 141, 151, 163, 164
- GRN window, hold/edit, supplier picker, credit notes list, batch receive exist in source. Not opened this pass. PDF 084 Pay In Cash is already described in the GRN gap list as built; still UNVERIFIED here because this pass did not open it.

### Stock

**DOC-017** `MISSING` · PDF 154 · `ALREADY_KNOWN` (`reports/stock-gap-list.md`: Dump Stock not built)
- Original: Stock Correction for Dump Items; Dump Stock column; view dump transfer.
- SmartPOS today: Manage Stock Dump Stock tile is NotBuilt. Transfer Stock `Add Dump Stock` has a null handler (`Add Dump Stock is not built yet.`). Ledger has Show Only Dump Stock Transactions.
- Change needed: dump-stock correction document.

**DOC-018** `MISSING` · PDFs 165, 182 · `NEW_FROM_HELP_PDF`
- Original: Allow To Keep Stock in Transit; Stock Transit Info courier/driver/vehicle/docket; status In Transit. Receive Stock From Transit; pick transfer; Add All Items; Transit Completed.
- SmartPOS today: transit fields and receive-from-transit not built.
- Change needed: transit document fields and receive window.

**DOC-029** `MISSING` · PDFs 075, 130 · `ALREADY_KNOWN` (`reports/stock-gap-list.md`: Stock Transfer Request not built)
- Original: Add Stock Transfer Request; Complete Stock Transfer Request. Reorder: Show only Items to be reordered; Generate PO / Generate PO for all Items; Select Supplier for PO.
- SmartPOS today: Stock Transfer Request NotBuilt. Generate PO from reorder not built.
- Change needed: request document and reorder-to-PO.

**DOC-050** `MISSING` · PDFs 116, 121, 158 · `ALREADY_KNOWN` in part (Import Stock From Excel not built)
- Reorder excel export missing. Stock correction excel missing. Company-to-company transfer missing.
- Change needed: those stock excel and company-transfer screens.

**DOC-051** `PARTIAL` · PDFs 022, 112, 197 · `ALREADY_KNOWN` in part (stock-gap-list drill down / correction)
- Reorder Management list exists; Assign Reorder Quantity dialog not confirmed. Stock Correction window exists. Stock Drill Down exists; other category trees and some tiles not built.
- Change needed: open and match PDF child dialogs.

**DOC-052** `UNVERIFIED` · PDFs 142, 143, 159, 185
- Hold / pick held stock correction and transfer, warehouse transfer window: source exists, not opened.

### Customers / loyalty / gift cards / price lists

**DOC-023** `MISSING` · PDFs 040, 047, 114, 115, 118 · `NEW_FROM_HELP_PDF` for customer bulk edit; import stubs partly known
- Original: Upload Customers with backup warning; Loyalty Number / Loyalty Opening Balance excel; Customer Bulk Edit; Upload Employees; Upload Suppliers.
- SmartPOS today: Import Customers, Upload Employees, Upload Suppliers tiles have null handlers (`… is not built yet.`). No Customer Bulk Edit tile.
- Change needed: excel import wizards and customer bulk edit.

**DOC-053** `PARTIAL` · PDFs 005, 015, 029, 144, 175 · `ALREADY_KNOWN` (`reports/setup-hub-gap-list.md`: IsUseItemCollection not built; `reports/customers-gap-list.md`: Redeem Loyalty)
- Loyalty list and Redeem Loyalty Points exist. Item-collection loyalty not built. Redeem form layout differs from the PDF. View Loyalty Transaction / Set Loyalty Redemption Setting screens not confirmed.
- Change needed: item-collection loyalty and PDF redeem/settings screens.

**DOC-054** `PARTIAL` · PDFs 202, 203 · `ALREADY_KNOWN` (setup-hub: Print Gift Card not built; Issue/Recharge follow tutorial field lists)
- Issue Gift Card has Item Name, Price, Value, Number, Get code, Has Expiry, Print Gift Card. Print still says `Printing gift cards is not built yet.` Print Gift Card tile has no handler. Recharge form follows the tutorial field list; layout not screenshot-matched this pass (`UNVERIFIED` look).
- Change needed: print path; open Recharge against PDF 203.

**DOC-055** `WRONG_SCREEN` · PDF 099 · `NEW_FROM_HELP_PDF`
- Original: Collections > Add Collection; Define Collection Definition; Field List search tree.
- SmartPOS today: Collections list exists. Field List definition builder not built.
- Change needed: collection definition window.

**DOC-056** `PARTIAL` · PDFs 050, 078, 079 · mixed
- Customer groups and price lists exist. Group excel upload missing. Customer camera / Attachments / Customer Fields not built.
- Change needed: those customer child screens. Billing price-list apply not opened.

**DOC-057** `UNVERIFIED` · PDFs 009, 054
- View Ledger and credit-limit fields exist. Not opened.

### Offers / tax / collections

See DOC-002 and DOC-055. Tax:

**DOC-028** `MISSING` · PDFs 088, 095 · `NEW_FROM_HELP_PDF`
- Original: Tax Structures > Create Default Tax Structure; Advance Tax Structure prompt. Item-level In State / Out State purchase and sales tax.
- SmartPOS today: Tax Structures opens Tax Manager. Create Default Tax Structure not found. Item form In State / Out State pair not found.
- Change needed: default GST structure action and item-level In/Out tax fields.

**DOC-058** `UNVERIFIED` · PDFs 105, 106, 107
- Tax structure MRP / basic price before/after discount: Tax Manager exists. Not opened.

### Reports / barcode / invoice layout / email

**DOC-025** `PLACEHOLDER` · PDF 176 · `NEW_FROM_HELP_PDF`
- Original: Business Location Invoice Printer Settings; Edit Report Format. System setting cannot be modified.
- SmartPOS today: `Invoice Printer Settings is not built yet.`
- Change needed: Invoice Printer Settings dialog and default-report assignment.

**DOC-026** `PLACEHOLDER` · PDF 174 · `ALREADY_KNOWN` in part (email/SMS not built on several managers)
- Original: send email with PDF attachment; send text report as email body; send text report as SMS.
- SmartPOS today: Report parameter Email Pdf: `Sending a report by e-mail is not built yet.`
- Change needed: email/SMS send from the report action window.

**DOC-059** `PARTIAL` · PDFs 035, 070, 092, 094 · mixed
- Report clone/modify/designer exist. Image on invoice, Excel Ctrl+E, Terms and Conditions on the printed invoice, and New Graph depth not confirmed.
- Change needed: open those report paths.

**DOC-060** `UNVERIFIED` · PDFs 129, 137, 167
- Report export / import / PDF save not opened.

### Set-Up hub

**DOC-061** `UNVERIFIED` · PDFs 135, 136, 166 · `ALREADY_KNOWN` (setup-hub gap list: hide / reorder exist)
- Group, hide, reorder Set-Up buttons. Source has Reorder Manager. Not opened this pass.

**DOC-062** `PARTIAL` · PDF 138 · `ALREADY_KNOWN` (`reports/settings-gap-list.md` / User Interface)
- Original: Toolbar Button Size; row colours; restart.
- SmartPOS today: User Interface settings exist. Note: new colours and sizes apply on restart; that part is not built yet.
- Change needed: apply toolbar size and row colours.

### Accounts / salary / FA / Tally

**DOC-012** `WRONG_SCREEN` · PDF 172 · `ALREADY_KNOWN` as inferred Transfer Data; PDF Tally screens are `NEW_FROM_HELP_PDF`
- Original: Transfer Data > Export Company / Export Account / Export Transactions to Tally; Target Info.
- SmartPOS today: Send Data To Another Business Location / Receive Data From Another Business Location. Those tiles have no handler (`… is not built yet.`).
- Change needed: Tally export screens. Location send/receive is a different function.

**DOC-019** `WRONG_SCREEN` · PDF 002 · `NEW_FROM_HELP_PDF`
- Original: Bank Branch Manager > Bank Reconciliation > Create; Cleared/Uncleared; Save / Save & Print.
- SmartPOS today: Banks page opens a cheque list titled Bank Reconciliation.
- Change needed: reconcile window from the PDF.

**DOC-024** `MISSING` · PDFs 053, 104, 131 · `NEW_FROM_HELP_PDF`
- Original: Define Employee Salary; Salary Rule; Calculate Salary; Salary Deductions; Salary Statement Sheet; Recalculate Salary.
- SmartPOS today: those modules are not built.
- Change needed: salary rule, deduction, and statement screens.

**DOC-063** `MISSING` · PDF 010 · `NEW_FROM_HELP_PDF`
- Original: Financial Accounts > Show Filters > View Combined Ledger.
- SmartPOS today: no View Combined Ledger tile found.
- Change needed: combined ledger window.

**DOC-064** `PARTIAL` · PDFs 001, 014, 063, 064, 071 · mixed
- Balance Sheet, P&L, Trial Balance, FA Transaction list/form exist. PDF statement layout and drill-down not opened. Combined with DOC-063.
- Change needed: open statements and match drill-down.

**DOC-065** `UNVERIFIED` · PDFs 017, 065, 110
- Financial account form, View Ledger print, FA Settings not opened.

### Settings-adjacent

**DOC-030** `SETTING_DEAD` · PDF 186 · `NEW_FROM_HELP_PDF`
- Original: Apply Translation; Alt+middle-click opens Translation Term Form; Break into words; Apply Only to this Control.
- SmartPOS today: Apply Translation checkbox and note `Alt + Mouse Middle Button Click On Any Text`. No middle-click term form.
- Change needed: translation term dialog on Alt+middle-click.

**DOC-066** `SETTING_DEAD` · PDF 062 · `ALREADY_KNOWN` (`reports/settings-gap-list.md`: Change Logo says not built)
- Original: Change Logo / Remove Logo.
- SmartPOS today: SettingsLayouts draws Change Logo / Remove Logo as labels, not links. Fallback SettingsDialogs links exist. Apply path is not built.
- Change needed: clickable Change Logo / Remove Logo that stores the logo.

**DOC-067** `PARTIAL` · PDF 004 · `ALREADY_KNOWN` (customer display)
- Original: Welcome / In Progress / Complete customer display screens.
- SmartPOS today: Welcome settings exist. Note: In Progress and Complete screens are not built yet.
- Change needed: those two customer-display screens.

**DOC-068** `PARTIAL` · PDFs 086, 087, 089, 117 · mixed
- Item/Customer/Employee field managers exist. Item Fields / Customer Fields / User Fields on the forms say not built. Regional Language Settings... on the item form is NotBuilt. Hindi IME install is OS-side (`OUT_OF_APP_SCOPE` for the Windows steps).
- Change needed: user-field tabs on the forms; in-app regional language settings.

**DOC-069** `MISSING` · PDFs 122, 155 · `NEW_FROM_HELP_PDF`
- Alt+right-click copy functionality name into Access Rights missing. Multi-company login picker missing.
- Change needed: those two access/company screens.

**DOC-070** `UNVERIFIED` · PDFs 061, 067, 091, 113, 120, 132, 177
- Currency, user-field types, Access Rights drag, weighing-scale sticker settings, Pole Display, default credit limit: dialogs exist in source. Not opened.

### Help / about / errors / password

**DOC-071** `MISSING` · PDF 178 · `ALREADY_KNOWN` in part (stock document: sending errors to support is not built)
- Original: error dialog Send Error to Support Team; Error Submit Form.
- SmartPOS today: stock/error path says sending errors to the support team is not built yet.
- Change needed: in-app error submit form. Do not copy vendor support branding.

**DOC-072** `MISSING` · PDF 201 · `NEW_FROM_HELP_PDF`
- Original: forgot HDAdmin password; invalid password; reset with license key.
- SmartPOS today: password-reset path not built. Vendor license-key reset is out of app scope; an in-app forgot-password screen is still a gap if SmartPOS has logins.
- Change needed: SmartPOS forgot-password flow, without vendor license UI.

**DOC-073** `PARTIAL` · PDF 199 · `ALREADY_KNOWN` (About Us)
- Original: Computer ID on registration, trial, and About Us.
- SmartPOS today: About Us shows Computer Id. Registration/trial screens are out of scope.
- Change needed: none for About, unless a later About open shows a mismatch.

### Gift-card issue on the bill (related)

Covered by DOC-006 and DOC-027.

## UNVERIFIED catalogue rows (source match, screen not opened)

006, 008, 009, 011, 013, 017, 036, 037, 039, 041, 044, 048, 049, 051, 054, 055, 057, 061, 065, 067, 073, 074, 076, 081, 082, 083, 085, 091, 105, 106, 107, 109, 110, 113, 120, 123, 124, 129, 132, 135, 136, 137, 141, 142, 143, 151, 159, 166, 167, 170, 171, 177, 179, 185, 193, 200, 203.

These PDFs describe screens that today’s source appears to have. This pass did not open them. They are not PARITY_OK.

## PARTIAL catalogue rows without a separate DOC id

001, 014, 015, 021, 022, 023, 025, 029, 034, 035, 042, 046, 050, 059, 063, 064, 068, 069, 070, 071, 078, 079, 084, 086, 087, 089, 092, 093, 094, 098, 108, 112, 117, 138, 144, 146, 149, 150, 152, 153, 156, 157, 162, 163, 164, 175, 181, 184, 190, 194, 196, 197, 199, 202.

Most of those are folded into the DOC rows above. Remaining layout-only differences stay PARTIAL until the screen is opened.

## Conflicts (PDF vs investigation)

1. **Help `?` / F1 (PDF 134).** PDF: opens tutorials in the browser. `button_audit` `01_Main_Billing_empty_invoice` row 030: Help `?` tile — no window opened, nothing visible changed. SmartPOS F1: Keyboard Shortcuts (**verified**). Live original was not opened. Ask before that check.
2. **F12 on an empty invoice.** `button_audit` rows 008/009: Show Offer Details F12 — no window opened, nothing visible changed. `behaviour_map` 23: F12 stays on main (toggle). SmartPOS F12 shows the offer panel (**verified**). PDF offer tutorials expect applied-offer details, which neither empty original click nor SmartPOS currently show.
3. **Sales Invoice Manager empty-tile messages.** `button_audit` 13: several tiles with no row show `Please Select Invoice to Clone`, including Change Customer and Download Pdf. SmartPOS Edit with no row uses the same Clone text. PDF 007 does not quote the empty-Edit message. Live original Edit-with-row was not re-checked this pass.
4. **Hidden Set-Up modules.** `pending-setup-modules-notes.md` and setup-hub gap list: no investigation screenshot of Gift Cards, Labels, CR Sessions, Make Plans, Transfer Data. These help PDFs are now the visual spec. Older “layout inferred” status is stale.

No PDF vs investigation screenshot conflict required opening the live original during this pass. The Help F1 conflict is the one that still needs the live original, after asking.

## EXTRA_IN_SMARTPOS

Items present in SmartPOS that the 203 PDFs do not describe as original cashier UI, or that SmartPOS added as its own chrome:

- F1 Keyboard Shortcuts dialog (SmartPOS help substitute).
- Database connection / schema tools from Phase 2–3 (not in these tutorials).
- Sample SmartPOS Demo Store data (must stay SmartPOS-branded).
- Manage Tool Strip extra catalogue buttons that open Set-Up pages in their own window.

Do not treat extras as defects unless they replace a PDF control.

## OUT_OF_APP_SCOPE

024 .NET 3.5 Windows Features  
043 vendor license registration  
111 CS offline / client-server sync product (Additional Licenses setting still in-app, UNVERIFIED)  
126 CS subscription license  
127 SA subscription license  
128 CS client/server license keys  
139 install CS  
140 install SA  
187 upgrade CS (Backup Database remains an in-app screen, not opened)  
188 upgrade SA  

PDF 117 Windows Indic IME install is OS-side. In-app regional language Settings remains DOC-068.

## UNREADABLE

None. 37 PDFs with custom fonts (016, 017, 021–023, 060, 063–065, 068, 071–073, 075, 077–080, 082–084, 086–090, 093, 094, 096, 097, 099, 160, 162, 165, 172, 176, 186) were rendered and read with Windows OCR plus page images. Some screenshot captions in those PDFs are still incomplete; the steps and named controls were recovered.

## Verification

**Verified this pass**

- Folder still has 203 PDFs and 203 txt twins.
- Catalogue has 203 data rows.
- SmartPOS `bin\Debug\net8.0-windows\SmartPOSv1.exe` started. Main window title SmartPOS. Empty invoice SP-I00012. Process closed afterwards.
- F1 opened `Keyboard Shortcuts` with the billing F-key list.
- F12 showed the offer panel: `There are no offers applied to this invoice.` and three empty boxes. Button caption Hide Offer Details.
- F8 on the empty bill opened Information: `Invoice Quantity is zero.`

**Unverified**

- Every other SmartPOS screen, including Pay Now tabs, Set-Up, GRN, CR Sessions, Gift Cards, Labels, Make Plans.
- All UNVERIFIED catalogue rows.
- Pixel match of any rebuilt screen.

**Not done**

- Live original `HDPOSsmartV2.SA.exe` was not started.
- No UI fix, no commit.

## Not checked

- Live original behaviour for every PDF flow.
- SmartPOS Pay Now / Receive Payment / GRN / Set-Up / hidden modules on screen.
- Printed invoice, email, SMS, Tally, weighing-scale serial, pole display hardware.
- Access-rights deny paths.
- Multi-location and CS sync.
- Whether `gen.card_types` / `gen.coupon_types` are read anywhere outside SettingsLayouts (repo search found definitions only).
- Garbled-PDF screenshot captions that OCR could not fully recover.

## Suggested next build order (not started)

1. Edit invoice to Main Invoice Screen.  
2. Offer apply + F12 details.  
3. Gift-card sale number dialog and Pay Now Add Gift Card For Payment.  
4. Multiple card / coupon settings.  
5. GRN against PO.  
6. CR Sessions and Start/Open/End Cash Register screens.  
7. Labels, Make Plans, Transfer Data from the PDFs.  
8. Remaining MISSING excel, salary, transit, dump, lock screen.
