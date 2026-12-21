# cbatch_77 — D648 to D653

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

## D648 How to upgrade the Central Server (CS)
Pages looked: 1–7 (all page images viewed). Text quality TEXT_OK. sha bcd3b3045a209e1d.
Topics: install/upgrade of the central server, database backup before upgrade.
- p1–2: backup the database first; message "Database is backed up successfully." (Success, OK).
- p2–3: vendor download page for the server setup (out of app scope).
- p3–6: installer wizard: "Welcome to the ... Smart Server Setup Wizard", "Select Installation Address" (Site, Virtual directory), "Confirm Installation", "Installation Complete".
- p7: command prompt run as administrator for a server registration step.
Logic: backup-before-upgrade rule (same Warning pattern as bulk imports).
Classification: INSTALL_LICENSE / OUT_OF_APP_SCOPE (server installer is not part of the POS app); the backup-before-upgrade prompt is in scope as Backup Database.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 10 views read; this is the vendor's server installer and download site (OUT_OF_APP_SCOPE). Changed: no new app facts. The last step is a command prompt that runs the server setup package as administrator (the msi is launched from an elevated cmd). Nothing to copy into SmartPOS.

## D649 How to upgrade the standalone (SA) version
Pages looked: 1–4 (all viewed). TEXT_OK. sha 158fe1b9f3a5e71e.
- Installer wizard: Welcome, "Select Installation Folder" (default folder under Program Files (x86), radio Everyone / Just me), Confirm Installation, UAC prompt, Installing, "Installation Complete" with a checkbox to launch the app after closing.
Classification: OUT_OF_APP_SCOPE (installer). Note for SmartPOS: installer should offer "launch after install"; not an app screen.
- **Deep pass (zoomed crops, 2026-12-20):**
  - views skimmed; installer wizard only (OUT_OF_APP_SCOPE). Changed: no.

## D650 How to upload additional item images through Excel
Pages looked: 1–5 (all viewed). TEXT_OK. sha b542b5f94715d312.
- p1: Manage Items toolbar overflow (chevron) → "Create Template to Upload Additional Images" → Information: 'Your start up Import data file is created as "...\ItemListForAdditionalImageUpload.XLSX".' (OK).
- p2: template columns BARCODE, IMAGENAME1, IMAGEPATH1, then 'ADD ADDITIONAL COLUMN FOR MORE IMAGES' (IMAGENAME2/IMAGEPATH2 …) or repeat the barcode on a new row.
- p3: toolbar overflow → "Upload Additional Images" → backup Warning ("This functionality makes bulk changes to your data. We suggest that you should take back up your database before making bulk changes to your data. Do you want to take back up your database now?" Yes / No / Cancel).
- p4: screen **Additional Item Image Import**: header "You can add many Additional Item Images in the system by uploading a Microsoft EXCEL file.", Select File + browse, Start Import, checkbox "Replace Existing Images", two log panes.
- p5: log line "Item additional images for barcode S00001 uploaded successfully."; completion message "Import of "..." is completed successfully."
Logic: with Replace Existing Images ticked and the same barcode on several rows, only the last row's images remain.
Domain: ITEMS / IMPORT.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 8 views read (others repeat logs). Changed: yes (additions; reference for D2-006 additional images).
  - Add (Manage Items toolbar overflow, exact): the ▼ at the end of the toolbar opens a two-row flyout of extra icons; "Create Template to Upload Additional Images" (calendar-with-tick icon) and "Upload Additional Images" (orange table) are in its second row. With "Show Images" ticked the grid shows a large Image column (tall rows, about 100 px thumbnails).
  - Add (template, exact): Information 'Your start up Import data file is created as "<Documents>\HDPOS\ItemListForAdditionalImageUpload.XLSX".' OK; row 1 = BARCODE, IMAGENAME1, IMAGEPATH1, and cell D1 holds the literal hint 'ADD ADDITIONAL COLUMN FOR MORE IMAGES'. Filled example: IMAGENAME1..3 / IMAGEPATH1..3 pairs with full local file paths.
  - Add (Additional Item Image Import, exact): one line of text, "Select File :" box + … + "Start Import"; single checkbox "Replace Existing Images"; two log panes; no template links (unlike Import Data for Items).

## D651 How to add GRN items through an Excel file
Pages looked: 1–6 (all viewed; p6 blank last page). TEXT_OK. sha a0899bbee6945f2b.
- p1: Receive Item → Add Simple GRN → **New GRN** (fields as Edit GRN; buttons Hold, Save In Draft (Ctrl+S), Apply Discount, Apply To Supplier Payment, Discount Amount link, Clone, Save (F8)).
- p2: toolbar "Create Excel Template for GRN" → dialog **Item Template for Received Item Entry**: "Please Select the Item Template, which you want to Create." Options: Simple Item Template [Category, ItemName, Barcode, HSN, Searchcode, ReceivedPaidQtyorWeight, ItemLevelDiscountPercent, SubTotalAfterTax, ItemUnitPriceBeforeTax, SalesPrice, MRP]; ItemTemplate with Batch [same + BatchNumber, ExpiryDate]. OK.
- p3: Information 'Your start up Import data file is created as "...\ItemListForGRN.XLSX".'
- p4–5: "Upload Items for GRN" → browse file → **Processing Excel File** log, line 'LineNo: "5" Item with barcode "T00011" added successfully.'; lines appear in GRN grid; Save (F8).
Domain: PURCHASE / GRN / IMPORT.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 8 views read in detail (rest repeat logs). Changed: yes (additions; relevant to D2-007 GRN Excel).
  - Add (GRN manager 2019, exact columns): Business Location, GRN Number, Date (sorted ▼), GRN Age (days, e.g. 704), Is Payment By Cash, Item Received Date, Status (Saved), Warehouse Name; toolbar first icon Add (+) = Add Simple GRN, second (+ +) = add from PO.
  - Add (New GRN toolbar, exact): ~20 icons; "Create Excel Template for GRN" is the calculator-yellow table icon (arrowed), "Upload Items for GRN" the table icon next to it; also a green + (add item), greyed tree/ruler icons, red "12121" label icon, a gift/flag icon and a pink "%" discount icon. Footer buttons in this build: Clone (greyed until saved), Hold, Save In Draft (Ctrl+S), Save & Print (F5), Save (F8), Cancel; "Pay In Cash" checkbox in bold blue; "Apply To Supplier Payment" checkbox under "Apply For Effective Price"; "Discount Amount :" blue link above Grand Total.
  - Add (template dialog, exact): title "Item Template for Received Item Entry", bold prompt "Please Select the Item Template, which you want to Create.", radios "Simple Item Template" [Category, ItemName, Barcode, HSN,Searchcode, ReceivedPaidQtyorWeight, ItemLevelDiscountPercent, SubTotalAfterTax, ItemUnitPriceBeforeTax, SalesPrice, MRP] and "ItemTemplate with Batch" [same + BatchNumber, ExpiryDate]; green OK. File name "ItemListForGRN.XLSX"; a timestamped copy "ItemListForGRN_yyyy-MM-dd HH-mm-ss-fff" is created when one already exists; Open dialog filter "Excel Files".

## D652 How to upload items through an Excel file
Pages looked: 1–8 (all viewed). TEXT_OK. sha 06444e4131ed2eed.
- p1–2: Set-Up → Item → Manage Items → Upload Items; backup Warning (Yes/No/Cancel), Save Database backup file as (.bak), Success "Database is backed up successfully."
- p3: **Import Data for Items**: "You can create many items in the system by uploading a Microsoft EXCEL file." / "If you do not have Excel installed, you can upload a text file with values separated by '|' characters."; buttons "For Excel 2007 and later versions click on:", "For Older versions of Excel click on :", "For '|' separated values in a text file click on :", "For complete help on upload data columns:" (?); Select File, Start Import; checkboxes Do not Create new Suppliers, Do not Create new Godowns, Allow Special Characters in Barcode, Ignore Errors and Import valid records (In case of errors Stock will not be created.).
- p4: **Item Template Wizard** "Please Select the Item Template, which you want to Create." Simple Item Template [Category, Barcode, ItemName, SalesPriceBeforeTax, SalesTaxName, SalesTaxPercent, SalesPriceAfterTax, MRP, PurchasePriceBeforeTax, PurchaseTaxName, PurchaseTaxPercent, PurchasePriceAfterTax, CustomFields]; Standard Item Template [Category, Barcode, ItemName, Searchcode, NameInRegionalLanguage, Description, SalesPriceAfterTax, MRP, PurchaseMeasuringUnit, SalesMeasuringUnit, ConversionFactor, CustomFields …].
- p5–6: rules: Category, Barcode, Item Name required; Barcode auto-generated when blank; Stock optional and needs a Warehouse ("DEFAULT" or a warehouse name). Information '...\ItemData.XLSX'.
- p7–8: completion "Import of ... is completed successfully."; log lines "Line No: n Item: "x" added successfully".
Domain: ITEMS / IMPORT.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 5 views read (the template sheet screenshot is mostly black inside the PDF). Changed: minor.
  - Add: the Simple template opened in a spreadsheet shows header CATEGORY, BARCODE, ITEMNAME, HSN, SALESPRICEBEFORETAX, SALESTAXNAME, SALESTAXPERCENT, SA(LESPRICEAFTERTAX)… — i.e. in the GST build the "Simple" template includes HSN and tax columns (differs from the 2015 Simple template in D653).

## D653 How to upload items with batch and stock details through an Excel file
Pages looked: 1–8 (all viewed). TEXT_OK. sha 368b91c50b513492.
- p1: main billing screen, Set-Up button (pink, beside Show Tax Details / Show Offer Details F12); Set-Up page 1 → Item.
- p2: Manage Items toolbar → Upload Items (highlighted); backup Warning, Save Database backup file as (Database Backup Files (*.bak)), Success "Database is backed up successfully."
- p3: Import Data for Items (as D652) → Excel 2007 button → **Item Template Wizard** with six templates: Simple ItemTemplate [Category, Barcode, ItemName, SalesPrice, MRP, CustomFields]; Standard ItemTemplate; Complete ItemTemplate [+ PurchasePrice, CustomFields, ItemImage, CategoryImage, ItemOptions]; ItemTemplate with Stock [+ Stock, GodownName, LocationInGodown]; ItemTemplate with Stock and ReceivedItemEntry [+ SupplierName, PurchaseTaxName, PurchaseTaxPercent, SalesTaxName, SalesTaxPercent]; **ItemTemplate with Batch and Stock** [Category, ItemName, Barcode, SearchCode, NameInRegionalLanguage, Description, SalesPrice, MRP, PurchaseMeasuringUnit, SalesMeasuringUnit, ConversionFactor, HasAutoBatch, HasManualBatch, Stock, StockBatchNumber, StockBatchExpiryDate, GodownName, OpeningStock, OpeningStockBatchNumber, OpeningStockBatchExpiryDate, CustomFields]; OK (green).
- p4: Information 'Your start up Import data file is created as "...\ItemData.XLSX".'; sample sheet columns CATEGORY, ITEMNAME, BARCODE, GODOWNNAME, STOCK, STOCKBATCHNUMBER, STOCKBATCHEXPIRYDATE, HASMANUALBATCH, HASAUTOBATCH, OPENINGSTOCK, OPENINGSTOCKBATCHNUMBER, OPENINGSTOCKBATCHEXPIRYDATE (Godown "Default").
- p5: Start Import; message box title "Import": 'Import of "...\ItemData.XLSX" is completed successfully.' OK.
- p6–7: log 'Line No: 2 Item: "Peas" added successfully' … then "Updating Item Stock in Godown: <store>" and "Successfully Updated the Item Stock in Godown: <store>"; status line under panes "Import of "..." is completed successfully."
- p8: Manage Items → toolbar "Show Batch Details" → **Item Batch Manager**: Barcode, Item Name (browse), Search Code (browse), From / To dates, "Apply Creation Date", "Show Batches With Zero Stock", Search; grid Total Quantity, Sales Measuring Unit, Batch Number, Expiry Date, Supplier Name, Manufacturing Date; "Total Records : 1"; Close (green).
Logic: batch item import creates stock per batch in the named godown; HasManualBatch/HasAutoBatch flags set item batch mode.
Domain: ITEMS / BATCH / IMPORT / STOCK.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 9 views read in detail (others repeat D652/D641). Changed: yes (minor wording differences between builds).
  - Add (2015 Import Data for Items, exact): one combined checkbox "Do not Create new Godowns and Suppliers" (later builds split it into two), "Allow Special Characters in Barcode", the "Start Import" button sits between the checkboxes and "Ignore Errors and Import valid records (In case of errors Stock will not be created.)". Template links are highlighted in yellow in the guide.
  - Add (Item Template Wizard 2015, exact names): "Simple ItemTemplate", "Standard ItemTemplate", "Complete ItemTemplate", "ItemTemplate with Stock", … each with its bracketed column list in regular weight under a bold radio caption.

Next: D654
