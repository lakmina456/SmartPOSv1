# cbatch_25 visual findings

Investigation only. Every page image for D471 through D474 was opened (full page JPG). D471 is a non-identical `(1)` file and is not a duplicate of D472. Live original and SmartPOS were not opened.

## D471 How to know how many loyalty points a customer has (1)
- pages looked: 2/2
- contacts: 1
- topics: LOYALTY, CUSTOMER, MAIN_SCREEN
- Filename says loyalty points. The page title printed on page 1 is `How apply offer coupon to sales invoice`. The body steps are about loyalty points. Record the title mismatch.
- To know the number of loyalty points a customer has, follow the steps below.
- Step 1. Run HDPOS smart. Click on Set-Up button.
- Step 2. Go to Customers module. Customers window. Customer Group: Show All, Name, Description, Search. Sample groups Retail and Wholesale. Customer filters: Show Images, Show Only Customer With Pending Payment, Days, Show Active, Show Inactive, Not Show Inactive, Search. Columns start Customer Code, Name, Search Code, Customer Group Name, Is Enr... Loyalt.... Rows: C00007 Lakshman Rao Wholesale No; C00006 Mahesh Bhat Wholesale No; C00004 Natasha Jain Retail Yes selected; C00001 Nayana Singh Retail Yes; C00005 Shanti Vishwa Retail Yes; C00003 Sindhura Gowda Retail Yes.
- Step 3. From Customer Manager Screen, select a customer to view loyalty points and click on View Loyalty Transaction button from the Tool Strip. Tooltip on the second screenshot: View Loyalty Transaction.
- Step 4. In View Loyalty Transaction screen you can see the Current Loyalty Points of the customer. Loyalty Transaction Details. Company, Business Location, Customer sample Natasha Jain. From 09/03/2020 To 09/03/2020. View Details. Credit Total 0.00. Debit Total 0.00. Net Total 2,949.00. Opening Balance Cr. 2,949.00. Closing Balance Cr. 2,949.00. Grid columns Location Name, Customer Name, Transaction Date, Credit Points, Debit Points, Used Credit Points, Expir... Credi.... The transaction grid is empty on this screenshot. Refresh, Detailed report and Customer report icons are on the right.
- Step 5. You can also check loyalty points from main screen of HDPOS smart as shown below. On the main screen, select a customer in the Customer field. Sample Global Retails, Login HDAdmin, Cash Register S1 - Manager's Drawer, Invoice # Hyp-00028, Date 09/03/2020, Customer Natasha Jain.
- Step 6. Click on the Customer link button, you will see all the details of customer. Details popup: Customer Name Natasha Jain, Customer Since 23-05-2017, Mobile Number 9000000002, Email sample address on the screenshot, Birth Date, Phone Number, Anniversary Date, Address1 #15, Noman Chambers, Address2 M G Road, City Bengaluru, State Karnataka, Zipcode, GST No., Is Enrolled For Loyalty Points checked, Loyalty Number LN00006, Loyalty Point Balance 2,949.00, Advance Amount 0.00, Outstanding Balance 0.00, Credit Limit 0.00, Available Credit Limit 0.00, Equivalent Store Credit 29.49.
- unread: none

## D472 How to know how many loyalty points a customer has
- pages looked: 3/3
- contacts: 1
- topics: LOYALTY, REDEEM, CUSTOMER, MAIN_SCREEN
- Title: How to know how many loyalty points a customer has?
- To know the number of loyalty points a customer has, follow the steps below.
- Step 1. Run HDPOS smart. Click on Set-Up button from the Main Screen. Sample HD Variety Store, Login HDAdmin, Cash Register S1 - Manager's Drawer, Invoice # HD-00008, Date 31/10/2015.
- Step 2. From the 1st page of Set-Up, click on Customer. Welcome to Set-Up. Please make your selection from the left side. Tiles: Item, Receive Item, Stock, StockTransfer, Cash Register, Sales Invoice, Customer, Rcv Payment.
- Step 3. From Customer Manager screen, select a customer whose loyalty points you want to check. Click on Redeem Loyalty Points button from the Tool Strip. Manage Customer columns Customer Code, Name, Search Code, Customer Group Name, Is Enrolled For Loyalty Points, Loyalty Number. Rows: C00001 Srujana Yes LN00003; C00002 jolly blank blank; C00003 Jolly Yes LN00001; C00004 Branch Office Yes LN00004; C00005 Rajesh Reddy Regular Yes LN00005. Filters: Show Images, Show Only Customer With Pending Payment, Pending for more than Days, Show Active, Show Inactive, Show All, Search.
- Step 4. If the loyalty points are not enough to redeem, you will see a message box as shown below. Click on OK. Information: `"Deepa" only has "11.85" points, Minimum points that can be redeem are "1000". You cannot redeem any points at this time.` OK.
- Step 5. On the Redeem Loyalty Points screen you can see the Current Loyalty Points of the customer. Redeem Loyalty Points. Customer Name Deepa. Current Loyalty Points 11.85, highlighted. Current Store Credit 0.00. Minimum Loyalty Points To Redeem 1,000.00. Number of Loyalty Points For 1 Store Credit 100.00. Convert [11.85] points into [0.12] store credit. The Convert control is grey. Note: Loyalty points to redeem cannot be greater than current loyalty points. Loyalty points to redeem cannot be less than minimum loyalty points to redeem. Cancel.
- Step 6. You can also check loyalty points from main screen of HDPOS smart as shown below. On the main screen, select a customer in the Customer field. Customer Deepa is selected. Invoice # HD-00008, Date 31/10/2015.
- Step 7. Click on the Customer link button, you will see all the details of customer. Customer Details: Customer Name Deepa, Customer Since 28/09/2015, Mobile Number 9090909090, Email sample address, Birth Date, Phone Number, Anniversary Date, Address1, Address2, City, State, Zipcode. Advance Amount 1,03,000.00. Outstanding Balance 0.00. Credit Limit 50,000.00. Available Credit Limit 50,000.00. Is Enrolled For Loyalty Points checked. Loyalty Number LN00002. Loyalty Point Balance 11.85 highlighted. Equivalent Store Credit 0.12. Store Credit Balance 0.00. Secured Balance 0.00. Customer Purchase History, Restore Loyalty Points (F8), Cancel.
- D472 is not the same document as D471. D472 uses Redeem Loyalty Points and the Deepa minimum-points message. D471 uses View Loyalty Transaction and Natasha Jain balance 2,949.00.
- unread: none

## D473 How to limit back date transactions till a particular day of a month
- pages looked: 5/5
- contacts: 2
- topics: BACK_DATE, GENERAL_SETTINGS, DOCUMENT_DATE
- Title: How to limit back date transactions till a particular day of a month?
- Sometimes, you may need to back date entries such as sales invoices or received item entries or JVs etc when you forget to do that. This can be done in HDPOS smart by editing the date and number of documents.
- To limit your back date transactions to a certain period, follow the steps below:
- Step 1. Run HDPOS smart. Click on Set-Up button in the main screen. Sample Hyper Drive Fashions, Login HDAdmin, Cash Register 01 - Manager's Drawer, Invoice # Hyp-00024, Date 27/03/2020.
- Step 2. Go to 4th page of Set-Up and click on Settings. From System Settings screen, click on General. Settings tiles include Invoice, Printer, Currency, Technical, General highlighted, Date Settings, Backup, Email, Weighing Scale, Code Format, FA Fields, Item Fields, Customer Fields, Supplier Fields, Customer Item Fields, Rearrange, Cloud Settings, Pole Display, User Interface, Online Shop, FA Setting, Category Tree, SMS Settings, Appointment Fields, Additional Licenses, Employee Fields, Time Token. Side includes Settings, Estimates, Deliveries, Data Movement, Make Plans, Customer State..., Customer Rela..., SMS, Databases, Access Requests, Schedules, AMC Manageme..., Tax Structures, Companies, CR Sessions, Balance Sheet.
- Step 3. From General Settings screen, click on Application Tab. Under Back Date section, check the checkbox "Use Back Max Date Period". You will see 2 radio buttons that are enabled. Number of Days and Calendar Date of Month.
- General Settings Application tab captions visible: Logo Setting, Change Logo, Remove Logo, Idle Time For Logout 300 Minutes, Startup Windows Billing Window, Warn To Change HDAdmin Password, Warn to change SQLite Database to SQL Server, Remind Database Backup, Login Only With Password, On Screen Numppad Keyboard, Show When Keyboard is Not Connected, Always Show, Never Show, Financial Year Day 01 Month 04, Apply date to existing records. Back Date: Use Max Back Date Period, Number of Days, Calendar Date of Month, Day in Month. Weighing Scale Barcode Sticker Settings: Prefix Length 0, Barcode Prefix W, Barcode Includes Prefix checked, Item Barcode Length 6, Qty Length in Barcode 6, Decimal Points in Qty 3, CheckSum Length 0, Total Barcode Length 12, Presets For Phoenix Scales. Apply / Cancel. The Application tab spells Numppad.
- Step 4. Calendar Date of Month: Select this radio button you will see a text box beside this field is enabled. Enter the day in Month here. Click on Apply.
- Sample on page 4: Use Max Back Date Period checked, Calendar Date of Month selected, Day in Month 14.
- For Example, if you enter 14 here that mean the date can be back date till this month's 14th date starting from current date in the application. You cannot backdate to 13th date of this month.
- I tried to change date of Sales Invoice from the main screen.
- Today's date is 31st March 2020 and the Calendar date of month is 14. Main screen shows Invoice # Hyp-00024 and Date 31/03/2020.
- You can backdate the document date till 14th of this month. Change the Date and click on OK.
- Edit Document Number And Date: Prefix Hyp-I, Number 24, Change Number unchecked, date field 13/03/2020 11:44 AM, Change Date checked, Sample Code Hyp-I00024, Remember this Change unchecked, Reload Invoice unchecked, OK / Cancel.
- You will see the following message box. Information: `Max back date is "14/03/2020",you can not back date lesser than "14/03/2020".` OK. The message has no space after the comma.
- unread: none

## D474 How to limit back date transactions to a certain number of days
- pages looked: 5/5
- contacts: 2
- topics: BACK_DATE, GENERAL_SETTINGS, DOCUMENT_DATE
- Title: How to limit back date transactions to certain number of days?
- Same opening text as D473 about back dating sales invoices, received item entries or JVs by editing date and number of documents.
- To limit your back date transactions to certain number of days, follow the steps below:
- Step 1. Run HDPOS smart. Click on Set-Up button in the main screen. Same Hyper Drive Fashions sample, Invoice # Hyp-00024, Date 27/03/2020.
- Step 2. Go to 4th page of Set-Up and click on Settings. From System Settings screen, click on General.
- Step 3. From General Settings screen, click on Application Tab. Under Back Date section, check the checkbox "Use Back Max Date Period". You will see 2 radio buttons that are enabled. Number of Days and Calendar Date of Month. Page 3 screenshot still shows Calendar Date of Month selected and Day in Month blank; the later page is the Number of Days example.
- Step 4. Number of Days: Select this radio button you will see a text box beside this field is enabled. Enter the number of days here. Click on Apply.
- Sample on page 4: Use Max Back Date Period checked, Number of Days selected, value 5.
- For Example, if you enter 5 days here, that means the date can be back dated to only 5 days starting from current date in the application. You cannot backdate for more than 5 days.
- I tried to change date of Sales Invoice from the main screen.
- Today's date is 31st March 2020 and the number days are 5. Main screen Date 31/03/2020, Invoice # Hyp-00024.
- You can backdate the document date to 30, 29, 28, 27 and 26. Change the Date and click on OK.
- You cannot backdate to 25th.
- Edit Document Number And Date: Prefix Hyp-I, Number 24, Change Number unchecked, date 25/03/2020 12:11 PM, Change Date checked, Sample Code Hyp-I00024, OK / Cancel.
- You will see the following message box. Information: `Max back date is "26/03/2020",you can not back date lesser than "26/03/2020".` OK. With 5 days from 31/03/2020 the earliest allowed date in the message is 26/03/2020, which matches the step text that 25th is refused.
- unread: none
