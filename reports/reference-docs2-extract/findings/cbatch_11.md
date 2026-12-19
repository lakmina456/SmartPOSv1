# cbatch_11 visual findings

Investigation only. Every contact sheet in paths_cbatch_11.txt was opened through D315. Blank last sheets for D307 and D308 were opened, then full pages D307 p05 and D308 p05 were opened and are blank. D309 pages 5 and 6, D304 pages 3 and 6, and D302 pages 2 and 6 were reopened as full pages. Live original and SmartPOS were not opened.

## D293 How to create invoice with Paytm as payment mode
- pages looked: 2/2
- topics: PAYMENT_GATEWAY, PAY_NOW, MAIN_BILLING
- Once you have defined the Paytm payment mode, you can use the same while creating an invoice in HDPOS.
- Main invoice screen. Add items. Pay Now.
- Pay Now. Select Card as payment mode. Enter payment details. Amount received. Payment Gateway Select Paytm as payment gateway. Save Invoice / Save and Print Invoice.
- HARDWARE_DEPENDENT for live Paytm terminal. In-app tab still counts.
- unread: none

## D294 How to create item quick collection in HDPOS smart
- pages looked: 4/4
- topics: ITEM, SETUP_HUB, ONLINE_MARKETPLACE
- Set-Up 1st page Items. Item Manager. Item filters and select or sub-category available from the top. Here I have selected Fans from category list.
- Select Create Collection tool strip button.
- Quick Collection: New Collection Name, Collection of fans. Update Existing Collection. Collection Name to Update. Display Index. Description. Show On Website. Create / Cancel.
- You can enter description for collection and can add image for collection. If you want to show your collection on e-shop website, then check the checkbox Show On Website. This way you can create item quick collection.
- unread: none

## D295 How to create Loading Document in HDPOS smart
- pages looked: 7/7
- topics: STOCK, DELIVERY, SETUP_HUB
- To create Loading Document, first you need to create Container Stock Transfer document. Click here to know how to do setting for Loading Document.
- Add Franchise Customer by 1st page of Set-Up. Select Business Location and from Business Locations click Add Business Location.
- Under Business location Details enter Shop Name (Business Location), Prefix for Document and Start Number for all documents.
- Under Goods Distribution Settings check the checkbox Is Customer and Select Customer. Click on Create.
- Goods Distribution Settings: Is Customer / Select Customer / Shop.
- Note: When you are selecting a customer for Franchise business location, you have to set credit limit for the customer. The business location is listed in the Grid.
- After creating Container Stock Transfer, click on Material Loading from Set-Up. Click here to know how to Create Container stock transfer.
- From Material Loadings window, click on Add Loading Document. Loading Document Details window will be displayed.
- Document Details. Select Container. Container Sequence field or enter/scan container tray number. Select Container field. Document Details Loading Document Number. Select Business Location Hyper Drive Smart Shop. From Warehouse. Container Sequence 1. Select Container 101 - Small Box.
- After selecting the container, Select Destination Business Location window will pop-up. Enter the Destination Business Location and click on OK.
- If the checkbox Close on Selection is ticked on then as soon as you select the Destination Business Location pop-up window will be closed, otherwise you will have to click on OK button.
- Select Destination Business Location. Destination Business Location HD Indiranagar. Close on Selection. OK / Cancel.
- Similarly scan the other sequence number and select the destination location.
- The item on the container will be listed in the grid. You can enter the Employee name, vehicle number (if vehicle is used) and driver name. After entering all details, click on Save button.
- As soon as you save the Loading document, system will auto create Sales Invoice with Approved Pending as payment if the destination business location is a Franchise customer otherwise it will create a Stock Transfer document if the destination location is a just a business location.
- The document will be listed in the grid under Manage Loading Document. Select the Document and click on View Associated Sales Invoice. The Loading Document whose Destination Business Location is Franchise Customer is saved under Sales Invoice.
- Select the Document and click on View Associated Stock Transfer.
- unread: none

## D296 How to create login group and assign functionality to it
- pages looked: 3/3
- topics: SETTINGS, EMPLOYEE, SETUP_HUB
- Set-Up Access Rights. In the Login Groups section, right click on any blank space and select Create Login Group option.
- Create Login Group. Name Login Group. Save / Cancel.
- In the Logins section, all the logins of your employees along with default login (HDAdmin) will be listed.
- Select a login that you want to add to login group and drag it on to the login group name and drop it. The login will get added into the group.
- Repeat Step 6 to add as many logins as you want to the login group. For e.g. I have created a login Group Sales. I added all the employee logins in this group who are sales staff in the store.
- Select a functionality which you want to add to login group. Drag it on to the login group and drop it. For Example, I have selected a functionality POS Main Set-Up and assigned it to Sales group.
- The functionality will be added in the bottom section of Access Rights window and by default the access will be there which is shown as 1 under Access column.
- Right click here and you will see 2 options: Do Not Allow Access; Remove This Access Rule.
- unread: none

## D297 How to create logins for HDPOS smart CS
- pages looked: 4/4
- topics: CS_SYNC, EMPLOYEE, CASH_REGISTER
- When HDPOS smart-CS is purchased, you have to install server and clients (minimum 2 clients and maximum can be any). When you install the HDPOS smart CS clients, you need to create separate logins for each client, so that all transactions will not get mixed up. To create a login for a HDPOS smart-CS client, follow the steps below.
- 3rd page of Set-Up. Click on Employees. Create an employee who will access the client computer. Manage Employee. Add New Employee. Enter all required details along with Login ID and Password. Click on Save. Repeat Step2 to create as many employees as you have.
- 1st page of Set Up, click on Cash Register. Create a new cash register for the Client computer. Manage Cash Register. Add New Cash Register. Add required details and click on Create.
- Repeat Step3 to create cash registers for each HDPOS smart Client computer you have. After creating all employees and cash registers, restart HDPOS smart-CS. You will see the window for User Id and Password. Here you can enter the default user Id and password or any employee's user ID and password to login.
- HDPOS smart-CS will be opened for you with default cash register that is Manager's Cash Drawer. If you want to change the cash register, click on the Change Cash Register button as shown. You will see the following screen, select the cash register you want and click on OK. Continue to work with HDPOS smart-CS.
- Whatever transaction you do after changing the cash register all the transactions will be directed to the changed Cash Register only.
- Default login facts stay in the report only. Do not put vendor default credentials into SmartPOS.
- unread: none

## D298 How to Create My own Financial Account
- pages looked: 4/4
- topics: ACCOUNTS_FA, SETUP_HUB
- Set-Up 2nd page Financial Accounts. Add Financial Account.
- Enter the Account Name and Select the Account type and Account group as required. Save.
- Your own financial account is now created and you can see your account listed with the auto generated accounts as shown below.
- unread: none

## D299 How to create new Business Location
- pages looked: 4/4
- topics: SETUP_HUB
- 1st page of set Up, click on Shop (BL). Manage Business Location. Add Business Location. Add New Business Location. Fill all the required details as required. Create.
- unread: none

## D300 How to create new financial account in software
- pages looked: 1/1
- topics: ACCOUNTS_FA
- Rendered page readable. 0 screenshots.
- Set-Up Financial Accounts. Add Financial Account. Enter Name (Account Name), Account Type and Account Group. Other fields optional.
- unread: none

## D301 How to create Receive Item Entry for In State Out State with item level purchase tax details in HDPOS smart
- pages looked: 4/4
- topics: GRN_PURCHASE, GST, TAX
- 4th page of Set-Up, click on Receive Items. From Receive Item Manager, click on Add Simple Received Item Entry.
- Select your supplier. If you have specified the Supplier's place of supply, HDPOS smart will auto-populate the 'place of supply' field. However, you can change the place of supply, if needed.
- Check 'Use Item Level Tax' check box and select In State or Out State radio button based the type of Receive Item Entry (Inter State or Intra State) you are creating.
- Add Items/Products for which you want to create a receive item entry and enter the Received Paid QTY/Weight and other details as required.
- Note page 4 full: If selected place of supply is different than business location's place of supply, you will see the information as shown below. You can continue to save RIE by clicking on Yes.
- Information: `In order to make GST Compliance Received Item Entry, You have to make this Received Item Entry as Out State Received Item Entry. Since specified Place of Supply is in different State then your Business Location. Do You Want to Continue ?` Yes / No.
- Click on Save.
- unread: none

## D302 how to create RIE through excel
- pages looked: 9/9
- topics: GRN_PURCHASE, ITEM, SETTINGS
- Title page: How to create Received Item Entry through excel? Steps shown are Upload Items from Manage Items, then GRN import. Record both.
- Set-Up 1st page Item. Manage Items. Upload Items.
- Warning page 2: `This functionality makes bulk changes to your data. We suggest that you should take back up your database before making bulk changes to your data. Do you want to take back up your database now?` Yes / No / Cancel.
- Click Yes. Save Database Backup File. Database is backed up successfully. OK.
- Import Data for Items screen. Import Data for items will get opened. Click on button according to the version of excel you have in your computer.
- Item Template Wizard. Select template ItemTemplate with Stock and ReceivedItemEntry. OK.
- Information: `Your start up Import data file is created as "C:\Documents and Settings\Admin\My Documents\HDPOS\ItemData.XLSX".` Do not copy that vendor path into SmartPOS.
- Excel: BARCODE, ITEM NAME, PURCHASE PRICE, STOCK, GODOWNNAME, SUPPLIERNAME and other columns. Barcode-If you don't enter any value, it will be auto generated. Item Name, Purchase Price, Stock, Godown Name: You can enter value as DEFAULT or godown name. Supplier Name.
- Import Data for Items. Select File. Start Import. Do not Create new Godowns and Suppliers checked by default. Ignore Errors and Import valid records (In case of errors Stock will not be created.) Allow Special Characters in Barcode.
- Import success page 6: `Import of "C:\Documents and Settings\Admin\My Documents\HDPOS\ItemData.XLSX" is completed successfully.` OK.
- While 'Uploading Items' you see a checkbox as below: By default it is checked, that means supplier name and godown names as specified in excel file should be already created in HDPOS. Uncheck this checkbox, if you want to create new suppliers and godowns as specified in excel file.
- You can see the RIE got created and the stock also got updated.
- unread: none

## D303 How to create Sales Invoice by using Finance agencies in HDPOS smart
- pages looked: 2/2
- topics: PAY_NOW, PAYMENT_GATEWAY, CUSTOMER
- When you sell any item with EMI option, you take some initial payment from customer which you can call as down payment. You will receive the rest of the payment from finance agency who in turn took the payment from customer through EMIs. To make sales invoice for such type of sales, follow the steps below.
- Main invoice. Add any item and click Pay Now.
- From Pay Now screen select Cash payment mode and enter the initial amount or down payment which is given by customer.
- From Pay Now screen select Approved Pending payment mode. Check Approved Pending Also. Check Allow Customer Pending Also. Agency Name. Finance Agency Pending Amount. Enter the amount provided as credit to the customer in Customer Pending Amount. Save Invoice.
- unread: none

## D304 How to create Sales Invoice for In State and Out State sales with item level tax in HDPOS smart
- pages looked: 8/8
- topics: MAIN_BILLING, GST, TAX, PAY_NOW, SETTINGS
- To make GST compliant invoice in HDPOS smart, you need to turn ON certain settings. To activate the GST settings click on the below link.
- In State: Check Use Item Level Tax checkbox in the bottom section of billing screen. Select In State radio button.
- Note 1 page 3: If you have not specified customer's place of supply, you can select the place of supply from billing screen as required. Make sure you select the right place of supply as per the nature of supply.
- Note 2 page 3 Information: `'Place of Supply' is not specified for current sales invoice. Do you want to continue ?` Yes / No.
- Note 3 page 3 Information (In State selected, customer different state): `In order to make GST compliant 'Sales Invoice', you need to make this 'Sales Invoice' as 'Out State' sales invoice. This is required because your customer is in different state than your Business Location. Do you want to continue ?` Yes / No.
- Add items. Items include sales tax selected in Tax Collected While Selling in item details.
- Pay Now. Save Invoice or Save & Print Invoice.
- Out State page 6: Check Use Item Level Tax. Select Out State.
- Note 3 page 6 Information (Out State selected, customer same state): `In order to make GST compliant 'Sales Invoice', you need to make this 'Sales Invoice' as 'In State' sales invoice. This is required because your customer is same state as your Business Location. Do you want to continue ?` Yes / No.
- Specify Out Of State Tax in item details. Pay Now. Save Invoice or Save & Print Invoice.
- unread: none

## D305 How to create sales invoice in back date
- pages looked: 1/1
- topics: MAIN_BILLING, SALES_INVOICE
- CUSTOM_FONT; rendered page readable. 0 screenshots.
- In main billing screen invoice number gets displayed at the top in blue color, click on it.
- Edit Document Number And Date window will be open.
- Mark the checkbox 'Change Date' and you can change the Date as required and click on 'OK'. The current invoice will get saved in selected Date.
- unread: none

## D306 How to create sales invoice with pending amount
- pages looked: 2/2
- topics: MAIN_BILLING, CUSTOMER, PAY_NOW
- CUSTOM_FONT; rendered pages readable. 0 screenshots.
- If you are creating sales invoice for new customer: Set-Up Customers. Add Customer. Enter required details. Change button under Credit Limit / FA. Enter credit limit. To use common credit limit for all customers mark Use System Default Credit Limit. Save.
- To set same credit limit for all the customers: Set-Up Settings General All Documents tab and enter Default Credit Limit for Customers.
- Add items. Pay Now. Select Approved Pending payment mode and enter the amount that is pending to receive. Save Invoice or Save & Print Invoice.
- unread: none

## D307 How to create Stock Transfer Request
- pages looked: 5/5; page 5 render blank and looked
- topics: STOCK, SETUP_HUB
- When you have multiple warehouse for a same business location, you will be doing stock transfer from one warehouse to another warehouse. If you want to make a stock transfer request from one warehouse to another then you need to follow the steps given below: Create Stock Transfer Request; Approve Stock Transfer Request.
- Set-Up 1st page Transfer Stock. Add Stock Transfer Request.
- In Stock Transfer Request window that opens enter all required details i.e. From Warehouse To Warehouse, Receiver name and select the item with required quantity for which you want to make stock transfer request. Save. Save & Print / Save / Cancel.
- Approve: 1st page of Set-Up select Transfer Stock. Stock Transfer Request documents. Complete Stock Transfer Request from Transfer Stock tool strip. Warehouse to Warehouse Stock Transfer window will open. Approve the request. Save.
- unread: none

## D308 How to create time token for fixed unit time
- pages looked: 5/5; page 5 render blank and looked
- topics: TIME_TOKEN, ITEM
- 1st Page Items. Manage Items. Add Item. Item window. Create Time Token.
- Time Token Definition Detail. Conversion Factor. For e.g. if minute entered is 60 min, then 60 min is equal to 1 unit. If 1 unit is equal to 100 Rs, then 60 min is equal to 100 Rs. If minute exceed 60 min then also it takes 1 unit as its cost.
- Send Notification, Send Email to Customer, Send SMS to Customer, Send Email to Business Location, Send SMS to Business Location, Send Notification Before Minutes.
- Click OK. Create to add new item.
- unread: none

## D309 How to create time token for incremental time
- pages looked: 6/6
- topics: TIME_TOKEN, ITEM
- Same Add Item Create Time Token path.
- Additional Time: Enter the time if it exceeds the given time, it can calculate the cost of extra minutes a customer spends.
- Consider Additional Time. Check checkbox if you want to consider the additional time spend by customer.
- Consider Complete Unit After. Enter the additional time you want to give to customer after completion of 1 unit.
- Example page 4-5: If a customer spends 120 mins in a store and you want to consider additional time then check the checkbox Consider Additional Time. Let's consider Additional Unit Time in Minutes is 30 min and Consider Complete Unit After is 10 min, this means that: if customer spent till 30 min as additional time in a store, then application first compare the time with consider complete unit i.e. with 10 min. After completion of 10 min it considers 1 unit extra. If time exceeds 30 min as additional time then again application compares time with 10 min and after 10 min it will charge another unit i.e. 2 unit for another 30 min and so on. We have 60 min is equal to 1 unit. Additional time given is 30 min. Consider complete unit after time is 10 min. Since customer spent 120 min in store. Therefore till 60 min customer have to pay for 1 unit. After 60 min, application first compare the time with consider complete unit i.e. with 10 min. After 10 min he has to pay another unit if he spends till 30 min. This completes his 90 min. For another 30 min, application again compares time with 10 min and after 10 min of completion he has to pay for 1 unit again. If time does not exceed 10 min then it will not consider another unit. Therefore for 120 min, total unit should be considering as 3 units.
- Click OK. Create.
- unread: none

## D310 How to create unique item names using item template (For Garment Stores) in HDPOS smart
- pages looked: 7/7
- topics: GARMENT, ITEM, SETTINGS
- In HDPOS smart it is important to have your item name as unique names. This way you can easily maintain stock of each of your item.
- In a Garment store you can have items like Shirts, Pants, T-shirts, Jeans etc but each of this would have a different size, brand, color, Material. In HDPOS you can easily define unique item names by using a combination of additional information along with item name and category through our Item Template feature.
- Step 1 Create Item Fields. Settings. Item Fields. Add New Item User Field. Field Name Color. Field Type Lookup Value. Create.
- Restart popup: `Changes to custom field definition will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Repeat for other fields. Close Manage Item User Field.
- Step 2 Create items with unique item name. Items. Manage Items. Add Item. 3 dotted button beside Item User Fields created. Add User Field values.
- Item Name Template. Specify the Item Unique name Template below. Example [Name] - [Color] [u]Size. Cotton Shirt.
- Apply. Item Unique Name template is applied. Create.
- unread: none

## D311 How to customize Sales Invoice report to show Terms and Conditions in HDPOS smart
- pages looked: 14/14
- topics: REPORTS, SETUP_HUB
- Step 1 Enter Terms and Conditions in Business Location. Set-Up 1st page Business Location module. Edit Business Location. Enter Terms and Conditions. Update.
- Note: Do not press Enter key while entering Terms and Condition details as this will create space and the data will not be displayed in the report. Fill the details continuously without using Enter key.
- Step 2 Select Sales Invoice report. 5th page of Set-Up Reports. Sales Invoice. Modify Report.
- Modify Report window. SalesInvoice. Find Next. BusinessLocation. Id Columns. Select Columns. Select the Id field. Move left to right. Select Columns window. Show on Report unchecked is correct because this field is used to identify the business location and must stay hidden. Composite Header. Terms & Condition. Composite Footer. Align Left. Select Text Element. Properties. Select Left. Save. Update. Run. Terms and Conditions shown in footer.
- Note: Do not change the size of the field from right side as it is already aligned right.
- Vendor screenshots contain original branding. SmartPOS must use SmartPOS branding only.
- unread: none

## D312 How to customize Sales Invoice report to show your business location logo in HDPOS smart
- pages looked: 10/10
- topics: REPORTS, SETUP_HUB
- Add your logo to Business Location. Edit Business Location. Add Photo. Save image. Update.
- Reports. Sales Invoice. Modify Report. SalesInvoice. Find Next BusinessLocation. Add Id field. Select Columns. Composite Header. Composite Footer. Image field. Composite Header. Report Layout Designer Form. Drag Image field into Composite Header. Resize. Set field. Select Image field from Composite Header. Click Image Object under Properties. BusinessLocation. Click Update. Run.
- Preview shows a vendor demo logo. Do not copy vendor logo into SmartPOS.
- unread: none

## D313 How to define a Happy Hours Offer
- pages looked: 4/4
- topics: OFFER, KOT_RESTAURANT, SETUP_HUB
- Happy Hours offers are used in many major business types such as Bars, Salons etc. For example, while a bar may define a 'Buy 1 Get 1 Free' offer on certain items from 11:00 am to 06:00 pm on all weekdays or a new salon may offer a discount on haircuts on certain days of week. HDPOS Smart allows you to define such offers on all the offer types. The procedure for defining such an offer is as given below.
- 3rd page of set-up Offers. Add New Offer. Add New Offer window.
- Select Offer Type. Offer Start Date. Offer End Date. Is Repeated checkbox. Start time and end time. Enter offer name. Select Business locations. Applicable to all business locations radio button or Applicable only for selected business locations. Select the Customer Groups. Applicable to all Customer Groups radio or Applicable only for selected customer groups. Offer details. Save.
- unread: none

## D314 How to define a salary parts in HDPOS smart
- pages looked: 11/11
- topics: SALARY, SETUP_HUB
- Salary Rules. Create new. Add New Salary Rule. Salary Rule Name Basic. Salary Parts Salary Deductions. Add Salary Part. Index Parts. 3 dotted. Add Salary Part Name. Add New Salary Part Definition.
- Add New Salary Part Definition: Name Medical Allowance, Amount 0.00 Is Percent Is Variable, FA to Debit, Min Amount, Max Amount, Min Salary, Max Salary, Save / Cancel.
- Manage Salary Parts. Add Salary Part HRA. Select. Manage Salary Part Printable Name. Add Salary Part Printable Name HRA. Manage Salary Part Printable Name. Add New Salary Part Definition Medical Allowance. Amount.
- Amount: Enter the fix amount or percent of value. FA to Debit: Select financial account to debit the salary part. Is Percent: Check this checkbox, if amount is calculated as percent of value. Min Amount: Enter the minimum amount that you contributing for salary part. For example: if salary part amount entered is in percent value (5%) and basic salary of employee is 10000 and on calculating 5 % of 10000, if the value is less than the minimum amount entered, then minimum entered here will be considered as salary part amount. Max Amount: Enter the maximum amount that you contributing for salary part. For example: If salary part amount entered is in percent value (5%) and basic salary of employee is 10000 and on calculating 5 % of 10000, if the value is greater than the maximum amount entered, then maximum entered here will be considered as salary part amount.
- Note: You can enter Minimum Amount and Maximum Amount only if you have if you have chosen to calculate the salary part in percent of value and values are calculated on employee's basic salary.
- Min Salary: Enter the minimum salary for which this salary part can be applicable. Max Salary: Enter the maximum salary for which this salary part can be applicable.
- Note: If you are not entering any value in Minimum and Maximum Salary fields, then salary part (allowance) will be applicable for all salary range.
- Delete button against the salary part name to remove a salary part.
- unread: none

## D315 How to define Alternate Barcode for an item in HDPOS Smart
- pages looked: 9/9
- topics: ITEM, SETTINGS, MAIN_BILLING
- If an item has more than one barcode in HDPOS smart they can be defined in 2 ways. Enable the Alternate Barcode Settings and define the barcode. Create an item field with field type as Alternate Barcode and define the barcode.
- While making an invoice you can choose any one of the barcodes to select the item. All these barcodes need to be unique.
- Settings 4th page General Settings. Use Alternate Barcode in Items. Apply.
- Items. Add Item. Add Alternates. Add Alternate Barcodes 458786. Save. Create.
- From the main screen when you make an invoice, you can add the item with any of the barcodes that you have defined for the item.
- Edit Item. Add Alternates. Edit Alternates Barcodes. Delete.
- Create a item Field with Field Type as Alternate Barcode. Settings Item Fields. Add New Item User Field. Field Name Alternate Barcode. Field Type Alternate Barcode. Create. Restart confirm same custom-field message. Add Item. User Filed List Alternate Barcode. Enter alternate barcode. Create. Edit item and click Update.
- unread: none
