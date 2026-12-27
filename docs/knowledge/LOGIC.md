# How the original works: functional logic

Each rule names its source cards. **S** stated, **I** inferred, **U** unknown. When a guide only shows behaviour by
example, the rule is written as inferred.

## 0. The question asked for every function

For any function, the original answers five questions from configuration, never from hard-coded defaults:
1. **Where do the values come from?** Item master (prices, taxes, flags), customer master (group, credit limit, place of supply), price lists, offers, settings.
2. **Where do the devices come from?** Business location document settings (printer setting profile, second / additional receipt printers), machine settings (scale, pole display, SMS device), per-run pickers for reports.
3. **Where does the number come from?** Code Format of the document type in the business location (+ cash register prefix offline) (SETTINGS §6).
4. **Where do messages come from?** Each warning is switchable in Invoice / General settings (negative stock, price below cost, expired item, item not found) (D004).
5. **Where do defaults come from?** Settings pages (default payment mode Cash, default credit limit, default warehouse of the location, default category tree) (D004, D607, D178).
SmartPOS must follow the same chain: a function should read its value from the matching setting, not from code or from Windows.

## 1. Worked example A — second start of the program
- Original: the owner reports that a second copy does not start. **No guide mentions it** (searched all 693 cards).
- Related facts: a cash register in use elsewhere asks to take over (D589, D622); offline mode is tied to the same user and register (D687).
- Logic to copy (I): the program keeps one running instance per Windows session; a second start brings the first window forward or exits quietly. Exact message and behaviour: QUESTIONS Q1.
- SmartPOS today starts a second copy → GAPS G1.

## 2. Worked example B — Express Pay printing
Chain in the original:
1. Express Pay (F5) saves the invoice with the default Express Pay payment mode (Cash) and, if "Print Invoice In Express Pay" is on (ticked in screenshots), prints at once; optional returnable-amount popup and ask-payment-mode settings (D004, D437, D532, D677).
2. Which report: business location → Document Settings → Printer Setting profile → Document Type "Sales Invoice" → Report Format (shortcut "Invoice Printer settings") (D114, D177, D565, D602, D603, D690).
3. Which printer: no dialog unless "Ask For Print Format And Printer On Every Print" is on, then a "Format And Printer Setting" window shows rows with Select Format and Select Printer plus "Do not print" (D017). The older layout says "Select your default printer in which the Invoice, Estimation, Gift Card and Delivery Challan, Advance Booking has to be printed" with Dot Matrix vs Laser (D217). Getting-started manuals tell users without a printer to set XPS/PDF Creator as the **Windows default printer** (D033 p16, D677 p17).
4. Copies: Number of invoices to print (default 1) + second receipt printer (named printer, own report, copies, ask-every-time) + additional receipt printers / KOT (named printers) (D004, D117, D377, D680).
5. Files: separately, "Save Invoice as File" can write PDF/XML at save (D366).
- Conclusion (I): in the original the main invoice goes straight to a configured printer (location setting, with the Windows default as the base) without any Save-As dialog; PDF only appears if the chosen printer is a PDF printer or the file setting is on. SmartPOS opens "Save as PDF" because it prints to the Windows default (Microsoft Print to PDF) and has no printer setting → GAPS G2, QUESTIONS Q2.

## 3. Sale (main screen)
- Item entry by barcode, name or search code; scan order across barcode, custom field barcode, alternate barcode, batch, label (D581-D584, D613). Unknown barcode → warning if enabled (D581). Item name field may accept barcode/search code (D430).
- Quantity 1 per scan; scanning again adds; Change Quantity F2; ask quantity/price settings (D004, D677).
- Weighing items: scale weight, price-for-weight entry, EAN-13 weight labels, measuring denominations (D391, D463, D491, D659).
- Batches: auto = earliest expiry unless prices differ; manual = pick (D590, D591, D700). Labels/serials: compulsory option, edit permanently from invoice (D400, D502).
- Prices: item sales price; customer group price; price lists by location; batch price lists; change price on the line (one invoice or permanently) (D127, D446, D515, D643).
- Taxes: simple tax or tax structure (index chars Z MRP, Y basic before discount, A basic after discount; elements B, C… chain; flat-value cess; price-range taxes); item-level in/out-state; invoice-level tax by place of supply; per-location override; one-off edit on a line (D326-D329, D344-D346, D406, D499, D521).
- Discounts: offers (Buy X get Y, category, invoice amount, category qty per qty, item, free item on invoice amount, collection item; preference weightage; repeat; coupons only; locations; customer groups/collections; happy hours by day/time) (D313, D316-D319, D324, D337-D340, D347, D403); spot discount on line or invoice, before/after tax, limited per employee; manual-discount-only mode disables offers (D441, D573).
- Customer: optional or mandatory; credit limit (default or own) checked on pending; loyalty earn (conversion factor × amount + flat bonus) and redeem (N points = 1 store credit, minimum points); store credit; advance; penalty for late payment (D021, D306, D334, D342, D605, D607).
- Sales executive: whole invoice or per line; commission % on employee, optional base with additional charges, credited after payment (D437, D442, D612).
- Hold F6 / Pick Held F7 / Cancel F10; hold notes (table numbers); dining tables (Dine-In / Take Away, reservations); KOT for incomplete invoices (D489, D527, D563, D661).
- Pay Now: modes Cash, Card (terminals, commission), Cheque, Store Credit, Advance Amount, Approved Pending (credit, finance agency), Gift Card, Bank Transfer, Food Coupon (multiple, commission), Exchange; returnable amount, save as advance (F4); round off; additional charges/tax; delivery (Goods Delivered, Print Delivery Challan) (D004, D303, D479-D484, D630, D657).
- Save → number, stock out (BOM auto-make, label/batch consumption), FA postings, cash register amounts, print/email/SMS, file (D320, D366, D593).

## 4. Returns and exchanges
Return with or without invoice, by item name, partial; refund modes cash (choose register), store credit (default), cheque, bank transfer, gift card (issue/recharge; value rules), advance (clears pending first); returned stock to any warehouse; composite return adjusts next invoice; exchange purchases for old items/gold (D353, D371, D375, D376, D416-D419, D485-D488, D509, D580).

## 5. Purchasing
PO (manual, Excel, from reorder with supplier rules), GRN simple/advanced/by template (create items, user-field quantities, free qty, batches with expiry, discounts per line, tax structure detail), held GRN has no stock effect, PO status follows held GRN, payments (partial, cheque, credit notes, discount), purchase returns (draft edit, free-only), supplier ledger (D409, D431, D451, D453, D467, D476, D504-D506, D558, D575, D588, D695).

## 6. Stock
Transfers (warehouse, company, container with tare, in transit, requests, head-office Excel), corrections (system vs actual, missing to correction warehouse, Excel, batch, hold, dump stock), reorder levels (min, max, reorder qty, eShop min), drill-downs by category tree, labels (create, move, missing, print) (D307, D352, D358, D385-D388, D512, D523, D552, D606, D632, D635, D671).

## 7. Cash registers and money
Registers per location; start of day with denomination count (from master register), payouts (Open Cash Register), end of day (to master register), transfers to registers/banks with missing amounts to adjustment register, cheques lifecycle (received → deposited → cleared; issued → cleared/cancelled), card slips, register-filtered document lists (D407, D408, D519, D556, D628, D631, D633-D637, D684).

## 8. Accounting
Double entry with financial accounts (groups, P&L vs balance sheet), FA transaction documents, default accounts in FA Settings, expenses by JV, salary rules/statements with FA effect, Tally export, close database carries balances (D001, D284, D357, D367, D435, D557, D596).

## 9. Masters and bulk tools
Items (attributes, user fields, unique name templates, alternate/EAN barcodes, BOM, time tokens, AMC, gift cards, images), customers (groups, collections, unique mobile), suppliers, employees (expertise, time in/out, leaves, salaries); Excel import/export for almost every master with backup first; bulk edit with Apply to selected / to all matching (D302, D310, D354, D363, D495, D522, D665, D692).

## 10. Reports, messages and automation
Reports are editable definitions (clone, modify columns, layout designer with header/body/footer, images, plain text, align), imported/exported as files, run with parameters + printer, preview, PDF, Excel, email, SMS; graphs; scheduler and SMS commands (D311, D312, D325, D392, D420, D578, D587, D598, D599, D609-D611).
