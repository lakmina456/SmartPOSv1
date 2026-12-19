# cbatch_30 visual findings

Investigation only. Every page image for D486 through D490 was opened (full page JPG), including the blank last page of D487. Live original and SmartPOS were not opened.

## D486 How to make a sales return by issuing a gift card
- pages looked: 8/8
- contacts: 2
- topics: SALES_RETURN, GIFT_CARD, ITEM_MANAGER
- Title: How to make a sales return by issuing a gift card?
- When an item is returned by the customer, a sales return has to be made. You can choose to return the amount to the customer by issuing a gift card of the same value as the amount to be returned or you can recharge an existing gift card of the customer.
- The procedure to issue a gift card or recharge an existing gift card at sales return is as given below:
- Step 1: Create Gift Card
- 1. Run HDPOS smart.
- 2. From main screen, click on Set-Up button. Sample Hyper Drive Grocery Store, Invoice # Hyp-I00023, Date 04/06/2019, Cash Register CRGS01 - CRGrocerySto, Login HDAdmin. Total 0.00.
- 3. From 1st page of Set-Up click on Item.
- 4. From Manage Items screen click on Add Item tool strip button. Items screen columns Item Name, Barcode, Search Code, MRP, Sales Price, Sales Measuring Unit, Purchase Measuring Unit. Sample rows include 24Letter Template T00080 24.00 24.00 Kg; Zespri Pomegranate T00089 69.00 69.00 Kg; Zespri Pine Apple T00088 41.00 41.00 Pc; Zespri Onions T00005 18.00 18.00 Kg; Zespri Green Capsicum T00004 20.00 20.00 Kg; Zespri Banana T00003 30.00 30.00 Kg; Zespri Apples T00002 64.00 64.00 Pc; Weetabix Weeta Flakes T00012 590.00 590.00 Qty; Weetabix Vanilla Breakfast Drink T00056 390.00 390.00 Qty; Tresemme Smooth Moisture Shampoo Moisture Shampoo T00063 123.00 123.00 Qty; Tresemme Lonic Strength Conditioner T00066 204.00 204.00 Qty; Tata Tea Agni 1 Kg T00053 212.00 212.00 Qty. Showing "17" Records. Next Page. Show Inactive Items Only unchecked, Show Images unchecked, Show Purchase Price unchecked.
- 5. From Add New Item screen enter the details of the Gift Card. a. Check the Is Gift Card check box and enter the Gift Card value. b. Click on Create.
- Add New Item sample: Barcode T00100, Define my own, Name Gift Card, Item Unique Name Gift Card, Item Group Name Gift Card, Category Gift Voucher, Is Active, Not For Sale, Is Purchased, Is Service Item, HasBOM, Is Auto Make, Is Auto Break, Is Sortable Item, Has Manual Batch, Has Auto Batch, Is Gift Card checked, Gift Card Value 500.00, Has Expiry, Need To Print Barcode Sticker, Has Label, Is Measured at the time of sale, Use Measuring denomination, Weighing scale used while selling, Is a Kit, Only For Online Shop, Not For Online Shop, Allow to purchase on eShop when not in stock, HSN/SAC, GST Details, Item Description, Tax Detail, Tax paid while purchasing, Tax collected while selling, My Sales Price Includes Tax checked, Packaging Purchase Measuring Unit Qty, Sales Measuring Unit Qty, Purchase unit is equal to 1 Sales Units, Last Purchase Unit Price 0.00, Sales Price Before Tax 500.00, Sales Price (My MRP) 500.00, MRP (Printed MRP) 500.00, Add Item Price, Create & Clone (F6), Create & Continue (F7), Create (F8), Cancel.
- Step 2: Create Sales Return using Gift Card
- 1. Click on Sales Return from 1st page of Set-Up.
- 2. Click on Add New Sales Return from Sales Return Manager tool strip. Sales Returns From Date 11/06/2019 To Date 11/06/2019. Total Records : 0.
- 3. From New Sales Return screen, select Invoice Number for which you want to do a sales return. Sample: Sales Return Number Hyp-SR00005, Date 11/06/2019, Customer Natasha Jain, Outstanding Balance 0.00, Invoice Number Hyp-I00015, Warehouse Hyper Drive Grocery Store, Customer Email sample, Customer Mobile Number sample, Issue StoreCredit selected before the gift-card choice.
- 4. Select items to return by using Barcode/Item Name /Search Code. You can change quantity of the desired items by clicking on Change Quantity button.
- 5. Click on Issue Gift Card checkbox as shown in image below. The page 6 text says checkbox. The page 7 screenshot shows Issue GiftCard as a radio option.
- 6. Enter the Gift Card details in the Issue Gift Card window. Select the gift card item in Item Name box. Enter the gift card number in the Gift Card Number box, or click on Get Code to use an auto-generated number. Amount that should be returned to customer will be displayed as Gift Card Value. If you are issuing a new gift card, uncheck the Recharge Existing Gift Card checkbox. If you are recharging the existing gift card, then enter the existing gift card number and check the checkbox Recharge Existing Gift Card.
- Page 7 New Sales Return: Sales Return Number Hyp-SR00005, Date 11/06/2019, Customer Natasha Jain, Invoice Number Hyp-I00015. Row T00030 Raffolee Luxury Gel Pen 671.56, 33.58, In State GST, ***, 705.14, 1 1.0. Issue GiftCard selected. Issue Gift Card overlay: Select Business Location Hyper Drive Grocery Store, Item Name Gift Card, Gift Card Value 705.14, Gift Card Number 3RUCEP7HHK, Define own, Print Gift Card checked, Recharge Existing Gift Card unchecked, OK / Cancel. Total Amount 705.14, Round Off Amount 0.00, Grand Total 705.14, Subsidy Amount 0.00, Customer Pending Amount 0.00, GiftCard Issue Amount 705.14.
- NOTE: If the gift card value as defined in the Item Manager is more than the returnable amount, then gift card cannot be issued at sale return. But, if the returnable amount is more than the gift card value as defined in the item manager, then, the Gift Card value shown in the Issue Gift Card window is the same as the returnable amount.
- 7. Click on OK.
- 8. Click on Accept.
- 9. To check the details of the issued gift card, go to Gift Card manager on the 3rd page of Setup.
- Gift Cards manager: Show All, Show Issued Gift Card, Show Cancelled Gift Card, Show Zero Balance Gift Card, Show Expired Gift Card, Show Valid Gift Card. Columns Business Location, Gift Card Number, Gift Card Amount, Gift Card Balance, Status, Gift Card Issue Date, Has Gift Card Expiry, Gift Card Expiry Date. Row Hyper Drive Grocery Store, 3RUCEP7HHK, 705.14, 705.14, Issued, 11/06/2019 03:23 PM, No. Total Records : 1. Page 3 tiles visible: Loyalty Points, Customer G..., Offers, Tax Manag..., Banks, Bank Acco..., Time Token, Notes, Round Offs, Labels, Daily Sales, Gift Cards, Profit & Loss, Transfer Data, Document ..., Price Lists.
- unread: none

## D487 How to make a sales return entry with cash
- pages looked: 6/6
- contacts: 2
- topics: SALES_RETURN, CASH_REFUND, CASH_REGISTER
- Title: How to make a sales return entry with cash?
- Sometimes customers return the items they purchased and the sales return entries should be recorded in HDPOS smart. To make a sales return entry with cash in HDPOS smart, follow the steps below.
- Step 1. Run HDPOS smart. Click on Set-Up. Sample Hyper Drive Grocery Store, Invoice # Hyp-I00023, Date 04/06/2019, Cash Register CRGS01 - CRGrocerySto. Total 0.00.
- Step 2. From 1st page of Set-Up, click on Sales Return.
- Step 3. From Sales Return Manager screen, Click on Add New Sales Return button. Sales Returns From Date 11/06/2019 To Date 11/06/2019. Total Records : 0.
- Step 4. In New Sales Return screen:
- 1. From Select Invoice section, select the Invoice Number for which customer wants to make a return. You can select the item that customer wants to return from Select Item section. You can click on Add All Items from Invoice button to add all items if customer wants to return every item in that invoice. Allow to return without Invoice Number checkbox. You can check this checkbox if you want to make a sales return entry without invoice number.
- 2. Customer: Select the customer name.
- 3. Warehouse: You can select any warehouse while doing a sales return. The returned item will be added to this warehouse. This will be useful in situations like - customer wants to return an item bought in one location in another location.
- 4. Select Return Cash option from the given options to return amount to customer. Return Cash: By selecting this option, you will return cash to the Customer against the items returned.
- 5. Item(s) will be added to the grid with all its details. You can change the quantity of item to the quantity how many the customer wants to return by clicking on Change Quantity F2.
- 6. Click on Accept.
- New Sales Return sample: Sales Return Number Hyp-SR00003, Date 11/06/2019, Customer Natasha Jain, Invoice Number Hyp-I00001, Warehouse Hyper Drive Grocery Store, Customer Email sample, Customer Mobile Number sample, Return Cash selected. Rows: T00033 Aashirvad Whole Wheat Atta 5Kg 322.86, 16.14, In State GST, ***, 339.00, 1 1.0; T00014 Britannia 50-50 Maska Chaska B... 15.24, 0.76, In State GST, ***, 16.00, 1 1.0. Total Amount 355.00, Round Off Amount 0.00, Grand Total 355.00, Subsidy Amount 0.00, Customer Pending Amount 0.00, Returnable Amount 355.00. Sales Executive Srihari Vemula.
- Step 5. A confirmation message will be shown to you asking whether to continue or not. Click on Yes. Confirm: `Are you sure,you want to return invoice amount by cash?` Yes / No. There is no space after the comma.
- Step 6. A message box will appear with refundable amount. Click on OK. Information: `Customer Refundable Amount is "355".` OK.
- Step 7. If you have multiple cash registers in your HDPOS smart, then you will see the following screen if you are doing sales return by cash. It will ask you select a cash register from which you want to take the amount and give it to customer. Select a cash register and click on OK.
- Manage Cash Register: Show General Cash Register selected, Show Adjusted Cash Register, Show All. Columns Location Name, Register Number, Register Name, Is Main Cash Register, Current Cash Amount, Is In Use, Is Adjustment Cash Register. Rows: Hyper Drive Grocery Store, 01, Manager's Drawer, Yes, 0.00, No, No; Hyper Drive Grocery Store, 02, Cashier, No, 12,58,680.00, Yes, No; Hyper Drive Grocery Store, CRGG01, CRGroceryStore, No, 50,44,670.45, Yes, No highlighted. Total Records : 3. OK pointed. Cancel.
- Step 8. You can see the sales return entry as shown below. Sales Returns From Date 11/06/2019 To Date 11/06/2019. Row Hyper Drive Grocery Store, Hyp-SR00003, 11/06/2019 01:15 PM, Hyp-I00001, Return Amount 355.00, Customer Name Natasha Jain. Total Item Qty on the small grid is not fully readable. Total Records : 1.
- Page 6 is blank and was opened.
- unread: none

## D488 How to make a sales return with store credit
- filename: How to make a sales return with store credit.pdf
- printed title: How to do a sales return with store credit?
- pages looked: 4/4
- contacts: 1
- topics: SALES_RETURN, STORE_CREDIT
- In HDPOS smart store credit is given when a sales return is made - instead of giving cash, a credit is given to the customer that can be used for a future purchase. There are some instances when the customer may come back on a later date and wants to convert this store credit to cash.
- Follow the below steps to do sales return with store credit.
- Step 1. Run HDPOS smart.
- Step 2. From main screen click on Set-Up button. Sample Hyper Drive Electronics Store, Site#167 Hyper Drive lane, 2nd Cross, Sobha Apartment Road, Bangalore, Karnataka, 560103, Login HDAdmin, Cash Register 02 - Seller's Drawer, Invoice # Ba123-I00007, Date 26/07/2015. Total 0.00.
- Step 3. From 1st page of Set-Up select Sales Return. Welcome to Set-Up. Please make your selection from the left side. Tiles include Item, Receive Item, Stock, StockTransfer, Cash Register, Sales Invoice, Customer, Rcv Payment, Supplier, Pay Supplier, Shop (BL), Sales Return.
- Step 4. From Sales Return Manager screen Click on Add New Sales Return tool strip button. Sales Return Manager Total Records : 0. Tiles include Receive Item, StockTransfer, Rcv Payment, Pay Supplier, Sales Return.
- Step 5. Under the Select Invoice section, select Invoice Number for which you want to do sales return. Click on Add All Items from Invoice button if customer wants to return all items. You can also select items from Item Name field.
- Note: To assign store credit to customer against the sales return you must select the customer name. If you had made the invoice with customer name then it will get populated when you will select invoice number. If invoice doesn't have customer name then you will have to enter it in sales return window.
- New Sales Return sample: Hyper Drive Electronics Store, (080)4271 7700, +91-80-4271 7700, Login HDAdmin, Select Business Location Hyper Drive Electronics Store, Sales Return Number Ba123-SR00001, Date 26/07/2015, Customer Sujana RK, Outstanding Balance 0.00, Invoice Number Ba123-I00003, Godown Electronics Stores. Issue Store Credit is the selected refund option on this older screen. The newer screens use Issue StoreCredit.
- Step 6. By default Issue Store Credit is selected in sales return window. After items are added, row T00034 HTC Desire 816 dual sim pho... Basic Unit Price 14,265.00? Tax 1,735.00? Unit Price 16,000.00? Qty 1. Total Amount 16,000.00, RoundOff Amount 0.00, Grand Total 16,000.00, Subsidy Amount 0.00, Customer Pending Amount 0.00.
- Step 7. Click on Accept or Accept & Print. Accept (F8) is pointed. Buttons on this older screen: Accept & Print (F5), Accept (F8), Cancel.
- unread: none

## D489 How to make a Take Away invoice for a customer
- pages looked: 4/4
- contacts: 1
- topics: TAKE_AWAY, DINING_TABLE, RESTAURANT
- Title: How to make Take Away invoice for a customer?
- To make Take Away invoice for a customer, follow the steps below.
- Step 1. Run HDPOS smart. Click on the Set-Up button in the main screen. Sample HD Restaurent, #167, Green Glen Layout, Bellandur, Bangalore, Karnataka, 560032, Login HDAdmin, Cash Register 2 - Demo, Invoice # HDR-I00001, Date 19/10/2015. Total 0.00. The store name is printed Restaurent.
- Step 2. From Set-Up screen, go to 4th page and click on Settings. Visible tiles: Settings, Estimate Invoice, Delivery Details, Data Movement, Make Plan, Customer Item.
- Step 3. From System Settings screen, click on Invoice button. The tile on the screenshot is labeled INVOICE.
- Step 4. From Invoice Screen Settings section, check the checkbox "Show Dining Table Panel" and "Mark Table as Available on Invoice Complete" as shown below. Click on Apply.
- Invoice Settings older layout: General Settings include Is Sales Executive Mandatory, Show Warning for Negative Stock, Show Offer Details, Email Invoice to Customer, SMS Invoice To Customer, Is Customer Mandatory, Use Customer Group Price, Default Credit Limit for Customers 0, Number of days to hold invoice 1 days, Number of invoices to print 1, Always ask for quantity once item is added to the invoice, Always ask for price change once item is added to the invoice, Mark price down by % by default, While Showing purchase price from Invoice screen add % Amount, Max Items can be removed from Sales Invoice 0, Ask For Print Format And Printer On Every Print, Ask For Email Template On Every Send Email to Customer, Reload Invoice After Picking Held Invoice, Number of Customer Receipts to Print 1, Add all quantity in invoice for total quantity, Allow Invoice OR Advance Booking with Zero Grand Total, Allow Advance Booking Document With Zero Booking Amount, Show warning when sales price is less than purchase price, Find item with Search Code for Sales Invoice from Item Name Box. Sales Return Settings: Allow Sales Return from Invoices of last 365 days. Penalty: Consider Penalty in Credit Limit, Consider Fractional Days In Penalty Calculation. Payment Settings: Default payment mode of invoice Cash, Round off Invoice amount and Received Item Entry amount to nearest 0.01, Use Additional Tax, Use Additional Charges, Default Additional Tax. Invoice Express Pay Settings: Show Express Pay Button, Show Invoice Express Pay Warning, Print Invoice In Express Pay, Default payment mode of Express Pay Cash, Ask for payment mode in Express Pay, Show Express Pay Returnable Amount PopUp. Invoice Screen Setting: Show Hold Note Panel, Show Invoice Item Level Sales Executive Panel, Show Invoice Level Sales Executive Also, Apply Commission to Sales Invoice, Apply Commission only for items without Item Level Executive, Show Item Images in Main Invoice Screen, Show Dining Table Panel checked, Mark Table as Available On Invoice Complete checked, Search with Stock Settings. Label Settings: Is Item label Compulsory at the time of Sales Invoice and Sales Return. Invoice Delivery: Ask For Invoice Delivery Information. Subsidy Setting: Offer Subsidy. Apply / Cancel.
- Step 5. Go back to the main screen and items to the invoice. The step text omits the word add.
- Step 6. You will see the Ding Table Panel at the bottom of main screen as shown below. The step text spells Ding, not Dining.
- In the panel, you will see a button named as Take Away. You can see that Choose button and Table selection field are disabled.
- Note: If you don't see the Take Away button, you will see a button Dine-In. Click on that button and it will be changed to Take Away.
- Step 7. Enter the Customer name.
- Step 8. Enter the Sales Executive name.
- Step 9. Click on Pay Now button.
- Invoice sample: Invoice # HDR-I00002, Date 19/10/2015. Rows T00021 Ice Cream - Choclate - Large - London ... 1 Qty 380.00 / 380.00; T00008 Popcorn - Cheese - Medium 1 Qty 180.00 / 180.00; T00012 Slush - Orange - Medium ... 1 Qty 250.00 / 250.00 highlighted. Total 810.00. Discount Included 0.00. Quantity Total 3. Customer Nitin R, Sales Executive Jolly M. Bottom panel shows Take Away, Choose, Dining Table field, Alt+D, Hold. The Choose control is pointed.
- Step 10. Enter the amount to be paid and click on Save to save the invoice details. Pay Now: Invoice Number HDR-I00002, Customer Nitin R? The screenshot customer name is partially cut and reads Raushan in the image description, while the main screen shows Nitin R. Sales Executive Jolly M, Available Credit Limit 0.00. Total Before roundoff 810.00, Roundoff Amount 0.00, Total 810.00. Quantity Total 3, Number of Items 3. Discount Included 0.00. Tax Included 0.00. Amount Received 810.00. Pending Amount 0.00. Cash : 810.00. Total Received Amount 810.00. Save Invoice (F8) pointed. Because the Pay Now customer name is not fully clear on the image, record both the main-screen name Nitin R and that the Pay Now customer field is not fully readable.
- unread: none

## D490 How to make an Advance Booking with Zero Grand Total
- pages looked: 6/6
- contacts: 2
- topics: ADVANCE_BOOKING, ZERO_TOTAL, INVOICE_SETTINGS
- Title: How to make an Advance Booking with Zero Grand Total?
- To make an advance booking document with zero grand total, follow the steps below.
- Step 1. Run HDPOS smart. From main page, click on Set-Up button. Sample Hyper Drive Grocery Store, Invoice # Hyp-I00023, Date 13/06/2019, Cash Register CRGrocery-01 - CRGroc. Total 0.00.
- Step 2. From 4th page of Set-Up click on Settings. From System Setting screen click on Invoice.
- Step 3. From Invoice Setting screen, under Totals section, check the "Allow Invoice or Advance Booking with Zero Grand Total" and "Allow Advance Booking Document with Zero Booking Amount" checkboxes.
- Step 4. Click on Apply button. Invoice Settings Page1 shows Allow Invoice OR Advance Booking with Zero Grand Total checked and Allow Advance Booking Document With Zero Booking Amount checked. Other Totals captions: Show Invoice Total Before Discount, Show Basic Amount While Billing, Add all quantity in invoice for total quantity. Apply pointed.
- Step 5. Go back to main screen of HDPOS smart. a. Add items for which you want to make an advance booking. b. Here you can add item(s) with zero sales price. (OR) c. You can add items and then give 100% discount/offer on them and make the total as zero. (OR) d. You can change the price of the items to zero only for this advance booking.
- Main screen sample: Invoice # Hyp-I00023, Date 25/06/2019. Rows T00007 Zespri Apples 1 Pc 0.00 / 0.00; T00071 24 Letter Mantra Organic Corn Flakes 1 Qty 0.00 / 0.00 highlighted. Total 0.00. Discount Amount 0.00. Quantity Total 2. Customer Sindhura Gowda, Sales Executive Srihari Vemula.
- Step 6. From Pay Now screen click on Save Booking (F7) button. The page 4 screenshot is the main billing screen, not the Pay Now screen. Pay Now is on page 5.
- Pay Now: Invoice Number Hyp-I00023, Invoice Date 25/06/2019, Customer Sindhura Gowda, Sales Executive Srihari Vemula, Available Credit Limit 96,876.00. Total Before roundoff 0.00, Round Off Amount 0.00, Total 0.00. Quantity Total 2, Number of Items 2. Amount Received 0.00. Pending Amount 0.00. Total Received Amount 0.00. Save Booking (F7) pointed.
- Step 7. Enter the delivery date and delivery mode. If you want to give the item on exact date, then check the checkbox Exact Date. Click on OK. Advance Booking Delivery Details: Deliver By Date 27/06/2019 04:15 PM, On Exact Date checked, Delivery Mode Courier. OK / Cancel.
- Step 8. You can check this advance booking document from 5th page of Set-Up by clicking on Advance Booking.
- Step 9. From Manage Advance Booking screen, you can see that invoice has been saved here. The manager screenshot title is Advance Bookings. Filters: Creation From Date 25/06/2019, To Date 25/06/2019, Show In Date Range, Show Deliveries of Date 25/06/2019, Apply Delivery Date, On Exact Date, Show only Open Booking Documents. Columns Advance Booking Number, Is Closed, Is Cancelled, Deliver By Date, Advance Booking Date, Grand Total, Tax G Total. Rows: Hyp-AB00004 No No 27/06/2019 04:15 PM 25/06/2019 04:14 PM 0.00 highlighted; Hyp-AB00003 No No 25/06/2019 03:48 PM 25/06/2019 03:47 PM 405.00; Hyp-AB00002 No No 27/06/2019 02:54 PM 25/06/2019 02:51 PM 330.00; Hyp-AB00001 Yes No 25/06/2019 12:57 PM 25/06/2019 12:53 PM 181.00. Total Records : 4. Page 5 tiles: Dining Tables, Appointments, Coupons, Penalties, Salary Rules, Supplier Ch..., Salary Stat..., Event Logs, Finance Ag..., Exchange It..., Collections, Packages, Credit Note, Graph, Time In Tim..., Advance B...
- unread: none
