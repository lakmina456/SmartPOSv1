# cbatch_07 visual findings

Investigation only. Every contact sheet in cbatch_07 was opened. D190 page 5 was opened and is blank. Live original and SmartPOS were not opened.

## D176 How to change the category of existing items in bulk
- pages looked: 2/2
- topics: ITEM, CATEGORY
- CUSTOM_FONT; rendered pages readable text only.
- Set-Up Items. Export Item List to Excel. Optional category filter. Save.
- Excel column CATEGORY. Save and close.
- Set-Up Items, Upload Items. Warning to take database backup. Yes to take backup, No if backup already saved. Select Business Location, OK. Select excel, Start Import, OK, successful upload message. Close Import Data For Items.
- unread: none

## D177 How to change the default sales invoice format
- pages looked: 1/1
- topics: SETTINGS, REPORTS
- CUSTOM_FONT; rendered page readable text only.
- Set-Up Business Locations. Select location, Edit Business Location. Invoice Printer Settings, select the new report name. Update, OK, Update.
- unread: none

## D178 How to change the default warehouse of any business location
- pages looked: 5/5
- topics: SETTINGS, STOCK
- Set-Up, Business Location, Manage Business Location, Edit Business Location.
- Edit Business Location. Default Warehouse `...`. Select Warehouse, OK. Update.
- Note: Whenever a Sales Invoice is made from any Business Location, always stock of the items sold will be deducted from the Default warehouse selected in that business location.
- unread: none

## D179 How to change the item price while creating sales invoice
- pages looked: 1/1
- topics: MAIN_BILLING
- CUSTOM_FONT; rendered page readable text only.
- Add item. Change Item Price (F3). New Base Price or New Price (with tax). MRP if required. % Increase By or % Decrease By. Apply Change Permanently then Change (F8). If unchecked, changed price is only for this invoice.
- unread: none

## D180 How to change the logo
- pages looked: 6/6
- topics: SETTINGS, MAIN_BILLING
- Set-Up, 4th page Settings, General setting.
- General Settings, Application, Change Logo. Select logo. Apply.
- Main screen shows changed logo. Brand in the help PDF is the original vendor; SmartPOS must use its own logo.
- Page 6 is blank.
- unread: none

## D181 How to change the name of an predefined offer type
- pages looked: 6/6
- topics: OFFER, SETUP_HUB
- Predefined types: Buy X Get Y Free; Discount on Category; Discount on Invoice Amount; Discount on Category Quantity per quantity; Discount on Item; Free Item on Invoice.
- Set-Up 3rd page Offers. Offer Manager. Add New Offer. Add New Offer Type beside Offer Type. Manage Offer Type: select offer, Modify Offer Type. Offer Type, Set Index. OK.
- Continue defining the offer and Save (F8).
- unread: none

## D182 How to change the number of expiry days of a package
- pages looked: 3/3
- topics: PACKAGE
- Set-Up 5th page Packages. Manage Package Definition. Select package, Change Expiration Days.
- Change Expiration Days: Package Name, Expire In Days. Update / Cancel. Update button.
- Manage Package Definition shows updated Expire In Days.
- unread: none

## D183 How to change the password of HDAdmin or any other employee login id
- pages looked: 1/1
- topics: EMPLOYEE, HELP
- CUSTOM_FONT; rendered page readable. Do not copy vendor default login into SmartPOS.
- Set-Up Access Rights. Select login id. Right click Properties. Password and Re-Type Password. Save.
- unread: none

## D184 How to change the path to save auto backup
- pages looked: 1/1
- topics: SETTINGS
- CUSTOM_FONT; rendered page readable.
- Set-Up Settings Backup. Check Backup on Application is Close. Change path. Apply.
- unread: none

## D185 How to change the printer while checking preview of any report
- pages looked: 1/1
- topics: REPORTS
- CUSTOM_FONT; rendered page readable.
- Reports, Run the report. Dialog set parameter values. Print preview printer drop down. Select printer and preview.
- unread: none

## D186 How to change the Purchase tax of an item while making a GRN
- pages looked: 5/5
- topics: GRN_PURCHASE, TAX
- Set-Up GRN. Add Simple GRN. Add purchased items. Change Purchase Tax. Purchase Tax Manager, select tax. Apply To Selected Items or Apply To Complete GRN. Save.
- Note: changed tax applied only for this GRN; original purchase tax is not applied for the item. Purchase Tax Manager can be opened from the item screen and any tax applied there is used for the item.
- unread: none

## D187 How to change the sales invoice prefix
- pages looked: 1/1
- topics: SETTINGS
- CUSTOM_FONT; rendered page readable.
- Set-Up Settings Code Format. Invoice. Default Document Prefix `I`. Prefix can be any alphabet or alphanumeric. Apply.
- Brand/store prefixes in the original must not be copied; SmartPOS uses its own prefix.
- unread: none

## D188 How to change the sales tax of an item while making a sales invoice
- pages looked: 6/6
- topics: TAX, MAIN_BILLING, SETTINGS
- Change Sales Tax may need to be added from Manage Tool Strip Button if missing.
- Select item, Change Sales Tax. Invoice Tax Manager, select tax, Apply To Selected Items.
- Information: `Applied tax successfully.` OK.
- Pay Now, Save Invoice.
- unread: none

## D189 How to check a Ledger Account Balance
- pages looked: 3/3
- topics: ACCOUNTS_FA
- CUSTOM_FONT; rendered pages readable with screenshots.
- Set-Up 2nd page Financial Accounts. Manage Financial Accounts. Select account, View Ledger.
- View ledger: name, opening and closing balance. From and To date, View Details. View Details shows transactions in the date range.
- unread: none

## D190 How to check accounts of multiple companies
- pages looked: 5/5 (page 5 blank)
- topics: ACCOUNTS_FA
- Set-Up 2nd page Financial Accounts, Manage Financial Accounts. Show Filters, Accounts Groups.
- View Combined Ledger of all Accounts. Select Cash in Hand group. View Combined Ledger of all Accounts, Show Details.
- Combined ledger lists transactions from all accounts in all companies.
- unread: none

## D191 How to check Actual Stock with System Stock for Stock Correction
- pages looked: 7/7
- topics: STOCK
- Set-Up Manage Stock. Select warehouse. Stock Correction.
- Confirm: `Do you want to specify correct stock for selected item(s)?` Yes / No.
- Create Excel Template. Simple Item Template or Item Template with Batch. Message that the excel file is created, OK.
- Scan items or enter actual stock. Import Items, Open. Processing Excel file, Close.
- Grid shows System Stock and Actual Stock. Save, Hold, Stock Correction Document window, Pick held Stock Correction, Save.
- unread: none

## D192 How to check age of an invoice
- pages looked: 3/3
- topics: SALES_INVOICE
- CUSTOM_FONT; rendered pages readable.
- Set-Up Sales Invoice. Select invoice, View Invoice. Sales Invoice Details shows aging of the selected invoice at the top of the screen.
- unread: none

## D193 How to check an item's history of sales, sales return, purchase and purchase return
- pages looked: 3/3
- topics: ITEM, SALES_INVOICE, SALES_RETURN, GRN_PURCHASE, PURCHASE_RETURN
- Items module. Select item. Item Sales History, Sales Return History, Purchase History, Purchase Return History.
- Each opens the matching manager filtered to the selected item.
- unread: none

## D194 How to check an item's sales and purchase history with returns
- pages looked: 6/6
- topics: ITEM, SALES_INVOICE, SALES_RETURN, GRN_PURCHASE, PURCHASE_RETURN
- Same four history buttons as D193, reached from Set-Up Items.
- unread: none

## D195 How to check an item's sales price and purchase price history
- pages looked: 4/4
- topics: ITEM
- CUSTOM_FONT; rendered pages readable.
- Items, select item. View Purchase Price History. Item Purchase Price History: Item Code, From/To, Search. Columns GRN/DocNo, GRN/Doc Date, MRP, Effective Base, Supplier. Close.
- View Sales Price History: date and sales price history.
- unread: none

## D196 How to check availability of Appointment user fields
- pages looked: 8/8
- topics: APPOINTMENT_SALON, SETTINGS
- Settings, Appointment Fields. Add Appointment User Field: Field Name Room Number, Field Type Drop-down Value, Display Index, Consider for Availability check. Create. Close. Restart message: `Changes to Custom Fields definition will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Add Appointment. User field Room Number. Check Availability. Check Availability screen. Confirm: `Do you want to populate all the values of selected Time Slot?` Yes / No. Room Number populated. Save (F8).
- unread: none

## D197 How to check Balance Sheet drill down
- pages looked: 7/7
- topics: ACCOUNTS_FA
- Set-Up 4th page Balance Sheet. Select Company, From/To, View Details.
- Left Liabilities and Assets. Right Closing Stock value.
- Manage Financial Accounts, Account Groups. Double click Current Assets. View Ledger. Double click Petty Cash A/c. View Financial Account Transaction.
- Drill chain: Balance Sheet, Account Groups, Accounts, Ledger, transaction.
- unread: none

## D198 How to check customer details from billing screen
- pages looked: 4/4
- topics: MAIN_BILLING, CUSTOMER, LOYALTY
- CUSTOM_FONT; rendered pages readable.
- Main screen Customer name, Customer. Customer Details: name, address, GST, photo, Advance Amount, Outstanding Balance, Credit Limit, Available Credit Limit, Second Balance, Loyalty Points, Store Credit Balance, Equivalent Store Credit.
- Buttons Redeem Loyalty Points, Invoice History, Show Loyalty Points, Cancel.
- Invoice History lists invoices.
- Redeem Loyalty Points: Customer Name, Loyalty Points, Current Store Credit, Minimum Loyalty Points For Redeem, Points For 1 Store Credit, Convert, Points, Show Credit, Cancel / Convert. Convert converts loyalty points to store credit.
- unread: none

## D199 How to check invoice total before discount or total discount on MRP
- pages looked: 6/6
- topics: MAIN_BILLING, SETTINGS
- 4th page Settings, Invoice. Check `Show Invoice Total Before Discount`. Apply.
- Restart: `Show Invoice Amount Before Discount will take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Main screen shows Total Before Discount. Add Spot Discount.
- Totals example: Total MRP 400.00, Discount Amount 71.00, Total 329.00. Total MRP toggles back to Total Before Discount. MRP is 400, Sales Price is 339, discount provided is 10.
- unread: none

## D200 How to check items whose stock is in negative
- pages looked: 1/1
- topics: STOCK
- CUSTOM_FONT; rendered page readable.
- Set-Up Manage Stock. Check `Show Negative stock only`. Grid shows only items whose stock is negative.
- unread: none

## D201 How to check outstanding or pending amount of customer
- pages looked: 2/2
- topics: CUSTOMER, REPORTS, ACCOUNTS_FA
- CUSTOM_FONT; rendered pages readable.
- Set-Up Customers, View Ledger. Closing balance Debit is outstanding.
- Reports, Financial Transaction, Customer group. Or search reports: Customer's Outstanding Amount; Outstanding Amount Text; Customer Credit Aging With Opening Balance; Customer Pending Invoices In Date Range; Customer Pending Invoices (Only SQL Server).
- unread: none

## D202 How to check outstanding or pending amount of supplier
- pages looked: 2/2
- topics: SUPPLIER, REPORTS, ACCOUNTS_FA
- CUSTOM_FONT; rendered pages readable.
- Set-Up Suppliers, View Ledger. Closing balance Credit is outstanding.
- Reports: Supplier Bill Wise Outstanding Report; Supplier Outstanding Report In Date Range; Supplier Outstanding Report; Supplier Wise Outstanding; Supplier Wise Outstanding In Date Range.
- unread: none

## D203 How to check Profit & Loss Financial Statement
- pages looked: 3/3
- topics: ACCOUNTS_FA
- CUSTOM_FONT; rendered pages readable.
- Profit & Loss screen with left and right sides, Net Profit / Net Loss totals, View Details, Print.
- Rules: opening stock, purchase, direct/indirect expenses, sales, closing stock, net profit. Closing stock value is quantity sold times purchase price, not sales price.
- unread: none
