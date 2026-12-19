# cbatch_05 visual findings

Investigation only. Every contact sheet listed in cbatch_05.txt was opened. D043 and D046, missed by cbatch_02, were also opened. Live original and SmartPOS window were not opened.

## D043 How can I change the tax of saved sales invoice
- pages looked: 1/1
- topics: SALES_INVOICE, TAX, MAIN_BILLING
- CUSTOM_FONT extract; rendered page is readable text only, no screenshot.
- Set-Up > Sales Invoices. Select invoice, Edit Sales Invoice. Invoice opens in billing screen. Click Change Sales Tax on tool strip. If missing, Manage Tool Strip Button and shift Change Sales Tax into tool strip.
- Apply To Selected Items or Apply To Complete Sales Invoice. Complete invoice by entering payment received and saving.
- unread: none

## D046 How can I give last minute discount to my customer
- pages looked: 6/6
- topics: MAIN_BILLING, OFFER
- Spot discount is last-moment discount. Invoice level and item level.
- Main Invoice Screen, add items, Spot Discount on tool strip of Main Invoice Screen.
- Window title `Spot Discount Details`. Radios: `Add Spot Discount for Total Invoice Bill amount` and `Add Spot Discount for Selected Item`.
- Item path (page 3): select item, Spot Discount. `Item Discount` shows Barcode, Item Name, Good Day Rich Butter Cream. Radios `Discount Amount` and `Discount Percentage (%)`. Checkbox `Apply Discount After Tax`, button `Apply Discount Before Tax`. Read-only: Current Item Basic Price, Current Item Sales Price, Current Item Quantity, Discount Percentage, Discount Amount Before Tax, Total Item Sales Price After Tax, Discount Amount After Tax, New Item Total Sales Price. `Reason for Discount`. Buttons `OK (F8)` and `Cancel`.
- Invoice path (page 5): `Invoice Discount`, Discount Amount or Discount Percentage, Apply Discount After Tax / Apply Discount Before Tax, Current Invoice Amount Before Tax, Current Invoice Amount After Tax, Total Discount Amount, New Invoice Amount, Reason for Discount, OK (F8) / Cancel.
- Page 6: invoice-level discount shows in `Discount Amount` on the right totals panel, not against a specific item. Text: discount applied will get displayed in `Discount included` and not against any specific item.
- unread: none

## D119 How to Add Spot Discount
- pages looked: 4/4
- topics: MAIN_BILLING
- Same Spot Discount flow as D046. Item level Add Spot Discount for Selected Item. Invoice level Add Spot discount for Total Invoice Bill amount. Discount Amount or Discount Percentage. Discount Included.
- unread: none

## D120 How to add Sticker sheet setting in HDPOSsmart
- pages looked: 3/3
- topics: BARCODE_PRINT, SETTINGS
- Set-Up 1st page Barcode Printing, then Set-Up Barcode Printing, click Add Sticker Sheet Setting.
- Sticker Sheet Settings Name required. Sticker Sheet Settings Description.
- Sticker Sheet Design Name: Sticker Sheet Design name which will show the user of reports defined in Reports Manager starting with the name Stickers.
- Add Item: barcode or item name or search code. New Barcode or Item Name or Search code as required.
- Fields: Additional Top Margin, Additional Left Margin, Distance between two rows, Distance between two columns, Blank Stickers, Stickers in one Row. User needs to enter number of stickers that he/she wants to print in a row.
- Batch information checkboxes: Purchase Date, Expiry Date, Manufacture Date, Allow Special Characters in Barcode, Months after Manufacture Date, For Older versions of Excel click on.
- Print Each Page as a Separate Print Job. Wait for seconds after printing pages. Save button to save the settings. Click Print button to print the Stickers.
- unread: none

## D121 How to add stock for items through excel file
- pages looked: 9/9
- topics: ITEM, STOCK
- Set-Up 1st page Item, Manage Items, Upload Items.
- Warning: `This functionality makes bulk changes to your data. We suggest that you backup your database before making bulk changes to your database now?` Yes / No / Cancel.
- Database is backed up successfully. OK.
- Import Data for Items. Item Template Wizard. Item Template with Stock: Category, Barcode, ItemName, SalesPriceBeforeTax, SalesTaxPercent, SalesPriceAfterTax, MRP, PurchasePriceBeforeTax, PurchaseTaxName, PurchaseTaxPercent, PurchasePriceAfterTax, PurchaseMeasuringUnit, ConversionFactor, Stock, WarehouseName, ItemImage, CategoryImage, ItemOptions.
- Backup save completed. Stock, Warehouse required. Enter values for columns as required. Save the excel file and close it.
- Import Data for Items: For Excel 2007 and later versions click on. Select file. Start Import.
- Success: `Import of "C:\Users\...\ItemData.xlsx" is completed successfully.` Line: Item: Briyani Cake added successfully.
- Manage Stock shows updated qty.
- unread: none

## D122 How to add supplier place of supply in HDPOSsmart
- pages looked: 3/3
- topics: SUPPLIER, GST
- Place of supply is place where goods/services consumed. India GST setting on Settings > Settings > General. Use India GST.
- Set-Up 1st page Suppliers. Manage Supplier. Add Supplier / Edit Supplier. 3 dotted button to add Place of Supply.
- State Manager: select Place of Supply, Save. Selected Place of Supply shows on supplier. Update.
- unread: none

## D123 How to add UIN holder customer in HDPOS smart
- pages looked: 3/3
- topics: CUSTOMER, GST
- UIN Holder checkbox in customer master available only if Use India GST is checked. Settings > Settings > General > Use India GST.
- Set-Up 1st page Customers. Add Customer. Check Is UIN Holder. Save. Existing customer: Edit Customer, check Is UIN Holder, Update.
- unread: none

## D124 How to adjust customer pending amount with sales return amount
- pages looked: 7/7
- topics: SALES_RETURN, CUSTOMER, RECEIVE_PAYMENT
- Unpaid pending remains after cheque/approved pending. Return amount adjusts that pending.
- Main Invoice Screen, Sales Return tool strip, Sales Return Manager. Invoice Number, Add All Items From Invoice, Select Invoice, New Sales Return Window.
- Issue Store Credit to Return Cash. Accept (F8).
- Confirm: `Are you sure, you want to return invoice amount by cash?` Yes / No.
- Yes: `Customer Refundable Amount is Zero.` OK.
- Information: `Customer Refundable Amount is Zero.`
- unread: none

## D125 How to adjust partial payment against pending Invoices in HDPOS smart
- pages looked: 3/3
- topics: RECEIVE_PAYMENT, CUSTOMER
- Receive Payment from Set-Up 1st page. Add Receive Payment. Select Customer. Pending invoices listed.
- Enter Amount Received. Adjust the Pending Amount by clicking Adjust Balance. Adjusted Amount has been changed.
- Save / Save & Print. Pending reduces by the received amount.
- unread: none

## D126 How to allow scanning of labels from current warehouse only
- pages looked: 4/4
- topics: LABEL, SETTINGS, MAIN_BILLING
- Set-Up 4th page Settings > General Setting > Label tab.
- Check Scanning with Label Allow only from current Warehouse. Apply.
- Note: When creating Sales Invoice for an item, user will get the option to select labels of only current warehouse.
- unread: none

## D127 How to apply a Price List for a customer Group
- pages looked: 18/18
- topics: PRICE_LIST, CUSTOMER, SETTINGS, MAIN_BILLING
- Steps: Create Customer Group, Assign Customer to Customer Group, Enable Customer Group Price in Invoice Settings, Create Price list, Enter Price list, Price list reflects in invoice.
- Set-Up 3rd page Customer Groups. Add Customer Group: Group Name, Description, Create (F8) / Cancel.
- Set-Up 1st page Customer Manager. Edit Customer, Customer Group Section, select Customer Group, Update.
- 4th page Settings > Invoice Setting. Checkbox Customer Group Price. Apply.
- 3rd page Manage Price list. Add Item Price List, Price List Name.
- Add Item Price List: Regular Customer / Price List tabs. Default Price Use Default Discount / Default Decrease / Increase Amount. Apply Only For Selected Customer Group. Customer Group. OK (F8) / Cancel.
- Price list screen: list of all items with Sales price and MRP. Add New Price, Add item price, Add item from the tool strip.
- Add New Price: New Item Price, Sales Price, MRP (Printed MRP). OK (F8) / Cancel.
- Invoice: select customer related to Regular Customer Price List. Price not applied based on selected customer until customer selected. Items use price list price.
- unread: none

## D128 How to apply commission only for items those are without item level executive commission
- pages looked: 13/13
- topics: EMPLOYEE, MAIN_BILLING, SALES_INVOICE, SETTINGS
- 4th page Settings > Invoice. Check Show Invoice Item Level Sales Executive Panel. Check Show Invoice Level Sales Executive also. Check Apply Commission only for items without item Level Executive. Apply.
- Main invoice: select item, Customer name shown, assign executive per item from Sales commission panel.
- First item has item-level executive. Second item also has item executive. Pay Now, Save Invoice.
- Sales Invoice Manager, View Sales Invoice. Invoice Details show sales commission per line and total.
- Invoice-level commission treated as item level commission for those items.
- unread: none

## D129 How to apply discount on selected item when making GRN in HDPOS smart
- pages looked: 3/3
- topics: GRN_PURCHASE
- Set-Up 2nd page GRN. Add Simple GRN. Select Supplier and Warehouse. Add items. Apply Discount.
- Apply Discount On Selected Items: Selected Item(s), Total Before Tax, Total Tax Amount, Total Amount. Discount On Total Before Tax / Discount Percent (%), OK (F8) / Cancel.
- Flat discount or percentage. Discount On Total before Tax if discount on total amount. Item Level Discount Percent column. Save.
- unread: none

## D130 How to apply discount on total purchase without affecting your purchase price
- pages looked: 10/10
- topics: GRN_PURCHASE, SETTINGS, ACCOUNTS_FA
- General Settings > All Documents > GRN. Check Allow to add discount in GRN with No Effect on purchase price. Apply.
- New GRN. Discount Amount field appears. Enter discount, give flat discount, Apply discount. Grand Total = Total amount - discount.
- FA transaction: Purchase A/c debit total purchase amount; Supplier A/c credit total payable; Purchase Discount A/c credit total discount.
- unread: none

## D131 How to apply multiple prices for an item
- pages looked: 6/6
- topics: PRICE_LIST, MAIN_BILLING
- Set-Up Price List. Add Price List. Default discount/increase, business location, customer group. OK.
- Price list details with Sales Price and MRP. Add New Price: Basic Price, Sales Price (No MRP), MRP (Printed MRP). OK (F8) / Cancel.
- Item Additional Price Manager when item entered on main screen. Select price, OK.
- unread: none

## D132 How to apply salary rule to a employee
- pages looked: 5/5
- topics: SALARY, EMPLOYEE
- Set-Up Employee, Add Employee. Define Salary, Modify Salary.
- Define Salary: Gross Salary, Salary Parts, CTC / Month, CTC / Year, Modify Salary, Apply Rule, Calculate Salary.
- Basic Salary Gross Salary, Salary Parts, Salary Deductions. CTC/Month = Gross Salary : Employee Contribution. CTC/Year = CTC/Month * 12.
- unread: none

## D133 How to apply spot discount on basic sales price of an item or invoice
- pages looked: 5/5 (c02 blank)
- topics: MAIN_BILLING, TAX
- Spot Discount, Spot Discount Details. Add Spot Discount for Total Invoice Bill amount. Check Apply Discount before Tax. Enter Discount Percentage. OK.
- Before-tax discount fields: Current Item Basic Price, Current Item Sales Price, Discount Amount on Basic Price, Discount Amount After Tax, New Item Total Sales Price, New Item Sales Price After Tax. Reason for Discount.
- Pay Now Save Invoice. Tax Details show discount.
- unread: none

## D134 How to apply TCS at the time of Sales Invoice and GRN in HDPOS smart
- pages looked: 5/5
- topics: TAX, GST, MAIN_BILLING, GRN_PURCHASE, SETTINGS
- Collect Tax in Sales Invoice. Change Sales Tax on tool strip. From Tax Structure select TCS. Apply To Complete Sales Invoice / Apply To Selected Items. OK.
- Sales Invoice Details shows TCS amount.
- GRN: Add Simple GRN, Change Purchase Tax. Select TCS. Apply To Complete GRN / Apply To Selected Items.
- Settings General: Use Invoice Level Tax. Maintain separate Tax for Out of State for each item.
- unread: none

## D135 How to apply the trial key after the Trial Period extension for HD Products
- pages looked: 5/5
- topics: INSTALL_LICENSE
- Continue Trial / Product Registration. Computer Id. Registration Key, OK, Cancel. Email Registration Form.
- OS file copy of trial key and exe permissions OUT_OF_APP_SCOPE except in-app Product Registration window.
- unread: none

## D136 How to assign a collection to a cash register
- pages looked: 5/5
- topics: CASH_REGISTER, ITEM, SETTINGS, MAIN_BILLING
- Set-Up 1st page Cash Registers. Edit Cash Register. Advance. Collection In Cash Register Detail: Only Allow Collection, Item Collection, Save / Cancel.
- Restart: `Changes in the advance search condition for the cash register will not take effect till you restart the application. Do you want to restart the application now?` Yes / No.
- Main screen Item Manager shows only items of assigned collection.
- unread: none

## D137 How to assign a login to a cash register
- pages looked: 4/4
- topics: CASH_REGISTER, EMPLOYEE
- Manage Cash Register, Edit Cash Register. Associate Cash Register with this Login. From For Login. Update.
- Note: Once you associate an employee Login to a specific Cash register the user will not be able to change his Cash register or business location.
- unread: none

## D138 How to assign a table number to a sales invoice
- pages looked: 5/5
- topics: KOT_RESTAURANT, SETTINGS, PAY_NOW, MAIN_BILLING
- 4th page Settings > Invoice Settings. Show Dining Table Panel. Apply.
- Table Manager Add Table: Business Location, Table Name, No of Chairs, Save / Cancel.
- Main screen Hold button. Choose button to select table. Pick held invoice. Pay Now, Save.
- Pay Now shows table related fields.
- unread: none

## D139 How to assign a warehouse to a customer in HDPOS smart
- pages looked: 13/13
- topics: CUSTOMER, STOCK, SETTINGS, MAIN_BILLING
- General Settings All Documents Customer Definition: Allow to associate Customer with Warehouse. Apply.
- Add Customer, Save. Warehouses Add New Warehouse, Is Active. Transfer Stock to customer warehouse.
- Customer form Warehouse field. Main invoice: select customer, warehouse qty used, Pay Now Save.
- unread: none

## D140 How to assign Credit Limit to a Customer
- pages looked: 3/3
- topics: CUSTOMER
- Set-Up 1st page Customer. Manage Customer. Add Customer. Add Customer screen Credit Limit / FA section. Uncheck Use System Default Credit Limit. Enter Credit Limit. Save.
- unread: none

## D141 How to assign invoice level sales commission to an employee
- pages looked: 4/4
- topics: EMPLOYEE, MAIN_BILLING, SALES_INVOICE
- Employee Sales Commission Percent box. Main invoice Sales Executive Name. Pay Now Save Invoice.
- Sales Invoice Manager View Sales Invoice shows commission.
- Example: commission is 2%. Total invoice 1500. Commission 1500*2% =30.
- unread: none

## D142 How to assign item level and invoice level sales employee commission for a sales invoice
- pages looked: 6/6
- topics: EMPLOYEE, SETTINGS, MAIN_BILLING, SALES_INVOICE
- Invoice Settings: Show Invoice Item Level Sales Executive Panel. Show Invoice Level Sales Executive also. Apply.
- Select item, Sales commission panel employee. Invoice Sales Executive Name. Pay Now.
- Sales Invoice Details: item commission and invoice commission.
- unread: none

## D143 How to assign item level sales employee commission for a sales invoice
- pages looked: 9/9
- topics: EMPLOYEE, SETTINGS, MAIN_BILLING
- Employee Sales Commission Percent. Invoice Settings Show Invoice Item Level Sales Executive Panel, Apply.
- Per item Sales commission panel. Pay Now Save. Invoice Details commission.
- Note: For e.g. I have given the value as 5, so this employee will be shown with number 5 in the panel of sales commission on main screen.
- unread: none

## D144 How to assign label number for an Item while making an invoice
- pages looked: 3/3
- topics: LABEL, MAIN_BILLING
- Invoice screen Add Labels toolbar or CTRL + L. Add Labels: Item Name, Item Quantity, Number of Label, Select Label, Select Label section, OK / Cancel.
- Validate Label Number: `Label "245183190487905" does not exist in system. Do you want to Continue ?` Yes / No.
- unread: none

## D145 How to assign preferred supplier to Items
- pages looked: 5/5
- topics: ITEM, SUPPLIER, GRN_PURCHASE
- Manage Items Edit Item. Preferred Supplier. Update.
- Bulk Update: search, Preferred Supplier, Apply to selected item, Apply to all with search condition as required.
- Preferred supplier auto-fills when stock less than reorder level / purchase orders.
- unread: none

## D146 How to assign salary expense and other financial accounts for salary statement in HDPOS smart
- pages looked: 5/5
- topics: SALARY, ACCOUNTS_FA, SETTINGS
- Salary Statement, System Setting. GENERAL FA SETTINGS EMPLOYEE FA WEEKLY HOLIDAY.
- System Start Date. Show Overtime Related Fields in Pay slip. Calculate Gratuity. Allow System To Calculate leave.
- Salary FA Settings: Bonus Expense, Gratuity, Incentive Expenses, Overtime Salary Expenses, Production Incentive Expense, Salary Party Cash, LIC Policy Payable, Employee TDS Payable, Salary Expense Account Setting, Select Business Location. Assign, Change.
- Employee FA: Bonus A/C, Current A/C, Gratuity A/C, Backend Account. Weekly Holiday Business Location Monday-Sunday.
- unread: none
