# cbatch_10 visual findings

Investigation only. Every contact sheet listed in paths_cbatch_10.txt was opened, including blank D290 c02. D274 page 9 and D288 page 2 were reopened as full pages for exact Confirm and Information text. Live original and SmartPOS were not opened. D268 is a byte-identical duplicate of D269 and was not re-rendered.

## D264 How to create additional company in HDPOS smart
- pages looked: 3/3
- topics: SETUP_HUB, ACCOUNTS_FA
- Main screen Set-Up. 4th page Company module. Manage Company. Add Company.
- Add New Company: Company Name, TIN Number, Alternate Company Name, TAN Number, PAN Number, GST Certificate Number, Excise Duty Number, Contact Detail (Address Line 1, Address Line 2, City, State, Country, Pin, Phn, Mobile Number, Fax Number, E-Mail, Website), Company Logo. Clean Image / Cancel.
- Note: an additional company is created; its business location should also be created. When a Business Location is created, a cash register and its associated warehouse will be created.
- unread: none

## D265 How to create advance booking document
- pages looked: 10/10
- topics: ADVANCE_BOOKING, SETTINGS, PAY_NOW, MAIN_BILLING, ACCOUNTS_FA
- Set-Up. 4th page Settings. System Setting. General. Enable Advance Booking Management. Apply.
- Note: By default Advance Booking is disabled. When Enable Advance Booking Management is checked and saved, the Advance Booking button on the main screen tool strip is enabled.
- Main billing Pay Now. Pay Now window. Save Booking.
- Advance Booking Delivery Details: Delivery Mode, Deliver By Date. Calendar. OK / Cancel.
- Note: When you save a booking no stock is reduced only an FA Entry gets created where FA gets a credit and the selected mode of payment (Petty cash A/C, Credit card A/C etc) gets a Debit.
- Delivery Mode lookup. Manage Delivery Mode. Add Delivery Mode. Delivery Mode Add window. OK after adding. Mode screen Cancel.
- Set-Up 5th page Advance Booking. Manage Advance Booking.
- Note: You can also click on Advance Booking tool strip button on main screen to see the above entry of Advance Booking. By default, you cannot see this button on main screen tool strip.
- Manage Tool Strip Button. Available Buttons: Advance Booking. Move to main tool strip. Apply (F8). Cancel.
- unread: none

## D266 How to create an additional business location in HDPOS
- pages looked: 2/2
- topics: SETUP_HUB
- Business Location. Manage Business Location. Add Business Location.
- Add New Business Location screen. Enter required details. Create.
- Note: When an additional company is created, its business location also should be created. When a Business Location is created, a cash register and its associated warehouse will be created.
- unread: none

## D267 How to create an employee
- pages looked: 1/1
- topics: EMPLOYEE, SETUP_HUB
- CUSTOM_FONT / LOW_TEXT; rendered page readable. 0 screenshots.
- Set-Up Employees. Add Employee. Enter required details. Save (F8).
- unread: none

## D268 How to create an estimate invoice in HDPOSsmart (1)
- duplicate_of: D269
- read status: DUPLICATE_SKIP_RENDER

## D269 How to create an estimate invoice in HDPOSsmart
- pages looked: 3/3
- topics: ESTIMATE, MAIN_BILLING, SETUP_HUB
- Main Invoice screen. Select items. Click Estimate.
- Save & Print Estimate to save the estimate and get a print of it.
- Set-Up Manage Estimate. Saved estimate listed with details.
- unread: none

## D270 How to create an Exchange Document with Zero Grand Total
- pages looked: 4/4
- topics: PURCHASE_RETURN, GRN_PURCHASE, SETUP_HUB
- Set-Up 5th page Exchange Items. Exchange Items. Add Exchange Purchase.
- Add Exchange Purchase Detail: select item, quantity, purchase price, customer name. Save.
- Exchange document shown.
- unread: none

## D271 How to create an item user field of look up type and define values for it
- pages looked: 8/8
- topics: ITEM, SETTINGS
- Set-Up 4th page Settings. Item Fields. Add Item User Field.
- Field Name. Field Type Lookup Value. Auto-Incremental unchecked for Lookup Value. Display Index. Display on Filter checkbox. Create.
- Restart Confirm: `Changes to custom field definition will not take effect till you restart the application. Do you want to restart the application now?`
- After restart: Item Manager. Add Item / Edit Item. User field shown. 3-dotted button beside user field.
- Manage Item User Field. Click user field. 3-dotted beside the user field. Add button. Add Size. Size, 3-6 month, Sort Index. OK.
- Edit item. Select value. Update.
- unread: none

## D272 How to create an undelivered invoice
- pages looked: 3/3
- topics: MAIN_BILLING, PAY_NOW, DELIVERY
- Main billing. Select items. Pay Now.
- Enter amount to be paid. Uncheck Goods Delivered checkbox. Save & Print or Save.
- Sales invoice shown Not Delivered status in Manage Sales Invoice. You can see the status of invoice as "Not Delivered".
- unread: none

## D273 How to create and delete a journal voucher (JV)
- pages looked: 4/4
- topics: ACCOUNTS_FA, SETUP_HUB
- Set-Up 2nd page FA transaction.
- Manage FA Transaction. Add FA transaction button to create a new JV.
- Add New FA transaction: Select Business Location, Transaction Number displayed, Date, Transaction Amount, Select Credit Financial Account, Select Debit Financial Account, Closing Balance, Cash Register Balance, Select Debit Financial Account, Closing Balance, Narration. Save (F8) / Cancel.
- Delete: select JV. Delete FA transaction button. Confirm message box. Yes. Created JV deleted along with its related FA transactions.
- unread: none

## D274 How to create and delete a journal voucher (JV)_
- pages looked: 9/9
- topics: ACCOUNTS_FA
- More complete screenshot version of D273. Not marked duplicate.
- Set-Up 2nd page FA transaction. Manage FA Transaction. Add New Financial Account transaction button.
- Fields as D273. Money going into Selected Account. Add Account. Account Name. Amount. Save.
- FA Transaction Document entry. Save & Print (F5) / Save (F8) / Cancel. Pick Message.
- Delete FA: select JV. Delete FA transaction button. Confirm: `All the related FA Transactions will be deleted. Are you sure, you want to delete?` Yes / No.
- unread: none

## D275 How to create and print delivery note
- pages looked: 6/6
- topics: DELIVERY, SETTINGS, PAY_NOW, MAIN_BILLING
- Set-Up 4th page Settings-Invoice. Invoice Setting. Ask for Invoice Delivery Information. Apply.
- Main billing. Select items. Pay Now.
- Pay Now checkbox Print Delivery Challan. Save.
- Invoice Delivery Details: Employee, Invoice Delivery Date, Receiver's Name, Note. Pick Message. Create (F8) / Create (F9) / Cancel.
- Delivery Note print preview: Delivery Note To, Sr No, Item Code, Item Name, Quantity, Received the above items in full quantity, Name, Signatures, Date, Delivered By.
- unread: none

## D276 How to create Bank account in HDPOS smart
- pages looked: 4/4
- topics: ACCOUNTS_FA, SETUP_HUB
- Set-Up 3rd page Bank Account. Bank Account Manager. Add New Account.
- Add New Bank Account: Bank Account, Account Description (Account Search Code is optional). Select Bank Branch or Add New Bank Branch. Account Number. Save (F8) / Cancel.
- Bank Account Manager shows the account.
- Note: You need to add banks before adding a bank account in order to know how to add bank in HDPOS smart click here.
- unread: none

## D277 How to Create Cash Register Sessions for your employee to manage their shift
- pages looked: 11/11
- topics: CR_SESSION, CASH_REGISTER, EMPLOYEE, SETTINGS
- Cash Register Session Manager creates Login sessions. Once a session is created the employee will be able to login only once into the application for that session. A Session will end once the employee closes the application (system timeout will not be taken as session end; logout).
- Steps require a Cash Register Session for an employee you need to: create employee with username and password and "Cannot login without administrative permission" option selected; assign a Cash register to Employee; create a session for the employee; how to login to a session; how to close a session.
- Note: Sessions are generally required when you have employees working on shifts and want to track the transactions done during their login. It also helps in handing over & tallying the cash before the new employee logs in.
- Set-Up 1st page Employee. Manage Employee. Add Employee. Login Details section User Name and Password. Uncheck "Cannot login without Administrative permission". Save.
- 1st page Setup Cash Register. Manage Cash Register. Add Cash Register. Business Location, Cash Register Name, Number, Prefix, Is Main Cash Register, Associate Cash Register with this Login, Is Adjustment Cash Register. Create / Cancel.
- 4th page Setup CR Sessions. Manage Cash Register Session. Add Cash Register Session.
- Cash Register Session Details: Employee, Cash Register, Add Cash Register Opening Amount, From Cash Register, Add Opening Balance, Add Opening Balance. OK / Cancel.
- Status after create: Login Pending. When the employee logs in to HDPOS then that status will be changed to Active.
- Login screen User Name / Password. OK / Cancel. Business location and cash register of the session shown.
- Close session: admin login. Manage Cash Register Session. Status Login Pending / Active. Close Cash Register Session.
- Confirm: `Are you sure, you want to close the selected cash register session?` Yes / No.
- Close Cash Register Session Details: Cash Transfer Number, Date, Select Business Location, Select Bank Account, To Cash Register, Manager's Name, Cash Amount, Select Denomination, Total Expected Amount, Total Actual Amount, Total Submitted Amount, Total Money Received, Matching Cash Amount, Ending Cash Amount, Note. Save & End (F8) / Print / Cancel.
- unread: none

## D278 How to create category tree for Financial Account in HDPOS Smart
- pages looked: 8/8
- topics: ACCOUNTS_FA, SETTINGS, CATEGORY
- Set-Up 2nd page Financial Accounts. FA Fields. Add/Edit Financial Account. Add FA User Field.
- Add New FA User Field: Field Name, Field Type Lookup Value, Display Index. Create.
- Repeat Step 5 and 6 to create as many FA User Fields as you want.
- Show Categories Tree. Select Category Tree. 3 dotted button.
- Category Tree Manager. Add Category Tree. Category Tree Name. Field as Default.
- Show Categories Tree. Category Tree Manager 3 dotted button. Select Category Tree. Rearrange. Save. Close.
- Note: You can create as many category trees as you want by repeating the steps 10 to 12. You can also change the order of the fields by clicking on Up and Down arrow besides Selected Order section.
- Apply. With a selected category tree, the order of view will be as shown. FA Report View Ledger with category tree.
- unread: none

## D279 How to create Container in HDPOS Smart
- pages looked: 4/4
- topics: STOCK, SETTINGS, SETUP_HUB
- Set-Up Settings. System Setting. General Setting. Enable Advance Functionality. Use Container Stock Transfer. Apply.
- Set-Up 5th page Containers. Manage Containers. Add container.
- Add Container window: Container Number, Name, Size, Weight, Description. Save (F8) / Cancel.
- Edit Container to make changes in the detail of Container.
- unread: none

## D280 How to create customer user fields
- pages looked: 7/7
- topics: CUSTOMER, SETTINGS
- Set-Up 4th page Settings. Customer Field. Manage Customer User Field. Add Customer User Field.
- Field Name, Field Type Lookup Value, Display Index, Auto Incremental. Create.
- Add/Edit Customer shows the user field. Manage Customer Type window if Lookup. Select value. Save.
- unread: none

## D281 How to create default India GST tax structure in HDPOS Smart
- pages looked: 4/4
- topics: GST, TAX, SETTINGS
- Default India GST tax structure for common use goods: No Tax, Tax Slab Of 5%, Tax Slab Of 12%, Tax Slab Of 18%, Tax Slab Of 28%.
- Order: activate GST, then create most commonly used tax structures in a single click.
- Set-Up Settings. Settings. select General. check Use India GST.
- 4th page Tax Structures. Advance Tax Structure.
- Information: `To use tax structure you need to specify settings for 'Support Advance Tax Structure' in 'General Settings'. Do you want to apply that setting now?` Yes / No.
- Tax Structure window. Create Default Tax Structure.
- Information: `Default GST Taxes created successfully.` OK.
- Note1: follow the above steps if as first you are starting with a blank database or if India GST taxes are not defined previously.
- Note2: if you have defined any of the GST tax slabs, you can click Create Default Tax Structure to generate default tax structure.
- unread: none

## D282 How to create employee login id's
- pages looked: 1/1
- topics: EMPLOYEE
- 0 screenshots; rendered page readable.
- Set-Up Employees. Add Employee. Enter required details along with 'Username' and 'Password'. The same Username and Password can be used to login to software.
- unread: none

## D283 How to create employee user fields
- pages looked: 8/8
- topics: EMPLOYEE, SETTINGS
- Set-Up 4th page Settings. Employee Fields. Manage Employee User Field. Add Employee User Field.
- Field Name, Field Type Lookup Value, Display Index, Auto-Incremental, Click on Create.
- Add Employee. User Fields tab. Select a date for Date Time field type user field.
- Lookup: 3-dotted beside field. Add Previous Work Experience. Title, Sort Index. OK. Select value. OK.
- Edit Employee User Field to change and Add User Fields again.
- unread: none

## D284 How to create FA Transaction Document in HDPOS smart
- pages looked: 5/5
- topics: ACCOUNTS_FA
- Set-Up 2nd page FA Transaction. Manage Financial Transaction. Transaction Document.
- Add New FA Transaction Document: Business Location, Transaction Number, Date, Transaction Type (Current date will be displayed here. You can change the number and date by double clicking on date), Note, Current date. Transaction type: Cash payment, Bank payment, Cash receipt, Bank receipt, Money transfer and JV.
- Note: When you select the Type as Cash Payment, Cash Receipt and Money Transfer, the accounts that appear in Account field are Petty Cash Accounts of your business locations. When you select the Type as Bank Payment and Bank Receipt, the bank accounts created in your HDPOS smart will appear in Account field. When you select the Type as JV you can see all the accounts in HDPOS smart in Account field. You can define the Code Format for Bank Payment, Bank Receipt, Cash Payment, Cash Receipt, Money Transfer and JV differently.
- Account, Choose the account from which money has to be moved to other accounts. If you select the Petty Cash Account, then a field will appear to select the cash register also. Current Balance. New Balance. Current Balance-Money transferred to other account.
- Money is going into Selected Account. Add Account. Account Name. Amount. Save.
- Enter any notes if you want in notes section to describe the transaction. Save.
- Double click on the entry to open it in View Mode.
- unread: none

## D285 How to create functionality group and assign it to users
- pages looked: 6/6
- topics: SETTINGS, EMPLOYEE, SETUP_HUB
- Set-Up 1st page Access Rights. Manage Access Rights.
- Create a functionality group. New Group. Create Functionality Group. Functionality Group name Sales Group. Save / Cancel.
- Select a functionality that you want to add to functionality group. Drag it on to the functionality group name and drop it.
- Functionality will be added and by default the access will be there which is shown as 1 under Access column.
- Right click on access 1 and change to 2. Right-click menu: Do Not Allow Access; Remove This Access Rule.
- Select Do Not Allow Access option and the Access will become Zero.
- unread: none

## D286 How to create GRN against Purchase Order in HDPOS smart
- pages looked: 6/6
- topics: GRN_PURCHASE, PURCHASE_ORDER
- Set-Up 2nd page Purchase Orders. Create PO button. New General PO Screen.
- Business Location, Supplier details, Deliver Location details. Barcode or Item name or Search code. Paid Qty/Weight. Save.
- Set-Up 1st page GRN. Add Simple GRN.
- Receive Items with existing Purchase Order. PO Number. 3-dotted. Add All Items.
- Change Received Paid Qty/Weight if less than order quantity. Pending quantity of the items can be received later with the same steps.
- Save / Save & Print.
- unread: none

## D287 How to create GRN for different GST in HDPOS smart
- pages looked: 4/4
- topics: GRN_PURCHASE, GST, TAX
- Capital Goods, Input Service and Non Eligible for ITC.
- Set-Up 1st page GRN. Add Simple GRN.
- GST purchase category: Input, Capital Goods, Input Service or Non Eligible for ITC.
- Input: Purchase of goods eligible for input tax credit. Capital Goods: Purchase of goods used exclusively for non-business (personal) activity. Input Services: Purchase of services for which input tax credit is applicable. Non Eligible for ITC: Purchase of goods ineligible for input tax credit.
- Further more details on GST purchase category consult your CA or visit official GST portal.
- Enter Received Paid qty/Weight, Purchase Price etc as required. Save.
- Report Name: Inward supplies liable to RC (Purchase). GST Receive Item entries for B2B (Supplier Invoice Date) This provides you details of inward supply for Input Tax Credit, Capital Goods, Input Service and Non Eligible for ITC.
- unread: none

## D288 How to create GRN for which you are liable for reverse charge in HDPOS smart
- pages looked: 3/3
- topics: GRN_PURCHASE, GST, TAX
- If your supplier is not registered under GST. Supplier from whom you are liable for reverse charge, should not be charging you tax as per India GST. Consult your CA or visit official GST portal to know more about Reverse Charges.
- GRN Manager. Add Simple GRN. Select items. Check Liable For Reverse Charge.
- Information page 2 full: `For liable reverse charge we suggest you to put zero percent tax in this GRN. Supplier for whom you are liable for reverse charge, should not be charging you Tax as per India GST.` OK.
- Enter Received Paid qty/Weight, Purchase Price etc as required. Save.
- Report Name: Inward supplies liable to RC (Purchases).
- unread: none

## D289 How to create GRN with item unique name template by uploading excel file in HDPOS smart
- pages looked: 14/14
- topics: GRN_PURCHASE, GARMENT, ITEM, SETTINGS
- Tutorial for businesses who deal with garments, where you have a same item with multiple colors and sizes.
- T-Shirt in several colors and sizes S, L, M, and XL. You can set up each color and size separately as T-Shirt-Red-S, T-Shirt-Red-M etc. by selecting item name template as [Name] - [Color] [u]Size.
- While receiving the stock you can specify the number of quantities receiving against each size or color. You can also receive your stock for the new items even without creating the items in Item Manager.
- Settings. System Setting. Item Fields. Add New Item User Field. Field Name Color, Field Type Lookup Value. Field Name Size, Field Type Lookup Value.
- Items. Add Item. Item Unique Name Template. Double click Field to add field. Apply.
- Item Unique Name Template: [Name] - [Color] [u]Size. Example: Cotton Shirt - Red - XXL - Designer Shirts - 144567.
- GRN. New GRN. Receive Items with existing Purchase Order. Create Item If not Exist. Item Entry By Template.
- Filter Hierarchy. Category Tree Manager. Rearrange Available Fields into Selected Order. Save. Item template fields are moved. Save changes.
- Information: `Saved successfully.` OK.
- New GRN. Item Template for Received Item Entry. Select Simple Item Template and click OK.
- Item Template for Received Item Entry window. Example template. Create Excel Template for GRN.
- Information path shown: `Your start up Import data file is created as "C:\Users\HD5111\Documents\HDPOS\ItemListForGRN.XLSX".` Do not copy that vendor path into SmartPOS.
- Excel columns include BARCODE, QUANTITY, PURCHASE TAX PERCENT, SALESTAXPERCENT. Note: PURCHASE TAX NAME and SALESTAXNAME specify the Tax Structure name. If you are using Tax Structure for your items, then you can add columns by entering PURCHASETAXNAME and SALESTAXNAME.
- New GRN. Upload Item for GRN. Select excel. Open. Processing Excel File. Items with barcode added. Close. Save the GRN.
- unread: none

## D290 How to create invoice for incremental time
- pages looked: 5/5 contact; page 5 sheet c02 is blank and was looked
- topics: TIME_TOKEN, SETUP_HUB, PAY_NOW
- Set-Up 3rd Page Time Token. Manage Time Token. Add Time Token.
- Add Time Token Details: Business Location, Document Number, Date, Token Start Date, Token Start Time, Token End Time, Time Taken, Customer, Created By, Token Type Incremental, Use Void Col.
- Cash Register: The current cash register will be displayed here. You can change the cash register by clicking on 3-dotted button.
- Document Number and Date: You can see document number and date here. You can also change them if you want.
- Item: Select the item of which you want to create time token, whose definition is already created.
- Customer: Select the customer for time token.
- Created By: Select the employee who created this time token.
- Token Start Time: Select the start date and time of the token.
- Token End Time: Select the end date and time of the token.
- Save.
- Manage Time Token. Select token. Pay Now. Pay Now window. Save Invoice. Incremental time invoice created.
- unread: none. Page 5 render is blank.

## D291 How to create invoice for time token with fixed unit price HDPOS smart
- pages looked: 3/3
- topics: TIME_TOKEN, PAY_NOW
- Select item. Main screen Pay Now. Select customer. Save Invoice.
- Time Token Start Date Time window will open. Change Date Time. Change Token Start Date. Select Token Start Date and Time. OK. Click OK.
- unread: none

## D292 How to create invoice from excel
- pages looked: 5/5
- topics: MAIN_BILLING, SETTINGS
- Add Create Invoice From Excel tool strip button on main screen of application. Step 2: Create Invoice From Excel.
- Add Create Invoice From Excel tool strip button on main screen of application. Run HDPOS smart. Main screen Setting tool strip button. Manage Tool strip button. Create Invoice From Excel. Up arrow. Apply.
- Excel two columns Barcode & Quantity. BARCODE QUANTITY. In Barcode column you will have to enter item barcode for which you want to create invoice. In Quantity column you will have enter quantity of items.
- Main screen Create Invoice From Excel. Open file. Items added to bill.
- unread: none
