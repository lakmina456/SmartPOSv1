# cbatch_18 visual findings

Investigation only. Every page image for D421 through D430 was opened (full page JPG). Contact sheet D421 c01 was opened. Live original and SmartPOS were not opened.

## D421 How to export all column data from any grid in HDPOS smart to an excel file
- pages looked: 4/4
- contacts: 1
- topics: EXPORT, GRID, EXCEL, INVOICE
- Every feature is maintained in a separate screen (Manage Items, Manage RIE, Manage Customer, Manage Sales Invoice, Manage Stock). Tool bar buttons plus grid entries.
- Exporting all column data to excel from any grid is possible only when the associated screen has a Search Box.
- Example: Manage Sales Invoice. Set-Up, 1st page Sales Invoice.
- Click the button beside the search box to export the grid.
- Manage Sales Invoice columns: Business Location, Inv. Number, Invoice Date, Grand Total, Tax Grand Total, Total Item Qty, Payment Status.
- Filters: From Date, To Date, Apply Date, Show Invoices Only Cleared / Pending / Delivered / Not Delivered / Web Order.
- Sample Showing "19" Records. Reset Page.
- Save As type `Excel Workbook(*.xlsx)`. File name DataExport.
- Success: `Data was saved successfully as "C:\Users\HyperDrive43\Desktop\DataExport.xlsx".` OK.
- Excel sheet ExportData_20151213145353 lists all sales invoice rows and all grid columns.
- Same method for every screen that has a Search Box field.
- unread: none

## D422 How to export and import Access Rights in HDPOS smart
- pages looked: 8/8
- contacts: 2
- topics: ACCESS_RIGHTS, EXPORT, IMPORT, LOGIN
- Title on PDF: How to export and import employee's access rights in HDPOS smart?
- Export/import access rights so a new database does not need rights rebuilt from the beginning. Import also creates the access rights for employees.
- Set-Up 1st page Access Rights. Manage Access Rights.
- Two flows: Access Rights Template, and Access Rights Data.

### Template
- Export Access Rights Template toolbar button.
- Save As type `Access Rights Template(*.HDART)`. File name ACCESSRIGHTS.HDART.
- Success: `Access Rights Template are saved in "E:\ACCESSRIGHTS.HDART" file.` OK.
- New database: create employee logins first.
- Import Access Rights Template.
- Warning: `You are about to make bulk changes to your data.` `We suggest that you back up your database before making bulk changes to your data. Do you want to back up your database now?` Yes / No / Cancel.
- Select Access Rights Template file ACCESSRIGHTS.HDART, Open. Type filter `Access Rights(*.HDART)`.
- Information: `Access rights import successfully.` OK.
- Imports Login Groups, Computer Groups, Functionality Groups, Password for functionalities. Does not import data related to Logins and Computers.
- Note: `Reset and Import Access Rights Template` first resets all access rights, then imports the template.

### Data
- Export Access Rights Data.
- Save as type `Access Rights Template(*.HDARD)` on the Save As dialog even though the file is data. File name ACCESSRIGHTS.HDARD.
- Success: `Access Rights Data are saved in "E:\ACCESSRIGHTS.HDARD" file.` OK.
- Step 3 text still says `You will see a success message after exporting template.`
- Import Access Rights Data. Same Warning as template.
- Select Access Rights Data file ACCESSRIGHTS.HDARD. Type filter `Access Rights Data(*.HDARD)`.
- Step 8 on the data flow still says `You will see success message after importing access rights template successfully.`
- Information: `Access rights import successfully.` OK.
- Imports all Access Rights Template and Data. After import, Manage Access Rights shows login rows (sample Deepak Purchase; Accounts POSMain - Set Up). Total Records 4.
- Note: `Reset and Import Access Rights Data` first resets all access rights, then imports the data.
- unread: none

## D423 How to export customers from HDPOS to an excel file
- pages looked: 3/3
- contacts: 1
- topics: CUSTOMER, EXPORT, EXCEL
- Set-Up 1st page Customers. Manage Customer. Export Customer.
- Grid columns: Customer Code, Name, Search Code, Customer Group Name, Is Enrolled For Loyalty Points.
- Customer Group pane Total Records 4. Customer list Total Records 15 sample.
- Filters: Show Images, Show Only Customer With Pending Payment, Days, Show Active, Show Inactive, Show All.
- Save As File name Customer List. Save as type `Excel Workbook(*.xlsx)`.
- Success: `'Customer List' was saved successfully as "C:\Users\HD111\Desktop\New folder\Customer List.xlsx".` OK.
- After OK the saved excel file opens.
- unread: none

## D424 How to export data from HDPOS smart into a psv file and convert it into an excel
- pages looked: 8/8
- contacts: 2
- topics: EXPORT, PSV, EXCEL, ITEMS
- HDPOS can export xlsx, xls, and psv.
- Step 1: Manage Items, Export Item List to Excel.
- Save As type changed to `Pipe Separated Values(*.psv)`. File name Item List.psv.
- Success: `"Item List" was saved successfully as "E:\Item List.psv".` OK.
- File opens in Notepad. Data separated by pipe(|) symbol. Header CATEGORY|BARCODE|ITEMNAME|UFCLOTHING|UFCOLOR|UFBRAND|UFSIZE|...
- Step 2: Excel Data ribbon, From Text. Import Text File. Change file type so psv can be seen. File name Item List.psv. Import.
- Text Import Wizard Step 1 of 3: Delimited, Start Import at row 1, File origin `437 : OEM United States`. Next.
- Step 2 of 3: uncheck Tab, check Other, enter `|` (Pipe symbol). Next.
- Step 3 of 3: Column data format General. Finish.
- Data lands in Excel columns CATEGORY, BARCODE, ITEMNAME, UCLOTHING, UFCOLOR, UFBRAND, UFSIZE, SEARCHCO...
- Start, Save As. File name Item Data.xls. Save as type `Excel 97-2003 Workbook (*.xls)`. Save.
- unread: none

## D425 How to Export Event log records in HPDOS Smart
- pages looked: 2/2
- contacts: 1
- topics: EVENT_LOG, EXPORT, EXCEL
- Filename typo HPDOS. Title inside PDF: How to Export Event log records in HDPOS Smart?
- Set-Up 5th page Event Log.
- Event Log columns: Event Date, Event Code, Event Name, Narration, Login, Client IP, Computer.
- Sample rows: Receive Item Entry Edited 13 RIE is edited.; Sales Invoice Deleted 12 Invoice is deleted.; Sales Invoice Edited 11 Invoice is Edited.
- Apply Date Range From / To. Search.
- Export. Save As File name SysEventLog List. Save as type `Excel Workbook(*.xlsx)`.
- Steps 6-7 say a success screen appears, then OK. p02 screenshot does not show the success dialog.
- unread: none

## D426 How to export events
- pages looked: 4/4
- contacts: 1
- topics: EVENT_LOG, EVENT_SETTINGS, EXPORT
- Set-Up 5th page Event Logs. Event Log screen, Event Settings.
- Event Settings: Show All / Show Active / Show Inactive. Columns Event Code, Event Name, Is Event Enabled, Event Condition, Event Narration, Send SMS, Send Email, Phone Number.
- Sample: 11 Sales Invoice Edited / Yes / Invoice is Edited / No / Yes; 12 Sales Invoice Deleted / Yes / Invoice is deleted. / No / No; 13 Receive Item Entry Edited / Yes / RIE is edited. / No / No. Total Records 3.
- Two tool strip buttons: Export Selected Event, Export All Events.
- Step 5 text: Export Selected Event exports only the selected event to an excel file. Export All Events exports all events displayed in Event Settings. Save As type on the screenshots is `Event Log File(*.eventdef)`, not xlsx.
- Export Selected Event: select event, Save As File name MyEvent, type Event Log File(*.eventdef). Success: `"Event" is Exported successfully in "D:\HDPOS\MyEvent.eventdef".` OK. File contains the selected event only.
- Export All Events: Success: `"Events" is Exported successfully in "D:\HDPOS\MyEvent.eventdef".` OK. File has all defined events.
- Save As text still says `Give a location for the excel file`.
- unread: none

## D427 How to export item list to an excel file
- pages looked: 4/4
- contacts: 1
- topics: ITEMS, EXPORT, EXCEL
- Set-Up 1st page Items.
- Export all items: check Show All, then Export Item List to Excel.
- Particular category: uncheck Show All, select that category, then Export Item List to Excel.
- Items grid: Item Name, Barcode, Search Code, MRP, Sales Price, Sales Measuring Unit, Purchase Measuring Unit. Showing "16" Records. Total Records 5 categories.
- Save As File name Item List.xlsx. Save as type Excel Workbook(*.xlsx).
- Success: `'Item List' was saved successfully as "C:\Users\Mani\Documents\HDPOS\Export-items\Item List.xlsx".` OK.
- After OK the saved excel file opens.
- unread: none

## D428 How to export Item User Fields
- pages looked: 4/4
- contacts: 1
- topics: ITEM_FIELDS, USER_FIELDS, EXPORT
- Set-Up 4th page Settings. Item Fields.
- Manage Item User Field. Export Custom Field Definitions.
- Columns: Field Name, Field Type, Display Index, Is New Field, Rename Field Name, Current Version, Current Definition Date, Display On Web Page.
- Sample: Price Lookup Value 1 No 3 30/03/2016 04:32 PM 1; Color Lookup Value 2; Brand Lookup Value 3. Total Records 3. Close.
- Save As File name MyUserFields.UserFields. Save as type `User Field Files(*.UserFields)`.
- Success: `User field definitions are saved in "C:\Users\Mani\Documents\HDPOS\MyUserFields.UserFields" file.` OK.
- unread: none

## D429 How to extend AMC period of an item
- pages looked: 9/9
- contacts: 3
- topics: AMC, ITEMS, INVOICE, PAYMENT
- AMC is a warranty period during which the vendor fixes the purchased item at no additional cost.
- Linked tutorial `How to define items with AMC (Annual Maintenance Contract) in HDPOS smart?` was not downloaded.
- Two steps: create extension AMC item; extend AMC by creating an invoice for the AMC item.
- Set-Up 1st page Items. Add Item.
- Add New Item: tick Is AMC Item, enter AMC Period in months.
- Sample: Barcode T00043, Name Warranty Card, Category Cards, Sales Price 2,000.00, Is AMC Item checked, AMC Period 12. Create (F8).
- Also visible: Create & Clone (F6), Create & Continue (F7), Cancel.
- Invoice: from main screen select the extension AMC item. AMC Manager opens with previous AMC invoices.
- AMC Manager columns: Item Name, Item Code, Customer Code, Customer Name, Mobile Number, Billing Mobile Number, Item Purchase Date, Amc End Date.
- Filters: AMC due range From days To days, Show Only Expired AMC, Customer, Search. Showing "11" Records.
- Select the item, Select AMC Date (F2). Popup Select AMC Date: AMC Start Date sample 30/06/2019. OK / Cancel.
- Until a date is chosen: AMC Start Date : [ Please select AMC Start Date ].
- Sample row Table Fan T00041 C00006 Parul Singh purchase 20/05/2019 Amc End Date 30/06/2022.
- Pay Now. Billing Total 2,000.00, customer Parul Singh.
- Pay Now Invoice Number Hyp-I00013, Invoice Date 29/05/2019, Customer Parul Singh, Total Before roundoff 2,000.00, Total 2,000.00, Cash 2,000.00, Pending Amount 0.00, Total Received Amount 2,000.00. Save Invoice (F8).
- Pay Now tabs: Cash, Card, Cheque, Store Credit, Advance Amount, Approved Pending, Gift Card, Bank Transfer, Food Coupon.
- Pay Now buttons: Save & Print Estimate (F11), Save Estimate (F12), Save & Print Booking (F6), Save Booking (F7), Save & Print Invoice (F5), Save Invoice (F8), Cancel.
- Applied extension: AMC toolbar on main screen, or AMC from Set-Up. AMC Management window shows the item with extended AMC period. Showing "18" Records. Table Fan Amc End Date 30/06/2023.
- unread: none

## D430 How to find an item with Search Code while making an invoice
- pages looked: 8/8
- contacts: 2
- topics: BILLING, SEARCH_CODE, BARCODE, INVOICE_SETTINGS
- Set-Up 1st page Items. Add Item.
- Enter Barcode, Item Name, Search Code, Category, Sales Price. Create.
- Sample: Barcode T00086, Name Organic Multigrain Flakes, Search Code Gr002, Category Breakfast & Cereals, Sales Price 168.00, MRP 168.00, Last Purchase Unit Price 130.00, HSN/SAC 4592, Brand 24 Letter Mantra. Create (F8).
- 4th page Settings. Invoice Settings.
- Check `Accept Search Code in the Item Name` and `Accept Barcode in Item Name`. Apply.
- Invoice Settings tabs: Page1, Page2, Customer Display Settings.
- Page1 also shows Warnings, Operations, Invoice Screen Grid, Totals, Payment, Invoice Express Pay Settings, Customer, Bottom Panels.
- Back to main screen. Item Name field can find the item by name, barcode, or search code.
- By Name: typing in Item Name shows `24 Letter Mantra Organic Multi...` and `24 Letter Mantra Organic Multigrain Flakes`.
- By Barcode: typing T00011 in Barcode field shows T00011.
- By Search Code: typing G002 in Search Code shows G002T.
- Item image popup appears beside the suggestion list.
- unread: none
