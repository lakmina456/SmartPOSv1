# cbatch_06 visual findings

Investigation only. Every contact sheet in cbatch_06 was opened. Blank last contact sheets for D164, D170 and D172 were confirmed against the full page render. Live original and SmartPOS were not opened.

## D147 How to assign same sales price to multiple Items
- pages looked: 7/7
- topics: ITEM, PRICE_LIST
- Set-Up, Items, Assign Sales Price to Multiple Items.
- Assign Sales Price To Multiple Items. Search by Item Name, Barcode or Search Code. Columns Item code, Barcode, Item Name, Items Sales Price, Item MRP.
- Enter sales price, Assign Sales Price To All Items In List, OK (F8) / Cancel.
- Confirmation: `Click on OK. Observe that the sales price of the selected items has been changed.`
- Manage Items grid shows updated Item Sales Price.
- unread: none

## D148 How to auto backup database in Stand Alone Application
- pages looked: 2/2
- topics: SETTINGS
- Set-Up, 4th page Settings, System settings, BACKUP.
- Backup Setting. Check `Backup on Application is Close`. Number of Backups to Keep, default 10. Backup Folder path, Change. Apply / Cancel.
- On close: message box `Database backup in progress` and `Trying to backup the database, please wait...`
- Backup file on the Backup Folder. Saved backup files text.
- unread: none

## D149 How to auto calculate the sales price based on purchase price using sales price markup
- pages looked: 4/4
- topics: ITEM, SETTINGS
- Settings, General. Item Definition tab. Under Item Attribute check `Default Sales Price Markup`. Enter markup percentage. Apply.
- Set-Up Items, Add New Item. Enter category, last purchase unit price. Sales price is calculated from the markup and updated. Create.
- unread: none

## D150 How to auto save database back up of HDPOS smart client in disconnected mode
- pages looked: 4/4
- topics: CS_SYNC, SETTINGS
- Online Mode store. Set-Up 4th page Settings, System Settings, BACKUP.
- Backup Setting: Backup on Application is Close, Backup on Close in Disconnected Mode, Number of Backups to Keep 10, Backup Folder, Change, Apply.
- Note: Backup on Close in Disconnected Mode checked ON means every time the application is closed in disconnected mode the database will be backed up.
- Note: checkbox is ON, offline database will get backed up even if customer is cloud customer. Setting is computer id specific.
- Main screen `Work as Disconnected Client`. Confirm title `Work as Disconnected Client?` text `Do you want to work as a Disconnected Client?` and `This will restart the application and synchronize your data with server. This may take a long time depending upon your database size and network speed.` Yes / No.
- Close application. Message box shows backup in progress. Backup file example `HDPOSsmartV2.2025.12.09.01.58.59 - Offline.Bak` in the word Offline backup folder.
- unread: none

## D151 How to backup database from command prompt
- pages looked: 2/2
- topics: INSTALL_LICENSE, OUT_OF_APP_SCOPE
- OS Start, Command Prompt, sqlcmd, BACKUP DATABASE to disk. Pure OS/SQL steps. In-app backup is covered by D148/D150.
- unread: none

## D152 How to break an invoice item in HDPOS smart
- pages looked: 13/13
- topics: BOM_MAKE, MAIN_BILLING, STOCK, GRN_PURCHASE
- Set-Up Items, Add Item. Main Item Details: Has BOM. BOM Management lists BOM item and Quantity. Create.
- GRN: ADD GRN, Supplier, Main item Earrings Box quantity, Save.
- Manage Stock 1st page: Jewelry Box increased, Earrings Box stock unchanged by GRN of the jewelry box.
- Main Screen, Manage Stock, Break Invoice Item, Break. Break Invoice Item window: Invoice Item Jewelry Box, Uncheck checkbox of item which you don't want in main item, OK / Cancel.
- Change Quantity F2 if needed. Pay Now.
- Manage Stock: Earrings Box reduced by 1 and Jewelry Box increased by 1.
- unread: none

## D153 How to buy an item as a pack and sell it as a pack or individual piece
- pages looked: 6/6
- topics: BOM_MAKE, ITEM, MAIN_BILLING, GRN_PURCHASE
- Two items: Pen (packet of 5) and Reynolds Pen. Make / break item is a packet of 5; normal item is individual pen. Define Is Auto Make and Is Auto Break.
- Reynolds Pen: Is Auto Break. Pen packet: Is Auto Make and Is Auto Break.
- BOM Management for Pen: BOM item Reynolds Pen, quantity 5. Update.
- GRN either packet of 5 or 5 individual pens.
- Main invoice: quantity 1 completes sale of pack of 5 pens. Stock of Pen reduced by 1, stock of Reynolds Pen reduced by 5. If stock of BOM item is not available, a negative stock warning message will be displayed.
- unread: none

## D154 How to cancel a package
- pages looked: 3/3
- topics: PACKAGE, SETUP_HUB
- Set-Up 5th page, Packages. Manage Package Definition, Manage Sold Packages.
- Sold Packages Manager, select package, Cancel.
- Information: `Selected "Sold Package" has not valid status. Currently we only support cancellation of sold package that have status "Issued".` OK.
- Issued package: Confirm `Are you sure to cancel selected sold package?` Yes / No.
- Status becomes Cancelled.
- unread: none

## D155 How to cancel issued gift card by deleting the invoice
- pages looked: 9/9
- topics: GIFT_CARD, SALES_INVOICE, PAY_NOW
- Add Item, check Gift Card. Gift Card Value field displayed beside R. Enter Sales Price same as Gift Card Value. MRP also. Create.
- Main screen, gift card item, Express Pay. Gift Card Number screen. Get Code. Save & Print.
- Pay Now Returnable Amount: Cash selected. Received Amount 480.00. Quick Details. Save.
- Set-Up Sales Invoices, select invoice, Delete Invoice.
- Confirm: `Are you sure, you want to delete selected sales invoice?` Yes / No.
- Information: `Invoice Number "Hvp-INV00019" deleted Successfully.` OK.
- 3rd page Manage Gift Card: gift card associated with the deleted sales invoice also got deleted.
- unread: none

## D156 How to cancel issued gift card by Sales Return
- pages looked: 8/8
- topics: GIFT_CARD, SALES_RETURN, PAY_NOW
- Same gift card create and issue flow as D155.
- Pay Now, amount paid. Sales Return, Add New Sales Return. Select invoice number, Add All Items From Invoice, Select Return Cash, Accept.
- Confirm: `Are you sure, you want to return invoice amount by cash?` Yes / No.
- Information: `Customer Refundable Amount is "450".` OK.
- 3rd page Manage Gift Card: Gift Card Status is cancelled.
- unread: none

## D157 How to change BOM(raw material) quantity at the time of manual make
- pages looked: 4/4
- topics: BOM_MAKE
- CUSTOM_FONT extract; rendered pages are readable.
- Set-Up 2nd page, Make & Break, Make & Break, Add New Make.
- Item Name, Total Quantity. Change Quantity F2. Change Item Quantity window: Item Name LEVEL-1, Barcode, Total Quantity To Make, Quantity, Specify Batch For Selected Child Item, Apply / Cancel. OK.
- unread: none

## D158 How to change Business location in HDPOS
- pages looked: 2/2
- topics: MAIN_BILLING
- Main screen Change Business Location toolbar button.
- Select Business Location and Cash Register. Select Location and Select Cash Register. Address shown. Note down arrow keys. OK / Cancel.
- Header observes Business location and Cash register changed.
- unread: none

## D159 How to change Cash Register in HDPOS smart from the main screen
- pages looked: 3/3
- topics: CASH_REGISTER, MAIN_BILLING
- Set-Up 1st page Cash Registers. Cash Register Manager.
- Main screen Cash Register header label. Select cash register from popup. Header cash register changes.
- unread: none

## D160 How to change currency and number format
- pages looked: 4/4
- topics: SETTINGS
- Set-Up 4th page Settings, Currency.
- Currency Setting. Number Format: Number of Decimal Places. Unit Price Format: Number of Decimal Places in Unit Price. Sample.
- Currency: Currency Symbol with Normal Font INR. Symbol Position Left / Right. Sample.
- Currency Symbol with Specialised Font. Change Font. Note specialised font must first be installed on the computer.
- Apply / Cancel.
- unread: none

## D161 How to change Customer of an existing invoice
- pages looked: 3/3
- topics: SALES_INVOICE, CUSTOMER
- Set-Up, Sales Invoices. Select invoice, Change Customer.
- Change Invoice Customer. Invoice No, Customer. OK / Cancel.
- Note: loyalty transaction of previously selected customer is reversed and appropriate loyalty points are awarded for the newly selected customer if applicable. Newly selected customer was eligible for an offer or an additional discount by way of pricelist, same is not applied while changing the customer. Customer can also be changed from View Sales Invoice screen.
- unread: none

## D162 How To change Idle Logout Time For HDPOS Smart
- pages looked: 3/3
- topics: SETTINGS
- 4th page Settings, GENERAL tab, General Setting.
- `Idle time for Logout in` minutes. Increase and decrease arrows. Apply. Apply button after changes.
- unread: none

## D164 How to change item price using Enter key while billing
- pages looked: 5/5 (page 5 blank)
- topics: MAIN_BILLING, SETTINGS
- 4th page Settings, Invoice. Check `Change Price On Enter Key`. Apply. Go back to billing. Select item, F5. Change Price window. Enter new price. Apply Change Permanently. Change.
- unread: none

## D165 How to change Language in case I want to enter item name in regional language
- pages looked: 5/5
- topics: ITEM, SETTINGS
- OS Hindi Indic font download and Windows language bar is OUT_OF_APP_SCOPE except the in-app result.
- Set-Up, 1st page, Items, Add New Item. Add New Item screen, enter item name in Hindi. Create.
- Fill Category Name, Supplier Name, Customer Name in Regional Language.
- unread: none

## D166 How to change price for bulk items
- pages looked: 7/7
- topics: ITEM
- Set-Up 1st page Items, Manage Items, Change Price, Change Price Manager, Add Change Price.
- Create Excel Template for Change Price. Information that the excel template file is created, OK.
- Excel columns BARCODE, MRP, SALESPRICE, PURCHASENEWPRICE. Fill details. Change Price Document, Upload Item for Change Price. Open excel. Processing Excel file. Confirmation Close.
- Only change New Effective Purchase Price, New Sales Price, MRP, Sales Price Markup Percent and Sales Price Margin Percent.
- Save & Print. All new prices updated.
- unread: none

## D167 How to change prices for multiple items at once
- pages looked: 7/7
- topics: ITEM
- Same Change Price Manager path as D166.
- Note: all columns that can be edited are shown in Blue. Sales price, Sale price and MRP of all items can be edited. Purchase Price, Sales price and MRP can be edited to give new values.
- Create Excel Template for Change Price. Upload. Processing Excel File. Save. Change Price Manager document list.
- unread: none

## D168 How to change sales executive in a sales invoice (without editing sales invoice)
- pages looked: 6/6
- topics: SALES_INVOICE, EMPLOYEE, PAY_NOW
- Pay Now, assign item level and invoice level sales executives, Save Invoice.
- Set-Up Sales Invoices, View Invoice. Change Sales Executive.
- Change Sales Executive: Invoice No, Sales Executive. OK / Cancel.
- Sales Invoice Details Sales Commission section calculates commission percent for the selected employee.
- unread: none

## D169 How to change sales invoice date and number
- pages looked: 4/4
- topics: SALES_INVOICE, MAIN_BILLING
- Main screen Invoice # link. Edit Document Number And Date. Prefix, Number, Change Number, Change Date, OK / Cancel.
- Change Number checkbox. Change Date checkbox and calendar. Remember this change checkbox.
- Confirm: `Warning for "SalesInvoice" Sequence break: There is another SalesInvoice "HD1-000021" already present on Date "17/12/2015 01:19 PM". Do you want to Continue to make Invoice "HD1-000020" on date "16/12/2015 02:28 PM"?` Yes / No.
- Changed date shown on main screen. Add items, Express Pay. Edited date stays until the sale.
- Note: change in Date and Number is remembered only for the documents that are generated from the main screen of HDPOSsmart, such as Sales Invoice, Estimate and Advance Booking.
- unread: none

## D170 How to change sales price of an item permanently from billing screen
- pages looked: 5/5 (page 5 blank)
- topics: MAIN_BILLING, ITEM
- Add item. Change Price tool strip or F3. Change Price: Old MRP, New Base Price, New Price With Tax, Price Change Reason. New sales price must not be more than MRP.
- Apply Change Permanently. Change. Pay Now Save. Item Manager shows updated sales price.
- Note: if there is any price list attached with this item, the changed price will also get reflected in the price list.
- unread: none

## D171 How to change sales tax for multiple items for running invoice
- pages looked: 3/3
- topics: TAX, MAIN_BILLING
- Tool Strip Button Green. Manage Tool Strip Button. Change Sales Tax from UP side to Apply Button. Save.
- Select items or products. CTRL for multiple items. Change Sales Tax. Invoice Tax Manager. Select the desired Tax. Apply To Selected Items.
- Note: Apply To Complete Sales Invoice applies the New Tax to every item. Remove Tax.
- Tax applied to items changed.
- unread: none

## D172 How to change sales tax of an item while making a sales return
- pages looked: 5/5 (page 5 blank)
- topics: SALES_RETURN, TAX
- Set-Up 1st page Sales Return. Sales Return Manager, Add New Sales Return. Select item. Change Sales Tax Return. Tax Manager, select tax, OK. Accept.
- unread: none

## D173 How to change the business location from billing screen
- pages looked: 1/1
- topics: MAIN_BILLING
- CUSTOM_FONT; rendered page readable text only.
- Change Business Location from tool strip. Select the Business Location and cash register. OK.
- unread: none

## D174 How to change the cash register from billing screen
- pages looked: 1/1
- topics: CASH_REGISTER, MAIN_BILLING
- CUSTOM_FONT; rendered page readable text only.
- Change Cash Register tool strip. Select cash register and OK. OR click the cash register label in the header and select the cash register.
- unread: none

## D175 How to change the category of existing item one by one
- pages looked: 1/1
- topics: ITEM, CATEGORY
- CUSTOM_FONT; rendered page readable text only.
- Set-Up Items. Select item, Edit Item. Change the category and Update.
- unread: none
