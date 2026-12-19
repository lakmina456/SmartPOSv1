# cbatch_15 visual findings

Investigation only. Contact sheets for D373 through D382 and D384 through D390 were opened. D383 is a byte-identical duplicate and has no contact folder. Blank last sheets D373 c03, D374 c03, D375 c02, D376 c03, D378 c02 remainder, D379 c02 remainder, D382 c02 remainder, D384 c01 remainder, D385 c01 remainder, D386 c01 remainder, D387 c02 remainder, D388 c02 remainder, D389 c02 remainder, D390 c01 remainder were opened. Full pages were reopened for exact dialog text: D370 p02/p03/p04, D373 p08, D374 p03/p07, D380 p05, D381 p02, D382 p02, D385 p02, D388 p03/p05, D389 p04/p05. D386 text extract is not plain text; the contact sheet was still opened and read. Live original and SmartPOS were not opened.

## D370 correction, exact dialogs
- Success p02: `Your license key was applied successfully. You may have to restart the application to use the newly activated functionality.` OK.
- p03 Work as Disconnected Client?: `This will clear all your local data and switch to Disconnected Mode. Do you want to continue?` Yes / No.
- p04 Work as Disconnected Client?: `Do you want to work as a Disconnected Client by clearing the local data?` `This will restart the application and synchronize your data with server.` `This may take a long time depending upon your database size and network speed.` `Do you want to continue?` Yes / No.
- Disconnected Terminal Sync: `Generating sync data file on Cloud Server, please wait... (5)`

## D373 How to do Pictorial Billing in HDPOS smart
- pages looked: 9/9
- topics: PICTORIAL_BILLING, BILLING
- Pictorial Billing tool strip from main screen. Window shows item name and image.
- Tool strip: Show Filters, Show Categories, Show Categories by level.
- Show Filters: category and user fields, check/uncheck. Refresh Filters unchecks all. Unselect All. Example Popcorn, Size Large, Flavors Butter.
- Show Categories uses category tree, single selection. Example order Category > Size > Flavors. Top flow of selection shown.
- Show Categories by level allows multiple selection. First only categories; next level after category select.
- Click image adds item to right grid Item Name, Qty, Total. Keep this window open to next bill checkbox. Total Records shown.
- Change buttons: Change Quantity F2, Change Price F3, Remove Item F4, Hold Invoice F6, Pick Held Invoice F7, Cancel Invoice F10.
- Pay Now, Save (F8).
- unread: none

## D374 How to do purchase return of many items with excel upload
- pages looked: 9/9
- topics: PURCHASE_RETURN, STOCK, SUPPLIER
- 2nd page Purchase Return. Purchase Return Manager. Create Purchase Returns Details.
- Purchase Return Details. Allow to return without GRN Number. Warehouse. Supplier. Create Template.
- Information: `Your start up Import data file is created as "C:\Users\HD111\Documents\HDPOS\ItemListForPurchaseReturnEntry.XLSX".` OK.
- Excel columns BARCODE, QUANTITY, RETURNFREEQUANTITY.
- Upload Items. Open excel. Items added to grid. Weighed item can open Get Weight: Code, Name, Enter Weight Kg, OK.
- Save. If pending supplier amount, Adjust Pending GRN window lists pending GRNs. Check GRN. OK. Save again. Purchase Return Manager shows entry.
- Grid columns include Return Paid Qty/Weight, Return Free Qty/Weight, Available Stock, Maximum Return Paid Qty/Weight, Maximum Return Free Qty/Weight. Save In Draft / Save & Print (F5) / Save (F8).
- unread: none

## D375 How to do Sales Return with Item Name
- pages looked: 6/6
- topics: SALES_RETURN
- Customer without invoice can return by barcode or item name.
- 1st page Sales Returns. Add New Sales Return. By Item Name.
- Select Item By Name: Barcode, Item Name, SearchCode, days filter, Sales Invoice List. Select invoice. OK.
- Invoice loads on New Sales Return. Accept / Accept & print.
- unread: none

## D376 How to do Sales Return without Invoice number
- pages looked: 9/9
- topics: SALES_RETURN, CUSTOMER, PAY_NOW
- Exchange without original bill: Sales Return without invoice, then new invoice.
- 1st page Sales Return. Add. Allow to Return Without Invoice.
- Scan barcode / item name / Search Code. Select customer. Issue Store Credit. Accept.
- Example Rs. 490 kept as Store Credit.
- New invoice for exchange item. Select customer. Pay Now. Store Credit tab. Remaining cash or other mode. Save.
- unread: none

## D377 How to do settings for additional printer in HDPOS smart
- pages looked: 4/4
- topics: SETTINGS, HARDWARE, PRINTER, KOT
- PDF title: How to do settings for additional receipt in HDPOS smart.
- Additional receipts with sales invoice or estimate. KOT before invoice in restaurant.
- 1st page Shop (BL). Edit Business Location. Additional Receipt Settings. Additional Receipt Printers.
- Additional Receipts Printer Manager. Add Printer.
- Add a new printer: Simple Name, Additional Receipt Printer, Additional Receipt Print Format, Number of Additional Receipts to Print, Print as Token, Print with Invoice, Print with Estimate, Print With Advance Booking. Create.
- HARDWARE_DEPENDENT for second physical printer. In-app printer list still counts.
- unread: none

## D378 How to do settings for different transactions for which SMS can be sent from HDPOSsmart
- pages looked: 7/7
- topics: SETTINGS, SMS, BUSINESS_LOCATION
- 1st page Shop (BL). Edit Business Location. SMS Setting.
- Each type has SMS Format, Copy SMS Format, SMS Copy To, send checkbox, Send Copy SMS.
- Types shown: Sales Invoice (SMS Invoice), Receive Payment, Estimate, Pay Supplier (SMS Pay Supplier Slip), New Customer (SMS To New Customer), Advance Booking, Cheque Management (SMS Cheque Details), New Appointment, Update Appointment, Cancel Appointment, Package (SMS Sell Package, SMS Package Utilization).
- unread: none

## D379 How to do settings for pole display or customer display in HDPOS smart
- pages looked: 6/6
- topics: HARDWARE, SETTINGS
- Only for VFD Pole Display users.
- 4th page Settings. Pole Display. Pole Display Setting.
- VFD used while selling enables other settings. Serial Port. Port Settings default Bits per Second 9600, Data Bits 8, Parity None, Stop Bits 1.
- Text Setting: Welcome Text, Thank you Text, Total Text, Balance Text, Wait after invoice complete Seconds.
- When Item is added: Template for First Line default [Name]. Names longer than 20 show last 20 unless [Name:Width=20]. Template for Second Line default [Price:FormatString=SysCurrency], discount uses price after discount.
- Measured item first line same [Name] rule. Second line default [TotalAmount:FormatString=SysCurrency] ([Price:FormatString=SysCurrency] / [MeasuringUnit]).
- Apply. HARDWARE_DEPENDENT.
- unread: none

## D380 How to do settings for search with stock on the main screen
- pages looked: 8/8
- topics: SETTINGS, BILLING, STOCK
- PDF title: How to do settings for exact match search with stock on the main screen?
- 4th page Settings. Invoice. Invoice Settings. Search with Stock Settings.
- Search with Stock on main screen searches item and stock. Item Selection window.
- Default grid columns: Category Name, Name, Barcode, Total Quantity, Sales Price, Item User Fields.
- Fields to Display in Columns: Category, Barcode, Searchcode, Name, Stock, Sales Price, MRP, ItemLocation, User Fields.
- Fields to Search: Category, Barcode, Barcode Exact Match, Searchcode, Searchcode Exact Match, Name, ItemLocation, User Fields.
- Show Zero Item Stock. Save(F8). Invoice Settings Apply.
- Exact Match shows only that search code. Unchecked shows items containing the letters. Name or barcode also works.
- unread: none

## D381 How to do settings of code format when disconnected mode is used
- pages looked: 4/4
- topics: CS_SYNC, CASH_REGISTER, SETTINGS
- Multiple cash registers in same business location need unique Cash Register Prefix.
- 1st page Cash Register. Add Cash Register. Add New Cash Register: Business Location, Cash Register Number, Cash Register Name, Cash Register Prefix, For Login, Is Main Cash Register, Is Adjustment Cash Register. Create.
- 4th page Settings. Code Format. Change format for Invoice, Invoice Reference No, Estimate, Customer, Loyalty Points, Customer Receipt, Sales Return, Advance Booking, FA Transaction Document, Bank Payment, Sold Package.
- Example Invoice: Select Type, Current Code Format, Business Location, Prefix Template CASHREGISTER, Document Prefix, Minimum Code Length, Code Start Number, Sample Barcode Format. Apply.
- Repeat for other types and each business location.
- unread: none

## D382 How to do settings to send email and SMS of appointment to customer and employee
- pages looked: 6/6
- topics: APPOINTMENTS, SETTINGS, EMAIL, SMS
- Appointment add/edit/cancel can Email and SMS employee and Customer/Supplier. Store email and mobile on employee, customer, supplier.
- 3rd page Email Templates. Add New Email Template.
- Add New Email Template: Name, Is Active, Type New Appointment, Subject `Appointment [AppointmentAction] - [Appointment Title]`, Attachment Name `Appointment - [Appointment Title]-[Appointment.Action].pdf`, PDF Document Report, Body tokens [ReceiverName], [AppointmentAction], [Appointment Title], [BusinessLocation], [BusinessLocationAddress1], [BusinessLocationAddress2]. Create.
- Same for Updated and Cancelled Appointments.
- 4th page Email Settings. Appointment Email. Edit Email Settings. Update. Appointment screen checkbox sends Email.
- 4th page Settings. SMS Settings. SMS Device or SMS Gateway. Apply.
- 1st page Shop (BL). Edit Business Location SMS Setting for New Appointment, Update Appointment, Cancel Appointment. Appointment checkbox sends SMS.
- unread: none

## D384 How to do settings to show item images on main screen
- pages looked: 2/2
- topics: SETTINGS, BILLING, SALES_RETURN
- System Settings. Invoice Settings. Show Item Images in Main Invoice Screen. Apply.
- Main screen item grid shows image with name, barcode, sales price, quantity.
- Same image shows on sales return when checkbox checked.
- unread: none

## D385 How to do Stock Correction in HDPOS smart
- pages looked: 2/2
- topics: STOCK
- 1st page Manage Stock. Select warehouse. Stock Correction.
- Confirmation: `Do you want to specify correct stock for selected Item(s)?` Yes / No. This tutorial clicks No to open full Stock Correction.
- Stock Correction: Select Business Location, Barcode/Item Name/Search Code, Warehouse, Stock Correction Warehouse, System Stock, Actual Stock, Missing Stock = System Stock - Actual Stock. Change Quantity. Remove All Items. Remove Item. Save.
- Stock corrected to Actual Stock values. Negative system stock still shown.
- unread: none

## D386 How to do stock correction of an item
- pages looked: 1/1
- topics: STOCK
- text_status: CUSTOM_FONT or binary extract. Visual contact readable.
- Set-Up Manage Stock. Select warehouse. Select item. Stock Correction.
- Confirmation message. Click Yes for selected item. No if correcting all items.
- Enter Actual Stock. Save or Save & Print.
- unread: none

## D387 How to do Stock Correction of Batch Items
- pages looked: 7/7
- topics: STOCK, BATCH
- Set-Up Manage Stock. Select batch item. Stock Correction.
- Confirmation `Do you want to specify correct stock for selected Item(s)?` Yes.
- Actual Stock. Select Item With Batch: Item Name, Barcode, Batch Number, Expiry Date, Actual Stock, Location Stock, Total Quantity. OK.
- Corrected By employee. Save. Transfer Stock 1st page shows stock correction document.
- unread: none

## D388 How to do stock correction through excel upload
- pages looked: 6/6
- topics: STOCK
- 1st page Stock. Manage Stock. Godown. Stock Correction. Confirmation. Click No.
- Stock Correction Godown. Create Excel Template.
- Information: `Your start up Import data file is created as "C:\Documents and Settings\Admin\My Documents\HDPOS\ItemListForStockCorrection.XLS".` OK.
- Excel columns BARCODE, NAME, SEARCHCODE, ACTUALSTOCK. Any one of barcode/name/searchcode plus ACTUALSTOCK.
- Import Items. Open file. Processing Excel File: `Done processing Excel file.` Line log example `LineNo: 8 Item with barcode "T00007" was added successfully.` Close.
- SYSTEM STOCK, ACTUAL STOCK, MISSING STOCK. Save. Stock corrected.
- unread: none

## D389 How to do synchronization setting of code format for disconnected mode in HDPOS
- pages looked: 6/6
- topics: CS_SYNC, CASH_REGISTER, SETTINGS
- Disconnected billing needs unique document numbers per terminal.
- Documents that auto-update: Invoice, Invoice Reference No, Estimate, Customer, Loyalty Points, Customer Receipt, Sales Return, Advance Booking, FA Transaction Document, Bank Payment, Sold Package.
- Set-Up. Settings. General. Adjust Cash register Prefixes and Document Number formats for working in Disconnected Terminal mode. Available on Client-Server with Synchronization service.
- Cash Register Prefixes for Disconnected Terminal Mode. Grid: Business Location, Cash Register Number, Cash Register Name, Current Prefix, New Prefix. Unique prefix. OK.
- Confirm: `Based on your Cash Register prefixes the document number formats for all document that get created in the disconnected mode will be modified.` `It is possible that invoice number will begin again from number 1.` `Do you want to continue?` Yes / No.
- Confirm: `Since you are making impactful changes to your database, It is required that you take the backup of your database now.` `Do you want to continue?` Yes / No.
- Save Database backup file as *.bak. Success: `Database is backed up successfully.` OK.
- Restart. Invoice numbering starts from 1 for selected prefix. Example Hyp-IMD0001. Each cash register numbering differs by prefix.
- unread: none

## D390 How to do system email setting in HDPOS smart
- pages looked: 3/3
- topics: SETTINGS, EMAIL
- 4th page Settings. EMAIL SETTINGS. Email Manager Setting. System Email. Edit email setting.
- Edit email settings: User Name, Email Address, User Name logon, Password, Using Gmail Account or Using Other Account. Update.
- unread: none
