# cbatch_13 visual findings

Investigation only. Contact sheets for D344 through D355 were opened. Blank last sheets D344 c04 remaining quadrants, D346 c04, D353 c02, D354 c02, and D355 c03 were opened. Full pages were reopened for exact dialog text: D348 p02, D349 p02/p03, D350 p03–p07, D351 p04/p05, D352 p05/p09/p10, D353 p03–p05, D344 p13, D347 p08. Live original and SmartPOS were not opened.

## D344 How to define tax structure on MRP
- pages looked: 13/13 plus blank c04 remainder
- topics: TAX, GST, SETTINGS, ITEM
- Step-1 Enable Tax Structure Setting. Main Set-Up. 4th page Settings. General. Advance Functionalities tab. Check Support Advance Tax Structure. Apply.
- Step-2 3rd page Tax Management. Add Tax. New Tax Definition. Name and value. Add. Repeat for all simple taxes.
- Step-3 4th page Tax Structure. Add Tax Structure tool strip. Add Tax Structure Detail: Tax Structure Name, Description. In State / Out State. Tax Type In State / Out State / Regular / Exempted. Show Advanced Options. Allow Price Range for Tax Definition. Allow Flat Tax Value.
- Index Char - Z which is the MRP of an item on which all taxes can be applied.
- Index Char- Y which is the Basic Price of an item before discount on which all taxes can be applied.
- Index Char - A which is the Basic Price of an item after discount on which all taxes can be applied.
- Add Tax Structure Element. Select Tax. Tax Value. Calculation Base. VAT 5.5% on Z: Z x VAT 5.5%/100.
- Second tax: Calculation Base Z or B or Z+B. If B, tax applies on B = MRP + VAT 5.5% amount on Z. If Z+B, tax applies on Z (MRP) + B.
- Save. 1st page Items. Add Item or Edit Item. Tax Details Section. Tax collected while selling set to the structure.
- Note: When you select this tax structure for sales tax, you can either enter MRP or sales price before tax.
- unread: none

## D345 How to define tax structure using Basic Price after discount
- pages looked: 15/15
- topics: TAX, SETTINGS, ITEM, MAIN_BILLING, PAY_NOW
- Same Step-1 to Step-3 path as D344. Support Advance Tax Structure on Advance Functionalities.
- Create Tax Structure using Basic Price after Discount. Calculation Base A. VAT 5.5% on A: A x VAT 5.5%/100.
- Second tax Calculation Base A or B or A+B. If B, tax on B = Basic Price after Discount + VAT 5.5% amount on A.
- Apply structure on Edit Item sales tax. Then main invoice. Show Tax Details. Express Pay or Pay Now. Save Invoice.
- Pay Now shows Tax Details CGST / SGST rows and Tax Included.
- unread: none

## D346 How to define tax structure using Basic Price before discount
- pages looked: 13/13 plus blank c04 remainder
- topics: TAX, SETTINGS, ITEM
- Same Step-1 to Step-3 path as D344.
- Create Tax Structure using Basic Price before Discount. Calculation Base Y. VAT 5.5% on Y.
- Second tax Calculation Base Y or B or Y+B. If B, tax on Basic Price before Discount + VAT 5.5% amount on Y.
- Note: When you select this tax structure for sales tax, you will only be able to enter sales price before tax.
- unread: none

## D347 How to define the offer - Discount on Item
- pages looked: 8/8
- topics: OFFER, MAIN_BILLING, PAY_NOW, CUSTOMER
- 3rd page Offer. Offer Manager. Add New Offer.
- Offer type Discount on Item. Start Date End Date. Is Repeated / Repeated Days and time. Offer Name.
- Business Location: Applicable to all Business Locations or Applicable Only for Selected Business Locations.
- Customer Groups: Applicable to all Customer Groups or Applicable Only for Selected Customer Group. If Customer collections are defined, Applicable Only for Selected Customer Collections.
- Add item by Barcode / Item Name / Search Code, or create excel template columns BARCODE ITEMNAME, Import Items.
- Set Discount Level: quantity and discount amount or percentage. Repeat Discount on Quantity. Apply Discount on Basic Price or Apply Discount After Tax. Save.
- Main screen: offer amount shown as discount. Pay Now. Discount Included 94.75. Save Invoice (F8).
- unread: none

## D348 How to delete a held GRN in HDPOS smart
- pages looked: 2/2
- topics: GRN_PURCHASE
- Set-Up 1st page GRN. Select Held status GRN. Delete GRN toolbar.
- Information: `Are you sure to delete selected GRN?` Yes / No.
- Information: `Do you want to delete purchase return associated supplier credit Note?` Yes / No.
- Information: `Selected GRN Number deleted Successfully.` OK.
- unread: none

## D349 How to delete a package
- pages looked: 3/3
- topics: PACKAGE, SETUP_HUB
- Set-Up 5th page Packages. Manage Package Definition. Manage Sold Packages.
- Sold Package Manager. Cancel. Show All / Show Also Expired / Show Only Expired.
- If Status is not Issued: Information `Selected "Sold Package" has not valid status. Currently we only support deletion of sold package that have status "Issued" and "Canceled".` OK.
- Select Issued or Cancelled. Information `Are you sure to delete selected sold package?` Yes / No. Record then leaves the grid.
- unread: none

## D350 How to delete multiple sales invoices
- pages looked: 7/7
- topics: SALES_INVOICE, SETTINGS
- Set-Up Sales Invoice. Delete Sales Invoice with Matching Condition.
- Warning: `This functionality makes bulk changes to your data.` / `We suggest that you backup your database before making bulk changes to your data. Do you want to backup your database now?` Yes / No / Cancel.
- Save Database backup file as. Success: `Database is backed up successfully.` OK.
- Delete Sales Invoices Warning Message: `There are "54" sales invoices to be deleted with the current search criteria. This operation cannot be undone. Are you sure, you want to delete all the sales invoices matching current criteria?` Yes / No.
- Confirm: `Deleting "Sale Invoices" brought forward from last closed database action will not make any changes in your financial account and stock. Do you want to continue?` Yes / No.
- After delete, grid empty Total Records 0. Search box can filter Customer Name; delete then applies to matching invoices only.
- unread: none

## D351 How to delete Sales Invoice
- pages looked: 5/5
- topics: SALES_INVOICE
- Main Setup. Set-Up 1st page Sales Invoice. Manage Sales Invoice. Select invoice. Delete Invoice.
- Information: `Are you sure, you want to delete selected sales invoice?` Yes / No.
- Information: `Invoice Number "Hyp-I00045 "deleted Successfully.` OK.
- Note: Deleting a Sales Invoice would also delete records of all financial transactions related to the Sales invoice. If any sales return was made against the invoice, record of the same will also get deleted.
- unread: none

## D352 How to Determine the Label Number of Missing Item
- pages looked: 10/10
- topics: LABEL, STOCK, SETUP_HUB
- 3rd page Labels. Missing Label Numbers. Window Find Missing Label Numbers.
- Company and Item Name lookups. Note: This window will help you detect labels that is missing your physical stock. Scan your all the labels in your physical stock and click Show Missing Labels. You can also upload your existing label in physical stock using excel upload.
- Scan into Labels. Add. Labels In Hand columns Label Number, CompanyName, Warehouse, Status, Creation Date. Remove All Labels / Remove Selected Label.
- Show Missing Labels. Missing Labels window. Mark Selected Label as Missing or Mark All Label As Missing.
- Confirm: `Are you sure, you want to mark selected label as 'Missing' ?` Yes / No. Status becomes Missing.
- unread: none

## D353 How to do a Partial Sales Return
- pages looked: 4/4 plus blank page 5 opened
- topics: SALES_RETURN, CASH_REGISTER
- 1st page Sales Return. Sales Return Manager. Add New Sales Return. New Sales Return.
- Warehouse. Invoice number. Select few items from Item Name. Radios Issue StoreCredit / Return Cash / Issue GiftCard / Issue Cheque / Bank Transfer / Save Advance Amount. Accept (F8). Accept & Print (F5).
- Confirm: `Are you sure,you want to return invoice amount by cash?` Yes / No.
- Information: `Customer Refundable Amount is "120".` OK.
- Sales Return Manager shows the return row.
- unread: none

## D354 How to do bulk edit of customers details
- pages looked: 7/7 plus blank c02 remainder
- topics: CUSTOMER, PRICE_LIST, LOYALTY
- 1st page Customer. View Customer. Customer Manager. Credit Limit, Customer Group, and User Field columns.
- Search Customer Group Regular or Ctrl+Mouse multiple select. Bulk Edit. Customer Bulk Edit.
- Apply Customer Group. Apply Credit Limit: Use system default credit limit or Credit Limit. Apply User Fields User Fields section. Apply To Selected or Apply to All Matching Condition.
- View mode shows credit limit applied to matching customers.
- unread: none

## D355 How to do bulk upload of employees in HDPOS smart
- pages looked: 9/9
- topics: EMPLOYEE, SETTINGS
- 1st page Employee. Manage Employee. Upload Employee.
- Warning: `This functionality makes bulk changes to your data. We suggest that you backup your database before making bulk changes to your data. Do you want to backup your database now?` Yes / No / Cancel.
- Success: `Database is backed up successfully.` OK.
- Import Data for Employees. Start Import. Information path of generated excel. Mandatory First Name and Last Name. Employee Code auto-generated if blank.
- Import: `Import of "..." is completed successfully.` OK. Uploaded employees appear in Manage Employee.
- unread: none
