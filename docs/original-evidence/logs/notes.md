# HDPOS Smart V2 investigation notes
App: HDPOS Smart V2 (HDPOSsmartV2.SA, standalone), sample DB "Hyper Drive Grocery Store", Bellandur Bangalore. Login HDAdmin, Cash Register 01 - Manager's Drawer. Invoice prefix Hyp-I. Date 10/12/2026 (dd/mm/yyyy).
## Main screen toolbar (left->right, tooltips)
1 Composite Sales Return | 2 Current Cash Register Amount | 3 Cash Register Transfer Document | 4 Change Cash Register | 5 Sales Invoice | 6 Sales Return | 7 Receive Payments | 8 Change Item Price (F3) | 9 Change Business Location | 10 Show Purchase Price | 11 Add Spot Discount | 12 Cancel Spot Discount (disabled until spot discount) | 13 Pictorial Billing | 14 Switch User | gear icon at right (no tooltip) | ? Help (top right; tooltip 'Close'?)
Right panel F-keys: Change Quantity F2, Remove Item F4, Show Stock, Hold Invoice F6, Pick Held Invoice F7, Cancel Invoice F10, Show Tax Details, Show Offer Details F12, Set-Up. Bottom: Express Pay F5, Pay Now F8, Estimate F11, Save & Print Estimate Alt+F11.
Entry fields: Barcode Alt+B, Item Name Alt+I (+... picker), Search Code Alt+T (+...), Search with Stock. Totals: Total, Discount Amount, Quantity Total (link). Customer (link + ...), Sales Executive (...).
## Sales Invoice Manager toolbar (tooltips)
View Invoice | Cancel Invoice | Mark As Delivered | Mark As Not Delivered | Print Original Invoice | Print Invoice Estimate | Print Delivery Challan | Clone Invoice | Delete Invoice | Edit Sales Invoice | Missing Sales Invoice Numbers | Export Sales Invoice Item For GRN | Complete Export Sales Invoice Item For GRN | Receive Payment For Selected Customer | Delete Sales Invoice With Matching Condition | Clear Old Shopping Cart | Change Customer | Show Invoice KOTs | Show All KOTs | Mark In Progress Invoice As Held | Download Pdf
Filters: From/To date + Apply Date; Show only Cleared/Pending/Delivered/Not Delivered/Web Order; free-text Search, '!' and '->' buttons.
## Sales Invoice Details (view) toolbar
Receive Payment | Customer Ledger | Sales Return Details | Add Selected Item Label (disabled) | Mark as Delivered | Mark As Not Delivered | Show Measuring Denomination | Invoice Delivery Details | Export Invoice Item For GRN | Complete Export Invoice Item For GRN | Return Selected Item | Show Tax Detail | View Composite Sales Return | View Batch Quantity | Show Item Manager | Change Customer | View Package Definition (disabled) | Show KOTs | View Related time Token | View Customer Item
Sales return form toolstrip: Edit Sales Return Tax | Change Sales Return Tax
Pictorial Billing icons: Show Filters | Show Categories | Show Categories by level; Display By options Default/Name/Display Index; Esc closes
## Set-Up pages (V2 default layout)
P1: Items, GRN, Manage Stock, Transfer Stock, Cash Registers, Sales Invoices, Customers, Receive Payments, Suppliers, Make Payments, Business Location, Employees, Sales Returns, Access Rights, Reports, Barcode Printing
P2: Warehouses, Item Locations, Cheques, Transfer Cash, Financial Accounts, Financial Transactions, Sortings, Categories, Reorder Manager, Stock Transactions, Stock Ledger, Purchase Orders, Purchase Returns, Credit Card Slips, Measuring Units, Customer Groups
P3: Offers, Tax Management, Banks, Bank Accounts, Daily Sales, Profit & Loss, Document Notes, Settings, Estimates, Deliveries, SMS, Databases, Access Requests, Schedules, Tax Structures, Companies
P4: Balance Sheet, Collections, Event Logs, Price Lists, Time Token, Credit Note, Supplier Cheque, Graph, Time In Time Out, Drill Downs
Hidden: Packages, Exchange Items, Finance Agencies, Penalties, Coupons, Appointments, Dining Tables, Customer Receipts, Make Plans, Customer Items, Data Movement, Gift Cards, Make & Break, Loyalty Points, Notes, Labels, CR Sessions, Wish Lists, Transfer Data, Round Offs
Header: Search, Rearrange. Footer: Back, Backup Database, Restore Database, Load Sample Database, DashBoard, Go Back To Main Screen, About Us.
NOTE: tutorials (V1) say Settings on page 4 & 5 pages; V2 layout differs.
## Item Manager toolbar
Add Item | Edit Item | View Item | Delete Item | View BOM Management (disabled unless BOM item) | Send Data to Weighing Scale | Item Sort Definition | Assign Sales Price to Multiple Items | View Purchase Price History | View Sales Price History | Upload Items | Export Item List to Excel | Show Stock | Show Batch Detail | Show Items From Item Group | Change Price | Item Sales History | Item Sales Return History | Item Purchase History | Item Purchase Return History | Item Purchase Order History | Bulk Update | Label Manager | (7 more icons on the right: chart, collections, groups/variants, people, calendar, sheet - tooltips did not render)
## GRN Manager toolbar
Add Simple GRN | Add Advanced GRN | GRN By Template | View GRN | Pick Held GRN | Delete GRN | Edit GRN | Make Payment To Selected Supplier | Delete GRN with Matching Search Criteria | Complete Edit GRN
## New GRN toolbar
Remove Item F4 | (disabled) | Return Selected Item F10 | Show Purchase Return F7 | Show Purchase Price History F11 | Print Barcode Stickers For Selected Items F12 | Change Quantity F2 | Show Stock | Calculator | Upload Item For GRN | Create EXCEL Template For GRN | Add New Item | (BOM/disabled) | (disabled) | Add Labels Ctrl+L or Alt+L | Apply Discount On Items | Change Purchase Tax | Calculate Purchase/Sales Price From MRP
## Manage Stock toolbar
Export Item List with Stock to Excel | Export all Sales in Date Range from one Warehouse to another | Stock Correction | Stock Correction For Dump Items | Pick Held Stock Correction | Reset Stock Of Selected Items Of Correction Warehouse | Reset Stock Of All Items Of Correction Warehouse | Print Barcode Stickers for Stock Items (F12) | Show Batch Wise Stock Detail | Stock Drill Down | Show In Transaction | Show Out Transaction | Stock Ledger | Stock Purchase Value | Show Item Manager | Edit Label | Label Manager | Show PO History | Show Make Document
## Transfer Stock toolbar
Add Stock Transfer | View Stock Transfer | Stock Transfer (excel?) | Delete Stock Transfer | Add Stock Transfer Request | Complete Stock Transfer Request | Pick Held Stock Transfer | Create Excel Template | Export Item | Complete Export Item | View Transit Documents
## Cash Registers toolbar
Add Cash Register | Edit Cash Register | View Cash Register | Delete Cash Register | Cash Register Amount Details | View Cash Register Transaction | Transfer Cash | Mark as Not In Use | Cash Registers Sales Invoices | Cash Registers Sales Returns | Cash Registers Estimates | Cash Registers Advance Booking | Cash Register Receive Payment | Cash Register Purchases | Cash Register Purchases Returns | Cash Register Payment To Supplier
## Customer Manager toolbar
Add Customer | Edit Customer | View Customer | Bulk Edit | Issue Store Credit | View Store Credit Transaction | View Ledger | Receive Payment | Create Customer FA Account | View Loyalty Transaction | Redeem Loyalty Points | Issue Loyalty Points | Upload Customers | Export Customer | Show Label Numbers | Convert Store Credit To Cash | Send SMS | Send Email | Send SMS To All Customers With Matching Search Condition | Send SMS To Selected Customers With Matching Search Condition | Appointment History | Invoice History | Sales Return History | (2 more: customer items / discount)
## Supplier toolbar
Add Supplier | Edit Supplier | View Supplier | Delete Supplier | View Ledger | Upload Suppliers | Export Suppliers | Send SMS | Send Email | View GRN | View Purchase Returns | View Credit Notes | (row 2: arrow - pay supplier)
## Access Rights toolbar
Export Access Rights Template | Reset and Import Access Rights Template | Import Access Rights Template | Export Access Rights Data | Reset and Import Access Rights Data | Import Access Rights Data
## Report Manager toolbar
New Report | Modify Report | Delete Report | Clone Report | Run | Export | Import | New Group | Modify Group | Remove Group | Remove Reports From Group | Activate Report | Deactivate Report | New Script Report | Reload System Reports | Linked Folders
