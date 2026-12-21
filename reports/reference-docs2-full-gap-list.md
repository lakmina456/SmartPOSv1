# Reference document 2: full gap list

Date: 20 December 2026. Investigation and spec only. No app screen, XAML, ViewModel, theme, icon, database or PDF folder was changed.

Source: `F:\HDPOS_Files\HDPOS_Investigation\referance_document2` (704 PDFs) plus 2 PDFs found only in the older folder (OLD1, OLD2). Working extracts: `reports/reference-docs2-extract/` (extract.json, page renders, OCR, findings `cbatch_01.md` to `cbatch_83.md` and `parent_manuals.md`). Brand names from the PDFs stay in these reports only; nothing is copied into the app.

Method: every unique PDF had every page image opened (two-page composites, zoomed crops for small dialogs; CUSTOM_FONT and LOW_TEXT pages read with OCR plus the rendered page). Findings record captions, messages, fields, buttons, keys and rules. Mapping searched SmartPOS source at GitHub main `252dd46` (all `.cs`/`.xaml` outside bin/obj/reports) for each caption the findings recorded, then hand-checked the rows in the gap list's curated section. **Live original and SmartPOS were not opened in this pass.** So no row is PARITY_OK; a caption match stays UNVERIFIED. MISSING/PARTIAL rows that came from caption search alone need an open check before building (see each row's search note).

Deep pass (added 20 December 2026): the 140 guides D563–D704 and OLD1 were re-read screenshot by screenshot. Every picture was pulled out of the PDF at full size, strips were joined back into whole screens, small dialogs were enlarged 2x, and the views were read zoomed in (about 375 views; text recognition could not be installed in this environment, so crops were read by eye). Each guide's findings now carry a "Deep pass" block. Status changes and new rows from that pass are listed in the section "Deep pass" of each report.

Format per row: Original → SmartPOS today → change needed, with PDF page citation and SmartPOS file citation. Curated rows D2-001 to D2-034 were hand-checked in source. Rows after them are one per remaining PDF whose status is not UNVERIFIED / OUT_OF_APP_SCOPE / DUPLICATE_OF, generated from the findings captions and the source search; their "today" line lists what the search found and did not find.

## Top 20 missing UI/UX and logic

1. **D2-001** `WRONG_SCREEN` Quantity Total link opens a message box, not the quantity drill-down window (D669 p1–p3; `ViewModels/BillingViewModel.cs:708-718; MainWindow.xaml:348`).
2. **D2-005** `PLACEHOLDER` Upload Items is a file picker only; no import wizard (D652 p2–p8; D653 p2–p7; D654 p2–p5; `Views/ItemManagerView.xaml.cs:600-611`).
3. **D2-003** `SETTING_DEAD` Use Measuring Denomination flag has no billing popup (D659 p3–p4; `Models/Product.cs:130; Views/ItemFormWindow.xaml.cs:49; Views/InvoiceDetailsWindow.xaml:46`).
4. **D2-020** `WRONG_SCREEN` Start Cash Register: opening balance with denominations (D684 p1–p3; `Views/HiddenModuleForms.cs:312-317`).
5. **D2-019** `PLACEHOLDER` Manage Printer Setting (per-document report formats) (D690 p2–p4; `Views/BusinessLocationManagerView.cs:135`).
6. **D2-004** `PARTIAL` Batch Detail is a report, not the Item Batch Manager (D653 p8; D666 p2–p3; `Views/ItemManagerView.xaml:72; Views/ItemManagerView.xaml.cs:428`).
7. **D2-012** `SETTING_DEAD` Phone Number Length is stored but never enforced (D692 p3–p6; `Models/AppSettings.cs:121; Views/SettingsDialogs.cs:730`).
8. **D2-002** `MISSING` Daily Sales Drill Down window is missing (D667 p1–p5; `Views/SetUpPages34.cs (Daily Sales); search "Daily Sales Drill" = none`).
9. **D2-010** `MISSING` Gift card sales and purchase history are missing (D670 p3–p5; `Views/HiddenModuleSpecs.cs (Gift Cards); search "Gift Card Purchase History" = none`).
10. **D2-007** `MISSING` GRN Excel template and Upload Items for GRN are missing (D651 p1–p5; `Views/GrnWindow.xaml(.cs): search "Excel" / "Upload Items for GRN" = none`).
11. **D2-013** `SETTING_DEAD` On-screen numpad setting has no keypad (D664 p2–p3; `Models/AppSettings.cs:116; Views/SettingsDialogs.cs:652; ViewModels/BillingViewModel.cs:866`).
12. **D2-009** `MISSING` Price list export / upload and price-list header fields (D656 p3–p13; `Views/SetUpPages34.cs (Price Lists); search export/upload = none`).
13. **D2-014** `PARTIAL` Alternate barcode field type has no multi-match picker (D665 p2–p6; `Views/SettingsLayouts.cs; search "Alternate UserField" = none`).
14. **D2-015** `PARTIAL` Item manager filter strip differs from the original five filters (D668 p2–p9; D662 p8; `Views/ItemManagerView.xaml:104-110`).
15. **D2-016** `PARTIAL` Item name template cannot be applied to all items (D675 p1–p3; `Views/ItemFormWindow.xaml (Item Name Template)`).
16. **D2-017** `PARTIAL` Collections lack the query-builder definition (D696 p4–p12; `Views/SetUpPages34.cs (Collection List)`).
17. **D2-018** `PLACEHOLDER` Second receipt on a different printer (D680 p4–p5; `Views/BusinessLocationManagerView.cs:153`).
18. **D2-022** `PARTIAL` Edit Login lacks Super User and Allow Multiple Logins (D698 p2–p3; `Views/AccessRightsView.cs`).
19. **D2-006** `PLACEHOLDER` Additional item images: no template and no import (D650 p1–p5; `Views/ItemManagerView.xaml.cs:613-625`).
20. **D2-021** `PARTIAL` Login wrong-password and admin reset wording (D702 p1–p2; D698 p3; `Views/LoginWindow.cs:99-105; Services/LoginService.cs:20-109`).


Deep pass additions (not ranked above): **D2-362** spot-discount limit not enforced (SETTING_DEAD), **D2-363** item-not-found box wording, **D2-364** Pay Now Additional Charges / Additional Tax missing (SETTING_DEAD), **D2-365** admin password start-up prompt.

## Curated rows

**D2-001** `WRONG_SCREEN` · D669 · `NEW_FROM_DOC2` · Wave 1
- Title: Quantity Total link opens a message box, not the quantity drill-down window
- Original: Clicking the Quantity Total link on the billing screen opens "Sales Invoice Quantity Drill Down": Category Tree (Default, browse, Apply), Total Quantity, tree of categories and user-field levels, radios Show Next level / Show Items Under Selected Group, grid Category, Quantity, Total Sales Price, Total Purchase Price, Search, Total Records, Close. Same drill-down in Sales Invoice, Add/View Received Item Entry, View Stock Transfer, Pictorial Billing.
- SmartPOS today: ShowQuantityTotal shows an Information box with quantity per unit, or "There is no item in invoice." when empty.
- Change needed: Open a modal Quantity Drill Down window from the existing link (MainWindow.xaml binding stays; only the command target changes). Reuse the Stock Drill Down tree pattern.
- PDF: D669 p1–p3 · SmartPOS: `ViewModels/BillingViewModel.cs:708-718; MainWindow.xaml:348`

**D2-002** `MISSING` · D667 · `NEW_FROM_DOC2` · Wave 6
- Title: Daily Sales Drill Down window is missing
- Original: Daily Sales toolbar "Daily Sales Drill Down": Business Location, Time Range checkbox (default 12:00AM–11:59PM), From/To (default today), View Details, Total Amount, Category Tree + Apply, tree, Show Next level / Show Items Under Selected Group, grid Category, Sales Quantity, Sales Amount, Return Quantity, Return Amount, Total Amount, Total Quantity; item view toolbar View Sales Invoices, View Sales Returns.
- SmartPOS today: Daily Sales list exists. No drill-down window; "Daily Sales Drill Down", "View Sales Invoices" and "View Sales Returns" are not in source.
- Change needed: Add the drill-down window to the Daily Sales toolbar, reusing StockDrillDownWindow layout.
- PDF: D667 p1–p5 · SmartPOS: `Views/SetUpPages34.cs (Daily Sales); search "Daily Sales Drill" = none`

**D2-003** `SETTING_DEAD` · D659 · `NEW_FROM_DOC2` · Wave 2
- Title: Use Measuring Denomination flag has no billing popup
- Original: Item flag "Use Measuring denomination" auto-ticks "Is Measured at the time of sale". Selecting the item on billing opens "Measuring Denomination": Consider Only Number of Pieces; grid S No., Qty, No of Pieces; OK (F8), Close. Line quantity = sum of Qty × Pieces.
- SmartPOS today: Flag is stored (ItemFlags.UseMeasuringDenomination) and shown on the item form. Billing never opens a denomination popup. Invoice Details "Show Measuring Denomination" tile is disabled.
- Change needed: On adding such an item, open the Measuring Denomination dialog; store the rows on the line; enable the Invoice Details tile.
- PDF: D659 p3–p4 · SmartPOS: `Models/Product.cs:130; Views/ItemFormWindow.xaml.cs:49; Views/InvoiceDetailsWindow.xaml:46`

**D2-004** `PARTIAL` · D653, D666 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Title: Batch Detail is a report, not the Item Batch Manager
- Original: Manage Items "Show Batch Detail" opens "Item Batch Manager": Barcode, Item Name, Search Code, From/To, Apply Creation Date, Show Batches With Zero Stock, Search; grid Total Quantity, Sales Measuring Unit, Batch Number, Expiry Date, Supplier Name, Manufacturing Date; toolbar Update Batch details, View Item Batch Detail, Delete Item Batch Detail (refused once used), Item Batch Sales / Sales Return / Purchase / Purchase Return History; Close.
- SmartPOS today: "Batch Detail" tile shows a read-only report of the item's batches.
- Change needed: Replace with the Item Batch Manager window and its seven actions; Delete must refuse with an Information box when the batch has transactions.
- PDF: D653 p8; D666 p2–p3 · SmartPOS: `Views/ItemManagerView.xaml:72; Views/ItemManagerView.xaml.cs:428`

**D2-005** `PLACEHOLDER` · D652, D653, D654 · `NEW_DETAIL_FROM_DOC2` · Wave 5
- Title: Upload Items is a file picker only; no import wizard
- Original: Upload Items: backup Warning (Yes/No/Cancel) → "Import Data for Items" (Excel 2007 / older / "|" text buttons, help, Select File, Start Import, Do not Create new Suppliers, Do not Create new Godowns/Warehouses, Allow Special Characters in Barcode, Ignore Errors and Import valid records) → "Item Template Wizard" with six templates (Simple, Standard, Complete, with Stock, with Stock and GRN/Received Item Entry, with Batch and Stock) → Information with saved path → two log panes ("Line No: n Item: "x" added successfully") → "Import of … is completed successfully." Stock rows create stock per warehouse; supplier rows create a GRN.
- SmartPOS today: Upload Items opens a file dialog then says import is deferred until the upload parser is built.
- Change needed: Build the import window, template wizard, parser and log panes. Keep the backup warning first.
- PDF: D652 p2–p8; D653 p2–p7; D654 p2–p5 · SmartPOS: `Views/ItemManagerView.xaml.cs:600-611`

**D2-006** `PLACEHOLDER` · D650 · `NEW_FROM_DOC2` · Wave 5
- Title: Additional item images: no template and no import
- Original: Toolbar overflow "Create Template to Upload Additional Images" (BARCODE, IMAGENAME1, IMAGEPATH1, more columns) and "Upload Additional Images" → backup warning → "Additional Item Image Import" (Select File, Start Import, Replace Existing Images, logs).
- SmartPOS today: "Upload Item Pictures" picks files and says picture import is deferred.
- Change needed: Add the template export and the import window with Replace Existing Images.
- PDF: D650 p1–p5 · SmartPOS: `Views/ItemManagerView.xaml.cs:613-625`

**D2-007** `MISSING` · D651 · `NEW_FROM_DOC2` · Wave 4
- Title: GRN Excel template and Upload Items for GRN are missing
- Original: New GRN toolbar "Create Excel Template for GRN" → "Item Template for Received Item Entry" (Simple / with Batch) → "Upload Items for GRN" → "Processing Excel File" log → lines appear in the GRN grid.
- SmartPOS today: No such toolbar actions in the GRN window.
- Change needed: Add both actions to the GRN toolbar.
- PDF: D651 p1–p5 · SmartPOS: `Views/GrnWindow.xaml(.cs): search "Excel" / "Upload Items for GRN" = none`

**D2-008** `MISSING` · D655 · `NEW_DETAIL_FROM_DOC2` · Wave 5
- Title: Labels bulk upload is missing
- Original: Labels manager toolbar "Upload Labels" → backup warning → "Import Data for Item Label List" (BARCODE, LABELNUMBER, WAREHOUSE, COMPANY); blank warehouse → status Not in Hand; log per label.
- SmartPOS today: No Upload Labels action (labels manager already differs: DOC-010).
- Change needed: Add Upload Labels with the import log.
- PDF: D655 p2–p6 · SmartPOS: `search "Upload Labels" = none; see DOC-010`

**D2-009** `MISSING` · D656 · `NEW_DETAIL_FROM_DOC2` · Wave 5
- Title: Price list export / upload and price-list header fields
- Original: Price Lists: Add Item Price List (Price List Name, Use Default Discount %, Use Default Increase %, business-location and customer-group applicability), Export Item Price List (BARCODE, NAME, BASICSALESPRICE, SALESPRICE, MRP, DEFAULTSALESPRICE, DEFAULTMRP, CATEGORYNAME, SEARCHCODE), Upload Item Price List with log.
- SmartPOS today: Price List screen exists; "Export Item Price List", "Upload Item Price List" and "Import Data for Price List" are not in source.
- Change needed: Add export/upload and the applicability fields.
- PDF: D656 p3–p13 · SmartPOS: `Views/SetUpPages34.cs (Price Lists); search export/upload = none`

**D2-010** `MISSING` · D670 · `NEW_FROM_DOC2` · Wave 3
- Title: Gift card sales and purchase history are missing
- Original: Gift Cards toolbar "View Gift Card Sales History" (opens the sale invoice details) and "View Gift Card Purchase History" (Sales Invoice Number, Advance Booking Number, Amount; enabled only when the card was used).
- SmartPOS today: Gift Cards list and filters exist; neither history action is in source.
- Change needed: Add both actions with the enable rule.
- PDF: D670 p3–p5 · SmartPOS: `Views/HiddenModuleSpecs.cs (Gift Cards); search "Gift Card Purchase History" = none`

**D2-011** `PARTIAL` · D660 · `NEW_DETAIL_FROM_DOC2` · Wave 3
- Title: Gift card expiry message wording
- Original: Using an expired card shows Information "Gift Card is expired.you can not use this GiftCard." OK.
- SmartPOS today: Redeem check refuses with "Gift card {number} expired on {date}." Runtime not opened.
- Change needed: Show the refusal in a modal Information box with the original sentence order; keep the date if wanted.
- PDF: D660 p5 · SmartPOS: `Services/StoreData.HiddenModules.cs:79-91`

**D2-012** `SETTING_DEAD` · D692 · `NEW_FROM_DOC2` · Wave 3
- Title: Phone Number Length is stored but never enforced
- Original: Customer mobile compared on the last N digits after removing symbols, on create, edit and Excel import. Errors: "Mobile Number already exists with another customer. Customer might be inactive." / "Failed to Update the Customer. Mobile Number already exists with another customer." "Update Existing Customer Database" runs a progress dialog "Done the Update of Existing Customer Mobile Numbers."
- SmartPOS today: gen.phone_length is saved; no code reads it; the button has no action.
- Change needed: Validate on customer save and import; wire the button.
- PDF: D692 p3–p6 · SmartPOS: `Models/AppSettings.cs:121; Views/SettingsDialogs.cs:730`

**D2-013** `SETTING_DEAD` · D664 · `NEW_FROM_DOC2` · Wave 7
- Title: On-screen numpad setting has no keypad
- Original: General > Application "On Screen Numpad Keyboard" (Show When Keyboard is Not Connected / Always Show / Never Show) opens a Keypad (digits, ".", Backspace, Del, Clear, arrows, Settings, Done) on every amount box; Keypad Settings chooses 1-2-3 or 7-8-9 top.
- SmartPOS today: Setting is stored only. The tool-strip On Screen Keyboard runs Windows osk.exe.
- Change needed: Add a keypad popup for amount boxes driven by gen.numpad.
- PDF: D664 p2–p3 · SmartPOS: `Models/AppSettings.cs:116; Views/SettingsDialogs.cs:652; ViewModels/BillingViewModel.cs:866`

**D2-014** `PARTIAL` · D665 · `NEW_FROM_DOC2` · Wave 2
- Title: Alternate barcode field type has no multi-match picker
- Original: Item user field type "Alternate Barcode" may repeat across items (warning, Yes saves). Scanning it opens "Select Item For Alternate UserField Barcode" (Do not show negative stock; Item Name, Barcode, SalesPrice, MRP, Stock; OK) in billing, GRN, transfer, returns.
- SmartPOS today: Field type appears in settings layouts; no picker window in source.
- Change needed: Add the picker on scan when more than one item matches.
- PDF: D665 p2–p6 · SmartPOS: `Views/SettingsLayouts.cs; search "Alternate UserField" = none`

**D2-015** `PARTIAL` · D662, D668 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Title: Item manager filter strip differs from the original five filters
- Original: Five filter buttons: Show Categories List (Show All, search), Show Filter (checkbox lists per category and user field, Refresh Filters, Unselect All), Show Categories Tree, Show Categories by Level (multi-select), Show Collection List; Show Images, Show Picture View / Show List, Hide/Show Filters.
- SmartPOS today: Filter strip tooltips: Show Items Of Ticked Filters, Filter Items Like The Selected Item, Category Manager, Show All Filter Lists, Collapse Filter Lists. "Picture View" not in source.
- Change needed: Match the five filter modes and Picture View toggle.
- PDF: D668 p2–p9; D662 p8 · SmartPOS: `Views/ItemManagerView.xaml:104-110`

**D2-016** `PARTIAL` · D675 · `NEW_FROM_DOC2` · Wave 4
- Title: Item name template cannot be applied to all items
- Original: "Item Unique name Template" with field list, examples, Apply to all Items → Confirm "This will change all the existing item's unique name. Are you sure, you want to continue ?" → "Change Item Name With Template" (Start Update, success/error panes, "n Completed out of n Successful. n Failed.") → "All Item names are updated successfully."
- SmartPOS today: Item form has an Item Name Template button; the bulk "Change Item Name With Template" window is not in source.
- Change needed: Add Apply to all Items and the bulk update window.
- PDF: D675 p1–p3 · SmartPOS: `Views/ItemFormWindow.xaml (Item Name Template)`

**D2-017** `PARTIAL` · D696, D585 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Title: Collections lack the query-builder definition
- Original: Add Collection Detail: Object Name (Customer/Item), Collection Name, Display Index, Description, image, Show On Website, "Define Collection Definition..." → Field List query builder (object tree, Select Columns, Search Conditions with right-click Create/Edit/Operators/Copy/Paste/Remove/Clear, Secondary Join, GroupBy, Having) → Create Search Condition (field, operator, value, Select Value From LookUp List).
- SmartPOS today: Collection List exists in Set-Up page code; "Define Collection" and the condition builder are not in source.
- Change needed: Build a simplified condition builder (field, operator, value) for item collections; keep the original captions.
- PDF: D696 p4–p12 · SmartPOS: `Views/SetUpPages34.cs (Collection List)`

**D2-018** `PLACEHOLDER` · D680 · `ALREADY_KNOWN` · Wave 7
- Title: Second receipt on a different printer
- Original: Edit Business Location > Additional Receipt Settings: Print second receipt on different printer, Ask to print every time, Second Receipt Printer, Second Receipt Print Format, Number of second receipts to print, Additional Receipt Printers. Kitchen copy prints with the invoice.
- SmartPOS today: Fields exist; "Additional Receipt Printers is not built yet."; printing the second copy not confirmed.
- Change needed: Print the second copy on save; build Additional Receipt Printers.
- PDF: D680 p4–p5 · SmartPOS: `Views/BusinessLocationManagerView.cs:153`

**D2-019** `PLACEHOLDER` · D690 · `ALREADY_KNOWN` · Wave 7
- Title: Manage Printer Setting (per-document report formats)
- Original: Printer Setting browse → Manage Printer Setting: profiles (Default_Laser, Default_Text read-only), Document Type → Report Format grid, Add/Edit/Delete/Clone, Show All Business Location, Edit Report Format, Copy Selected To, Copy All To, Clear Report Format; system profiles cannot be edited or deleted.
- SmartPOS today: "Invoice Printer Settings is not built yet." (DOC-025).
- Change needed: Build the profile manager with read-only system profiles.
- PDF: D690 p2–p4 · SmartPOS: `Views/BusinessLocationManagerView.cs:135`

**D2-020** `WRONG_SCREEN` · D684 · `ALREADY_KNOWN` · Wave 1
- Title: Start Cash Register: opening balance with denominations
- Original: Billing tool-strip Start Cash Register → "Start Cash Register": Cash Register, Add Opening Balance, "Select Denomination :" link with summary like 100(2); 50(2); Save, Cancel. Needs a Master Cash Register; amount is a cash transfer from the master register.
- SmartPOS today: "Start Cash Register Session" form (Cash Register, Employee, Session Opening Amount, Add Session Opening Amount To Cash Register, Note) — DOC-005.
- Change needed: Match the original dialog and denomination link; post the transfer from the master register.
- PDF: D684 p1–p3 · SmartPOS: `Views/HiddenModuleForms.cs:312-317`

**D2-021** `PARTIAL` · D702, D698, D699 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Title: Login wrong-password and admin reset wording
- Original: Wrong password: Error "Invalid Password. Password is case sensitive please check upper/lower casing of your password while typing." (Send Error to Support Team..., Close). Repeat → question "Did you forget your password ?" Yes/No → "Reset Password" dialog (reset by licence key) → Success. Start-up: question "We suggest you to change the password for HDAdmin. Do you want to change it now?" Yes/No → Password Change (Password, Re-Type Password, Show Password, Save, Cancel); setting "Warn To Change HDAdmin Password".
- SmartPOS today: Error "The password is not correct." then Confirm "Reset the Admin password with the recovery code?"; start-up shows Info "Please change the Admin password." with OK only.
- Change needed: Keep SmartPOS recovery code (no vendor licence), but match the two-step question flow, the case-sensitive wording, the Yes/No change prompt, Show Password, and honour the warn setting.
- PDF: D702 p1–p2; D698 p3 · SmartPOS: `Views/LoginWindow.cs:99-105; Services/LoginService.cs:20-109`

**D2-022** `PARTIAL` · D698 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Title: Edit Login lacks Super User and Allow Multiple Logins
- Original: Edit Login: Login Id, Password, Re-Type Password, Active, Super User, Allowed on Any Computer, Allow Multiple Logins, Allow All Functions By Default, Save, Cancel. Access Rights right-click: Evaluate Access Rights, List Functionality Access, Properties..., Copy.
- SmartPOS today: "Super User" and "Allow Multiple Logins" not in source.
- Change needed: Add the two flags and the right-click menu.
- PDF: D698 p2–p3 · SmartPOS: `Views/AccessRightsView.cs`

**D2-023** `PARTIAL` · D671 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Title: Stock Drill Down details
- Original: Warehouse browse, Show Only Inactive Items, Show Inactive Items also, Show Zero Stock Also, Show Purchase Price, As on Date + time + Apply Date, level summary (Quantity, Sales Price, Purchase Price, Difference in Price), "Loading Stock values , please wait ..." box, toolbar Stock Correction, Stock Correction for Dump Items, Show Stock, Manage Items, Edit Item, View Item.
- SmartPOS today: StockDrillDownWindow exists; other category trees and some tool tiles say not built yet; "Stock Correction for Dump" and the loading box are not in source.
- Change needed: Fill the missing toggles and tiles.
- PDF: D671 p2–p9 · SmartPOS: `Views/StockDrillDownWindow.xaml.cs:78,274`

**D2-024** `UNVERIFIED` · D673 · `NEW_DETAIL_FROM_DOC2` · Wave 3
- Title: Waive penalty in Receive Payment
- Original: Invoice Info grid has Penalty Amount, Actual Penalty Amount, Adjusted Penalty Amount; entering 0 in both waives the penalty.
- SmartPOS today: Receive Payment grid has the penalty columns. Not opened.
- Change needed: Open and confirm 0 waives the penalty in totals.
- PDF: D673 p3 · SmartPOS: `Views/ReceivePaymentWindow.xaml`

**D2-025** `UNVERIFIED` · D674 · `ALREADY_KNOWN` · Wave 2
- Title: Goods Delivered unticked gives Not Delivered status
- Original: Pay Now "Goods Delivered" ticked by default; unticked saves the invoice as Not Delivered in Manage Sales Invoice.
- SmartPOS today: Checkbox and status filter exist. Not opened.
- Change needed: Open and confirm the status.
- PDF: D674 p2–p3 · SmartPOS: `Views/PayNowWindow.xaml; Views/SalesInvoiceManagerWindow.xaml`

**D2-026** `UNVERIFIED` · D657 · `ALREADY_KNOWN` · Wave 2
- Title: Store credit tender in Pay Now
- Original: Customer must be chosen; Store Credit tab shows Available and Used Amount (Alt+A, Ctrl+P); partial use then other tender.
- SmartPOS today: Store Credit tab exists in PaymentTabs.xaml. Not opened.
- Change needed: Open and confirm refusal when no customer.
- PDF: D657 p2–p3 · SmartPOS: `Views/PaymentTabs.xaml`

**D2-027** `PLACEHOLDER` · D658 · `ALREADY_KNOWN` · Wave 3
- Title: Make Payment credit notes
- Original: Credit Notes tab → Supplier Credit Note Manager (Location Name, Number, Date, Supplier, Total Amount, Available Amount, OK, Close); Use Amount; FA: supplier SCN credited, supplier debited.
- SmartPOS today: Credit Notes tab says not built yet (DOC-021).
- Change needed: Build the picker and posting.
- PDF: D658 p2–p4 · SmartPOS: `Views/MakePaymentsView.cs:379,606`

**D2-028** `PLACEHOLDER` · D695 · `ALREADY_KNOWN` · Wave 4
- Title: GRN against purchase order (Held PO status)
- Original: Receive Items with existing Purchase Order → Select PO → Add All Items (Ordered Quantity column) → Hold makes PO status HELD.
- SmartPOS today: "Receiving items with an existing purchase order is not built yet." (DOC-003).
- Change needed: Build PO receiving and status sync.
- PDF: D695 p2–p5 · SmartPOS: `Views/GrnWindow.xaml.cs:429`

**D2-029** `PARTIAL` · D676, D672 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Title: GRN tax: invoice-level purchase tax and tax definition view
- Original: GST tab "Use Invoice Level Tax" (restart prompt) adds Place of Supply, In State / Out State and "Tax for All Items" → Purchase Tax Manager (Apply To Selected Items / Apply To Complete GRN); adding an item first: "Please select the purchase level tax."; mismatch question about Out State GRN. Show Tax Structure Details → Show Tax Definition → View Tax Definition / View Tax Structure Detail.
- SmartPOS today: Tax definition windows exist (used from Invoice Details). Invoice-level purchase tax is not in source.
- Change needed: Low priority for Sri Lanka; add GRN "Show Tax Structure Details" tile reusing TaxDefinitionWindow first.
- PDF: D676 p4–p11; D672 p3–p5 · SmartPOS: `Views/TaxDefinitionWindow.xaml; search "Purchase Tax Manager" = none`

**D2-030** `MISSING` · D691, D686, D687, D703, D704 · `NEW_FROM_DOC2` · Wave 9
- Title: Disconnected (offline) client mode
- Original: Disconnected Terminal title and colour, Set-Up hidden, limited tenders and documents, toolbar Work as Online Client / Sync Data to Server / Advanced Disconnected Sync; login locked to last user and register ("You cannot change cash register in disconnected terminal mode…").
- SmartPOS today: No disconnected mode in source.
- Change needed: Only if SmartPOS adds client-server. Otherwise OUT_OF_APP_SCOPE.
- PDF: D691 p1–p3; D687 p1; D704 p1–p5 · SmartPOS: `search "Disconnected" = none`

**D2-031** `HARDWARE_DEPENDENT` · D678 · `NEW_FROM_DOC2` · Wave 9
- Title: Card terminal integration (waiting modal, void sale)
- Original: Card tab Save shows "Credit Card Payment — Waiting for Credit Card Device. Please check the instructions on your card processing device..."; slip saved; Credit Card Transaction Detail; Sales Return refund to card only when fully card-paid ("Void Transaction — Waiting for Response, Please wait....").
- SmartPOS today: Credit Card Transaction Detail window exists; no device modal.
- Change needed: Only with a supported terminal.
- PDF: D678 p2–p11 · SmartPOS: `Views/CreditCardTransactionDetailWindow.cs`

**D2-032** `OUT_OF_APP_SCOPE` · D682, D683, D688 · `NEW_FROM_DOC2` · Wave 9
- Title: SQL Server maintenance (log, rebuild index, auto-close)
- Original: Technical Settings > Database: Keep Database Log, Keep Delete Action Log, CleanUp Logs, Reduce Database Size, Database File Folder, Temporary Folder for Backup, Auto Rebuild Index every n days, Rebuild Indexes Now.
- SmartPOS today: Settings layout shows "Rebuild Index"; note says database tools are not built yet.
- Change needed: Decide whether SmartPOS needs any of these; else hide.
- PDF: D682 p2 · SmartPOS: `Views/SettingsDialogs.cs:625; Views/SettingsLayouts.cs`

**D2-033** `HARDWARE_DEPENDENT` · D694 · `NEW_FROM_DOC2` · Wave 9
- Title: SMS dongle settings
- Original: Send Sms Setting: SMS device attached, Serial port, Bits per second, Data bits, Parity, Stop bits, Check for Sms every n Seconds, out-queue expiry, resend count, in-SMS expiry; Error "There is no SMS device attached to the specified serial port "COM5"".
- SmartPOS today: Sending SMS is not built yet.
- Change needed: Only with SMS hardware or gateway.
- PDF: D694 p2–p5 · SmartPOS: `Views/SetUpListSpecs.cs:315`

**D2-034** `UNVERIFIED` · OLD1 · `NEW_DETAIL_FROM_DOC2` · Wave 3
- Title: Loyalty points check and redeem refusal text
- Original: Redeem Loyalty Points refusal: Information '"<name>" only has "<n>" points, Minimum points that can be redeem are "<m>". You cannot redeem any points at this time.'; Redeem screen fields; billing Customer link opens Customer Details with Loyalty Point Balance and Redeem Loyalty Points (F8).
- SmartPOS today: Redeem Loyalty Points and Minimum Loyalty Points exist in code; exact refusal text not found.
- Change needed: Open and compare the refusal text and Customer Details popup.
- PDF: OLD1 p2–p3 · SmartPOS: `Views/CustomerManagerView.cs; Views/HiddenModuleForms.cs`

## Deep pass rows (added 20 December 2026)

Found by the zoomed re-read of D563–D704 and OLD1 and checked in SmartPOS source at 252dd46. Not opened in either live app.

**D2-362** `SETTING_DEAD` · D573 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Title: Employee spot-discount limit is stored but never enforced
- Original: Add New Employee → Spot Discount at Invoice: "Has Limited Spot Discount Authority" enables "Maximum Spot Discount" (%). When that login opens Spot Discount Details and presses OK with a larger percentage, the dialog first recalculates the amounts, then shows Information 'You cannot give spot discount more than "2" percentage.' OK, and the discount is not applied.
- SmartPOS today: The employee form saves HasLimitedSpotDiscount and MaximumSpotDiscountPercent, but AddSpotDiscount only checks the "Sales Invoice - Spot Discount" access right; no code reads the limit, so any percentage is accepted.
- Change needed: On Spot Discount OK, look up the logged-in employee; if the limit is on and the invoice or item discount percentage (amount converted to % of the line or invoice before tax, per the Apply Before/After Tax choice) is above it, show the Information box with the exact wording and keep the dialog open.
- PDF: D573 p2–p7 (deep pass: Spot Discount Details read at full size) · SmartPOS: `Views/EmployeeManagerView.cs:214-238`; `ViewModels/BillingViewModel.cs:651-680`; `Views/SpotDiscountWindow.xaml.cs:57-67`

**D2-363** `PARTIAL` · D581 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Title: Item-not-found box wording and button differ from the original
- Original: Live check 2026-12-21 on this install, with "Warn when item not found on POS Main" on: unknown barcode opens Information `Item not found with barcode "<code>". Do you want to add this item ?` with Yes / No. The help-PDF reading (title "Item Not Found.", text 'Item "<code>" not found!', OK (F8)) does not match this installed original. The live original wins.
- SmartPOS today: Live check 2026-12-21, warn setting on: Information `Item with barcode "<code>" not found.` with OK. No Yes/No add prompt.
- Change needed: Match the live original box: Information, `Item not found with barcode "<code>". Do you want to add this item ?`, Yes / No. Keep SmartPOS branding. Do not copy the PDF-only "Item Not Found." / OK (F8) wording unless a later live original shows that box.
- PDF: D581 p3–p4 (deep pass) · SmartPOS: `ViewModels/BillingViewModel.cs:345-361`, `ViewModels/BillingViewModel.cs:570-573`, `ViewModels/BillingViewModel.cs:1388-1393`

**D2-364** `SETTING_DEAD` · D612, D657 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Title: Pay Now has no Additional Charges or Additional Tax block although the settings exist
- Original: With Invoice Settings "Apply Additional Charges" / "Apply Additional Tax" on, Pay Now shows a group "Additional Charges" (Freight, Packing) at the top right, an "Additional Tax :" picker with "Apply on basic", "Additional Tax Amount", and a large "Final Total :" beside Total Before roundoff / Round Off Amount; Sales Invoice Details then shows Freight Charge Amount and Packing Charge Amount.
- SmartPOS today: Invoice Settings shows the two checkboxes and Default Additional Tax (keys inv.additional_charges, inv.additional_tax), but no code outside the settings screens reads them; PayNowWindow has no Freight, Packing or Additional Tax fields.
- Change needed: Add the Additional Charges group and Additional Tax row to Pay Now when the settings are on; include them in Final Total, save them on the invoice and show them in Sales Invoice Details.
- PDF: D612 p8–p9; D657 p2 (deep pass) · SmartPOS: `Views/SettingsDialogs.cs:486-488`; `Views/PayNowWindow.xaml:120-160`

**D2-365** `PARTIAL` · D698 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Title: Admin password start-up prompt is a plain notice, not the Yes/No change flow
- Original: With "Warn To Change HDAdmin Password" on, after the admin logs in a box titled "Password change" asks 'We suggest you to change the password for <admin>. Do you want to change it now?' Yes / No; Yes opens "Password Change" (Login Id text, Password, Re-Type Password, Show Password, Save, Cancel).
- SmartPOS today: AfterSuccessfulLogin shows Information 'Please change the Admin password.' with OK only; nothing opens.
- Change needed: Replace the notice with the Yes/No question and, on Yes, open a Password Change dialog for the admin login.
- PDF: D698 p3 (deep pass) · SmartPOS: `Services/LoginService.cs:73-81`

## Deep pass: more detail for existing rows

Exact captions and layouts the zoomed re-read added to rows above. Statuses of these rows did not change. Full text is in the "Deep pass" block of each guide in `reports/reference-docs2-extract/findings/cbatch_66.md` to `cbatch_83.md`.

- **D2-001** (D669, OLD1): Exact window: title "Sales Invoice Quantity Drill Down"; top row "Category Tree : [Default] […] [Apply]" and "Total Quantity : 8.00" in green; left tree (All → categories → user-field levels); radios Show Next level / Show Items Under Selected Group; search + Search + "!" + "->"; columns Category, Quantity, Total Sales Price, Total Purchase Price; "Total Records : n"; green Close. It works on the unsaved invoice lines. In the 2015 build (OLD1) Quantity Total is plain text; the link is 2016+.
- **D2-002** (D667): Exact toolbar (View Sales Invoices, View Sales Returns, Daily Sales Drill Down with that tooltip), breadcrumb caption above the radios, group columns <level>, Sales Quantity, Sales Amount, Return Quantity, Return Amount, Total Amount, Total Quantity; Total Amount recalculates per node.
- **D2-003** (D659): Measuring Denomination popup: checkbox "Consider Only Number of Pieces"; grid S No., Qty, No of Pieces (both editable, light blue), a blank row always kept at the bottom; OK (F8), Close. Add New Item: "Use Measuring denomination" sits beside "Is Measured at the time of sale" in orange.
- **D2-004** (D641, D666): Item Batch Manager toolbar: Update Batch Detail (first), View, Delete, sales and purchase history (cart icons), GRN / supplier (van icons). Update Batch Detail dialog has "Current Item Batch Detail" and "New  Batch Detail" groups; confirm 'Are you sure, you want to convert batch "<old>" into batch "<new>"?' Bulk-change Warning has Yes / No / Cancel.
- **D2-005** (D642, D644, D652, D653, D654): Import Data for Items: two-line header text, four template links (Excel 2007+, older Excel, help "?", '|' text), Select File + … + Start Import, options Do not Create new Suppliers / Do not Create new Warehouses (2015: one combined box) / Allow Special Characters in Barcode / Ignore Errors and Import valid records (In case of errors Stock will not be created.), two log panes; progress box "Validating Data" ('Validating Line Number n...') with Cancel; completion box "Import". Template wizard names and column lists are in cbatch_77.
- **D2-006** (D650): Template file ItemListForAdditionalImageUpload.XLSX with header BARCODE, IMAGENAME1, IMAGEPATH1 and the hint cell 'ADD ADDITIONAL COLUMN FOR MORE IMAGES'; import window has only Select File, Start Import and "Replace Existing Images"; both buttons sit in the Items toolbar overflow (▼).
- **D2-007** (D651): Template dialog "Item Template for Received Item Entry" with Simple Item Template and ItemTemplate with Batch (exact column lists in cbatch_77); file ItemListForGRN.XLSX, a timestamped copy is made when it exists; New GRN footer buttons Clone, Hold, Save In Draft (Ctrl+S), Save & Print (F5), Save (F8), Cancel.
- **D2-008** (D655): Labels manager columns Label Number, Barcode, Name, Warehouse Name, Label Creation Date (newest first), Status, Search Code, Invoice Number; date-time range greyed until Apply Date Range; Upload Labels is the last toolbar icon; template LabelList.XLSX.
- **D2-009** (D656): Price Lists right toolbar Add, Remove, Export Item Price List, Upload Item Price List; Add Item Price List groups Default Price (Use Default Discount %, Use Default Increase %), Select Business Location, Select Customer Group (radios + checked lists + "Customer Group..."); export sheet ItemPriceList columns BARCODE, NAME, BASICSALESPRICE, SALESPRICE, MRP, DEFAULTSALESPRICE, DEFAULTMRP, CATEGORYNAME, SEARCHCODE.
- **D2-010** (D660, D670): Manage Gift Card radios in two rows; columns incl. Has Gift Card Expiry, Gift Card Expiry Date, Is Locked, Lock Date; Gift Card Purchase History window: Sales Invoice Number, Advance Booking Number, Amount, single Cancel.
- **D2-011** (D660): Add New Item: Gift Card Value and Has Expiry on the gift-card row, Expiry Days enabled only with Has Expiry; Gift Card Number window after the sale (Generate Code button per row, Print Gift Card, OK(F8)).
- **D2-012** (D692): Exact refusals: 'Failed to Update the Customer. Mobile Number already exists with another customer.' (Error box with Send Error to Support Team... / Close); import error blocks in red; "Updating Customer" progress window for Update Existing Customer Database.
- **D2-013** (D664): Keypad window: display box, 3×3 digits (layout per setting), wide 0 and ".", right column Backspace, Del / Clear, "<-" / "->", Settings, tall Done; "Keypad Settings": Layout (1-2-3 top / 7-8-9 top, drawn as digit grids) and Show (three radios), OK / Cancel; opens when an amount box is clicked.
- **D2-014** (D665): Alternate Barcode field type hides "Use In Category Tree" and "Display as Filter"; the duplicate-EAN warning and the multi-match picker screenshots are black inside the PDF, so their exact look is still unknown (text reading stands).
- **D2-015** (D668, D662): Five strip icons with exact colours (lime list, teal funnel, orange tree, lime double funnel, cream four-arrows); filter mode adds Refresh Filters / clear and one checked list per field (ANDed); items strip Hide Filters / Show Picture View (tiles, Size combo, Show List).
- **D2-016** (D675): Item Unique name Template dialog text, field list and three worked examples; "Apply to all Items" confirm; "Change Item Name With Template" log window and final Information.
- **D2-017** (D696): Collections panes Object Type / Collection List; Add Collection Detail (Object Name default Customer); Field List query builder (all objects, Primary/Secondary/Dynamic Objects, Select Columns, Search Conditions, Secondary Join, GroupBy, Having) and Create Search Condition (field path, Operator, Value, Select Value From LookUp List).
- **D2-018** (D680): Second Receipt Printer is a drop-down of Windows printers; Ask to print every time; Number of second receipts; "Additional Receipt Printers" button; per business location.
- **D2-019** (D565, D602, D603, D690): Exact toolbars of both panes; a new profile starts with empty formats; system profiles refuse edits ('You cannot modify report format in System Printer Setting. Do you want to create new setting for current business location ?' Yes/No); Edit Report Format and Select Printer Setting dialogs; the right search box accepts 'DocumentType|<value>'.
- **D2-020** (D684, D704): Start Cash Register dialog: Cash Register text, Add Opening Balance, link "Select Denomination :" followed by the notes as text "100(2); 50(2); …", Save / Cancel. The button is not on the default toolbar; it is added through Manage Tool Strip Button (list of optional buttons recorded in cbatch_81/83).
- **D2-021** (D702, D698): Exact wrong-password box: "Error" — "Invalid Password. Password is case sensitive please check upper/lower casing of your password while typing." with "Send Error to Support Team..." and "Close" (SmartPOS: "The password is not correct."). See also new row D2-365 for the admin start-up prompt.
- **D2-022** (D698): Edit Login two-column checkbox layout; Super User and Allow All Functions By Default ticked and greyed for the built-in admin; Allow Multiple Logins caption in red.
- **D2-023** (D671): Summary box (Quantity, Sales Price, * Purchase Price, Difference in Price) with Show Purchase Price; "As on Date" date + time + Apply Date; group grid <level>, Total Quantity, Stock Value With Sales Price; "Loading Stock Values" box on each node click; six toolbar icons.
- **D2-024** (D673): Waive = type 0.00 into Actual Penalty Amount and Adjusted Penalty Amount (cells turn yellow); ticking a row fills Adjusted Amount and Adjusted Penalty.
- **D2-025** (D674): Goods Delivered checkbox sits at the bottom left of Pay Now beside Print Delivery Challan, ticked by default.
- **D2-027** (D658): Credit Notes tab grid Date, Number, Available Amount, Use Amount; counters Total Applied Amount, No of Selected SCN; Add / Remove; picker "Supplier Credit Note Manager"; summary line "Credit Note :".
- **D2-028** (D646): Edit GRN on an unpaid GRN greys everything except Supplier Invoice Number, Supplier Invoice Date and GST Purchase Category.
- **D2-029** (D672, D676): Show Tax Definition / View Tax Definition / View Tax Structure Detail exact layouts; Purchase Tax Manager (Remove Tax, Apply To Selected Items, Apply To Complete GRN) and 'Please select the purchase level tax.' Information.
- **D2-034** (OLD1): Redeem Loyalty Points exact labels and refusal wording; Customer Details window from the billing Customer link (two columns, Customer Purchase History, Redeem Loyalty Points (F8)).
- **D2-316** (D574): Original refusal is modal: window "Negative Stock Warning Message", single OK, item not added (login without Accept Negative Stock). SmartPOS shows a status-bar text and adds the line (`ViewModels/BillingViewModel.cs:483-484`).
- **D2-335** (D604): The currency symbol is drawn small at the left edge inside the Total and Discount boxes while the amount stays right-aligned; both Symbol Postion radios default to Right; Restart? wording recorded.

## Generated rows by area

### Offline / sync

**D2-035** `MISSING` · D013 · `NEW_FROM_DOC2` · Wave 9
- Original: Checklist for Software Performance issue — screens and captions in `cbatch_01.md` (3 pages).
- SmartPOS today: Source match 0/7 captions; missing: Administrative Tools Event Viewer; Mostly OUT_OF_APP_SCOPE OS/SQL. In-app; System Firewall; Task Scheduler. Source search found: nothing.
- Change needed: build or align: Administrative Tools Event Viewer; Mostly OUT_OF_APP_SCOPE OS/SQL. In-app; System Firewall; Task Scheduler; Virus Protection/Antivirus; Windows Task Manager.
- PDF: D013 p1–p3 · SmartPOS: no source match (search notes: findings captions)

**D2-036** `PARTIAL` · D015 · `NEW_DETAIL_FROM_DOC2` · Wave 9
- Original: Cloud  Offline Settings — screens and captions in `cbatch_01.md` (5 pages).
- SmartPOS today: Source match 3/9 captions; missing: Cloud Offline Settings; Edit Cash Register Cash Register; Save Interval. Apply; Work As Disconnected Terminal. Source search found: Cash Register; Cash Register Prefix; Sales Return.
- Change needed: build or align: Cloud Offline Settings; Edit Cash Register Cash Register; Save Interval. Apply; Work As Disconnected Terminal; Work as Disconnected Client; Work as Online/Offline Terminal.
- PDF: D015 p1–p5 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

### Login / access

**D2-037** `MISSING` · D393 · `ALREADY_KNOWN` · Wave 1
- Original: How to easily select the functionality to assign access rights — screens and captions in `cbatch_16.md` (3 pages).
- SmartPOS today: Old PDF 122 · DOC-069: Functionality-name copy shortcut not found.. Source search found: Composite Sales Return.
- Change needed: build or align: —.
- PDF: D393 p1–p3 · SmartPOS: `Themes/Theme.xaml`, `ViewModels/SalesReturnViewModel.cs`

**D2-038** `PARTIAL` · D422 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to export and import Access Rights in HDPOS smart — screens and captions in `cbatch_18.md` (8 pages).
- SmartPOS today: Source match 6/11 captions; missing: Accounts POSMain - Set Up; Imports Login Groups; Select Access Rights Template; Select Access Rights Template file ACCESSRIGHTS.HDART. Source search found: Access Rights Template; Computer Groups; Export Access Rights Data; Export Access Rights Template; Functionality Groups.
- Change needed: build or align: Accounts POSMain - Set Up; Imports Login Groups; Select Access Rights Template; Select Access Rights Template file ACCESSRIGHTS.HDART; Title on PDF.
- PDF: D422 p1–p8 · SmartPOS: `Views/AccessRightsView.cs`

**D2-039** `PARTIAL` · D468 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to keep same layout of Set-Up screen for all users — screens and captions in `cbatch_24.md` (5 pages).
- SmartPOS today: Source match 39/56 captions; missing: C.R Session; Close Database; Copy. Reset to Factory Defaults. Save; Estimate Group. Source search found: Access Rights; Advance Booking; Balance Sheet; Bank Account; Bank Branch.
- Change needed: build or align: C.R Session; Close Database; Copy. Reset to Factory Defaults. Save; Estimate Group; Exchange. Grid columns Employee Code; Login HDAdmin.
- PDF: D468 p1–p5 · SmartPOS: `Models/SetUpModule.cs`, `Models/ToolStripCatalogue.cs`

**D2-040** `MISSING` · D513 · `ALREADY_KNOWN` · Wave 1
- Original: How to manage logins for multiple companies — screens and captions in `cbatch_34.md` (6 pages).
- SmartPOS today: Old PDF 155 · DOC-069: Multi-company login picker not built.. Source search found: AMC Managem; Access Requests; CR Sessions; Cash Register; Company Name.
- Change needed: build or align: Company List; Current Login List; Current Login List For Company empty; HDS Fashion Store; John. Password; Login HDAdmin.
- PDF: D513 p1–p6 · SmartPOS: `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs`

### Restaurant / KOT / dining

**D2-041** `PARTIAL` · D012 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: Check KOT details of sales invoice(S) in HDPOS Smart — screens and captions in `parent_manuals.md` (5 pages).
- SmartPOS today: Source match 10/21 captions; missing: Advance Booking Number/Date; Amount. Print; Estimate Number/Date; Invoice Date. Close. Source search found: Business Location; Inv Number; Invoice Date; Invoice Number; Invoice Reference Number.
- Change needed: build or align: Advance Booking Number/Date; Amount. Print; Estimate Number/Date; Invoice Date. Close; KOT Details; KOT Manager.
- PDF: D012 p1–p5 · SmartPOS: `Views/SalesInvoiceManagerWindow.xaml`, `Themes/Theme.xaml`

**D2-042** `PARTIAL` · D290 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create invoice for incremental time_ — screens and captions in `cbatch_10.md` (5 pages).
- SmartPOS today: Source match 6/13 captions; missing: Add Time Token Details; Time Taken; Token End Time; Token Start Date. Source search found: Business Location; Cash Register; Created By; Document Number; Document Number and Date.
- Change needed: build or align: Add Time Token Details; Time Taken; Token End Time; Token Start Date; Token Start Time; Token Type Incremental.
- PDF: D290 p1–p5 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-043** `MISSING` · D308 · `NEW_FROM_DOC2` · Wave 8
- Original: How to create time token for fixed unit time_ — screens and captions in `cbatch_11.md` (5 pages).
- SmartPOS today: Source match 2/7 captions; missing: Send Email to Business Location; Send Notification; Send Notification Before Minutes; Send SMS to Business Location. Source search found: Send Email to Customer; Send SMS to Customer.
- Change needed: build or align: Send Email to Business Location; Send Notification; Send Notification Before Minutes; Send SMS to Business Location; Time Token Definition Detail.
- PDF: D308 p1–p5 · SmartPOS: `Views/ReceivePaymentWindow.xaml`, `Views/PayNowWindow.xaml`

**D2-044** `PARTIAL` · D526 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to print kitchen order token in pictorial billing — screens and captions in `cbatch_39.md` (4 pages).
- SmartPOS today: Source match 34/54 captions; missing: Add Photo; Close Additional Receipt Printer Manager; Display By Default; Email Setting Default. Source search found: About Us; Additional Receipt Settings; Business Location; CST No; Cancel Invoice.
- Change needed: build or align: Add Photo; Close Additional Receipt Printer Manager; Display By Default; Email Setting Default; Enable Email checked. Additional Receipt Settings; From Main Screen.
- PDF: D526 p1–p4 · SmartPOS: `Views/BusinessLocationManagerView.cs`, `ViewModels/BillingViewModel.cs`

**D2-045** `PARTIAL` · D527 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to print KOTs for an incomplete or held invoice in HDPOS smart — screens and captions in `parent_manuals.md` (10 pages).
- SmartPOS today: Source match 4/12 captions; missing: Business Location Additional Receipt Printer Settings; Create As Order Token; Force Reload Invoice; Location Additional Receipt Printer Settings. Source search found: Hold Invoice; Pick Held Invoice; Print Invoice; Total Items.
- Change needed: build or align: Business Location Additional Receipt Printer Settings; Create As Order Token; Force Reload Invoice; Location Additional Receipt Printer Settings; Print On Save; Print With Advance Booking.
- PDF: D527 p1–p10 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-046** `PARTIAL` · D530 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to Print Token in pictorial billing — screens and captions in `cbatch_41.md` (7 pages).
- SmartPOS today: Source match 49/78 captions; missing: Additional Receipt Print Format; Additional Receipt Sms Format blank; Additional Receipts Printer Manager; Barcode Pri... Bottom crop. Source search found: About Us; Access Rig; Additional Receipt Printer; Additional Receipt Settings; Backup Database.
- Change needed: build or align: Additional Receipt Print Format; Additional Receipt Sms Format blank; Additional Receipts Printer Manager; Barcode Pri... Bottom crop; Britannia Fruit Bread; Britannia Whole Wheat Bread.
- PDF: D530 p1–p7 · SmartPOS: `Views/BusinessLocationManagerView.cs`, `Themes/Theme.xaml`

**D2-047** `PARTIAL` · D563 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to reserve a table for a customer — screens and captions in `cbatch_66.md` (7 pages).
- SmartPOS today: Source match 44/66 captions; missing: Add New Customer form; Add New Table; Anniversary Date + Clear; Birth Date + Clear. Source search found: About Us; Backup Database; Billing Address tabs; Business Location; Choose.
- Change needed: build or align: Add New Customer form; Add New Table; Anniversary Date + Clear; Birth Date + Clear; C.R Session; Close Database.
- PDF: D563 p1–p7 · SmartPOS: `Views/CustomerManagerView.cs`, `Views/HiddenModuleSpecs.cs`

**D2-048** `MISSING` · D614 · `NEW_FROM_DOC2` · Wave 8
- Original: How to split kitchen order token (KOT) as per serving counter in HDPOS smart — screens and captions in `parent_manuals.md` (8 pages).
- SmartPOS today: Source match 0/10 captions; missing: Add New Printer Setting; Add Printer; Additional Receipt Printer Manager; Collection Name to Update. Source search found: nothing.
- Change needed: build or align: Add New Printer Setting; Add Printer; Additional Receipt Printer Manager; Collection Name to Update; Create New Collection; For Natural Collection.
- PDF: D614 p1–p8 · SmartPOS: no source match (search notes: findings captions)

### Salon / garments / packages / service

**D2-049** `PARTIAL` · D118 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to add repeating appointment — screens and captions in `cbatch_04.md` (16 pages).
- SmartPOS today: Source match 3/9 captions; missing: Appointment Details; Appointment Manager; Dates Generator; On Week Days. Source search found: Customer; Select All; Supplier.
- Change needed: build or align: Appointment Details; Appointment Manager; Dates Generator; On Week Days; Repeat every Days; Select All Dates. Generate Dates.
- PDF: D118 p1–p16 · SmartPOS: `Themes/Theme.xaml`, `MainWindow.xaml`

**D2-050** `PARTIAL` · D154 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to cancel a package — screens and captions in `cbatch_06.md` (3 pages).
- SmartPOS today: Source match 2/6 captions; missing: Manage Sold Packages; Packages. Manage Package Definition; Sold Packages Manager; Status becomes Cancelled. Source search found: Issued; Sold Package.
- Change needed: build or align: Manage Sold Packages; Packages. Manage Package Definition; Sold Packages Manager; Status becomes Cancelled.
- PDF: D154 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Models/Customer.cs`

**D2-051** `MISSING` · D196 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to check availability of Appointment user fields — screens and captions in `cbatch_07.md` (8 pages).
- SmartPOS today: Source match 1/5 captions; missing: Appointment Fields. Add Appointment User Field; Field Name Room Number; Field Type Drop-down Value; No. Room Number populated. Save. Source search found: Display Index.
- Change needed: build or align: Appointment Fields. Add Appointment User Field; Field Name Room Number; Field Type Drop-down Value; No. Room Number populated. Save.
- PDF: D196 p1–p8 · SmartPOS: `Views/CategoryManagerWindow.xaml.cs`, `Views/SetUpListSpecs.cs`

**D2-052** `PARTIAL` · D209 · `NEW_FROM_DOC2` · Wave 8
- Original: How to check the availability  of an employee for an appointment — screens and captions in `cbatch_08.md` (4 pages).
- SmartPOS today: Source match 4/7 captions; missing: Appointment Availability; Appointment Manager; Check Availability. Close. Source search found: End Date; End Time; Start Date; Start Time.
- Change needed: build or align: Appointment Availability; Appointment Manager; Check Availability. Close.
- PDF: D209 p1–p4 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/HiddenModuleSpecs.cs`

**D2-053** `PARTIAL` · D289 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create GRN with item unique name...y uploading excel file in HDPOS smart_ — screens and captions in `cbatch_10.md` (14 pages).
- SmartPOS today: Source match 5/12 captions; missing: Create Excel Template; Field Type Lookup Value; Item Template; SALESTAXPERCENT. Note. Source search found: Category Tree Manager; Item Entry By Template; Item Manager; Item Unique Name Template; PURCHASE TAX PERCENT.
- Change needed: build or align: Create Excel Template; Field Type Lookup Value; Item Template; SALESTAXPERCENT. Note; Select Simple Item Template; Size. Example.
- PDF: D289 p1–p14 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/PictorialBillingWindow.xaml.cs`

**D2-054** `PARTIAL` · D349 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to delete a package — screens and captions in `cbatch_13.md` (3 pages).
- SmartPOS today: Source match 3/7 captions; missing: Show Also Expired; Show Only Expired; Sold Package Manager; Sold Package Manager. Cancel. Show All. Source search found: Canceled; Issued; Sold Package.
- Change needed: build or align: Show Also Expired; Show Only Expired; Sold Package Manager; Sold Package Manager. Cancel. Show All.
- PDF: D349 p1–p3 · SmartPOS: `ViewModels/SalesReturnViewModel.cs`, `Views/HiddenModuleSpecs.cs`

**D2-055** `PARTIAL` · D382 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to do settings to send email and SMS of appointment to customer and employee — screens and captions in `cbatch_15.md` (6 pages).
- SmartPOS today: Source match 3/10 captions; missing: Add New Email Template; Edit Business Location SMS Setting; Edit Email Settings; Email Settings. Source search found: Appointment Title; Is Active; SMS Settings.
- Change needed: build or align: Add New Email Template; Edit Business Location SMS Setting; Edit Email Settings; Email Settings; PDF Document Report; Type New Appointment.
- PDF: D382 p1–p6 · SmartPOS: `Views/HiddenModuleForms.cs`, `Models/Product.cs`

**D2-056** `PARTIAL` · D429 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to extend AMC period of an item — screens and captions in `cbatch_18.md` (9 pages).
- SmartPOS today: Source match 20/39 captions; missing: AMC Manager; AMC Manager columns; AMC Start Date; Amc End Date. Source search found: Add New Item; Advance Amount; Approved Pending; Bank Transfer; Billing Mobile Number.
- Change needed: build or align: AMC Manager; AMC Manager columns; AMC Start Date; Amc End Date; Annual Maintenance Contract; Category Cards.
- PDF: D429 p1–p9 · SmartPOS: `ViewModels/PaymentDetailViewModel.cs`, `Views/CustomerManagerView.cs`

**D2-057** `PARTIAL` · D478 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to make a sales invoice for a sold package — screens and captions in `parent_manuals.md` (8 pages).
- SmartPOS today: Source match 3/7 captions; missing: Available Quantity. Enter Invoicing Quantity; Enter Item Quantity Change; Sold Package Manager; Used Quantity. Source search found: Make Invoice; Sales History; Show Tax Detail.
- Change needed: build or align: Available Quantity. Enter Invoicing Quantity; Enter Item Quantity Change; Sold Package Manager; Used Quantity.
- PDF: D478 p1–p8 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SettingsDialogs.cs`

**D2-058** `PARTIAL` · D500 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to make invoice of customer items — screens and captions in `cbatch_32.md` (6 pages).
- SmartPOS today: Source match 15/27 captions; missing: Balance Sh... Filters; Create Sales Invoice; Customer Itemcode blank; Customer Shalini Mohan. Source search found: AMC Manag; Access Req; CR Sessions; Cash Register; Customer Code.
- Change needed: build or align: Balance Sh... Filters; Create Sales Invoice; Customer Itemcode blank; Customer Shalini Mohan; Dress Material; Hide Delivered unchecked.
- PDF: D500 p1–p6 · SmartPOS: `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs`

**D2-059** `PARTIAL` · D510 · `ALREADY_KNOWN` · Wave 8
- Original: How to manage BOM of items for Garment store in HDPOS smart — screens and captions in `cbatch_33.md` (7 pages).
- SmartPOS today: Old PDF 153 · DOC-041: Make & Break has Manual Make only. Add New Break missing.. Source search found: Cash Register; Financial Acco; Financial Trans; GRN Manager; Has Auto Batch.
- Change needed: build or align: Break Manager; Category Kids; Contains Following List; Create Break document; GST Purchase Category Input; Has BOM No.
- PDF: D510 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `Views/ItemFormWindow.xaml`

**D2-060** `MISSING` · D518 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to manage workflow of customer item — screens and captions in `cbatch_36.md` (6 pages).
- SmartPOS today: Source match 4/22 captions; missing: Apply Date unchecked. Rows; Customer Name Sangita Parida; Customer Sangita Parida; Edit Customer Item Details. Source search found: Cash Register; Customer Details; From Manage; Main Screen.
- Change needed: build or align: Apply Date unchecked. Rows; Customer Name Sangita Parida; Customer Sangita Parida; Edit Customer Item Details; Godown HD Tailoring; Godown blank. Notes.
- PDF: D518 p1–p6 · SmartPOS: `Themes/Theme.xaml`, `MainWindow.xaml`

**D2-061** `PARTIAL` · D539 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive customer item — screens and captions in `cbatch_44.md` (9 pages).
- SmartPOS today: Source match 27/52 captions; missing: ABC Management; Balance Sheet. Backup Database; Bandhani Material; Change Photo. Remove Photo. Customer Name. Source search found: About Us; Access Requests; Business Location; CR Sessions; Cash Register.
- Change needed: build or align: ABC Management; Balance Sheet. Backup Database; Bandhani Material; Change Photo. Remove Photo. Customer Name; Customer Attachments; Customer Item Code.
- PDF: D539 p1–p9 · SmartPOS: `Models/SetUpModule.cs`, `MainWindow.xaml`

**D2-062** `PARTIAL` · D540 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive items form customers for service and repair_ — screens and captions in `cbatch_45.md` (6 pages).
- SmartPOS today: Source match 34/54 captions; missing: Category Name rows Laces; Cotton Threads. Neck Design; Customer Attachments; Customer Receipt Number. Source search found: AMC Management; About Us; Access Requests; Backup Database; Balance Sheet.
- Change needed: build or align: Category Name rows Laces; Cotton Threads. Neck Design; Customer Attachments; Customer Receipt Number; Customer User Field List; Dress Material. Description.
- PDF: D540 p1–p6 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-063** `MISSING` · D547 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive same item again from customer_ — screens and captions in `cbatch_50.md` (5 pages).
- SmartPOS today: Source match 11/44 captions; missing: Anamika Roy; Billable Items selected; Blouse Stone work; Customer Attachments. Source search found: Business Location; Cash Register; Customer Name; From Date; From Manage.
- Change needed: build or align: Anamika Roy; Billable Items selected; Blouse Stone work; Customer Attachments; Customer Item tab; Customer Shalini Mohan.
- PDF: D547 p1–p5 · SmartPOS: `Themes/Theme.xaml`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-064** `PARTIAL` · D553 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive stock of same item with ...epending on size or color of the item_ — screens and captions in `cbatch_56.md` (8 pages).
- SmartPOS today: Source match 15/32 captions; missing: Clothing children Accessories; Fila Juan Red Shorts XL; From GRN Manager; From Item Entry By Template. Source search found: Cash Register; Display Index; Field Type; From Manage; Gift Cards.
- Change needed: build or align: Clothing children Accessories; Fila Juan Red Shorts XL; From GRN Manager; From Item Entry By Template; HDAdmin. Cash Register; Has Parent Field.
- PDF: D553 p1–p8 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SettingsLayouts.cs`

### Accounts / salary / FA

**D2-065** `PARTIAL` · D001 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: Accounting Basics HDPOS smart — screens and captions in `parent_manuals.md` (29 pages).
- SmartPOS today: Source match 18/31 captions; missing: Account Group; Account Search Code; Account Type Balance Sheet; Approved Pending Customer Db. Source search found: Advance Booking; Balance Sheet; Bank Payment; Bank Receipt; Cash Payment.
- Change needed: build or align: Account Group; Account Search Code; Account Type Balance Sheet; Approved Pending Customer Db; Check Box. Restart required; Export Company.
- PDF: D001 p1–p29 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SetUpListSpecs.cs`

**D2-066** `PARTIAL` · D008 · `ALREADY_KNOWN` · Wave 8
- Original: Balance Sheet Financial Statement — screens and captions in `cbatch_01.md` (3 pages).
- SmartPOS today: Old PDF 001 · DOC-064: Set-Up Balance Sheet list exists; PDF is a statement layout. Code-only: UNVERIFIED.. Source search found: Fixed Assets; Profit And Loss.
- Change needed: build or align: Current Assets; Show Closing Stock; Supplier Account. Right; Use FPY To Get Book Value.
- PDF: D008 p1–p3 · SmartPOS: `Services/StoreData.SetUp.cs`, `Models/SetUpRecords.cs`

**D2-067** `WRONG_SCREEN` · D009 · `ALREADY_KNOWN` · Wave 8
- Original: Bank Reconciliation in HDPOS Smart — screens and captions in `cbatch_01.md` (4 pages).
- SmartPOS today: Old PDF 002 · DOC-019: Banks page opens a cheque list titled Bank Reconciliation, not the PDF reconcile window.. Source search found: Select Bank Account; Select Company.
- Change needed: build or align: Bank Branch Manager; Bank Statement Closing Balance; Create Bank Reconciliation Details; Create Bank Reconciliation Details. Window fields; Reconciliation Date; Selected Debit/Credit.
- PDF: D009 p1–p4 · SmartPOS: `Views/PaymentTabs.xaml`, `Views/CashTransferWindow.xaml.cs`

**D2-068** `PARTIAL` · D011 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: Changes in Financial Transactions From Version 4063 — screens and captions in `cbatch_01.md` (4 pages).
- SmartPOS today: Source match 2/5 captions; missing: Maintain Input Output Tax button; Petty Cash A/c; Supplier A/c. Source search found: Purchase A/c; Sales Return.
- Change needed: build or align: Maintain Input Output Tax button; Petty Cash A/c; Supplier A/c.
- PDF: D011 p1–p4 · SmartPOS: `Models/AppSettings.cs`, `Views/SettingsLayouts.cs`

**D2-069** `PARTIAL` · D022 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: Customer or Supplier other pending amount showing a negative amount — screens and captions in `cbatch_01.md` (3 pages).
- SmartPOS today: Source match 3/6 captions; missing: Account Group; Account Type Balance Sheet; Add Financial Account Transaction. Source search found: Make Payment; Opening Balance; Receive Payment.
- Change needed: build or align: Account Group; Account Type Balance Sheet; Add Financial Account Transaction.
- PDF: D022 p1–p3 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-070** `MISSING` · D050 · `ALREADY_KNOWN` · Wave 8
- Original: How can I view multiple Account Ledger — screens and captions in `cbatch_02.md` (5 pages).
- SmartPOS today: Old PDF 010 · DOC-063: No View Combined Ledger tile found.. Source search found: Account Ledger.
- Change needed: build or align: Get Data; View Combined Ledger.
- PDF: D050 p1–p5 · SmartPOS: `Models/Customer.cs`, `Views/SetUpListSpecs.cs`

**D2-071** `PARTIAL` · D057 · `ALREADY_KNOWN` · Wave 8
- Original: How do I record my Additional Expenses in HDPOS smart — screens and captions in `cbatch_02.md` (10 pages).
- SmartPOS today: Old PDF 014 · DOC-064: FA Transaction list exists; PDF wizard is a two-step expense path. Not opened.. Source search found: Account Type; Cash Payment; Save & Print.
- Change needed: build or align: Account Group.
- PDF: D057 p1–p10 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/GrnWindow.xaml.cs`

**D2-072** `SETTING_DEAD` · D068 · `ALREADY_KNOWN` · Wave 8
- Original: How to add additional charges to the total pending amount payable to supplier — screens and captions in `cbatch_03.md` (4 pages).
- SmartPOS today: Old PDF 032 · DOC-047: Setting exists in layouts; GRN apply-to-supplier-payment path not confirmed.. Source search found: Supplier Payment.
- Change needed: build or align: —.
- PDF: D068 p1–p4 · SmartPOS: `Views/DocumentPrint.cs`, `Views/SetUpListSpecs.cs`

**D2-073** `PARTIAL` · D070 · `ALREADY_KNOWN` · Wave 8
- Original: How to add an employee in HDPOS smart — screens and captions in `cbatch_03.md` (5 pages).
- SmartPOS today: Old PDF 034: Employee form exists. User Fields / Attachments say not built yet.. Source search found: Check ID; General Details; Login Details; User Fields; User Name.
- Change needed: build or align: Add Employee Qualification; Is Admin; Save. Attachments tab. Save; Specify Name; Year Of Passing.
- PDF: D070 p1–p5 · SmartPOS: `Views/EmployeeManagerView.cs`, `Views/DetailFormWindow.cs`

**D2-074** `PARTIAL` · D077 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to Add Bank Branch in HDPOS smart — screens and captions in `cbatch_03.md` (4 pages).
- SmartPOS today: Source match 3/8 captions; missing: Bank Branch Manager; Bank Manager; IFSC Code; Pin Code. Source search found: Bank Name; Fax Number; Phone Number.
- Change needed: build or align: Bank Branch Manager; Bank Manager; IFSC Code; Pin Code; Web Site. Save. Bank Manager list.
- PDF: D077 p1–p4 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SupplierManagerView.cs`

**D2-075** `MISSING` · D105 · `NEW_FROM_DOC2` · Wave 8
- Original: How to add my own login and password and how do I change the same in HDPOSSmart — screens and captions in `cbatch_04.md` (5 pages).
- SmartPOS today: Source match 0/7 captions; missing: Allow All Functions By Default; Allowed on Any Computer; Cancel. Restart; Employee Add Employee Login Details. Source search found: nothing.
- Change needed: build or align: Allow All Functions By Default; Allowed on Any Computer; Cancel. Restart; Employee Add Employee Login Details; Login Id; Maps to LoginWindow.
- PDF: D105 p1–p5 · SmartPOS: no source match (search notes: findings captions)

**D2-076** `PARTIAL` · D112 · `ALREADY_KNOWN` · Wave 8
- Original: How to add opening balance in cash register — screens and captions in `cbatch_04.md` (7 pages).
- SmartPOS today: Old PDF 046 · DOC-039: Cash register transactions exist. PDF FA opening-balance path not confirmed.. Source search found: Cash Register; View Cash Register.
- Change needed: build or align: Then Cash Register.
- PDF: D112 p1–p7 · SmartPOS: `MainWindow.xaml`, `Themes/Theme.xaml`

**D2-077** `PARTIAL` · D128 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to apply commission only for items those are without item level executive commission — screens and captions in `cbatch_05.md` (13 pages).
- SmartPOS today: Source match 3/5 captions; missing: Check Show Invoice; View Sales Invoice. Source search found: Invoice Details; Sales Invoice Manager; Save Invoice.
- Change needed: build or align: Check Show Invoice; View Sales Invoice.
- PDF: D128 p1–p13 · SmartPOS: `Themes/Theme.xaml`, `Models/SavedInvoice.cs`

**D2-078** `SETTING_DEAD` · D130 · `ALREADY_KNOWN` · Wave 8
- Original: How to apply discount on total purchase without affecting your purchase price — screens and captions in `cbatch_05.md` (12 pages).
- SmartPOS today: Old PDF 052 · DOC-047: Setting key exists; GRN no-effect discount not confirmed.. Source search found: General Settings.
- Change needed: build or align: —.
- PDF: D130 p1–p12 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-079** `MISSING` · D132 · `ALREADY_KNOWN` · Wave 8
- Original: How to apply salary rule to a employee — screens and captions in `cbatch_05.md` (6 pages).
- SmartPOS today: Old PDF 053 · DOC-024: Salary rule screens not found as built modules.. Source search found: nothing.
- Change needed: build or align: Add Employee. Define Salary; Apply Rule; Basic Salary Gross Salary; Calculate Salary; Define Salary; Gross Salary.
- PDF: D132 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-080** `MISSING` · D143 · `ALREADY_KNOWN` · Wave 8
- Original: How to assign item level sales employee commission for a sales invoice — screens and captions in `cbatch_05.md` (11 pages).
- SmartPOS today: Old PDF 056 · DOC-031: No commission panel on Main Invoice Screen. Item Sales Executive noted empty.. Source search found: Invoice Details.
- Change needed: build or align: Invoice Settings Show Invoice.
- PDF: D143 p1–p11 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-081** `MISSING` · D146 · `NEW_FROM_DOC2` · Wave 8
- Original: How to assign salary expense and other financial accounts for salary statement in HDPOS smart — screens and captions in `cbatch_05.md` (6 pages).
- SmartPOS today: Source match 0/16 captions; missing: Bonus A/C; Bonus Expense; Current A/C; Employee FA. Source search found: nothing.
- Change needed: build or align: Bonus A/C; Bonus Expense; Current A/C; Employee FA; Employee TDS Payable; Gratuity A/C.
- PDF: D146 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-082** `PARTIAL` · D168 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to change sales executive in a sales invoice (without editing sales invoice) — screens and captions in `cbatch_06.md` (6 pages).
- SmartPOS today: Source match 5/9 captions; missing: Change Sales Executive; Sales Executive. OK; Set-Up Sales Invoices; View Invoice. Change Sales Executive. Source search found: Invoice No; Pay Now; Sales Invoice Details; Save Invoice; View Invoice.
- Change needed: build or align: Change Sales Executive; Sales Executive. OK; Set-Up Sales Invoices; View Invoice. Change Sales Executive.
- PDF: D168 p1–p6 · SmartPOS: `Views/SalesInvoiceManagerWindow.xaml`, `Themes/Theme.xaml`

**D2-083** `MISSING` · D190 · `NEW_FROM_DOC2` · Wave 8
- Original: How to check accounts of multiple companies_ — screens and captions in `cbatch_07.md` (5 pages).
- SmartPOS today: Source match 0/4 captions; missing: Accounts Groups; Manage Financial Accounts. Show Filters; Show Details; View Combined Ledger. Source search found: nothing.
- Change needed: build or align: Accounts Groups; Manage Financial Accounts. Show Filters; Show Details; View Combined Ledger.
- PDF: D190 p1–p5 · SmartPOS: no source match (search notes: findings captions)

**D2-084** `PARTIAL` · D197 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to check Balance Sheet drill down in HDPOS smart_ — screens and captions in `cbatch_07.md` (7 pages).
- SmartPOS today: Source match 3/6 captions; missing: Account Groups; Manage Financial Accounts; Right Closing Stock. Source search found: Balance Sheet; View Details; View Ledger.
- Change needed: build or align: Account Groups; Manage Financial Accounts; Right Closing Stock.
- PDF: D197 p1–p7 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-085** `PARTIAL` · D201 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to check outstanding or pending amount of customer — screens and captions in `cbatch_07.md` (2 pages).
- SmartPOS today: Source match 3/9 captions; missing: Customer Credit Aging With Opening Balance; Customer Pending Invoices; Customer Pending Invoices In Date Range; Customer's Outstanding Amount. Source search found: Financial Transaction; Only SQL Server; View Ledger.
- Change needed: build or align: Customer Credit Aging With Opening Balance; Customer Pending Invoices; Customer Pending Invoices In Date Range; Customer's Outstanding Amount; Outstanding Amount Text; Set-Up Customers.
- PDF: D201 p1–p2 · SmartPOS: `Models/SetUpModule.cs`, `Models/SetUpRecords.cs`

**D2-086** `MISSING` · D202 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to check outstanding or pending amount of supplier — screens and captions in `cbatch_07.md` (2 pages).
- SmartPOS today: Source match 1/7 captions; missing: Set-Up Suppliers; Supplier Bill Wise Outstanding Report; Supplier Outstanding Report; Supplier Outstanding Report In Date Range. Source search found: View Ledger.
- Change needed: build or align: Set-Up Suppliers; Supplier Bill Wise Outstanding Report; Supplier Outstanding Report; Supplier Outstanding Report In Date Range; Supplier Wise Outstanding; Supplier Wise Outstanding In Date Range.
- PDF: D202 p1–p2 · SmartPOS: `Themes/Theme.xaml`, `Models/Customer.cs`

**D2-087** `PARTIAL` · D203 · `ALREADY_KNOWN` · Wave 8
- Original: How to check Profit & Loss Financial Statement — screens and captions in `cbatch_07.md` (3 pages).
- SmartPOS today: Old PDF 063 · DOC-064: Profit & Loss page exists. Drill-down not confirmed.. Source search found: Net Profit; View Details.
- Change needed: build or align: Net Loss totals.
- PDF: D203 p1–p3 · SmartPOS: `Views/SetUpPages34.cs`, `Services/StoreData.SetUp.cs`

**D2-088** `PARTIAL` · D212 · `ALREADY_KNOWN` · Wave 8
- Original: How to check Trial Balance Financial Statement — screens and captions in `cbatch_08.md` (3 pages).
- SmartPOS today: Old PDF 064 · DOC-064: Trial Balance / ledger exist. Drill-down click not confirmed.. Source search found: View Details.
- Change needed: build or align: —.
- PDF: D212 p1–p3 · SmartPOS: `Themes/Theme.xaml`, `Views/CashRegisterTransactionWindow.xaml`

**D2-089** `PARTIAL` · D215 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to clear a cheque that has attracted penalty_ (Adjust Cheque Amount) — screens and captions in `cbatch_08.md` (8 pages).
- SmartPOS today: Source match 2/6 captions; missing: Add Receive Payment; Adjust Amount column; Cheque Manager; Pending Invoice Detail. Source search found: Receive Payment; Select Invoice.
- Change needed: build or align: Add Receive Payment; Adjust Amount column; Cheque Manager; Pending Invoice Detail.
- PDF: D215 p1–p8 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-090** `PARTIAL` · D218 · `ALREADY_KNOWN` · Wave 8
- Original: How to clear supplier pending payments through our bank account or any other account — screens and captions in `cbatch_08.md` (3 pages).
- SmartPOS today: Old PDF 069 · DOC-048: Financial Account tab is supplier advance, not a full FA payment picker.. Source search found: Financial Account Tab; Manage Payment; Payment Detail.
- Change needed: build or align: —.
- PDF: D218 p1–p3 · SmartPOS: `Views/MakePaymentsView.cs`, `Views/SettingsLayouts.cs`

**D2-091** `MISSING` · D220 · `NEW_FROM_DOC2` · Wave 8
- Original: How to close database in financial year end — screens and captions in `cbatch_08.md` (1 pages).
- SmartPOS today: Source match 0/3 captions; missing: Bring Documents; Close Current Database; Closing Date. Source search found: nothing.
- Change needed: build or align: Bring Documents; Close Current Database; Closing Date.
- PDF: D220 p1–p1 · SmartPOS: no source match (search notes: findings captions)

**D2-092** `PARTIAL` · D233 · `ALREADY_KNOWN` · Wave 8
- Original: How to Convert Loyalty Points into Store Credit — screens and captions in `cbatch_09.md` (3 pages).
- SmartPOS today: Old PDF 015 · DOC-053: Redeem Loyalty Points form exists with a different layout than the PDF screen.. Source search found: Current Loyalty Points; Current Store Credit; Customer Name; Minimum Loyalty Points To Redeem; Redeem Loyalty Points.
- Change needed: build or align: Teja Kanthi; points, Minimum points that can be redeem are.
- PDF: D233 p1–p3 · SmartPOS: `Views/CustomerManagerView.cs`, `Services/StoreData.HiddenModules.cs`

**D2-093** `PARTIAL` · D235 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How To Convert Store Credit To Cash_ — screens and captions in `cbatch_09.md` (4 pages).
- SmartPOS today: Source match 3/8 captions; missing: Available Store Credit; Cash Value; Convert Store Credit; Convert Store Credit In Cash. Source search found: Business Location; Select Cash Register; Transaction Date.
- Change needed: build or align: Available Store Credit; Cash Value; Convert Store Credit; Convert Store Credit In Cash; Select Cash Register. OK.
- PDF: D235 p1–p4 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-094** `PARTIAL` · D240 · `ALREADY_KNOWN` · Wave 8
- Original: How to create a customer in HDPOS smart_ — screens and captions in `cbatch_09.md` (3 pages).
- SmartPOS today: Old PDF 079 · DOC-056: Customer form exists. Camera / attachments / Customer Fields not built.. Source search found: Business Location; Customer Details; Financial Account.
- Change needed: build or align: Credit Limit/FA; Customer Image; Customer Loyalty. Save.
- PDF: D240 p1–p3 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-095** `PARTIAL` · D264 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create additional company in HDPOS smart_ — screens and captions in `cbatch_10.md` (3 pages).
- SmartPOS today: Source match 4/12 captions; missing: Add New Company; Alternate Company Name; Company Logo. Clean Image; Contact Detail. Source search found: Company Name; Fax Number; Mobile Number; TIN Number.
- Change needed: build or align: Add New Company; Alternate Company Name; Company Logo. Clean Image; Contact Detail; Excise Duty Number; GST Certificate Number.
- PDF: D264 p1–p3 · SmartPOS: `Views/DashboardAboutWindows.cs`, `Views/SetUpListSpecs.cs`

**D2-096** `MISSING` · D265 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create advance booking document_ — screens and captions in `cbatch_10.md` (10 pages).
- SmartPOS today: Source match 1/7 captions; missing: Advance Booking Delivery Details; Deliver By Date. Calendar. OK; Delivery Mode; Manage Tool Strip Button. Available Buttons. Source search found: Manage Tool Strip Button.
- Change needed: build or align: Advance Booking Delivery Details; Deliver By Date. Calendar. OK; Delivery Mode; Manage Tool Strip Button. Available Buttons; Petty cash A/C; System Setting.
- PDF: D265 p1–p10 · SmartPOS: `MainWindow.xaml`, `Models/ToolStripCatalogue.cs`

**D2-097** `PARTIAL` · D273 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create and delete a journal voucher (JV) — screens and captions in `cbatch_10.md` (4 pages).
- SmartPOS today: Source match 4/10 captions; missing: Cash Register Balance; Narration. Save; Select Credit Financial Account; Select Debit Financial Account. Source search found: Add New FA transaction; Cash Register; Closing Balance; Select Business Location.
- Change needed: build or align: Cash Register Balance; Narration. Save; Select Credit Financial Account; Select Debit Financial Account; Transaction Amount; Transaction Number displayed.
- PDF: D273 p1–p4 · SmartPOS: `Models/ToolStripCatalogue.cs`, `MainWindow.xaml`

**D2-098** `WRONG_SCREEN` · D277 · `ALREADY_KNOWN` · Wave 8
- Original: How to Create Cash Register Sessions for your employee to manage their shift_ — screens and captions in `cbatch_10.md` (11 pages).
- SmartPOS today: Old PDF 016 · DOC-004: Hidden CR Sessions list uses Start/End Session, Open/Closed. PDF: Login Pending, Close Cash Register Session.. Source search found: Add Cash Register; Associate Cash Register; Cash Amount; Cash Register; Cash Register Name.
- Change needed: build or align: Active. Close Cash Register Session; Add Cash Register Opening Amount; Add Cash Register Session; Add Opening Balance; Add Opening Balance. OK; Cannot login without Administrative permission.
- PDF: D277 p1–p11 · SmartPOS: `Views/CashTransferWindow.xaml`, `Views/CashRegisterManagerView.cs`

**D2-099** `PARTIAL` · D278 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to create category tree for Financial Account in HDPOS Smart_ — screens and captions in `cbatch_10.md` (8 pages).
- SmartPOS today: Source match 6/10 captions; missing: Display Index. Create; FA Report View Ledger; Field Type Lookup Value; Show Categories Tree. Source search found: Add Category Tree; Add New FA User Field; Category Tree; Category Tree Manager; Field Name.
- Change needed: build or align: Display Index. Create; FA Report View Ledger; Field Type Lookup Value; Show Categories Tree.
- PDF: D278 p1–p8 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/PictorialBillingWindow.xaml.cs`

**D2-100** `PARTIAL` · D283 · `ALREADY_KNOWN` · Wave 8
- Original: How to create employee user fields_ — screens and captions in `cbatch_10.md` (8 pages).
- SmartPOS today: Old PDF 089 · DOC-068: Employee Fields manager exists. Employee form User Fields not built yet.. Source search found: Display Index; Field Name.
- Change needed: build or align: Click on Create; Field Type Lookup Value; Sort Index. OK. Select value. OK.
- PDF: D283 p1–p8 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/CategoryManagerWindow.xaml.cs`

**D2-101** `PARTIAL` · D284 · `ALREADY_KNOWN` · Wave 8
- Original: How to create FA Transaction Document in HDPOS smart_ — screens and captions in `cbatch_10.md` (6 pages).
- SmartPOS today: Old PDF 071 · DOC-064: FA Transaction Document form exists. Types not opened.. Source search found: Bank Payment; Bank Receipt; Business Location; Cash Payment; Cash Receipt.
- Change needed: build or align: Add New FA Transaction Document; Cash Receipt and Money Transfer; Transaction Number.
- PDF: D284 p1–p6 · SmartPOS: `Views/SettingsLayouts.cs`, `Themes/Theme.xaml`

**D2-102** `MISSING` · D314 · `NEW_FROM_DOC2` · Wave 8
- Original: How to define a salary parts in HDPOS smart_ — screens and captions in `cbatch_11.md` (11 pages).
- SmartPOS today: Source match 0/7 captions; missing: Add New Salary Part Definition; FA to Debit; Max Amount; Max Salary. Source search found: nothing.
- Change needed: build or align: Add New Salary Part Definition; FA to Debit; Max Amount; Max Salary; Min Amount; Min Salary.
- PDF: D314 p1–p11 · SmartPOS: no source match (search notes: findings captions)

**D2-103** `MISSING` · D333 · `NEW_FROM_DOC2` · Wave 8
- Original: How to define Leave Type in HDPOSsmart_ — screens and captions in `cbatch_12.md` (4 pages).
- SmartPOS today: Source match 0/3 captions; missing: Calendar Month or Joining Month. Create; Joining Month; Leave Year Start Month. Source search found: nothing.
- Change needed: build or align: Calendar Month or Joining Month. Create; Joining Month; Leave Year Start Month.
- PDF: D333 p1–p4 · SmartPOS: no source match (search notes: findings captions)

**D2-104** `MISSING` · D343 · `ALREADY_KNOWN` · Wave 8
- Original: How to define salary deductions in HDPOSsmart — screens and captions in `cbatch_12.md` (7 pages).
- SmartPOS today: Old PDF 104 · DOC-024: Salary Rules module not built.. Source search found: nothing.
- Change needed: build or align: —.
- PDF: D343 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-105** `MISSING` · D355 · `ALREADY_KNOWN` · Wave 8
- Original: How to do bulk upload of employees in HDPOS smart — screens and captions in `cbatch_13.md` (9 pages).
- SmartPOS today: Old PDF 115 · DOC-023: Employee excel upload not built.. Source search found: nothing.
- Change needed: build or align: Start Import.
- PDF: D355 p1–p9 · SmartPOS: no source match (search notes: findings captions)

**D2-106** `PARTIAL` · D357 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to do Close Database in HDPOS smart — screens and captions in `cbatch_14.md` (12 pages).
- SmartPOS today: Source match 5/15 captions; missing: Apply. Back-Up Is Required; Bring Documents Information; Customer Receipts & Customer Items; Do Not Bring Documents. Source search found: Advance Bookings; Held Stock; Held Stock Transfer; Purchase Order; Sales Invoice.
- Change needed: build or align: Apply. Back-Up Is Required; Bring Documents Information; Customer Receipts & Customer Items; Do Not Bring Documents; Do Not Bring Documents Information; Held Received Item Entries.
- PDF: D357 p1–p12 · SmartPOS: `Views/TransferStockView.cs`, `Models/SetUpModule.cs`

**D2-107** `WRONG_SCREEN` · D401 · `ALREADY_KNOWN` · Wave 8
- Original: How to edit purchase returns — screens and captions in `cbatch_16.md` (7 pages).
- SmartPOS today: Old PDF 125 · DOC-020: List form with Save Draft As Final; no Purchase Return Details editor.. Source search found: Purchase Return.
- Change needed: build or align: Edit Purchase Return; Purchase Return Details; Selected Purchase Return.
- PDF: D401 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `Models/ToolStripCatalogue.cs`

**D2-108** `MISSING` · D435 · `ALREADY_KNOWN` · Wave 8
- Original: How to generate salary statement in HDPOSsmart — screens and captions in `cbatch_19.md` (5 pages).
- SmartPOS today: Old PDF 131 · DOC-024: Salary statement module not built.. Source search found: Employee Code; Employee Name; Round Off Amount.
- Change needed: build or align: Absent Days; Attendance Month May; Available Casual Leave; Bonus Expense; Casual Leave; Change. OK.
- PDF: D435 p1–p5 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/EmployeeManagerView.cs`

**D2-109** `PARTIAL` · D455 · `ALREADY_KNOWN` · Wave 8
- Original: How to increase the toolbar buttons’ size and change color of rows in HDPOS smart — screens and captions in `cbatch_21.md` (4 pages).
- SmartPOS today: Old PDF 138 · DOC-062: User Interface settings exist. Note says new colours/sizes not built yet.. Source search found: Alternate Row Back Color; Alternate Row Text Color; Change Cell Font; Column Header Back Color; Column Header Text Color.
- Change needed: build or align: Back Ground Color For Empty Grid; Column Header Font verdana; User Interface. User Interface Setting.
- PDF: D455 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-110** `PARTIAL` · D484 · `ALREADY_KNOWN` · Wave 8
- Original: How to make a sales invoice with multiple food coupons_ with commission — screens and captions in `cbatch_29.md` (8 pages).
- SmartPOS today: Old PDF 149 · DOC-009: Commission fields exist on Food Coupon tab; multi-row coupon grid missing.. Source search found: About Us; Account Name; Allow Zero MRP; Ask For Hold Note; Cash Register.
- Change needed: build or align: Allow To Associate Customer With Godown; Cash Register Name Manager; Cash Register Name Manager's Drawer; Close Database; CommissionExpen sodexo A/c; Create Food Coupons. Click on.
- PDF: D484 p1–p8 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-111** `PARTIAL` · D485 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to make a sales return by issuing a cheque — screens and captions in `cbatch_29.md` (4 pages).
- SmartPOS today: Source match 30/53 captions; missing: Accept & Print; Add New Sales Return; B-Citi Bank; By Item Name. Customer Email sample. Source search found: Access Rig; Bank Detail; Bank Transfer; Barcode Pri; Basic Tax.
- Change needed: build or align: Accept & Print; Add New Sales Return; B-Citi Bank; By Item Name. Customer Email sample; Custom Code. Total Records; From Sales Return Manager.
- PDF: D485 p1–p4 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-112** `PARTIAL` · D497 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to make Cheque Payment through Journal Voucher — screens and captions in `cbatch_31.md` (5 pages).
- SmartPOS today: Source match 32/47 captions; missing: Bank Name HDFC; Cash Payment Amul Kaler; Cash Payment Petty Cash A/c; Click on OK. Source search found: Account Name; Apply Time Range; Bank Account; Bank Payment; Cash Payment.
- Change needed: build or align: Bank Name HDFC; Cash Payment Amul Kaler; Cash Payment Petty Cash A/c; Click on OK; Drive Mobile Store Bank Payment; From Main Invoice.
- PDF: D497 p1–p5 · SmartPOS: `Views/SetUpPages2.cs`, `Models/SetUpModule.cs`

**D2-113** `PARTIAL` · D506 · `ALREADY_KNOWN` · Wave 8
- Original: How to make payment to supplier through cheque — screens and captions in `cbatch_33.md` (3 pages).
- SmartPOS today: Old PDF 152 · DOC-048: Cheque tab has number/bank/amount. Print Cheque / printer missing.. Source search found: All Payment; Cash Register; Current Payment; Main Screen; Make Payment.
- Change needed: build or align: Add Make Payment; Adjusted Balance Adjust Balance; Clear Other Pending Amount unchecked; Columns Supplier Payment; Login HDAdmin; Note. Total Records.
- PDF: D506 p1–p3 · SmartPOS: `Views/MakePaymentsView.cs`, `Themes/Theme.xaml`

**D2-114** `PARTIAL` · D509 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to make sales return by bank transfer — screens and captions in `cbatch_33.md` (4 pages).
- SmartPOS today: Source match 17/39 captions; missing: Accept & Print; Add New Sales Return; B-Citi Bank; Bank Transfer selected. Source search found: Bank Detail; Cash Register; Customer Name; Issue Cheque; Issue GiftCard.
- Change needed: build or align: Accept & Print; Add New Sales Return; B-Citi Bank; Bank Transfer selected; Buttons View Sales Invoice; Click on Accept.
- PDF: D509 p1–p4 · SmartPOS: `ViewModels/SalesReturnViewModel.cs`, `Models/SalesReturnRecord.cs`

**D2-115** `PARTIAL` · D514 · `ALREADY_KNOWN` · Wave 8
- Original: How to manage mismatch amount in my cash register — screens and captions in `cbatch_35.md` (5 pages).
- SmartPOS today: Old PDF 156 · DOC-038: Empty Cash Register checkbox exists. Adjustment / missing amounts not confirmed.. Source search found: Adjustment Cash Register; Card Details; Cash Details; Cash Register; Cash amount.
- Change needed: build or align: Adjustment cash drawer; Cash Transfer Manager; Cheque Details; Cheque Status Received; Creator HDAdmin; Empty Cash Register checked.
- PDF: D514 p1–p5 · SmartPOS: `Models/SetUpModule.cs`, `Views/CashTransferWindow.xaml`

**D2-116** `PARTIAL` · D516 · `ALREADY_KNOWN` · Wave 8
- Original: How to manage supplier cheque(s) in HDPOS smart — screens and captions in `cbatch_35.md` (11 pages).
- SmartPOS today: Old PDF 157 · DOC-048: Supplier Cheque list has Cleared/Bounced. History/print/issued path incomplete.. Source search found: Additional Licenses; Adjust Balance; Advance B; Advance Functionalities; All Documents.
- Change needed: build or align: Add Make Payment; Adjusted Balance Adjust Balance; Apply Cheque Date unchecked; Apply Issue Date unchecked. Rows; B-Kotak Bank; Bank Branch HDFC.
- PDF: D516 p1–p11 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-117** `PARTIAL` · D519 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to mark a cheque as cleared — screens and captions in `cbatch_36.md` (8 pages).
- SmartPOS today: Source match 14/29 captions; missing: Adjust Balance Adjust. Cheque Details; Apply Time Range unchecked; B-State Bank Of India; Cheque Details. Source search found: Cheque Amount; Cheque Date; Cheque Number; Cheque Status; Created for Sales Invoice Reference Number.
- Change needed: build or align: Adjust Balance Adjust. Cheque Details; Apply Time Range unchecked; B-State Bank Of India; Cheque Details; Clear Other Pending Amount unchecked; Customer Name Vaibhav Jain.
- PDF: D519 p1–p8 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SetUpPages2.cs`

**D2-118** `MISSING` · D529 · `ALREADY_KNOWN` · Wave 8
- Original: How to print supplier cheque in HDPOS smart_ — screens and captions in `cbatch_40.md` (7 pages).
- SmartPOS today: Old PDF 161 · DOC-048: Cheque print format on bank account not built.. Source search found: About Us; Access Rig; All Payment; Bank Acco; Bank Branch.
- Change needed: build or align: Add Make Payment; Allen Brothers Wholesalers; Barcode Pri.... Filters crop; Both Select For Payment; Cheque Printer; Cheque Printing Format.
- PDF: D529 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `Views/MakePaymentsView.cs`

**D2-119** `PARTIAL` · D543 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive payment from Finance Agency — screens and captions in `cbatch_47.md` (3 pages).
- SmartPOS today: Source match 18/28 captions; missing: Bank Transfer or Financial Account; Click on Save; Columns Received Payment; Finance Agency Neo Finserv Pvt. Ltd. Source search found: Bank Transfer; Cash Register; Express Pay; Finance Agency; In Receive Payment.
- Change needed: build or align: Bank Transfer or Financial Account; Click on Save; Columns Received Payment; Finance Agency Neo Finserv Pvt. Ltd; HDAdmin. Cash Register; Neo Finserv Pvt. Ltd.
- PDF: D543 p1–p3 · SmartPOS: `Views/ReceivePaymentWindow.xaml`, `Themes/Theme.xaml`

**D2-120** `PARTIAL` · D546 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to receive payment through multiple food coupon — screens and captions in `cbatch_49.md` (6 pages).
- SmartPOS today: Source match 23/37 captions; missing: Add Food Coupon For Payment; Add New Receive Payment; Cancel. Note empty; Cash Register Name Manager. Source search found: Account Name; Advance Functionalities; All Documents; Cash Register; Commission Amount.
- Change needed: build or align: Add Food Coupon For Payment; Add New Receive Payment; Cancel. Note empty; Cash Register Name Manager; Create Food Coupons; Food Coupon Manager.
- PDF: D546 p1–p6 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-121** `PARTIAL` · D557 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to record day to day expenses in HDPOS Smart — screens and captions in `cbatch_60.md` (5 pages).
- SmartPOS today: Source match 14/25 captions; missing: Create Expense Ledger; FA Fields. Save; Financial Acco…; Internet Bill. Source search found: Account Name; Cash Payment; Cash Register; Credit Amount; Debit Amount.
- Change needed: build or align: Create Expense Ledger; FA Fields. Save; Financial Acco…; Internet Bill; Ledger Creation Screen; Name Telephone Expense. Description Telephone Expense.
- PDF: D557 p1–p5 · SmartPOS: `Views/SetUpPages2.cs`, `Views/SetUpListSpecs.cs`

**D2-122** `PARTIAL` · D559 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to record employee time in and time out details in HDPOS Smart — screens and captions in `cbatch_62.md` (5 pages).
- SmartPOS today: Source match 26/38 captions; missing: Add Time In Detail; Cancel. Circle C; Change Sales Tax; Edit Sales Tax. Source search found: Add Stock; Advance Booking; Billing Screen; Break Invoice; Break Invoice Item.
- Change needed: build or align: Add Time In Detail; Cancel. Circle C; Change Sales Tax; Edit Sales Tax; HDAdmin. Cash Register; Note. Search.
- PDF: D559 p1–p5 · SmartPOS: `Models/ToolStripCatalogue.cs`, `MainWindow.xaml`

### Cash register

**D2-123** `PARTIAL` · D034 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: HDPOS App Tutorial — screens and captions in `parent_manuals.md` (18 pages).
- SmartPOS today: Source match 10/15 captions; missing: Add To Invoice; Create New Invoice; Hold and Pick Held Invoice; In-app companion POS. Source search found: Business Location picker; Cash Register; Cash Register picker; Invoice Details; Item Barcode.
- Change needed: build or align: Add To Invoice; Create New Invoice; Hold and Pick Held Invoice; In-app companion POS; Play Store steps OUT_OF_APP_SCOPE.
- PDF: D034 p1–p18 · SmartPOS: `Themes/Theme.xaml`, `Views/SettingsDialogs.cs`

**D2-124** `PARTIAL` · D136 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to assign a collection to a cash register — screens and captions in `cbatch_05.md` (7 pages).
- SmartPOS today: Source match 2/5 captions; missing: Collection In Cash Register Detail; Item Collection; Only Allow Collection. Source search found: Edit Cash Register; Item Manager.
- Change needed: build or align: Collection In Cash Register Detail; Item Collection; Only Allow Collection.
- PDF: D136 p1–p7 · SmartPOS: `Views/CashRegisterManagerView.cs`, `MainWindow.xaml`

**D2-125** `PARTIAL` · D353 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to do a Partial Sales Return — screens and captions in `cbatch_13.md` (5 pages).
- SmartPOS today: Source match 7/11 captions; missing: Accept & Print; Add New Sales Return; Partial Sales Return; Save Advance Amount. Accept. Source search found: Bank Transfer; Issue Cheque; Issue GiftCard; New Sales Return; Return Cash.
- Change needed: build or align: Accept & Print; Add New Sales Return; Partial Sales Return; Save Advance Amount. Accept.
- PDF: D353 p1–p5 · SmartPOS: `Models/SalesReturnRecord.cs`, `ViewModels/SalesReturnViewModel.cs`

**D2-126** `PARTIAL` · D407 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to Empty My Cash Register — screens and captions in `cbatch_16.md` (3 pages).
- SmartPOS today: Source match 6/14 captions; missing: Cash Transfer Manager; Check Empty Cash Register; Cheque Details; Empty My Cash Register. Source search found: Adjustment Cash Register; Approval Number; Card Details; Cash Details; Food Coupon Details.
- Change needed: build or align: Cash Transfer Manager; Check Empty Cash Register; Cheque Details; Empty My Cash Register; Missing Card; Save. Also Save & Print.
- PDF: D407 p1–p3 · SmartPOS: `Views/CashTransferWindow.xaml`, `Views/SetUpPages2.cs`

**D2-127** `WRONG_SCREEN` · D408 · `ALREADY_KNOWN` · Wave 2
- Original: How to End Cash Register in HDPOS Smart — screens and captions in `cbatch_16.md` (2 pages).
- SmartPOS today: Old PDF 019 · DOC-005: End Cash Register tile opens CR Sessions list, not the PDF close-count screen.. Source search found: Cash Amount; Cash Register; End Cash Register; Master Cash Register; Select Denomination.
- Change needed: build or align: Pick Message. Save; Success Information; Toolbar End Cash Register.
- PDF: D408 p1–p2 · SmartPOS: `Views/CashTransferWindow.xaml.cs`, `Views/CashTransferWindow.xaml`

**D2-128** `PARTIAL` · D415 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to exchange a gift card with cash — screens and captions in `cbatch_17.md` (5 pages).
- SmartPOS today: Source match 9/19 captions; missing: Approval Number. Save; Cancel. Help `?`; CashOut Amount; CashOut Gift Card. Source search found: Bank Account; Bank Name; Business Location; Gift Card; Gift Card Amount.
- Change needed: build or align: Approval Number. Save; Cancel. Help `?`; CashOut Amount; CashOut Gift Card; Gift Card Issue Date; Manage Gift Card.
- PDF: D415 p1–p5 · SmartPOS: `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs`

**D2-129** `PARTIAL` · D487 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to make a sales return entry with cash — screens and captions in `cbatch_30.md` (6 pages).
- SmartPOS today: Source match 14/28 captions; missing: Add New Sales Return; Customer Email sample; Customer Mobile Number sample; Customer Natasha Jain. Source search found: Cash Register; Current Cash Amount; Is Adjustment Cash Register; Is In Use; Is Main Cash Register.
- Change needed: build or align: Add New Sales Return; Customer Email sample; Customer Mobile Number sample; Customer Natasha Jain; From Sales Return Manager; From Select Invoice.
- PDF: D487 p1–p6 · SmartPOS: `Views/CashRegisterManagerView.cs`, `Models/StoreSetup.cs`

**D2-130** `PARTIAL` · D542 · `ALREADY_KNOWN` · Wave 2
- Original: How to Receive partial payment against pending invoices — screens and captions in `cbatch_46.md` (4 pages).
- SmartPOS today: Old PDF 021 · DOC-036: Adjust Amount Over Selected Invoices tile exists. PDF Adjust Balance dialog not confirmed.. Source search found: About Us; Access Rights; Backup Database; Bank Transfer; Barcode Printing.
- Change needed: build or align: Add Receive Payment; Columns Received Payment; Exchange. Amount Received; Finance Agency Amazon; Finance Agency empty; From the Customer Info.
- PDF: D542 p1–p4 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-131** `PARTIAL` · D544 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to receive payment from selected Customer from Sales Invoice manager — screens and captions in `cbatch_48.md` (4 pages).
- SmartPOS today: Source match 29/42 captions; missing: Anamika Roy. Alt+C. Customer Email; Billing Mobile Number left-cut; Delivered. Third row; Delivery Status Delivered. Second row. Source search found: About Us; Access Rights; Backup Database; Bank Transfer; Billing Mobile Number.
- Change needed: build or align: Anamika Roy. Alt+C. Customer Email; Billing Mobile Number left-cut; Delivered. Third row; Delivery Status Delivered. Second row; Green Glen Layout; HD Stores. Select Cash Register.
- PDF: D544 p1–p4 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-132** `PARTIAL` · D558 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to record discount given by supplier when clearing pending payments — screens and captions in `cbatch_61.md` (5 pages).
- SmartPOS today: Source match 22/34 captions; missing: Business Lo…; Cash Regist…; Discount Tab; HDAdmin. Cash Register. Source search found: About Us; All Payment; Bank Transfer; Cash Register; Current Payment.
- Change needed: build or align: Business Lo…; Cash Regist…; Discount Tab; HDAdmin. Cash Register; Karnataka. Login HDAdmin. Cash Register right-cut; Manage Sto….
- PDF: D558 p1–p5 · SmartPOS: `Views/MakePaymentsView.cs`, `Models/SetUpModule.cs`

**D2-133** `MISSING` · OLD2 · `ALREADY_KNOWN` · Wave 2
- Original: How to lock POS screen during cash register session — screens and captions in `parent_manuals.md` (3 pages).
- SmartPOS today: Old PDF 145 · DOC-013: Lock Screen not in tool-strip catalogue.. Source search found: Manage Tool Strip.
- Change needed: build or align: Available Buttons Lock Screen; Click Lock Screen; Lock overlay User Name.
- PDF: OLD2 p1–p3 · SmartPOS: `MainWindow.xaml`, `Models/ToolStripCatalogue.cs`

### Pay Now / tenders

**D2-134** `PARTIAL` · D017 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: Configure the system to manually change the printer and sales invoice format while printing the sales invoice — screens and captions in `cbatch_01.md` (8 pages).
- SmartPOS today: Source match 3/9 captions; missing: Format And Printer Setting; Pending Format; Sales Format; Sales Invoice Label. Source search found: Ask For Email Template; Invoice Settings; Sales Invoice.
- Change needed: build or align: Format And Printer Setting; Pending Format; Sales Format; Sales Invoice Label; Sales Invoice Laser; Select Printer.
- PDF: D017 p1–p8 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-135** `PARTIAL` · D021 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: customer management HDPOS smart — screens and captions in `parent_manuals.md` (23 pages).
- SmartPOS today: Source match 22/38 captions; missing: Add Collection Detail; Add Item Price List; Available/Convert Store Credit; Cash Value. Source search found: Add New Loyalty Settings; Business Location; Current Loyalty Points; Current Store Credit; Customer Collection.
- Change needed: build or align: Add Collection Detail; Add Item Price List; Available/Convert Store Credit; Cash Value; Collection Manager; Convert Store Credit In Cash.
- PDF: D021 p1–p23 · SmartPOS: `Views/HiddenModuleForms.cs`, `Views/CustomerManagerView.cs`

**D2-136** `PARTIAL` · D026 · `ALREADY_KNOWN` · Wave 2
- Original: Define loyalty program on item collection — screens and captions in `cbatch_01.md` (7 pages).
- SmartPOS today: Old PDF 005 · DOC-053: Loyalty list exists. Item-collection loyalty (IsUseItemCollection) noted as not built.. Source search found: Add New Loyalty Settings; Customer Collection; Loyalty Redemption Setting; Preference Weightage; Referral Points.
- Change needed: build or align: Set-Up search Loyalty Points. Confirm; program activated. Do you want to startup the.
- PDF: D026 p1–p7 · SmartPOS: `Views/HiddenModuleForms.cs`, `Views/HiddenModuleSpecs.cs`

**D2-137** `WRONG_SCREEN` · D028 · `ALREADY_KNOWN` · Wave 2
- Original: Edit a sales invoice — screens and captions in `cbatch_01.md` (6 pages).
- SmartPOS today: Old PDF 007 · DOC-001: Edit Sales Invoice opens Invoice Details, not the Main Invoice Screen.. Source search found: Edit Sales Invoice; Main Invoice Screen; Sales Invoice.
- Change needed: build or align: Manage Sales Invoice.
- PDF: D028 p1–p6 · SmartPOS: `Views/SalesInvoiceManagerWindow.xaml`, `Views/SettingsDialogs.cs`

**D2-138** `PARTIAL` · D093 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to add Freight Packing charges to GST Invoice — screens and captions in `cbatch_04.md` (6 pages).
- SmartPOS today: Source match 3/6 captions; missing: Add Freight Charges; GST Invoice; Packing Charges items. Source search found: Is Service Item; Sales Price; Tax Collected While Selling.
- Change needed: build or align: Add Freight Charges; GST Invoice; Packing Charges items.
- PDF: D093 p1–p6 · SmartPOS: `Views/ItemFormWindow.xaml`, `Models/InvoiceLine.cs`

**D2-139** `PARTIAL` · D103 · `ALREADY_KNOWN` · Wave 2
- Original: How to add Loyalty Points Settings in HDPOS smart — screens and captions in `cbatch_04.md` (6 pages).
- SmartPOS today: Old PDF 029 · DOC-053: Loyalty redemption settings referenced by Customer Manager. Dedicated first-run message not confirmed.. Source search found: Add New Loyalty Settings; End Date; Is Default; Loyalty Points Settings; Loyalty Redemption Setting.
- Change needed: build or align: Conversion Factor. Loyalty Points Flat Range; Loyalty Points Expire After Days; Loyalty Points Invoice Range Invoice; program activated. Do you want to startup the.
- PDF: D103 p1–p6 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-140** `MISSING` · D113 · `ALREADY_KNOWN` · Wave 2
- Original: How to add opening balance of loyalty points in HDPOS Smart — screens and captions in `cbatch_04.md` (4 pages).
- SmartPOS today: Old PDF 047 · DOC-023: Customer excel import stub.. Source search found: nothing.
- Change needed: build or align: Start Import.
- PDF: D113 p1–p4 · SmartPOS: no source match (search notes: findings captions)

**D2-141** `PARTIAL` · D155 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to cancel issued gift card by deleting the invoice in HDPOS smart — screens and captions in `cbatch_06.md` (9 pages).
- SmartPOS today: Source match 4/7 captions; missing: Manage Gift Card; Pay Now Returnable Amount; Set-Up Sales Invoices. Source search found: Add Item; Delete Invoice; Gift Card; Quick Details.
- Change needed: build or align: Manage Gift Card; Pay Now Returnable Amount; Set-Up Sales Invoices.
- PDF: D155 p1–p9 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/SetUpPages34.cs`

**D2-142** `PARTIAL` · D156 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to cancel issued gift card by Sales Return in HDPOSsmart — screens and captions in `cbatch_06.md` (8 pages).
- SmartPOS today: Source match 5/8 captions; missing: Add New Sales Return; Manage Gift Card; Select Return Cash. Source search found: Add All Items From Invoice; Gift Card; Pay Now; Sales Return; Select Return.
- Change needed: build or align: Add New Sales Return; Manage Gift Card; Select Return Cash.
- PDF: D156 p1–p8 · SmartPOS: `Models/SalesReturnRecord.cs`, `Models/SetUpModule.cs`

**D2-143** `PARTIAL` · D198 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to check customer details from HDPOS Smart billing screen_ — screens and captions in `cbatch_07.md` (4 pages).
- SmartPOS today: Source match 9/18 captions; missing: Buttons Redeem Loyalty Points; Customer. Customer Details; Equivalent Store Credit; Invoice History. Source search found: Advance Amount; Available Credit Limit; Credit Limit; Current Store Credit; Customer Details.
- Change needed: build or align: Buttons Redeem Loyalty Points; Customer. Customer Details; Equivalent Store Credit; Invoice History; Minimum Loyalty Points For Redeem; Second Balance.
- PDF: D198 p1–p4 · SmartPOS: `Models/Customer.cs`, `Views/CustomerManagerView.cs`

**D2-144** `PARTIAL` · D216 · `ALREADY_KNOWN` · Wave 2
- Original: How to clear Other Pending Amount of a supplier_ — screens and captions in `cbatch_08.md` (6 pages).
- SmartPOS today: Old PDF 068 · DOC-048: Make Payment exists. Other Pending Amount checkbox not found.. Source search found: nothing.
- Change needed: build or align: —.
- PDF: D216 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-145** `PARTIAL` · D217 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to clear pending payments of a customer made in two companies — screens and captions in `cbatch_08.md` (12 pages).
- SmartPOS today: Source match 8/14 captions; missing: Add Receive Payment; Alternate Company Name; Contact Details; Receive Payment from Pay Now. Source search found: Business Location; Company Name; Mobile Number; Phone Number; Receive Payment.
- Change needed: build or align: Add Receive Payment; Alternate Company Name; Contact Details; Receive Payment from Pay Now; Up Receive Payment; Website. Create.
- PDF: D217 p1–p12 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-146** `PARTIAL` · D246 · `ALREADY_KNOWN` · Wave 2
- Original: How to create a gift card and make an invoice for it_ — screens and captions in `cbatch_09.md` (7 pages).
- SmartPOS today: Old PDF 080 · DOC-006, DOC-027: Is Gift Card checkbox exists. Gift Card Value / Has Expiry / post-sale Gift Card Number not on item form.. Source search found: Gift Card; Main Invoice; Print Gift Card.
- Change needed: build or align: Gift Card Number. Get Code; Main Invoice. Express Pay; Print Gift Card. OK.
- PDF: D246 p1–p7 · SmartPOS: `Models/SalesReturnRecord.cs`, `Models/SetUpModule.cs`

**D2-147** `PARTIAL` · D275 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to create and print delivery note_ — screens and captions in `cbatch_10.md` (6 pages).
- SmartPOS today: Source match 4/10 captions; missing: Delivered By; Delivery Note To; Invoice Delivery Date; Note. Pick Message. Create. Source search found: Invoice Delivery Details; Invoice Setting; Item Code; Item Name.
- Change needed: build or align: Delivered By; Delivery Note To; Invoice Delivery Date; Note. Pick Message. Create; Receiver's Name; Sr No.
- PDF: D275 p1–p6 · SmartPOS: `Views/InvoiceDetailsWindow.xaml`, `Views/InvoiceDetailsWindow.xaml.cs`

**D2-148** `PARTIAL` · D304 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to create Sales Invoice for In Stat...es with item level tax in HDPOS smart_ — screens and captions in `cbatch_11.md` (8 pages).
- SmartPOS today: Source match 5/8 captions; missing: In State selected; Out State selected; Place of Supply. Source search found: In State; Out State; Print Invoice; Sales Invoice; Save Invoice.
- Change needed: build or align: In State selected; Out State selected; Place of Supply.
- PDF: D304 p1–p8 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/TaxManagerWindow.xaml`

**D2-149** `PLACEHOLDER` · D316 · `ALREADY_KNOWN` · Wave 2
- Original: How to define an offer - Free Item on Invoice Amount — screens and captions in `cbatch_12.md` (6 pages).
- SmartPOS today: Old PDF 096 · DOC-002: Offers can be saved. Apply to bill not built. F12 panel stays empty.. Source search found: nothing.
- Change needed: build or align: Offer Manager; Repeat Discount on Invoice Amount.
- PDF: D316 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-150** `PLACEHOLDER` · D318 · `ALREADY_KNOWN` · Wave 2
- Original: How to define an offer that gives discount on category_ — screens and captions in `cbatch_12.md` (5 pages).
- SmartPOS today: Old PDF 097 · DOC-002: Same offer engine gap.. Source search found: nothing.
- Change needed: build or align: —.
- PDF: D318 p1–p5 · SmartPOS: no source match (search notes: findings captions)

**D2-151** `PARTIAL` · D347 · `ALREADY_KNOWN` · Wave 2
- Original: How to define the offer - Discount on Item — screens and captions in `cbatch_13.md` (8 pages).
- SmartPOS today: Old PDF 108 · DOC-002: Offer save exists. Apply not built.. Source search found: Applicable Only for Selected Customer Collections; Business Location; Customer Groups; Import Items; Item Name.
- Change needed: build or align: Offer Manager; Set Discount Level.
- PDF: D347 p1–p8 · SmartPOS: `Themes/Theme.xaml`, `Views/SetUpForms.cs`

**D2-152** `MISSING` · D354 · `ALREADY_KNOWN` · Wave 2
- Original: How to do bulk edit of customers details — screens and captions in `cbatch_13.md` (7 pages).
- SmartPOS today: Old PDF 114 · DOC-023: No Customer Bulk Edit tile found.. Source search found: Customer Group; Customer Manager.
- Change needed: build or align: Apply Customer Group. Apply Credit Limit.
- PDF: D354 p1–p7 · SmartPOS: `Models/Customer.cs`, `Models/InvoiceLine.cs`

**D2-153** `PARTIAL` · D417 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to exchange an Item for another Item which is of same or higher price — screens and captions in `cbatch_17.md` (6 pages).
- SmartPOS today: Source match 4/6 captions; missing: Accept & Print; Sample CSR. Source search found: Print Invoice; Sales Return; Save & Print Invoice; Save Invoice.
- Change needed: build or align: Accept & Print; Sample CSR.
- PDF: D417 p1–p6 · SmartPOS: `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs`

**D2-154** `PARTIAL` · D419 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to exchange old items for new items in HDPOS — screens and captions in `cbatch_17.md` (11 pages).
- SmartPOS today: Source match 12/23 captions; missing: Add Exchange Purchase Detail; Add Exchange Purchase Detail. Exchange Number; Category Cables; Date. Existing item. Source search found: Adjusted Amount; Business Location; Creation Date; Exchange Number; Item Name.
- Change needed: build or align: Add Exchange Purchase Detail; Add Exchange Purchase Detail. Exchange Number; Category Cables; Date. Existing item; Exchange Date; Exchange Purchase Number.
- PDF: D419 p1–p11 · SmartPOS: `Themes/Theme.xaml`, `Views/HiddenModuleSpecs.cs`

**D2-155** `PARTIAL` · D432 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to generate customer specific coupon(s) — screens and captions in `cbatch_19.md` (3 pages).
- SmartPOS today: Source match 11/29 captions; missing: Add Coupon Details; Apply to All Customers; Apply to Selected Customers; Coupon Creation Date. Source search found: Allowed Use; Coupon Name; Coupon Number; Coupon Usage; Customer Code.
- Change needed: build or align: Add Coupon Details; Apply to All Customers; Apply to Selected Customers; Coupon Creation Date; Coupon Generate Details; Coupon Generate Details columns.
- PDF: D432 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-156** `MISSING` · D434 · `NEW_FROM_DOC2` · Wave 2
- Original: How to generate offer coupons with user defined coupon numbers — screens and captions in `cbatch_19.md` (3 pages).
- SmartPOS today: Source match 1/10 captions; missing: Add Coupon Details; Coupon Generate Details; Coupon Generator; Coupon Name HD Coupons. Source search found: Coupon Usage.
- Change needed: build or align: Add Coupon Details; Coupon Generate Details; Coupon Generator; Coupon Name HD Coupons; Coupons module. Manage Coupon. Add Coupon; Customer Specific Coupons.
- PDF: D434 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-157** `MISSING` · D436 · `NEW_FROM_DOC2` · Wave 2
- Original: How to generate specific number of coupons — screens and captions in `cbatch_19.md` (3 pages).
- SmartPOS today: Source match 1/8 captions; missing: Add Coupon Details; Coupon Generate Details; Customer Specific Coupons; Same Coupons. Source search found: Generate Coupons.
- Change needed: build or align: Add Coupon Details; Coupon Generate Details; Customer Specific Coupons; Same Coupons; Specify Number of Coupons; Status Created.
- PDF: D436 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-158** `SETTING_DEAD` · D442 · `ALREADY_KNOWN` · Wave 2
- Original: How to give sales commission to employee on total sales invoice amount that includes additional charges — screens and captions in `cbatch_20.md` (11 pages).
- SmartPOS today: Old PDF 133 · DOC-032: Settings exist. Billing commission not applied.. Source search found: Advance Amount; Apply Commission to Sales Invoice; Approved Pending; Bank Transfer; Gift Card.
- Change needed: build or align: Department Billing; Designation Manager; Pay Now Invoice; Pay Now tabs.
- PDF: D442 p1–p11 · SmartPOS: `Views/SettingsDialogs.cs`, `ViewModels/PaymentDetailViewModel.cs`

**D2-159** `PARTIAL` · D465 · `ALREADY_KNOWN` · Wave 2
- Original: how to issue gift card to a customer — screens and captions in `cbatch_21.md` (4 pages).
- SmartPOS today: Old PDF 202 · DOC-054: Issue Gift Card form exists. Print Gift Card not built.. Source search found: Gift Card; Issue Gift Card; Main Invoice Screen; Print Gift Card; Show All.
- Change needed: build or align: Item Name Gift Card; Manage Gift Card; PM Has Gift Card; Show Cancelled Gift Card; Show Expired Gift Card; Show Issued Gift Card.
- PDF: D465 p1–p4 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-160** `PARTIAL` · D471 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to know how many loyalty points a customer has (1) — screens and captions in `cbatch_25.md` (2 pages).
- SmartPOS today: Source match 22/34 captions; missing: City Bengaluru; Customer Name Natasha Jain; Customer Natasha Jain; From Customer Manager Screen. Source search found: Anniversary Date; Birth Date; Business Location; Cash Register; Credit Points.
- Change needed: build or align: City Bengaluru; Customer Name Natasha Jain; Customer Natasha Jain; From Customer Manager Screen; Is Enr... Loyalt.... Rows; Is Enrolled For Loyalty Points checked.
- PDF: D471 p1–p2 · SmartPOS: `Views/CustomerManagerView.cs`, `Themes/Theme.xaml`

**D2-161** `PARTIAL` · D472 · `ALREADY_KNOWN` · Wave 2
- Original: How to know how many loyalty points a customer has — screens and captions in `cbatch_25.md` (3 pages).
- SmartPOS today: Old PDF 144 · DOC-053: Loyalty points on customer exist. View Loyalty Transaction tile not confirmed.. Source search found: Anniversary Date; Birth Date; Cash Register; Customer Details; Customer Group Name.
- Change needed: build or align: Customer Name Deepa; Customer Purchase History; From Customer Manager; Login HDAdmin; Loyalty Number. Rows; Rcv Payment.
- PDF: D472 p1–p3 · SmartPOS: `Views/CustomerManagerView.cs`, `Themes/Theme.xaml`

**D2-162** `PARTIAL` · D481 · `ALREADY_KNOWN` · Wave 2
- Original: How to make a sales invoice using multiple credit cards (by collecting commission from customer) — screens and captions in `cbatch_28.md` (11 pages).
- SmartPOS today: Old PDF 147 · DOC-008: Card tab is single-card. Settings for multiple cards exist and appear unused.. Source search found: About Us; Accept Barcode in Item Name; Accept Search Code in Item Name; Access Req; Additional Licenses.
- Change needed: build or align: Add Card; Add Card For Payment; Bank Name Axis Bank; Bank Name SBI Bank; Card Commission Amount; Card Holder Name Varshini.
- PDF: D481 p1–p11 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-163** `PARTIAL` · D482 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to make a sales invoice using multiple credit cards (without collecting commission from customer) — screens and captions in `cbatch_29.md` (9 pages).
- SmartPOS today: Source match 9/20 captions; missing: Add Card; Axis Bank; Bank Name SBI Bank; Card Holder Name Prasana. Source search found: Cash Register; Collect Credit Card; Credit Card; General Settings; Invoice Settings.
- Change needed: build or align: Add Card; Axis Bank; Bank Name SBI Bank; Card Holder Name Prasana; Customer Lakshman Rao; From General Settings.
- PDF: D482 p1–p9 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-164** `PARTIAL` · D483 · `ALREADY_KNOWN` · Wave 2
- Original: How to make a sales invoice with multiple food coupons — screens and captions in `cbatch_29.md` (4 pages).
- SmartPOS today: Old PDF 148 · DOC-009: Food Coupon tab is a single amount. Multiple-coupon setting unused.. Source search found: Always Show; CODE FORMAT; Cash Register; DATE FORMAT; Decimal Points in Qty.
- Change needed: build or align: Add Food Coupon For Payment; Back Days; Back Months; Check Sum Length; EMAIL SETTINGS; Food Coupon Sodexo.
- PDF: D483 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-165** `PARTIAL` · D486 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to make a sales return by issuing a gift card — screens and captions in `cbatch_30.md` (8 pages).
- SmartPOS today: Source match 52/86 captions; missing: Add New Item sample; Add New Sales Return; Category Gift Voucher; Create Gift Card. Source search found: Add Item Price; Bank Acco; Cash Register; Create & Clone; Create & Continue.
- Change needed: build or align: Add New Item sample; Add New Sales Return; Category Gift Voucher; Create Gift Card; Create Sales Return; Create Sales Return using Gift Card.
- PDF: D486 p1–p8 · SmartPOS: `Views/ItemFormWindow.xaml`, `Models/SetUpModule.cs`

**D2-166** `PARTIAL` · D488 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to make a sales return with store credit — screens and captions in `cbatch_30.md` (4 pages).
- SmartPOS today: Source match 8/16 captions; missing: Accept & Print; Add New Sales Return; Customer Sujana RK; From Sales Return Manager. Source search found: Cash Register; New Sales Return; Pay Supplier; Receive Item; Sales Invoice.
- Change needed: build or align: Accept & Print; Add New Sales Return; Customer Sujana RK; From Sales Return Manager; Login HDAdmin; New Sales Return sample.
- PDF: D488 p1–p4 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-167** `PARTIAL` · D531 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to print your barcode stickers with encrypted purchase price using Rate Card in HDPOS smart — screens and captions in `cbatch_41.md` (7 pages).
- SmartPOS today: Source match 34/50 captions; missing: Add New Sticker Sheet Setting. Crop; Add Sticker Sheet Setting; Barcode Printing. Bottom; HDAdmin. Cash Register. Source search found: About Us; Access Rights; Add New Sticker Sheet Setting; Backup Database; Batch Number.
- Change needed: build or align: Add New Sticker Sheet Setting. Crop; Add Sticker Sheet Setting; Barcode Printing. Bottom; HDAdmin. Cash Register; JAHKGF. Celio Blue Solid Shorts L; Medium Sized Stickers.
- PDF: D531 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `ViewModels/BillingViewModel.cs`

**D2-168** `PARTIAL` · D536 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to receive an Advance Payment from the customer — screens and captions in `cbatch_42.md` (3 pages).
- SmartPOS today: Source match 31/45 captions; missing: Aaya. Other Pending Amount; Adjust Balance. Payment Detail tabs; Advance Payment; Advance Receive Payment. Source search found: About Us; Actual Penalty Amount; Adjusted Amount; Adjusted Penalty Amount; Advance amount.
- Change needed: build or align: Aaya. Other Pending Amount; Adjust Balance. Payment Detail tabs; Advance Payment; Advance Receive Payment; Arrow on Set-Up; Cancel. Note empty. Pick Message.
- PDF: D536 p1–p3 · SmartPOS: `Themes/Theme.xaml`, `Views/ReceivePaymentWindow.xaml`

**D2-169** `PARTIAL` · D663 · `NEW_DETAIL_FROM_DOC2` · Wave 2
- Original: How to use JIOMONEY as Payment Mode in HDPOSSmart — screens and captions in `cbatch_79.md` (8 pages).
- SmartPOS today: Source match 41/77 captions; missing: Activation Code; Add JioMoney Activation Code; Advance Booking Amt; Customer Item. Application tab. Source search found: Advance Functionalities; All Documents; Back Date; Bank Transfer; Billing Window.
- Change needed: build or align: Activation Code; Add JioMoney Activation Code; Advance Booking Amt; Customer Item. Application tab; Dealer Id; Dealer Name.
- PDF: D663 p1–p8 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

### Billing screen

**D2-170** `PARTIAL` · D005 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: Apply manual discount on an item in a sale transaction — screens and captions in `cbatch_01.md` (11 pages).
- SmartPOS today: Source match 9/15 captions; missing: Add Manual Discount; Apply Discount After Tax; Discount Amount Before Tax; Discounted Total Sales Price. Source search found: Discount Amount; Discount Amount After Tax; Discount Percentage; Invoice Settings; Item Name.
- Change needed: build or align: Add Manual Discount; Apply Discount After Tax; Discount Amount Before Tax; Discounted Total Sales Price; Original Item Sales Price; Total Item Sales Price After Tax.
- PDF: D005 p1–p11 · SmartPOS: `Views/SpotDiscountWindow.xaml`, `Views/SettingsDialogs.cs`

**D2-171** `PARTIAL` · D014 · `ALREADY_KNOWN` · Wave 1
- Original: Clone or copy an existing sales Invoice — screens and captions in `cbatch_01.md` (5 pages).
- SmartPOS today: Old PDF 003 · DOC-035: Clone Invoice copies into a new bill. Full Main Invoice Screen round-trip not opened this pass.. Source search found: Main Invoice Screen; Sales Invoice.
- Change needed: build or align: Manage Sales Invoice.
- PDF: D014 p1–p5 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-172** `MISSING` · D039 · `NEW_FROM_DOC2` · Wave 1
- Original: HDPOS Specify the order to read barcode of an item having multiple barcodes_ — screens and captions in `cbatch_02.md` (7 pages).
- SmartPOS today: Source match 0/3 captions; missing: Alternate Barcode. Move up/down. Save; Custom Field Barcode; To Scan From Barcode Settings. Source search found: nothing.
- Change needed: build or align: Alternate Barcode. Move up/down. Save; Custom Field Barcode; To Scan From Barcode Settings.
- PDF: D039 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-173** `MISSING` · D045 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How can I check which sales invoice number is missing in a sequence — screens and captions in `cbatch_02.md` (4 pages).
- SmartPOS today: Source match 1/6 captions; missing: Load Missing Numbers. Grid Prefix; Manage Sales Invoice; Missing Absolute Invoice; Missing Absolute Invoice Number. Source search found: Sales Invoice.
- Change needed: build or align: Load Missing Numbers. Grid Prefix; Manage Sales Invoice; Missing Absolute Invoice; Missing Absolute Invoice Number; Missing Document Number. Close.
- PDF: D045 p1–p4 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-174** `MISSING` · D052 · `ALREADY_KNOWN` · Wave 1
- Original: How do I apply sales tax on invoice level for In State and Out State sales — screens and captions in `cbatch_02.md` (10 pages).
- SmartPOS today: Old PDF 012 · DOC-015: No invoice-level In State / Out State tax controls on MainWindow.. Source search found: General Settings; Sales Invoice.
- Change needed: build or align: Apply To Complete Sales Invoice; Apply To Selected Sales Invoice; Information GST tax; Invoice Tax Manager; Use Invoice.
- PDF: D052 p1–p10 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-175** `MISSING` · D063 · `ALREADY_KNOWN` · Wave 1
- Original: How to add a customer only by providing mobile number — screens and captions in `cbatch_03.md` (4 pages).
- SmartPOS today: Old PDF 030 · DOC-033: Mobile-only add from billing not found.. Source search found: First Name; Mobile Number.
- Change needed: build or align: —.
- PDF: D063 p1–p4 · SmartPOS: `Views/CustomerManagerView.cs`, `Views/SupplierManagerView.cs`

**D2-176** `PARTIAL` · D127 · `ALREADY_KNOWN` · Wave 1
- Original: How to apply a Price List for a customer Group — screens and captions in `cbatch_05.md` (18 pages).
- SmartPOS today: Old PDF 050 · DOC-056: Groups, price lists, and Use Customer Group Price exist. Billing apply not opened.. Source search found: Customer Manager; Group Name; Invoice Setting; Invoice Settings; Price List.
- Change needed: build or align: Add Item Price List; Add New Price; Assign Customer to Customer Group; Create Customer Group; Create Price list; Customer Group Section.
- PDF: D127 p1–p18 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Models/Customer.cs`

**D2-177** `PARTIAL` · D131 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to apply multiple prices for an item — screens and captions in `cbatch_05.md` (8 pages).
- SmartPOS today: Source match 4/7 captions; missing: Item Additional Price Manager; No MRP; Up Price List. Source search found: Add Price List; Basic Price; Printed MRP; Sales Price.
- Change needed: build or align: Item Additional Price Manager; No MRP; Up Price List.
- PDF: D131 p1–p8 · SmartPOS: `Views/SetUpPages34.cs`, `Views/SpotDiscountWindow.xaml`

**D2-178** `MISSING` · D134 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to apply TCS at the time of Sales Invoice and GRN in HDPOS smart — screens and captions in `cbatch_05.md` (5 pages).
- SmartPOS today: Source match 2/8 captions; missing: Add Simple GRN; Apply To Complete Sales Invoice; Apply To Selected Items; Apply To Selected Items. OK. Source search found: Sales Invoice; Sales Invoice Details.
- Change needed: build or align: Add Simple GRN; Apply To Complete Sales Invoice; Apply To Selected Items; Apply To Selected Items. OK; Settings General; Use Invoice.
- PDF: D134 p1–p5 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-179** `PARTIAL` · D139 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to assign a warehouse to a customer in HDPOS smart — screens and captions in `cbatch_05.md` (13 pages).
- SmartPOS today: Source match 4/6 captions; missing: General Settings All Documents Customer Definition; Save. Warehouses Add New Warehouse. Source search found: Add Customer; General Settings; Pay Now Save; Transfer Stock.
- Change needed: build or align: General Settings All Documents Customer Definition; Save. Warehouses Add New Warehouse.
- PDF: D139 p1–p13 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Views/CustomerManagerView.cs`

**D2-180** `PARTIAL` · D144 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to assign label number for an Item while making an invoice — screens and captions in `cbatch_05.md` (3 pages).
- SmartPOS today: Source match 4/8 captions; missing: Select Label; Select Label section; Validate Label; Validate Label Number. Source search found: Add Labels; Item Name; Item Quantity; Number of Label.
- Change needed: build or align: Select Label; Select Label section; Validate Label; Validate Label Number.
- PDF: D144 p1–p3 · SmartPOS: `Views/HiddenModuleForms.cs`, `Views/HiddenModuleSpecs.cs`

**D2-181** `MISSING` · D152 · `ALREADY_KNOWN` · Wave 1
- Original: How to break an invoice item in HDPOS smart — screens and captions in `cbatch_06.md` (13 pages).
- SmartPOS today: Old PDF 058 · DOC-016: break_item is a tool-strip NotBuilt action.. Source search found: ADD GRN; Break Invoice; Break Invoice Item; Main Screen; Manage Stock.
- Change needed: build or align: Add Item. Main Item Details; Break. Break Invoice Item window; Invoice Item Jewelry Box; Jewelry Box increased; Main Item Details; Set-Up Items.
- PDF: D152 p1–p13 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Services/StoreData.HiddenModules.cs`

**D2-182** `PARTIAL` · D153 · `ALREADY_KNOWN` · Wave 1
- Original: How to buy an item as a pack and sell it as a pack or individual piece- For Retail Store — screens and captions in `cbatch_06.md` (6 pages).
- SmartPOS today: Old PDF 059 · DOC-041: Auto Make checkbox exists. Auto Break billing not confirmed.. Source search found: nothing.
- Change needed: build or align: BOM Management for Pen; BOM item Reynolds Pen; Is Auto Break. Pen packet; Reynolds Pen.
- PDF: D153 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-183** `MISSING` · D161 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to change Customer of an existing invoice — screens and captions in `cbatch_06.md` (3 pages).
- SmartPOS today: Source match 1/6 captions; missing: Change Invoice; Change Invoice Customer. Invoice No; Customer. OK; Sales Invoices. Select invoice. Source search found: Change Customer.
- Change needed: build or align: Change Invoice; Change Invoice Customer. Invoice No; Customer. OK; Sales Invoices. Select invoice; View Sales Invoice.
- PDF: D161 p1–p3 · SmartPOS: `Models/SavedInvoice.cs`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-184** `PARTIAL` · D171 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to change sales tax for multiple items for running invoice — screens and captions in `cbatch_06.md` (3 pages).
- SmartPOS today: Source match 2/5 captions; missing: Apply Button; Apply To Complete Sales Invoice; Invoice Tax Manager. Source search found: Manage Tool Strip Button; Tool Strip Button.
- Change needed: build or align: Apply Button; Apply To Complete Sales Invoice; Invoice Tax Manager.
- PDF: D171 p1–p3 · SmartPOS: `MainWindow.xaml`, `Models/ToolStripCatalogue.cs`

**D2-185** `PARTIAL` · D172 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to change sales tax of an item while making a sales return_ — screens and captions in `cbatch_06.md` (5 pages).
- SmartPOS today: Source match 3/6 captions; missing: Add New Sales Return; Change Sales Tax Return; OK. Accept. Source search found: Sales Return; Sales Return Manager; Tax Manager.
- Change needed: build or align: Add New Sales Return; Change Sales Tax Return; OK. Accept.
- PDF: D172 p1–p5 · SmartPOS: `Models/SalesReturnRecord.cs`, `Themes/Theme.xaml`

**D2-186** `SETTING_DEAD` · D180 · `ALREADY_KNOWN` · Wave 1
- Original: How to change the logo in HDPOSsmart — screens and captions in `cbatch_07.md` (6 pages).
- SmartPOS today: Old PDF 062 · DOC-066: Change Logo link exists in SettingsLayouts; apply path reports not built.. Source search found: General Settings.
- Change needed: build or align: Change Logo. Select logo. Apply.
- PDF: D180 p1–p6 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-187** `PARTIAL` · D188 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to change the sales tax of an item while making a sales invoice_ — screens and captions in `cbatch_07.md` (6 pages).
- SmartPOS today: Source match 3/6 captions; missing: Apply To Selected Items; Change Sales Tax. Invoice Tax Manager; Invoice Tax Manager. Source search found: Manage Tool Strip Button; Pay Now; Save Invoice.
- Change needed: build or align: Apply To Selected Items; Change Sales Tax. Invoice Tax Manager; Invoice Tax Manager.
- PDF: D188 p1–p6 · SmartPOS: `MainWindow.xaml`, `Models/ToolStripCatalogue.cs`

**D2-188** `PARTIAL` · D295 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to create Loading Document in HDPOS smart_ — screens and captions in `cbatch_11.md` (8 pages).
- SmartPOS today: Source match 5/14 captions; missing: After creating Container Stock Transfer; Document Details; From Material Loadings window; Goods Distribution Settings. Source search found: Business Location; Container Stock; Is Customer; Sales Invoice; Select Customer.
- Change needed: build or align: After creating Container Stock Transfer; Document Details; From Material Loadings window; Goods Distribution Settings; Loading Document Details; To create Loading Document.
- PDF: D295 p1–p8 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-189** `MISSING` · D320 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to define BOM of an Item and make Sales Invoice — screens and captions in `cbatch_12.md` (7 pages).
- SmartPOS today: Source match 1/6 captions; missing: Boneless Meat; Click on OK; Labor Charge; Manage Stock Manager. Source search found: Sales Invoice.
- Change needed: build or align: Boneless Meat; Click on OK; Labor Charge; Manage Stock Manager; Suggested Basic Sales Price.
- PDF: D320 p1–p7 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-190** `MISSING` · D368 · `NEW_FROM_DOC2` · Wave 1
- Original: How to do Loading Document settings in HDPOS smart — screens and captions in `cbatch_14.md` (4 pages).
- SmartPOS today: Source match 0/3 captions; missing: Loading Document tab; Loading Sequence Print Setting Report; Tray Setting. Source search found: nothing.
- Change needed: build or align: Loading Document tab; Loading Sequence Print Setting Report; Tray Setting.
- PDF: D368 p1–p4 · SmartPOS: no source match (search notes: findings captions)

**D2-191** `PARTIAL` · D373 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to do Pictorial Billing in HDPOS smart — screens and captions in `cbatch_15.md` (9 pages).
- SmartPOS today: Source match 5/8 captions; missing: Flavors Butter; Show Filters; Size Large. Source search found: Cancel Invoice; Hold Invoice; Pay Now; Pick Held Invoice; Show Categories.
- Change needed: build or align: Flavors Butter; Show Filters; Size Large.
- PDF: D373 p1–p9 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-192** `PARTIAL` · D380 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to do settings for search with stock on the main screen — screens and captions in `cbatch_15.md` (8 pages).
- SmartPOS today: Source match 8/13 captions; missing: Barcode Exact Match; Invoice Settings Apply; Item User Fields; Searchcode Exact Match. Source search found: Category Name; Fields to Search; Invoice Settings; Sales Price; Show Zero Item Stock.
- Change needed: build or align: Barcode Exact Match; Invoice Settings Apply; Item User Fields; Searchcode Exact Match; Show Zero Item Stock. Save.
- PDF: D380 p1–p8 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-193** `PARTIAL` · D397 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to edit advance booking document with delivery date — screens and captions in `cbatch_16.md` (9 pages).
- SmartPOS today: Source match 4/9 captions; missing: Advance Booking Delivery Details; Change Item Quantity dialog. Change; Deliver By Date; On Exact Date. Source search found: Cancel Invoice; Hold Invoice; Pay Now; Pick Held Invoice.
- Change needed: build or align: Advance Booking Delivery Details; Change Item Quantity dialog. Change; Deliver By Date; On Exact Date; Overpay shows Returnable Amount.
- PDF: D397 p1–p9 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-194** `PARTIAL` · D406 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to edit the sales tax of an item while making a sales invoice — screens and captions in `cbatch_16.md` (7 pages).
- SmartPOS today: Source match 4/7 captions; missing: Help Text; New Sales Price. OK; Show Tax Details. Source search found: Base Price; Tax Amount; Tax Name; Tax Percent.
- Change needed: build or align: Help Text; New Sales Price. OK; Show Tax Details.
- PDF: D406 p1–p7 · SmartPOS: `MainWindow.xaml`, `Models/Product.cs`

**D2-195** `PARTIAL` · D410 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to enter details of Goods Delivered after invoice is made — screens and captions in `cbatch_16.md` (6 pages).
- SmartPOS today: Source match 2/5 captions; missing: Invoice Delivery Date; Pick Message. Create; Receiver's Name. Source search found: Invoice Delivery Details; Sales Invoice Manager.
- Change needed: build or align: Invoice Delivery Date; Pick Message. Create; Receiver's Name.
- PDF: D410 p1–p6 · SmartPOS: `Views/InvoiceDetailsWindow.xaml`, `Views/InvoiceDetailsWindow.xaml.cs`

**D2-196** `PARTIAL` · D411 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to enter goods delivery delivery notes against sales invoice — screens and captions in `cbatch_17.md` (7 pages).
- SmartPOS today: Source match 8/17 captions; missing: After Yes; Columns include Delivery Status; Filters Show Invoices Only; Invoice Delivery Date. Source search found: Employee Login; Invoice Delivery Details; Invoice Reference Number; Main Invoice Screen; Not Delivered.
- Change needed: build or align: After Yes; Columns include Delivery Status; Filters Show Invoices Only; Invoice Delivery Date; Is Take Away; No Delivery Details.
- PDF: D411 p1–p7 · SmartPOS: `Views/InvoiceDetailsWindow.xaml`, `Views/SettingsLayouts.cs`

**D2-197** `PARTIAL` · D430 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to find an item with Search Code while making an invoice — screens and captions in `cbatch_18.md` (8 pages).
- SmartPOS today: Source match 11/16 captions; missing: Category Breakfast & Cereals; Enter Barcode; Invoice Settings tabs; Name Organic Multigrain Flakes. Source search found: Bottom Panels; By Barcode; By Name; By Search Code; Customer Display Settings.
- Change needed: build or align: Category Breakfast & Cereals; Enter Barcode; Invoice Settings tabs; Name Organic Multigrain Flakes; Sales Price. Create.
- PDF: D430 p1–p8 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-198** `PARTIAL` · D446 · `NEW_FROM_DOC2` · Wave 1
- Original: How to handle multiple pricelists for a manual batch item — screens and captions in `cbatch_20.md` (6 pages).
- SmartPOS today: Source match 16/31 captions; missing: Add Item Price List; Add New Price; Add Opening Stock With Batch; After batch OK. Source search found: Add Opening Stock; Add Price List; Applicable Only For Selected Customer Groups; Applicable To All Business Locations; Applicable To All Customer Groups.
- Change needed: build or align: Add Item Price List; Add New Price; Add Opening Stock With Batch; After batch OK; Business Location Gobal Retails; Cancel. Note.
- PDF: D446 p1–p6 · SmartPOS: `Views/ItemFormWindow.xaml`, `Views/SetUpForms.cs`

**D2-199** `PARTIAL` · D448 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to hide time stamp from all documents in HDPOS smart — screens and captions in `cbatch_20.md` (3 pages).
- SmartPOS today: Source match 3/8 captions; missing: Date Format dd/MM/yyyy; Manage Sales Invoice; Sample Invoice; Select `No Time`. Apply. Source search found: Date Format Setting; No Time; Sales Invoice.
- Change needed: build or align: Date Format dd/MM/yyyy; Manage Sales Invoice; Sample Invoice; Select `No Time`. Apply; Time Format list.
- PDF: D448 p1–p3 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-200** `PARTIAL` · D490 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to make an Advance Booking with Zero Grand Total — screens and captions in `cbatch_30.md` (6 pages).
- SmartPOS today: Source match 21/36 captions; missing: Advance Booking Date; Advance Booking Delivery Details; Apply Delivery Date; Customer Sindhura Gowda. Source search found: Advance B; Allow Advance Booking Document with Zero Booking Amount; Allow Invoice; Allow Invoice or Advance Booking with Zero Grand Total; Cash Register.
- Change needed: build or align: Advance Booking Date; Advance Booking Delivery Details; Apply Delivery Date; Customer Sindhura Gowda; Deliver By Date; Delivery Mode Courier. OK.
- PDF: D490 p1–p6 · SmartPOS: `Views/SettingsDialogs.cs`, `Models/SetUpModule.cs`

**D2-201** `PARTIAL` · D492 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to make an invoice with your choice of invoice number and date — screens and captions in `cbatch_31.md` (3 pages).
- SmartPOS today: Source match 2/6 captions; missing: Change Date unchecked; Change Number unchecked; Invoice#; Login HDAdmin. Source search found: Cash Register; Main Invoice.
- Change needed: build or align: Change Date unchecked; Change Number unchecked; Invoice#; Login HDAdmin.
- PDF: D492 p1–p3 · SmartPOS: `MainWindow.xaml`, `Themes/Theme.xaml`

**D2-202** `PARTIAL` · D496 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to make changes in an existing Sales Invoice — screens and captions in `cbatch_31.md` (5 pages).
- SmartPOS today: Source match 14/21 captions; missing: Customer Rakesh D; Estimate Doc Number; From Main Invoice; Login HDAdmin. Source search found: Cash Register; Customer Email; Customer Name; Edit Sales Invoice; Grand Total.
- Change needed: build or align: Customer Rakesh D; Estimate Doc Number; From Main Invoice; Login HDAdmin; Manage Sales Invoice; Priya Sahas.
- PDF: D496 p1–p5 · SmartPOS: `MainWindow.xaml`, `Views/SalesInvoiceManagerWindow.xaml`

**D2-203** `PARTIAL` · D508 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to make Sales Invoice of items with tax structure using basic price range in HDPOSsmart — screens and captions in `cbatch_33.md` (3 pages).
- SmartPOS today: Source match 14/25 captions; missing: Add Spot Discount Details; Apply Discount After Tax unchecked; Apply Discount Before Tax checked; Customer Anamika Deshpande. Source search found: Cash Register; Current Invoice; Discount Amount; Discount Percentage; In State.
- Change needed: build or align: Add Spot Discount Details; Apply Discount After Tax unchecked; Apply Discount Before Tax checked; Customer Anamika Deshpande; Customer Anamika Deshpande. Bottom; In State selected.
- PDF: D508 p1–p3 · SmartPOS: `Views/SpotDiscountWindow.xaml`, `Models/SetUpModule.cs`

**D2-204** `PARTIAL` · D534 · `ALREADY_KNOWN` · Wave 1
- Original: How to rearrange buttons on main screen tool strip_ — screens and captions in `cbatch_42.md` (5 pages).
- SmartPOS today: Old PDF 162 · DOC-037: Manage Tool Strip exists. Copy layout not built. Many available buttons are NotBuilt.. Source search found: Add Customer Item; Add Invoice; Add Invoice Item Note; Add Label; Add New FA Transaction.
- Change needed: build or align: AMC Manager; Appointment Manager; Change Sales Tax; Current Cash Register Amount Details; Edit Sales Tax; FA Transaction Manager.
- PDF: D534 p1–p5 · SmartPOS: `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs`

**D2-205** `PARTIAL` · D537 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to receive an email of every invoice made in your store — screens and captions in `cbatch_43.md` (5 pages).
- SmartPOS today: Source match 38/59 captions; missing: ADDITIONAL LICENCES; APPOINTMT FIELDS; Advance Booking Email; Appointment Email. Source search found: Allow Invoice; Ask For Email Template; Available On Invoice; CATEGORY TREE; CLOUD SETTINGS.
- Change needed: build or align: ADDITIONAL LICENCES; APPOINTMT FIELDS; Advance Booking Email; Appointment Email; C.I. FIELDS; Cheque Email.
- PDF: D537 p1–p5 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-206** `PARTIAL` · D570 · `NEW_DETAIL_FROM_DOC2` · Wave 1
- Original: How to restart the sales invoice number from one — screens and captions in `cbatch_66.md` (3 pages).
- SmartPOS today: Source match 7/17 captions; missing: Business Location Prefix HDI; Document Prefix -INV; Estimate Inv Number; HDI--Business Location Prefix. Source search found: Business Location; Customer Name; Estimate Date; Inv Number; Invoice Date.
- Change needed: build or align: Business Location Prefix HDI; Document Prefix -INV; Estimate Inv Number; HDI--Business Location Prefix; Manage Sales Invoice; Mobile Numb….
- PDF: D570 p1–p3 · SmartPOS: `Views/SalesInvoiceManagerWindow.xaml`, `Themes/Theme.xaml`

### Purchasing / GRN / supplier

**D2-207** `WRONG_SCREEN` · D066 · `ALREADY_KNOWN` · Wave 4
- Original: How to add a purchase return entry — screens and captions in `cbatch_03.md` (5 pages).
- SmartPOS today: Old PDF 031 · DOC-020: Purchase Returns is a list form, not Purchase Return Details.. Source search found: Item Name; Item Selection; Purchase Return; Purchase Return Manager; Select Business Location.
- Change needed: build or align: Create Purchase Return Details; Purchase Return Details; Purchase Return Number auto; Select GRN. Outstanding Balance of Supplier; Show Images. Save.
- PDF: D066 p1–p5 · SmartPOS: `Models/ToolStripCatalogue.cs`, `MainWindow.xaml.cs`

**D2-208** `MISSING` · D076 · `ALREADY_KNOWN` · Wave 4
- Original: How to add attachment in GRN — screens and captions in `cbatch_03.md` (8 pages).
- SmartPOS today: Old PDF 038 · DOC-046: GRN attachments not built.. Source search found: Edit GRN; GRN Manager.
- Change needed: build or align: —.
- PDF: D076 p1–p8 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/GrnManagerView.xaml`

**D2-209** `MISSING` · D078 · `NEW_FROM_DOC2` · Wave 4
- Original: How to add Business Location Customer and Supplier GSTIN number in HDPOS smart — screens and captions in `cbatch_03.md` (7 pages).
- SmartPOS today: Source match 0/3 captions; missing: Business Location Edit; Save. Manage Supplier GSTIN column; Update. Customer Edit GSTIN. Source search found: nothing.
- Change needed: build or align: Business Location Edit; Save. Manage Supplier GSTIN column; Update. Customer Edit GSTIN.
- PDF: D078 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-210** `MISSING` · D085 · `NEW_FROM_DOC2` · Wave 4
- Original: How to add Custome and Supplier GSTIN number through excel upload in HDPOS smart — screens and captions in `cbatch_03.md` (11 pages).
- SmartPOS today: Source match 0/3 captions; missing: Manage Customer Export Customer List; Manage Supplier Export Supplier List; Success Customer List. Source search found: nothing.
- Change needed: build or align: Manage Customer Export Customer List; Manage Supplier Export Supplier List; Success Customer List.
- PDF: D085 p1–p11 · SmartPOS: no source match (search notes: findings captions)

**D2-211** `PARTIAL` · D091 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to add Freight and Packing charges in Received Item Entry in HDPOS smart — screens and captions in `cbatch_04.md` (6 pages).
- SmartPOS today: Source match 3/5 captions; missing: Billing/Receive Items; Packing Charges. Source search found: Change Price; Sales Price; Tax Detail.
- Change needed: build or align: Billing/Receive Items; Packing Charges.
- PDF: D091 p1–p6 · SmartPOS: `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs`

**D2-212** `MISSING` · D100 · `ALREADY_KNOWN` · Wave 4
- Original: How to add Label numbers for an Item while making a GRN in HDPOS smart — screens and captions in `cbatch_04.md` (3 pages).
- SmartPOS today: Old PDF 028 · DOC-022: GRN Ctrl+L / Add Labels not built.. Source search found: Add Labels; Has Label.
- Change needed: build or align: Add Item Label; Add Simple GRN. Has Label; GRN Item Details Has Label.
- PDF: D100 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-213** `WRONG_SCREEN` · D249 · `ALREADY_KNOWN` · Wave 4
- Original: How to create a Make Plan document in HDPOS smart_ — screens and captions in `cbatch_09.md` (11 pages).
- SmartPOS today: Old PDF 077 · DOC-011: Make Plans is a simple document. PDF child windows missing.. Source search found: nothing.
- Change needed: build or align: Create GRN; Create Stock; Create Stock Transfer; Create Stock Transfer Request; Current Quantity; Export Short Stock.
- PDF: D249 p1–p11 · SmartPOS: no source match (search notes: findings captions)

**D2-214** `PARTIAL` · D260 · `ALREADY_KNOWN` · Wave 4
- Original: How to create a simple GRN (Purchase Entry) in HDPOS smart_ — screens and captions in `cbatch_09.md` (6 pages).
- SmartPOS today: Old PDF 084 · DOC-049: GRN window exists. Pay In Cash / total discount not fully confirmed.. Source search found: nothing.
- Change needed: build or align: Save & Print. Same Pending.
- PDF: D260 p1–p6 · SmartPOS: no source match (search notes: findings captions)

**D2-215** `PLACEHOLDER` · D286 · `ALREADY_KNOWN` · Wave 4
- Original: How to create GRN against Purchase Order in HDPOS smart_ — screens and captions in `cbatch_10.md` (6 pages).
- SmartPOS today: Old PDF 072 · DOC-003: Checkbox exists; click says receiving with existing PO is not built yet.. Source search found: Business Location; Save & Print.
- Change needed: build or align: New General PO Screen.
- PDF: D286 p1–p6 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-216** `MISSING` · D301 · `NEW_FROM_DOC2` · Wave 4
- Original: How to create Receive Item Entry for In State Out State with item level purchase tax in HDPOSsmart — screens and captions in `cbatch_11.md` (4 pages).
- SmartPOS today: Source match 0/4 captions; missing: Click on Save; From Receive Item Manager; Inter State or Intra State; Use Item Level Tax. Source search found: nothing.
- Change needed: build or align: Click on Save; From Receive Item Manager; Inter State or Intra State; Use Item Level Tax.
- PDF: D301 p1–p4 · SmartPOS: no source match (search notes: findings captions)

**D2-217** `PARTIAL` · D302 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: how to create RIE through excel — screens and captions in `cbatch_11.md` (9 pages).
- SmartPOS today: Source match 3/8 captions; missing: Allow Special Characters in Barcode; Godown Name; Item Template Wizard; Start Import. Source search found: ITEM NAME; PURCHASE PRICE; Purchase Price.
- Change needed: build or align: Allow Special Characters in Barcode; Godown Name; Item Template Wizard; Start Import; Uploading Items.
- PDF: D302 p1–p9 · SmartPOS: `Models/Product.cs`, `Models/ToolStripCatalogue.cs`

**D2-218** `MISSING` · D365 · `ALREADY_KNOWN` · Wave 4
- Original: How to do excel upload of Suppliers into HDPOS smart — screens and captions in `cbatch_14.md` (9 pages).
- SmartPOS today: Old PDF 118 · DOC-023: Supplier excel upload not built.. Source search found: nothing.
- Change needed: build or align: Start Import.
- PDF: D365 p1–p9 · SmartPOS: no source match (search notes: findings captions)

**D2-219** `MISSING` · D374 · `ALREADY_KNOWN` · Wave 4
- Original: How to do purchase return of many items with excel upload — screens and captions in `cbatch_15.md` (9 pages).
- SmartPOS today: Old PDF 119 · DOC-020: Purchase return document and excel upload missing.. Source search found: Available Stock; Purchase Return; Purchase Return Manager; Save & Print.
- Change needed: build or align: Create Purchase Returns Details; Create Template; Enter Weight Kg; Excel columns BARCODE; Maximum Return; Maximum Return Paid Qty/Weight.
- PDF: D374 p1–p9 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Services/ReportCatalog.cs`

**D2-220** `MISSING` · D431 · `ALREADY_KNOWN` · Wave 4
- Original: How to generate a Purchase Order for stock below reorder level — screens and captions in `cbatch_19.md` (5 pages).
- SmartPOS today: Old PDF 130 · DOC-029: Generate PO from stock reorder not built.. Source search found: Auto Generated; Business Location; Business Location Name; Created By; Do Not Show Stock.
- Change needed: build or align: Current Quantity; Delivery Location. OK; Generate PO; Generate Stock; Generate Stock Request; HD Fruits.
- PDF: D431 p1–p5 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SetUpPages2.cs`

**D2-221** `MISSING` · D451 · `ALREADY_KNOWN` · Wave 4
- Original: How to Import items in Purchase Order — screens and captions in `cbatch_21.md` (9 pages).
- SmartPOS today: Old PDF 020 · DOC-045: PO Excel template / import not found as built tiles.. Source search found: Show Active; Show Complete; Show Pending; Supplier Name.
- Change needed: build or align: Auto Generated. Columns PO Number; Create PO. Filters Show All; Create Template; Excel ItemListForPurchaseOrder.XLSX; PO Date; PO Status.
- PDF: D451 p1–p9 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/WarehouseManagerView.cs`

**D2-222** `PARTIAL` · D453 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to increase stock of a new item using GRN (where item name has item template used) — screens and captions in `cbatch_21.md` (16 pages).
- SmartPOS today: Source match 17/31 captions; missing: Category Tree name; Create Excel Template; Default Is Used For EShop No; Field Type Lookup Value. Source search found: Add Category Tree; C- Red; Category Tree; Category Tree Manager; Create Item If not Exist.
- Change needed: build or align: Category Tree name; Create Excel Template; Default Is Used For EShop No; Field Type Lookup Value; For Excel upload; Is New Field Yes.
- PDF: D453 p1–p16 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/GrnWindow.xaml`

**D2-223** `PARTIAL` · D476 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to make a GRN for free items only — screens and captions in `cbatch_26.md` (5 pages).
- SmartPOS today: Source match 12/21 captions; missing: GST Purchase Category Input; In GRN Manager; Is Payment By Cash No; Login HDAdmin. Source search found: Cash Register; GRN Age; GRN Manager; GRN Number; Is Payment.
- Change needed: build or align: GST Purchase Category Input; In GRN Manager; Is Payment By Cash No; Login HDAdmin; Measuring Unit Qty; New GRN sample.
- PDF: D476 p1–p5 · SmartPOS: `Views/GrnManagerView.xaml`, `Models/Purchase.cs`

**D2-224** `PARTIAL` · D499 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to make HDPOS smart  GST compliant — screens and captions in `cbatch_32.md` (4 pages).
- SmartPOS today: Source match 18/39 captions; missing: Access Requests. Welcome text; Always requires Reverse Charge; Composition Taxable Customer; Customer GSTIN. Source search found: All Documents; CODE FORMAT; Cash Register; Customer Item; Customer Items.
- Change needed: build or align: Access Requests. Welcome text; Always requires Reverse Charge; Composition Taxable Customer; Customer GSTIN; EMAIL SETTINGS; From General Setting.
- PDF: D499 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-225** `PARTIAL` · D507 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to make Received Item Entry of items with tax structure using basic price range in HDPOSsmart — screens and captions in `cbatch_33.md` (4 pages).
- SmartPOS today: Source match 12/19 captions; missing: 1th page; Discount On Total Before Tax unchecked; Login HDAdmin; Measuring Unit Qty. Source search found: Amount Detail; Cash Register; Discount Detail; Discount Percent; In State.
- Change needed: build or align: 1th page; Discount On Total Before Tax unchecked; Login HDAdmin; Measuring Unit Qty; Received Item Manager; Supplier Gwalior Fashion House.
- PDF: D507 p1–p4 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/SpotDiscountWindow.xaml`

**D2-226** `PARTIAL` · D525 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to pick Held or In progress GRN — screens and captions in `cbatch_38.md` (1 pages).
- SmartPOS today: Source match 3/5 captions; missing: GRN select the GRN and click on; Show Also In Progress GRN. Source search found: In progress; Pick Held GRN; Save (F8).
- Change needed: build or align: GRN select the GRN and click on; Show Also In Progress GRN.
- PDF: D525 p1–p1 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Views/HiddenModuleSpecs.cs`

**D2-227** `PARTIAL` · D548 · `ALREADY_KNOWN` · Wave 4
- Original: How to receive stock for a Auto Batch item — screens and captions in `cbatch_51.md` (5 pages).
- SmartPOS today: Old PDF 163 · DOC-049: Batch picker exists on sale. GRN batch receive dialog not confirmed.. Source search found: Auto Batch; Batch Number; By Template; Do Not Show Stock; Expiry Date.
- Change needed: build or align: Aashirvad Aata with Multigrains. Barcode; Display Stock; Is Payment By Cash No; Item Batch; Item Name Aashirvad Aata with Multigrains; Item Stock With Batch.
- PDF: D548 p1–p5 · SmartPOS: `Views/GrnManagerView.xaml`, `Views/ManageStockView.xaml`

**D2-228** `PARTIAL` · D549 · `ALREADY_KNOWN` · Wave 4
- Original: How to receive stock for a manual batch item — screens and captions in `cbatch_52.md` (5 pages).
- SmartPOS today: Old PDF 164 · DOC-049: Same as 163.. Source search found: Auto Batch; Batch Number; Do Not Show Stock; Expiry Date; Is Payment.
- Change needed: build or align: Aashirvad Aata with Multigrains. Barcode; Display Stock; Is Payment By Cash No; Item Batch; Item Name Aashirvad Aata with Multigrains; Item Stock With Batch.
- PDF: D549 p1–p5 · SmartPOS: `Views/ManageStockView.xaml`, `Models/SetUpModule.cs`

### Items / labels / batch / BOM

**D2-229** `PARTIAL` · D002 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: Adding item opening stock — screens and captions in `cbatch_01.md` (7 pages).
- SmartPOS today: Source match 5/9 captions; missing: Add Item Opening Stock; Business Location `...`; Company. Total Opening Stock Quantity. OK; Total Opening Stock. Source search found: Add Opening Stock; Item Name; Manage Stock; Opening Stock; Transaction Date.
- Change needed: build or align: Add Item Opening Stock; Business Location `...`; Company. Total Opening Stock Quantity. OK; Total Opening Stock.
- PDF: D002 p1–p7 · SmartPOS: `Views/FieldFormWindow.cs`, `Views/ItemFormWindow.xaml.cs`

**D2-230** `MISSING` · D069 · `ALREADY_KNOWN` · Wave 4
- Original: How to add additional images for an Item — screens and captions in `cbatch_03.md` (7 pages).
- SmartPOS today: Old PDF 033 · DOC-042: Additional images dialog not built.. Source search found: nothing.
- Change needed: build or align: Name. Open image. Apply. Repeat. Close.
- PDF: D069 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-231** `PARTIAL` · D071 · `ALREADY_KNOWN` · Wave 4
- Original: How to add an image to your existing Sales Invoice Report — screens and captions in `cbatch_03.md` (7 pages).
- SmartPOS today: Old PDF 035 · DOC-059: Report designer exists. Image-on-invoice path not confirmed.. Source search found: Composite Body; Composite Footer; Composite Header; Fixed Fields; Modify Report.
- Change needed: build or align: Define Report; Page Footer. Right pane Selected Fields; Search Sales Invoice.
- PDF: D071 p1–p7 · SmartPOS: `Services/ReportEngine.cs`, `Views/ReportLayoutDesignerWindow.cs`

**D2-232** `PARTIAL` · D095 · `ALREADY_KNOWN` · Wave 4
- Original: How to add Item HSN SAC code in HDPOSsmart — screens and captions in `cbatch_04.md` (7 pages).
- SmartPOS today: Old PDF 025 · DOC-043: HSN field expected on item form. Excel upload exists as Upload Items. Not opened.. Source search found: nothing.
- Change needed: build or align: Export Item List; Success Item List.
- PDF: D095 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-233** `MISSING` · D096 · `NEW_FROM_DOC2` · Wave 4
- Original: How to add item images using excel — screens and captions in `cbatch_04.md` (8 pages).
- SmartPOS today: Source match 0/3 captions; missing: Item Template; Item Template Wizard; Start Import. Source search found: nothing.
- Change needed: build or align: Item Template; Item Template Wizard; Start Import.
- PDF: D096 p1–p8 · SmartPOS: no source match (search notes: findings captions)

**D2-234** `PARTIAL` · D097 · `ALREADY_KNOWN` · Wave 4
- Original: How to add item images — screens and captions in `cbatch_04.md` (7 pages).
- SmartPOS today: Old PDF 042 · DOC-043: Add Image present; camera capture not built.. Source search found: Add Item.
- Change needed: build or align: —.
- PDF: D097 p1–p7 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/SetUpPages34.cs`

**D2-235** `MISSING` · D099 · `ALREADY_KNOWN` · Wave 4
- Original: How to add Label Numbers for an item through excel in HDPOS smart — screens and captions in `cbatch_04.md` (9 pages).
- SmartPOS today: Old PDF 027: Label excel import not on the Labels page.. Source search found: Add Label; Company Name; Current Stock; Item Name; Warehouse Name.
- Change needed: build or align: Create Label; Manage Label; Number Current Stock; Upload Label; Warehouse Name Item Name Label.
- PDF: D099 p1–p9 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Views/HiddenModuleSpecs.cs`

**D2-236** `PARTIAL` · D101 · `ALREADY_KNOWN` · Wave 4
- Original: How to add Label Numbers for an Item without any Label Heading — screens and captions in `cbatch_04.md` (9 pages).
- SmartPOS today: Old PDF 026: Add Labels is a prefix/start/count form, not the PDF Add Label grid.. Source search found: Add Label; Current Stock; Has Label; Item Name.
- Change needed: build or align: Create Label; Up Label.
- PDF: D101 p1–p9 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Views/HiddenModuleSpecs.cs`

**D2-237** `PARTIAL` · D111 · `ALREADY_KNOWN` · Wave 4
- Original: How to add one or more Label headings for an Item — screens and captions in `cbatch_04.md` (10 pages).
- SmartPOS today: Old PDF 045: Has Label checkbox exists. Label Headings box not found on item form.. Source search found: Label Manager; Pay Now.
- Change needed: build or align: Add Item Has Label; Create Label; GRN and Label Manager; Manage Label Add Label.
- PDF: D111 p1–p10 · SmartPOS: `Views/ItemManagerView.xaml.cs`, `Views/ItemManagerView.xaml`

**D2-238** `PARTIAL` · D120 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to add Sticker sheet setting in HDPOSsmart — screens and captions in `cbatch_05.md` (3 pages).
- SmartPOS today: Source match 7/13 captions; missing: Add Sticker Sheet Setting; Allow Special Characters in Barcode; Manufacture Date; Months after Manufacture Date. Source search found: Add Item; Additional Left Margin; Additional Top Margin; Blank Stickers; Expiry Date.
- Change needed: build or align: Add Sticker Sheet Setting; Allow Special Characters in Barcode; Manufacture Date; Months after Manufacture Date; Purchase Date; Reports Manager.
- PDF: D120 p1–p3 · SmartPOS: `Views/StickerSheetWindow.cs`, `Views/GrnWindow.xaml.cs`

**D2-239** `MISSING` · D121 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to add stock for items through excel file — screens and captions in `cbatch_05.md` (11 pages).
- SmartPOS today: Source match 2/7 captions; missing: Import Data for Items; Item Template; Item Template Wizard; Manage Items. Source search found: Manage Stock; Upload Items.
- Change needed: build or align: Import Data for Items; Item Template; Item Template Wizard; Manage Items; Start Import.
- PDF: D121 p1–p11 · SmartPOS: `Models/Product.cs`, `Models/SetUpModule.cs`

**D2-240** `PARTIAL` · D147 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to assign same sales price to multiple Items — screens and captions in `cbatch_06.md` (7 pages).
- SmartPOS today: Source match 2/5 captions; missing: Item MRP; Items Sales Price; To All Items In List. Source search found: Assign Sales Price to Multiple Items; Item Name.
- Change needed: build or align: Item MRP; Items Sales Price; To All Items In List.
- PDF: D147 p1–p7 · SmartPOS: `Views/ItemManagerView.xaml.cs`, `Views/ItemManagerView.xaml`

**D2-241** `WRONG_SCREEN` · D157 · `ALREADY_KNOWN` · Wave 4
- Original: How to change BOM(raw material) quantity at the time of manual make — screens and captions in `cbatch_06.md` (4 pages).
- SmartPOS today: Old PDF 060 · DOC-040: Manual Make is a 4-field form, not New Make / Add BOM Item.. Source search found: Cancel. OK; Item Name; Make & Break.
- Change needed: build or align: Add New Make; Specify Batch; Specify Batch For Selected Child Item; Total Quantity To Make.
- PDF: D157 p1–p4 · SmartPOS: `Views/LayoutXmlWindow.cs`, `MainWindow.xaml.cs`

**D2-242** `MISSING` · D166 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to change price for bulk items — screens and captions in `cbatch_06.md` (7 pages).
- SmartPOS today: Source match 1/9 captions; missing: Add Change Price; Change Price Manager; Create Excel Template; Excel columns BARCODE. Source search found: Change Price.
- Change needed: build or align: Add Change Price; Change Price Manager; Create Excel Template; Excel columns BARCODE; Manage Items; New Sales Price.
- PDF: D166 p1–p7 · SmartPOS: `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs`

**D2-243** `MISSING` · D167 · `NEW_FROM_DOC2` · Wave 4
- Original: How to change prices for multiple items at once — screens and captions in `cbatch_06.md` (7 pages).
- SmartPOS today: Source match 0/3 captions; missing: Change Price Manager; Create Excel Template; Same Change Price Manager. Source search found: nothing.
- Change needed: build or align: Change Price Manager; Create Excel Template; Same Change Price Manager.
- PDF: D167 p1–p7 · SmartPOS: no source match (search notes: findings captions)

**D2-244** `MISSING` · D176 · `NEW_FROM_DOC2` · Wave 4
- Original: How to change the category of existing items in bulk — screens and captions in `cbatch_07.md` (2 pages).
- SmartPOS today: Source match 0/5 captions; missing: Close Import; Export Item List; OK. Select excel; Set-Up Items. Source search found: nothing.
- Change needed: build or align: Close Import; Export Item List; OK. Select excel; Set-Up Items; Start Import.
- PDF: D176 p1–p2 · SmartPOS: no source match (search notes: findings captions)

**D2-245** `MISSING` · D195 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to check an item’s sales price and purchase price history_ — screens and captions in `cbatch_07.md` (4 pages).
- SmartPOS today: Source match 2/8 captions; missing: Effective Base; GRN/Doc Date; Item Purchase Price History; Search. Columns GRN/DocNo. Source search found: Item Code; View Purchase Price History.
- Change needed: build or align: Effective Base; GRN/Doc Date; Item Purchase Price History; Search. Columns GRN/DocNo; Supplier. Close; View Sales Price History.
- PDF: D195 p1–p4 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/CustomerManagerView.cs`

**D2-246** `MISSING` · D205 · `ALREADY_KNOWN` · Wave 4
- Original: How to check raw material stock availability of an item — screens and captions in `cbatch_08.md` (4 pages).
- SmartPOS today: Old PDF 066 · DOC-011: Make Plan document has no raw-material stock window.. Source search found: Item Name; Make Plan; Search Code; Select Business Location.
- Change needed: build or align: Make Quantity calculated; Required Quantity; Status Planning.
- PDF: D205 p1–p4 · SmartPOS: `MainWindow.xaml`, `Themes/Theme.xaml`

**D2-247** `PARTIAL` · D237 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to create a category tree in HDPOS _ — screens and captions in `cbatch_09.md` (8 pages).
- SmartPOS today: Source match 3/6 captions; missing: Daily Sales Drill Down; Restart Confirm; Settings Category Tree Manager. Source search found: Add Category Tree; Category Tree; Stock Drill Down.
- Change needed: build or align: Daily Sales Drill Down; Restart Confirm; Settings Category Tree Manager.
- PDF: D237 p1–p8 · SmartPOS: `Views/StockDrillDownWindow.xaml`, `Views/SettingsDialogs.cs`

**D2-248** `PARTIAL` · D271 · `ALREADY_KNOWN` · Wave 4
- Original: How to create an item user field of look up type and define values for it_ — screens and captions in `cbatch_10.md` (8 pages).
- SmartPOS today: Old PDF 086 · DOC-068: Item Fields manager exists. Item form Item Fields says not built yet.. Source search found: Item Manager.
- Change needed: build or align: Item Manager. Add Item; Restart Confirm; Sort Index. OK.
- PDF: D271 p1–p8 · SmartPOS: `MainWindow.xaml`, `Models/Product.cs`

**D2-249** `MISSING` · D294 · `ALREADY_KNOWN` · Wave 4
- Original: How to create item quick collection in HDPOS smart_ — screens and captions in `cbatch_11.md` (4 pages).
- SmartPOS today: Old PDF 090 · DOC-042: Create Collection / Quick Collection not found on Item Manager.. Source search found: Item Manager; New Collection; Quick Collection.
- Change needed: build or align: New Collection Name; Select Create Collection; Update Existing Collection.
- PDF: D294 p1–p4 · SmartPOS: `MainWindow.xaml`, `Models/Product.cs`

**D2-250** `PARTIAL` · D321 · `ALREADY_KNOWN` · Wave 4
- Original: How to define BOM(Bill of Material) for an item_ — screens and captions in `cbatch_12.md` (9 pages).
- SmartPOS today: Old PDF 093 · DOC-041: HasBOM checkbox exists. BOM Management screen not confirmed.. Source search found: Manage Stock.
- Change needed: build or align: Auto Make checkbox Is Auto Make.
- PDF: D321 p1–p9 · SmartPOS: `Models/Product.cs`, `Models/SetUpModule.cs`

**D2-251** `MISSING` · D330 · `ALREADY_KNOWN` · Wave 4
- Original: How to define In State Out State Tax for Sales and Purchase at Item level in HDPOSsmart — screens and captions in `cbatch_12.md` (5 pages).
- SmartPOS today: Old PDF 095 · DOC-028: Item form In State / Out State tax pair not found.. Source search found: General Settings.
- Change needed: build or align: Use Invoice.
- PDF: D330 p1–p5 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-252** `PARTIAL` · D331 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to Define Label Numbers for Opening Stock_ — screens and captions in `cbatch_12.md` (7 pages).
- SmartPOS today: Source match 4/6 captions; missing: Define Label; Total Opening Stock. Source search found: Add Label; Add Opening Stock; Has Label; Opening Stock.
- Change needed: build or align: Define Label; Total Opening Stock.
- PDF: D331 p1–p7 · SmartPOS: `Views/FieldFormWindow.cs`, `Views/ItemFormWindow.xaml`

**D2-253** `PARTIAL` · D332 · `ALREADY_KNOWN` · Wave 4
- Original: How to define label numbers of your choice in HDPOS smart — screens and captions in `cbatch_12.md` (4 pages).
- SmartPOS today: Old PDF 101: Add Labels form differs from PDF.. Source search found: Add Label; Current Stock; Label Manager.
- Change needed: build or align: Create Label; Labels created. OK; Suggest Label.
- PDF: D332 p1–p4 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Views/HiddenModuleSpecs.cs`

**D2-254** `WRONG_SCREEN` · D352 · `ALREADY_KNOWN` · Wave 4
- Original: How to Determine the Label Number of Missing Item — screens and captions in `cbatch_13.md` (10 pages).
- SmartPOS today: Old PDF 018: Find Missing Label Numbers reports numeric gaps, not the PDF scan-and-mark window.. Source search found: Missing Label.
- Change needed: build or align: Creation Date. Remove All Labels; Mark All Label; Mark Selected Label; Missing Labels; No. Status becomes Missing; Remove All Labels.
- PDF: D352 p1–p10 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-255** `MISSING` · D356 · `ALREADY_KNOWN` · Wave 4
- Original: How to do bulk upload of item’s reorder quantity — screens and captions in `cbatch_14.md` (7 pages).
- SmartPOS today: Old PDF 116 · DOC-050: Reorder excel export not found.. Source search found: Maximum Quantity; Minimum Quantity Required for Web Shop; Reorder Manager; Reorder Quantity.
- Change needed: build or align: Excel columns Minimum Quantity; Item Maximum Quantity; Item Minimum Quantity; Item Reorder List; Item Reorder Quantity; ItemReorderList.xlsx.
- PDF: D356 p1–p7 · SmartPOS: `Views/SetUpPages2.cs`, `Models/SetUpModule.cs`

**D2-256** `PARTIAL` · D359 · `ALREADY_KNOWN` · Wave 4
- Original: How to do data entry in HDPOS smart in Hindi language — screens and captions in `cbatch_14.md` (9 pages).
- SmartPOS today: Old PDF 117 · DOC-068: OS font install is out of app. In-app regional language Settings... on item form says not built yet.. Source search found: Add Item; Item Manager.
- Change needed: build or align: Create. Same for Category Name.
- PDF: D359 p1–p9 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/SetUpPages34.cs`

**D2-257** `MISSING` · D363 · `NEW_FROM_DOC2` · Wave 4
- Original: How to do excel upload of complete item details — screens and captions in `cbatch_14.md` (13 pages).
- SmartPOS today: Source match 0/3 captions; missing: Complete Item Template; Item Template Wizard; Start Import. Source search found: nothing.
- Change needed: build or align: Complete Item Template; Item Template Wizard; Start Import.
- PDF: D363 p1–p13 · SmartPOS: no source match (search notes: findings captions)

**D2-258** `PARTIAL` · D387 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to do Stock Correction of Batch Items — screens and captions in `cbatch_15.md` (7 pages).
- SmartPOS today: Source match 6/10 captions; missing: Actual Stock. Select Item With Batch; Location Stock; Total Quantity. OK; Up Manage Stock. Source search found: Actual Stock; Batch Number; Expiry Date; Item Name; Select Item With Batch.
- Change needed: build or align: Actual Stock. Select Item With Batch; Location Stock; Total Quantity. OK; Up Manage Stock.
- PDF: D387 p1–p7 · SmartPOS: `Models/Inventory.cs`, `Views/HiddenModuleSpecs.cs`

**D2-259** `MISSING` · D402 · `NEW_FROM_DOC2` · Wave 4
- Original: How to edit sales tax, purchase tax and sales price of an existing item in bulk — screens and captions in `cbatch_16.md` (2 pages).
- SmartPOS today: Source match 0/4 captions; missing: Close Import; Export Item List; Start Import; Upload Items. Backup warning. Source search found: nothing.
- Change needed: build or align: Close Import; Export Item List; Start Import; Upload Items. Backup warning.
- PDF: D402 p1–p2 · SmartPOS: no source match (search notes: findings captions)

**D2-260** `MISSING` · D405 · `NEW_FROM_DOC2` · Wave 4
- Original: How to edit the opening stock given for an item — screens and captions in `cbatch_16.md` (8 pages).
- SmartPOS today: Source match 0/6 captions; missing: Change Transaction Date; Edit Item Update; Edit Opening Stock; Grid S No. Source search found: nothing.
- Change needed: build or align: Change Transaction Date; Edit Item Update; Edit Opening Stock; Grid S No; Total Opening Stock; Total Opening Stock Quantity.
- PDF: D405 p1–p8 · SmartPOS: no source match (search notes: findings captions)

**D2-261** `MISSING` · D424 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to export data from HDPOS smart into a psv file and convert it into an excel file — screens and captions in `cbatch_18.md` (8 pages).
- SmartPOS today: Source match 1/8 captions; missing: Excel Data ribbon; Export Item List; Export Item List to Excel; Manage Items. Source search found: Item List.
- Change needed: build or align: Excel Data ribbon; Export Item List; Export Item List to Excel; Manage Items; OEM United States`. Next; Start Import.
- PDF: D424 p1–p8 · SmartPOS: `Views/ItemManagerView.xaml.cs`, `Views/ItemManagerView.xaml`

**D2-262** `MISSING` · D454 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to increase the sales price of all items in stock by certain percentage — screens and captions in `cbatch_21.md` (7 pages).
- SmartPOS today: Source match 1/13 captions; missing: Allow Special Characters in Barcode; Bat Man; Cancel. Yes; Export Item List. Source search found: Item List.
- Change needed: build or align: Allow Special Characters in Barcode; Bat Man; Cancel. Yes; Export Item List; File name BackUp; Import Data for Items.
- PDF: D454 p1–p7 · SmartPOS: `Views/ItemManagerView.xaml.cs`, `Views/ItemManagerView.xaml`

**D2-263** `PARTIAL` · D475 · `ALREADY_KNOWN` · Wave 4
- Original: How to make a BOM item manually in HDPOS smart — screens and captions in `cbatch_26.md` (7 pages).
- SmartPOS today: Old PDF 146 · DOC-041: HasBOM + Manual Make exist. BOM Manager not confirmed.. Source search found: About Us; Accessories Keywords; Available Quantity; Backup Database; Batch Number.
- Change needed: build or align: Add BOM Item sample; Add Batch; Apply. Add Batch Number; BOM Management sample; BOM Manager; Butter. GST Details HSN/SAC.
- PDF: D475 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `Views/ItemFormWindow.xaml`

**D2-264** `PARTIAL` · D477 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to make a new item using another item in HDPOS smart — screens and captions in `cbatch_26.md` (6 pages).
- SmartPOS today: Source match 21/41 captions; missing: BOM Management sample; Boneless Meat; Boneless Meat Contains Following List; Category Food. Source search found: Add Opening Stock; Advance Amount; Approved Pending; Bank Transfer; Cash Register.
- Change needed: build or align: BOM Management sample; Boneless Meat; Boneless Meat Contains Following List; Category Food; Customer Info Mohammed; Godown. Select Godown.
- PDF: D477 p1–p6 · SmartPOS: `Views/ItemFormWindow.xaml`, `ViewModels/PaymentDetailViewModel.cs`

**D2-265** `PARTIAL` · D495 · `ALREADY_KNOWN` · Wave 4
- Original: How to make bulk changes to items in HDPOS smart — screens and captions in `cbatch_31.md` (9 pages).
- SmartPOS today: Old PDF 150 · DOC-043: Upload Items tile exists. Full excel template wizard not confirmed.. Source search found: About Us; Access Rights; Barcode Printing; Business Loca; Cash Register.
- Change needed: build or align: Brown Ceiling Fan; Export Item List; Export Items -; Import Data for Items; Line No; Login HDAdmin.
- PDF: D495 p1–p9 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-266** `PARTIAL` · D501 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to make items as inactive in bulk — screens and captions in `cbatch_32.md` (2 pages).
- SmartPOS today: Source match 3/8 captions; missing: Export Item List; Export Item List to Excel; Import Data For Items; Start Import. Source search found: ISACTIVE; Select Business Location; Upload Items.
- Change needed: build or align: Export Item List; Export Item List to Excel; Import Data For Items; Start Import; to take backup. If you have already saved the backup you can click on.
- PDF: D501 p1–p2 · SmartPOS: `App.xaml.cs`, `Models/Product.cs`

**D2-267** `PARTIAL` · D522 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to perform Bulk Edit of items in HDPOS Smart — screens and captions in `cbatch_38.md` (3 pages).
- SmartPOS today: Source match 20/35 captions; missing: Append and Replace. Accessories Keywords; Append and Replace. Item Description; Click on Item Manager; Hot Label. Source search found: Business Location; Cancel Invoice; Cash Register; Cash Registers; Hold Invoice.
- Change needed: build or align: Append and Replace. Accessories Keywords; Append and Replace. Item Description; Click on Item Manager; Hot Label; Is Active checked; Is Purchased checked.
- PDF: D522 p1–p3 · SmartPOS: `ViewModels/BillingViewModel.cs`, `Models/Product.cs`

**D2-268** `PLACEHOLDER` · D528 · `ALREADY_KNOWN` · Wave 4
- Original: How to print Labels from label manager_ — screens and captions in `cbatch_40.md` (7 pages).
- SmartPOS today: Old PDF 160: Print Label tile says not built. Sticker sheet exists for barcode printing, not this Labels path.. Source search found: About Us; Add Label; Add Labels; Additional Left Margin; Additional Top Margin.
- Change needed: build or align: Add New Label; Add New Label Sticker Sheet crops; Apply Batch; Apply Batch To Selected Item; Blank Labels; Coolpad Note Silver.
- PDF: D528 p1–p7 · SmartPOS: `Models/SetUpModule.cs`, `MainWindow.xaml`

**D2-269** `PARTIAL` · D567 · `NEW_DETAIL_FROM_DOC2` · Wave 4
- Original: How to reset stock of all items to zero — screens and captions in `cbatch_66.md` (7 pages).
- SmartPOS today: Source match 19/31 captions; missing: Do Not Show Stock Correction Godowns; Done processing Excel file; Excel Workbook; Godownwise Item Stock. Source search found: Actual Stock; Business Location Name; Corrected By; Do Not Show Stock; Do you want to specify correct stock for selected item(s)?.
- Change needed: build or align: Do Not Show Stock Correction Godowns; Done processing Excel file; Excel Workbook; Godownwise Item Stock; Item Stock List; LineNo: 3 Item with barcode.
- PDF: D567 p1–p7 · SmartPOS: `Views/StockDocumentWindow.xaml.cs`, `Models/Inventory.cs`

### Stock

**D2-270** `PARTIAL` · D178 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to change the default warehouse of any business location in HDPOS smart_ — screens and captions in `cbatch_07.md` (5 pages).
- SmartPOS today: Source match 3/5 captions; missing: Manage Business Location; OK. Update. Source search found: Business Location; Edit Business Location; Sales Invoice.
- Change needed: build or align: Manage Business Location; OK. Update.
- PDF: D178 p1–p5 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-271** `MISSING` · D191 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to check Actual Stock with System Stock for Stock Correction_ — screens and captions in `cbatch_07.md` (7 pages).
- SmartPOS today: Source match 2/9 captions; missing: Create Excel Template; Item Template; Open. Processing Excel file; Pick held Stock Correction. Source search found: Actual Stock; System Stock.
- Change needed: build or align: Create Excel Template; Item Template; Open. Processing Excel file; Pick held Stock Correction; Simple Item Template; Stock Correction Document window.
- PDF: D191 p1–p7 · SmartPOS: `Models/Inventory.cs`, `Views/TransferStockView.cs`

**D2-272** `MISSING` · D279 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to create Container in HDPOS Smart_ — screens and captions in `cbatch_10.md` (4 pages).
- SmartPOS today: Source match 2/7 captions; missing: Add Container window; Container Number; Description. Save; System Setting. Source search found: General Setting; Use Container Stock.
- Change needed: build or align: Add Container window; Container Number; Description. Save; System Setting; Up Settings.
- PDF: D279 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-273** `MISSING` · D307 · `ALREADY_KNOWN` · Wave 6
- Original: How to create Stock Transfer Request_ — screens and captions in `cbatch_11.md` (5 pages).
- SmartPOS today: Old PDF 075 · DOC-029: Manage Stock Stock Transfer Request tile is not built yet.. Source search found: Add Stock; In Stock; Transfer Stock; Warehouse Stock.
- Change needed: build or align: Approve Stock; Approve Stock Transfer Request; Complete Stock; Create Stock; Create Stock Transfer Request.
- PDF: D307 p1–p5 · SmartPOS: `Views/TransferStockView.cs`, `Models/Inventory.cs`

**D2-274** `PARTIAL` · D385 · `ALREADY_KNOWN` · Wave 6
- Original: How to do Stock Correction in HDPOS smart — screens and captions in `cbatch_15.md` (2 pages).
- SmartPOS today: Old PDF 112 · DOC-051: Stock Correction window exists. Confirm message / hold not opened.. Source search found: Actual Stock; Manage Stock; Missing Stock; Select Business Location; Stock Correction.
- Change needed: build or align: Barcode/Item Name/Search Code.
- PDF: D385 p1–p2 · SmartPOS: `Models/Inventory.cs`, `Views/StockDocumentWindow.xaml.cs`

**D2-275** `MISSING` · D388 · `ALREADY_KNOWN` · Wave 6
- Original: How to do stock correction through excel upload — screens and captions in `cbatch_15.md` (6 pages).
- SmartPOS today: Old PDF 121 · DOC-050: Import Stock From Excel tile not built yet.. Source search found: ACTUAL STOCK; Manage Stock; SYSTEM STOCK.
- Change needed: build or align: Create Excel Template; Excel columns BARCODE; MISSING STOCK. Save. Stock corrected; Stock Correction Godown. Create Excel Template.
- PDF: D388 p1–p6 · SmartPOS: `Models/Inventory.cs`, `Views/TransferStockView.cs`

**D2-276** `MISSING` · D512 · `ALREADY_KNOWN` · Wave 6
- Original: How to manage dump stock (wastage) — screens and captions in `cbatch_34.md` (4 pages).
- SmartPOS today: Old PDF 154 · DOC-017: Dump Stock tile on Manage Stock is not built yet.. Source search found: Cash Register; Do Not Show Stock; Dump Stock; Manage Stock; STOCK TRANSFER.
- Change needed: build or align: How to Manage Dump Stock; Indiranagar Warehouse; Login HDAdmin; Manage Dump Stock; Sales Measuring Unit Qty; Show Only Dump Stock Correction unchecked.
- PDF: D512 p1–p4 · SmartPOS: `Models/Inventory.cs`, `Views/TransferStockView.cs`

**D2-277** `MISSING` · D523 · `ALREADY_KNOWN` · Wave 6
- Original: How to perform company-to-company stock transfer — screens and captions in `cbatch_38.md` (10 pages).
- SmartPOS today: Old PDF 158 · DOC-050: Company-to-company transfer not built.. Source search found: About Us; Access Rights; Add All Items; Additional Licenses; Advance Functionalities.
- Change needed: build or align: A Select From Company; A. Select From Company; B Select From Business Location; B. Select From Business Location; Barcode Includes Prefix checked; Barcode Prefix W.
- PDF: D523 p1–p10 · SmartPOS: `Views/SettingsDialogs.cs`, `Models/SetUpModule.cs`

**D2-278** `MISSING` · D552 · `ALREADY_KNOWN` · Wave 6
- Original: How to receive stock from transit — screens and captions in `cbatch_55.md` (5 pages).
- SmartPOS today: Old PDF 165 · DOC-018: Receive from transit not built.. Source search found: About Us; Access Rights; Add Stock; Business Locat; Cash Register.
- Change needed: build or align: Additional Field One; Additional Field Two; Docket Number; Field One; HDAdmin. Cash Register; Karnataka. Login.
- PDF: D552 p1–p5 · SmartPOS: `Models/SetUpModule.cs`, `Views/TransferStockView.cs`

### Customers

**D2-279** `MISSING` · D086 · `ALREADY_KNOWN` · Wave 3
- Original: How to add customers in bulk using an excel file in HDPOS smart — screens and captions in `cbatch_03.md` (9 pages).
- SmartPOS today: Old PDF 040 · DOC-023: Import Customers tile is a stub (null handler).. Source search found: nothing.
- Change needed: build or align: Start Import.
- PDF: D086 p1–p9 · SmartPOS: no source match (search notes: findings captions)

**D2-280** `PARTIAL` · D239 · `ALREADY_KNOWN` · Wave 3
- Original: How to create a customer group and add customers in group — screens and captions in `cbatch_09.md` (2 pages).
- SmartPOS today: Old PDF 078 · DOC-056: Group manager exists. Excel group upload missing.. Source search found: nothing.
- Change needed: build or align: Close Import; Customer Opening Balance Detail; Customers Edit. Customer Group. Update; Start Import.
- PDF: D239 p1–p2 · SmartPOS: no source match (search notes: findings captions)

**D2-281** `PARTIAL` · D255 · `NEW_DETAIL_FROM_DOC2` · Wave 3
- Original: How to create a price list — screens and captions in `cbatch_09.md` (4 pages).
- SmartPOS today: Source match 3/5 captions; missing: Add New Price. Sales Price; Default Price. Source search found: Add Price List; My MRP; Price List.
- Change needed: build or align: Add New Price. Sales Price; Default Price.
- PDF: D255 p1–p4 · SmartPOS: `Views/SetUpPages34.cs`, `Views/ItemFormWindow.xaml`

**D2-282** `PARTIAL` · D280 · `ALREADY_KNOWN` · Wave 3
- Original: How to create customer user fields_ — screens and captions in `cbatch_10.md` (7 pages).
- SmartPOS today: Old PDF 087 · DOC-068: Customer Fields manager exists. Customer form Customer Fields not built yet.. Source search found: Display Index; Field Name.
- Change needed: build or align: Auto Incremental. Create; Field Type Lookup Value.
- PDF: D280 p1–p7 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/CategoryManagerWindow.xaml.cs`

**D2-283** `WRONG_SCREEN` · D322 · `ALREADY_KNOWN` · Wave 3
- Original: How to define collections for customers_ — screens and captions in `cbatch_12.md` (8 pages).
- SmartPOS today: Old PDF 099 · DOC-055: Collections list exists. Field List definition builder not built.. Source search found: Add Collection; Field List.
- Change needed: build or align: Define Collection.
- PDF: D322 p1–p8 · SmartPOS: `Views/SetUpPages34.cs`, `Views/BulkEditWindow.xaml`

### Offers / tax / price lists

**D2-284** `MISSING` · D038 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: HDPOS smart reports to file GSTR  3B — screens and captions in `cbatch_02.md` (3 pages).
- SmartPOS today: Source match 1/8 captions; missing: Also Regular/Zero-rated/Nil Exempted outward; Central Tax; Eligible ITC; Ineligible ITC. Source search found: Report Name.
- Change needed: build or align: Also Regular/Zero-rated/Nil Exempted outward; Central Tax; Eligible ITC; Ineligible ITC; Integrated Tax; State/UT Tax.
- PDF: D038 p1–p3 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/ModifyReportWindow.cs`

**D2-285** `MISSING` · D079 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to add business location place of supply in HDPOSsmart — screens and captions in `cbatch_03.md` (3 pages).
- SmartPOS today: Source match 1/5 captions; missing: OK. Update; State Code; State Manager; State Name. Source search found: General Settings.
- Change needed: build or align: OK. Update; State Code; State Manager; State Name.
- PDF: D079 p1–p3 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-286** `PARTIAL` · D181 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to change the name of an predefined offer type_ — screens and captions in `cbatch_07.md` (6 pages).
- SmartPOS today: Source match 5/8 captions; missing: Modify Offer Type. Offer Type; Offer Manager; Set Index. OK. Source search found: Buy X Get Y Free; Discount on Category; Discount on Invoice Amount; Discount on Item; Free Item on Invoice.
- Change needed: build or align: Modify Offer Type. Offer Type; Offer Manager; Set Index. OK.
- PDF: D181 p1–p6 · SmartPOS: `Services/StoreData.SetUp.cs`

**D2-287** `MISSING` · D281 · `ALREADY_KNOWN` · Wave 8
- Original: How to create default India GST tax structure in HDPOS Smart_ — screens and captions in `cbatch_10.md` (4 pages).
- SmartPOS today: Old PDF 088 · DOC-028: Create Default Tax Structure tile not found.. Source search found: General Settings; No Tax; Support Advance Tax Structure.
- Change needed: build or align: Up Settings.
- PDF: D281 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-288** `PARTIAL` · D319 · `ALREADY_KNOWN` · Wave 8
- Original: How to define an offer- Discount on Invoice Amount — screens and captions in `cbatch_12.md` (3 pages).
- SmartPOS today: Old PDF 098 · DOC-002: Offer list/form exists. Apply on bill not built.. Source search found: Is Active; Offer Name; Offer Type; Selected Customer Collection.
- Change needed: build or align: —.
- PDF: D319 p1–p3 · SmartPOS: `Views/SetUpForms.cs`, `Views/SetUpListSpecs.cs`

**D2-289** `PLACEHOLDER` · D324 · `ALREADY_KNOWN` · Wave 8
- Original: How to define free item offer using Item collections in HDPOS smart — screens and captions in `cbatch_12.md` (3 pages).
- SmartPOS today: Old PDF 100 · DOC-002: Offer apply not built.. Source search found: Sales Invoice.
- Change needed: build or align: Item Collection.
- PDF: D324 p1–p3 · SmartPOS: `Themes/Theme.xaml`, `Models/InvoiceLine.cs`

**D2-290** `PLACEHOLDER` · D337 · `ALREADY_KNOWN` · Wave 8
- Original: How to define offer - Buy X get Y Free — screens and captions in `cbatch_12.md` (4 pages).
- SmartPOS today: Old PDF 102 · DOC-002: Offer apply not built.. Source search found: nothing.
- Change needed: build or align: —.
- PDF: D337 p1–p4 · SmartPOS: no source match (search notes: findings captions)

**D2-291** `PLACEHOLDER` · D338 · `ALREADY_KNOWN` · Wave 8
- Original: How to define offer on item collections — screens and captions in `cbatch_12.md` (5 pages).
- SmartPOS today: Old PDF 103 · DOC-002: Offer apply not built.. Source search found: Discount on Collection item.
- Change needed: build or align: Discount in Collection items; In Addition To Other Collection; Type Select Discount On Collection.
- PDF: D338 p1–p5 · SmartPOS: `Services/StoreData.SetUp.cs`

**D2-292** `MISSING` · D364 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to do excel upload of price list in HDPOSsmart — screens and captions in `cbatch_14.md` (7 pages).
- SmartPOS today: Source match 2/10 captions; missing: Enter Price List; Excel columns BARCODE; Export Item Price List; Item Price List. Source search found: Add Price List; Price List.
- Change needed: build or align: Enter Price List; Excel columns BARCODE; Export Item Price List; Item Price List; Manage Price List; Price List.xlsx.
- PDF: D364 p1–p7 · SmartPOS: `Views/SetUpPages34.cs`, `Models/InvoiceLine.cs`

**D2-293** `PARTIAL` · D403 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to edit the name of an offer type — screens and captions in `cbatch_16.md` (4 pages).
- SmartPOS today: Source match 6/9 captions; missing: Change Photo; Grid Name; Remove Photo. OK. Source search found: Buy X Get Y Free; Discount on Category; Discount on Invoice Amount; Discount on Item; Free Item on Invoice.
- Change needed: build or align: Change Photo; Grid Name; Remove Photo. OK.
- PDF: D403 p1–p4 · SmartPOS: `Services/StoreData.SetUp.cs`, `Views/SetUpListSpecs.cs`

**D2-294** `PARTIAL` · D515 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to manage separate price list for sales as per Business Location — screens and captions in `cbatch_35.md` (2 pages).
- SmartPOS today: Source match 3/5 captions; missing: Manually Specify Prices For Each Item; Price List Name. Source search found: Add Price List; Applicable Only For Selected Business Locations; Price List.
- Change needed: build or align: Manually Specify Prices For Each Item; Price List Name.
- PDF: D515 p1–p2 · SmartPOS: `Views/SetUpPages34.cs`, `Views/SetUpForms.cs`

**D2-295** `PARTIAL` · D521 · `NEW_DETAIL_FROM_DOC2` · Wave 8
- Original: How to override sales tax rate — screens and captions in `cbatch_37.md` (14 pages).
- SmartPOS today: Source match 48/69 captions; missing: Additional Receipt Printers. Move Stock Setting; Bellandur. Second row Hyper Market; Breakfast & Cereals; Document Prefix Hyp. Source search found: Access Rights; Additional Receipt Settings; Balance Sheet; Bank Accounts; Barcode Printing.
- Change needed: build or align: Additional Receipt Printers. Move Stock Setting; Bellandur. Second row Hyper Market; Breakfast & Cereals; Document Prefix Hyp; Enable Email checked; File Path Template blank.
- PDF: D521 p1–p14 · SmartPOS: `Models/SetUpModule.cs`, `Views/BusinessLocationManagerView.cs`

### Reports / print / export

**D2-296** `PARTIAL` · D040 · `NEW_FROM_DOC2` · Wave 6
- Original: HDReports companion android app — screens and captions in `cbatch_02.md` (7 pages).
- SmartPOS today: Source match 3/7 captions; missing: Company Wise Stock; HDReports IP settings; Phone install/register/login OUT_OF_APP_SCOPE. In-app POS; Select Payment Details. Source search found: Category Wise Sales; Run Report; Select Employee.
- Change needed: build or align: Company Wise Stock; HDReports IP settings; Phone install/register/login OUT_OF_APP_SCOPE. In-app POS; Select Payment Details.
- PDF: D040 p1–p7 · SmartPOS: `Services/ReportCatalog.cs`, `Views/ReportManagerView.cs`

**D2-297** `MISSING` · D114 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to add or edit Business Location document settings in HDPOS smart — screens and captions in `cbatch_04.md` (8 pages).
- SmartPOS today: Source match 3/27 captions; missing: Activate Email Template; Add Printer Setting; Add/Edit/Delete/Clone/Show All; Clear Email Template. Source search found: Printer Setting; Report Format; SMS Setting.
- Change needed: build or align: Activate Email Template; Add Printer Setting; Add/Edit/Delete/Clone/Show All; Clear Email Template; Clear Report; Clear Report Format.
- PDF: D114 p1–p8 · SmartPOS: `Views/BusinessLocationManagerView.cs`, `Views/SettingsDialogs.cs`

**D2-298** `PARTIAL` · D231 · `ALREADY_KNOWN` · Wave 6
- Original: How to convert an existing Report to an Excel Report — screens and captions in `cbatch_08.md` (8 pages).
- SmartPOS today: Old PDF 070 · DOC-059: Report clone/modify exist. Excel conversion not confirmed.. Source search found: Modify Report.
- Change needed: build or align: Define Report; Excel Report; Item Sales Report.
- PDF: D231 p1–p8 · SmartPOS: `Models/Reports.cs`, `Views/ReportManagerView.cs`

**D2-299** `PARTIAL` · D311 · `ALREADY_KNOWN` · Wave 6
- Original: How to customize Sales Invoice report to show Terms and Conditions in HDPOS smart — screens and captions in `cbatch_11.md` (14 pages).
- SmartPOS today: Old PDF 092 · DOC-059: Terms field on location form. Report layout of T&C not confirmed.. Source search found: Modify Report; Sales Invoice; Select Sales Invoice.
- Change needed: build or align: —.
- PDF: D311 p1–p14 · SmartPOS: `Models/Reports.cs`, `Views/ReportManagerView.cs`

**D2-300** `PARTIAL` · D325 · `ALREADY_KNOWN` · Wave 6
- Original: How to define Graph in HDPOS Smart_ — screens and captions in `cbatch_12.md` (14 pages).
- SmartPOS today: Old PDF 094 · DOC-059: Graph page and ChartControl exist. New Graph definition depth not opened.. Source search found: Series Label; Show Series Label.
- Change needed: build or align: —.
- PDF: D325 p1–p14 · SmartPOS: `Views/ChartControl.cs`

**D2-301** `PARTIAL` · D378 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to do settings for different transactions for which SMS can be sent from HDPOSsmart — screens and captions in `cbatch_15.md` (7 pages).
- SmartPOS today: Source match 9/20 captions; missing: Cheque Management; Copy SMS Format; Edit Business Location. SMS Setting; SMS Cheque Details. Source search found: Advance Booking; Cancel Appointment; New Appointment; New Customer; Pay Supplier.
- Change needed: build or align: Cheque Management; Copy SMS Format; Edit Business Location. SMS Setting; SMS Cheque Details; SMS Copy To; SMS Package Utilization.
- PDF: D378 p1–p7 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-302** `MISSING` · D392 · `NEW_FROM_DOC2` · Wave 6
- Original: How to download and use Customized Reports of HDPOS smart — screens and captions in `cbatch_16.md` (6 pages).
- SmartPOS today: Source match 1/6 captions; missing: Customer wise daily Sales Tax; Download Report; Report Import; Report Import Result. Source search found: Select Report.
- Change needed: build or align: Customer wise daily Sales Tax; Download Report; Report Import; Report Import Result; Report Search.
- PDF: D392 p1–p6 · SmartPOS: `Infrastructure/Data/Repositories/ReportRepository.cs`

**D2-303** `PARTIAL` · D421 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to export all column data from any grid in HDPOS smart to an excel file — screens and captions in `cbatch_18.md` (4 pages).
- SmartPOS today: Source match 14/21 captions; missing: Inv. Number; Manage Items; Manage RIE; Manage Sales Invoice. Source search found: Apply Date; Business Location; From Date; Grand Total; Invoice Date.
- Change needed: build or align: Inv. Number; Manage Items; Manage RIE; Manage Sales Invoice; Manage Sales Invoice columns; Manage Sales Invoice. Set-Up.
- PDF: D421 p1–p4 · SmartPOS: `Views/SalesInvoiceManagerWindow.xaml`, `Views/HiddenModuleSpecs.cs`

**D2-304** `PARTIAL` · D425 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to Export Event log records in HPDOS Smart — screens and captions in `cbatch_18.md` (2 pages).
- SmartPOS today: Source match 5/9 captions; missing: Apply Date Range From; Event Log columns; SysEventLog List; To. Search. Source search found: Client IP; Event Code; Event Date; Event Name; Sales Invoice.
- Change needed: build or align: Apply Date Range From; Event Log columns; SysEventLog List; To. Search.
- PDF: D425 p1–p2 · SmartPOS: `Views/SetUpListSpecs.cs`, `Themes/Theme.xaml`

**D2-305** `PARTIAL` · D426 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: How to export events — screens and captions in `cbatch_18.md` (4 pages).
- SmartPOS today: Source match 7/18 captions; missing: Event Condition; Event Narration; Event Settings; Events. Source search found: Event Name; Phone Number; Sales Invoice; Send Email; Send SMS.
- Change needed: build or align: Event Condition; Event Narration; Event Settings; Events; Export All Events; Export Selected Event.
- PDF: D426 p1–p4 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/CustomerManagerView.cs`

**D2-306** `PARTIAL` · D685 · `NEW_DETAIL_FROM_DOC2` · Wave 6
- Original: Two similar Reports showing different data — screens and captions in `cbatch_82.md` (2 pages).
- SmartPOS today: Source match 7/12 captions; missing: Category Name groups; From/To Date; Sales Report By Category In Date Range; Sales Returns list. Source search found: Business Location; Canceled; Cleared; Item Code; Item Name.
- Change needed: build or align: Category Name groups; From/To Date; Sales Report By Category In Date Range; Sales Returns list; Sales Summary By Month by Category.
- PDF: D685 p1–p2 · SmartPOS: `Themes/Theme.xaml`, `Models/SavedInvoice.cs`

### Settings / Set-Up

**D2-307** `PARTIAL` · D020 · `ALREADY_KNOWN` · Wave 7
- Original: Customer Facing Display in  HDPOS Smart — screens and captions in `cbatch_01.md` (8 pages).
- SmartPOS today: Old PDF 004 · DOC-067: Welcome settings exist. In Progress and Complete screens marked not built yet.. Source search found: Add Banner; Change Font; In Progress; Invoice Completion; Show Offer Details.
- Change needed: build or align: Delay Before Clear; Show Banner; Show Customer Details; Show Discount; Show Logo; Show Round Off.
- PDF: D020 p1–p8 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-308** `MISSING` · D108 · `NEW_FROM_DOC2` · Wave 7
- Original: How to add New Event Definition in HDPOS Smart (using Object) — screens and captions in `cbatch_04.md` (6 pages).
- SmartPOS today: Source match 2/12 captions; missing: Actions Create; Delete. With Data; Email Event Details; Event Settings. Source search found: Event Code; Event Name.
- Change needed: build or align: Actions Create; Delete. With Data; Email Event Details; Event Settings; HTML Email Format; Log Level.
- PDF: D108 p1–p6 · SmartPOS: `Views/SetUpListSpecs.cs`

**D2-309** `MISSING` · D362 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to do email settings for different transactions in HDPOS smart — screens and captions in `cbatch_14.md` (10 pages).
- SmartPOS today: Source match 5/25 captions; missing: Advance Booking Email; Appointment Email; Cheque Email; Copy Email Setting. Source search found: Document Settings; Estimate Invoice; Receive Payment; Sales Invoice; User Name.
- Change needed: build or align: Advance Booking Email; Appointment Email; Cheque Email; Copy Email Setting; Coupon Email; Customer Item Email.
- PDF: D362 p1–p10 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-310** `WRONG_SCREEN` · D443 · `ALREADY_KNOWN` · Wave 7
- Original: How to go to help in HDPOS smart — screens and captions in `cbatch_20.md` (2 pages).
- SmartPOS today: Old PDF 134 · DOC-014: F1 opened Keyboard Shortcuts on 19 Dec (verified). PDF vs button_audit Help-tile conflict remains.. Source search found: nothing.
- Change needed: build or align: Stand Alone.
- PDF: D443 p1–p2 · SmartPOS: no source match (search notes: findings captions)

**D2-311** `PARTIAL` · D473 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to limit back date transactions till a particular day of a month — screens and captions in `cbatch_25.md` (5 pages).
- SmartPOS today: Source match 43/63 captions; missing: Application Tab; Barcode Includes Prefix checked; Barcode Prefix W; Change Date checked. Source search found: AMC Manageme; Access Requests; Additional Licenses; Always Show; Appointment Fields.
- Change needed: build or align: Application Tab; Barcode Includes Prefix checked; Barcode Prefix W; Change Date checked; Change Number unchecked; Customer Rela.
- PDF: D473 p1–p5 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-312** `MISSING` · D474 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to limit back date transactions to a certain number of days — screens and captions in `cbatch_25.md` (5 pages).
- SmartPOS today: Source match 3/11 captions; missing: Application Tab; Change Date checked; Change Number unchecked; From General Settings. Source search found: Edit Document Number And Date; For Example; Sales Invoice.
- Change needed: build or align: Application Tab; Change Date checked; Change Number unchecked; From General Settings; From System Settings; Prefix Hyp-I.
- PDF: D474 p1–p5 · SmartPOS: `Views/EditDocumentNumberDateWindow.cs`, `Services/DialogService.cs`

**D2-313** `MISSING` · D569 · `NEW_FROM_DOC2` · Wave 7
- Original: How to Resize Manager screen in HDPOS Smart — screens and captions in `cbatch_66.md` (2 pages).
- SmartPOS today: Source match 0/4 captions; missing: Resize Manager; Set-Up/Manage Items window; manager window size gets adjusted and icons on left side get hide; to maximize the screen. Source search found: nothing.
- Change needed: build or align: Resize Manager; Set-Up/Manage Items window; manager window size gets adjusted and icons on left side get hide; to maximize the screen.
- PDF: D569 p1–p2 · SmartPOS: no source match (search notes: findings captions)

### Other

**D2-314** `PARTIAL` · D520 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to move the missing invoice numbers Up and Down — screens and captions in `cbatch_37.md` (10 pages).
- SmartPOS today: Source match 23/45 captions; missing: Apply Date unchecked. Rows; Barcode Pri.... Bottom buttons Backup Database; Increase Invoice; Increment Invoice. Source search found: Access Rig; Business Lo; Cash Regist; Cash Register; Delete Invoice.
- Change needed: build or align: Apply Date unchecked. Rows; Barcode Pri.... Bottom buttons Backup Database; Increase Invoice; Increment Invoice; Increment Invoice Numbers; Lakshman Rao.
- PDF: D520 p1–p10 · SmartPOS: `Models/SetUpModule.cs`, `Themes/Theme.xaml`

**D2-315** `MISSING` · D571 · `NEW_FROM_DOC2` · Wave 7
- Original: How to restore a database in HDPOS smart — screens and captions in `cbatch_67.md` (3 pages).
- SmartPOS today: Source match 1/9 captions; missing: Are you sure to Proceed?; Database Backup Files (*.bak); Database Restore Warning; Restore Database from file. Source search found: Restore Database.
- Change needed: build or align: Are you sure to Proceed?; Database Backup Files (*.bak); Database Restore Warning; Restore Database from file; Restore Success; Restoring a database means replacing your existing database with some other database.
- PDF: D571 p1–p3 · SmartPOS: `Views/SetUpWindow.xaml.cs`

**D2-316** `PARTIAL` · D574 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to restrict your staff from selling negative stock items — screens and captions in `cbatch_67.md` (5 pages).
- SmartPOS today: Source match 12/31 captions; missing: ) is more than the available Quantity/Weight (; Accept Expired Batch; Accept Negative Stock; Access Request - Delete Request. Source search found: Access Rights; Computer Group Name; Computer Groups; Computer Name; Functionality Group.
- Change needed: build or align: ) is more than the available Quantity/Weight (; Accept Expired Batch; Accept Negative Stock; Access Request - Delete Request; Access Rights - Export Access Rights …; Add Coupon - Add Coupon.
- PDF: D574 p1–p5 · SmartPOS: `Views/AccessRightsView.cs`, `Services/StoreData.Inventory.cs`

**D2-317** `PARTIAL` · D575 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to return only free items to the supplier — screens and captions in `cbatch_67.md` (3 pages).
- SmartPOS today: Source match 28/51 captions; missing: Advance/Apply Towards Pending; Available Return; Available Return Free Quantity; Available Return PaidQuantity. Source search found: Add All Item; Adjustment Amount; Available Stock; Created By; Expiry Date.
- Change needed: build or align: Advance/Apply Towards Pending; Available Return; Available Return Free Quantity; Available Return PaidQuantity; Current Freight Charges; From Date/To Date.
- PDF: D575 p1–p3 · SmartPOS: `Views/GrnWindow.xaml.cs`, `Views/SetUpListSpecs.cs`

**D2-318** `PARTIAL` · D576 · `NEW_FROM_DOC2` · Wave 7
- Original: How to run reports in HDReports Website_ — screens and captions in `cbatch_67.md` (3 pages).
- SmartPOS today: Source match 5/13 captions; missing: Download Report; Download Report Data as Excel; HDReports.CS Login; Report List. Source search found: Category Wise Stock; Category Wise Stock - Graph; Run Report; Sales Stock; Sales Stock Value.
- Change needed: build or align: Download Report; Download Report Data as Excel; HDReports.CS Login; Report List; Select Folder; Show Description.
- PDF: D576 p1–p3 · SmartPOS: `Services/ReportCatalog.cs`, `Views/SetUpPages34.cs`

**D2-319** `PARTIAL` · D578 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to save a report output in excel — screens and captions in `cbatch_67.md` (2 pages).
- SmartPOS today: Source match 4/8 captions; missing: Define Report; Define Report Layout; Do you want to lose this report layout completely?; Set-Up → Reports. Source search found: Clone Report; Modify Report; Preview Report; Remove Layout.
- Change needed: build or align: Define Report; Define Report Layout; Do you want to lose this report layout completely?; Set-Up → Reports.
- PDF: D578 p1–p2 · SmartPOS: `Views/ReportManagerView.cs`, `Services/ReportCatalog.cs`

**D2-320** `SETTING_DEAD` · D582 · `ALREADY_KNOWN` · Wave 7
- Original: How to scan Batch Number from Barcode field in HDPOS smart — screens and captions in `cbatch_68.md` (5 pages).
- SmartPOS today: Old PDF 168 · DOC-034: Specify Order link exists. Batch-number scan on bill not confirmed.. Source search found: All Documents; Allow Negative Stock; Allow Negative Stock In Purchase Return; Allow Sales Return; Consider Fractional Days In Penalty Calculation.
- Change needed: build or align: Allow To Associate Customer With Godown; GST. All Documents; Received Item Entry; Save & Print Booking; Save Booking; Specify Order To Scan From Barcode Settings.
- PDF: D582 p1–p5 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-321** `SETTING_DEAD` · D583 · `ALREADY_KNOWN` · Wave 7
- Original: How to scan Label Number from Barcode field_ (1) — screens and captions in `cbatch_68.md` (4 pages).
- SmartPOS today: Old PDF 169 · DOC-034: Label scan order setting exists. Billing label scan not confirmed.. Source search found: Add Label; Advance Functionalities; All Documents; Allow Label; Allow Label To Scan From Barcode.
- Change needed: build or align: CTRL + L; Employee. Label tab; p4 Note; tagged.
- PDF: D583 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-322** `PARTIAL` · D587 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to see print preview of a saved sales invoice — screens and captions in `cbatch_68.md` (4 pages).
- SmartPOS today: Source match 12/18 captions; missing: GST Tax Invoice with Composite Sales return by HSN Summary; Item Name/HSN/Qty/Basic Ra/Total; Microsoft XPS Document Writer; Page spinner. Receipt. Source search found: BILL NO; GST Tax Invoice; Grand Total; Preview Report; Print Report.
- Change needed: build or align: GST Tax Invoice with Composite Sales return by HSN Summary; Item Name/HSN/Qty/Basic Ra/Total; Microsoft XPS Document Writer; Page spinner. Receipt; Pyt. Typ; … by Tax Summary.
- PDF: D587 p1–p4 · SmartPOS: `Services/ReportLayouts.cs`, `Views/ReportParameterWindow.cs`

**D2-323** `PARTIAL` · D592 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to sell a package — screens and captions in `cbatch_69.md` (6 pages).
- SmartPOS today: Source match 35/61 captions; missing: "Code Format" Updated Successfully; Cancel Discount; Define own; Dinning Tables. Source search found: Advance Booki; Amount Received; Bank Transfer; Business Location; Cash Register.
- Change needed: build or align: "Code Format" Updated Successfully; Cancel Discount; Define own; Dinning Tables; Document Number link; Hide Offer Details.
- PDF: D592 p1–p6 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `ViewModels/PaymentDetailViewModel.cs`

**D2-324** `PARTIAL` · D593 · `NEW_FROM_DOC2` · Wave 7
- Original: How to send a email of sales invoice to customer from HDPOS smart — screens and captions in `cbatch_69.md` (7 pages).
- SmartPOS today: Source match 46/84 captions; missing: Advance Booking EMail; After Picking Held Invoice; Allow Invoice with Zero Grand Total; Appointment Email. Source search found: Allow Invoice; Allow Sales Return; Ask For Email Template; Ask For Invoice; Ask For Invoice Delivery Information.
- Change needed: build or align: Advance Booking EMail; After Picking Held Invoice; Allow Invoice with Zero Grand Total; Appointment Email; Ask For Email Template…; Cheque Email.
- PDF: D593 p1–p7 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-325** `PARTIAL` · D594 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to send an email or SMS about the status of customer’s item (given for servicing or stitching) when it gets updated — screens and captions in `cbatch_69.md` (6 pages).
- SmartPOS today: Source match 12/40 captions; missing: Attach Items; Cancel. Information; Change/Remove Photo; Customer Email + Send Email. Source search found: Change Status; Current Stock; Customer Details; Customer Name; Email Setting Manager.
- Change needed: build or align: Attach Items; Cancel. Information; Change/Remove Photo; Customer Email + Send Email; Customer Item Email; Customer Item Name.
- PDF: D594 p1–p6 · SmartPOS: `Views/CustomerManagerView.cs`, `Services/ReportCatalog.cs`

**D2-326** `MISSING` · D595 · `ALREADY_KNOWN` · Wave 7
- Original: How to send data from HDPOS smart to Weighing scale_ — screens and captions in `cbatch_69.md` (5 pages).
- SmartPOS today: Old PDF 173 · DOC-042: Send Data to Weighing Scale tile not found.. Source search found: Item Name; Sales Price; Serial Port.
- Change needed: build or align: Items with Weighing Scale Item Code; Likely HARDWARE_DEPENDENT; Port Number; S No. From; Send Data To Weighing Scale; Send Data to Weighing Scale.
- PDF: D595 p1–p5 · SmartPOS: `MainWindow.xaml.cs`, `MainWindow.xaml`

**D2-327** `WRONG_SCREEN` · D596 · `ALREADY_KNOWN` · Wave 7
- Original: How to send Financial Account Transaction data to Tally — screens and captions in `cbatch_70.md` (12 pages).
- SmartPOS today: Old PDF 172 · DOC-012: Transfer Data tiles are business-location send/receive, not Tally export.. Source search found: Bank Acco; Bank Accounts; Credit Amount; Customer G; Daily Sales.
- Change needed: build or align: ACCOUNT TRANSACTION; Accounting Computer IP Address localhost; Alternate Account Name; Books Beginning From; Current Liabilities; Data Transfer Files (.HDACTPKT).
- PDF: D596 p1–p12 · SmartPOS: `Models/SetUpModule.cs`, `Views/SetUpListSpecs.cs`

**D2-328** `PARTIAL` · D597 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to send invoice estimate to customer though email — screens and captions in `cbatch_70.md` (9 pages).
- SmartPOS today: Source match 29/47 captions; missing: Advance Booking Email; Appointment Email; BILL NO blank; Cheque Email. Source search found: Additional Receipt Settings; Document Settings; Edit Business Location; Email Setting; Email Template Setting.
- Change needed: build or align: Advance Booking Email; Appointment Email; BILL NO blank; Cheque Email; Coupon Email; Customer Item Email.
- PDF: D597 p1–p9 · SmartPOS: `Views/BusinessLocationManagerView.cs`, `Views/SetUpListSpecs.cs`

**D2-329** `PLACEHOLDER` · D598 · `ALREADY_KNOWN` · Wave 7
- Original: How to send reports through Email or SMS — screens and captions in `cbatch_70.md` (4 pages).
- SmartPOS today: Old PDF 174 · DOC-026: Email Pdf tile: Sending a report by e-mail is not built yet.. Source search found: Business Location; Email; Pick Message; Preview Report; Print Report.
- Change needed: build or align: Contact No; For Laser Reports; Number of Characters; Only text reports can be sent as SMS; Save as PDF; To Email.
- PDF: D598 p1–p4 · SmartPOS: `Views/ReportParameterWindow.cs`, `Views/SetUpListSpecs.cs`

**D2-330** `PARTIAL` · D599 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to send request from your phone to run a scheduler in HDPOS smart — screens and captions in `cbatch_70.md` (6 pages).
- SmartPOS today: Source match 20/36 captions; missing: Add Schedule Details; Cancel. Success; Handshake None; Manage Scheduler. Source search found: Can request reports via SMS; Error Info; In SMS Setting; Is Active; Last Run Date Time.
- Change needed: build or align: Add Schedule Details; Cancel. Success; Handshake None; Manage Scheduler; On a Schedule; Parity None.
- PDF: D599 p1–p6 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-331** `PARTIAL` · D600 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to send SMS of pending payment to customers — screens and captions in `cbatch_70.md` (6 pages).
- SmartPOS today: Source match 9/22 captions; missing: Are you sure you want to send sms to all customer with matching condition?; Are you sure you want to send sms to selected customer with matching condition?; Manage Sms History; Message send successfully. Source search found: In Sms History; Mobile Number; Only Customer With Pending Payment; Out Sms Queue; Pick Message.
- Change needed: build or align: Are you sure you want to send sms to all customer with matching condition?; Are you sure you want to send sms to selected customer with matching condition?; Manage Sms History; Message send successfully; Pending for more than Days; SMS Template.
- PDF: D600 p1–p6 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/CustomerManagerView.cs`

**D2-332** `MISSING` · D601 · `NEW_FROM_DOC2` · Wave 7
- Original: How to send time token SMS and Email notification to customers_ — screens and captions in `cbatch_70.md` (3 pages).
- SmartPOS today: Source match 2/15 captions; missing: Change Date Time; Change Token Start Date; Send Email to Business Location; Send Email to Customers. Source search found: After Save Invoice; Create Time Token.
- Change needed: build or align: Change Date Time; Change Token Start Date; Send Email to Business Location; Send Email to Customers; Send Notification; Send Notification Before.
- PDF: D601 p1–p3 · SmartPOS: `Views/ReturnableAmountWindow.xaml`, `Views/ItemFormWindow.xaml`

**D2-333** `PARTIAL` · D602 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set a customized report as a default print format for a document type in HDPOSsmart — screens and captions in `cbatch_71.md` (6 pages).
- SmartPOS today: Source match 19/38 captions; missing: Add Printer Setting; Cancel. **Select Report Def**; Cancel. Result "Sales Invoice_Laser; Cancel. Right toolbar. Source search found: Document Type; Hot Key; Last Run Date; Last Update Date; Next Page.
- Change needed: build or align: Add Printer Setting; Cancel. **Select Report Def**; Cancel. Result "Sales Invoice_Laser; Cancel. Right toolbar; Clone Printer Setting; Edit Report.
- PDF: D602 p1–p6 · SmartPOS: `Views/ReportManagerView.cs`, `Models/SetUpModule.cs`

**D2-334** `PLACEHOLDER` · D603 · `ALREADY_KNOWN` · Wave 7
- Original: How to set a customized sales invoice report as a default report in HDPOSsmart_ — screens and captions in `cbatch_71.md` (9 pages).
- SmartPOS today: Old PDF 176 · DOC-025: Invoice Printer Settings is not built yet.. Source search found: Edit Business Location; GST Tax Invoice; Hot Key; Invoice Printer Settings; Next Page.
- Change needed: build or align: Cancel. Note; DocumentType/Sales Inv; Edit Report; Manage Printer Setting; No. Note text; Records; OK, Cancel. Note.
- PDF: D603 p1–p9 · SmartPOS: `Views/ReportManagerView.cs`, `Models/Reports.cs`

**D2-335** `PARTIAL` · D604 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set Indian Rupee symbol as currency Symbol in HDPOS smart — screens and captions in `cbatch_71.md` (4 pages).
- SmartPOS today: Source match 9/14 captions; missing: Currency Symbol Font Setting "Verdana; Currency Symbol with Normal Font; Restart?; Rupee Foradian. Source search found: Change Font; Currency Setting; Currency Symbol Font Setting; Currency Symbol with Specialized Font; For SmartPOS.
- Change needed: build or align: Currency Symbol Font Setting "Verdana; Currency Symbol with Normal Font; Restart?; Rupee Foradian; Symbol Postion Left/Right.
- PDF: D604 p1–p4 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-336** `PARTIAL` · D605 · `ALREADY_KNOWN` · Wave 7
- Original: How to set Loyalty Redemption Settings in HDPOS smart — screens and captions in `cbatch_71.md` (3 pages).
- SmartPOS today: Old PDF 175 · DOC-053: Redemption fields used by redeem. Dedicated Set Loyalty Redemption Setting screen not confirmed.. Source search found: End Date; Is Active; Is Default; Loyalty Points Expire After; Loyalty Points Have Expiration Date.
- Change needed: build or align: Loyalty Redemption Settings; Redemption Rule; Referal Points; Show All Loyalty Settings; Show Inactive Settings; Show Inactive Settings Only.
- PDF: D605 p1–p3 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/HiddenModuleForms.cs`

**D2-337** `PARTIAL` · D606 · `ALREADY_KNOWN` · Wave 7
- Original: How to Set reorder level for an item — screens and captions in `cbatch_71.md` (5 pages).
- SmartPOS today: Old PDF 022 · DOC-051: Reorder Management list exists. Assign Reorder Quantity dialog not confirmed.. Source search found: Business Location Name; Credit Card; Credit Card Slips; Customer Grou; Financial Acco.
- Change needed: build or align: Assign ReOrder Quantity; Item reorder stock; Maintain Maximum Stock; Maintain Maximum Stock" checkbox; Maximum stock to keep; Minimum stock required for eShop.
- PDF: D606 p1–p5 · SmartPOS: `Views/SetUpPages2.cs`, `Models/SetUpModule.cs`

**D2-338** `PARTIAL` · D608 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set SMS Gateway — screens and captions in `cbatch_71.md` (4 pages).
- SmartPOS today: Source match 5/8 captions; missing: English format e.g; From=SAMPLE&To=[TONUMBER]&Body=[MSGTEXT]; You have successfully set the SMS Settings. Source search found: Gateway Password; Gateway User Id; POST Content Type; SMS Settings; Send Sms Setting.
- Change needed: build or align: English format e.g; From=SAMPLE&To=[TONUMBER]&Body=[MSGTEXT]; You have successfully set the SMS Settings.
- PDF: D608 p1–p4 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-339** `PARTIAL` · D609 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set up Scheduler for e-mail — screens and captions in `cbatch_72.md` (5 pages).
- SmartPOS today: Source match 13/29 captions; missing: ), Login, Logout, At time; Add Schedule Details; Delete When Expired; Do not Schedule. Source search found: Email Setting Manager; End Time; Error Info; Is Active; Last Run Date Time.
- Change needed: build or align: ), Login, Logout, At time; Add Schedule Details; Delete When Expired; Do not Schedule; Email body; Fixed Time.
- PDF: D609 p1–p5 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/SetUpForms.cs`

**D2-340** `MISSING` · D610 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set up Scheduler for SMS — screens and captions in `cbatch_72.md` (4 pages).
- SmartPOS today: Source match 2/9 captions; missing: Add Schedule Details; Add Schedule Details with Action SMS; Maximum SMS retry count 3; Receiver Email disabled. Source search found: Logically break long unicode SMS; Send Sms Setting.
- Change needed: build or align: Add Schedule Details; Add Schedule Details with Action SMS; Maximum SMS retry count 3; Receiver Email disabled; Receiver Phone enabled; Your in SMS will expire in 30 Day(s).
- PDF: D610 p1–p4 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-341** `MISSING` · D611 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to set up scheduler in HDPOS — screens and captions in `cbatch_72.md` (6 pages).
- SmartPOS today: Source match 1/8 captions; missing: Date + Time. Daily; Last + Select All; On Date(s); On Week Days. Source search found: On Date.
- Change needed: build or align: Date + Time. Daily; Last + Select All; On Date(s); On Week Days; On Week Days" First; One Time.
- PDF: D611 p1–p6 · SmartPOS: `Views/HiddenModuleSpecs.cs`, `Views/SetUpListSpecs.cs`

**D2-342** `MISSING` · D617 · `NEW_FROM_DOC2` · Wave 7
- Original: How to start a new database in HDPOSsmart CS if I am using SQL server database — screens and captions in `cbatch_73.md` (1 pages).
- SmartPOS today: Source match 0/3 captions; missing: 4. Look for; HD.Settings.Config; name. 3. Go to Start → Run and type. Source search found: nothing.
- Change needed: build or align: 4. Look for; HD.Settings.Config; name. 3. Go to Start → Run and type.
- PDF: D617 p1–p1 · SmartPOS: no source match (search notes: findings captions)

**D2-343** `MISSING` · D619 · `NEW_FROM_DOC2` · Wave 7
- Original: How to Start and Restart SQL server — screens and captions in `cbatch_73.md` (1 pages).
- SmartPOS today: Source match 0/3 captions; missing: SQL Server (MSSQLSERVER); Start → Services; services.msc. Source search found: nothing.
- Change needed: build or align: SQL Server (MSSQLSERVER); Start → Services; services.msc.
- PDF: D619 p1–p1 · SmartPOS: no source match (search notes: findings captions)

**D2-344** `MISSING` · D620 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to start subscription for HD Products_ — screens and captions in `cbatch_73.md` (6 pages).
- SmartPOS today: Source match 2/15 captions; missing: Add to Subscription; Create New Subscription; Cycle Monthly/Yearly; Enter User Details. Source search found: Expiration Date; Sales Invoice.
- Change needed: build or align: Add to Subscription; Create New Subscription; Cycle Monthly/Yearly; Enter User Details; Login / Sign Up; Payment Summary.
- PDF: D620 p1–p6 · SmartPOS: `Views/CreditCardTransactionDetailWindow.cs`, `Views/SettingsDialogs.cs`

**D2-345** `MISSING` · D621 · `ALREADY_KNOWN` · Wave 7
- Original: How to submit an error in HDPOS smart — screens and captions in `cbatch_73.md` (2 pages).
- SmartPOS today: Old PDF 178 · DOC-071: Stock/error paths say sending errors to support is not built yet.. Source search found: Company Name; Phone Number; buttons.
- Change needed: build or align: ) example text; Additional Notes; Email Address; Error Submit Form; Submit Error to Support; Transaction failed due to insufficient amount in cash register.
- PDF: D621 p1–p2 · SmartPOS: `Views/SetUpListSpecs.cs`, `Views/DashboardAboutWindows.cs`

**D2-346** `MISSING` · D623 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to switch license key from one computer to another — screens and captions in `cbatch_73.md` (4 pages).
- SmartPOS today: Source match 5/27 captions; missing: Activate License; Activation Code; Business Type; Contact Us. Source search found: Business Name; For single cash register; License Key; Referred By; Your Computer Id is.
- Change needed: build or align: Activate License; Activation Code; Business Type; Contact Us; Email Address Associated with License Key; Email Registration Form.
- PDF: D623 p1–p4 · SmartPOS: `Views/OnboardWindow.cs`, `Views/SettingsDialogs.cs`

**D2-347** `PARTIAL` · D625 · `NEW_FROM_DOC2` · Wave 7
- Original: How to synchronize data when working in disconnected mode in HDPOS smart — screens and captions in `cbatch_74.md` (3 pages).
- SmartPOS today: Source match 10/21 captions; missing: Adjusting data on Cloud Server, please wait; Advanced Disconnected Sync; Advanced Sync; Close. Note. Source search found: Data Sync; Force Complete Sync; Force Complete Sync Data; Force Complete Sync Images; Image Sync.
- Change needed: build or align: Adjusting data on Cloud Server, please wait; Advanced Disconnected Sync; Advanced Sync; Close. Note; Disconnected Terminal; Disconnected Terminal Sync.
- PDF: D625 p1–p3 · SmartPOS: `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs`

**D2-348** `WRONG_SCREEN` · D628 · `ALREADY_KNOWN` · Wave 7
- Original: How to take cash out of Cash Register — screens and captions in `cbatch_74.md` (2 pages).
- SmartPOS today: Old PDF 180 · DOC-005: Open Cash Register tile opens CR Sessions, not the PDF payout form.. Source search found: Billing Screen; Cash Amount; Cash Register; Open Cash Register.
- Change needed: build or align: Note + Pick Message; Paying To; The cash register must already be started for you to open a cash register; Transaction Number.
- PDF: D628 p1–p2 · SmartPOS: `MainWindow.xaml.cs`, `Models/AppSettings.cs`

**D2-349** `PARTIAL` · D630 · `ALREADY_KNOWN` · Wave 7
- Original: How to take payment for a sales invoice through Gift Card — screens and captions in `cbatch_74.md` (4 pages).
- SmartPOS today: Old PDF 181 · DOC-007: Gift Card tab has Add/Remove grid. Dedicated Add Gift Card For Payment dialog not confirmed.. Source search found: Add Gift Card For Payment; Amount Received; Gift Card; Gift Card Amount; Gift Card Used Amount.
- Change needed: build or align: Amount To Be Used; Cancel. After OK; Gift Card Number + Refresh; Pay Now Gift Card; Pay Now Gift Card tab.
- PDF: D630 p1–p4 · SmartPOS: `ViewModels/PaymentDetailViewModel.cs`, `Services/StoreData.HiddenModules.cs`

**D2-350** `MISSING` · D631 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to track cash register transactions (sales invoices, sales returns, estimates, advance bookings,and received payments) (1) — screens and captions in `cbatch_74.md` (2 pages).
- SmartPOS today: Source match 5/17 captions; missing: Advance Booking Manger; Cash Register's Advance Booking; Cash Register's Estimates; Cash Register's Receive Payment. Source search found: Cash Register; Manage Cash Register; Receive Payment; Receive Payment Manager; Sales Invoice.
- Change needed: build or align: Advance Booking Manger; Cash Register's Advance Booking; Cash Register's Estimates; Cash Register's Receive Payment; Cash Register's Sales Invoices; Cash Register's Sales Returns.
- PDF: D631 p1–p2 · SmartPOS: `Themes/Theme.xaml`, `Models/SetUpModule.cs`

**D2-351** `MISSING` · D632 · `ALREADY_KNOWN` · Wave 7
- Original: How to track the stock that is in transit_ (2) — screens and captions in `cbatch_74.md` (4 pages).
- SmartPOS today: Old PDF 182 · DOC-018: Transit fields and In Transit status not built.. Source search found: Advance Functionalities; All Documents; Allow Stock; Allow Stock Transactions Between Companies; Allow To Keep Stock.
- Change needed: build or align: Courier Company Name; Date. Footer has Load Sample Database; Docket Number; Field One; General Settings Stock; General Settings Stock Transfer tab.
- PDF: D632 p1–p4 · SmartPOS: `Views/TransferStockView.cs`, `Views/SettingsDialogs.cs`

**D2-352** `MISSING` · D635 · `ALREADY_KNOWN` · Wave 7
- Original: How to transfer labels from one warehouse to another warehouse_ — screens and captions in `cbatch_75.md` (4 pages).
- SmartPOS today: Old PDF 183: Move Labels tile not on Labels page.. Source search found: Bank Acco; Company Name; Customer G; Daily Sales; From Warehouse.
- Change needed: build or align: Close. Rules; Done processing Excel file; From/To + Apply Date Range; If there is any label heading for label, then you have to type it manually; Label Creation Date; Label Number + Add.
- PDF: D635 p1–p4 · SmartPOS: `Models/SetUpModule.cs`, `Views/SetUpListSpecs.cs`

**D2-353** `PARTIAL` · D636 · `ALREADY_KNOWN` · Wave 7
- Original: How to transfer money from Cash Register to Bank Account in HDPOS smart — screens and captions in `cbatch_75.md` (4 pages).
- SmartPOS today: Old PDF 184 · DOC-038: Transfer To Cash Register checkbox exists. Bank path not opened.. Source search found: Account Number; Add New Cash Transfer; Bank Account Number; Bank Branch; Bank Code.
- Change needed: build or align: Account Description; Account Search Code; Add New Bank Account; Add New Bank Branch; Bank Account Manager; Bank Branch Manager.
- PDF: D636 p1–p4 · SmartPOS: `Views/CashTransferWindow.xaml`, `Views/SetUpPages2.cs`

**D2-354** `PARTIAL` · D637 · `ALREADY_KNOWN` · Wave 7
- Original: How to Transfer money from one cash register to another — screens and captions in `cbatch_75.md` (5 pages).
- SmartPOS today: Old PDF 023 · DOC-038: Cash Transfer window exists. Card/cheque selection tiles not fully confirmed.. Source search found: To Cash Register; Transfer To Cash Register.
- Change needed: build or align: To Cash Register filled.
- PDF: D637 p1–p5 · SmartPOS: `Models/ToolStripCatalogue.cs`, `Views/SetUpPages2.cs`

**D2-355** `SETTING_DEAD` · D640 · `ALREADY_KNOWN` · Wave 7
- Original: How to translate any text displayed in HDPOS using Translation feature_ — screens and captions in `cbatch_75.md` (13 pages).
- SmartPOS today: Old PDF 186 · DOC-030: Apply Translation checkbox exists. Alt+middle-click translation UI missing.. Source search found: Advance Functionalities; Alt + Mouse Middle Button Click On Any Text; Cash Register; Collect All Application Text; Collect All Untranslated Text.
- Change needed: build or align: &Item Name; Apply Only To This Control; Are you sure, you want to remove "[1]" from invoice ?; Current Translation; Delete This Entry; New Translation.
- PDF: D640 p1–p13 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-356** `PARTIAL` · D641 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to update batch details on an item — screens and captions in `cbatch_75.md` (5 pages).
- SmartPOS today: Source match 12/28 captions; missing: Apply Creation Date; Cancel. Confirm; Current Basic Price; Current Batch. Source search found: Batch Number; Creation Date; Expiry Date; Item Name; My MRP.
- Change needed: build or align: Apply Creation Date; Cancel. Confirm; Current Basic Price; Current Batch; Current Batch Number; Current Expiry Date.
- PDF: D641 p1–p5 · SmartPOS: `Views/SetUpListSpecs.cs`, `Themes/Theme.xaml`

**D2-357** `PARTIAL` · D642 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to update item level In StateOut State tax for Sales and Purchase via excel in HDPOS smart — screens and captions in `cbatch_76.md` (9 pages).
- SmartPOS today: Source match 28/51 captions; missing: Advance Functionalities list; Allow Special Characters in Barcode; Backup Warning; Database is backed up successfully. Source search found: Always Show; Application; Back Date; Billing Window; Calendar Date of Month.
- Change needed: build or align: Advance Functionalities list; Allow Special Characters in Barcode; Backup Warning; Database is backed up successfully; Enforce India GST Compliance; Export Item List.
- PDF: D642 p1–p9 · SmartPOS: `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

**D2-358** `PARTIAL` · D643 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to update item's sales price while processing sales invoice_ — screens and captions in `cbatch_76.md` (3 pages).
- SmartPOS today: Source match 10/15 captions; missing: %Decrease By; %Increase By; For tax-structure items; Hide Tax Details. Source search found: Apply Change Permanently; Basic Total Price; Basic Unit Price; Change Item Price; Item Level Discount Amount.
- Change needed: build or align: %Decrease By; %Increase By; For tax-structure items; Hide Tax Details; New Base Price checkbox.
- PDF: D643 p1–p3 · SmartPOS: `MainWindow.xaml`, `Models/ItemSetup.cs`

**D2-359** `PARTIAL` · D645 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to update sales price markup_margin percentage for an item — screens and captions in `cbatch_76.md` (8 pages).
- SmartPOS today: Source match 10/24 captions; missing: Cancel. Callout; Change Price Document; Change Price Manager; Change Price Number. Source search found: Business Location; Change Price; Item Name; Item with barcode; Sales Price Markup Percent.
- Change needed: build or align: Cancel. Callout; Change Price Document; Change Price Manager; Change Price Number; Changed Percent; Changed Percentage.
- PDF: D645 p1–p8 · SmartPOS: `Themes/Theme.xaml`, `ViewModels/BillingViewModel.cs`

**D2-360** `MISSING` · D647 · `NEW_DETAIL_FROM_DOC2` · Wave 7
- Original: How to update the item's sales price by certain percentage using an excel_ — screens and captions in `cbatch_76.md` (9 pages).
- SmartPOS today: Source match 1/7 captions; missing: 'Item List' was saved successfully as; Database is backed up successfully; Export Item List; Import of "…" is completed successfully. Source search found: Item List.
- Change needed: build or align: 'Item List' was saved successfully as; Database is backed up successfully; Export Item List; Import of "…" is completed successfully; Start Import; → rename SALESPRICE to.
- PDF: D647 p1–p9 · SmartPOS: `Views/ItemManagerView.xaml.cs`, `Views/ItemManagerView.xaml`

**D2-361** `PARTIAL` · D697 · `ALREADY_KNOWN` · Wave 7
- Original: What is Computer ID and where do I find it — screens and captions in `cbatch_83.md` (3 pages).
- SmartPOS today: Old PDF 199 · DOC-073: About Us shows Computer Id. Registration/trial screens out of scope.. Source search found: Business Name; Computer Id; Product Version; Referred By; Your Computer Id is.
- Change needed: build or align: Business Type; Continue Trial; Enter License; Enter License Key; I already have a key; License Agreement tab.
- PDF: D697 p1–p3 · SmartPOS: `Views/DashboardAboutWindows.cs`, `Views/SettingsDialogs.cs`

## UNVERIFIED, OUT_OF_APP_SCOPE, HARDWARE_DEPENDENT, DUPLICATE_OF

These are not gaps claimed here. UNVERIFIED rows matched most captions in source but were not opened.

| PDF | Status | Evidence |
|---|---|---|
| D003 Allow Cash Transfer only to Master Cash Register.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D004 Apply additional tax on a sales invoice.pdf | UNVERIFIED | Source match 0/1 captions; missing: Apply on Basic |
| D006 Apply offers after adding items to sales invoice.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs` |
| D007 Auto round off invoice and GRN amount.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Models/AppSettings.cs` |
| D010 Cash Register Amount Mismatch.PDF | UNVERIFIED | `Themes/Theme.xaml`, `Models/SetUpModule.cs` |
| D016 Collect credit card commission from customers - Multiple credit card t | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D018 Convert multiple estimates to sales invoice.pdf | UNVERIFIED | `Views/SettingsLayouts.cs` |
| D019 Could not save database backup.pdf | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D023 Daily Sales - How can I check my Daily Sales.pdf | UNVERIFIED | Source match 0/0 captions |
| D024 Data mismatch in Inventory.PDF | UNVERIFIED | `Models/SetUpModule.cs`, `Models/Product.cs` |
| D025 Define AMC (Annual Maintenance Contract) period for an item in HDPOS s | UNVERIFIED | `MainWindow.xaml`, `Models/Product.cs` |
| D027 Define primary and secondary measuring unit of an item.pdf | UNVERIFIED | `MainWindow.xaml`, `Models/Product.cs` |
| D029 Enforce OTP for Redeeming Loyalty Points.pdf | UNVERIFIED | `Views/CustomerManagerView.cs`, `Themes/Theme.xaml` |
| D030 Error Message -The required files are missing in the application folde | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D031 Exporting stock quantity of all products to excel.pdf | UNVERIFIED | `Models/Product.cs`, `Models/SetUpModule.cs` |
| D032 General - How to change database to SQL Server Database.pdf | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D033 Getting Started with HDPOS smart(Super Market).PDF | OUT_OF_APP_SCOPE | `Views/BusinessLocationManagerView.cs`, `MainWindow.xaml.cs` |
| D035 HDPOS smart For Gaments.pdf | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D036 HDPOS smart reports for GSTR-1 (Sales).PDF | UNVERIFIED | `Views/ChartControl.cs`, `Views/ReportParameterWindow.cs` |
| D037 HDPOS smart reports for GSTR-2 (Purchase).PDF | UNVERIFIED | Source match 0/0 captions |
| D041 How apply offer coupon to sales invoice.pdf | UNVERIFIED | Source match 0/0 captions |
| D042 How can I attach a Note to every Sales Invoice.pdf | UNVERIFIED | `Themes/Theme.xaml`, `MainWindow.xaml` |
| D043 How can I change the tax of saved sales invoice.pdf | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml`, `MainWindow.xaml` |
| D044 How can I check the Sales for a given period.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D046 How can I give last minute discount to my customer.pdf | UNVERIFIED | `Views/SpotDiscountWindow.xaml`, `ViewModels/BillingViewModel.cs` |
| D047 How can I make my first sales invoice in HDPOS smart.PDF | UNVERIFIED | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D048 How can I stop my employees from creating sales invoice if there is no | UNVERIFIED | Source match 0/1 captions; missing: Accept Negative Stock |
| D049 How can I view Customer Ledger.pdf | UNVERIFIED | `Views/CashRegisterTransactionWindow.xaml`, `Views/LoyaltyTransactionWindow.xaml` |
| D051 How define offer applicable only for coupons.pdf | UNVERIFIED | Source match 0/0 captions |
| D053 How do I check my stock in HDPOS Smart.PDF | UNVERIFIED | `Models/Product.cs`, `Models/SetUpModule.cs` |
| D054 How do I create Employee User Name and Password.pdf | UNVERIFIED | `Views/EmployeeManagerView.cs` |
| D055 How do I make bill through Amazon or Flipkart.pdf | OUT_OF_APP_SCOPE | `Models/Customer.cs`, `Themes/Theme.xaml` |
| D056 How do I Print My First Bill in HDPOS smart.PDF | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs` |
| D058 How do I sort my items purchased in big quantities into smaller quanti | UNVERIFIED | `Models/Product.cs`, `Models/SetUpModule.cs` |
| D059 How do I transfer stock from my store to my franchise store.pdf | UNVERIFIED | Source match 0/2 captions; missing: Transfer Stock Add Stock; Warehouse manager Add New Warehouse |
| D060 How to activate .NET 3.5 in Windows 7, Windows 8 and Windows 10.pdf | OUT_OF_APP_SCOPE | Old PDF 024: OS prerequisite only. |
| D061 How to add a Bank and Bank Account in software.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/PaymentTabs.xaml` |
| D062 How to add a customer only by providing mobile number (1).pdf | DUPLICATE_OF | Exact duplicate of How to add a customer only by providing mobile number.pdf (same sha). Not re-read. |
| D064 How to add a new appointment.pdf | UNVERIFIED | Source match 0/0 captions |
| D065 How to add a package.pdf | UNVERIFIED | Source match 0/0 captions |
| D067 How to add a table.pdf | UNVERIFIED | Source match 0/0 captions |
| D072 How to add an Item in HDPOS for which you do not maintain Stock.PDF | UNVERIFIED | Source match 0/1 captions; missing: Do Not Maintain Stock |
| D073 How to add an item in HDPOS smart.PDF | UNVERIFIED | `Views/ItemFormWindow.xaml.cs`, `Models/Product.cs` |
| D074 How to add an item level note.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `MainWindow.xaml` |
| D075 How to add an item with different purchase and sales measuring units.p | UNVERIFIED | Old PDF 037 · DOC-044: Packaging fields expected on item form. Not opened. |
| D080 How to add composition scheme supplier in HDPOS smart.pdf | UNVERIFIED | Source match 0/0 captions |
| D081 How to add composition taxable customer in HDPOS smart.pdf | UNVERIFIED | Source match 0/0 captions |
| D082 How to add computers and assign to computer group in HDPOS smart-conve | UNVERIFIED | Source match 0/2 captions; missing: Create New Computer; IP Address |
| D083 How to add credit note received from supplier in HDPOS smart.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D084 How to add credit note to supplier against purchase return.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `Models/SetUpModule.cs` |
| D087 How to add customer’s place of supply in HDPOS smart.pdf | UNVERIFIED | Source match 0/1 captions; missing: State Manager |
| D088 How to add Finance agency.pdf | OUT_OF_APP_SCOPE | `Models/Customer.cs`, `Views/HiddenModuleSpecs.cs` |
| D089 How to add fiscal year in my code format.PDF | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D090 How to add Freight and Packaging charges to a sales invoice.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D092 How to add Freight charges and Packing charges to a sales invoice.PDF | UNVERIFIED | `Views/SettingsDialogs.cs`, `Models/AppSettings.cs` |
| D094 How to add item category.pdf | UNVERIFIED | `Views/CategoryManagerWindow.xaml.cs`, `Views/CategoryManagerWindow.xaml` |
| D098 How to Add Item Location in warehouse.pdf | UNVERIFIED | `MainWindow.xaml.cs`, `MainWindow.xaml` |
| D102 How to add license key for HDPOS smart.pdf | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Views/DashboardAboutWindows.cs` |
| D104 How to add missing items during stock correction in HDPOS Smart.pdf | UNVERIFIED | `Models/Product.cs`, `Models/SetUpModule.cs` |
| D106 How to add new customer quickly in HDPOSsmart.pdf | UNVERIFIED | Source match 0/0 captions |
| D107 How to add new customer quickly in pictorial billing.pdf | UNVERIFIED | Source match 0/0 captions |
| D109 How to add New Event in HDPOS smart (using Functionality).pdf | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml` |
| D110 How to add new Supplier quickly while creating GRN.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `Models/Purchase.cs` |
| D115 How to add previous or opening balance for a Customer.pdf | UNVERIFIED | `Views/CashRegisterTransactionWindow.xaml`, `ViewModels/ReceivePaymentViewModel.cs` |
| D116 How to add previous or opening balance for a Supplier.pdf | UNVERIFIED | Old PDF 048 · DOC-049: Supplier form exists. Opening-balance dialog not opened. |
| D117 How to add printer settings for KOT in HDPOS smart.pdf | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Models/AppSettings.cs` |
| D119 How to Add Spot Discount.pdf | UNVERIFIED | `Views/SpotDiscountWindow.xaml` |
| D122 How to add supplier place of supply in HDPOSsmart.PDF | UNVERIFIED | Old PDF 049 · DOC-049: Supplier form exists. Place of supply not opened. |
| D123 How to add UIN holder customer in HDPOS smart.PDF | UNVERIFIED | `Views/CustomerManagerView.cs` |
| D124 How to adjust customer pending amount with sales return amount.pdf | UNVERIFIED | `Views/CompositeSalesReturnWindow.xaml`, `Models/SalesReturnRecord.cs` |
| D125 How to adjust partial payment against pending Invoices in HDPOS smart. | UNVERIFIED | `Themes/Theme.xaml`, `Models/SetUpModule.cs` |
| D126 How to allow scanning of labels from current warehouse only.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D129 How to apply discount on selected item when making GRN in HDPOS smart. | UNVERIFIED | `Views/GrnWindow.xaml.cs`, `Views/SpotDiscountWindow.xaml` |
| D133 How to apply spot discount on basic sales price of an item or invoice. | UNVERIFIED | `Views/SpotDiscountWindow.xaml`, `ViewModels/PayNowViewModel.cs` |
| D135 How to apply the trial key after the Trial Period extension for HD Pro | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D137 How to assign a login to a cash register.pdf | UNVERIFIED | `Models/StoreSetup.cs`, `Views/CashRegisterManagerView.cs` |
| D138 How to assign a table number to  a sales invoice.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D140 How to assign Credit Limit to a Customer.pdf | UNVERIFIED | Old PDF 054 · DOC-057: Customer credit limit fields exist. Not opened. |
| D141 How to assign invoice level sales commission to an employee.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/SavedInvoice.cs` |
| D142 How to assign item level and invoice level sales employee commission f | UNVERIFIED | `Views/SettingsDialogs.cs`, `Models/AppSettings.cs` |
| D145 How to assign preferred supplier to Items.pdf | UNVERIFIED | `Views/ItemManagerView.xaml`, `Views/SupplierManagerView.cs` |
| D148 How to auto backup database in Stand Alone Application.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D149 How to auto calculate the sales price based on purchase price using sa | UNVERIFIED | Source match 0/2 captions; missing: Add New Item. Enter category; Set-Up Items |
| D150 How to auto save database back up of HDPOS smart client in disconnecte | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D151 How to backup database from command prompt.PDF | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Services/StoreData.SetUp.cs` |
| D158 How to change Business location in HDPOS.PDF | UNVERIFIED | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D159 How to change Cash Register in HDPOS smart from the main screen.pdf | UNVERIFIED | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D160 How to change currency and number format.pdf | UNVERIFIED | `Models/AppSettings.cs`, `Views/SettingsDialogs.cs` |
| D162 How To change Idle Logout Time For HDPOS Smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D163 How to change item price using Enter key while billing (1).pdf | DUPLICATE_OF | Exact duplicate of How to change item price using Enter key while billing.pdf (same sha). Not re-read. |
| D164 How to change item price using Enter key while billing.pdf | UNVERIFIED | Source match 0/0 captions |
| D165 How to change Language in case I want to enter item name in regional l | UNVERIFIED | `Views/GrnWindow.xaml.cs`, `Views/ItemManagerView.xaml.cs` |
| D169 How to change sales invoice date and number in HDPOS smart.pdf | UNVERIFIED | `Views/EditDocumentNumberDateWindow.cs`, `Views/HiddenModuleSpecs.cs` |
| D170 How to change sales price of an item permanently from billing screen.p | UNVERIFIED | `Views/ChangePriceWindow.xaml`, `MainWindow.xaml` |
| D173 How to change the business location from billing screen.pdf | UNVERIFIED | Source match 0/0 captions |
| D174 How to change the cash register from billing screen.pdf | UNVERIFIED | `ViewModels/BillingViewModel.cs`, `Views/ChangeRegisterWindow.xaml.cs` |
| D175 How to change the category of existing item one by one.pdf | UNVERIFIED | Source match 0/1 captions; missing: Set-Up Items. Select item |
| D177 How to change the default sales invoice format.pdf | UNVERIFIED | `Views/BusinessLocationManagerView.cs` |
| D179 How to change the item price while creating sales invoice.pdf | UNVERIFIED | Source match 0/2 captions; missing: Add item. Change Item Price; New Base Price or New Price |
| D182 How to change the number of expiry days of a package.pdf | UNVERIFIED | `Views/HiddenModuleSpecs.cs` |
| D183 How to change the password of HDAdmin or any other employee login id.p | UNVERIFIED | Source match 0/0 captions |
| D184 How to change the path to save auto backup in HDPOSsmart.pdf | UNVERIFIED | Source match 0/1 captions; missing: Up Settings |
| D185 How to change the printer while checking preview of any report.pdf | UNVERIFIED | Source match 0/0 captions |
| D186 How to change the Purchase tax of an item while making a GRN in HDPOS | UNVERIFIED | Source match 0/1 captions; missing: Purchase Tax Manager |
| D187 How to change the sales invoice prefix.pdf | UNVERIFIED | Source match 0/1 captions; missing: Up Settings |
| D189 How to check a Ledger Account Balance_.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Views/CashRegisterTransactionWindow.xaml` |
| D192 How to check age of an invoice_.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D193 How to check an item’s history of sales, sales return, purchase and pu | UNVERIFIED | `Views/ItemManagerView.xaml`, `Views/ItemManagerView.xaml.cs` |
| D194 How to check an item’s sales and purchase history with returns_.pdf | UNVERIFIED | Source match 0/0 captions |
| D199 How to check invoice total before discount or total discount on MRP.pd | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml`, `Views/SalesInvoiceManagerWindow.xaml.cs` |
| D200 How to check items whose stock is in negative.pdf | UNVERIFIED | Source match 0/1 captions; missing: Up Manage Stock |
| D204 How to check Profit and Loss account’s drill down in HDPOS smart_.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Views/StockLedgerWindow.xaml` |
| D206 How to check SQL Server 2008 is running or not in your computer.PDF | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D207 How to check stock ledger of an item.pdf | UNVERIFIED | `Views/StockLedgerWindow.xaml`, `Services/StoreData.SetUp.cs` |
| D208 How to check the age of a GRN_.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `Models/Purchase.cs` |
| D210 How to check the computer id.pdf | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D211 How to check trial balance drill down in HDPOS smart_.pdf | UNVERIFIED | `Themes/Theme.xaml`, `MainWindow.xaml` |
| D213 How to choose the correct field type for user fields.PDF | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/SettingsLayouts.cs` |
| D214 How to clear a cheque that has attracted penalty_ (Adjust Cheque Amoun | DUPLICATE_OF | Exact duplicate of How to clear a cheque that has attracted penalty_ (Adjust Cheque Amount).pdf (same sha). Not re-read. |
| D219 How to clone an offer_.pdf | UNVERIFIED | Source match 0/2 captions; missing: Is Repeated checkbox; Offer Manager |
| D221 How to Collect Partial Penalty From Customers_.pdf | UNVERIFIED | Source match 0/2 captions; missing: Add Receive Payment; Up Receive Payment |
| D222 How to Collect Penalty From Customers_.pdf | UNVERIFIED | `Views/ReceivePaymentWindow.xaml`, `Views/HiddenModuleSpecs.cs` |
| D223 How to configure HDPOS smart to Login only with password.PDF | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D224 How to configure idle time-out setting for IIS.pdf | OUT_OF_APP_SCOPE | `Views/SettingsLayouts.cs` |
| D225 How to configure Paytm All-In-One Payment link in HDPOS smart.PDF | HARDWARE_DEPENDENT | `Models/Customer.cs`, `Views/MakePaymentsView.cs` |
| D226 How to configure Paytm Dynamic QR Code in HDPOS smart.PDF | HARDWARE_DEPENDENT | Needs physical device; screen captions recorded in findings. |
| D227 How to configure Set-Up window as startup window in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs` |
| D228 How to convert a simple item to a manual batch item.pdf | UNVERIFIED | `Views/ItemFormWindow.xaml` |
| D229 How to convert a simple item to an Auto batch item.pdf | UNVERIFIED | `Views/ItemFormWindow.xaml` |
| D230 How to convert an advance booking document into sales invoice_.pdf | UNVERIFIED | `Views/PayNowWindow.xaml`, `Views/ReturnableAmountWindow.xaml` |
| D232 How to convert food coupon amount of a cash register to cash amount_.p | UNVERIFIED | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D234 How to convert Loyalty Points of a customer into Store Credit in HDPOS | UNVERIFIED | Source match 0/0 captions |
| D236 How to create a Auto Batch item.pdf | UNVERIFIED | `Views/ItemFormWindow.xaml` |
| D238 How to create a customer group and add customers in group (1).pdf | DUPLICATE_OF | Exact duplicate of How to create a customer group and add customers in group.pdf (same sha). Not re-read. |
| D241 How to create a Customer Receipt for tailoring shop using HDPOS Smart_ | DUPLICATE_OF | Exact duplicate of How to create a Customer Receipt for tailoring shop using HDPOS Smart_.pdf (same sha). Not re-read. |
| D242 How to create a Customer Receipt for tailoring shop using HDPOS Smart_ | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/SettingsLayouts.cs` |
| D243 How to create a customer user field (1).pdf | DUPLICATE_OF | Exact duplicate of How to create a customer user field.pdf (same sha). Not re-read. |
| D244 How to create a customer user field.pdf | UNVERIFIED | Source match 0/0 captions |
| D245 How to create a final invoice from an estimate in HDPOSsmart.pdf | UNVERIFIED | `Views/PayNowWindow.xaml`, `Views/ReturnableAmountWindow.xaml` |
| D247 How to create a GRN agarinst Purchase Order in HDPOS smart.pdf | UNVERIFIED | Source match 0/0 captions |
| D248 How to create a kit of items in HDPOS smart_.pdf | UNVERIFIED | Source match 0/0 captions |
| D250 How to create a manual batch item.pdf | UNVERIFIED | `Views/ItemFormWindow.xaml` |
| D251 How to create a new Cash Register_.pdf | UNVERIFIED | `Views/CashRegisterManagerView.cs`, `Views/DetailFormWindow.cs` |
| D252 How to create a new warehouse in HDPOS smart_.pdf | UNVERIFIED | `Models/Inventory.cs`, `Views/WarehouseManagerView.cs` |
| D253 How to create a new warehouse in software.pdf | UNVERIFIED | Source match 0/0 captions |
| D254 How to create a pending invoice for a customer_.pdf | UNVERIFIED | `ViewModels/PaymentDetailViewModel.cs`, `ViewModels/ReceivePaymentViewModel.cs` |
| D256 How to create a Purchase Order_.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D257 How to create a sales invoice with zero grand total_.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D258 How to create a simple GRN (Purchase Entry) in HDPOS smart (1).pdf | UNVERIFIED | `MainWindow.xaml`, `ViewModels/BillingViewModel.cs` |
| D259 How to create a simple GRN (Purchase Entry) in HDPOS smart.pdf | UNVERIFIED | Source match 0/0 captions |
| D261 How to create a weighing scale item in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D262 How to create a wish list.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs` |
| D263 How to create additional Business Location in HDPOS.pdf | UNVERIFIED | Source match 0/0 captions |
| D266 How to create an additional business location in HDPOS_.pdf | UNVERIFIED | Source match 0/0 captions |
| D267 How to create an employee.pdf | UNVERIFIED | Source match 0/0 captions |
| D268 How to create an estimate invoice in HDPOSsmart (1).pdf | DUPLICATE_OF | Exact duplicate of How to create an estimate invoice in HDPOSsmart.pdf (same sha). Not re-read. |
| D269 How to create an estimate invoice in HDPOSsmart.pdf | UNVERIFIED | `Views/PictorialBillingWindow.xaml.cs`, `Views/SettingsDialogs.cs` |
| D270 How to create an Exchange Document with Zero Grand Total_.pdf | UNVERIFIED | Source match 0/1 captions; missing: Add Exchange Purchase Detail |
| D272 How to create an undelivered invoice.pdf | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml`, `Views/InvoiceDetailsWindow.xaml` |
| D274 How to create and delete a journal voucher (JV)_.pdf | UNVERIFIED | Source match 0/2 captions; missing: Cancel. Pick Message; Delete FA |
| D276 How to create Bank account in HDPOS smart_.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Models/SetUpRecords.cs` |
| D282 How to create employee login id’s.pdf | UNVERIFIED | `Models/Inventory.cs`, `Themes/Theme.xaml` |
| D285 How to create functionality group and assign it to users.pdf | UNVERIFIED | Source match 0/2 captions; missing: Do Not Allow Access; Remove This Access Rule |
| D287 How to create GRN for different GST in HDPOS smart_.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/ModifyReportWindow.cs` |
| D288 How to create GRN for which you are liable for reverse charge in HDPOS | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `Models/Purchase.cs` |
| D291 How to create invoice for time token with fixed unit price HDPOS smart | UNVERIFIED | `Views/PayNowWindow.xaml`, `Views/ReturnableAmountWindow.xaml` |
| D292 How to create invoice from excel.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs` |
| D293 How to create invoice with Paytm as payment mode.pdf | HARDWARE_DEPENDENT | `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs` |
| D296 How to create login group and assign functionality to it.pdf | UNVERIFIED | Old PDF 091 · DOC-070: Access Rights view exists. Drag-drop not opened. |
| D297 How to create logins for HDPOS smart CS.pdf | UNVERIFIED | `Views/DetailFormWindow.cs`, `Views/CashRegisterManagerView.cs` |
| D298 How to Create My own Financial Account_.pdf | UNVERIFIED | Old PDF 017 · DOC-065: Financial Accounts manager exists. Not opened. |
| D299 How to create new Business Location.pdf | UNVERIFIED | Source match 0/0 captions |
| D300 How to create new financial account in software.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/SetUpPages2.cs` |
| D303 How to create Sales Invoice by using Finance agencies in HDPOS smart.P | OUT_OF_APP_SCOPE | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D305 How to create sales invoice in back date.pdf | UNVERIFIED | `Views/EditDocumentNumberDateWindow.cs` |
| D306 How to create sales invoice with pending amount.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs` |
| D309 How to create time token for incremental time_.pdf | UNVERIFIED | Source match 0/2 captions; missing: Additional Time; Click OK. Create |
| D310 How to create unique item names using item template (For Garment Store | UNVERIFIED | `Views/SettingsLayouts.cs`, `Views/ItemFormWindow.xaml` |
| D312 How to customize Sales Invoice report to show your business location l | UNVERIFIED | `Models/Reports.cs`, `Views/ReportManagerView.cs` |
| D313 How to define a Happy Hours Offer_.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/SetUpForms.cs` |
| D315 How to define Alternate Barcode for an item in HDPOS Smart_.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D317 How to define an offer for a customer group_.pdf | UNVERIFIED | Source match 0/1 captions; missing: Memory Card |
| D323 How to define employee expertise in HDSalon_.pdf | UNVERIFIED | Source match 0/0 captions |
| D326 How to define GST Cess Tax for Items with flat tax value in HDPOS smar | UNVERIFIED | Source match 0/2 captions; missing: Flat Value Tax; Simple Tax or Cess |
| D327 How to define GST for Sales and Purchases with basic price range in HD | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D328 How to define GST for supply of goods and services within a State (Int | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `ViewModels/BillingViewModel.cs` |
| D329 How to define GST Tax Structure for Cess with flat tax value in HDPOS | UNVERIFIED | Source match 0/0 captions |
| D334 How to define loyalty program for customer collection in HDRestaurant. | UNVERIFIED | `Views/HiddenModuleForms.cs`, `Views/HiddenModuleSpecs.cs` |
| D335 How to define loyalty program for customer group in HDRestaurant.PDF | UNVERIFIED | Source match 0/0 captions |
| D336 How to define multiple invoice prefix for sales invoice in HDPOSsmart. | UNVERIFIED | Source match 0/0 captions |
| D339 How to define offer- Discount on Category Quantity per Quantity in HDR | UNVERIFIED | Source match 0/0 captions |
| D340 How to define offers for selected customer collection.pdf | UNVERIFIED | Source match 0/0 captions |
| D341 How to define Paytm as Payment Mode in HDPOS.pdf | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D342 How to define penalty.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D344 How to define tax structure on MRP.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `ViewModels/PayNowViewModel.cs` |
| D345 How to define tax structure using Basic Price after discount.pdf | UNVERIFIED | `Views/PayNowWindow.xaml`, `Views/ReturnableAmountWindow.xaml` |
| D346 How to define tax structure using Basic Price before discount.pdf | UNVERIFIED | Old PDF 107 · DOC-058: Not opened. |
| D348 How to delete a held GRN in HDPOS smart.pdf | UNVERIFIED | Old PDF 109 · DOC-049: Held GRN delete not opened. |
| D350 How to delete multiple sales invoices.pdf | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml`, `Views/SalesInvoiceManagerWindow.xaml.cs` |
| D351 How to delete Sales Invoice.pdf | UNVERIFIED | `Views/SalesInvoiceManagerWindow.xaml`, `Views/SalesInvoiceManagerWindow.xaml.cs` |
| D358 How to do container stock transfer from one warehouse to another wareh | HARDWARE_DEPENDENT | `Views/WarehouseManagerView.cs`, `Views/TransferStockView.cs` |
| D360 How to do data entry in HDPOS smart in marathi language.pdf | UNVERIFIED | `MainWindow.xaml`, `Models/Product.cs` |
| D361 How to do data entry in HDPOS smart in Tamil language.pdf | UNVERIFIED | `MainWindow.xaml`, `Models/Product.cs` |
| D366 How to do file settings to save sales invoice and sales return documen | UNVERIFIED | `Views/BusinessLocationManagerView.cs`, `Views/SalesInvoiceManagerWindow.xaml.cs` |
| D367 How to do Financial Account Settings.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Models/AppSettings.cs` |
| D369 How to do Offline Setting in HDPOS smart-CS(Client Server) (1).pdf | DUPLICATE_OF | Exact duplicate of How to do Offline Setting in HDPOS smart-CS(Client Server).pdf (same sha). Not re-read. |
| D370 How to do Offline Setting in HDPOS smart-CS(Client Server).pdf | OUT_OF_APP_SCOPE | `Models/ToolStripCatalogue.cs`, `Views/SettingsDialogs.cs` |
| D371 How to do partial sales return and issue store credit for balance amou | UNVERIFIED | `Themes/Theme.xaml`, `Models/SalesReturnRecord.cs` |
| D372 How to do password authentication for a request sent by your employee. | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/AccessRightsView.cs` |
| D375 How to do Sales Return with Item Name.pdf | UNVERIFIED | `Themes/Theme.xaml`, `ViewModels/SalesReturnViewModel.cs` |
| D376 How to do Sales Return without Invoice number.pdf | UNVERIFIED | `Models/SalesReturnRecord.cs`, `ViewModels/SalesReturnViewModel.cs` |
| D377 How to do settings for additional printer in HDPOS smart.pdf | HARDWARE_DEPENDENT | `Views/BusinessLocationManagerView.cs`, `ViewModels/BillingViewModel.cs` |
| D379 How to do settings for pole display or customer display in HDPOS smart | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D381 How to do settings of code format when disconnected mode is used.pdf | UNVERIFIED | `Views/CashRegisterManagerView.cs`, `Views/SettingsDialogs.cs` |
| D383 How to do settings to show item images on main screen (1).pdf | DUPLICATE_OF | Exact duplicate of How to do settings to show item images on main screen.pdf (same sha). Not re-read. |
| D384 How to do settings to show item images on main screen.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Models/AppSettings.cs` |
| D386 How to do stock correction of an item.pdf | UNVERIFIED | Source match 0/2 captions; missing: Enter Actual Stock; Up Manage Stock |
| D389 How to do synchronization setting of code format for disconnected mode | UNVERIFIED | `Models/SetUpModule.cs`, `Views/CashRegisterManagerView.cs` |
| D390 How to do system email setting in HDPOS smart.PDF | UNVERIFIED | `Models/Inventory.cs`, `Views/LoginWindow.cs` |
| D391 How to do Weighing Scale Barcode Sticker settings in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D394 How to edit a GRN.pdf | UNVERIFIED | `Views/GrnWindow.xaml.cs`, `Views/ItemManagerView.xaml.cs` |
| D395 How to edit a purchase return.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Models/ToolStripCatalogue.cs` |
| D396 How to edit a receive item entry (not Paid in Cash) in HDPOS smart.pdf | UNVERIFIED | Source match 0/0 captions |
| D398 How to edit an appointment.pdf | UNVERIFIED | `Views/CustomerManagerView.cs`, `Views/SetUpListSpecs.cs` |
| D399 How to edit GRN in HDPOS smart.pdf | UNVERIFIED | Old PDF 123 · DOC-049: GRN edit tiles not opened. |
| D400 How to edit label numbers while making a sales invoice.PDF | UNVERIFIED | `Views/HiddenModuleSpecs.cs` |
| D404 How to edit the offer given for a coupon.pdf | UNVERIFIED | Source match 0/0 captions |
| D409 How to Enter Details of free Items Received from Suppliers.pdf | UNVERIFIED | Source match 0/1 captions; missing: Enter Details |
| D412 How to enter license key for HDPOS smart.CS.PDF | OUT_OF_APP_SCOPE | Old PDF 128: Vendor license. |
| D413 How to enter Subscription License key in HDPOS smart CS(Client Server) | OUT_OF_APP_SCOPE | `Views/SettingsForms.cs`, `Views/SettingsDialogs.cs` |
| D414 How to enter Subscription License key in HDPOS smart(SA).pdf | OUT_OF_APP_SCOPE | Old PDF 127: Vendor license. |
| D416 How to exchange an item for another item which is of same or higher pr | UNVERIFIED | `ViewModels/SalesReturnViewModel.cs`, `Themes/Theme.xaml` |
| D418 How to exchange old gold for new gold.pdf | HARDWARE_DEPENDENT | `ViewModels/SalesReturnViewModel.cs`, `Views/ItemFormWindow.xaml.cs` |
| D420 How to export a report from HDPOS smart.pdf | UNVERIFIED | `Services/ReportCatalog.cs` |
| D423 How to export customers from HDPOS to an excel file.pdf | UNVERIFIED | `Views/CustomerManagerView.cs`, `Views/ReportManagerView.cs` |
| D427 How to export item list to an excel file.pdf | UNVERIFIED | `Views/ItemManagerView.xaml.cs`, `MainWindow.xaml` |
| D428 How to export Item User Fields.pdf | UNVERIFIED | `Views/SetUpListSpecs.cs`, `Views/SettingsLayouts.cs` |
| D433 How to generate E-Way bill excel file from HDPOS smart.pdf | OUT_OF_APP_SCOPE | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D437 How to get started with HDPOS smart.pdf | OUT_OF_APP_SCOPE | `ViewModels/BillingViewModel.cs`, `Models/SetUpModule.cs` |
| D438 How to give access of company to newly created login id.pdf | UNVERIFIED | Source match 0/0 captions |
| D439 How to give access rights to employees in HDPOS smart.pdf | UNVERIFIED | `Views/AccessRightsView.cs` |
| D440 How to give discount in GRN for each item.pdf | UNVERIFIED | Source match 0/0 captions |
| D441 How to give discount while creating sales invoice.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D444 How to go to online mode while working in disconnected mode.pdf | UNVERIFIED | Source match 0/0 captions |
| D445 How to group icons in Set-Up window of HDPOS smart.pdf | UNVERIFIED | `Views/SetupReorderWindow.xaml.cs`, `Views/SetUpPages2.cs` |
| D447 How to hide the buttons in Set-Up screen in HDPOS smart.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs` |
| D449 How to import a report to HDPOS smart.pdf | UNVERIFIED | `Views/ReportManagerView.cs`, `Views/SettingsLayouts.cs` |
| D450 How to import events.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/InvoiceLine.cs` |
| D452 How to import new (customized) reports to software.pdf | UNVERIFIED | Source match 0/1 captions; missing: Click Import |
| D456 How to install HDPOS smart CS(Client Server).pdf | OUT_OF_APP_SCOPE | `Views/SettingsLayouts.cs` |
| D457 How to install HDPOS smart SA(Stand alone).pdf | OUT_OF_APP_SCOPE | Old PDF 140: Installer. |
| D458 How to install HDReports Website.pdf | OUT_OF_APP_SCOPE | `Views/OnboardWindow.cs`, `Services/OnboardService.cs` |
| D459 How to install Hindi Indic Input Tool in Windows 7 and Windows XP.pdf | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D460 How to install Microsoft SQL Server and convert SQLite database into S | OUT_OF_APP_SCOPE | `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs` |
| D461 How to install SQL Server 2008.pdf | OUT_OF_APP_SCOPE | `Views/HiddenModuleSpecs.cs`, `Views/DetailFormWindow.cs` |
| D462 How to integrate a Phoenix weighing scale with HDPOS smart.pdf | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D463 How to integrate weighing scale with HDPOS smart.pdf | HARDWARE_DEPENDENT | Needs physical device; screen captions recorded in findings. |
| D464 How to issue cheque(s) and manage bank payments.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D466 How to issue store credit to customer in HDPOS smart.pdf | UNVERIFIED | `Views/CustomerManagerView.cs`, `Models/SetUpModule.cs` |
| D467 How to keep my GRN on hold in HDPOS smart.pdf | UNVERIFIED | `Views/GrnManagerView.xaml`, `Views/GrnWindow.xaml` |
| D469 How to keep stock correction on hold.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Themes/Theme.xaml` |
| D470 How to keep stock transfer on hold.pdf | UNVERIFIED | `Views/TransferStockView.cs`, `Models/Inventory.cs` |
| D479 How to make a sales invoice using card terminal.pdf | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D480 How to make a sales invoice using multiple credit card terminals (with | HARDWARE_DEPENDENT | `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs` |
| D489 How to make a Take Away invoice for a customer.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D491 How to make an invoice for weighing scale item by entering its price i | HARDWARE_DEPENDENT | `Views/ItemFormWindow.xaml`, `Views/BulkEditWindow.xaml` |
| D493 How to make an Invoice with Zero Booking Amount in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D494 How to make and convert an appointment into a sales invoice.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs` |
| D498 How to make Dine-In invoice  for a customer.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D502 How to make label number compulsory for sales invoice.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D503 How to make label number compulsory for sales return.pdf | UNVERIFIED | `Themes/Theme.xaml`, `Models/SetUpModule.cs` |
| D504 How to make partial payment to Supplier in HDPOS lite.pdf | OUT_OF_APP_SCOPE | `Views/MakePaymentsView.cs`, `Views/GrnWindow.xaml.cs` |
| D505 How to make payment to selected supplier from GRN Manager.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Themes/Theme.xaml` |
| D511 How to manage changes in gold price.pdf | HARDWARE_DEPENDENT | `ViewModels/SalesReturnViewModel.cs`, `Models/Customer.cs` |
| D517 How to manage TCS on Sale of Goods in HDPOS smart.PDF | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D524 How to pick a held stock correction entry.pdf | UNVERIFIED | `Views/TransferStockView.cs`, `Views/StockDocumentWindow.xaml.cs` |
| D532 How to Process a sale using express pay option.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D533 How to raise a ticket for any query in software.PDF | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D535 How to rearrange columns in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D538 How to receive cheque payment against a pending invoice.pdf | UNVERIFIED | `ViewModels/BillingViewModel.cs`, `Views/ReceivePaymentWindow.xaml` |
| D541 How to receive partial amount from customers while receiving pending p | UNVERIFIED | `Views/ReceivePaymentWindow.xaml`, `MainWindow.xaml` |
| D545 How to receive payment through multiple food coupon (1).pdf | DUPLICATE_OF | Exact duplicate of How to receive payment through multiple food coupon.pdf (same sha). Not re-read. |
| D550 How to receive stock for the item with item name template by uploading | UNVERIFIED | `Models/SetUpModule.cs`, `Views/SettingsDialogs.cs` |
| D551 How to receive stock for the items with item name template in HDPOS sm | UNVERIFIED | `Models/SetUpModule.cs`, `Views/SettingsDialogs.cs` |
| D554 How to receive stock sent from a head office into franchise store_ (1) | OUT_OF_APP_SCOPE | `Views/TransferStockView.cs`, `Models/Inventory.cs` |
| D555 how to recharge a gift card.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs` |
| D556 How to record Cheque deposited to bank.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Views/SetUpPages2.cs` |
| D560 How to Renew your Subscription for HD Products_.pdf | OUT_OF_APP_SCOPE | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D561 How to reorder the buttons in Set-Up screen.pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Themes/Theme.xaml` |
| D562 How to request HDPOS smart to send a report to your phone.pdf | HARDWARE_DEPENDENT | `Models/SetUpModule.cs`, `Views/SettingsLayouts.cs` |
| D564 How to reset document numbers (code format).pdf | UNVERIFIED | `Views/SettingsLayouts.cs`, `Views/SettingsDialogs.cs` |
| D565 How to reset printer settings in HDPOS.PDF | HARDWARE_DEPENDENT | `Views/BusinessLocationManagerView.cs`, `Models/SetUpModule.cs` |
| D566 How to reset SMS settings in HDPOS.PDF | HARDWARE_DEPENDENT | `Views/SettingsDialogs.cs`, `Views/HiddenModuleSpecs.cs` |
| D568 How to reset the stock to zero that is in stock correction warehouse_. | UNVERIFIED | `Views/ManageStockView.xaml`, `Views/SetUpWindow.xaml.cs` |
| D572 How to restore database backup in software.pdf | UNVERIFIED | Source match 0/1 captions; missing: iii. Select the backup file and click on |
| D573 How to restrict an employee to give limited spot discount.pdf | SETTING_DEAD (now D2-362) | `Views/EmployeeManagerView.cs`, `Views/SpotDiscountWindow.xaml` |
| D577 How to save a report in PDF.pdf | UNVERIFIED | Source match 0/1 captions; missing: button. 3. Click on |
| D579 How to save report in pdf format in HDPOSsmart.pdf | UNVERIFIED | `Models/Reports.cs`, `Views/ReportManagerView.cs` |
| D580 How to save Sales Return Amount as Customer’s Advance Amount_.pdf | UNVERIFIED | `Views/CompositeSalesReturnWindow.xaml`, `ViewModels/SalesReturnViewModel.cs` |
| D581 How to scan barcode in Item name field in Sales Invoice.pdf | PARTIAL (now D2-363) | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D584 How to scan partial label number from barcode field_ (1).pdf | UNVERIFIED | `Models/SetUpModule.cs`, `Views/HiddenModuleSpecs.cs` |
| D586 How to see pending and held GRNs.pdf | UNVERIFIED | `Views/GrnManagerView.xaml`, `Views/HiddenModuleSpecs.cs` |
| D588 How to see supplier ledger in HDPOS smart.pdf | UNVERIFIED | `Views/SetUpPages2.cs`, `Views/ViewLedgerWindow.xaml` |
| D589 How to select a cash register which is in use at other location.pdf | UNVERIFIED | `Views/CashRegisterManagerView.cs`, `Models/StoreSetup.cs` |
| D590 How to sell a Auto Batch item.pdf | UNVERIFIED | `Models/Product.cs`, `Views/BatchPickerWindow.xaml` |
| D591 How to sell a manual batch item.pdf | UNVERIFIED | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D607 How to set same credit limit for all customers in HDPOS smart.pdf | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D612 How to Setup to calculate employee sale commission per invoice and per | SETTING_DEAD (now D2-364) | `Views/InvoiceDetailsWindow.xaml`, `Views/SettingsDialogs.cs` |
| D613 How to specify order to scan Barcode.PDF | UNVERIFIED | `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs` |
| D615 How to start a new database for HDPOS smart.CS in Windows XP, 7 and 8 | UNVERIFIED | Source match 0/2 captions; missing: OUT_OF_APP_SCOPE for SmartPOS UI; initial catalog= |
| D616 How to start a new database for HDPOS smart.SA in Windows XP, 7 and 8 | UNVERIFIED | Source match 0/0 captions |
| D618 How to start a new database in HDPOSsmart SA if I am using SQL server | UNVERIFIED | Source match 0/0 captions |
| D622 How to switch Cash Register from POS main -Billing Screen.pdf | UNVERIFIED | `MainWindow.xaml.cs`, `Models/AppSettings.cs` |
| D624 How to sync the disconnected database to server.pdf | UNVERIFIED | Source match 0/1 captions; missing: Sync Data To Server |
| D626 How to take advance amount from customer.pdf | UNVERIFIED | `MainWindow.xaml`, `ViewModels/BillingViewModel.cs` |
| D627 How to take backup of my database in HDPOS Smart.pdf | UNVERIFIED | `Views/SetUpWindow.xaml.cs`, `Themes/Theme.xaml` |
| D629 How to take database backup.pdf | UNVERIFIED | Source match 0/0 captions |
| D633 How to transfer cash from one cash register to bank account.pdf | UNVERIFIED | `Views/CashTransferWindow.xaml`, `MainWindow.xaml` |
| D634 How to transfer cash from one register to another.pdf | UNVERIFIED | `Views/CashTransferWindow.xaml`, `Views/SetUpPages2.cs` |
| D638 How to transfer stock from one Warehouse to another Warehouse in HDPOS | UNVERIFIED | `Views/StockDocumentWindow.xaml`, `Views/StockDocumentWindow.xaml.cs` |
| D639 How to transfer stock from one warehouse to another.pdf | UNVERIFIED | `Models/ToolStripCatalogue.cs`, `Views/TransferStockView.cs` |
| D644 How to update my item tax in HDPOS smart.pdf | UNVERIFIED | `Views/TaxManagerWindow.xaml`, `Views/SetUpListSpecs.cs` |
| D646 How to Update supplier invoice number and date in GRN.pdf | UNVERIFIED | `Views/GrnWindow.xaml`, `Views/GrnWindow.xaml.cs` |
| D648 How to upgrade HDPOS smart.CS.pdf | OUT_OF_APP_SCOPE | Old PDF 187: Installer. Backup Database is in-app and separate. |
| D649 How to upgrade your HDPOS smart (Stand Alone) version.PDF | OUT_OF_APP_SCOPE | Old PDF 188: Installer. |
| D661 How to use Hold Note to assign table number for an invoice.pdf | UNVERIFIED | `ViewModels/BillingViewModel.cs`, `Models/AppSettings.cs` |
| D677 Mastering HDPOSsmart.PDF | OUT_OF_APP_SCOPE | `ViewModels/PaymentDetailViewModel.cs`, `Models/SalesReturnRecord.cs` |
| D679 Pre-requisite for Software Re-installation and Suggested system requir | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D681 Printing barcode stickers for inventory items.pdf | UNVERIFIED | `Views/StickerSheetWindow.cs`, `Views/BarcodePrintingView.cs` |
| D689 Unable to validate license key.pdf | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
| D693 What can be done if I get registration window on opening the software | OUT_OF_APP_SCOPE | `MainWindow.xaml`, `Themes/Theme.xaml` |
| D700 What is the difference between Auto Batch and Manual Batch.pdf | UNVERIFIED | `Views/ItemFormWindow.xaml`, `Views/ItemFormWindow.xaml.cs` |
| D701 What needs to be checked if the client if the client is not working an | OUT_OF_APP_SCOPE | Installer, licence, OS, SQL Server, vendor website or India-only service. |
