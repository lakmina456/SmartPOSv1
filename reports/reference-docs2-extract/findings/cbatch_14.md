# cbatch_14 visual findings

Investigation only. Contact sheets for D356 through D368 and D370 through D372 were opened. D369 is a byte-identical duplicate and has no contact folder. Blank last sheets D359 c03, D360 c03, D361 c03, D362 c03, D363 c04, D365 c03, D370 c02, D371 c02, D372 c02 were opened. Full pages were reopened for exact dialog text: D356 p03/p06, D357 p04/p05/p06/p07/p11, D358 p04, D362 p04, D364 p03, D367 p04/p05, D368 p02, D370 p03/p04, D372 p04/p05. Live original and SmartPOS were not opened.

## D356 How to do bulk upload of item’s reorder quantity
- pages looked: 7/7
- topics: STOCK, ITEM
- 2nd page Reorder Manager. Reorder Management. Business Location and godown on the left. Export Assign Reorder Quantity. Save excel.
- Success: `"Item Reorder List" was saved successfully as "...ItemReorderList.xlsx".` OK.
- Excel columns Minimum Quantity, Maximum Quantity, Reorder Quantity, Minimum Quantity Required for Web Shop.
- Item Minimum Quantity: if stock is lesser, item shows on stock screen when Show only items to be reordered is selected. Blank minimum is zero.
- Item Maximum Quantity: reorder should at least have stock equal to Item Maximum Quantity.
- Item Reorder Quantity: quantity to reorder when stock reached minimum. If Reorder quantity blank and Maximum set, reorder qty is Current stock quantity in godown – Item Maximum Quantity. If no Minimum specified and Maximum specified, Maximum is taken as Reorder quantity.
- eShop Minimum Quantity: stock that must be available for the item to display in eShop. Example text says if eShop quantity is set 10 and stock is less than 5 the item will not be displayed.
- Import Assign Reorder Quantity. Backup warning. Import Data for Reorder Level. Select Godown. Select File. Start Import. Note: This import will not change item name and barcode. Line log: `Line No: 62 Reorder Quantity of Item: "..." added successfully`. Footer: Import of "..." is completed successfully.
- unread: none

## D357 How to do Close Database in HDPOS smart
- pages looked: 12/12
- topics: SETTINGS, ACCOUNTS_FA, STOCK
- Close Database is not financial year closing. Opening balances for Profit & loss and Balance Sheet accounts are added. Closing stock of previous database becomes opening stock of new database.
- 4th page Databases. Close Current Database. Close Current Database Form. Closing Date today or any previous date. Name of Closed Database. Description. Bring Documents or Do Not Bring Documents.
- Bring Documents Information: `Following pending documents will be brought from current database into new database:` Sales Invoices, Pending Advance Booking, Held Stock Transfer, Held Received Item Entries, Received Item Entries. `NOTE: Bring these documents into new database will take additional time in completing database close procedure.` OK.
- Do Not Bring Documents Information: `NOTE:` `1. You will not be able to make payments against pending Received Item Entries which were made before closing date.` `2. You will not be able to receive payments against pending Sales Invoices which were made before closing date.` `3. You will not be able to make any Invoice against Advance Booking Documents which were made before closing date.` OK.
- Apply. Back-Up Is Required: `This functionality makes bulk changes to your data.` `We required that you must back up your database before closing it. Do you want to back up your database now?` Yes / No. Note: Clicking on NO will abort the process.
- Save Database backup file as. Database backup in progress: `Trying to back up the database, please wait...` Success: `Database is backed up successfully.` OK. Database Closing: `Closing Database. Please wait...` Success: `Database has closed successfully. Application will restart.` OK.
- After restart, documents before closing date are hidden. Documents after closing date remain. 2nd page Financial Transactions shows OpeningBalance rows. 2nd page Stock transactions shows opening stock.
- Bring Documents keeps pending Sales Invoice, Received Item entry, Purchase Order, Appointments, Advance Bookings, Customer Receipts & Customer Items, Supplier Credit Note. Document numbers may NOT start from 1.
- Do Not Bring Documents: no documents available; document numbers reset to 1.
- Switch to selected Database. Allow to make changes in the selected database. Switch Database warning: `If you make changes in a closed database, the closing balances of closed database will not match the opening balances in the current database.` `Please be careful and switch back to current database before performing regular operations like billing. You will not be warned again.` OK / Cancel.
- If Allow to make changes checked, Warning repeats that text. OK. Please wait: `Switching to selected database. Please wait...` Information: `You have successfully switched to the selected database. Please DO NOT RESTART your application. If you restart your application, you will go back to the primary database.` OK.
- Switch to current Database. Closed database name shows next to the product icon.
- unread: none

## D358 How to do container stock transfer from one warehouse to another warehouse in HDPOS smart
- pages looked: 4/4
- topics: STOCK, HARDWARE
- 4th page Settings. General. Advance Functionalities. Use Container Stock Transfer. Apply.
- 1st page Stock Transfer. Add Container Stock Transfer. Warehouse To Warehouse Container Stock Transfer.
- From Warehouse, To Warehouse, Received By. Item must have Is Measured at the time of sale and Weighing scale used while Selling.
- Get Weight with Container. Select Container. Sequence Number. Code. Name. Gross Weight. Container Weight auto. Net Weight = Gross Weight - Container Weight. Print Sequence Number and Save / Save.
- Sticker: item name, barcode, Tray Number, sequence number, barcode image. Grid columns include Available Quantity, Container Name, Container Number. Save & Print (F5) / Save (F8).
- HARDWARE_DEPENDENT for live weighing scale. In-app weight dialog still counts.
- unread: none

## D359 How to do data entry in HDPOS smart in Hindi language
- pages looked: 9/9
- topics: SETTINGS, ITEM, OUT_OF_APP_SCOPE for OS font install
- Hindi data entry uses Windows regional font and language bar. Install steps are OS, not in-app.
- In-app: Item Manager, Add Item, enter item name in Hindi, Create. Same for Category Name, Supplier name, Customer Name. Then bill using that item name.
- unread: none

## D360 How to do data entry in HDPOS smart in Marathi language
- pages looked: 9/9
- topics: SETTINGS, ITEM, OUT_OF_APP_SCOPE for OS font install
- Same flow as D359 with Marathi. Item Manager Create. Billing shows Marathi item name.
- unread: none

## D361 How to do data entry in HDPOS smart in Tamil language
- pages looked: 9/9
- topics: SETTINGS, ITEM, OUT_OF_APP_SCOPE for OS font install
- Same flow as D359 with Tamil. Item Manager Create. Billing shows Tamil item name.
- unread: none

## D362 How to do email settings for different transactions in HDPOS smart
- pages looked: 10/10
- topics: SETTINGS, BUSINESS_LOCATION
- 1st page Business Locations. Edit Business Location. Document Settings email settings `...`. Manage Email Setting.
- Mail types Total Records 13: Advance Booking Email, Appointment Email, Cheque Email, Coupon Email, Customer Item Email, Estimate Invoice Email, Package Utilization Email, Pay Supplier Email, PO Email, Receive Payment Email, Sales Invoice Email, Sell Package Email, Supplier Credit Note.
- Edit Email Settings. Your Name, Email Address, User Name, Password, Email Cc, Email Bcc. Using Gmail Account or Using Other Account. Other Account: Outgoing mail server (SMTP), This server requires an encrypted connection, Outgoing server port number. Update. Cancel.
- Copy Email Setting then Paste Email Setting onto another Mail Type.
- unread: none

## D363 How to do excel upload of complete item details
- pages looked: 13/13
- topics: ITEM, SETTINGS
- 1st page Items. Upload Items. Warning backup. Success: `Database is backed up successfully.` Import Data for Items. Excel icon. Item Template Wizard. Complete Item Template. OK.
- Information path of created template. Mandatory Category, Barcode (auto if blank), Item Name. Item Image and Category Image columns need full path with extension.
- Start Import. Import completed successfully. Show Images. Show Picture View. Pictorial Billing Show Categories shows category and item images.
- unread: none

## D364 How to do excel upload of price list in HDPOSsmart
- pages looked: 7/7
- topics: PRICE_LIST
- 3rd page Price List. Add Price List. Enter Price List Name. OK. Export Item Price List. Save As.
- Success: `"Item Price List" was saved successfully as "...Price List.xlsx".` OK.
- Excel columns BARCODE, NAME, SALESPRICE, MRP, DEFAULT, CATEGORY, SEARCH, UOM.
- Upload Item Price List. Import Data for Price List. Start Import. Completed successfully. Manage Price List shows new Sales Price and MRP.
- unread: none

## D365 How to do excel upload of Suppliers into HDPOS smart
- pages looked: 9/9
- topics: SUPPLIER
- 1st page Supplier. Upload Suppliers. Backup warning. Success Database is backed up successfully. Import data for Suppliers. Excel template. Mandatory First Name. Blank Supplier Code auto-generated. Start Import. Completed successfully. Manage Supplier shows uploaded suppliers.
- unread: none

## D366 How to do file settings to save sales invoice and sales return documents as file in HDPOS Smart
- pages looked: 8/8
- topics: SETTINGS, SALES_INVOICE, SALES_RETURN
- By default sale invoice saved as pdf if format type not mentioned. Also xml.
- 1st page Business Location. Edit Business Location. File Setting. Save Invoice as File. Invoice Report Format. File Path Template.
- Example `C:\InvoiceFile\Invoice[InvNumber]`. [InvNumber] auto populated. xml: `C:\InvoiceFile\Invoice[InvNumber].xml`. Same for sales return. Update (F8).
- Pay Now. Save or Save & Print Invoice. File saved at the path. Example `InvoiceHyp-INV00013`.
- unread: none

## D367 How to do Financial Account Settings
- pages looked: 6/6
- topics: ACCOUNTS_FA, SETTINGS
- 4th page Settings. FA Settings. Financial Account Settings. Note: settings apply to all business locations.
- Defaults: Purchase Account Purchase A/c debit. Sales Account Sales A/c credit. Purchase Return Purchase A/c debit. Sales Return Sales A/c credit. Exchange Purchase A/c debit.
- Change. Confirm: `Are you sure, you want to change 'FA'?` Yes / No. Manage Financial Account. Select account. OK.
- unread: none

## D368 How to do Loading Document settings in HDPOS smart
- pages looked: 4/4
- topics: SETTINGS, DELIVERY, STOCK
- 4th page Settings. General. Advance Functionalities. Use Loading Document. Apply.
- Restart?: `Use Loading Document setting will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- After restart, 5th page Set-Up shows Material Loading.
- Loading Document tab: Loading Sequence Print Setting Report format and printer for container sequence. Tray Setting: Do not show used container in container stock transfer. Apply.
- Note: machine (Client) dependent.
- unread: none

## D370 How to do Offline Setting in HDPOS smart-CS(Client Server)
- pages looked: 5/5
- topics: CS_SYNC, INSTALL_LICENSE
- Additional Licenses. Enter HDPOS Synchronization Service key. Apply. Success: `Your license key was applied successfully. You may have to restart the application to use the newly activated functionality.` OK. Restart.
- New buttons after online license: Sync data to Server, Advance Disconnected Sync, Work as Disconnected Client, Reset local data and Switch to Disconnected Mode.
- Reset local data warning and Work as Disconnected Client confirmations, both Yes. Disconnected Terminal Sync: `Generating sync data file on Cloud Server, please wait... (5)`. App opens in Disconnected mode.
- In disconnected mode apply the client Synchronization Service key. After restart: Sync data to Server, Advance Disconnected Sync, Work as Online Client.
- unread: none

## D371 How to do partial sales return and issue store credit for balance amount
- pages looked: 8/8 plus blank page 8 remainder
- topics: SALES_RETURN, CUSTOMER, PAY_NOW
- Make invoice. Pay Now. Add all Pending Amount. Save. Unpaid invoice.
- 1st page Sales Return. Add New Sales Return. Warehouse. Invoice Number. Select few items. Customer link shows Store Credit Balance zero. Issue Store Credit. Accept (F8).
- Return saved. Balance saved as customer Store Credit. Customer link on main screen shows Store Credit Balance.
- unread: none

## D372 How to do password authentication for a request sent by your employee
- pages looked: 5/5
- topics: EMPLOYEE, SETTINGS, HELP
- Employees. Add/Edit Employee. Login ID and Password. Can Approve Access Request via SMS. Mobile number. Create/Update.
- Access Rights. Password section. Create New Password. Password Name. Password and Re-Type Password masked. Save Password in File writes `.pwd`. OK.
- Drag functionality onto password, example POSMain – Set Up. Restart required.
- Password popup: enter password OK, Read From File, or Request for Approval.
- Create Access Request via SMS. Send SMS request to only employees with Can Approve Access Request via SMS. Functionality Name. Note. Send SMS from Device. OK.
- Waiting For Approval: `Please wait while the Approver approves OR rejects this request.` Cancel.
- SMS text: `[Logged in User Name] is requesting to access [Functionality Name]. Reply [SMSCode] Y to Approve or [SMSCode] N to Deny`. Example `Reply 5490Y to Approve or 5490N to Deny`. SMSCode is four digits. N deny popup. Password module lists requests.
- unread: none
