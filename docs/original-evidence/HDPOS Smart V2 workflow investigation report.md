# HDPOS Smart V2 workflow investigation report

Dec 10, 2026 · @Techloom Solutions

## At a glance

HDPOS Smart V2 runs a full retail cycle. Item creation, purchase (GRN), stock, sale, cash drawer and double-entry accounts are linked automatically: one test purchase and one test sale reconciled to the rupee across the stock ledger, cash register, P&L and financial transactions.

| Item | Value |
| --- | --- |
| Product | HDPOS smart V2, standalone, for a single cash register (HDPOSsmartV2.SA) |
| Version | Product Version 4.0.3.1064, Hyper Drive Solutions |
| Database | SQLite, vendor sample "Hyper Drive Grocery Store" (Bellandur, Bangalore) |
| Login used | HDAdmin, cash register 01 - Manager's Drawer |
| Document numbering | Prefix `Hyp` + type + 5 digits (Hyp-I invoice, Hyp-R GRN, Hyp-SR sales return, Hyp-ST transfer, Hyp-SP supplier payment, Hyp-P PO) |
| Screens captured | 242 screenshots in 21 module folders, every one logged with menu path and observation |
| Modules | 78 Set-Up modules: 58 visible on 4 pages, 20 hidden |
| Local reference | 203 vendor tutorial PDFs (1,150 pages) in F:\\referance\_document |

Main findings:

- **Linked records work.** Test sale Hyp-I00013 (209.54) and cash-paid GRN Hyp-R00005 (800.10) moved the drawer from 87,17,044.68 to 87,16,454.12, exactly as calculated.
- **Customer pricing is automatic.** Choosing a Wholesale customer re-priced the bill through the Wholesale price list (229.00 to 209.54).
- **Your XML4 invoice layout loads, but needs fixes.** It prints in the right overall shape. It also has 16 layout faults (clipped labels, stray bracket, wrong fonts, 481 px page on a 3-inch roll). Two of its fields do not exist in the report it was tested on. A corrected file was tested on the PC (section *XML4 invoice format review*).
- **20 modules are hidden** in this V2 layout (Loyalty Points, Gift Cards, Coupons and others). The vendor tutorials assume they are visible, and the Set-Up search does not find them.
- **Not opened on purpose:** Express Pay (prints at once), Switch User, Help, Backup/Restore, Load Sample Database, day-close and delete actions.

How it was done: each window was opened from the menu, screenshotted, and then closed with Cancel or Escape. Test documents were saved only in the sample database, with a TEST\_ prefix where the form allowed it. No settings were changed.

## End-to-end workflow as tested

&#91;embedded content: End-to-end flow of the test documents · 8 linked records\]

The purchase raised stock and paid the supplier from the drawer. The sale took stock out and put cash into the same drawer. Both posted their own double entries to the accounts, with no manual step in between.

## Navigation: main screen and Set-Up hub

The app opens on the billing screen. Everything else is reached through the **Set-Up** button, which opens a hub of large icons on 4 pages.

### Main billing screen

- **Header:** store name and address, invoice number (Hyp-I…), date, login and cash register.
- **Item entry:** Barcode (Alt+B), Item Name (Alt+I, with autocomplete and picture preview), Search Code (Alt+T), Search with Stock.
- **Toolbar (left to right):** Composite Sales Return, Current Cash Register Amount, Cash Register Transfer Document, Change Cash Register, Sales Invoice, Sales Return, Receive Payments, Change Item Price (F3), Change Business Location, Show Purchase Price, Add Spot Discount, Cancel Spot Discount, Pictorial Billing, Switch User. A gear icon opens *Manage Tool Strip Button*, which adds more buttons (Gift Card Manager, Daily Sales Manager, Create Invoice From Excel and others).
- **Rules seen:** cash register and business location cannot be changed while a bill is open. The app offers Hold, Cancel or Do Nothing.

| Key | Action |
| --- | --- |
| F2 | Change quantity (for batch items: Enter Batch Quantity) |
| F3 | Change item price (optional "Apply Change Permanently") |
| F4 | Remove item |
| F5 | Express Pay: saves and prints at once (not tested) |
| F6 / F7 | Hold invoice / pick held invoice |
| F8 | Pay Now (payment window) |
| F10 | Cancel invoice |
| F11 / Alt+F11 | Estimate / save and print estimate |
| F12 | Show offer details |

The big touch buttons on the right panel often ignored a single mouse click but always reacted to their F-key. For keyboard billing, the F-keys are the reliable route.

**Pictorial Billing** is a touch screen with item pictures, category filters and a mini-invoice. It has the same F-keys.

### Set-Up hub

| Page | Modules |
| --- | --- |
| 1 | Items, GRN, Manage Stock, Transfer Stock, Cash Registers, Sales Invoices, Customers, Receive Payments, Suppliers, Make Payments, Business Location, Employees, Sales Returns, Access Rights, Reports, Barcode Printing |
| 2 | Warehouses, Item Locations, Cheques, Transfer Cash, Financial Accounts, Financial Transactions, Sortings, Categories, Reorder Manager, Stock Transactions, Stock Ledger, Purchase Orders, Purchase Returns, Credit Card Slips, Measuring Units, Customer Groups |
| 3 | Offers, Tax Management, Banks, Bank Accounts, Daily Sales, Profit & Loss, Document Notes, Settings, Estimates, Deliveries, SMS, Databases, Access Requests, Schedules, Tax Structures, Companies |
| 4 | Balance Sheet, Collections, Event Logs, Price Lists, Time Token, Credit Note, Supplier Cheque, Graph, Time In Time Out, Drill Downs |
| Hidden | Packages, Exchange Items, Finance Agencies, Penalties, Coupons, Appointments, Dining Tables, Customer Receipts, Make Plans, Customer Items, Data Movement, Gift Cards, Make & Break, Loyalty Points, Notes, Labels, CR Sessions, Wish Lists, Transfer Data, Round Offs |

The footer holds Back, Backup Database, Restore Database, Load Sample Database, DashBoard, Go Back To Main Screen and About Us. **Rearrange** (the *Setup Button Reorder Manager*) shows the hidden modules. It can unhide, move and group them, or copy the layout from another login. To use a hidden module, unhide it there first. Searching "Loyalty" in Set-Up returns nothing while Loyalty Points is hidden.

The vendor tutorials were written for V1. They describe 5 Set-Up pages with Settings on page 4. In this V2 build, Settings is on page 3.

## Workflow 1: making a sale (test invoice Hyp-I00013)

A two-item sale to a wholesale customer was billed, held, picked back, paid in cash and saved as Hyp-I00013 for 209.54. It was saved without printing.

1. **Add items.** Scan a barcode or type in Item Name. The autocomplete list shows a picture of each item. 24 Letter Mantra Organic Corn Flakes was added at 149.00.
2. **Hold and recall.** F6 held the bill at once, with no note prompt, and cleared the screen. F7 opened the held-invoice list (date filter, hold note, customer), and OK restored the bill. The invoice number is only given out when the bill is saved.
3. **Batch item.** Amul Pasteurised Butter 100g (T00080) is batch-tracked. Adding it opens *Select Item With Batch* (batch 569851, stock 28, MRP 40). F2 then opens *Enter Batch Quantity*, where it was set to 2.
4. **Check before paying.** *Show Stock* gives stock per warehouse and batch. *Show Tax Details* adds basic price, tax name, tax % and tax columns to the grid. F12 shows any offers on the selected line. *Show Purchase Price* gives the margin per line (135.00 cost against 149.00 sale for corn flakes).
5. **Pick the customer.** The customer link opens the Customer Manager. Choosing Lakshman Rao (Wholesale group) re-priced both lines from the Wholesale Pricelist: corn flakes 149.00 to 136.34, butter 40.00 to 36.60. The total went from 229.00 to 209.54.
6. **Pay Now (F8).** The payment window shows the total, round off, tax included (17.66, split into CGST/SGST 2.5% and 9%) and payment tabs: Cash, Card, Cheque, Store Credit, Advance Amount, Approved Pending (credit sale or finance agency), Gift Card, Bank Transfer, Food Coupon, Sales Return and Exchange. 500.00 cash was entered, and the change due showed as 290.46. The change can also be saved as customer advance (F4).
7. **Save Invoice (F8).** A summary pop-up confirmed Hyp-I00013: total 209.54, received 500.00, balance 290.46. The screen then reset to Hyp-I00014.

Other invoice tools on the main screen:

- **Change Price (F3):** % increase or decrease, a new base price, price or MRP, a reason, and an option to update the item master.
- **Spot Discount:** an amount or % on the whole invoice or on one item, before or after tax, with a reason. *Cancel Spot Discount* becomes active after one is applied.
- **Estimate (F11 / F12 in Pay Now):** saves a quotation. Quotations are listed under Set-Up > Estimates.
- **Express Pay (F5):** saves and prints in one step. It was not used, to avoid printing.

## Sales invoices, returns and receive payments

Saved bills are managed in the Sales Invoice Manager. Returns and customer payments have their own windows, and every option was opened without saving.

**Sales Invoice Manager.** Filters: date range, Cleared, Pending, Delivered, Not Delivered, Web Order. Columns include invoice number, date, grand total, tax, quantity, payment status, invoice status, pending amount, cash register and customer. The sample data has Hyp-I00003 to I00012. Toolbar: View, Cancel, Mark As Delivered / Not Delivered, Print Original Invoice, Print Estimate, Print Delivery Challan, Clone Invoice, Delete, Edit, Missing Sales Invoice Numbers, Export Items For GRN, Receive Payment For Selected Customer, Delete With Matching Condition, Clear Old Shopping Cart, Change Customer, KOT views, Mark In Progress As Held, Download PDF.

**Invoice view (Hyp-I00011).** A read-only screen with header fields, the item grid with tax per line, sales executive and commission, freight and packing charges, delivery slot and the payment grid. It links to the customer ledger, per-item tax breakdown, returns, delivery details and batch quantity.

**Sales returns.** There are two windows:

- **Composite Sales Return** (main toolbar) defaults to refund as Store Credit. It can return without an invoice and refunds by Cash, Gift Card, Cheque, Bank Transfer or as an advance.
- **New Sales Return** (Set-Up) defaults to Return Cash. It shows the customer's pending amount and the returnable amount.

Items can be added one by one or with "Add All Items from Invoice". The sample returns are Hyp-SR00001 (839.00) and Hyp-SR00002 (2,578.11). Both are against invoices that were later cancelled.

**Receive Payment (Hyp-RP00003).** Collects money against pending invoices. Pick a customer, tick the invoices (days due, pending, penalty), then pay by Cash, Card, Store Credit, Discount, Gift Card, Bank Transfer, Cheque, Food Coupon or Exchange. Any extra can be saved as customer advance (F4).

**Cash drawer tools on the toolbar.** *Current Cash Register Amount* showed 87,17,044.68 cash, 1 cheque of 11,775.00 and 4 card slips, a total of 87,35,318.44. *Cash Register Transfer Document* (Hyp-TD00002) moves cash or card amounts to another register or a bank, by denomination.

## Workflow 2: items (test item T00084)

Item TEST\_Demo Biscuit 100g was created with barcode T00084, GST@5, purchase price 40.00 and sales price 50.00. The app worked out the price before tax as 47.62 (50 / 1.05).

**Item Manager.** Filters on the left: Category (7 in the sample), Brand and Type. Brand and Type are item user fields, set up under Settings > Item Fields. Options: inactive only, images, purchase price, variants. The grid shows image, name, barcode, search code, MRP, sales price, units and taxes. The sample has 26 items. Toolbar: Add, Edit, View, Delete, BOM, Send to Weighing Scale, Sort Definition, Assign Sales Price to Multiple Items, purchase and sales price history, Upload Items, Export to Excel, Show Stock, Batch Detail, Item Group, Change Price, five history reports (sales, sales return, purchase, purchase return, PO), Bulk Update and Label Manager.

**Add New Item, steps used:**

1. Barcode: auto-numbered (T00084), or tick "Define my own".
2. Name: the Item Unique Name fills in from it. A regional-language name can also be set.
3. Category from the Category Manager picker, then tax paid on purchase and tax collected on sale from the Tax Manager picker. Choices: CGST/SGST 2.5% and 9%, GST@5 and GST@18 structures, VAT 5.5.
4. Tick "My Sales Price Includes Tax", then enter last purchase price, sales price and MRP.
5. Create (F8). The item appeared at the top of the list.

Other options on the form: opening stock, HSN/SAC, keywords, preferred supplier, attachments, a camera picture, and purchase/sales units with a conversion. Item types available: service item, BOM / auto make / auto break, sortable, manual or auto batch, gift card, time token, label (serial) number, weighed at sale, kit, variants, and online-shop flags.

**Bulk Edit.** Changes flags, category, tax, units, prices (% change) and user fields for the selected items or for every item matching the search. It was opened only.

**Item Sales History.** Opens the Sales Invoice Manager filtered to invoices that contain the item. For corn flakes, it showed the test invoice Hyp-I00013.

## Workflow 3: purchasing (test GRN Hyp-R00005)

GRN Hyp-R00005 received 20 x TEST\_Demo Biscuit from Grocery Bazaar for 800.10 (762.00 plus 38.10 GST). It was paid in cash at save, which made supplier payment Hyp-SP00007 automatically.

1. **Set-Up > GRN > Add Simple GRN.** The form is New GRN Hyp-R00005.
2. **Scan the barcode.** The line comes in at qty 1 at the last purchase price. The app calculates tax 1.91, unit price after tax 40.01, sales price 50, MRP 50, markup 24.98% and margin 19.99%.
3. **Set the quantity to 20.** Subtotal 762.00, tax 38.10, grand total 800.10.
4. **Supplier.** The picker lists S00001 Grocery Bazaar and S00002 Allen Brothers Wholesale. Payment terms filled in as 7 days. Supplier invoice no. TEST-INV-001 was entered.
5. **Tick Pay In Cash, then Save (F8).** The app asked which cash register pays: 01 Manager's Drawer was chosen.
6. **Result.** The GRN list shows Hyp-R00005, paid by cash, payment status Cleared, 800.10. Stock of T00084 rose to 20, and the stock ledger shows "PURCHASE based on Hyp-R00005". Payment Hyp-SP00007 appeared under Make Payments with the note "GRN cleared by cash payment".

GRN form options not used in the test: receive against a Purchase Order, item entry by template, create item if it does not exist, item-level and invoice-level discount %, discount on total (% or flat), additional charges, round off, use supplier advance, hold, save in draft (Ctrl+S), and auto-save every 2 minutes. GRN Manager also offers Advanced GRN, GRN by template, pick held GRN, edit, and pay the selected supplier.

| Screen | What it holds (sample data) |
| --- | --- |
| Purchase Orders | Hyp-P00001 to P00003, General PO, Active or Complete. New PO has paid and free qty, discount, terms, and email/SMS to the supplier. |
| Purchase Returns | Hyp-PR00001 (22,949.89) and PR00002 (3,275.01) to Allen Brothers. Can be converted to draft. |
| Make Payment To Supplier | Pick a supplier, tick pending GRNs, pay by cash, cheque, bank or credit note. Supports advance and other pending amounts. |
| Suppliers | 2 suppliers with VAT/GST/PAN numbers, payment terms, contacts, opening balance, ledger, upload/export. |
| Credit Note / Supplier Cheque | Supplier credit notes, and issued cheques with Mark As Cleared and print cheque. |

## Workflow 4: stock (test transfer Hyp-ST00003)

Transfer Hyp-ST00003 moved 5 of the 20 received biscuits from Hyper Drive Grocery Store to Indiranagar Warehouse. It saved immediately, with no confirmation prompt, and both movements appear in Stock Transactions.

**Warehouses.** There are 4: Hyper Drive Grocery Store (default), Hyper Drive Grocery Store-Stock Correction (used for corrections), Indiranagar and Koramangala. Each has flags for default, correction, active and transit.

**Manage Stock.** Pick a warehouse on the left to see its stock. Filters: to-reorder, inactive, negative stock, expiring in X to Y days, hide zero stock, images. The toolbar has Stock Correction (and for dump items), pick held correction, reset stock, barcode stickers (F12), batch-wise stock, Stock Drill Down, in/out transactions, Stock Ledger, purchase value, label manager and PO history.

**Transfer steps used:**

1. Transfer Stock > Add Stock Transfer.
2. Pick the From warehouse. The To list then leaves out the source automatically.
3. Add the item, then F2 to set the quantity to 5. Available quantity showed 20.
4. Save (F8). The list shows Hyp-ST00003, type STOCK TRANSFER, status Saved.

Transfer also supports requests, held transfers, Excel templates, transit documents and container transfers.

**Stock correction.** Choosing "Yes" pre-loads the selected items. The form compares System Stock with Actual Stock and shows Missing Stock. The test was cancelled. Selecting "All Warehouses" first gives the error "Warehouse not found." Pick one warehouse before opening a correction.

| Screen | What it shows |
| --- | --- |
| Stock Ledger | Opening, in, out and closing per item and warehouse. T00084: in 20, closing 20. |
| Stock Transactions | Today: PURCHASE +20 (11:31), TRANSFER -5 / +5 (11:36), SALES corn flakes -1 and butter -2 from batch 569851 (11:22). |
| Stock Drill Down | Stock by category tree: total 3,575.12 qty, sales value 7,97,759.10. |
| Reorder Manager | Min 10, max 30, reorder qty 50 per warehouse for the sample items. Feeds "to be reordered" and auto-PO. |
| Item Locations | Shelf location per item (e.g. "First Floor"). |
| Sortings | Repacking bulk into units, e.g. 25 kg basmati rice (Hyp-SD00001/2). |
| Measuring Units | Gram, Kg, litre, meter, Pc, Qty. |

## Cash registers and financial accounting

The two test documents reconcile exactly. Drawer 01 went from 87,17,044.68, plus 209.54 from the sale, minus 800.10 for the GRN, to 87,16,454.12. The P&L, Daily Sales and financial transactions show the same amounts.

| Check | Screen | Result |
| --- | --- | --- |
| Drawer balance | Cash Registers > View Cash Register Transaction | Opening 87,17,044.68. Sales 11:22 Cr 209.54. "made GRN payment" 11:31 Dr 800.10. Closing 87,16,454.12. |
| Daily sales | Daily Sales (today) | Corn flakes 1 = 136.34, butter 2 = 73.20, total 209.54 |
| Purchase postings | Financial Transactions | Purchase A/c Dr 762.00, CGST@2.5 and SGST@2.5 Purchase Dr 19.05 each, Grocery Bazaar Cr 800.10. Then Petty Cash Cr 800.10, supplier Dr. |
| Sales postings (Hyp-I00011) | Financial Transactions | Sales A/c Cr 685.37 plus tax accounts, Petty Cash Dr 751.68 |
| Profit & Loss (today) | Balance Sheet > Profit And Loss | Purchases 762.00, Sales 191.88 (before tax), Net Profit 191.88 |
| Graph | Cash Register Amount Details pie | CashAmt 209.54 |

**Cash Registers.** There are 3 registers: 01 Manager's Drawer (main), 02 Cashier, and a hidden 99 - Adjustment Drawer used for mismatches. The toolbar has add, edit, amount details, transactions, Transfer Cash, Mark as Not In Use, and per-register views of invoices, returns, estimates, receipts, purchases and supplier payments. A register can be tied to one login.

**Financial Accounts.** 28 accounts, mostly made automatically: bank, supplier and customer accounts, CGST/SGST purchase and sales, card commission, discount, exchange, petty cash. Financial Account Settings sets which account purchases, sales and returns post to.

**Banking.** Banks (SBI, with Bank Reconciliation), Bank Accounts, Cheques (Received / Deposited / Cleared / Bounced / Returned / Lost; sample cheque 895889 for 11,775.00), Credit Card Slips and Transfer Cash (pending, approved or rejected transfers between registers).

**Statements.** Balance Sheet, Profit And Loss and Trial Balance on one screen, with an option to value stock by FIFO.

## Customers, price lists, offers and loyalty

Prices follow the customer group. Wholesale customers get the Wholesale Pricelist automatically when chosen on a bill. Offers apply by type, date, location and customer group.

**Customer Manager.** Customer groups Retail and Wholesale. The sample has 8 customers: Lakshman Rao and Mahesh Bhat are wholesale, and the retail customers are enrolled in loyalty (LN0000x numbers). Filters include "pending payment X days" and active/inactive. The toolbar covers store credit (issue, view, convert to cash), ledger, receive payment, FA account, loyalty (view, redeem, issue), upload/export, SMS and email (single or bulk), and invoice, return and appointment history.

**Add New Customer (C00009, not saved).** The form holds names, dates, tax numbers, loyalty enrolment and referrer, shipping and billing address, credit limit, opening balance, customer group, user fields and attachments.

**Price Lists.** "Wholesale Pricelist" sets a fixed margin and a price per item. Example: corn flakes 136.34 against the default 149.00, the same price the test bill used.

**Offers.** Sample offer: "Rs 100 off on Purchase Worth 2000" (Discount On Invoice Amount). The 7 offer types are Buy X get Y Free, Discount On Category, Discount On Category Quantity Per Quantity, Discount On Collection Item, Discount On Invoice Amount, Discount On Item, and Free Item On Invoice. Each offer has dates, repeat weekdays and times, locations, customer groups or collections, coupon-only, and a preference weight.

**Loyalty.** Loyalty Transaction Details shows credit and debit points per customer. The loyalty buttons only work for enrolled customers. The Loyalty Points settings module is hidden in this layout (see Navigation).

**Collections.** Named groups of items or customers, used by collection offers and loyalty. None in the sample.

## Reports, graphs, dashboard and barcode stickers

Every printout in HDPOS is a report: a query plus an XML layout. Invoices, stickers and ledgers are all edited in the same Report Manager, and that is where the XML4 layout belongs.

**Report Manager.** Report groups include Analytical, Batch, Category, Drill Down, FinancialTransaction, Graph, GST, KOT, Purchase, Sales, SalesInvoice, SalesReturn, Stickers, Stock and Tax. The toolbar has New, Modify, Delete, Clone, Run, Export, Import, groups, Activate/Deactivate, New Script Report, Reload System Reports and Linked Folders. The SalesInvoice group alone has 27+ invoice formats for 3-inch and 4-inch thermal rolls, A5 and A4. Some are marked "only SQL Server".

**How a report is run.** Run opens *Set Parameter Values* (for example the invoice number), a printer, and export to PDF, file or email. Then Preview or Print. Reports with no layout open as a data grid that can be saved to Excel. Example: profit analysis showed sales 24,592.02, cost 22,493.41 and profit 2,098.61.

**How a layout is changed (the method used for XML4):**

1. Clone the stock report, so the original stays untouched.
2. Modify Report shows the query: primary object, selected columns and parameters.
3. Define Layout opens the *Report Layout Designer*, with bands Page Header, Composite Header / Body / Footer and Page Footer, plus field and property panels.
4. *Show Layout XML* displays the XML. *Set Layout XML* replaces it with pasted XML.
5. Save, Update, then Run and Preview.

**Graphs and Dashboard.** Graph definitions include Brand Wise Sales (bar), Cash Register Amount Details (pie), Category Wise Stock (stacked column) and Profit Analysis (funnel or pie). The graph viewer has 3D, rotation and export. The Dashboard has 4 configurable tiles. The sample showed brand stock, a profit pie, brand sales and a stock value grid where T00084 = 15 qty, 750.

**Barcode Printing.** A *Sticker Sheet Setting* holds the margins, stickers per row (4), the items and quantities, and a sticker layout. A layout must be chosen first; without one the app says "You need to select a Sticker Layout." Layouts are reports in the Stickers group (11 sizes, for example 48 mm x 24 mm). The preview for T00084 showed the name, a barcode and "Product Price: 50.00".

**Other output tools.** Schedules emails or SMS a report automatically. Event Logs is empty because database logging is off. Drill Downs and Time In / Time Out (attendance) are both empty in the sample.

## Settings (27 screens)

Settings is on Set-Up page 3 and opens a hub of 27 screens. All were opened and closed with Cancel or Escape; nothing was applied. The settings that matter most for a Sri Lankan shop using XML4 are currency format, regional font and India GST.

| Screen | Key options seen (current value) |
| --- | --- |
| Invoice | Warnings for negative stock (on), price below cost (on), expired items. Ask qty/price on add, print format and printer each time, hold note. Copies to print (1). Sales executive rules, UPI, cash-register start required, max items removable, days to hold. WhatsApp messages, ZATCA e-invoicing. Customer Facing Display (idle, in-progress and complete screens). |
| Printer | Default formats for ledgers and bank reconciliation. Invoice formats are set per business location instead. |
| Currency | 2 decimals, **Indian grouping 12,34,56,789.00**, currency symbol with position, special-font symbol (Verdana). |
| Technical | Pictures in DB or files, image cache, background threads, Code 39/128 barcodes. Database log (off), SQLite to SQL Server conversion. |
| General | Logo, idle logout (9999 min), startup window = billing, backup reminder (on), back-date limits. Advance functions: **Use India GST = OFF**, Paytm/JioMoney, multiple card terminals. Item definition defaults, all-document warnings, round off 0.01, **regional language font = Verdana**, label, stock transfer, customer item and employee options. |
| Date | dd/MM/yyyy and hh:mm tt. These drive SYSDATE / SYSTIME in layouts. |
| Backup | **Backup on close = ON**, keep 10, folder C:\\ProgramData\\HDPOSsmartV2.SA\\BackUp |
| Email, SMS | Email accounts and templates. GSM modem or HTTP SMS gateway with \[TONUMBER\]/\[MSGTEXT\] placeholders. |
| Weighing Scale, Pole Display | Serial-port settings for a scale and a VFD customer display. |
| Code Format | Document numbering: prefix Hyp, type code (-I, -R, -AB…), length 5, start number. |
| FA, Item, Customer, Supplier, Customer Item, Appointment, Employee, Time Token Fields | User-defined fields. Item has Brand and Type (lookup lists); the others are empty. |
| Rearrange | Same Setup Button Reorder Manager as the Set-Up header icon. |
| Cloud, Online Shop | eShop URL and sync, plus shop UI, payment and delivery settings. Not configured. |
| User Interface | Grid colours, header font Verdana 12 bold, cell font Verdana 18 bold (why grids look large), toolbar button size 40. |
| FA Setting, Category Tree | Default posting accounts. Category > Brand > Type tree used by drill-down and pictorial billing. |
| Additional Licenses | Shows this PC's Computer Id and key boxes for HDPayroll and HDCRM. |

For Sri Lankan rupees, set the grouping to ###,###,###.## and the symbol under Currency, instead of typing "රු." into each layout. Sinhala text also needs a Sinhala font such as Iskoola Pota on the layout element, because the regional font setting is Verdana.

## Business location, employees and access rights

The sample has one business location, two employees and one login (HDAdmin, a super user that cannot be restricted).

**Business Location.** Hyper Drive Grocery Store has document prefix Hyp, start number 00001, TIN, address, phone, GST/FSSAI/Udyam fields, default warehouse, and Terms & Conditions that print on the invoice if the layout includes them. Under *Document Settings*, the printer profile "Hyper Drive Grocery Store\_Printer Setting" links the invoice printer and the default invoice format to the location. Making a custom layout like XML4 the default is done here.

**Employees.** E00001 Srihari Vemula (Manager) and E00002 Srikar Alvala (Cashier). The Add Employee form has personal and job details, flags for SMS approvals and appointments, and the **login details** (user name, password, active, cannot-login). A new cashier login is created here.

**Access Rights.** A matrix of login groups, logins, computer groups, computers, functionality groups and hundreds of individual functions. Sensitive functions are shown in red, for example "Add Item With Batch - Show Purchase Price". Templates and rights can be exported and imported. When a restricted user tries a blocked function, an **Access Request** goes to an approver, who can also approve by SMS code.

**Companies and Databases.** One company. *Manage Logins* sets which employees can open which company. The Databases list is empty because one SQLite file is used.

## XML4 invoice format review (F:\\HDPOS\_Files\\XML4.txt)

XML4.txt is a valid HDPOS layout for a 3-inch Sinhala/English receipt for JANAKA STORES, and the app accepts it. Tested on real invoice Hyp-I00013, it printed the right overall shape: header box, bill number, date, time, item rows, total, received and balance. It also had layout faults. A corrected version fixes 16 of them, and was tested on the same invoice.

**What the file is.** A UTF-16 text file with the same structure as the built-in layouts: `Report > PageSettings > ItemTemplate > CompositeElement > HeaderTemplate / ItemTemplate / FooterTemplate / TotalFields`. Report font Iskoola Pota 12.75 pt bold. Page 481 x 1184 px. Header: JANAKA STORES (Bodoni MT Black), Mahaedanda, Karandeniya, Tel: 077 9701760. Columns No / Description / Qty / U.Price / Discount / Amount. Fields used: \[BillNumber\], \[InvoiceDate\] (SYSDATE, SYSTIME), \[ItemName\], \[QTY\]\[MeasuringUnit\], රු.\[OriginalPrice\], -\[ItemLevelDiscAmount\], \[ItemTotal\] with an offer star, \[GrandTotal\], \[ReceivedAmount\], \[ChangeDue\], and a "ඔබේ ලාභය" (your savings) line shown only when \[DiscountTotal\] is not 0.

**How it was tested.** The stock report *Sales Invoice\_Grocery* was cloned twice. The original XML4 went into the first copy and the corrected XML4 into the second. Both were previewed to Microsoft Print to PDF; nothing was printed.

| # | Problem in the original | Effect seen in preview | Fix in XML4\_fixed |
| --- | --- | --- | --- |
| 1 | PageWidth 481 | Wider than a 3-inch roll. Stock 3-inch layouts use 306. | PageWidth 306 |
| 2 | CompositeElement has no UniqueField | No per-bill grouping in the designer | UniqueField="\[BillNumber\]" |
| 3–6 | Negative X for Cashier:, Bill No:, No, Description | First letters cut off at the left edge | Moved to x = 0, left-aligned, header columns re-spaced |
| 7 | Item name box 454 px wide | Runs past the paper | 268 px |
| 8, 12, 13 | Dashed lines at x -5 / -1, width 294–295 | Lines clipped or past the edge | x 0, width 285 |
| 9 | `[[S]]` line number | Printed "1\]" with a stray bracket | `[S]` |
| 10, 11 | රු. and ඔබේ ලාභය in Microsoft Sans Serif | Sinhala shows as broken glyphs | Iskoola Pota |
| 14, 15 | Receive: / Balance: have no font; Receive box too narrow | Inherit 12.75 pt bold; "Receive" loses its colon | MS Sans Serif 8.25, same box as Balance |
| 16 | Footer at x 8, not centred | THANK YOU line off-centre | x 0, width 285, centred |

| Original XML4 on Hyp-I00013 | Corrected XML4 on Hyp-I00013 |
| --- | --- |
| &#91;image: Original XML4 preview\] | &#91;image: Corrected XML4 preview\] |
| "1\]" line numbers, clipped labels, large Receive/Balance | Clean numbers, full labels, normal-size totals |

In the delivered file, the Cashier/Bill No label boxes were also widened to 48 px and the values moved to x = 48, so the "Cashier:" colon shows.

**Still open (not layout bugs):**

- **\[OriginalPrice\] and \[ItemLevelDiscAmount\] print as text.** These fields are not in the Sales Invoice\_Grocery query used for the test. That query has ItemCode, ItemName, QTY, MRP, SalesPrice, SpotDiscountAmount, DiscountTotal, GrandTotal, ReceivedAmount, ChangeDue and IsOfferItem. Put XML4 on the report whose query has these two fields (the one it was written for), add them under Modify Report > Select Columns, or replace them with \[SalesPrice\] / \[MRP\] and \[SpotDiscountAmount\].
- **Long item names wrap onto a second row**, and that row repeats the price/discount cells. Corn flakes (37 characters) did this; names under about 30 characters print on one line. Shorter names fix it, or test a lower MaxWidth.
- **"Cashier: JANAKA" is typed into the layout**, so every bill shows JANAKA whoever logs in.

**How to use it on the live system:**

1. Set-Up > Reports > clone the invoice report XML4 is meant for.
2. Modify Report > Define Layout > Set Layout XML, paste the contents of XML4\_fixed, then OK > Save > Update.
3. Run, preview a real bill, check it, then set it as the default under Business Location > Document Settings > Invoice Printer Settings.

Files: `XML4_fixed.xml` (UTF-8) and `XML4_fixed_UTF16.txt` (UTF-16 like the original), in F:\\HDPOS\_Files\\HDPOS\_Investigation\\report.

## Problems and limits found

No crash or data loss was seen. Two error dialogs and several usability traps came up.

| Where | What happened | Workaround |
| --- | --- | --- |
| Reports search box (group "All") | Error "Alias REPORTGROUP\_REPORTDEF is not part of secondary join…" while typing | Pick a group first, or type the text and press Enter |
| Stock Correction with "All Warehouses" | Error "Warehouse not found." | Select one warehouse in the left list first |
| Barcode Printing without a layout | "You need to select a Sticker Layout." | Pick a design from the Stickers report group |
| Right-panel touch buttons | Single mouse clicks often ignored | Use F-keys or press and hold |
| Clone Report | Each click makes another copy ("Copy (2) of …") | Click once and check the list |
| Report name box | Clicking into the name appends text instead of selecting it | Ctrl+A before typing |
| Set-Up search | Hidden modules are not found ("Loyalty" returns nothing) | Unhide in Rearrange |
| Graph run | Cash Register parameter is required | Choose a register in the parameter dialog |
| Item Manager toolbar | 7 right-hand icons show no tooltip | Identify them by opening |
| Profit analysis grid | Cost shown unrounded (22493.408672927) | Cosmetic |
| Event Logs | Empty, because database logging is off | Turn on under Settings > Technical > Database if an audit trail is needed |

**Not opened, on purpose:** Express Pay (prints immediately), Switch User, Help (?), Backup / Restore / Load Sample Database, Delete actions, day or shift close, licence entry, and real SMS or email sends. India GST features in the tutorials (GSTR1, place of supply) are hidden, because Use India GST is off.

## Test records left in the sample database

Seven sets of test records were saved, all in the vendor sample database. They can stay, or the sample can be reloaded with Set-Up > Load Sample Database.

| Record | Number | Detail |
| --- | --- | --- |
| Sales invoice | Hyp-I00013 | Lakshman Rao, 2 lines, 209.54 cash, not printed |
| Item | T00084 | TEST\_Demo Biscuit 100g, GST@5, 40.00 / 50.00 |
| GRN | Hyp-R00005 | 20 x T00084 from Grocery Bazaar, 800.10, paid in cash |
| Supplier payment | Hyp-SP00007 | Created automatically by the cash GRN |
| Stock transfer | Hyp-ST00003 | 5 x T00084 to Indiranagar Warehouse |
| Report copy | "Copy of Sales Invoice\_GroceryTEST\_XML4 Invoice Format…" | Original XML4 layout |
| Report copy | "Copy (2) of Sales Invoice\_Grocery" | Corrected XML4 layout |

Running reports also updated the "last run" date of a few stock reports. No settings, users, or access rights were changed.

## Reference material and sources

The local folder F:\\referance\_document holds 203 vendor PDF tutorials (1,150 pages). Their text was extracted to F:\\HDPOS\_Files\\HDPOS\_Investigation\\ref\_text. They were read alongside the live screens, and where they disagree with V2 (page layout, hidden modules, India GST screens) this report follows what the screens showed.

| Area | Approx. tutorials | Most useful for this setup |
| --- | --- | --- |
| Items, batches, BOM, labels | 57 | How to add an item; auto/manual batch items; weighing scale items |
| Sales, billing, returns | 29 | How can I make my first sales invoice; Clone or copy an existing sales invoice; Edit a sales invoice; Receive partial payment |
| Cash, accounts, tax | 23 | How to End Cash Register; Manage mismatch amount in my cash register; Define tax structure on MRP |
| Install, licence, setup | 20 | Install HDPOS smart SA; Hide / reorder / group Set-Up buttons; Increase toolbar button size |
| Purchasing and suppliers | 19 | Create a simple GRN; GRN against Purchase Order; Make payment to selected supplier from GRN Manager |
| Customers and loyalty | 17 | Add Loyalty Points Settings; Apply a Price List for a customer group |
| Stock and warehouses | 14 | Do Stock Correction; Keep stock transfer on hold; Manage dump stock |
| Employees and access | 11 | Create Employee User Name and Password; Give access rights to employees |
| Reports and other | 13 | Add an image to your existing Sales Invoice Report; Customize Sales Invoice report to show Terms and Conditions; Set a customized sales invoice report as default; Change currency and number format |

For XML4, the four most relevant tutorials are the last group's invoice-report ones plus "How to change currency and number format". They describe the same clone > Define Layout > set-as-default route used in this test.

Online sources checked:

- [HDPOS billing software features](https://www.hyperdrivesolutions.com/pos-home/pos-billing-software/), the vendor product page
- [PDF tutorials](https://www.hyperdrivesolutions.com/tutorials/) and [video tutorials](https://tutorials.hyperdrivesolutions.com/video-tutorials), the vendor tutorial library
- [Introduction to HDPOSsmart](https://resource.hyperdrivesolutions.com/showvideo?v=Introduction-to-HDPOSsmart), a vendor video
- [HDPos Smart features](https://www.youtube.com/playlist?list=PLL_mH7-NamHntKm4pgc_Ss1g7u7jFfmCq), a YouTube playlist

Investigation files on your PC, in F:\\HDPOS\_Files\\HDPOS\_Investigation: `screenshots\` (242 images in 21 module folders), `logs\event_log.csv` (one row per screenshot with menu path and observation), `logs\notes.md` (toolbar inventories), and `report\XML4_fixed.xml` / `XML4_fixed_UTF16.txt`.

## Screenshot gallery

All 242 screenshots are below, in capture order and grouped by module. Each caption gives the number, the screen and the menu path. The same numbers are used for the files in F:\\HDPOS\_Files\\HDPOS\_Investigation\\screenshots and the rows in event\_log.csv.

### 01 Main billing screen (22)

&#91;image: Main Invoice Screen Overview\]

**0001** Main Invoice Screen · Overview · Login > Main Invoice Screen

&#91;image: Composite Sales Return Open\]

**0002** Composite Sales Return · Open · Main > toolbar 'Composite Sales Return'

&#91;image: Cash Register Amount Details Open\]

**0003** Cash Register Amount Details · Open · Main > toolbar 'Current Cash Register Amount'

&#91;image: Add New Cash Transfer Open\]

**0004** Add New Cash Transfer · Open · Main > toolbar 'Cash Register Transfer Document'

&#91;image: Change Cash Register Warning Blocked by open invoice\]

**0005** Change Cash Register Warning · Blocked by open invoice · Main > toolbar 'Change Cash Register'

&#91;image: Sales Invoice Manager Open from toolbar\]

**0006** Sales Invoice Manager · Open from toolbar · Main > toolbar 'Sales Invoice'

&#91;image: Change Price F3 on line item\]

**0015** Change Price · F3 on line item · Main > select line > Change Item Price (F3)

&#91;image: Change Business Location Warning Blocked by open invoice\]

**0016** Change Business Location Warning · Blocked by open invoice · Main > toolbar 'Change Business Location'

&#91;image: Invoice Item Price Margin check\]

**0017** Invoice Item Price · Margin check · Main > select line > Show Purchase Price

&#91;image: Spot Discount Details Open\]

**0018** Spot Discount Details · Open · Main > toolbar 'Add Spot Discount'

&#91;image: Pictorial Billing Maximized\]

**0019** Pictorial Billing · Maximized · Main > toolbar 'Pictorial Billing'

&#91;image: Main Screen after Hold F6 Hold Invoice\]

**0020** Main Screen after Hold · F6 Hold Invoice · Main > Hold Invoice (F6)

&#91;image: Change Business Location Open after hold\]

**0021** Change Business Location · Open after hold · Main > toolbar 'Change Business Location'

&#91;image: Business Location Manager picker Location list\]

**0022** Business Location Manager picker · Location list · Change Business Location > ...

&#91;image: Change Cash Register Open after hold\]

**0023** Change Cash Register · Open after hold · Main > toolbar 'Change Cash Register'

&#91;image: Held Invoice list F7 Pick Held\]

**0024** Held Invoice list · F7 Pick Held · Main > Pick Held Invoice (F7)

&#91;image: Manage Tool Strip Button Gear icon\]

**0231** Manage Tool Strip Button · Gear icon · Main > gear icon (double-click)

&#91;image: Manage Tool Strip Button Available list\]

**0232** Manage Tool Strip Button · Available list · Manage Tool Strip > Available Buttons (scrolled)

&#91;image: Manage Tool Strip Button Available list\]

**0233** Manage Tool Strip Button · Available list · Manage Tool Strip > Available Buttons (scrolled)

&#91;image: Manage Tool Strip Button Available list\]

**0234** Manage Tool Strip Button · Available list · Manage Tool Strip > Available Buttons (scrolled)

&#91;image: Manage Tool Strip Button Available list\]

**0235** Manage Tool Strip Button · Available list · Manage Tool Strip > Available Buttons (scrolled)

&#91;image: Main screen Returned after tests\]

**0242** Main screen · Returned after tests · Go Back To Main Screen

### 02 Sales Invoice Manager (4)

&#91;image: Sales Invoice Manager Maximized\]

**0007** Sales Invoice Manager · Maximized · Main > Sales Invoice (or Set-Up p1 > Sales Invoice)

&#91;image: Sales Invoice Details View Hyp-I00011\]

**0008** Sales Invoice Details · View Hyp-I00011 · Sales Invoice Manager > select invoice > View Invoice

&#91;image: Show Tax Definition Item tax breakdown\]

**0009** Show Tax Definition · Item tax breakdown · Sales Invoice Details > Show Tax Detail

&#91;image: View Ledger Customer Customer ledger from invoice\]

**0010** View Ledger Customer · Customer ledger from invoice · Sales Invoice Details > Customer Ledger

### 03 Sales returns (3)

&#91;image: Sales Return Manager Open\]

**0011** Sales Return Manager · Open · Main > toolbar 'Sales Return'

&#91;image: View Sales Return Hyp-SR00002\]

**0012** View Sales Return · Hyp-SR00002 · Sales Return Manager > View

&#91;image: New Sales Return Add form\]

**0013** New Sales Return · Add form · Sales Return Manager > Add

### 04 Receive payment (1)

&#91;image: Receive Payment Open\]

**0014** Receive Payment · Open · Main > toolbar 'Receive Payments'

### 05 Test sale workflow (22)

&#91;image: Item Name autocomplete Type Amul\]

**0025** Item Name autocomplete · Type Amul · Main > Item Name (Alt+I)

&#91;image: Select Item With Batch Batch item picker\]

**0026** Select Item With Batch · Batch item picker · Main > add batch item

&#91;image: Enter Batch Quantity F2 on batch item\]

**0027** Enter Batch Quantity · F2 on batch item · Main > select batch line > Change Quantity (F2)

&#91;image: Invoice with 2 lines Qty changed\]

**0028** Invoice with 2 lines · Qty changed · Main

&#91;image: Item Stock Details Show Stock\]

**0029** Item Stock Details · Show Stock · Main > select line > Show Stock

&#91;image: Show Tax Details Tax columns shown\]

**0030** Show Tax Details · Tax columns shown · Main > Show Tax Details

&#91;image: Show Offer Details F12 offer panel\]

**0031** Show Offer Details · F12 offer panel · Main > Show Offer Details (F12)

&#91;image: Customer Manager picker Select customer\]

**0032** Customer Manager picker · Select customer · Main > Customer ...

&#91;image: Customer selected price list Wholesale prices applied\]

**0033** Customer selected price list · Wholesale prices applied · Main > Customer = Lakshman Rao

&#91;image: Pay Now F8 open\]

**0034** Pay Now · F8 open · Main > Pay Now (F8)

&#91;image: Pay Now tab Card Tab\]

**0035** Pay Now tab Card · Tab · Pay Now > Payment Detail > Card

&#91;image: Pay Now tab Cheque Tab\]

**0036** Pay Now tab Cheque · Tab · Pay Now > Payment Detail > Cheque

&#91;image: Pay Now tab Store Credit Tab\]

**0037** Pay Now tab Store Credit · Tab · Pay Now > Payment Detail > Store Credit

&#91;image: Pay Now tab Advance Amount Tab\]

**0038** Pay Now tab Advance Amount · Tab · Pay Now > Payment Detail > Advance Amount

&#91;image: Pay Now tab Approved Pending Tab\]

**0039** Pay Now tab Approved Pending · Tab · Pay Now > Payment Detail > Approved Pending

&#91;image: Pay Now tab Gift Card Tab\]

**0040** Pay Now tab Gift Card · Tab · Pay Now > Payment Detail > Gift Card

&#91;image: Pay Now tab Bank Transfer Tab\]

**0041** Pay Now tab Bank Transfer · Tab · Pay Now > Payment Detail > Bank Transfer

&#91;image: Pay Now tab Food Coupon Tab\]

**0042** Pay Now tab Food Coupon · Tab · Pay Now > Payment Detail > Food Coupon

&#91;image: Pay Now tab More tabs Tab\]

**0043** Pay Now tab More tabs · Tab · Pay Now > Payment Detail > More tabs

&#91;image: Pay Now cash entered Cash 500\]

**0044** Pay Now cash entered · Cash 500 · Pay Now > Cash > Amount Received 500

&#91;image: Returnable Amount After Save Invoice\]

**0045** Returnable Amount · After Save Invoice · Pay Now > Save Invoice (F8)

&#91;image: Main after save Next invoice Hyp-I00014\]

**0046** Main after save · Next invoice Hyp-I00014 · Main

### 06 Set-Up hub (8)

&#91;image: SetUp Page1 Maximized\]

**0047** SetUp Page1 · Maximized · Main > Set-Up (double-click the touch button)

&#91;image: SetUp Page2 icons Page 2\]

**0048** SetUp Page2 icons · Page 2 · Set-Up > page 2

&#91;image: SetUp Page3 icons Page 3\]

**0049** SetUp Page3 icons · Page 3 · Set-Up > page 3

&#91;image: SetUp Page4 icons Page 4\]

**0050** SetUp Page4 icons · Page 4 · Set-Up > page 4

&#91;image: Setup Button Reorder Manager Open\]

**0051** Setup Button Reorder Manager · Open · Set-Up > Rearrange icon

&#91;image: Setup Button Reorder Manager Maximized hidden modules\]

**0052** Setup Button Reorder Manager · Maximized hidden modules · Set-Up > Rearrange (maximized)

&#91;image: SetUp Search Loyalty no result\]

**0227** SetUp Search · Loyalty no result · Set-Up > Search 'Loyalty'

&#91;image: SetUp window Reopened\]

**0236** SetUp window · Reopened · Main > Set-Up

### 07 Items (8)

&#91;image: Item Manager Open\]

**0053** Item Manager · Open · Set-Up p1 > Items

&#91;image: Add New Item Form\]

**0054** Add New Item · Form · Item Manager > Add Item

&#91;image: Category Manager picker Pick category\]

**0055** Category Manager picker · Pick category · Add New Item > Category ...

&#91;image: Tax Manager picker Pick tax\]

**0056** Tax Manager picker · Pick tax · Add New Item > Tax paid while purchasing ...

&#91;image: Add New Item Filled TEST item\]

**0057** Add New Item · Filled TEST item · Item Manager > Add Item (filled)

&#91;image: Item Manager TEST item created\]

**0058** Item Manager · TEST item created · Item Manager after Create

&#91;image: Bulk Edit Open\]

**0059** Bulk Edit · Open · Item Manager > Bulk Update

&#91;image: Item Sales History Corn Flakes\]

**0060** Item Sales History · Corn Flakes · Item Manager > select item > Item Sales History

### 08 GRN and purchase (7)

&#91;image: GRN Manager Open\]

**0061** GRN Manager · Open · Set-Up p1 > GRN

&#91;image: New GRN Maximized empty\]

**0062** New GRN · Maximized empty · GRN Manager > Add Simple GRN

&#91;image: New GRN Item added by barcode\]

**0063** New GRN · Item added by barcode · New GRN > Barcode T00084 + Enter

&#91;image: Supplier Management picker Pick supplier\]

**0064** Supplier Management picker · Pick supplier · New GRN > Supplier ...

&#91;image: New GRN Ready to save\]

**0065** New GRN · Ready to save · New GRN (filled)

&#91;image: Manage Cash Register picker Pay in cash source\]

**0066** Manage Cash Register picker · Pay in cash source · New GRN > Save with Pay In Cash

&#91;image: GRN Manager TEST GRN saved\]

**0067** GRN Manager · TEST GRN saved · GRN Manager after save

### 09 Stock (13)

&#91;image: Manage Stock Open after GRN\]

**0068** Manage Stock · Open after GRN · Set-Up p1 > Manage Stock

&#91;image: Stock Drill Down By category\]

**0069** Stock Drill Down · By category · Manage Stock > Stock Drill Down

&#91;image: Stock Transaction Ledger TEST item\]

**0070** Stock Transaction Ledger · TEST item · Manage Stock > select item > Stock Ledger

&#91;image: Stock Correction confirm Prompt\]

**0071** Stock Correction confirm · Prompt · Manage Stock > Stock Correction

&#91;image: Stock Correction error Warehouse not found\]

**0072** Stock Correction error · Warehouse not found · Manage Stock (All Warehouses selected) > Stock Correction > Yes

&#91;image: Stock Correction form Open\]

**0073** Stock Correction form · Open · Manage Stock > Stock Correction > Yes

&#91;image: Transfer Stock Manager Open\]

**0074** Transfer Stock Manager · Open · Set-Up p1 > Transfer Stock

&#91;image: Warehouse To Warehouse Stock Transfer Add form\]

**0075** Warehouse To Warehouse Stock Transfer · Add form · Transfer Stock > Add Stock Transfer

&#91;image: Warehouse Management picker From warehouse\]

**0076** Warehouse Management picker · From warehouse · Stock Transfer > From Warehouse ...

&#91;image: Warehouse Management picker To warehouse excludes source\]

**0077** Warehouse Management picker · To warehouse excludes source · Stock Transfer > To Warehouse ...

&#91;image: Change Item Quantity F2 in transfer\]

**0078** Change Item Quantity · F2 in transfer · Stock Transfer > F2

&#91;image: Warehouse To Warehouse Stock Transfer Filled 5 units\]

**0079** Warehouse To Warehouse Stock Transfer · Filled 5 units · Stock Transfer (filled)

&#91;image: Transfer Stock Manager TEST transfer saved\]

**0080** Transfer Stock Manager · TEST transfer saved · Transfer Stock after save

### 10 Cash registers (3)

&#91;image: Manage Cash Register Open\]

**0081** Manage Cash Register · Open · Set-Up p1 > Cash Registers

&#91;image: Cash Register Transaction Today\]

**0082** Cash Register Transaction · Today · Cash Registers > View Cash Register Transaction

&#91;image: Add New Cash Register Form\]

**0083** Add New Cash Register · Form · Cash Registers > Add

### 11 Customers (3)

&#91;image: Customer Manager Open\]

**0084** Customer Manager · Open · Set-Up p1 > Customers

&#91;image: Add New Customer Form\]

**0085** Add New Customer · Form · Customers > Add Customer

&#91;image: Loyalty Transaction Details Natasha Jain\]

**0086** Loyalty Transaction Details · Natasha Jain · Customers > select loyalty customer > View Loyalty Transaction

### 12 Suppliers and payments (4)

&#91;image: Supplier Management Open\]

**0087** Supplier Management · Open · Set-Up p1 > Suppliers

&#91;image: Supplier Information View Grocery Bazaar\]

**0088** Supplier Information · View Grocery Bazaar · Suppliers > View Supplier

&#91;image: Make Payments Manager Open\]

**0089** Make Payments Manager · Open · Set-Up p1 > Make Payments

&#91;image: Make Payment To Supplier Add form\]

**0090** Make Payment To Supplier · Add form · Make Payments > Add

### 13 Business location and employees (6)

&#91;image: Business Location Manager Open\]

**0091** Business Location Manager · Open · Set-Up p1 > Business Location

&#91;image: View Business Location Details\]

**0092** View Business Location · Details · Business Location > View

&#91;image: View Business Location Document settings zoom\]

**0093** View Business Location · Document settings zoom · Business Location > View (zoom)

&#91;image: Employee Manager Open\]

**0094** Employee Manager · Open · Set-Up p1 > Employees

&#91;image: Add New Employee Form\]

**0095** Add New Employee · Form · Employees > Add

&#91;image: Access Rights Open\]

**0096** Access Rights · Open · Set-Up p1 > Access Rights

### 14 Reports (21)

&#91;image: Report Manager Open\]

**0097** Report Manager · Open · Set-Up p1 > Reports

&#91;image: Report Manager SalesInvoice group\]

**0098** Report Manager · SalesInvoice group · Reports > SalesInvoice group

&#91;image: Report Manager SalesInvoice page2\]

**0099** Report Manager · SalesInvoice page2 · Reports > SalesInvoice > Next Page

&#91;image: Report Manager SalesInvoice page2 bottom\]

**0100** Report Manager · SalesInvoice page2 bottom · Reports > SalesInvoice > page 2 (scrolled)

&#91;image: Set Parameter Values Run report\]

**0101** Set Parameter Values · Run report · Reports > select report > Run

&#91;image: Print preview 3inch invoice Hyp-I00013\]

**0102** Print preview · 3inch invoice Hyp-I00013 · Run > Preview Report

&#91;image: Print preview 3inch invoice zoom\]

**0103** Print preview · 3inch invoice zoom · Preview (zoom)

&#91;image: Modify Report Query definition\]

**0104** Modify Report · Query definition · Reports > select report > Modify Report

&#91;image: Report Layout Designer Open\]

**0105** Report Layout Designer · Open · Modify Report > Define Layout

&#91;image: Report Layout Designer Maximized\]

**0106** Report Layout Designer · Maximized · Layout designer maximized

&#91;image: Report Layout Designer Page properties\]

**0107** Report Layout Designer · Page properties · Layout designer > Properties > Page

&#91;image: Layout XML stock 3inch Show Layout XML\]

**0108** Layout XML stock 3inch · Show Layout XML · Layout designer > Show Layout XML

&#91;image: Layout XML stock 3inch Footer and TotalFields\]

**0109** Layout XML stock 3inch · Footer and TotalFields · Show Layout XML (scrolled)

&#91;image: Selected Fields list scroll\]

**0110** Selected Fields list · scroll · Layout designer > Selected Fields

&#91;image: Selected Fields list scroll\]

**0111** Selected Fields list · scroll · Layout designer > Selected Fields

&#91;image: Selected Fields list scroll\]

**0112** Selected Fields list · scroll · Layout designer > Selected Fields

&#91;image: Selected Fields list scroll\]

**0113** Selected Fields list · scroll · Layout designer > Selected Fields

&#91;image: Selected Fields list scroll\]

**0114** Selected Fields list · scroll · Layout designer > Selected Fields

&#91;image: Report search error Bug\]

**0131** Report search error · Bug · Reports > All group > type in search box

&#91;image: Choose Report Action Run no params\]

**0132** Choose Report Action · Run no params · Reports > Date Wise Profit Analysis > Run

&#91;image: Report Result grid Profit analysis\]

**0133** Report Result grid · Profit analysis · Run > Preview

### 15 XML4 invoice format test (21)

&#91;image: Report Manager clones Clone Sales Invoice Grocery\]

**0115** Report Manager clones · Clone Sales Invoice Grocery · Reports > select 'Sales Invoice Grocery' > Clone Report

&#91;image: Layout Designer Grocery copy Original layout\]

**0116** Layout Designer Grocery copy · Original layout · Copy of Sales Invoice Grocery > Modify > Define Layout

&#91;image: Grocery Selected Fields list\]

**0117** Grocery Selected Fields · list · Layout designer > Selected Fields

&#91;image: Grocery Selected Fields list\]

**0118** Grocery Selected Fields · list · Layout designer > Selected Fields

&#91;image: Grocery Selected Fields list\]

**0119** Grocery Selected Fields · list · Layout designer > Selected Fields

&#91;image: Grocery Selected Fields list\]

**0120** Grocery Selected Fields · list · Layout designer > Selected Fields

&#91;image: Grocery Selected Fields list\]

**0121** Grocery Selected Fields · list · Layout designer > Selected Fields

&#91;image: Layout Xml Input Form Set Layout XML\]

**0122** Layout Xml Input Form · Set Layout XML · Layout designer > Set Layout XML

&#91;image: Layout Xml Input Form XML4 pasted\]

**0123** Layout Xml Input Form · XML4 pasted · Set Layout XML (XML4 pasted)

&#91;image: Layout Designer XML4 Applied\]

**0124** Layout Designer XML4 · Applied · Set Layout XML > OK

&#91;image: Layout Designer XML4 Zoom bands\]

**0125** Layout Designer XML4 · Zoom bands · Designer zoom

&#91;image: Modify Report copy After layout save\]

**0126** Modify Report copy · After layout save · Designer Save > back to Modify Report

&#91;image: Report list Copy renamed\]

**0127** Report list · Copy renamed · Modify Report > Update

&#91;image: Set Parameter Values Run XML4\]

**0128** Set Parameter Values · Run XML4 · Run XML4 copy

&#91;image: XML4 Print preview Hyp-I00013\]

**0129** XML4 Print preview · Hyp-I00013 · Run > Preview Report

&#91;image: XML4 Print preview Zoom issues\]

**0130** XML4 Print preview · Zoom issues · Preview zoom

&#91;image: Report list Two test copies\]

**0237** Report list · Two test copies · Reports > search 'Grocery' + Enter

&#91;image: Layout Xml Input Form Corrected XML4\]

**0238** Layout Xml Input Form · Corrected XML4 · Copy (2) > Modify > Define Layout > Set Layout XML

&#91;image: Layout Designer corrected Applied\]

**0239** Layout Designer corrected · Applied · Set Layout XML > OK

&#91;image: Corrected XML4 preview Hyp-I00013\]

**0240** Corrected XML4 preview · Hyp-I00013 · Run > Preview (corrected)

&#91;image: Corrected XML4 preview Zoom\]

**0241** Corrected XML4 preview · Zoom · Preview zoom (corrected)

### 16 Barcode printing (6)

&#91;image: Sticker Sheet Settings Open\]

**0134** Sticker Sheet Settings · Open · Set-Up p1 > Barcode Printing

&#91;image: Add New Sticker Sheet Setting Form\]

**0135** Add New Sticker Sheet Setting · Form · Barcode Printing > Add

&#91;image: Sticker error No layout\]

**0136** Sticker error · No layout · Sticker sheet > Print Preview without design

&#91;image: Report Navigator sticker layouts Pick design\]

**0137** Report Navigator sticker layouts · Pick design · Sticker sheet > Design Name ...

&#91;image: Sticker Print preview TEST item 48x24\]

**0138** Sticker Print preview · TEST item 48x24 · Sticker sheet > Print Preview (F5)

&#91;image: Sticker Print preview Zoom\]

**0139** Sticker Print preview · Zoom · Sticker preview zoom

### 17 Set-Up page 2 modules (18)

&#91;image: Warehouses Open\]

**0140** Warehouses · Open · Set-Up p2 > Warehouses

&#91;image: Item Locations Open\]

**0141** Item Locations · Open · Set-Up p2 > Item Locations

&#91;image: Cheques Open\]

**0142** Cheques · Open · Set-Up p2 > Cheques

&#91;image: Transfer Cash Open\]

**0143** Transfer Cash · Open · Set-Up p2 > Transfer Cash

&#91;image: Financial Accounts Open\]

**0144** Financial Accounts · Open · Set-Up p2 > Financial Accounts

&#91;image: Financial Transactions Auto posted GRN\]

**0145** Financial Transactions · Auto posted GRN · Set-Up p2 > Financial Transactions

&#91;image: Financial Transactions Sales postings\]

**0146** Financial Transactions · Sales postings · Financial Transactions (scrolled)

&#91;image: Sortings Open\]

**0147** Sortings · Open · Set-Up p2 > Sortings

&#91;image: Categories Open\]

**0148** Categories · Open · Set-Up p2 > Categories

&#91;image: Reorder Management Open\]

**0149** Reorder Management · Open · Set-Up p2 > Reorder Manager

&#91;image: Stock Transactions Today\]

**0150** Stock Transactions · Today · Set-Up p2 > Stock Transactions

&#91;image: Stock Ledger Open\]

**0151** Stock Ledger · Open · Set-Up p2 > Stock Ledger

&#91;image: Purchase Orders Open\]

**0152** Purchase Orders · Open · Set-Up p2 > Purchase Orders

&#91;image: New General PO Form\]

**0153** New General PO · Form · Purchase Orders > Add

&#91;image: Purchase Returns Open\]

**0154** Purchase Returns · Open · Set-Up p2 > Purchase Returns

&#91;image: Credit Card Slips Open\]

**0155** Credit Card Slips · Open · Set-Up p2 > Credit Card Slips

&#91;image: Measuring Units Open\]

**0156** Measuring Units · Open · Set-Up p2 > Measuring Units

&#91;image: Customer Groups Open\]

**0157** Customer Groups · Open · Set-Up p2 > Customer Groups

### 18 Set-Up page 3 modules (18)

&#91;image: Offers Open\]

**0158** Offers · Open · Set-Up p3 > Offers

&#91;image: Tax Management Open\]

**0159** Tax Management · Open · Set-Up p3 > Tax Management

&#91;image: Banks Open\]

**0160** Banks · Open · Set-Up p3 > Banks

&#91;image: Add New Offer Form\]

**0161** Add New Offer · Form · Offers > Add

&#91;image: Manage Offer Type List\]

**0162** Manage Offer Type · List · Add New Offer > Offer Type ...

&#91;image: Manage Offer Type List bottom\]

**0163** Manage Offer Type · List bottom · Offer types (scrolled)

&#91;image: Bank Accounts Open\]

**0164** Bank Accounts · Open · Set-Up p3 > Bank Accounts

&#91;image: Daily Sales Today\]

**0165** Daily Sales · Today · Set-Up p3 > Daily Sales

&#91;image: Profit and Loss Item wise\]

**0166** Profit and Loss · Item wise · Set-Up p3 > Profit & Loss

&#91;image: Document Notes Open\]

**0167** Document Notes · Open · Set-Up p3 > Document Notes

&#91;image: Estimates Open\]

**0205** Estimates · Open · Set-Up p3 > Estimates

&#91;image: Deliveries Open\]

**0206** Deliveries · Open · Set-Up p3 > Deliveries

&#91;image: SMS Open\]

**0207** SMS · Open · Set-Up p3 > SMS

&#91;image: Databases Open\]

**0208** Databases · Open · Set-Up p3 > Databases

&#91;image: Access Requests Open\]

**0209** Access Requests · Open · Set-Up p3 > Access Requests

&#91;image: Schedules Open\]

**0210** Schedules · Open · Set-Up p3 > Schedules

&#91;image: Tax Structures Open\]

**0211** Tax Structures · Open · Set-Up p3 > Tax Structures

&#91;image: Companies Open\]

**0212** Companies · Open · Set-Up p3 > Companies

### 19 Settings (37)

&#91;image: System Settings Hub\]

**0168** System Settings · Hub · Set-Up p3 > Settings

&#91;image: Invoice Settings Page1\]

**0169** Invoice Settings · Page1 · Settings > Invoice > Page1

&#91;image: Invoice Settings Page2\]

**0170** Invoice Settings · Page2 · Settings > Invoice > Page2

&#91;image: Invoice Settings Page3\]

**0171** Invoice Settings · Page3 · Settings > Invoice > Page3

&#91;image: Invoice Settings Customer Display\]

**0172** Invoice Settings · Customer Display · Settings > Invoice > Customer Display Settings

&#91;image: Printer Setting Open\]

**0173** Printer Setting · Open · Settings > Printer

&#91;image: Currency Setting Open\]

**0174** Currency Setting · Open · Settings > Currency

&#91;image: Technical Settings Application tab\]

**0175** Technical Settings · Application tab · Settings > Technical

&#91;image: Technical Settings Database tab\]

**0176** Technical Settings · Database tab · Settings > Technical > Database

&#91;image: General Settings Application tab\]

**0177** General Settings · Application tab · Settings > General > Application

&#91;image: General Settings Advance Functionalities\]

**0178** General Settings · Advance Functionalities · Settings > General > Advance Functionalities

&#91;image: General Settings Item Definition\]

**0179** General Settings · Item Definition · Settings > General > Item Definition

&#91;image: General Settings All Documents\]

**0180** General Settings · All Documents · Settings > General > All Documents

&#91;image: General Settings Label\]

**0181** General Settings · Label · Settings > General > Label

&#91;image: General Settings Stock Transfer\]

**0182** General Settings · Stock Transfer · Settings > General > Stock Transfer

&#91;image: General Settings Customer Item\]

**0183** General Settings · Customer Item · Settings > General > Customer Item

&#91;image: General Settings Employee\]

**0184** General Settings · Employee · Settings > General > Employee

&#91;image: Date Format Setting Open\]

**0185** Date Format Setting · Open · Settings > Date Settings

&#91;image: Backup Setting Open\]

**0186** Backup Setting · Open · Settings > Backup

&#91;image: Email Setting Manager Open\]

**0187** Email Setting Manager · Open · Settings > Email

&#91;image: Weighing Scale Setting Open\]

**0188** Weighing Scale Setting · Open · Settings > Weighing Scale

&#91;image: Code Format Open\]

**0189** Code Format · Open · Settings > Code Format

&#91;image: Manage FA User Field Open\]

**0190** Manage FA User Field · Open · Settings > FA Fields

&#91;image: Manage Item User Field Open\]

**0191** Manage Item User Field · Open · Settings > Item Fields

&#91;image: Manage Customer User Field Open\]

**0192** Manage Customer User Field · Open · Settings > Customer Fields

&#91;image: Manage Supplier User Field Open\]

**0193** Manage Supplier User Field · Open · Settings > Supplier Fields

&#91;image: Manage Customer Item User Field Open\]

**0194** Manage Customer Item User Field · Open · Settings > Customer Item Fields

&#91;image: Rearrange Setup Button Reorder Manager\]

**0195** Rearrange · Setup Button Reorder Manager · Settings > Rearrange

&#91;image: Cloud Settings Online shop sync\]

**0196** Cloud Settings · Online shop sync · Settings > Cloud Settings

&#91;image: Pole Display Setting Open\]

**0197** Pole Display Setting · Open · Settings > Pole Display

&#91;image: User Interface Setting Open\]

**0198** User Interface Setting · Open · Settings > User Interface

&#91;image: Online Shop Settings Open\]

**0199** Online Shop Settings · Open · Settings > Online Shop

&#91;image: Financial Account Settings Open\]

**0200** Financial Account Settings · Open · Settings > FA Setting

&#91;image: Category Tree Manager Open\]

**0201** Category Tree Manager · Open · Settings > Category Tree

&#91;image: Send Sms Setting Open\]

**0202** Send Sms Setting · Open · Settings > SMS Settings

&#91;image: Additional Licenses Open\]

**0203** Additional Licenses · Open · Settings > Additional Licenses

&#91;image: Manage TimeToken User Field Open\]

**0204** Manage TimeToken User Field · Open · Settings > Time Token

### 20 Set-Up page 4 modules (14)

&#91;image: Balance Sheet PL TB Open\]

**0213** Balance Sheet PL TB · Open · Set-Up p4 > Balance Sheet

&#91;image: Profit and Loss statement Today\]

**0214** Profit and Loss statement · Today · Balance Sheet > Profit And Loss > View Details

&#91;image: Collections Open\]

**0215** Collections · Open · Set-Up p4 > Collections

&#91;image: Event Logs Open\]

**0216** Event Logs · Open · Set-Up p4 > Event Logs

&#91;image: Price Lists Wholesale\]

**0217** Price Lists · Wholesale · Set-Up p4 > Price Lists

&#91;image: Time Token Open\]

**0218** Time Token · Open · Set-Up p4 > Time Token

&#91;image: Credit Note Open\]

**0219** Credit Note · Open · Set-Up p4 > Credit Note

&#91;image: Supplier Cheque Open\]

**0220** Supplier Cheque · Open · Set-Up p4 > Supplier Cheque

&#91;image: Graph Manager Open\]

**0221** Graph Manager · Open · Set-Up p4 > Graph

&#91;image: Time In Time Out Open\]

**0222** Time In Time Out · Open · Set-Up p4 > Time In Time Out

&#91;image: Drill Downs Open\]

**0223** Drill Downs · Open · Set-Up p4 > Drill Downs

&#91;image: Graph parameters Run\]

**0224** Graph parameters · Run · Graph > Run

&#91;image: Select Cash Register Picker\]

**0225** Select Cash Register · Picker · Graph params > Cash Register ...

&#91;image: Graph View Cash Register Pie\]

**0226** Graph View · Cash Register Pie · Graph > Preview

### 21 Dashboard and About (3)

&#91;image: Dashboard Open\]

**0228** Dashboard · Open · Set-Up > DashBoard

&#91;image: Dashboard Maximized\]

**0229** Dashboard · Maximized · DashBoard (maximized)

&#91;image: About Us Version\]

**0230** About Us · Version · Set-Up > About Us
