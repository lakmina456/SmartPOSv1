# cbatch_32 visual findings

Investigation only. Every page image for D498 through D505 was opened (full page JPG). D501 has no screenshots; both text pages were opened. D502 page 5 and D503 page 5 show only step 7. Live original and SmartPOS were not opened.

## D498 How to make Dine-In invoice for a customer
- pages looked: 4/4
- contacts: 1
- topics: DINING, INVOICE_SETTINGS, SALES_INVOICE
- Title: How to make Dine-In invoice for a customer?
- To make Dine-In invoice for a customer, follow the steps below.
- 1. Run HDPOS smart. Click on the Set-Up button in the main screen. Sample HD Restaurant, Invoice # HDR-I00001, Date 19/10/2015, Login HDAdmin, Cash Register 2 - Demo. Total 0.00.
- 2. From Set-Up screen, go to 4th page and click on Settings. Visible tiles: Settings, Estimate Invoices, Delivery Details, Data Movement, Make Plan, Customer Item.
- 3. From System Settings screen, click on Invoice button. System Setting tiles include INVOICE, PRINTER, CURRENCY, TECHNICAL SETTINGS, GENERAL, DATE FORMAT, BACKUP, EMAIL SETTINGS, WEIGHING SCALE, CODE FORMAT, FA FIELDS, ITEM FIELDS, CUSTOMER FIELDS, SUPPLIER FIELDS, C.I. FIELDS. Arrow points at INVOICE.
- 4. From Invoice Screen Settings section, check the checkbox "Show Dining Table Panel" and "Mark Table as Available on Invoice Complete" as shown below. Click on Apply. Invoice Settings screenshot: Show Dining Table Panel checked, Mark Table as Available On Invoice Complete checked. Other visible settings include Is Sales Executive Mandatory, Show Warning for Negative Stock checked, Show Offer Details checked, Email Invoice to Customer, SMS Invoice To Customer, Is Customer Mandatory, Use Customer Group Price, Default Credit Limit for Customers 0, Number of days to hold invoice 1 days, Number of invoices to print 1, Always ask for quantity once item is added to the invoice, Always ask for price change once item is added to the invoice, While Showing purchase price from Invoice screen add 5 Amount, Max Items can be removed from Sales Invoice 0, Ask For Print Format And Printer On Every Print, Ask For Email Template On Every Send Email to Customer, Reload Invoice After Picking Held Invoice checked, Number of Customer Receipts to Print 1, Add all quantity in invoice for total quantity, Allow Invoice OR Advance Booking with Zero Grand Total, Allow Advance Booking Document With Zero Booking Amount, Show warning when sales price is less than purchase price checked, Find Item with Search Code for Sales Invoice from Item Name Box. Sales Return Settings: Allow Sales Return from Invoices of last 365 days. Penalty: Consider Penalty in Credit Limit, Consider Fractional Days In Penalty Calculation. Payment Settings: Default payment mode of invoice Cash, Round off Invoice amount and Received item Entry amount to nearest 0.01, Use Additional Tax, Default Additional Tax. Invoice Express Pay Settings: Show Express Pay Button checked, Show Invoice Express Pay Warning, Print Invoice In Express Pay, Default payment mode of Express Pay Cash, Ask for payment mode in Express Pay checked, Show Express Pay Returnable Amount PopUp checked. Invoice Screen Setting: Show Hold Note Panel, Show Invoice Item Level Sales Executive Panel, Show Invoice Level Sales Executive Also, Apply Commission to Sales Invoice, Apply Commission only for Items without Item Level Executive, Show Item Images in Main Invoice Screen. Label Setting: Is item label Compulsory at the time of Sales Invoice and Sales Return. Invoice Delivery: Ask For Invoice Delivery Information. Subsidy Setting: Offer Subsidy. Search with Stock Settings. Apply, Cancel.
- 5. Go back to the main screen and items to the invoice.
- 6. You will see the Ding Table Panel at the bottom of main screen as shown below. Step text spells Ding Table Panel. Screenshot shows Dine-In.
- In the panel, you will see a button named as Dine-In. Click on Choose button to select the Table. Note: If you don't see the Dine-In button, you will see a button Take Away. Click on that button and it will be changed to Dine-In.
- 7. Enter the Customer name.
- 8. Enter the Sales Executive name.
- 9. Click on Pay Now button. Invoice # HDR-I00002, Date 19/10/2015. Rows T00014 Popcorn - Butter - Large 1 Qty 180.00 / 180.00; T00014 Sundae - Chocolate Delight - Large - Hag... 1 Qty 500.00 / 500.00. Total 780.00, Discount Included 0.00, Quantity Total 2, Customer Nitin R, Sales Executive Nikhil Jain. Bottom panel: Dine-In, Choose, Dining Table : T2, All+D, Hold. Arrow points at Dine-In.
- 10. Enter the amount to be paid and click on Save to save the invoice details. Pay Now Invoice Number HDR-I00002, Customer Nitin R, Sales Executive Nikhil Jain, Customer Email kamali.sujana@gmail.co..., Customer Mobile Number 9797979797. Total Before roundoff 780.00, Roundoff Amount 0.00, Total 780.00, Quantity Total 2, Number of Items 3, Discount Included 0.00, Tax Included 0.00. Amount Received 780.00, Pending Amount 0.00, Cash 780.00, Total Received Amount 780.00, Returnable Balance 0.00, Total Commission Expense 0.00. Arrow points at Save Invoice (F8). Number of Items 3 does not match the two invoice rows and Quantity Total 2.
- unread: none

## D499 How to make HDPOS smart GST compliant
- pages looked: 4/4
- contacts: 1
- topics: GST, GENERAL_SETTINGS, CUSTOMER, SUPPLIER, ITEM
- Title: How to make HDPOS smart GST compliant?
- In order to make HDPOS smart GST compliant, you need to turn on certain settings. This tutorial, will explain how to activate the settings to make HDPOS smart GST compliant.
- With Use India GST settings ON:
- HDPOS smart will enable you Add/Update all your customers with the following details: Customer GSTIN; Billing and shipping address GSTIN; Place of Supply; Composition Taxable Customer; UIN holder Customer.
- You can Add/Update master data of all items/services in which you deal with the following details: Not Applicable for Input Tax Credit (No ITC); Always requires Reverse Charge; Non GST.
- You can Add/Update master data of all your suppliers with following details: Under Composition Scheme; Place Of Supply.
- Note: All of these details can be uploaded via an excel file.
- Once the master is created, you can easily select the name of the customer/supplier for which you need to create an invoice/purchase entry (RIE) and all the details of that particular Customer/Supplier will be auto-filled.
- And while creating an invoice/purchase entry HDPOS smart makes sure that all mandatory fields are accurately filled. In case of any mistake, an alert or notification will be given for any error made in the invoice/Purchase entry (RIE).
- To activate the GST settings in HDPOS smart, follow the steps below:
- 1. Run HDPOS smart.
- 2. Click on Set-Up button from the main screen. Sample Hyper Drive Mobile Store, Invoice # Hyp-I00013, Date 11/08/2017, Login HDAdmin, Cash Register 01 - Manager's Drawer. Total 0.00.
- 3. From the 4th page of Set-Up, click on Settings. Page 4 tiles include Settings, Estimates, Deliveries, Data Movement, Make Plans, Customer Items, Customer Ma..., SMS, Databases, Access Requests. Welcome text: Please make your selection from the left side
- 4. From System Setting window. Click on General. Settings tiles include INVOICE, PRINTER, CURRENCY, TECHNICAL SETTINGS, GENERAL, DATE FORMAT, BACKUP, EMAIL SETTINGS, WEIGHING SCALE, CODE FORMAT, FA FIELDS, ITEM FIELDS.
- 5. From General Setting screen, click on Use India GST. Note: If Use India GST is already activated then skip step 5, 6 & 7.
- 6. You will be asked to restart the application, click on Yes to restart the application.
- 7. Again go to General settings.
- 8. Click on GST tab in general settings.
- 9. In Invoice Tax section of general setting check following checkboxes.
- Use Invoice Level Tax: Check this check box if you want change sales tax on invoice level as per your place of supply.
- Maintain separate Tax for Out of State for each Item: Check this check box if you want to maintain separate tax for out of state sales.
- General Setting tabs: Application, Item Definition, All Documents, Label, Stock Transfer, Customer Item, GST. Application tab shows Use India GST. GST tab: Validate India GST Compliance checked, Enforce India GST Compliance unchecked. Invoice Tax: Use Invoice Level Tax checked, Maintain separate Tax for Out of State for each Item checked. Apply, Cancel.
- Note1: You can turn ON these fields, if you are dealing with Inter State business and want to Maintain separate tax for In-State and Out - State.
- Note2: You will see additional fields in your POS Main and Receive Item Entry as shown below. Page 4 shows two small screenshots titled Sales Invoice and Receive Item Entry. Field labels inside those screenshots are too small to quote.
- 10. Restart? dialog box will appear asking to restart the software to apply the changes done. Restart?: Maintain Separate Tax for Out Of State for Each Item setting will not take effect till you restart the application. Do you want to restart the application now? Yes, No.
- 11. Click on Yes.
- 12. After restarting the software, HDPOS smart will enable you to Add/Update your Customers, Suppliers and Items/Service with above mentioned details.
- Step 9 uses the checkboxes to turn the tax options on. Step 10 restart text names only Maintain Separate Tax for Out Of State for Each Item.
- unread: none

## D500 How to make invoice of customer items
- pages looked: 6/6
- contacts: 2
- topics: CUSTOMER_ITEM, TAILORING, SALES_INVOICE
- Title: How to make invoice of customer items?
- To make invoice of customer item, you need to follow below steps.
- One way to create invoice:
- 1. Run HDPOS smart. Click on Customer Item from main screen tool strip. Sample HD Tailoring & Alteration Shop, Invoice # HDT-I00012, Date 31/05/2019, Login HDAdmin, Cash Register CRT001 - CRTailoring. Total 0.00. Arrow points at a customer-item toolbar tile.
- 2. Add Customer Items in Invoice for Delivery window will open. Select the Customer Item for which you want to make a new sales invoice. Click on OK. Dialog: Customer Itemcode blank, Customer Item Name blank. Columns Customer Item Code, Item Name, Status, Quantity, Customer Name. Row CI00014 Dress Material Received 1.00 Shalini Mohan. Change Quantity F2, OK (F8), Cancel.
- 3. All the attached item's details will get added to main screen invoice. Click on Express Pay/Pay Now to complete the invoice. Invoice # HDTA-I00012, Date 31/05/2019. Rows T00007 Cotton Thread Multi Color 1 Qty 55.00 / 55.00; T00029 Metal Button Golden 2 Qty 36.00 / 72.00; T00014 Stitching charge of Salwar Suit 1 Qty 450.00 / 450.00. Total 577.00, Discount Amount 0.00, Quantity Total 4, Customer Shalini Mohan, Sales Executive blank. Arrow points at Pay Now (F8).
- Another way to create invoice:
- 1. You can also make invoice by clicking on Set-up button from Main Screen. Page 4 main screen is empty, Invoice # HDTA-I00012, Date 31/05/2019, Total 0.00.
- 2. Go to 4th Page, click on Customer Items icon. From Manage Customer Item window, select Customer receipt item of which you have to make invoice and then click on Create Sales Invoice button. Page 5 window title is Customer Items. Tiles include Settings, Estimates, Deliveries, Data Move..., Make Plans, Customer It..., Customer R..., SMS, Databases, Access Req..., Schedules, AMC Manag..., Tax Structu..., Companies, CR Sessions, Balance Sh... Filters: Hide Delivered unchecked, Show Images unchecked, Show Receipt No unchecked, Search in Notes. Columns Business Location, Status, Name, Item Code, Customer Name, Customer Code, Mobile Number. Selected row HD Tailoring & Alteration Shop, Delivered, Dress Material, CI00014, Shalini Mohan, C00006, 9100000014. Other rows include Curtain stitching CI00013 Anamika Roy 9100000019; Blouse Stitching with work CI00012 Shalini Mohan 9100000016; Sharwani Stitching CI00011 Keshav Kumar 9100000013; Shirt Stitching CI00010 Kashish Gupta 9100000012; Curtain stitching CI00009 Shalini Mohan 9100000016; Hand Embroidery work on table cloth CI00008 Shilpa Rao 9100000020; Cushion Stitching with Cloth stitched work CI00007 Reshma Sultan 9100000015; Shirt Stitching CI00006 Johny S 9100000011; Semi Stitched Salwar Suit CI00005 Natasha Shankar 9100000017; Thread Work on Saree CI00004 Shilpa Rao 9100000020; Sharwani Stitching CI00003 Rahul Jain 9100000018; Blouse Stone work CI00002 Shalini Mohan 9100000016; Thread Work on Kurta CI00001 Anamika Roy 9100000019. Total Records : 14. Arrow points at a tool-strip icon.
- 3. All the attached item's details will get added to main screen invoice. Click on Express Pay/Pay Now to complete the invoice. Page 6 repeats the same invoice HDTA-I00012 total 577.00 with the same three rows and Customer Shalini Mohan.
- The start invoice number on page 1 is HDT-I00012. Pages 3, 4 and 6 show HDTA-I00012. The first dialog row status is Received. The manager selected row status is Delivered, while Hide Delivered is unchecked. Step 2 of the second way says select Customer receipt item.
- unread: none

## D501 How to make items as inactive in bulk
- pages looked: 2/2
- contacts: 1
- topics: ITEM_MANAGER, EXCEL_IMPORT, INACTIVE
- Title: How to make items as inactive in bulk ?
- No screenshots on either page.
- 1. Go to Set-Up → Items
- 2. Click on 'Export Item List to Excel' button from tool strip (This will export all the items. If you want to export items of any particular category or user field, select it and export)
- 3. Select the path where you want to save the excel file and click on 'Save'
- 4. You will get a success message, click on 'OK'
- 5. The excel will be open. There will be a column 'ISACTIVE'. By default this column value will be 1, make it 0 (zero).
- 6. Save the excel file and close it.
- 7. Click on 'Upload Items' button from tool strip
- 8. You will get a warning message to take database backup, click 'Yes' to take backup. If you have already saved the backup you can click on 'No'. (It is recommended to take backup here as there will be bulk changes done to your database).
- 9. A dialog box 'Select Business Location' will be open, click on 'OK'
- 10. Select the excel file and click on 'Start Import'. Click 'OK' when you get a successful upload message.
- 11. Close the 'Import Data For Items' window.
- The PDF does not show the warning text, the success message, or the Select Business Location dialog. D495 shows the bulk-change Warning and the Import Data for Items window, but D495 does not mention Select Business Location before import.
- unread: none

## D502 How to make label number compulsory for sales invoice
- pages looked: 5/5
- contacts: 2
- topics: LABEL, GENERAL_SETTINGS, SALES_INVOICE
- Title: How to make label number compulsory for sales invoice?
- To make label number compulsory for sales invoice, follow the steps below:
- 1. Run HDPOS smart.
- 2. Click on Set-Up. Sample Hyper Drive Grocery Store, Invoice # Hyp-INV00024, Date 23/05/2019, Login HDAdmin, Cash Register CR-00001 - CR1. Grid column Item Level Disc... Amt. Total Before Discount 0.00, Discount Amount 0.00, Total 0.00, Quantity Total 0.
- 3. From the 4th page of setup, click on Settings. Page 2 tiles: Settings, Estimates, Deliveries, Data Move..., Make Plans, Customer It..., Customer R..., SMS, Databases, Access Req..., Schedules, Tax Structu..., Companies, CR Sessions, Balance Sh..., Wish Lists. Welcome to Set-Up. Please select function from the side functions to
- 4. In Settings window, click on General. Arrow points at General.
- 5. Click on Label tab. Page 4 first screenshot opens General Settings on Application tab, not Label. Tabs: Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer, Customer Item, GST, Employee. Application shows Logo Setting HDPOS smart V2, Change Logo, Remove Logo, Back Date Use Max Back Date Period, Application Idle Time For Logout 300 Minutes, Startup Windows Billing Window, Warn To Change HDAdmin Password, Warn to change SQLite Database to SQL Server, Remind Database Backup checked, Login Only With Password, On Screen Numpad Keyboard, Show When Keyboard is Not Connected selected, Always Show, Never Show, Scheduler Do Not Run Scheduler on This Device, Financial Year Day 01 Month 04, Apply date to existing records, Weighing Scale Barcode Sticker Settings Prefix Length 0, Barcode Prefix W, Barcode Includes Prefix, Item Barcode Length 6, Qty Length in Barcode 6, CheckSum Length 0, Decimal Points in Qty 3, Total Barcode Length 12, Presets For Phoenix Scales, Apply, Cancel.
- 6. Check the Item Label is compulsory at the time of Sales Invoice and Sales Return checkbox. Second screenshot is on Label tab. Label: Allow Label To Scan From Barcode; Ask for Labels in Stock Transfer unchecked; Item label is compulsory at the time of Stock Transfer unchecked; Scanning with Label Allow only from Current Warehouse unchecked; Item label is compulsory at the time of Sales Invoice and Sales Return checked; Allow to search label using partial match unchecked.
- 7. Click on Apply. Page 5 shows only that line. The Label screenshot on page 4 already shows Apply and Cancel, but the arrow for Apply is not on page 4.
- unread: none

## D503 How to make label number compulsory for sales return
- pages looked: 5/5
- contacts: 2
- topics: LABEL, GENERAL_SETTINGS, SALES_RETURN
- Title: How to make label number compulsory for sales return?
- To make label number compulsory for sales invoice, follow the steps below: The title says sales return. The body says sales invoice.
- 1. Run HDPOS smart
- 2. Click on Set-Up. Sample Hyper Drive Mobile Store, Invoice # Hyp-I00012, Date 14/06/2019, Login HDAdmin, Cash Register HDMCR-01 - HDMobile. Total 0.00.
- 3. From the 4th page of setup, click on Settings.
- 4. In Settings window, click on General.
- 5. Click on Label tab. Page 4 first screenshot is General Settings Application tab for Hyper Drive Mobile Store, same weighing-scale barcode defaults as D502 page 4. Arrow points at Label.
- 6. Check the Item Label is compulsory at the time of Sales Invoice and Sales Return checkbox. Label tab: Item label is compulsory at the time of Sales Invoice and Sales Return checked. Other label boxes unchecked, same captions as D502. Arrow points at Apply.
- 7. Click on Apply. Page 5 shows only that line.
- The same checkbox covers both Sales Invoice and Sales Return. This PDF does not show a sales return screen.
- unread: none

## D504 How to make partial payment to Supplier in HDPOS lite
- pages looked: 3/3
- contacts: 1
- topics: SUPPLIER_PAYMENT, GRN, HDPOS_LITE
- Printed title: How to make Partial Payment to Supplier? Header logo says HDPOS lite / HDPOS lite Tutorials. Filename says HDPOS lite.
- To make partial payment to supplier, follow the steps below:
- 1. Run HDPOS lite. Click on the Set-Up button in the main screen. Sample Hyper Drive Grocery Store, Invoice # HDI-I00009, Date 05/02/2018, Login HDAdmin, Cash Register Manager's Drawer. Lite main screen buttons: Change Quantity F2, Change Price F3, Remove Item F4, Cancel Invoice F10, Show Stock, Set-Up. Columns SNo, Item Name, Measuring Unit, Search code, Quantity, MRP, Price.
- 2. From the 2nd page of Set-Up, select Make Payment. Tiles: Credit Card Ma..., Make Payment..., Receive Payme... Welcome to Set-Up. Please make your selection from the left side
- 3. From Manage Payment to Supplier window, click on Add Make Payment. Window title Manage Payment To Supplier. Columns Supplier Payment Number, Date, Creator, Paid Amount, Name, Payment Mode, Note, Pa... Row Hyp-I00001 22/01/2018 11:03 PM HDAdmin 5,442.50 Grocery Bazar Cash Only It... sample note. Add icon highlighted.
- 4. You will see "Make Payment to Supplier" screen as shown below. Window title Payment To Supplier. Supplier Payment Number Business Location Hyper Drive Grocery Store, Payment Number Hyp-00002, Date 05/02/2018. Supplier Info: Select the Supplier, Other Pending Amount 0.00, Current Payable Amount 0.00, Current Advance Amount 0.00, Clear Other Pending Amount. GRN Info columns Select For Payment, Payment Due Date, Number Of Days Due, Total Amount, Pending Amount, Adjusted Amount, Adjusted Balance, Supplier Invoice Date, GRN Number, Goods Received Date, Suppli... Invoi... Numb... Total Pending 0.00, Pending After This Payment 0.00, Selected Amount 0.00, Pending in Selected Payable Amount 0.00. Tabs Cash, Financial Account. Cash Register Manager's Drawer, Amount 0.00. Advance Amount in Current Payment 0.00, Total of All Payment Modes 0.00. Save & Print (F5), Save (F8), Cancel.
- 5. Select the Supplier under the Supplier Info. Select the Supplier Allen Brothers Wholesalers.
- 6. You can see all pending GRN of that supplier in the GRN Info grid.
- 7. Check the check box to select the GRN for the Payment. Selected row Payment Due Date 05/02/2018, Number Of Days Due 0, Total Amount 5,842.75, Pending Amount 5,842.75, Adjusted Amount 5,842.75, Adjusted Balance 5,842.75, Supplier Invoice Date 05/02/2018, GRN Number HDS-G00015, Goods Received Date 05/02/2018.
- 8. Select the payment mode and enter the partial amount to be paid.
- 9. Click on Adjust Balance link in the GRN Info grid.
- 10. You can see the Pending amount after this payment is displayed.
- 11. Click on Save / Save & Print. Page 3 row: Select For Payment checked, Payment Due Date 05/02/2018, Number Of Days Due 0, Total Amount 5,842.75, Pending Amount 5,842.75, Adjusted Amount 2,000.00, Adjusted Balance 3,842.75, Supplier Invoice Date 05/02/2018, GRN Number HDS-G00015, Goods Received Date 05/02/2018. Total Pending 5,842.75, Pending After This Payment 3,842.75, Selected Amount 2,000.00, Pending in Selected Payable Amount 0.00. Cash Register Manager's Drawer, Amount 2,000.00. Cash 2,000.00, Advance Amount in Current Payment 0.00, Total of All Payment Modes 2,000.00. Arrow points at Save (F8).
- 12. You can see in the note, it's mentioned that the payment has been done partially. Manage Payment To Supplier row Hyp-I00002 05/02/2018 12:10 PM HDAdmin 2,000.00 Allen Brothers Wholesalers Cash. Note text visible at the right edge includes GRN HDS-G00004 Paid amount:3442.5 by Cash and amount:3442.5 by Cash. A second note line is cut off and appears to start GRN HDS-G00004 Partially cleare. Total Records : 2. The selected GRN on the payment screen is HDS-G00015. The manager note names HDS-G00004.
- unread: none

## D505 How to make payment to selected supplier from GRN Manager
- pages looked: 6/6
- contacts: 2
- topics: GRN, SUPPLIER_PAYMENT
- Title: How to make payment to selected supplier from GRN Manager?
- To make payment to selected supplier from GRN Manager, follow the steps below.
- 1. Run HDPOS smart. Click on the Set-Up button in the main screen. Sample Hyper Drive Grocery Store, Invoice # Hyp-I00023, Date 04/06/2019, Login HDAdmin, Cash Register CRGS01 - CRGrocerySto. Total 0.00.
- 2. In Set-Up screen, click on 1st page. Select GRN. Page 2 tiles include Items, GRN, Manage Sto..., Transfer St..., Cash Regist..., Sales Invoi..., Customers, Receive Pa..., Suppliers, Make Paym..., Business Lo..., Sales Returns, Employees, Access Rig..., Reports, Barcode Pri...
- 3. You will see GRN Manager where all GRN Entries are displayed which you have created. GRN From Date 10/06/2019 To Date 10/06/2019, Show In Date Range unchecked, Show Only Pending unchecked, Show Only Held unchecked. Columns Business Location, GRN Number, Date, GRN Age, Is Payment By Cash, Item Received Date, Status, W... Selected row Hyper Drive Grocery Store Hyp-R00014 10/06/2019 11:30 AM 3 No 07/06/2019 05:55 PM Saved Hy... Gr... Other rows include Hyp-R00012 07/06/2019 05:09 PM 3 No 07/06/2019 05:04 PM Saved; Hyp-R00011 07/06/2019 04:29 PM 3 No 07/06/2019 04:05 PM Saved Hy... Gr...; Hyp-R00010 07/06/2019 03:54 PM 3 No 07/06/2019 03:19 PM Saved HD... Gr...; a Held row dated 07/06/2019 01:37 PM with GRN Number blank; Hyp-R00009 07/06/2019 12:12 PM 3 No 07/06/2019 12:12 PM Saved Hy... Gr...; Hyp-R00008 07/06/2019 10:15 AM 3 No 07/06/2019 10:13 AM Saved; Hyp-R00007 06/06/2019 04:08 PM 4 No 06/06/2019 04:04 PM Saved Hy... Gr...; Hyp-R00006 30/07/2017 02:29 PM 680 No 30/07/2017 01:26 PM Saved Hy... Gr...; Hyp-R00005 25/07/2017 01:25 PM 685 No 25/07/2017 01:21 PM Saved Gr...; Hyp-R00004 22/07/2017 01:06 PM 688 No 22/07/2017 12:00 PM Saved Hy... Gr...; Hyp-R00003 15/07/2017 11:59 AM 695 No 15/07/2017 11:56 AM Saved Hy... Gr...; Hyp-R00002 07/07/2017 12:37 PM 703 No 07/07/2017 11:54 AM Saved Hy... Gr...; Hyp-R00001 03/07/2017 11:22 AM 707 No 03/07/2017 11:13 AM Saved Hy... Gr... Total Records : 14.
- 4. Select a GRN Entry for which you want to make payment and click on the "Make Payment to Selected Supplier" button on the tool strip. Page 4 columns: GRN Age, Is Payment By Cash, Item Received Date, Status, Warehouse, Supplier Name, Payment Status, Grand Total, Total Tax Amount, Supplie... Numbe... Selected row 3 No 07/06/2019 05:55 PM Saved Hyper Drive Grocery Store Grocery Bazaar Pending 11,916.03. Next highlighted row 3 No 07/06/2019 12:12 PM Saved Grocery Bazaar Pending 3,947.89. Other rows include Grocery Bazaar Pending 2,001.15; Grocery Bazaar Pending 3,947.89; National Traders Pending 1,400.02; National Traders Pending 17,200.00; HD Fruits Grocery Bazaar Pending 29,823.36; Hyper Drive Grocery Store Grocery Bazaar Pending 1,500.00; Grocery Bazaar Pending 23,570.67; Allen Brothers Wholesalers Pending 11,505.20; Grocery Bazaar Pending 24,135.00; Allen Brothers Wholesalers Pending 21,053.83; Grocery Bazaar Pending 5,262.30; Grocery Bazaar Cleared 4,420.10. Total Records : 14. Arrow points at a payment tool-strip icon.
- 5. You will see "Make Payment to Supplier" screen as shown below.
- a. Note that the selected GRN's supplier is selected here.
- b. You can see all pending GRN's of that supplier.
- c. The selected GRN's checkbox is checked by default.
- d. You can also select any other GRN also to clear its pending amount.
- e. Select the mode of payment and enter the amount to be paid.
- f. Click on Save button.
- Make Payment To Supplier: Select Business Location Hyper Drive Grocery Store, Payment Number Hyp-SP00009, Date 10/06/2019. Select the Supplier Grocery Bazaar, Supplier Email addisathavi@abc.com, Supplier Sms 2200000011, Send Email To Supplier, Send Sms To Supplier, Show Pending Cheques, Current Advance Amount 0.00, Clear Other Pending Amount, Total GRN Pending Amount 52,640.14, Current Payable Amount 0.00, Other Pending Amount 0.00. GRN Info rows all checked: 14/07/2017 703 days Total 5,262.30 Pending 545.03 Adjusted 545.03 Adjust Balance 07/07/2017 Hyp-R00002 07/07/2017 GB-I1; 13/06/2019 4 days 1,500.00 1,500.00 1,500.00 06/06/2019 Hyp-R00007 06/06/2019; 14/06/2019 3 days 29,823.36 29,823.36 29,823.36 07/06/2019 Hyp-R00008 07/06/2019. Total Pending 52,640.14, Pending After This Payment 0.00, Selected Amount 52,640.14, Pending in Selected Payable Amount 0.00. Tabs Cash, Cheque, Bank Transfer, Financial Account, Discount, Credit Notes. Select Cash Register CRGS01 - CRGrocerySto, Amount 52,640.14. Cash 52,640.14, Total of All Payment Modes 52,640.14, Advance Amount in Current Payment 0.00. Save & Print (F5), Save (F8), Cancel. Arrow points at the cash amount and at Save (F8).
- 6. You can see that the GRN got cleared. Page 6 Payment Status column still shows Grocery Bazaar Pending on the selected-date rows: 10/06/2019 12:34 PM Saved Allen Pending 13,499.85 Tax 642.85; 10/06/2019 12:29 PM Saved Grocery Bazaar Pending 13,499.85 642.85. Cleared rows include Grocery Bazaar Cleared 11,916.03 1,572.03; 07/06/2019 04:05 PM Saved Grocery Bazaar Cleared 2,001.15 97.14; HD Fruits Grocery Bazaar Cleared 3,947.89 422.99; 07/06/2019 01:30 PM Held National Traders; 07/06/2019 12:12 PM Saved National Traders Pending 17,200.00 0.00; 07/06/2019 10:13 AM Saved Grocery Bazaar Cleared 29,823.36 3,195.36; 06/06/2019 04:04 PM Saved Grocery Bazaar Cleared 1,500.00 228.61; 30/07/2017 01:26 PM Saved Grocery Bazaar Cleared 23,570.67 3,344.91 GB-I1542; 25/07/2017 01:21 PM Saved Allen Brothers Wholesalers Pending 11,505.20 1,634.93 ABW-I12...; 22/07/2017 12:00 PM Saved Grocery Bazaar Cleared 24,135.00 2,851.61 GB-I1542; 15/07/2017 11:56 AM Saved Allen Brothers Wholesalers Pending 21,053.83 2,022.57 ABW-I12...; 07/07/2017 11:54 AM Saved Grocery Bazaar Cleared 5,262.30 421.72 GB-I1541. Total Records : 16. The payment screen paid Grocery Bazaar pending total 52,640.14. Page 6 still shows some Grocery Bazaar rows Pending, and Total Records changed from 14 to 16.
- Page 3 From Date and To Date are 10/06/2019. Several listed GRN dates are 06/06/2019 and 07/06/2019, and older 2017 dates. Page 4 and page 6 date range is 10/06/2019 to 10/06/2019 while those older rows remain visible.
- unread: none
