# Parent visual findings — long manuals and priority PDFs

Investigation only. Pages were rendered and looked at. Live original not opened. SmartPOS window not opened this pass.

## D677 Mastering HDPOSsmart.PDF
- pages looked: 47/47 (full page images)
- topics: MAIN_BILLING, ITEM, INSTALL_LICENSE, SETUP_HUB, HELP
- Install/register screens: Computer Id, Product Registration, Email Registration Form, Continue Trial. Pure installer steps OUT_OF_APP_SCOPE.
- Startup Database: Start With Sample Database / Start With Blank Database. Sample Databases picker: business type, .bak, Download and Apply, Download Only, Browse, drag-drop.
- Add item: barcode scan, Item Name + Enter, Search Code + Enter. Qty starts 1. Repeat scan increases qty. Change Quantity F2.
- Express Pay F5 then Returnable Amount: Number, Total Before roundoff, Roundoff Amount, Final Total, Received Amount, Returnable Balance, OK (F8) / Cancel. Ctrl+P.
- Pay Now tabs: Cash / Card / Cheque / Store Credit / Advance Amount / Approved Pending / Gift Card / Bank Transfer / Food Coupon. Save & Print Invoice (F5), Save Invoice (F8), Cancel. Send email to Customer / Send sms to Customer. Total Commission. Total Received Amount.
- Blank DB welcome: `Welcome to HDPOS smart application. Please enter Name and Address details of your Business unit.` Add New Company Create (F8).
- Item form: Define my own barcode. Category `+` opens Add New Category. Create & Continue (F7), Create (F8).
- Negative stock Confirm title `Negative Stock Warning Message`: `Entered Item "Bath Soap" Quantity/Weight(1 Qty) is more than the available Quantity/Weight(0 Qty). Do you want to add this item?` Yes/No.
- Set-Up in this 2017 manual has 5 pagination sets (pages 1–5).
- Search: comma or space. Simple search: space = phrase; comma = AND.
- Advanced Search `!`: OR/AND; operators Contains / = / != / > / >= / < / <= / Does Not Contain / Starts With / Does not Start With / Ends With / Does Not End With. Text ops treat numbers as text. Numeric ops compare numbers. Dates yyyy/MM/dd. Persistent per login even after restart. CS follows login.
- Grid: column reorder, click sort, Ctrl+click multi-sort. Pagination Next Page / Showing N Records.
- Double-click cash register name to switch if multiple registers.
- Toolbar add/hide via gear.
- unread: none

## D001 Accounting Basics HDPOS smart.PDF
- pages looked: 29/29 (contact sheets c01–c08; screenshots opened)
- topics: ACCOUNTS_FA, REPORTS, SETTINGS
- Double-entry. Auto accounts include Credit Card, commission expense/collection, Discount, Petty Cash Adjustment, Petty Cash, Advance Booking, Exchange, Gift Card, Store Credit, Purchase, Sales, Gift Card SurCharge.
- Set-Up page 2 Financial Accounts. Add New Financial Account: Name, Description, Account Search Code, Account Type Balance Sheet / Profit and Loss, Account Group, Opening Balance, Select Business Location, Transaction Date, Save (F8).
- Edit: Edit Financial Account then Update. Delete only manually created accounts with no transactions. Auto-generated accounts cannot be deleted.
- Filter Accounts by Account Type and Account Group.
- FA User Defined Additional Account Fields: Set-Up > Settings > FA Fields. Types Text / Number / Lookup / Date Time / Check Box. Restart required.
- View Ledger, Combined Ledger (Ctrl multi-select), Combined Ledger of All Accounts. Opening/Closing Balance. Print (F5). Display Opening and Closing Balances of the selected account.
- Sales posting: cash Sales Cr / Petty Cash Db; card Credit Card Db; bank Bank Db; food coupon Food Coupon Db; store credit Store Credit Db; Approved Pending Customer Db.
- FA Transaction Document types: Cash Payment, Bank Payment, Cash Receipt, Bank Receipt, Money Transfer, JV Credit, JV Debit. Compound entries. Save & Print (F5), Save (F8), Cancel.
- Tally Transfer via Transfer Data: Export Company / Account / Transactions; XML or encrypted file; Direct Tally Transfer needs Tally installed and company kept as Localhost.
- P&L, Balance Sheet, Trial Balance statements described.
- unread: none

## D021 customer management HDPOS smart.PDF
- pages looked: 23/23
- topics: CUSTOMER, LOYALTY, PRICE_LIST, MAIN_BILLING
- Customer `...` on billing opens Customer Manager. Add opens Add New Customer with three dotted icon near customer code, customer-group details, loyalty points, business location, sales executive, GST No.
- Loyalty: Set-Up search Loyalty, 5th page Loyalty Points. Show All Loyalty Settings / Inactive Settings Only. Loyalty Redemption Setting: Loyalty Points = 1 Store Credit; Minimum Loyalty Points to Redeem 1000; give expiry checkbox; Loyalty Points Expire After 94 Days. Note: expired points only check the checkbox of Expiry Date.
- Add New Loyalty Settings: name, default, start/end, Preference Weightage, Referal Points.
- Customer Group: Add Customer Group Name/Description. Preference Weightage example 2.
- Customer Collection: Collection Manager, Add Collection Detail, Field List, Create Search Condition (AND/OR), Create (F8).
- Loyalty Points Invoice Range: Invoice Amount Exceeding / Conversion Factor. Example 0.00–100.00 factor 0.01; 100.00 factor 0.25.
- Loyalty Points Flat Range: Invoice Amount Exceeding / Flat Points. Example exceeding 1000 gives 10 points. 1010 invoice * 0.01 = 10 plus 10 flat.
- Issue Store Credit: Select Business Location, Customer, Amount 500, Credit (Giving store credit to customer) / Debit, OK (F8). Store Credit Transaction window.
- Redeem Loyalty Points on Pay Now. Window Redeem Loyalty Points: Customer Name, Current Loyalty Points, Current Store Credit, Minimum Loyalty Points To Redeem, Number of Loyalty Points For 1 Store Credit, Points To Redeem, Convert (F8), Convert To Cash, Cancel.
- Issue Loyalty Points: Credit / Debit, OK (F8). Convert Store Credit In Cash: Available/Convert Store Credit, Cash Value, Transaction Date, BusinessLocation, Select Cash Register, OK (F8).
- Price List: Set-Up search PriceLists. Add Item Price List. Give name, increment/decrement %, Business Location, customer group or customer list. Customer group next-time discount applies automatically.
- Billing customer `...` shows pictorial customer view including loyalty / store credit / pending.
- unread: none

## D033 Getting Started with HDPOS smart(Super Market).PDF
- pages looked: 21/21
- topics: INSTALL_LICENSE, MAIN_BILLING, ITEM, SETTINGS
- Install, registration, trial, license, Start With Sample/Blank Database OUT_OF_APP_SCOPE except in-app registration and startup database screens.
- Item Selection: barcode, Item Name, Search Code. Qty/Weight 1. Change Quantity F2.
- Express Pay F5 then Returnable Amount OK (F8). Pay Now F8. Save & Print Invoice / Save Invoice.
- Negative stock warning. Repeat item scan increases qty.
- Blank database business location: starred Name / Shop Name / Store Code later used as invoice document type and invoice number.
- Printer setup: Start, Devices and Printers, select printer, Set as default printer.
- unread: none

## D034 HDPOS App Tutorial.pdf
- pages looked: 18/18
- topics: MAIN_BILLING, CASH_REGISTER, HELP
- Phone install / Play Store steps OUT_OF_APP_SCOPE.
- In-app companion POS: Registration, License Key, Server URL, Login, Business Location picker, Cash Register picker (Manager's Drawer, Cashier -C1, Cashier -C2).
- Create New Invoice, Add To Invoice, category browse, search by Item Name / Item Barcode / Item Search Code.
- Change qty on Total Item Qty or Invoice Details. Update / Remove.
- Payment: cash, card, Approved Pending. Save or Save and Print. Note: save as invoice with approved pending requires customer with credit limit. Multiple payment modes.
- Hold and Pick Held Invoice.
- unread: none

## D035 HDPOS smart For Gaments.pdf
- pages looked: 26/26 (full pages; filename misspells Garments; content is Getting Started, not item template)
- topics: INSTALL_LICENSE, MAIN_BILLING, SETTINGS, SETUP_HUB
- Default login shown in PDF (report only; do not copy into app).
- Information `Do you want to apply India GST in your system?` If No: `You can turn on this setting from Setup > Setting > General Setting > Use India GST.`
- Confirm `Do you want to start with a blank database?`
- Sample Database: Garment Shop / Readymade Garments. Download and Apply. Restore Success: `Database is restored successfully. You will need to now restart the application. Click OK button to close "HDPOSsmart.SA" now.`
- Sample database trial-only. Permanent license hides sample database choice.
- Company / Business Location (Shop). Set-Up Backup Database / Restore Database / Load Sample Database. Backup Setting: Backup on Application is Close, Number of Backups To Keep 10, Change path, Apply / Cancel.
- Restore warning recorded earlier from full pages.
- unread: none

## D437 How to get started with HDPOS smart.pdf
- pages looked: 16/16
- topics: INSTALL_LICENSE, MAIN_BILLING, CASH_REGISTER
- Login, license agreement I accept, sample/blank database, Welcome business name/address, Add New Company.
- Billing areas: Name and Address, Item Selection, View of Selected Items, General Functionality Options, Totals & Discount, Customer Details, Sales Executive Details, Tool bar Buttons, Payment Options, Offer Details.
- Sales executive commission trackable when created and assigned.
- Tool bar: Current Cash Register Amount, Cash Transfer, Change Cash Register, Sales Invoice, Receive Payments, Add Spot Discount. Gear Manage tool bar buttons.
- Offer Details section at bottom. F12 Hide Offer Details. Small boxes: offers applicable on selected item; offers already applied on invoice; items added to invoice to complete or offer applied.
- unread: none

## D310 garment item template PDF
- pages looked: 7/7
- topics: GARMENT, ITEM, SETTINGS
- Set-Up 4th page Settings > Item Fields. Manage Item User Field. Add Item User Field. Field Name Color, Lookup Value, Create.
- Restart: `Changes to custom field definition will not take effect till you restart the application. Do you want to restart the application now?` Yes/No.
- Add New Item > Item User Fields `...`. Add lookup values.
- Item Name Template. Item Unique Name Template window. Double-click user field. Apply.
- Item Unique Name updated. Create. Template applied automatically.
- unread: none

## D012 Check KOT details
- pages looked: 5/5 (p05 blank)
- topics: KOT_RESTAURANT, SALES_INVOICE, SETUP_HUB
- Set-Up 1st page Sales Invoices. Manage Sales Invoice. Show Invoice KOTs.
- KOT Manager columns: Business Location, KOTDate, KOTNumber, Link Number, Table Number, Inv Number, Invoice Date. Close.
- View KOT opens KOT Details: KOT Number, Invoice Number, Estimate Number/Date, Advance Booking Number/Date, Invoice Reference Number, KOT Date, Invoice Date, Print Count. Grid S No, Barcode, Item Name, Quantity, Price, Amount. Print / Close.
- unread: none

## D067 How to add a table
- pages looked: 6/6
- topics: KOT_RESTAURANT, SETUP_HUB
- Set-Up 4th page Table Manager. Manage Table. Add Table Details. Add New Table: Business Location `...`, Table Name, No of Chairs, Note, Save / Cancel.
- Grid: Business Location, Table Number, No Of Chairs, Is Occupied, Is Reserved, Reservation Date, Note, Customer Name. Filters Show Only Available / Occupied / Reserved / Not Reserved. Search. Total Records.
- Edit Table: Update / Cancel. View and delete also exist.
- unread: none

## D065 How to add a package
- pages looked: 4/4
- topics: PACKAGE, SETUP_HUB
- Set-Up 5th page Packages (image confirms page 5). Manage Package Definition. Add Package.
- Fields: Package Name, Package Search Code, Expire In Days, Is Active. Add Item Barcode / Item Name / Search Code.
- Change Item Quantity: Code, Name, Quantity, Change (F8), Cancel.
- Remove Confirm: `Are you sure you want to remove "Eyebrow Threading" from list?` Yes/No.
- Discount on Selected Item. Apply Discount On Selected Item: Apply Discount on Amount, Discount Flat / Discount Percent (%), OK (F8). Ctrl/Shift multi-select.
- Free Quantity column. Grid: Sales Price, Discount Percent, Total Price, Effective Unit Price, Total Amount. Save.
- unread: none

## D041 How apply offer coupon to sales invoice
- pages looked: 3/3
- topics: COUPON, OFFER, MAIN_BILLING
- Add items. If offer is Customer Group or Business Location specific, select location and customer.
- Apply Coupon To Invoice on main tool strip. If missing, Manage Tool Strip Button: Available Buttons Apply Coupon To Invoice, Up Arrow, Apply (F8).
- Dialog Coupon To Invoice: Coupon Number, Coupon Name, Offer Name, OK (F8), Cancel. Enter or scan coupon.
- Offer details: `There are no offers applied to the selected item.` and `Following offers are applied: Received "100.00" off on invoice total.` Discount Amount 100.00. Complete by Pay Now or Express Pay.
- unread: none

## D064 How to add a new appointment
- pages looked: 6/6
- topics: APPOINTMENT_SALON, SETUP_HUB
- Set-Up 4th page Appointment. Appointment Manager. Add Appointment.
- Add Appointment: Select Business Location, Appointment Number, Start Date/Time, End Date/Time, Duration, Customer `...`, User Field List, Notes, item Barcode/Item Name/Search Code, grid S No, Barcode, Item Name, Quantity, Sales Price, Taxable?, Save & Print (F5), Save (F8), Cancel.
- Conflict warning: `The time slot 09/01/2015 10:41 AM to 09/01/2015 11:41 AM has conflicting appointment. Employee Ankita Jain has 1 conflicting appointment. Do you want to proceed anyway?` Yes/No. Link Show Conflicting Appointments.
- Save shows appointment below. Show Conflicting Appointments link necessary and Close.
- unread: none

## D117 KOT printer settings
- pages looked: 4/4
- topics: KOT_RESTAURANT, SETTINGS, HARDWARE
- Set-Up 1st page Business Location. Edit Business Location. Additional Receipt Printer Settings.
- Add New Printer window: Setting Name, Create As Order Token, Create with Invoice, Create with Estimate, Create With Advance Booking, Order Taken Settings, Print Settings Additional Receipt Print Format, Number of Additional Receipts To Print, Print on Save, SMS Settings, Print with Invoice / Estimate / Advance Booking, Save / Cancel.
- Print with Invoice default checked. Uncheck to document KOT details; then check Print with Estimate and Print With Advance Booking if KOT should print for those.
- Create As Order Token: KOT is for Food Counter / kitchen, not tax invoice.
- Settings dependency: SMS module in Settings for Send SMS to Customer. Multiple receipts need Additional Receipts To Print.
- unread: none

## D313 Happy Hours offer
- pages looked: 4/4
- topics: OFFER, KOT_RESTAURANT, SETTINGS
- Example: Buy 1 Get 1 Free 11:00 am to 06:00 pm all weekdays or new salon haircuts on certain day of week.
- Set-Up 3rd page Offers. Add New Offer window.
- Fields: Offer Type Buy X get Y free, Offer Name, Happy Hours Special Buy 1 Get 1, Start/End Date, Repeated, All Day, Start/End Time 11:00 AM–06:00 PM, weekdays Mon–Fri, offer item buy/get qty, business location radios, customer group radios, Save / Cancel.
- Check Is Repeated. Start/end time only if Is Repeated checked and All Day unchecked. Repeated Day weekday checkboxes.
- unread: none

## D478 sold package invoice
- pages looked: 8/8
- topics: PACKAGE, SALES_INVOICE, PAY_NOW
- Set-Up 5th page Packages. Manage Package Definition. Sales History for Selected Package. Sold Package Manager. Make Invoice.
- Make Invoice: Select Sales Executive. Change Quantity. Show Tax Detail. Package Quantity / Used Quantity / Available Quantity. Enter Invoicing Quantity.
- Not all package amount taken at sale; paid already when sold.
- Enter Item Quantity Change (F8). Sales invoices shown below. Show All Invoices of Package.
- unread: none

## D494 convert appointment to sales invoice
- pages looked: 7/7
- topics: APPOINTMENT_SALON, SALES_INVOICE, PAY_NOW
- Appointment Manager Add Appointment, Save, Create Invoice.
- Items associated with appointment added to sales invoice. Customer and employee added automatically.
- Pay Now then Save.
- unread: none

## D527 print KOTs for incomplete or held invoice
- pages looked: 10/10
- topics: KOT_RESTAURANT, MAIN_BILLING, SETTINGS
- Step 1 setup KOT: Business Location Additional Receipt Printer Settings, Print with Invoice / Print With Advance Booking, Create As Order Token, Print On Save.
- Once KOT settings done, start printing. Select items, Hold Invoice.
- Need icon Print Invoice As Token. If missing, Print Invoice As Token from tool strip manager.
- Print KOT printed on main invoice screen for incomplete invoice. Sample KOT slip with Customer, Table No, items, qty, Total Items.
- Held invoice: Pick Held Invoice, hold list Force Reload Invoice, pick held, continue, add items, hold again; token for only updated quantities.
- unread: none

## D614 split KOT per serving counter
- pages looked: 8/8
- topics: KOT_RESTAURANT, CATEGORY, SETTINGS
- Create item collection Counter Name = Beverages. Quick Collection Create Collection: Create New Collection, Update Existing Collection, Collection Name to Update, Description, Create / Cancel.
- Printer setting for counter wise order token: Additional Receipt Printer Manager, Add Printer.
- Add New Printer Setting Name For Food Counter. Order Taken Settings For Natural Collection FOOD. Print With Invoice/Print With Estimate/Print With Advance Booking. Sample split KOTs generated for Beverages and Food Stalls. Sales invoice with CGST/SGST.
- unread: none

## D661 Hold Note table number
- pages looked: 7/7
- topics: KOT_RESTAURANT, SETTINGS, MAIN_BILLING
- Set-Up 4th page Settings > Invoice. Invoice Settings Hold Note Panel checkbox. Apply. Restart: `Hold Note Panel will not take effect till you restart the application. Do you want to restart the application now?` Yes/No.
- Hold Note panel at bottom of main invoice, note Hold Note at bottom with dotted line Invoice 1.
- Manage Document Note, Add Note. Add Hold Note table number Table No: 10, Save (F8).
- Same way enter table number for different invoices. Hold same table number, invoices on hold with table number. Pick Held Invoice shows Table No. 11 and Table No. 18. Pick invoice, OK, proceed with payment.
- unread: none

## Loyalty hash variants
- D472 and OLD1 (v2) both 3 pages: Set-Up 1st page Customers. View Loyalty Transaction. Redeem Loyalty Points. If not enough: `Deepa only has 11.85 points. Minimum points that can be redeem are 1000. You cannot redeem any points at this time.` OK. Redeem window Current Loyalty Points, Current Store Credit, Minimum Loyalty Points To Redeem, Number of Loyalty Points For 1 Store Credit, Convert, Convert To Cash, Cancel. Billing customer link opens customer details with Loyalty Points and Store Credit.
- D471 `(1)` is NOT a duplicate and has 2 pages. Page title wrongly says `How apply offer coupon to sales invoice` but body is loyalty. Customers, View Loyalty Transaction. Loyalty Transaction Details: Company, Business Location, Customer, From/To, View Details, Opening Balance Cr. 2,949.00, Closing Balance Cr. 2,949.00, Credit Total, Debit Total, Net Total. Columns Location Name, Customer Name, Transaction Date, Credit Points, Debit Points, Used Credit Points, Expiry Credit. Billing customer link shows Loyalty Number, Loyalty Point Balance, Equivalent Store Credit.
- D472/OLD1 looked on 3-page contacts.
- unread: none

## OLD2 How to lock POS screen during cash register session
- pages looked: 3/3
- topics: CR_SESSION, CASH_REGISTER, MAIN_BILLING
- Manage Tool Strip button. Available Buttons Lock Screen. Up Arrow. Apply (F8).
- Login to session. Click Lock Screen. Example leave the counter.
- Lock overlay User Name / Password / OK / Cancel. Password required to unlock and resume cash register session.
- unread: none
