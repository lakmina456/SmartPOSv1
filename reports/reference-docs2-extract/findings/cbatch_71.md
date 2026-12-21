# cbatch_71 visual findings

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

Investigation only (2026-12-20, cloud session). Every page image below was opened. LOW_TEXT PDFs were read from the rendered pages with OCR as a cross-check. Live original and SmartPOS were not opened; nothing here is PARITY_OK.

## D602 How to set a customized report as a default print format for a document type
- pages looked: 6/6. TEXT_OK. sha 90e3d02b4a64f010. topics: REPORTS, SETTINGS (printer setting), SETUP_HUB
- Path: Business Location → Edit → Printer Setting … → **Manage Printer Setting**.
- Left toolbar: Add Printer Setting (+), Edit, Delete, Clone Printer Setting, Show All Business Location. Text: "Note: You cannot delete system printer setting." "Show All Business Location: You can see all the business locations on which selected setting has applied."
- **Add Printer Setting**: Printer Setting [name], Create, Cancel.
- Right grid Document Type list (page 2 of 17 rows): New Appointment Details, Notes, Package Utilization, Payment To Supplier Details, Purchase Order, Purchase Return, Received Item Entry, Received Payments By Customer, Sales Invoice, Sales Return, Sell Package, Sold Package Item Details, Stock Correction, Stock Transfer, Stock Transfer Request, Supplier Credit Note, Time Token; Previous Page / Next Page, Showing 17 Records; OK, Cancel. Right toolbar: Edit Report Format, others.
- **Edit Report Format**: Document Type (label), Report Format (…), Update, Cancel. **Select Report Def**: search, columns Search Code, Hot Key, Name, Last Run Date, Run Count, Last Update Date; OK, Cancel. Result "Sales Invoice_Laser (Customized)".
- **Deep pass (zoomed crops, 2026-12-20):**
  - 4 of 10 views read (the rest repeat the same window). Changed: yes (additions, one logic point).
  - Add (Manage Printer Setting, exact toolbars): left — Add Printer Setting (+), Edit, Delete (−), Clone Printer Setting (two pages), Show All Business Location (house); right — Edit Report Format (page with pen), Assign (pages with tick), Copy (two pages), Remove format (page with red ✕), Reset Selected to Factory (circular arrow with bar), Reset All to Factory (circular arrow). Each pane: search + Search + "!" + "->". Paging links "Previous Page" / "Next Page", "Showing 17 Records" under the right grid; "Total Records : 3" under the left grid; OK / Cancel.
  - Add (logic): a newly created (non-system) printer setting starts with an EMPTY Report Format for every document type; the user fills only the types they want; the row then shows the chosen report (e.g. "Sales Invoice_Laser (Customized)").
  - Add (Edit Report Format, exact): small dialog — "Document Type : Sales Invoice" (text), "Report Format :" box (light purple) with …, Update / Cancel.
  - Add (Select Report Def, exact): search box at the top right; columns Search Code, Hot Key, Name (sorted ▲), Last Run Date (sorted ▼ marker), Run Count, Last Update Date; Total Records; OK / Cancel; report names can carry a suffix in brackets, e.g. "(Customized)", "(KOT)".

## D603 How to set a customized sales invoice report as a default report
- pages looked: 9/9. LOW_TEXT (read from page images). sha eb4e5aab69113d37. topics: REPORTS, SETTINGS, SALES_INVOICE
- Edit Business Location (V2) has an "Invoice Printer Settings" button left of Printer Setting; opens Manage Printer Setting filtered "DocumentType|Sales Inv" with Show Images checkbox and Edit Report Format pre-opened for Sales Invoice.
- **Report Navigator** picker: Report Def Groups tree, Show Inactive Reports Also, Show All Reports Under report group, Show Only Text Reports, Show Only Laser Printer Reports, Show Images; grid Search Code, Hot Key, Name (GST Tax Invoice(28)…(6A)…(7)); Next Page, Showing "12" Records; OK, Cancel. Note: "With Show Images checkbox ON you can also see the preview of the report format by mouse hover on the image."
- p9 Information: "You cannot modify report format in System Printer Setting. Do you want to create new setting for current business location ?" Yes / No. Note text: Yes creates a new printer setting for the location "as we do not allow to edit default printer settings."
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 10 views read (others repeat D597/D602 screens). Changed: yes (additions).
  - Add (Report Navigator picker, exact): same tree and filters as Manage Reports (Show Inactive Reports Also, Show All Reports Under report group, Show Only Text Reports, Show Only Laser Printer Reports, Show Images) without the left Set-Up tiles and with a greyed toolbar; search "GST" filters the list; names keep double spaces ("GST  Tax Invoice(28)") and mixed case ("GST  Tax invoice(7)"); Next Page, Showing "12" Records; OK / Cancel.
  - Add (filtered Manage Printer Setting): opening from "Invoice Printer Settings" fills the right search box with the filter text "DocumentType|Sales Inv…" (column|value search syntax) and adds a "Show Images" checkbox above the right grid; only the Sales Invoice row shows.
  - Add (system-setting guard, exact): Information "You cannot modify report format in System Printer Setting. / Do you want to create new setting for current business location ?" Yes / No; on Yes a new "<location>_Printer Setting" row (Is System = No) is created and selected.

## D604 How to set Indian Rupee symbol as currency Symbol in HDPOS smart
- pages looked: 4/4. TEXT_OK. sha 977c004e916fd312. topics: SETTINGS (currency), MAIN_BILLING
- **Currency Setting**: Number Format (Number of Decimal Places 2; radios ##,##,##,##0.00 / ###,###,##0.00; Sample 12,34,56,789.00); Unit Price Format (Number of Decimal Places in Unit Price; Sample); Currency (Currency Symbol with Normal Font, Symbol Postion Left/Right, Sample; Currency Symbol with Specialized Font, Currency Symbol Font Setting "Verdana, 8.25, style=Regular", Change Font, Symbol Postion Left/Right, Sample "₹ 12,34,56,789.00"); Apply, Cancel. Font dialog picks "Rupee Foradian".
- **Restart?**: "Changes to currency settings will not be applied to main invoice screen untill you restart the application. Do you want to restart the application now?" Yes / No. Main screen Total and Discount Included then show ₹.
- For SmartPOS (Sri Lanka) the same pattern applies to Rs./LKR; out of scope for the Rupee font itself.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 6 views read. Changed: yes (additions; useful for SmartPOS currency display).
  - Add (Currency Setting, exact): groups "Number Format", "Unit Price Format", "Currency" with blue captions; Unit Price "Number of Decimal Places in Unit Price" box is blank by default (falls back to the number format); both "Symbol Postion" (typo in original) radio pairs default to Right; the symbol boxes are blank by default; "Currency Symbol Font Setting : Verdana, 8.25, style=Regular" shown as text with a separate "Change Font" button that opens the standard Windows Font dialog.
  - Add (Restart? box, exact): title "Restart?", text "Changes to currency settings will not be applied to main invoice screen untill you restart the application." / "Do you want to restart the application now?" Yes / No.
  - Add (main screen after the change): the currency symbol is drawn in small type at the LEFT edge inside the Total and Discount Included boxes while the amount stays right-aligned (symbol and amount are separate pieces); Quantity Total box has no symbol.

## D605 How to set Loyalty Redemption Settings in HDPOS smart
- pages looked: 3/3. TEXT_OK. sha 0c5dbc2df2e3ea3f. topics: LOYALTY
- **Loyalty Setting** manager: Show All Loyalty Settings, Show Inactive Settings Only; columns Loyalty Setting Name, Is Active, Is Default, Start Date, End Date, Referal Points, Preference Weightage; toolbar "Set Loyalty Redemption Setting".
- **Loyalty Redemption Setting**: Redemption Rule "[100] Loyalty Points = 1 Store Credit"; Minimum Loyalty Points to Redeem [1000]; Loyalty Points Have Expiration Date [x]; Loyalty Points Expire After [60] Days (enabled only when expiry checked); Create, Cancel.
- Rules: default 100 points = 1 store credit, minimum 1000; expiry counted from earn date.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 3 views. Changed: yes (additions).
  - Add (Loyalty Setting manager, exact): toolbar Add, Edit, View, Delete, then Set Loyalty Redemption Setting (gold rosette), Set Default (star, greyed), Activate (tick, greyed), Deactivate (⊘); filters "Show All Loyalty Settings", "Show Inactive Settings Only"; columns Loyalty Setting Name, Is Active, Is Default, Start Date, End Date, Referal Points (typo), Preference Weightage; the shipped "Default" row runs 01/01/2000 12:00 AM → 01/01/3000 11:59 PM, Referal Points 0, Preference Weightage 0. Window chrome is purple-tinted in this build.
  - Add (Loyalty Redemption Setting, exact): group "Redemption Rule"; first row "[100] Loyalty Points = 1 Store Credit"; "Minimum Loyalty Points to Redeem : [1000]"; "Loyalty Points Have Expiration Date :" checkbox; "Loyalty Points Expire After : [60] Days"; "?" help; Create / Cancel.

## D606 How to Set reorder level for an item
- pages looked: 5/5 (p5 blank). LOW_TEXT (read from page images). sha d183322d8f54976e. topics: STOCK, ITEM, ONLINE_MARKETPLACE (eShop)
- Set-Up 2nd page (V2): Warehouses, Item Locations, Cheques, Transfer Cash, Financial Acco..., Financial Trans..., Sortings, Categories, Reorder Man..., Stock Transacti..., Stock Ledger, Purchase Orders, Purchase Retur..., Credit Card Slips, Measuring Units, Customer Grou...
- **Reorder Management**: Warehouses panel (Business Location Name, Warehouse Name, Is ...); Items panel with "Show items with Reorder Quantity", "Show items without Reorder Quantity"; columns Name, Barcode, Minimum Quantity, Maximum Quantity, Re Order Quantity; toolbar Assign Reorder Quantity (+), remove, two more; Next Page, Showing "18" Records.
- **Assign ReOrder Quantity**: Item Name, Barcode, "Reorder when stock is less than" [200] Gram, "Maintain Maximum Stock" checkbox, "Maximum stock to keep" (disabled unless checked), "Item reorder stock" [5000], "Minimum stock required for eShop" [200]; buttons < Previous, Next >, Update & Continue (F7), OK (F8), Cancel.
- Rules: min stock blank = 0; item appears under "Show only items to be reordered" when stock ≤ min-1 (text: "set the minimum quantity to 5, the moment stock reduces to or less than 4"); Maintain Maximum Stock disables Item reorder stock and reorders up to maximum; eShop hides item below its minimum.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 4 views read. Changed: yes (additions).
  - Add (V2 Set-Up page 2, exact order): Warehouses, Item Locations, Cheques, Transfer Cash, Financial Acco…, Financial Trans…, Sortings, Categories, Reorder Manag…, Stock Transacti…, Stock Ledger, Purchase Orders, Purchase Retur…, Credit Card Slips, Measuring Units, Customer Grou…
  - Add (Reorder Management, exact): toolbar Assign Reorder Quantity (+), Remove (−), Export to Excel, Import from Excel; panes titled "Warehouses" and "Items" in bold; warehouse grid columns Business Location Name, Warehouse Name (sorted), Is (Default) Wa(rehouse); a business location name shows only on its first warehouse row (grouped); items filters "Show items with Reorder Quantity" / "Show items without Reorder Quantity"; item columns Name (sorted ▲), Barcode, Minimum Quantity, Maximum Quantity, Re Order Quantity; after assigning, a row shows 200 / 0 / 5000 (Maximum shown as 0 when not kept). Reorder settings are per warehouse (the warehouse row must be selected first: steps a, b, c).
  - Add (Assign ReOrder Quantity, exact): Item Name / Barcode text; "Reorder when stock is less than :" + unit label (Gram, from the item's unit); "Maintain Maximum Stock" checkbox; "Maximum stock to keep :" disabled grey until ticked; "Item reorder stock :"; "Minimum stock required for eShop :"; buttons "< Previous", "Next >", "Update & Continue (F7)", "OK (F8)", "Cancel" (all green); "?" help.

## D607 How to set same credit limit for all customers in HDPOS smart
- pages looked: 2/2. TEXT_OK. sha 515d7a6d8deace5d. topics: CUSTOMER, SETTINGS
- General Setting → All Documents → "Default Credit Limit for Customers" [10000] → Apply. Text: "The same credit limit will be applied as default credit limit to all the new customers created." (new customers only).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 views (main screen and System Setting repeat earlier guides). Changed: no new facts beyond the first pass; the All Documents tab is the same layout as D582 with "Default Credit Limit for Customers" set to 10000.

## D608 How to set SMS Gateway
- pages looked: 4/4. TEXT_OK. sha d5035a30b574775b. topics: SETTINGS (SMS), HARDWARE/ONLINE (gateway)
- Send Sms Setting gateway block adds: Use http POST call; POST data template; POST Content Type; Gateway User Id; Gateway Password (both used only with POST). Example template "From=SAMPLE&To=[TONUMBER]&Body=[MSGTEXT]". Unicode format e.g. "uni", English format e.g. "txt". Logical break rule: break long SMS on word boundary.
- Success: "You have successfully set the SMS Settings." OK.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 5 views read in detail. Changed: yes (additions). The screenshots show a real-looking gateway URL with an account key and a gateway password; NOT copied.
  - Add (Send Sms Setting V2, exact): with "SMS device is attached to this computer" unticked, Serial port shows "No SMS device" and every port/queue field is greyed (Bits per second 110, Data bits 5, Parity Even, Stop bits 1, Handshake None as greyed defaults). Gateway block order (exact): "Use SMS gateway for out going Transactional SMS" checkbox; three blue help lines; "SMS Gateway URL :" multi-line box; "Use http POST call" checkbox; "POST data template :" multi-line box; "POST Content Type :"; "Prefix number with country code :" 91; "Mobile Number Length : 10 digits"; "Unicode format :"; "English format :"; "Send data as byte stream for unicode :"; "Logically break long english SMS :"; "Logically break long non-English SMS :"; "Gateway User Id :"; "Gateway Password :" (shown in plain text in the original — SmartPOS should mask it). All gateway fields are greyed until the "Use SMS gateway…" box is ticked. Tabs Transactional Sms / Promotional Sms repeat the same block. Apply / Cancel.

Next: D609
