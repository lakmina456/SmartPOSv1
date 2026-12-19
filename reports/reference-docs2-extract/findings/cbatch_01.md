# cbatch_01 visual findings

Investigation only. Every listed contact sheet was opened. Full page used when a caption was small. Live original and SmartPOS window were not opened.

## D002 Adding item opening stock
- pages looked: 7/7
- topics: ITEM, STOCK, SETUP_HUB
- Path: main Set-Up > Items > Add Opening Stock.
- p04 Add Opening Stock: Item Name, Barcode, Transaction Date, Add Item Opening Stock. Grid S No., Quantity, Warehouse/Location, Company. Total Opening Stock Quantity. OK (F8) / Cancel.
- p05 Add Item Opening Stock: Company, Business Location `...`, Warehouse `...`, Quantity, Transaction Date, OK / Cancel.
- p06 Total Opening Stock Quantity 20.00. Create.
- p07 Manage Stock shows Opening Stock of an Item 20.00 Qty.
- Logic: opening stock posts quantity to the selected company, business location and warehouse. Manage Stock then shows the opening balance.
- unread: none

## D003 Allow Cash Transfer only to Master Cash Register
- pages looked: 4/4
- topics: CASH_REGISTER, SETTINGS
- Set-Up > Settings > General Settings. Checkbox `Allow Cash Transfer only to Master Cash Register`. Apply.
- Cash Register Manager: set Master Cash Register. Edit Cash Register has `Is Master Cash Register`.
- Cash Transfer: cash transfer only to master cash register; restrict employee from creating wrong cash transfer documents.
- Logic: when enabled, cash transfers are submitted to master cash register only.
- unread: none

## D004 Apply additional tax on a sales invoice
- pages looked: 6/6
- topics: MAIN_BILLING, TAX, SETTINGS, PAY_NOW
- Set-Up 4th page Settings > Invoice. Check `Apply Additional Tax`. Apply.
- Main screen then shows Additional Tax fields. Apply on Basic checkbox. Additional Tax amount. Additional Tax Amount added to Total.
- p06 Pay Now shows Additional Tax 1071.91, Total 3172.07, Apply on Basic.
- Logic: additional tax is calculated onto invoice total after the setting is on.
- unread: none

## D005 Apply manual discount on an item in a sale transaction
- pages looked: 11/11
- topics: MAIN_BILLING, OFFER, SETTINGS
- Invoice Settings: Use only Manual Discount. Offers disable and a message appears; Information: `You have activated system defined offers.` (caption from contact; zoom if exact remaining words needed).
- Also page 2 of settings: Use Only Manual Discount, Offer Setting.
- Toolbar Apply Manual Discount on selected item. Cancel Discount reverses it.
- Add Manual Discount: Barcode, Item Name, Discount Amount, Discount Percentage (%), Apply Discount After Tax / Apply Discount Before Tax. Original Item Basic Price, Original Item Sales Price, Item Quantity, Discount Percentage, Discount Amount Before Tax, Total Item Sales Price After Tax, Discount Amount After Tax, Discounted Total Sales Price, Reason for Discount, OK (F8) / Cancel. Cookie example 10.00 amount / 9.52 percent.
- Logic: manual discount is per selected item. Offers and manual discount cannot be used together.
- unread: none

## D006 Apply offers after adding items to sales invoice
- pages looked: 8/8
- topics: OFFER, MAIN_BILLING, SETTINGS, PAY_NOW
- Invoice Settings page 2 Offer Setting: `Apply All Offers on Invoice Completion on Current Terminal`, `Apply All Offers on Invoice Completion on All Terminals`. Restart: `Apply Offers on Invoice Completion on Current Terminal setting will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- After items, status `Evaluation is pending` in offer panel.
- Manage Tool Strip: add `Apply Offer on Complete Sales Invoice`. Button evaluates applicable offers.
- Information: `Offers applied successfully`. Pay Now shows invoice-level discount from the offer.
- Notes: pending evaluation will not give spot discount. Qty change after apply restarts evaluation. If Pay Now or Express Pay is used before apply, application automatically applies the offer.
- unread: none

## D007 Auto round off invoice and GRN amount
- pages looked: 6/6
- topics: MAIN_BILLING, GRN_PURCHASE, SETTINGS, PAY_NOW
- Invoice Settings, Payment Settings: `Round off Invoice amount and GRN`.
- Example: 199.34 stays; 199.52 to 199.67 round to 200. Limit 5 rounds to nearest 0 or 5.
- Pay Now: total 200.39. Save/Save & Print. Same rule on GRN.
- unread: none

## D008 Balance Sheet Financial Statement
- pages looked: 2/2
- topics: ACCOUNTS_FA, REPORTS, SETUP_HUB
- Set-Up Financial Accounts > Balance Sheet. From/To date, Use FPY To Get Book Value, Show Closing Stock.
- Left: Current liabilities, Profit And Loss, Loans & liabilities, Supplier Account. Right: Current Assets, Fixed Assets, Investments.
- unread: none

## D009 Bank Reconciliation
- pages looked: 4/4
- topics: ACCOUNTS_FA
- Set-Up > Banks > Bank Branch Manager > Manage Bank Reconciliation.
- Create Bank Reconciliation Details. Window fields: Reconciliation Date, Select Company, Select Bank Account, From/To, Bank Statement Closing Balance, Selected Debit/Credit, Difference, As on Date. Grid date, cheque number, amount, status. Mark Cleared if appears on both ledgers. Bank account statement vs system ledger.
- Unstated transactions mark Unclear. Click Save.
- Note: uncleared Carry forwarded next bank reconciliation.
- unread: none

## D010 Cash Register Amount Mismatch
- pages looked: 4/4
- topics: CASH_REGISTER, REPORTS
- Cash register total vs Sales Invoice Manager Grand Total can differ because cash register includes sales, sales return, payment received from customer, payment done to supplier, journal vouchers, and sales invoice amount.
- Sales Invoice Manager > View Cash Register Transaction.
- Set-Up Cash Registers > Cash Register Amount Details > Update Cash. Information: `All cash register's amount updated successfully.` OK.
- If cash register and Daily Sales Manager still mismatch, Daily Sales Manager focuses on Sales and Sales Return only.
- unread: none

## D011 Changes in Financial Transactions From Version 4063
- pages looked: 4/4
- topics: ACCOUNTS_FA, TAX, GST
- Maintain Input Output Tax button: sales FA uses Tax@10 Sales A/c and Tax@10 Payable A/c separately from Sales A/c / Petty Cash A/c.
- Sales return: Tax@10 Sales Return A/c.
- Purchase: Purchase A/c, Supplier A/c, Purchase Tax@10 A/c; amount credited to supplier is purchase + tax.
- Purchase return similar.
- Note: two Financial Transactions created for every tax, one for every tax.
- unread: none

## D013 Checklist for Software Performance issue
- pages looked: 3/3
- topics: HELP, CS_SYNC
- Standalone: Virus Protection/Antivirus, Windows Task Manager CPU/Disk, close unused apps, Administrative Tools Event Viewer, Task Scheduler.
- Client-Server: LAN vs internet, System Firewall, SQL idle timeout, auto close flag OFF, index rebuild.
- Mostly OUT_OF_APP_SCOPE OS/SQL. In-app: disconnected sync and SQL connection flags still count when those screens exist.
- unread: none

## D014 Clone or copy an existing sales Invoice
- pages looked: 5/5
- topics: SALES_INVOICE, MAIN_BILLING
- Set-Up 1st page Sales Invoice > Manage Sales Invoice. Select invoice, Clone.
- Invoice items load on Main Invoice Screen. Change quantity/price or add/remove items. Express Pay F5.
- Cloned invoice gets a new invoice number.
- unread: none

## D015 Cloud Offline Settings
- pages looked: 5/5 (p05 blank)
- topics: CS_SYNC, SETTINGS
- Cloud Offline Settings: Work As Disconnected Terminal; Work as Online/Offline Terminal (Work Offline when network is not available); Save Interval. Apply / Cancel.
- Work as Disconnected Client: Yes restarts app; login only local username and password.
- Online/Offline: Go offline / Yes. Restricted functionalities. Sync when online.
- Cash register prefix required: Add / Edit Cash Register Cash Register Prefix. Code Format for Invoice, Sales Return, Cash Register Prefix.
- unread: none

## D016 Collect credit card commission from customers - Multiple credit card terminals
- pages looked: 9/9
- topics: PAY_NOW, PAYMENT_GATEWAY, SETTINGS, HARDWARE_DEPENDENT
- General Settings: Use Multiple Credit Card Terminal; Use Multiple Types of Credit Cards. Invoice Settings: Collect Credit Card and Food Coupon Commission Expense from Customer. Apply.
- Pay Now Card tab: Add Card For Payment. Pending Amount, Amount, Card Holder Name, Bank Name, Approval Number (mandatory when bank swipe), Payment Gateway, Commission Amount, Commission.
- Credit Card Terminal Manager. Add Credit Card Terminal: Name, Number, Bank Name, Is Active, Allow Brothers Wholesale in SCV A/c, Financial Account. Create / Cancel.
- Total credit card amount = invoice amount + commission.
- unread: none

## D017 Change printer and sales invoice format while printing
- pages looked: 7/7
- topics: SETTINGS, PAY_NOW, REPORTS
- Invoice Settings: `Ask For Print Format And Printer On Every Print, Ask For Email Template On Every Send Email To Customer`. Apply.
- Pay Now Save & Print opens Format And Printer Setting: Pending Format / Sales Format / Sales Invoice Label / Sales Invoice Laser / Do not print, Select Printer, Apply (F8) / Cancel.
- unread: none

## D018 Convert multiple estimates to sales invoice
- pages looked: 5/5
- topics: ESTIMATE, MAIN_BILLING, PAY_NOW
- Set-Up 4th page Estimate Invoice > Estimate Invoice Manager. Multi-select estimates. Convert Multiple Estimates into Single Invoice.
- Main screen loads all estimate items. Qty/price/remove allowed. Express Pay / Pay Now. Save.
- unread: none

## D019 Could not save database backup
- pages looked: 1/1
- topics: HELP, INSTALL_LICENSE
- Message: Could not save database backup. C: drive / Desktop folder permissions. Folder Properties > Security > Edit > Everyone Full control.
- OUT_OF_APP_SCOPE OS permissions. In-app error text still original behaviour.
- unread: none

## D020 Customer Facing Display
- pages looked: 8/8
- topics: HARDWARE, SETTINGS
- Settings > Customer Facing Display. Welcome Screen: Welcome Message, Show welcome Message, Show shop Information, Change Font, Text Color, Image.
- In Progress: Show Logo, Show Total, Show Discount, Show Round Off, Show Tax Amount, Show Customer Details, Show Offer Details, Show Banner, Number of Line items, Show Total Quantity, Add Banner.
- Invoice Completion: Thank You Message, Delay Before Clear, Change Font, Text Color. Image for completion.
- Restart required.
- HARDWARE_DEPENDENT second display.
- unread: none

## D022 Customer or Supplier other pending amount showing a negative amount
- pages looked: 3/3
- topics: CUSTOMER, SUPPLIER, ACCOUNTS_FA, RECEIVE_PAYMENT
- Receive Payment / Make Payment Other Pending Amount negative after save. Cannot rectify from those screens.
- Financial Accounts > Add Financial Account, Account Type Balance Sheet, Account Group, Opening Balance, Save (F8).
- Add Financial Account Transaction: adjust pending with debit/credit. Save & Print (F5).
- unread: none

## D023 Daily Sales
- pages looked: 2/2
- topics: REPORTS, SETUP_HUB
- Set-Up 3rd page Daily Sales. From / To date, Get Data. Total sales amount in Total sales amount; Total sales return amount.
- unread: none

## D024 Data mismatch in Inventory
- pages looked: 3/3
- topics: STOCK, HELP
- Manage Stock mismatch: companies, Warehouse, Batch. Stock Transactions. Set-Up Manage Stock Wise Stock Detail. Stock Ledger vs Stock In and Stock Out transactions.
- Batch details along with stock.
- Closing stock restore by closing database and tutorial restore: do not restore old backup over live data.
- unread: none

## D025 Define AMC period
- pages looked: 9/9
- topics: ITEM, SERVICE_REPAIR, SALES_INVOICE
- Item Manager Add New Item. Provides AMC checkbox. AMC period months. Create.
- Sales invoice for AMC item. Pay Now Save Invoice.
- Set-Up AMC Management. Grid invoice, customer, start/end AMC dates. Purchase date and AMC end date.
- unread: none

## D026 Define loyalty program on item collection
- pages looked: 6/6
- topics: LOYALTY, CUSTOMER, SETTINGS
- Set-Up search Loyalty Points. Confirm: `There is no 'loyalty' program activated. Do you want to startup the 'loyalty' program now?` Yes / No.
- Loyalty Redemption Setting: Loyalty Points = 1 Store Credit 100; Minimum Loyalty Points to Redeem 100; expire checkbox; Expire After 100 Days. Create / Cancel.
- Confirm: `You have no 'loyalty points' allocation setting specified. Do you want to specified now?` Yes / No.
- Add New Loyalty Settings: name, Default, Start/End, Preference Weightage, Use for a Customer Group / Customer Collection, Referral Points, invoice range conversion factor, flat range. Save.
- Example invoice 1000 with 0.01 and 0.2 factors. Flat 10 points above 5000. 5000 invoice = 510 points.
- unread: none

## D027 Primary and secondary measuring unit
- pages looked: 6/6
- topics: ITEM, SETTINGS, MAIN_BILLING
- Settings General: Use Secondary Measuring Unit. Restart: `Secondary Measuring Unit will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Item Manager checkbox Has Secondary Measuring Unit. Edit Item Secondary Measuring Unit `...`.
- GRN and sales invoice Item Quantity: Primary Measuring Unit and Secondary Measuring Unit quantities. OK (F8) / Cancel.
- Pay Now Save.
- unread: none

## D028 Edit a sales invoice
- pages looked: 5/5
- topics: SALES_INVOICE, MAIN_BILLING, PAY_NOW
- Set-Up 1st page Sales Invoice. Manage Sales Invoice. Select invoice. Edit Sales Invoice.
- Selected invoice opens on Main Invoice Screen. Add/remove items, change qty, price, customer. Pay Now. Save.
- Existing invoice number kept.
- unread: none

## D029 Enforce OTP for Redeeming Loyalty Points
- pages looked: 5/5
- topics: LOYALTY, SETTINGS, CUSTOMER
- System Settings General Settings: `Enforce OTP for Redeeming Loyalty Points`. Apply. Select All Documents tab in general settings.
- Customer must have mobile.
- Manage Customer > Redeem Loyalty Points. Redeem Loyalty Points: Business Location, Customer Name, Email, Mobile Number, Current Loyalty Points, Current Store Credit, Minimum Loyalty Points To Redeem, Number of Loyalty Points For 1 Store Credit, Convert, Send OTP To Customer, OTP, Convert (F8) / Cancel.
- OTP emailed/SMS to registered mobile. Convert then OTP.
- unread: none

## D030 Missing files disconnected mode
- pages looked: 1/1
- topics: CS_SYNC, HELP
- Exact title: `The required files are missing in the application folder. You cannot work in disconnected mode`.
- Rename Terminal Active.Dat. Advanced Disconnected Sync / Force Complete Sync.
- CS in-app sync screens count. Pure folder rename is operator troubleshooting.
- unread: none
