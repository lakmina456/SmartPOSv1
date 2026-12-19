# cbatch_08 visual findings

Investigation only. Every contact sheet in cbatch_08 was opened. D211 page 5 is text-only. Live original and SmartPOS were not opened. D214 is a byte-identical duplicate of D215 and was not re-rendered.

## D204 How to check Profit and Loss account's drill down
- pages looked: 7/7
- topics: ACCOUNTS_FA, SETUP_HUB
- Set-Up 4th page Profit and Loss. Select Company. From/To. View Details.
- Drill: double click an Account Group such as Purchase Accounts, then View Ledger, then View Details, then double click a ledger row to open the original transaction. FA transaction Save / Save & Print / Cancel.
- Closing Stock checkbox unchecked. Net Profit when the difference is positive, Net Loss when negative.
- Page 7 is a short note only.
- unread: none

## D205 How to check raw material stock availability of an item
- pages looked: 4/4
- topics: BOM_MAKE, STOCK, SETUP_HUB
- Set-Up Items. Item must have Has BOM. Add New Make Plan.
- Make Plan: Select Business Location, Barcode, Item Name, Search Code, Status Planning, Date. Check stock Available button. Current Quantity, Required Quantity, Short Quantity. Quantity to be made Enter.
- Select Warehouse check stock. Current stock from selected warehouse.
- Make Quantity calculated.
- Total Purchase Price and Total Cost shown. Note Total Purchase Price should be zero if item has Required Quantity less than zero.
- unread: none

## D206 How to check SQL Server 2008 is running
- pages looked: 4/4
- topics: INSTALL_LICENSE, OUT_OF_APP_SCOPE
- Windows Run services.msc. SQL Server (MSSQLSERVER) or SQL Server (SQLEXPRESS). Status Running or Started. Start service if not running.
- unread: none

## D207 How to check stock ledger of an item
- pages looked: 3/3
- topics: STOCK, SETUP_HUB
- CUSTOM_FONT; rendered pages readable.
- Set-Up Stock Ledger. Company. Warehouse. Item. From/To. View Details.
- Checkboxes: Opening Stock and Closing Stock quantity; Show only stock Correction Transactions; Show only Dump and Write Transactions; Show only stock Transfer Transactions.
- unread: none

## D208 How to check the age of a GRN
- pages looked: 3/3
- topics: GRN_PURCHASE, SETUP_HUB
- CUSTOM_FONT; rendered pages readable.
- Set-Up GRN. GRN Manager. GRN Age column shows days before which the GRN was created.
- unread: none

## D209 How to check the availability of an employee for an appointment
- pages looked: 4/4
- topics: APPOINTMENT_SALON, SETUP_HUB
- Set-Up 4th page Appointment. Appointment Manager. View Appointment Availability.
- Appointment Availability: Start Date, End Date, Employee, Start Time, End Time, Show availability only if complete time slot is available, Check Availability. Close.
- Details: employee, duration, Start, available.
- unread: none

## D210 How to check the computer id
- pages looked: 1/1
- topics: INSTALL_LICENSE, HELP
- CUSTOM_FONT; rendered page readable.
- Soon after install, computer id is on the registration window. In trial period, computer id is on the Continue Trial window. After start, Set-Up About Us.
- unread: none

## D211 How to check trial balance drill down
- pages looked: 5/5
- topics: ACCOUNTS_FA
- Set-Up 4th page Trial Balance. Select Company. From/To. View Details.
- Double click Account Group. View Ledger. Double click a row to open the original transaction. Purchase invoice Save / Save & Print / Cancel.
- Trial Balance drill down gives account credit and debit details. Left hand side you can see Expenses and Purchase amount. On the right hand side you can see Assets, Liabilities and Sales amount. If difference is negative it is Net Loss.
- Page 5 text: same drill down of every account group and its accounts.
- unread: none

## D212 How to check Trial Balance Financial Statement
- pages looked: 3/3
- topics: ACCOUNTS_FA
- CUSTOM_FONT; rendered pages readable.
- Trial Balance. Select Company. From/To. View Details. Print.
- View ledger of the selected account group. Double click to see FA details of the selected account group. Double click a ledger row for the original transaction.
- unread: none

## D213 How to choose the correct field type for user fields
- pages looked: 1/1
- topics: SETTINGS
- Field types: Text; Numbers; Fractional Numbers; Date Time; Lookup Value; Checkbox; Alternate Barcodes (item fields only).
- Lookup values predefined, later a selection at the item, whenever a selection is to be made.
- unread: none

## D215 How to clear a cheque that has attracted penalty (Adjust Cheque Amount)
- pages looked: 8/8
- topics: RECEIVE_PAYMENT, ACCOUNTS_FA, CUSTOMER
- Set-Up 2nd page Cheque. Cheque Manager. Select cheque with Pending Invoice Detail. Pending Amount column displays the pending amount.
- Adjust Amount column, enter the penalty amount as pending amount, adjusted penalty amount. Click on Adjust Balance link to Adjust Balance Column.
- Note: You can clear the cheque but the invoice status will still remain pending till we do a receive payment and clear the penalty amount.
- Receive Payment. Add Receive Payment. Select customer, Select Invoice which has pending amount. required mode of payment, Save.
- FA transaction entry. Invoice payment status cleared.
- unread: none

## D216 How to clear Other Pending Amount of a supplier
- pages looked: 6/6
- topics: SUPPLIER, RECEIVE_PAYMENT
- Set-Up Supplier. Add. Change button in the Financial Account section to enter an opening balance. Manage Opening Balance. Opening Balance. Save.
- Clear Other Pending Amount. Add. Select supplier. Select previous pending amount as down as Other Pending Amount. Current Payable Amount. Select the payment mode. Save.
- Success: `Your payment has been completed successfully.` OK.
- Information: `Cleared other Pending amount with the Supplier is : "500".` OK.
- unread: none

## D217 How to clear pending payments of a customer made in two companies
- pages looked: 12/12
- topics: CUSTOMER, RECEIVE_PAYMENT, SETTINGS
- Set-Up 4th page Company. Manage Company. Add Company. Add New Company: Company Name, TIN Number, Alternate Company Name, Contact Details, Address Line 1, Address Line 2, City, State, Country, Pin, Phone Number, Mobile Number, E-Mail, Website. Create / Cancel.
- Business Location: Add Business Location in Manage Business Location. You can see the two business locations of two companies as shown below.
- Receive Payment from Pay Now: Approved Pending payment mode.
- Confirm: `Are you sure you want to switch the user?` Yes / No.
- Select Company: select second company. Login.
- Select the other company's business location. Receive Payment. Approved Pending payment mode. Save Invoice.
- Set-Up Receive Payment. Add Receive Payment. Select customer. Invoice Info section. Save.
- Set-Up 2nd page FA Transaction. Manage FA Transaction. You can see that FA details of the above receive payment over transaction made from Hyper Drive Variety Store business location.
- unread: none

## D218 How to clear supplier pending payments through our bank account or any other account
- pages looked: 3/3
- topics: SUPPLIER, ACCOUNTS_FA
- STEP 1: Create a bank account in HDPOSsmart to create a financial account. STEP 2: Pay Supplier through Financial Account Mode of payment.
- Set-Up Pay Supplier. Manage Payment to Supplier. Add. Select the supplier whose payment you want to clear. Select the invoices whose payment details in the grid below. Select the invoices which you want to clear. In the Payment Detail section click on Financial Account Tab.
- Select account name in Credit Financial Account (this will show you all the financial accounts created except petty cash).
- Note: The Selected financial account will get a Credit and the Supplier account will get a debit. Save.
- unread: none

## D219 How to clone an offer
- pages looked: 8/8
- topics: OFFER, SETUP_HUB
- Set-Up 3rd page Offers. Offer Manager. Select offer. Clone. Information: `Your offer is cloned successfully.` OK.
- Clone name ends with `- Copy of`. View Offer. Edit Offer.
- Change date and time, Is Repeated checkbox, days and time for the offer, offer name. Change the business location and customer groups that are applicable for offer.
- Change item quantity or discount amount. Update.
- Note: if the offer type is Buy X Get Y free/Free item on invoice then you want to edit the offer, clone it and edit the clone. If Discount on Category/Discount on invoice Amount, cloning the offer is optional.
- unread: none

## D220 How to close database in financial year end
- pages looked: 1/1
- topics: ACCOUNTS_FA, SETTINGS
- CUSTOM_FONT; rendered page readable.
- Set-Up Databases. Click on 'Close Current Database' button from tool strip. Select the 'Closing Date' till which you want to close the database. Name of Closed Database. Enter the Description if required. Select checkboxes: Bring Documents; Do Not Bring Documents. Database backup warning. Save.
- unread: none

## D221 How to Collect Partial Penalty From Customers
- pages looked: 7/7
- topics: RECEIVE_PAYMENT, CUSTOMER
- Set-Up Receive Payment. Add Receive Payment. Select customer. Select invoices. Enter partial penalty amount in Adjusted Amount. Adjusted Penalty Amount is being collected from the customer in the Adjusted Penalty Amount column. Observe that the total amount is the sum of the Adjusted Amount and the Adjusted Penalty Amount. Select payment mode. Save.
- unread: none

## D222 How to Collect Penalty From Customers
- pages looked: 5/5
- topics: RECEIVE_PAYMENT, CUSTOMER, SETTINGS
- Penalty settings done. Receive Payment manager calculates penalty.
- Set-Up Receive Payment. Add. Select customer. Select pending invoices. The three columns Penalty Amount, Actual Penalty Amount and Adjusted Penalty Amount are shown.
- Penalty Amount: shows the penalty amount calculated according to the penalty settings defined.
- Actual Penalty Amount: editable. You can specify the penalty amount that you intend to collect from the customer.
- Adjusted Penalty Amount: if the customer is paying only a part of the total penalty amount being charged, enter the penalty amount that is being paid in this column. The difference between the actual penalty amount and the adjusted penalty amount will be added to the remaining invoice amount for the calculation of the interest for subsequent payments.
- Penalty Calculation button. Penalty Calculation window: Name, Payment Term Days, Interest, Interest Period, Interest Period Segment, InvoicePendingAmount, Penalty Calculation, Interest Amount, Close.
- Payment term Days. Interest Period. Interest. Interest Period Segment. Invoice Pending Amount. Remaining Penalty Amount. Is Compound Interest.
- unread: none

## D223 How to configure HDPOS smart to Login only with password
- pages looked: 3/3
- topics: SETTINGS, HELP
- Set-Up 4th page Settings, General. General Settings. Application section. Login Only with Password. Apply.
- Restart. PIN screen with masked PIN, OK / Cancel. If using touch screen monitor then touch on Pin field, keypad to enter password, Done.
- Do not copy vendor default credentials into SmartPOS.
- unread: none

## D224 How to configure idle time-out setting for IIS
- pages looked: 4/4
- topics: CS_SYNC, OUT_OF_APP_SCOPE
- IIS Manager Application Pools, Advanced Settings, Idle Time-out (minutes) default 20, change to 900. For IIS 5 Default Web Site Properties Home Directory Configuration. Application Configuration Options tab Enable session state Session timeout 20 minutes.
- unread: none

## D225 How to configure Paytm All-In-One Payment link
- pages looked: 6/6
- topics: PAYMENT_GATEWAY, PAY_NOW, SETTINGS
- Set-Up 4th page Settings, General. Settings module Enable Paytm Interface. Apply.
- Restart: `Paytm interface setting will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Payment Through All in One Payment Request (Payment Link) is active.
- Pay Now. Paytm tab. Check `Payment Through All in One Payment Request (Payment Link)`. Payment Amount. Paytm Payment.
- Pay Now screen: `Checking Paytm Payment Status, Please wait...`
- Customer receives SMS payment link. After customer pays, Pay Now screen closes and invoice saved.
- View Paytm Transactions link on Pay Now. Paytm Transaction Manager.
- HARDWARE_DEPENDENT / payment gateway.
- unread: none

## D226 How to configure Paytm Dynamic QR Code
- pages looked: 8/8
- topics: PAYMENT_GATEWAY, PAY_NOW, SETTINGS
- Settings General Enable Paytm Interface. Apply. Same restart message as D225.
- Payment Through Dynamic QR Code is active.
- Pay Now Paytm tab. Check Payment Through Dynamic QR Code. Payment Amount. Paytm Payment. Dynamic QR displayed.
- After payment, status `Retry Payment Response`. Click. Message payment received successfully.
- Confirm: `Do you want to close this window ?` Yes / No.
- View Paytm Transactions. Paytm Transaction Manager.
- HARDWARE_DEPENDENT / payment gateway.
- unread: none

## D227 How to configure Set-Up window as startup window
- pages looked: 2/2
- topics: SETTINGS, SETUP_HUB
- Set-Up Settings, General. Application tab. In Application pin Windows as Setup Window as Startup Window. Apply.
- Restart. Set-up window is startup window.
- Note: Any changes made to startup window, will require a restart of the HDPOS smart. Any changes made to startup window are user (login) specific.
- unread: none

## D228 How to convert a simple item to a manual batch item
- pages looked: 3/3
- topics: ITEM, BATCH
- Set-Up Items. Manage Items. Edit. Has Manual Batch. Update.
- Change Batch Related Stock Warning Message: `Do you want to move existing stock in blank Batch ?` Yes / No.
- Note: This operation converts Existing stock in blank batch (Stock with no batch number and expiry details). Existing stock in blank batch. Show Batch Details window.
- unread: none

## D229 How to convert a simple item to an Auto batch item
- pages looked: 3/3
- topics: ITEM, BATCH
- Same path as D228 but checkbox Has Auto Batch. Same confirm `Do you want to move existing stock in blank Batch ?`
- unread: none

## D230 How to convert an advance booking document into sales invoice
- pages looked: 6/6
- topics: ADVANCE_BOOKING, SALES_INVOICE
- Set-Up 5th page Advance Booking. Manage Advance Booking. Select document. Convert Advance Booking to Invoice. Advance Booking window. Pay Now. Save Invoice.
- Advance Booking Manager shows Is Closed status. Closed: Advance Booking Documents entry as Yes for which you made a sales invoice.
- Show Linked Documents. Creation Date. Created By. Hide Linked Documents.
- unread: none

## D231 How to convert an existing Report to an Excel Report
- pages looked: 8/8
- topics: REPORTS
- Set-Up 2nd page Report. Reports. Clone. Modify Report. Report Layout. Define Report Layout Form. Rename report to Item Sales Report(Basic)_Excel. Hot key as Ctrl + E. Define Report Layout.
- Report Layout Designer Form. Save. Remove Layout warning: `Do you want to lose this report layout completely?` Yes / No.
- Update. Run. Preview. Save. Excel file opens.
- unread: none

## D232 How to convert food coupon amount of a cash register to cash amount
- pages looked: 6/6
- topics: CASH_REGISTER, ACCOUNTS_FA
- Current Cash Register Amount Details. Number of credit card etc. Current Food Coupon Amount.
- Set-Up 2nd page Financial Transaction. Add New Financial Account Transaction. Enter the food coupon amount that you want to transfer back to cash register. Select the bank account from which you want to transfer. Select the account and Cash Register to which you want to transfer. Narration: Transferring Food coupon amount back to Cash Register. Save & New (F9) / Cancel.
- Current Cash Register Amount Details: food coupon amount reduced and cash amount increased.
- Also step 1: Cash Register Transfer. Current Cash Register Amount Details. Add New Cash Transfer. Transfer to Cash Register. Bank Account. Cash Amount field. Select Card for Transfer. Select Cheque for Transfer. Save.
- unread: none
