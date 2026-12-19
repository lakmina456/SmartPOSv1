# cbatch_17 visual findings

Investigation only. Every page image for D411 through D420 was opened (full page JPG, plus the contact sheets). Blank last sheet D413 c02 remainder (page 7) was opened. Live original and SmartPOS were not opened.

## D411 How to enter goods delivery delivery notes against sales invoice
- pages looked: 7/7
- contacts: 2
- topics: BILLING, INVOICE, DELIVERY
- Goods delivery details record goods delivered to the desired customer. Used for home delivery (retail, electronics).
- Step 1: make an invoice and save it with `Not Delivered` status.
- Pay Now bottom: checkbox `Goods Delivered` is checked by default. Also `Print Delivery Challan`.
- Uncheck `Goods Delivered` and Save. Invoice Delivery Status `Not Delivered`.
- Step 2: Main Invoice Screen, Sales Invoice toolbar tile. Sales Invoice Manager.
- Columns include Delivery Status, Is Take Away, Employee Login, Invoice Reference Number.
- Filters Show Invoices Only: Cleared, Pending, Delivered, Not Delivered, Web Order.
- Select the Not Delivered invoice. Click `Mark As Delivered` on the Sales Invoice Manager tool strip.
- Confirm: `Are you sure, you want to mark invoice as delivered?` Yes / No.
- After Yes: `Invoice Delivery Details`. Fields: Employee (lookup), Invoice Delivery Date, Receiver's Name, Note. Buttons `Pick Message`, `No Delivery Details (F6)`, `Create (F8)`, `Cancel`.
- Create changes Delivery status from `Not Delivered` to `Delivered`.
- Sample: hyp-100038 Not Delivered becomes Delivered. Showing `14` Records.
- related: D410 same Confirm and Invoice Delivery Details captions.
- unread: none

## D412 How to enter license key for HDPOS smart.CS
- pages looked: 3/3
- contacts: 1
- topics: LICENSE, CLIENT_SERVER, OUT_OF_APP_SCOPE
- After trial expired and a license key purchased: enter HDPOSsmart Client license key, and the server key if not already entered.
- Client Registration: Product Registration. Subtitle `For multiple cash registers`. `Thank you for trying our software. Get your 30 days trial key by registering with us..`
- Radios: Register using internet; Register using your mobile phone (Only in India). Your Computer Id. Register / Cancel. `I already have a key...`
- Enter Your Key: `Please enter your registration key below`. Registration Key. OK / Cancel.
- Success: `Thank for purchasing license for "HDPOSsmart.CS". You will get free software updates till 05 Oct 2015.` OK.
- NOTE: if the server key has been entered, later steps are not required. After entering keys for first client and the server, enter keys only for subsequent client applications.
- Server Registration Required: `Thank you for trying the client-server version of our software.` `You need a separate registration key for server software.` `The next registration screen will help you register your server software.` OK.
- Server Registration: Product Registration `For server`. `Thank you for trying the client-server version of our software. You need to provide a License Key for Server. You can get your 30 days trial key by registering.`
- HDPOS contact details on the registration screens are original vendor data; they must not be copied into SmartPOS branding.
- unread: none

## D413 How to enter Subscription License key in HDPOS smart CS(Client Server)
- pages looked: 7/7 (p07 blank)
- contacts: 2
- topics: LICENSE, CLIENT_SERVER, OUT_OF_APP_SCOPE
- After trial expired and HDPOSsmart CS subscribed: enter subscription key. First the client key, then the Server.
- Trial Period Expired: `Thank you for trying HDPOSsmartV2.CS`. Your trial key expired on 02 Jan 2019. Your Computer Id. Progress 03 Dec 2018 to 02 Jan 2019. `Enter License Key`.
- Dialog `Please enter your license key details`: Email Address Associated with License Key; License Key; Request Activation Code; Send Activation Code by SMS; Activation Code; Activate License; Cancel.
- Request Activation Code generates OTP emailed. Send Activation Code by SMS sends the code to the registered mobile number.
- Note: HDPOS Client and HDPOS Server must first be registered with the same email associated with the subscription. A different email shows Error `Unknown Email Address` with `Send Error to Support Team...` and Close.
- After Request Activation Code: information box (contact text small). Full page: `Your activation code was emailed to "HDADMIN@hyperdriveinfotech.com". Please check your mail for the one time activation code. Enter your one time activation code to activate your license on this device` OK.
- 6 digit Activation Code. Activate License.
- Success: `Thank for your Subscription of "HDPOSsmartV2.CS".` OK.
- Message: `Your License key is activated successfully` OK.
- Server Product Registration: `Thank you for trying the client server version of our software. You need to provide a License Key for Server. You can get your trial key by registering`. Your Computer Id. Register / Cancel / `I already have a key...`
- Email Registration Form: Your registration key was emailed to the address. Registration Key. OK / Cancel. Tutorial says click Cancel, then `I already have a Key...`.
- License Key for server is different from the Client license key.
- OTP is a 6 digit OTP sent to the registered email address.
- Server activation uses the same dialog. Success text on p06: `Your License key is activated successfully`.
- p07 is a blank last page (header and Page 7 only).
- unread: none

## D414 How to enter Subscription License key in HDPOS smart(SA)
- pages looked: 3/3
- contacts: 1
- topics: LICENSE, OUT_OF_APP_SCOPE
- Trial: `Thank you for trying HDPOSsmartV2.SA`. You have 27 more days left to try this software. Your trial key expires on 27 Dec 2018. Computer Id. Continue Trial / Enter License Key. For single cash register.
- Same license-key dialog as D413.
- Note: HDPOS Stand alone must first be registered with the same email associated with the subscription. Different email: Error `Unknown Email Address`, `Send Error to Support Team...`, Close.
- Information after Request Activation Code: same OTP-emailed text as D413.
- Activation Code received by email or SMS.
- Success: `Thank for your Subscription of "HDPOSsmartV2.SA".` OK.
- Message: `Your License key is activated successfully` OK.
- unread: none

## D415 How to exchange a gift card with cash
- pages looked: 5/5
- contacts: 2
- topics: GIFT_CARD, PAYMENT, CASH_REGISTER
- Return the gift card amount to the customer.
- Set-Up 3rd page. Gift Card. Manage Gift Card grid: Gift Card Number, Gift Card Amount, Gift Card Balance, Status, Gift Card Issue Date.
- Toolbar on Gift Card page includes CashOut Giftcard, Show Issued Gift Card, Show Cancelled Gift Card, Show Zero Balance Gift Card, Search.
- Select the gift card. CashOut Giftcard.
- CashOut Gift Card: Gift Card Number; Amount (total remaining amount); Select Cash Register; Business Location (default current); Select Payment Type Cash or Bank Transfer; CashOut Amount; Surcharge Amount. Bank Transfer also: Bank Name, Bank Account, Approval Number. Save (F8) / Cancel. Help `?`.
- CashOut amount is the amount being returned to the customer. Surcharge amount is the amount being charged from the customer for the cashout transaction.
- Sample: Gift Card Number SQBWDK2WX3, Amount 700.00, register `01 - Manager's Drawer`, CashOut Amount 450.00, Surcharge 50.00. Bank Transfer sample Bank Name State Bank of India, Approval Number 451.
- Information: `Are you sure you want to cashout gift card with number SQBWDK2WX3?` Yes / No.
- Information: `Gift Card with Gift Card number SQBWDK2WX3 cashout successfully.` OK.
- p02 grid before cashout and p05 grid after cashout show remaining balances, but the card numbers printed on those two screenshots do not match SQBWDK2WX3. Record the cashout messages from p04; do not infer a balance from the mismatched grids.
- unread: none

## D416 How to exchange an item for another item which is of same or higher price without Sales Invoice
- pages looked: 6/6
- contacts: 2
- contact folder truncates filename at `withou`
- topics: SALES_RETURN, PAYMENT, STORE_CREDIT
- Customer without the original invoice, exchange for items of same or higher price, via Composite Sales Return.
- Toolbar Composite Sales Return on main invoice screen.
- Check `Allow to return Without Invoice`. Select item by barcode, item name, or search code. Change quantity if required.
- Returning amount: `Issue Store Credit` or `Return Cash`.
- Issue Store Credit: the immediate sales invoice amount should not be less than the store credit amount, otherwise you won't be allowed to save the sales invoice.
- Return Cash: even if the sales invoice amount is less than the Sales return amount, the invoice can be made, because the pending amount is shown as the Sales Invoice returnable amount on Pay Now.
- Accept (F8) / Accept & Print. Change Quantity F2, Change Price F3, Remove Item F4, Show/Hide Taxes F11.
- Add items on main invoice. Pay Now. Sales return amount is automatically adjusted against the invoice.
- Sample Return Cash Pay Now: Total 533.45, Round Off Amount -0.45, Final Total 533.00, Pending Amount 39.00, Sales Return 494.00. Enter pending amount if any. Save Invoice (F8) / Save & Print Invoice (F5).
- After cash 39.00: Cash 39.00, Sales Return 494.00, Total Received Amount 533.00, Pending Amount 0.00.
- Sample item on CSR without invoice: T00028, total 494.00.
- unread: none

## D417 How to exchange an Item for another Item which is of same or higher price
- pages looked: 6/6
- contacts: 2
- topics: SALES_RETURN, PAYMENT
- Same business case as D416, but against an invoice.
- Composite Sales return. Select the invoice against which the return is to be made. Select the item using barcode, item name, or search code. Change quantity if required. Accept / Accept & Print.
- Sample CSR: customer Natasha Jain, Invoice Number hyp-I00027, items T00011, T00060, T00048, Total Amount 463.00. Sales Return Number hyp-SR00008.
- Add items on main invoice, Pay Now. Sales return amount automatically adjusted.
- Sample Pay Now hyp-I00030: Total 769.00, Pending Amount 86.00, Sales Return 683.00. Enter pending if any. Save Invoice / Save & Print Invoice.
- After cash: Amount Received 86.00, Cash 86.00, Sales Return 683.00, Total Received Amount 769.00, Pending Amount 0.00.
- unread: none

## D418 How to exchange old gold for new gold
- pages looked: 8/8
- contacts: 2
- topics: JEWELLERY, SALES_RETURN, STORE_CREDIT, WEIGHT, HARDWARE
- Create a temporary item for old gold so a sales return can take the weight. Save returnable amount as store credit. Then invoice the new gold and use the store credit.
- Step 1: Setup, 1st page, Item, Add. Item name Old Gold. Check `Weighing scale used while selling`. Purchase and sales measuring unit grams. Enter Sales price. Create.
- Add new screen fields visible: Is Measured at the time of sale; Weighing scale used while selling; Phoenix Weighing Scale Settings; Use Phoenix Weighing Scale; Barcode in Phoenix weighing scale; Associated display; Tax Detail; Sales Price including / excluding tax; Last Purchase Unit Price; Sales Price (My MRP); MRP (Printed MRP); Add Price; Sales Measuring Unit Gram; Purchase Measuring Unit Gram; Purchase unit is equal to 1 Sales Units. Buttons Create & Close (F6), Create & Continue (F7), Create (F8), Cancel.
- Step 2: Setup 1st page Customer, Add. Add New Customer. Customer First Name. Save (F8). Customer Code C00001 sample. Save (F8) / Cancel.
- Step 3: Setup 1st page Sales Return. Add. New Sales Return. Check `Allow to Return Without Invoice`. Select customer name. Select Item name Old Gold. Get Weight popup: Code, Name, Enter Weight. Sample Enter Weight `3.9` Gram. OK. Calculates cost of old gold.
- Issue Store Credit. Accept (F8). Sample Total Amount 9,537.50. Sales Return Number hyp-SR00003.
- Step 4: Main invoice, item being purchased against old gold, Pay Now (F8). Select customer. Store Credit Tab. Available Amount 9,537.50. Enter store credit Used Amount. Pay balance by any other mode. Save.
- Sample new gold invoice hyp-I00001 total 22,000.00. Store Credit 9,567.00 and Cash 12,433.00. Total Received Amount 22,000.00.
- unread: none

## D419 How to exchange old items for new items in HDPOS
- pages looked: 11/11
- contacts: 3
- topics: EXCHANGE, PURCHASE, PAYMENT
- Set-Up 5th page. Exchange Items.
- Exchange Items grid columns: Exchange Purchase Number, Creation Date, Business Location, Customer, Total Amount, Pending Amount, Paym... status.
- Toolbar Add Exchange Purchase.
- Add Exchange Purchase Detail. Exchange Number (sample Hyp-EP00001). Date. Existing item: Barcode, Item Name, Search Code. Select Business Location. Warehouse. Customer. New Item if the old item is not in the database.
- Warehouse into which old item stock will be added. Customer name from whom you are purchasing is mandatory. Change quantity and purchase price. Save (F8) / Cancel.
- Grid columns: ItemName, Category, Barcode, SearchCode, Quantity, MeasuringUnit, PurchasePrice, TotalPrice. Total Quantity, Total Price.
- Sample line: Finolex 16mm 100m Black Flexi..., Category Cables, Barcode T00021, qty 1.00 Qty, PurchasePrice 1,500.00, TotalPrice 1,500.00. Customer Harsh Singh. List row Total Amount 1,500.00 Pending Amount 1,500.00 Paym Status Pending.
- Go back to main screen. Add new items. Same Customer Name. Pay Now.
- Pay Now Payment Detail: Exchange tab. Arrow buttons navigate payment tabs. Select Exchanges.
- Select Exchange: Select For Payme... checkbox, Exchange Number, Exchange Date, Remaining Amount, Adjusted Amount, Selected Amount. Partial amount allowed by editing Adjusted Amount. OK / Cancel.
- Note: select the total exchange amount OR partially by entering the adjusted amount. The selected Amount shows as Amount Received.
- Sample invoice hyp-I00011 Total 2,006.45. Exchange 1,500.00. Amount Received 1,500.00. Pending Amount 506.45. Then Cash Amount Received 506.45. Cash 506.45, Exchange 1,500.00, Total Received Amount 2,006.45, Pending 0.00. Save Invoice (F8) or Save and Print Invoice.
- Sample customer Harsh Singh, Available Credit Limit 9,40,376.00, email harsh23@xyz.com, mobile 9000000004. Item T00029 Crompton Windflo 12" White Wall Fan, Unit Price with Tax 2,006.45.
- unread: none

## D420 How to export a report from HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: REPORTS
- Exporting a report brings a report from the product and saves it on any drive. Steps shown as HDPOS smart; SmartPOS brand stays SmartPOS.
- Set-Up. 1st page. Reports. Manage Reports.
- Select a report. Export on tool strip.
- Browse For Folder. Select folder. Make New Folder / OK / Cancel.
- Export Success: `Report Definition Exported Successfully to "C:\Documents and Settings\Admin\Desktop"` OK.
- Selected folder then holds the report file. Sample file `Account Wise Profit And Loss Report.Report`.
- Note: the report still remains in the product. Only a copy of the report is exported.
- unread: none
