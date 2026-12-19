# cbatch_19 visual findings

Investigation only. Every page image for D431 through D440 was opened (full page JPG). D437 contacts c01–c04 were also opened. Live original and SmartPOS were not opened. D434 and D436 are different files (SHA-256 47f5449b6b29337e88885ece4b05e84061c35ca6272846be0d2640732e29d412 vs eb5b5e5e35476803099d683ad34588c6212ae784917cea4a45bd22af085b2141). Their screenshots are nearly the same; both were read.

## D431 How to generate a Purchase Order for stock below reorder level
- pages looked: 5/5
- contacts: 2
- topics: STOCK, PURCHASE_ORDER, REORDER
- Set-Up 1st page Manage Stock.
- Manage Stock title. Warehouse Wise Item Stock. Check `Show only Items to be reordered`.
- Other checks: `Do Not Show Stock Correction Warehouses`, `Include quantity from pending PO's`, `Do not Show Zero Stock`, `Show Images`.
- Warehouse pane columns: Business Location Name, Warehouse Name. Sample HD Fruits / HD Fruits, HD Fruits-Stock Correction, Hyper Drive Grocery Store / Hyper Drive Grocery Store-Stock Correction. Total Records 6.
- Item pane columns: Name, Barcode, Current Quantity, Minimum Quantity, Maximum Quantity.
- Sample: Kissan Tomato Ketchup Day Pack T00059 qty 5 min 10 max 30; Zespri Banana T00003 qty 9 min 10 max 30. Total Records 3.
- Buttons under the checkbox: Generate PO, Generate PO for all Items, Generate Stock Request, Generate Stock Request for all Items.
- Generate PO uses the selected item. Generate PO for all Items uses all listed items.
- `Select Supplier For PO`: Business Location, Last Supplier, Preferred Supplier, No Supplier, Last least-price supplier, Consider purchases since date, Delivery Location. OK / Cancel.
- Last Supplier: last purchase supplier. Different last suppliers make multiple Purchase Orders.
- Preferred Supplier: from item definition.
- No Supplier: supplier chosen later, before save.
- Last least-price supplier: lowest price among last purchases. Consider purchases since date limits the date range.
- NOTE: Last Supplier, Preferred Supplier, or Last least-price supplier auto-creates the PO. No Supplier opens `New Auto Generate General PO` with the items; supplier must be chosen before save.
- Purchase Orders is on the 2nd page of Set-Up.
- Columns: PONumber, POStatus, POType, PODate, Supplier Name, Created By.
- Sample Hyp-P00004, Waiting for PO, General PO, 06/06/2019 06:36 PM, National Traders, HDAdmin. Total Records 4.
- Filters: Show All, Show Active, Show Pending, Show Complete, Auto Generated.
- unread: none

## D432 How to generate customer specific coupon(s)
- pages looked: 3/3
- contacts: 1
- topics: COUPON, CUSTOMER, OFFER, EMAIL_SMS
- Set-Up 5th page Coupon. Manage Coupon. Add New Coupon.
- Manage Coupon columns: Coupon Name, Offer Name, Coupon Number, Offer Expiry Date, Coupon Status, Coupon Creation Date, Allowed Use.
- Add Coupon Details: Coupon Name `Discount on Invoice Amount`, Offer `5% Discount On Invoice Amount greater than Rs. ...`, Start Date 21/07/2016, End Date 21/07/2016, Description `Discount on invoice amount greater than Rs. 2000 is 5%`.
- Coupon Usage: Use Unlimited Number of Times / Use Fixed Number of Times 1.
- Coupon Generator: Specify Number of Coupon / Customer Specific Coupons. Generate Coupons (F8) / Cancel.
- Customer Manager: Apply to All Customers, Apply to Selected Customers, Cancel.
- Sample customers C00002 Ranjith Gudda, C00001 Suman Chaudhary. Total Records 2.
- Coupon Generate Details columns: Coupon Name, Coupon Number, Offer Associated, Customer Name, Customer Code, Mobile Number, Email.
- Sample row: Discount on Invoice Amount, PKUI451A1Z1V, 5% Discount on..., Ranjith Gudda, C00002, 9447975490.
- Buttons: Generate & Send Email/SMS, Generate & Send Sms, Generate Only (F8), Cancel.
- unread: none

## D433 How to generate E-Way bill excel file from HDPOS smart
- pages looked: 4/4
- contacts: 1
- topics: GST, EWAY_BILL, SALES_INVOICE, EXPORT
- Under GST, transporters should carry an E-Way Bill for Intra State movement of goods.
- Transport of goods of more than Rs. 50,000, either in a single invoice or as a sum of all invoices in a vehicle, cannot be made by a GST registered person without an E-Way bill.
- E-Way Bill can be generated from the E-Way Bill Portal. HDPOS exports an excel file that can be uploaded to generate the EBN.
- Sales Invoices on the 1st page of Set-Up. Select the invoice(s). Generate E-Way Bill.
- Manage Sales Invoice Total Records 23.
- Notes: Sales Invoice must have customer. Multiple invoices only if they have the same customer.
- `E-Way Bill Transport Detail`: Transport Mode Road, Vehicle Type Regular, Distance 310, Transport Name Karnataka Transport Service, Transport ID/GSTIN 129015, Vehicle No KA12345, Transport Document No KA-T0001, Transport Document Date 25/09/2018. Generate Excel / Cancel.
- Save As type `Excel Workbook(*.xlsx)`. File name SalesInvoice List.xlsx. Path `E:\E-way Bill Details`.
- Success: `"Sales Invoice" was saved successfully as "E:\E-way Bill Details\SalesInvoice List.xlsx".` OK.
- Excel columns include SUPPLYTYPE Outward, SUBTYPE Supply, DOCTYPE Tax Invoice, FROM_OTHERPARTYNAME Hyper Drive Grocery Store, FROM_GSTIN 29AUKN479632225.
- Product columns include PRODUCT, DESCRIPTION, HSN, UNIT, QTY, ASSESABLEVALUE, TAXRATE(S+C+I+CESS).
- Assesable Value is the Item Basic Total. TAXRATES format SGST+CGST+IGST+CESS. TAXINVOICEVALUE is the Sales Invoice total.
- Transport columns: TRANSMODE, DISTANCE, TRANSNAME, TRANSPORT ID/GSTIN, TRANSDO, TRANSDATE, VEHICLENO, VEHICLETYPE.
- Upload the excel to the E-Way Bill portal. EBN is made available to the Supplier (Business Location), Recipient (Customer), and the Transporter.
- unread: none

## D434 How to generate offer coupons with user defined coupon numbers
- pages looked: 3/3
- contacts: 1
- topics: COUPON, OFFER
- Title: How to generate offer coupons with user defined coupon numbers. Intro text: `To create auto incremented coupon numbers, follow the steps below.`
- Set-Up, Coupons module. Manage Coupon. Add Coupon.
- Add Coupon Details: Coupon Name HD Coupons, Offer `Rs 100 off on Purchase Worth 2000`, Start Date 01/07/2017, End Date 30/04/2022, Description `Rs 100 off on Purchase Worth 2000`.
- Coupon Usage: Use Unlimited Number of Times / Use Fixed Number of Times 1.
- Coupon Generator: Customer Specific Coupons / Specify Number of Coupons. Number of Coupons 10. Generate Coupons (F8) / Cancel.
- Offer: select the offer from Offer Manager for which coupons are created.
- Use Unlimited Number of Times: coupon can be used unlimited times.
- Use Fixed Number of Times: enter the number of times beside this option.
- Coupon Generate Details first generates random coupon numbers. Sample: 3GJFCWBB7A, XC6NLVMRJV, 6KYGXMNVZ1, RLF24SRXY0, SPSBA2V9N7, W48J7TUBU5, HRMGUL7EU4, EZ2UDT3XG4, YPHGEWM64L.
- Click the coupon number field and enter a number. Sample HDOS01.
- Auto Increment Coupon Numbers toolbar button. Then click Generate.
- Coupons grid: HDOS01 through HDOS06 visible. Offer Expiry Date 30/04/2022 11:59 PM. Status Created. Coupon Creation Date 06/03/2020 03:51 PM. Allowed Use 1.
- unread: none

## D435 How to generate salary statement in HDPOSsmart
- pages looked: 5/5
- contacts: 2
- topics: SALARY, PAYROLL, ACCOUNTS_FA, EMPLOYEE
- Title: How to generate salary statement for the employees?
- Set-Up search `Salary statement`. Salary Rules and Salary Statement tiles.
- Manage Salary Statement Sheet. Business Location Hyper Drive Super Mart. Month August, Year 2017. Create New Salary Statement Sheet.
- Create Salary Statement Sheet: Define Calender, Days in Month 30, Weekly Off 1, Declared Holidays 1, Working Days 30, Today’s Date 17/07/2017. Min Wages (Skilled) 0.00, Min. Wages (Semi-Skilled) 0.00, Min. Wages (Un-Skilled) 0.00.
- Employee grid before calculate: Employee Name, Employee Code, TDS, Worked Days, Pay Slip Worked Days, Available Casual Leave, Casual Leave (Casual Leave), Absent Days. Sample Ashok Reddy E00006 Worked Days 0. Buttons Add / Save (F8) / Cancel.
- After entering worked days and leaves, Recalculate Salary. Columns then include Gross Salary, Deduction, Net Salary, Round Off Amount, NetSalaryAfterRoundoff.
- Sample after recalc: Ashok Reddy E00006 Worked Days 31, Pay Slip 31, Available Casual Leave 4, Deduction 1,140.00, Gross 15,000.00, Net 13,860.00. Ananth Murthy E00004 Gross 13,000.00 Deduction 760.00 Net 13,860.00. Asha Kumari E00003 Gross 18,000.00 Deduction 1,368.00 Net 16,612.00. Ashish Kumar E00002 Gross 19,356.84 Deduction 1,503.00 Net 17,851.84. Totals Gross 65,000.00 Deduction 4,770.00 Net 61,250.00 NetSalaryAfterRoundoff 61,250.00. Add / Save (F8) / Cancel.
- Gross Salary, Deductions, Net Salary are described.
- Double-click Employee Name for Show Employee Attendance Details.
- Sample Ananth Murthy, Attendance Month May, 2017: Gross Salary 15,000.00, Net Salary 13,860.00, Basic Salary 8,593.74, Work Days 30, Minimum Wages 0.00. View Salary Definition.
- Salary Parts: Medical Allowance 1250, DA 859.38, HRA 4296.88. Salary Parts Total 6,406.26.
- Salary Deductions: PF Deduction 1134. Employee Contributions Total 1,140.00. Employer Contribution Total 1,299.00.
- Loan Amount 0.00, LIC Policy Amount 0.00, TDS Amount 0.00. Work Days 30.00, Pay Slip Worked Days 30.00, Absent Days 0.00, Unpaid Days 0.00. Other Defined Leaves: Casual Leave Days 1. Close.
- Confirm FA Effect: `Are you sure you want to apply the FA effects with this salary statement sheet for payslip ?` Yes / No.
- If necessary FA accounts are not assigned: Error `"SALARY PETTYCASH" account is not set in FASetting` and `"EMPLOYEE TDS PAYABLE" account is not set in FASetting`. Send Error to Support Team... / Close.
- Confirm: `Do you want to set account in salary FA setting?` Yes / No.
- Salary FA Settings: Salary, Bonus Expense, Ex-Gratia, Gratuity, Incentive Expenses, Overtime Salary Expenses, Production Incentive Expense, Salary Petty Cash, LIC Policy Payable, Employee TDS Payable, each with Assign. Salary Expense Account Setting: Business Location Hyper Drive Super Mart, Petty Cash A/c (Hyper Drive Super Mart) Change. OK.
- Linked tutorial `How to assign salary expense and other financial accounts for salary statement in HDPOS smart` was not downloaded.
- Manage Salary Statement Sheet after save, month August: Status Saved. Columns Employee Name, Month, Days Worked, Payable Days, Absent Days, Status, Gross, Basic, Net. Total Records 4.
- unread: none

## D436 How to generate specific number of coupons
- pages looked: 3/3
- contacts: 1
- topics: COUPON, OFFER
- Title: How to generate specific number of coupon(s)? Intro: `To generate specific number coupons, follow the steps below.`
- Same Coupons / Add Coupon Details flow as D434. Coupon Name HD Coupons, Offer `Rs 100 off on Purchase Worth 2000`, dates 01/07/2017 to 30/04/2022, Specify Number of Coupons 10, Generate Coupons (F8).
- p02 field explanations match D434, including Use Unlimited / Use Fixed Number of Times, Customer Specific Coupons, Specify Number of Coupons.
- Coupon Generate Details first shows random numbers, same sample set as D434.
- p03 heading: Generate my own Coupon Numbers. Enter own number HDOS01. Auto Increment Coupon Numbers. Generate. Coupons grid HDOS01–HDOS06, Status Created, Allowed Use 1.
- Not a byte duplicate of D434. Title and intro differ. Screenshots and steps are otherwise the same user-defined / auto-increment flow.
- unread: none

## D437 How to get started with HDPOS smart
- pages looked: 16/16 (full page JPG this pass; contacts c01–c04 also opened)
- contacts: 4
- topics: INSTALL_LICENSE, LOGIN, MAIN_BILLING, CASH_REGISTER, OFFERS
- Already summarised in parent_manuals.md. This pass reopened all 16 pages.
- p01: Logging in, Create shop (Business Location), Invoice screen. Continue trial shows Computer Id and trial days left.
- p02 Continue Trial: `Thank you for trying HDPOSsmartV2.SA`. `You have "15" more days left to try this software. Your trial key expires on "20 Jun 2019".` Your Computer Id is : KEVEBZ6M1. Continue Trial / Enter License Key. Contact Support@HyperDriveSolutions.com.
- p03 End User Licensing Agreement. I accept / I do not accept. OK / Cancel. Login User Name HDAdmin. Note default login HDAdmin / Password: @HDAdmin.
- p04 Startup Database: Start With Sample Database / Start With Blank Database. Confirm `Do you want to start with a blank database?` Yes / No. Note: blank database shop name, items, customers must be entered manually. Sample steps: business type, database, description, `.bak`, Download and Apply.
- p05 Sample Databases: Select Your Business Type, Search, Database Name, Sub Business Type, Language, Version, Last Updated. Download and Apply / Download Only / Browse... / Drag & Drop Database File Here From Local Computer. Open Website / Close. Download in progress: `Downloading the file, please wait...`. Restore Success: `Database is restored successfully. You will need to now restart the application. Click OK button to close "HDPOSsmartV2.SA" now.` OK.
- p06 Welcome: `Welcome to "HDPOS smart V2" application. Please enter Name and Address details of your Business unit.` OK. Add New Company: Company Name, Shop Name, Prefix for Documents, Start Number, TIN, Address Line 1/2, City, State, Country, Pin, Phone, Mobile, E Mail, Website, Business Location TIN, ESC, LBT, CST, PT, Fax, Service Tax, GST No, Term & Condition. Document Settings: Invoice Printer Settings, Printer Setting, SMS Setting, Enable Email, Email Setting, Email Template Setting. Additional Receipt Settings. File Setting. Create (F8) / Cancel.
- p07–p16 main invoice screen tour: Name and address, Login, Cash Register, Item Selection (name, barcode, search code), View of Selected Items, General Functionality Options.
- p10: Change Quantity (F2), Remove Item (F4), Show Stock, Hold Invoice (F6), Pick Held Invoice (F7), Cancel Invoice (F10), Show Tax Details, Hide offer details (F12), Set-Up.
- p11 totals: Total 525.00, Discount Amount 0.00, Quantity Total 4. Customer by name, mobile number, or customer code. `+` adds a new customer.
- p12 Sales Executive: commission percentage on employee. Commission credited only upon successful payment against the invoice. Per-item sales executive can be enabled.
- p13–p14 toolbar: manage toolbar button. Current Cash Register Amount, Cash Transfer, Change Cash Register, Sales Invoice, Receive Payments, Add Spot Discount.
- p15 Express Pay (F5) cash save and print. Pay Now (F8). Estimate or advance booking document.
- p16 Offer Details three boxes: `All the available offers displayed here.`, `All the offers applied on this invoice are displayed here.`, `Any items that need to be added to the invoice to complete an offer applied are displayed here.` Hide Offer Details or F12.
- unread: none

## D438 How to give access of company to newly created login id
- pages looked: 1/1
- contacts: 1
- topics: LOGIN, COMPANY, ACCESS
- Text-only page. No screenshot.
- Go to Set-Up. Select Companies. Select the company and click `Manage Logins`. Click `Add Login`, select the newly created login id and click `OK`.
- unread: none

## D439 How to give access rights to employees in HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: ACCESS_RIGHTS, LOGIN, SETUP_HUB
- Restrict some functionality (transferring cash, register amount, payment to supplier) or all functionality except billing.
- Set-Up 1st page Access Rights.
- Manage Access Rights: Login Groups, Logins, Functionality, Password, Computer Groups, Computers. Sample logins HDAdmin, Komal, Priya, santosh. Sample group POSMain and POSChild. Total Records 0 before a rule is added.
- Export/import: template includes Login Groups, Computer Groups and Functionality. Data includes Login Groups, Computer Groups, computers, Functionality and Restricted functionalities to the logins.
- Drag functionality onto employee login. Sample POSMain - Set Up dragged onto Komal.
- Note: `You cannot restrict access of any functionality to HDAdmin login as it is a Super User.`
- Default access will be 1. Right click, Do Not Allow Access makes Access 0. Also Remove This Access Rule.
- After Komal login, Set-Up button is not visible. Login : Komal.
- Note: `When you set the access rights, the changes will only apply after you restart the application.`
- unread: none

## D440 How to give discount in GRN for each item
- pages looked: 1/1
- contacts: 1
- topics: GRN, DISCOUNT, PURCHASE
- Text-only page. No screenshot.
- Set-Up → GRN. `Add Simple GRN`. Select the item. Change purchase price, purchase tax.
- Select the grid item and click `Apply Discount On Items`.
- Select `Discount Flat` or `Discount Percent (%)`, enter the discount, click `OK`.
- Repeat for other items in the grid.
- unread: none
