# cbatch_82 — D681 onward

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

## D681 Printing barcode stickers for inventory items
Pages looked: 1–5 (all viewed; LOW_TEXT, OCR plus rendered images). sha 7c708ada130afce9.
- p1–2: Set-Up page 1 → Manage Stock; select rows; toolbar "Print Barcode Stickers for Stock Items".
- p3–5: **Print Barcode Stickers For Stock Items**: Sticker Sheet Setting Name, Sticker Sheet Setting Description, Sticker Sheet Design Name (browse, e.g. "Sticker with Pkg.date and batch (50mmX…)"); Add Item: Barcode, Item Name (browse), Search Code (browse); "Ask for batch when adding the item"; Additional Top Margin, Additional Left Margin, Distance In two rows, Distance In two columns (Millimeters), Blank Stickers, Stickers In one Row; "Print each page as a separate Print Job"; button "Fill Field1 With Rate Card Text"; grid SNo., Barcode, Item, Quantity (defaults to current stock), Packaging Date, Batch Number, Expiry Date, Sticker Field1, Sticker Field2; "Total Sticker Quantity : 38"; Printer combo; Print Preview (F5), Print, Save (F8), Cancel.
Domain: STICKERS / PRINTING / STOCK.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 of 3 views read in detail. Changed: yes (exact layout).
  - Add (Print Barcode Stickers For Stock Items, exact): toolbar Remove (red −), van, then five sticker/template icons and a "$" (rate card) icon; left: Sticker Sheet Setting Name, Sticker Sheet Setting Description, Sticker Sheet Design Name + …; group "Add Item": Barcode, Item Name + …, Search Code + …; right: Additional Top Margin, Additional Left Margin, Distance In two rows, Distance In two columns (each "[0] Millimeters"), Blank Stickers [0], Stickers In one Row [4]; "Print each page as a separate Print Job"; "Ask for batch when adding the item"; grey button "Fill Field1 With Rate Card Text"; grid SNo., Barcode, Item, Quantity (= current stock, 38.00), Packaging Date (today), Batch Number, Expiry Date, Sticker Field1, Sticker Field2; "Total Sticker Quantity : 38"; "Printer :" combo; Print Preview (F5), Print, Save (F8), Cancel.

## D682 Rebuild index
Pages looked: 1–2 (all viewed). TEXT_OK. sha 5bcfe49dfdda08bd.
- p1: Settings (V2 grid) → Technical.
- p2: **Technical Settings** tabs Application, Database. Database tab: Database Log ("This setting will keep the log of ALL actions performed in the database. Keeping this setting ON will increase the database size significantly.", Keep Database Log, Keep Database Log For 30 days); Database Delete Action Log (Keep Delete Action Log, days; note about syncing two database instances); SQL Server Settings (CleanUp Logs, Reduce Database Size, Database File Folder + browse, Apply Database Folder Change, Temporary Folder to use for Backup); Rebuild Indexes (Auto Rebuild Index, Rebuild Index After Every 7 days, Rebuild Indexes Now); Apply, Cancel. Auto rebuild runs after app launch.
Classification: maintenance (SQL Server specific); SmartPOS uses its own DB → OUT_OF_APP_SCOPE unless SmartPOS adds a maintenance tab.
- **Deep pass (zoomed crops, 2026-12-20):**
  - views match the first pass (Technical Settings → Database tab). Changed: no. OUT_OF_APP_SCOPE (SQL Server maintenance).

## D683 Set database auto-close flag off
Pages looked: 1 (viewed). TEXT_OK. sha 8100c2f729867126.
- Support procedure with sqlcmd against the vendor database (config file location, ALTER DATABASE … SET AUTO_CLOSE OFF). Contains sample credentials; not copied.
Classification: OUT_OF_APP_SCOPE (SQL Server admin).
- **Deep pass (zoomed crops, 2026-12-20):**
  - the single screenshot is mostly black inside the PDF and the rest is a support script with credentials; nothing copied. Changed: no. OUT_OF_APP_SCOPE.

## D684 Starting a cash register at the start of day
Pages looked: 1–3 (all viewed). TEXT_OK. sha 16a4eec2705f18f7.
- p1: rule: a Master Cash Register is required to start and end cash registers. Billing toolbar gear button → **Manage Tool Strip Button**: top strip of current buttons; Up/Down and Left/Right arrows; "Add Blank"; Available Buttons list (Change Sales Tax, Edit Sales Tax, Sell Package, Sales History For Package, Break Invoice Item, Time Token, Time In Time Out, Add Stock Transfer, Open Cash Register, End Cash Register, Start Cash Register…); "Copy setup layout from Login" + Copy; Reset to Factory Defaults; "Allow to Drag Tool Strip buttons when ALT key is pressed"; Apply (F8), Cancel.
- p2: new Start Cash Register button on the billing toolbar (tooltip).
- p3: **Start Cash Register**: Cash Register (e.g. "03 - Sales - Peter"), Add Opening Balance, link "Select Denomination :" with summary "100(2); 50(2); 20(1); 10(2); 5(10);", Save, Cancel. Opening balance is recorded as a cash transfer from the Master Cash Register.
Domain: CASH REGISTER / BILLING TOOLBAR.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 views. Changed: yes (exact screens; reference for D2-020 Start Cash Register and the billing toolbar layout).
  - Add (V2 2020 main toolbar, default): open-register icons are NOT on the default toolbar; the last icons before the gear are customer, greyed "12121", and a pink key; the gear at the right end opens "Manage Tool Strip Button".
  - Add (Manage Tool Strip Button, exact): the window shows a live copy of the current toolbar at the top (with ▼ overflow); under it blue ▲ / ▼ (move up/down in the list) and ◄ / ► (move left/right in the strip) buttons and "Add Blank"; "Available  Buttons :" list with icon + caption, e.g. Change Sales Tax, Edit Sales Tax, Sell Package, Sales History For Package, Break Invoice Item, Time Token, Time In Time Out, Add Stock Transfer, Open Cash Register, End Cash Register, Start Cash Register; right column "Copy setup layout from Login :" box + "Copy", "Reset to Factory Defaults", checkbox "Allow to Drag Tool Strip buttons when ALT key is pressed" (ticked); Apply (F8), Cancel. Moving "Start Cash Register" up places it at the front of the toolbar (third icon, tooltip "Start Cash Register").
  - Add (Start Cash Register, exact): "Cash Register :" text (03 - Sales - Peter), "Add Opening Balance :" right-aligned box (390.00), blue underlined link "Select Denomination :" followed by the chosen notes as text "100(2); 50(2); 20(1); 10(2); 5(10);"; Save / Cancel (green). No other fields.

## D685 Two similar reports showing different data
Pages looked: 1–2 (all viewed). TEXT_OK. sha e0bbd44d85e1b2c1.
- Guidance: read report Description, use small date range, match parameters. Example: "Sales Report By Category In Date Range" (Business Location, From/To Date, Category Name groups; Sr.No, Item Code, Item Name, Quantity, Rate, Total; Grand Total 292.00 — counts invoices incl. one later cancelled?) vs "Sales Summary By Month by Category" (Category, Sales Amount; Total 100.00) which excludes sales returns. Sales Invoices list shows Payment Status "Canceled"/"Cleared"; Sales Returns list.
Logic: each report states its inclusion rules in a Description.
Domain: REPORTS.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 of 2 views read in detail. Changed: yes (exact report layout and one rule).
  - Add (Sales Invoices 2020, exact): Payment Status values include "Canceled" (one "l") and "Cleared"; a cancelled invoice keeps Grand Total but shows Tax Grand Total 0.00; "Apply Date" ticked by default here; filters Cleared / Pending / Delivered / Not Delivered / Web Order.
  - Add (Sales Returns list, exact): toolbar Add, View, Delete; From / To Date + "Show In Date Range"; columns Business Location (sorted), Sales Return Number, Date, Inv Number, Total Item Qty, Return Amount, Custom(er) Name.
  - Add (report layout "Sales Report By Category In Date Range"): header Business Location / Printed on / From Date / To Date; one block per "Category Name :" with columns Sr.No, Item Code, Item Name, Quantity, Rate, Total and a "Total:" row; "Grand Total:" at the end. The report counts a sale whose return cancelled it (292.00) while the monthly summary excludes it (100.00) — each report's Description must state what it includes.

## D686 Unable to go online: "Work as Online Client" button not shown in disconnected mode
Pages looked: 1 (viewed). TEXT_OK. sha e5542741abeceab5.
- Toolbar "Additional Licenses" (key icon) → **Additional Licenses**: "Your Computer Id is : <id>"; rows HDPOS Synchronization Service, HDPayroll Component, HDCRM Component, each a key box + Apply. Restart the application after applying.
Classification: INSTALL_LICENSE (sync licence). Pattern: computer id + per-module licence keys.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view. Changed: minor. "Additional Licenses" window: bold blue "Your Computer Id is :" line in a framed box; one row per module (synchronisation service, payroll component, CRM component) with a key box and its own grey "Apply" button. The screenshot shows a full licence key and computer id — NOT copied. INSTALL_LICENSE / own design for SmartPOS.

## D687 Unable to log in in disconnected mode
Pages looked: 1 (viewed). TEXT_OK. sha 93abf26c88eff742.
- Error dialog: "You cannot change cash register in disconnected terminal mode. Please do the following: 1.Login with the last user id to connect with last cash register. 2. Sync your off line data. 3. Log in with different user (while online) 4. Go to disconnected mode." Buttons "Send Error to Support Team...", Close.
Logic: offline terminal locked to the user and cash register used when going offline.
Domain: LOGIN / OFFLINE SYNC (maps to LoginWindow refusals).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view. Changed: yes (exact error layout).
  - Add (exact): borderless "Error" box; text centred on five lines: "You cannot change cash register in disconnected terminal mode. Please do the following:" / "1.Login with the last user id to connect with last cash register." / "2. Sync your off line data." / "3. Log in with different user (while online)" / "4. Go to disconnected mode."; buttons "Send Error to Support Team..." and "Close" (default, blue border).

## D688 Unable to log in because SQL Server is not running
Pages looked: 1–5 (all viewed). TEXT_OK. sha 73398743622a5237.
- Windows services.msc steps to start SQL Server service; no app screens.
Classification: OUT_OF_APP_SCOPE (OS/DB service). Note: SmartPOS login should show a clear Error when its DB is unreachable.
- **Deep pass (zoomed crops, 2026-12-20):**
  - views are Windows service-manager screenshots only. Changed: no. OUT_OF_APP_SCOPE.

## D689 Unable to validate licence key
Pages looked: 1 (viewed; CUSTOM_FONT, read from rendered page). sha 90cf4aec9a5f0187.
- Text: antivirus may block key validation; change internet connection.
Classification: INSTALL_LICENSE / OUT_OF_APP_SCOPE.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D690 Default business location printer settings
Pages looked: 1–4 (all viewed). TEXT_OK. sha ed95eff69fde4a77.
- p1–2: Manage Business Location → Edit; Document Settings: Printer Setting (browse) → **Manage Printer Setting**: left grid Name, Is System (Default_Laser Yes, Default_Text Yes, "<store>_Printer Setting" No); right grid Document Type, Report Format (Advance Booking → Advance Booking Laser; C.R. Session → Cash Register Session Details_Laser; Cancel Appointment Details; Cash Register Amount Details → Cash_Register_Amount_Details_3_Inch_Thermal_Laser; Cash Transfer Document Details; Change Price; Cheque; Customer Item; Customer Receipt → 3 Inches; Delivery Challan → DeliveryNote_Laser; Dump Stock Correction; Estimate → Estimate Slip_Laser; FA Transaction Document; Financial Account Transaction; Gift Card; Make Plan; New Appointment Details…); "Showing 17 Records", Next Page; OK, Cancel.
- p3–4: toolbar: Add Printer Setting (dialog Printer Setting, Create/Cancel), Edit (Update/Cancel), Delete ("You cannot delete system printer setting."), Clone, Show All Business Location; Edit Report Format (Document Type, Report Format + browse, Update/Cancel; not allowed on default setting); Copy Selected To (Select Printer Setting combo, OK/Cancel; cannot copy into default); Copy All To; Clear Report Format (not for default).
Logic: per-location named printer profile maps each document type to a report format; system profiles are read-only.
Domain: PRINTING / SETTINGS.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 3 views read. Changed: yes (exact small dialogs).
  - Add (left pane, 2016 build): toolbar Add, Edit, Delete, Clone (two pages), Show All Business Location (house); a cloned profile is named "Copy of <name>"; system rows Default_Laser / Default_Text Is System = Yes.
  - Add (Edit Report Format, exact): "Document Type :" text, "Report Format :" box + …, Update / Cancel (green).
  - Add (Copy Selected To / Copy All To target picker, exact): window "Select Printer Setting", "Printer Setting :" drop-down of user profiles only (system ones excluded), OK / Cancel.

## D691 Characteristics of offline (disconnected) mode
Pages looked: 1–3 (all viewed). TEXT_OK. sha 015c0f5a7b108b09.
- p1: billing screen title "HDPOS Smart (Disconnected Terminal)", grid area darker grey; Set-Up button hidden. Rules: only Cash, Card, Food Coupon, Bank Transfer payment modes; Store Credit and loyalty redemption only if enabled in Offline Settings; new item by barcode restricted; customer creation allowed incl. quick "+" creation in main and Pictorial Billing.
- p2: hidden toolbar buttons: Cash Register Transfer Document, Change Cash Register, Receive Payments, Add Notes, Change Business Location; Manage Sales Invoice hides Missing Number, Delete Old Shopping Cart. Allowed documents: Sales invoices, Sales returns, Advance Booking, Estimates, FA documents. Package rules (no new package; sell allowed; online sold packages not visible…). Toolbar adds "Work as Online Client", "Sync Data to Server" (billing blocked during sync).
- p3: "Advance Disconnected Sync" (Force Complete Sync Data; resets local DB and loses documents created after last normal sync).
Domain: OFFLINE / SYNC / BILLING TOOLBAR.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view (disconnected main screen, same as D625). Changed: no new facts beyond D625's deep notes.

## D692 Making the customer mobile number unique
Pages looked: 1–7 (all viewed; p7 blank last page; LOW_TEXT, OCR plus rendered images). sha 5c4a31a315074b32.
- p1–2: Set-Up page 4 (Settings, Estimates, Deliveries, Data Move…, Make Plans, Customer It…, Customer R…, SMS, Databases, Access Req…, Schedules, Tax Structu…, Companies, CR Sessions, Balance Sh…, Wish Lists) → Settings → General.
- p3: **General Settings** "All Documents" tab: Validations and Warnings (Show Purchase Return Warning For Wrong Supplier, Show Warning of Negative Stock While Doing Stock Transfer, Made By Is Compulsory In Make & Break, Customer Is Compulsory For Exchange); Customer Definition (Phone Number Length 10 + "Update Existing Customer Database", Keep Focus on Mobile Textbox for Customer, Allow To Associate Customer With Warehouse, Default Credit Limit for Customers, Delay To Search Customer For Billing and Payment (In Millisecond) 500, Remember Last Selected Customer Group); GRN (Allow to Add Discount in GRN with No Effect on Purchase Price, Allow to Pay Additional Charges in GRN to Supplier); Round off (Round off amount to nearest 1, "In case of Round off difference, give preference to Item Price Before Tax"); Regional Language Font Setting + Change Font; right: Payment Receipts (Number of Receipts Payment to Print 1, Show Returnable Amount PopUp); Sales Return Settings (Allow Sales Return from Invoices of last __ days); Purchase Return Settings (Allow Negative Stock In Purchase Return); Penalty (Consider Penalty in Credit Limit, Consider Fractional Days In Penalty Calculation); Issued Cheque (Issued Checks are Cleared Manually); Loyalty Point And Store Credit (Show Combined Loyalty Points From All Companies, Show Combined Store Credit From All Companies); link "Specify Order To Scan From Barcode"; Peripheral (Using Fiscal Printer, Use Attached Camera); Apply, Cancel.
- p4–5: rule: mobile compared on last N digits after stripping spaces/symbols, on create, edit and import. Errors: "Mobile Number already exists with another customer. Customer might be inactive." and "Failed to Update the Customer. Mobile Number already exists with another customer." (Send Error to Support Team..., Close). **Import Data for Customers** log shows per-line errors and footer 'Import of "…CustomerData.XLSX" is complete. Errors occurred during this "Import".'
- p6: Update Existing Customer Database → **Updating Customer** "Done the Update of Existing Customer Mobile Numbers." progress bar; log 'Customer "…" with Mobile Number "…" Updated successfully.'; Close.
Domain: CUSTOMERS / SETTINGS / VALIDATION.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 5 views read in detail. Changed: yes (exact messages; relevant to D2-012 Phone Number Length). Sample customer names and numbers not copied.
  - Add (exact edit refusal): "Error" box, "Failed to Update the Customer. Mobile Number already exists with another customer.", buttons "Send Error to Support Team..." / "Close".
  - Add (Import Data for Customers, exact): same header text pattern as item import ("You can create many customers in the system by uploading a Microsoft EXCEL file." / '|' line), four template links, "Select File :" + … + "Start Import"; left log green 'Line No: "2" Customer: "<name>" added successfully.'; right log red blocks "*** ERROR ***********" / 'Line No: "4"  Mobile Number already exists with another customer. Custom(er might be inactive.)' / "********************", final red line 'There were errors while "Importing" data.'; status line 'Import of "<path>\CustomerData.XLSX" is complete. Errors occurred during this "Import".'
  - Add (Updating Customer, exact): title "Updating Customer", "Done the Update of Existing Customer Mobile Numbers.", green progress bar, left green log 'Customer "<name>"  with Mobile Number "<n>" Updated successfully.', right error pane, Close. (Triggered by the green "Update Existing Customer Database" button beside Phone Number Length; it rewrites stored numbers to the last N digits.)

## D693 Registration window appears although a licence key was applied
Pages looked: 1 (viewed; CUSTOM_FONT, read from rendered page). sha d944c4379d5c539d.
- Steps: compare computer id in registration window; same id → "I already have a key" and re-enter key; new id → fill form, "Register", close key window, "I already have a key".
Classification: INSTALL_LICENSE / OUT_OF_APP_SCOPE.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D694 Sending SMS with an SMS dongle
Pages looked: 1–5 (all viewed). TEXT_OK. sha 4caabb58f46dacbe.
- p1–2: older System Setting page 4 grid → SMS SETTINGS → **Send Sms Setting**: "SMS device is attached to this computer"; Serial port (COM1, COM5…); Port Setting: Bits per second (2400), Data bits (8), Parity (None), Stop bits (1); Check for Sms every 60 Seconds; Out SMS Queue Setting (Your out SMS queue will expire in 30 Day(s), Maximum SMS resend count 3); In SMS Setting (Your in SMS will expire in 30 Day(s)); Apply, Cancel.
- p4: Error 'There is no SMS device attached to the specified serial port "COM5"' OK.
Classification: HARDWARE_DEPENDENT (GSM modem).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 of 5 views read in detail. Changed: yes (oldest-build layout). HARDWARE_DEPENDENT.
  - Add (Send Sms Setting, XP build, exact): "Serial port :" drop-down lists only ports that exist (COM1, COM5–COM8); "Port Setting" group (Bits per second 2400, Data bits 8, Parity None, Stop bits 1 — all drop-downs); "Check for Sms every [60] Seconds"; groups in blue "Out SMS Queue Setting" ("Your out SMS queue will expire in [ ] Day(s)", "Maximum SMS resend count [ ]") and "In SMS Setting"; "?" help; Apply / Cancel. With the checkbox unticked, every field below is greyed.

Next: D695
