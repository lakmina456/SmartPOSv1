# cbatch_02 visual findings

Investigation only. Every listed contact sheet was opened. D041 was already read in parent_manuals.md. Live original and SmartPOS window were not opened.

## D031 Exporting stock quantity of all products to excel
- pages looked: 5/5
- topics: STOCK, REPORTS
- Path: Set-Up 1st page > Manage Stock. Tile Export Item List with Stock to Excel.
- After click: Save dialog. Success: `Item Stock List was saved successfully as "C:\Users\...\Item Stock List.xlsx".` OK. Excel columns item details with stock.
- unread: none

## D032 Change database to SQL Server Database
- pages looked: 2/2
- topics: INSTALL_LICENSE, CS_SYNC
- HD.Settings.Config file. Select Installation Folder. Default SQLite vs SQL Server. HD.Settings.Config example with Catalog, User ID, Password.
- OUT_OF_APP_SCOPE install/config file. In-app first-run SQL connection still counts for SmartPOS DatabaseConnectionWindow.
- unread: none

## D036 GSTR-1 Sales reports
- pages looked: 11/11
- topics: GST, REPORTS
- Set-Up Reports. GST reports module. Select Sales. Date range, company, Preview Report.
- Reports: Sales invoices for B2B; Nil rated, exempted and non GST supplies; docs: document issued during selected period; HSN wise sales summary with and without tax; cdnr sales return on B2B; cdnur sales return for unregistered; b2cl-business to customer large; B2CS-business to customer small.
- Columns include GSTIN, invoice number, tax rate, place of supply. Note minimum six digits required to mention in the tax invoice for HSN.
- unread: none

## D037 GSTR-2 Purchase reports
- pages looked: 11/11
- topics: GST, REPORTS, GRN_PURCHASE
- Reports module > GST purchase return. Select Purchase. Reports: Sales invoices for B2B; GST purchase return for B2B; GST receive item entries for B2B; Nil rated/exempted/non GST supplier; HSN summaries; B2BUR unregistered supplier; CDNUR purchase return on registered person.
- Columns: GSTIN, invoice number, supplier name, supply type, tax rates, invoice date.
- unread: none

## D038 GSTR-3B reports
- pages looked: 3/3
- topics: GST, REPORTS
- Reports for outward taxable supplies, inward supplies, ITC, exempt/nil/non-GST.
- Report Name : Outward Supplies and Inward supplies liable to reverse charge. Columns Nature of Supplies, Taxable Value, Integrated Tax, Central Tax, State/UT Tax, Cess.
- Also Regular/Zero-rated/Nil Exempted outward, Eligible ITC, Ineligible ITC, Values of exempt nil-rated and non-GST inward supplies.
- unread: none

## D039 Order to read barcode of an item having multiple barcodes
- pages looked: 6/6
- topics: ITEM, SETTINGS, MAIN_BILLING
- Settings > General > All Documents > Specify Order to Scan from Barcode.
- Specify Order To Scan From Barcode Settings. Default order: Barcode, Custom Field Barcode, Alternate Barcode. Move up/down. Save (F8) / Cancel.
- Scan in Barcode field uses that order. Give Preference to Custom Field Barcode checked uses custom field first.
- unread: none

## D040 HDReports companion android app
- pages looked: 7/7
- topics: REPORTS, HELP
- Phone install/register/login OUT_OF_APP_SCOPE. In-app POS: HDReports IP settings; reports on phone: Category Wise Sales, Company Wise Stock, Graphs. Favourites folder. Company Wise Sales In Date Range, Select Employee, Select Payment Details, Run Report.
- unread: none

## D041 How apply offer coupon to sales invoice
- pages looked: 3/3 (parent_manuals.md)
- unread: none

## D042 Attach a Note to every Sales Invoice
- pages looked: 2/2
- topics: PAY_NOW, SALES_INVOICE
- Pay Now (F8). Note section at bottom. Type note, or Note `...` opens Manage Document Note. Save & Print.
- unread: none

## D044 Check Sales for a given period
- pages looked: 3/3
- topics: REPORTS, SETUP_HUB
- Set-Up 3rd page Daily Sales. From/To, Business Location, View Details. Total amount = Total sales amount - Total sales return amount.
- Same flow as D023.
- unread: none

## D045 Missing sales invoice numbers in a sequence
- pages looked: 4/4
- topics: SALES_INVOICE, SETUP_HUB
- Set-Up 1st page Sales Invoice. Manage Sales Invoice. Load Missing Numbers window: Prefix, From, To, Load Missing Numbers. Grid Prefix, Missing Absolute Invoice Number, Missing Document Number. Close.
- unread: none

## D047 Make first sales invoice
- pages looked: 5/5
- topics: MAIN_BILLING, PAY_NOW
- Select item, customer, Pay Now (F8), received amount, Save Invoice (F8). Check Sales Invoice Manager. Note F5 Save and Print.
- unread: none

## D048 Stop employees creating invoice if no stock
- pages looked: 1/1
- topics: SETTINGS, STOCK, MAIN_BILLING
- Set-Up Access Rights. Search `POSMain - Accept Negative Stock`. Right click Block Access by Default.
- Logic: deny negative-stock sale unless access granted.
- unread: none

## D049 View Customer Ledger
- pages looked: 5/5
- topics: CUSTOMER, ACCOUNTS_FA
- Set-Up 1st page Customer > Manage Customer > View Ledger. View Ledger screen: Select Company, Select Business Location, Select Financial Account, From/To, Show Opening Balance, Credit Total, Debit Total, Net Total, Closing Balance, View Details, Print (F5), Close. Grid Date, Transaction Note, Credit, Debit.
- unread: none

## D050 View multiple Account Ledger
- pages looked: 5/5 (c02 blank)
- topics: ACCOUNTS_FA
- Set-Up 2nd page Financial Accounts > Manage Financial Accounts. Show Filters. Account Group / Account Type. Multi-select with Shift/Ctrl. View Combined Ledger. From/To, Get Data, opening/closing, Print, Close.
- unread: none

## D051 Offer applicable only for coupons
- pages looked: 3/3
- topics: OFFER, COUPON
- Offers module > Add New Offer. Check `Applied for Coupons`. Save.
- unread: none

## D052 Invoice-level sales tax In State / Out State
- pages looked: 10/10
- topics: TAX, GST, SETTINGS, MAIN_BILLING
- Settings General GST. `Use India GST` from Advance Functionality of General Settings. GST tab only when Use India GST is 0%.
- Invoice Tax `Use Invoice Level Tax` and `Maintain separate Tax for out of State for each item`. Restart: `Use Invoice Level Tax setting will not take effect till you restart the application. Do you want to restart the application now?` Yes/No.
- Invoice Level Tax drop down In State / Out State. Apply To Complete Sales Invoice. Invoice Tax Manager: Apply To Selected Sales Invoice / Apply To Complete Sales Invoice.
- Information GST tax: `In order to make GST compliant Sales Invoice , you need to make this Sales Invoice as Out State sales invoice. This is required because your customer is in different state than your Business Location. Do you want to continue ?` Yes / No.
- Customer place of supply vs business location decides In/Out.
- unread: none

## D053 Check stock
- pages looked: 6/6
- topics: STOCK
- Manage Stock list. Stock Drill Down. Filters warehouses, batch, company. Stock Correction button. Create Excel Template / Import. Data Entry.
- Operator vs System Actual stock. Save excel as Data Processing Excel file.
- unread: none

## D054 Employee User Name and Password
- pages looked: 5/5 (c02 blank)
- topics: EMPLOYEE
- Set-Up 1st page Employee > Manage Employee. Add Employee. Login Details User Name / Password. Check ID. Save / Update. Login window User Name / Password OK / Cancel.
- Login PDF maps to LoginWindow (E-075).
- unread: none

## D055 Bill through Amazon or Flipkart
- pages looked: 10/10
- topics: ONLINE_MARKETPLACE, CUSTOMER, PRICE_LIST, PAY_NOW, RECEIVE_PAYMENT
- Finance Agency: Add Finance Agency, Processing Fee Percent, Credit Limit, Address, Save.
- Customer Group Amazon/Flipkart. Price List increment/decrement for the group.
- Add New Customer with Customer Group. Main screen default price becomes group price.
- Pay Now Approved Pending payment mode, Finance Agency name. Save & Print.
- Receive Payment from Finance Agency after commission. Financial Transaction commission debit.
- unread: none

## D056 Print first bill
- pages looked: 4/4
- topics: MAIN_BILLING, PAY_NOW, REPORTS
- Same first-invoice flow, Save and Print Invoice (F5). Printed bill sample.
- unread: none

## D057 Record Additional Expenses
- pages looked: 10/10
- topics: ACCOUNTS_FA
- Set-Up 2nd page Financial Accounts. Add Financial Account: Name, Account Type, Account Group, Save.
- FA Transaction > Add Financial Transaction. Transaction Amount, debit/credit accounts. Cash Payment example. Save (F8) / Save & Print (F5).
- unread: none

## D058 Sorting items into smaller quantities
- pages looked: 8/8
- topics: SORTING, ITEM, STOCK, GRN_PURCHASE
- Item module. Add items with Is Sort-able Item. Main item e.g. Sugar 50 KG. Smaller items 10 kg, 5 kg, 2 kg, 1 kg. Conversion factor.
- Sorting module Add Sorting. From main item warehouse. Add items, conversion. Perform Sorting. Manage Stock shows reduced main qty and increased smaller qty.
- unread: none

## D059 Transfer stock to franchise store
- pages looked: 6/6
- topics: STOCK, WAREHOUSE
- Warehouse manager Add New Warehouse, franchise warehouse. Transfer Stock Add Stock Transfer. From/To warehouse. Items and quantity. Save.
- Export Item. Success message excel saved. Franchise can send excel with BARCODE and QUANTITY.
- unread: none

## D060 Activate .NET 3.5
- pages looked: 3/3
- topics: INSTALL_LICENSE
- Windows Control Panel Turn Windows features on or off. OUT_OF_APP_SCOPE OS prerequisite.
- unread: none

## D061 Add Bank and Bank Account
- pages looked: 1/1
- topics: ACCOUNTS_FA
- Set-Up Banks > Add Bank Branch Save (F8). Bank Accounts > Add New Account, Bank Branch, Account Number.
- CUSTOM_FONT PDF; rendered page was readable.
- unread: none
