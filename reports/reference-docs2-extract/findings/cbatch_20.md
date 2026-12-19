# cbatch_20 visual findings

Investigation only. Every page image for D441 through D450 was opened (full page JPG). Live original and SmartPOS were not opened.

## D441 How to give discount while creating sales invoice
- pages looked: 2/2
- contacts: 1
- topics: DISCOUNT, SPOT_DISCOUNT, MANUAL_DISCOUNT, INVOICE_SETTINGS
- Text-only. Two ways to give instant discount while creating an invoice.
- Spot Discount: add items, click `Add Spot Discount`. Two radios: `Add Spot Discount for Total Invoice Bill Amount` and `Add Spot Discount for Selected Item`.
- Use `Discount Amount` or `Discount Percentage (%)`. Check `Apply Discount After Tax` or `Apply Discount Before Tax`. OK (F8).
- Manual Discount note: `if you use 'Manual Discount' you cannot use 'Spot Discount' and 'Offers'`.
- Set-Up → Settings → Invoice → Page2. Check `Use Only Manual Discount`. Apply. Restart message: click `Yes`.
- After restart, select single or multiple items, click `Add Manual Discount`. If the button is missing, open `Manage tool strip button` (last button on the billing tool strip) and move `Add Manual Discount` onto the tool strip.
- Manual discount also uses Discount Amount or Discount Percentage (%), Apply Discount After Tax or Before Tax, OK (F8).
- unread: none

## D442 How to give sales commission to employee on total sales invoice amount that includes additional charges
- pages looked: 11/11
- contacts: 3
- topics: COMMISSION, SALES_EXECUTIVE, ADDITIONAL_CHARGES, INVOICE_SETTINGS, PAYMENT
- When additional charges are included, commission can be calculated on the total invoice amount or not.
- Set-Up 4th page Settings. Invoice Settings.
- Page 1, Payment Settings: check `Apply Additional Charges`. Apply.
- Page 2, Sales Executive: check `Calculate Sales Executive Commission on Grand Total with Additional Charges`. Apply.
- Page 2 also shows Show Invoice-Item Level Sales Executive Panel, Show Invoice Level Sales Executive Also, Apply Commission to Sales Invoice, Apply Commission only for items without Item Level Executive. Manual Discount `Use Only Manual Discount`.
- Invoice: select Sales Executive. Edit Employee, commission percentage defined, Update.
- Sample Edit Employee E00001 Srihari Vemula, Department Billing, Designation Manager, Sales Commission Percent 2, Commission Quick Position 1. Update & Next (F7) / Update (F8) / Cancel.
- Billing sample: Fortune Besan 1 Kg T00049 qty 1, Unit Price with Tax 99.74, Tax 9; Fortune Sunlite Refined Sunflower Oil 5L T00028 qty 1, Unit Price with Tax 452.01, Tax 4. Total 551.75. Customer Lakshman Rao. Sales Executive Srihari Vemula. Pay Now.
- Pay Now Invoice Number Hyp-INV00017, Invoice Date 22/05/2019. Additional Charges Freight 20.00, Packing 5.00. Total before roundoff 576.75, Round Off 0.25, Total 577.00. Discount Included 0.00, Tax Included 32.21. Tax CGST@6 5.34, IGST@5 21.52, SGST@6 5.34. Cash 577.00. Save Invoice (F8).
- Pay Now tabs: Cash, Card, Cheque, Store Credit, Advance Amount, Approved Pending, Gift Card, Bank Transfer, Food Coupon. Goods Delivered checked. Total Commission Expense 0.00.
- Sales Invoices, select Hyp-INV00017 22/05/2019 11:34 AM Grand Total 577.00 Tax Grand Total 32.21 Total Item Qty 2.00 Cleared. Total Records 15. View Invoice.
- p10 text: commission percentage 2%. Text says `The total invoice amount is 3975(inclusive of additional charges).` and `Commission amount is 577*2% =11.54.` Screenshot total is 577.00, not 3975.
- Sales Invoice Details: Payment Status Cleared, Goods Delivered, Customer Lakshman Rao. Item Sales Commission Amount 0.00. Invoice Sales Commission Amount 11.54. Spot Discount Percent 0.00. Additional Tax Amount 0.00, Freight Charge Amount 20.00, Packing Charge Amount 5.00. Tax Included 32.21, RoundOff Amount 0.25, Total 577.00. Print Delivery Challan (F7) / Print as Original Invoice (F8) / Cancel.
- unread: none

## D443 How to go to help in HDPOS smart
- pages looked: 2/2
- contacts: 1
- topics: HELP, TUTORIALS
- Click the Help `?` button at the top right of the window, or press F1.
- Tutorials section of the website opens in the default browser. Product HDPOS smart, language All / English / हिन्दी / தமிழ்.
- Note: `You can visit our tutorials section by navigating to http://www.hdpos.in/Tutorial from your browser`
- Search for the tutorial and click it. Selected tutorial opens as a PDF.
- Sample tutorials: How to Install HDPOS smart SA(Stand Alone)? English - HDPOS smart; How to get started with HDPOS smart? English - HDPOS smart; How do I Print My First Bill in HDPOS smart? English - HDPOS smart. Download Document.
- unread: none

## D444 How to go to online mode while working in disconnected mode
- pages looked: 1/1
- contacts: 1
- topics: CS, ONLINE, BILLING
- Text-only page. No screenshot.
- Click `Work As Online Client` on the billing screen tool strip.
- unread: none

## D445 How to group icons in Set-Up window of HDPOS smart
- pages looked: 4/4
- contacts: 1
- topics: SETUP_HUB, REORDER
- Group icons by functionality, example Accounting, FA Transactions, Balance Sheet and Send FA Data.
- Set-Up, Setup Button Reorder Manager.
- Move Action: Interchange (Alt), Insert (Shift), Grouping (Ctrl). Copy setup layout from login. Reset to Factory Defaults. Show Hidden Buttons. Save / Cancel.
- Drag an icon onto another icon to create a group. Example: drag FA Transaction onto Accounting.
- New group is named Group Name. Drag other icons into the group.
- Click Group Name to rename. Rename Group dialog, Group Name Accounting, OK.
- Repeat to create more groups. Save. Set-Up then shows the Accounting group tile.
- unread: none

## D446 How to handle multiple pricelists for a manual batch item
- pages looked: 6/6
- contacts: 2
- topics: PRICE_LIST, BATCH, ITEM, BILLING
- Items module. Add Item. Mark `Has Manual Batch`. Create.
- Sample: Barcode T00093, Name Nandni Pure Ghee 500ML, Category Milk Products, Has Manual Batch checked, GST Tax My Sales Price Includes Tax, Purchase Measuring Unit Qty, Sales Measuring Unit Qty, Sales Price (My MRP) 650.00, MRP (Printed MRP) 650.00. Create & Clone (F6) / Create & Continue (F7) / Create (F8) / Cancel.
- Note: existing batch details can be added with Add Opening Stock. Add, then Add Opening Stock window.
- Add Opening Stock With Batch: Company Hyper Drive Grocery Store, Business Location Gobal Retails, Warehouse Gobal Retails, Batch Number D0021, Manufacture Date 06/03/2020, Expiry Date 0 Months after Manufacture Date, 60 Days after Manufacture Date, 05/05/2020, Quantity 10. Add And Continue (F7) / Add (F8) / Cancel.
- Price List module. Add Price List.
- Add Item Price List: Price List Name Retail Price. Options Calculate Sales Price From Default Sales Price, Use Default Discount, Use Default Increase, Calculate Sales Price From latest Basic Purchase Price, Manually Specify Prices For Each Item. Sample uses Manually Specify Prices For Each Item.
- Select Business Location: Applicable To All Business Locations / Applicable Only For Selected Business Locations. Select Customer Group: Applicable To All Customer Groups / Applicable Only For Selected Customer Groups.
- Items listed with default sales price and MRP. Select the manual batch item, Add New Price.
- Add New Price: New Base Price / Basic Price 575.89, Sales Price (My MRP) 645.00, MRP (Printed MRP) 645. OK (F8) / Cancel.
- Repeat for another price list.
- Invoice: select the manual batch item. `Select Item With Batch`. Checks: Show Batches With Zero Stock, Do Not Show Expired Batches, Show Purchase Price. Sample batch D0021, Expiry Date 05/05/2020, Sales Price 650.00, MRP 650.00, Stock 10, Purchase Price 0.00. OK (F8) / Cancel. Note: all batches of the item are displayed.
- After batch OK, `Item Additional Price Manager` lists pricelist rows. Sample Retail Price Basic Price 575.89, Sales Price 645.00, MRP 645.00; Default Price Basic Price 580.36, Sales Price 650.00, MRP 650.00. OK (F8) / Cancel.
- Select a price list, OK. Item is added with that list's Sales Price and MRP. Pay Now. Save or Save& Print.
- unread: none

## D447 How to hide the buttons in Set-Up screen in HDPOS smart
- pages looked: 4/4
- contacts: 1
- topics: SETUP_HUB, REORDER
- Set-Up, Setup Button Reorder Manager. All Set-Up buttons are listed.
- Right side Move Action: Interchange (Alt), Insert (Shift), Grouping (Ctrl). Show Hidden Buttons. Copy. Reset to Factory Defaults. Save / Cancel.
- To hide a button, click the X mark beside it. The mark becomes a check mark. The button is hidden from Set-Up. Its background becomes grey and it shifts to the bottom of the last page.
- Example: hide Wish List and Table Manager on the 5th page.
- Show Hidden Buttons: check to see hidden buttons. Uncheck to hide them in the reorder manager. Caption on screenshot: `You can see the Table Manager and Wish List buttons are not visible`.
- Save. 5th page then shows Advance Booking, Appointment, Coupon, Penalty, Event Log, Finance Agency, Exchange. Table Manager and Wish List are gone.
- unread: none

## D448 How to hide time stamp from all documents in HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: SETTINGS, DATE_FORMAT, SALES_INVOICE
- Date fields also show time on sales invoice, receive item entry, purchase return, sales return, FA transactions.
- Sales Invoice on 1st page shows date and time. Sample Invoice Date 15/12/2015 02:39 PM.
- Set-Up 4th page Settings. Date Format.
- Date Format Setting: Date Format dd/MM/yyyy, Sample 16/12/2015. Time Format dropdown. Sample before change 10:01 PM. Apply / Cancel.
- Time Format list: No Time, hh:mm tt, HH:mm, hh:mm:ss tt, HH:mm:ss.
- Select `No Time`. Apply.
- Manage Sales Invoice then shows Invoice Date without time, sample 15/12/2015.
- This No time setting applies to documents created in HDPOS smart.
- unread: none

## D449 How to import a report to HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: REPORTS, IMPORT
- Customized or updated report mailed by the vendor must be imported before it can be viewed.
- Download the attached report files to a separate folder.
- Set-Up 1st page Reports. Manage Reports. Import.
- Report Def Groups: Appointment, Coupon, FinancialTransaction, Laser, Purchase, Sales, SalesInvoice, SMS, Stickers, Stock, Text. Checks: Show Inactive Reports Also, Show All Reports Under report group, Show Only Dot Matrix Printer Reports, Show Only Laser Printer Reports. Showing 22 Records.
- Select Report file to Import. File type `Report Files`. Sample Balance Sheet Account Wise.Report. Open.
- Report Import Result: `Report Definition "Balance Sheet Account Wise" imported successfully`. OK.
- After import, Balance Sheet group Total Records 2: Balance Sheet, Trial Balance Sheet.
- unread: none

## D450 How to import events
- pages looked: 3/3
- contacts: 1
- topics: EVENT_LOG, EVENT_SETTINGS, IMPORT
- Set-Up 5th page Event Logs. Event Log screen, Event Settings.
- Event Settings lists default events and events created by the user. Import Event.
- Select Event file to Import. File type `Event Log Files(*.eventdef)`. Sample MyEvent. Open.
- Information: `"Sales Invoice Deleted" : Event is import successfully.` and `"Receive Item Entry Edited" : Event is import successfully.` OK.
- Event Settings after import Total Records 2: 12 Sales Invoice Deleted, Yes, Invoice is deleted., No, No; 13 Receive Item Entry Edited, Yes, RIE is edited., No, No.
- unread: none
