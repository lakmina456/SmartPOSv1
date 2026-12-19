# cbatch_16 visual findings

Investigation only. Contact sheets and supporting pages for D391 through D410 were opened. Blank last sheets D391 c02 remainder, D392 c02 remainder, D393 c01 remainder, D397 c03 remainder, D398 c02 remainder, D399 c02 remainder, D400 c01 remainder, D401 c02 remainder, D402 c01 remainder, D404 c01 remainder, D405 c02 remainder, D406 c02 remainder, D407 c01 remainder, D408 c01 remainder, D409 c02 remainder, D410 c02 remainder were opened. Full pages were reopened for exact dialog text: D391 p03/p04, D392 p05, D394 p07/p08, D395 p01/p02, D397 p05/p06/p08/p09, D398 p05/p06, D399 p01/p02, D400 p03, D401 p03/p04/p07, D402 p01/p02, D403 p03, D404 p02, D405 p04/p08, D406 p03/p04/p07, D407 p02/p03, D408 p01/p02, D409 p05, D410 p05/p06. D395 and D402 text extracts are not plain text; the contact sheets and full pages were still opened and read. Live original and SmartPOS were not opened.

## D391 How to do Weighing Scale Barcode Sticker settings in HDPOS smart
- pages looked: 5/5
- topics: HARDWARE, SETTINGS, BILLING
- 4th page Settings. General. Application tab. Weighing Scale Barcode Sticker Settings.
- Prefix Length: set the length of the barcode prefix. When an item is sent to the weighing scale, the barcode prefix is set from this.
- Item Barcode Length: 4 to 9.
- Checksum Length: if the scale uses a checksum, select the value.
- Barcode Prefix: number of characters depends on Prefix Length.
- Barcode Includes Prefix: checked by default. Uncheck if the barcode does not include a barcode prefix.
- Qty Length in Barcode: length of the barcode that holds quantity.
- Decimal Point in Qty: number of digits in the barcode that hold the decimal part.
- Example: qty length 6 and decimal 3 for 2.53 kg encodes 002530. Decimal 2 would be 000253.
- Presets: None, For Phoenix Scales, 2+5+5+1 (EAN 13), 2+6+4+1 (EAN 13), 2+4+6+1 (EAN 13), 1+6+5+1 (EAN 13), 1+5+6+1 (EAN 13).
- Gulf EAN 13 fields: Dept Code (machine code), Product Code (5 or 6 digits typically), Weight without decimal (decimal considered at 1/1000 typically), Checksum Digit (1 digit).
- Combinations: 2+5+5+1, 2+6+4+1, 2+4+6+1, 1+6+5+1, 1+5+6+1.
- Example 2+5+5+1: item barcode 10120, scale weight barcode 10023, checksum 5, machine code 57. EAN `5710120100235`. Decimal 3 gives net weight 10.023.
- Item must be `Is Measured at the time of sale` AND `Weighing scale used while selling`. Click Create.
- Scan the EAN on the billing barcode field. Pay Now. Save & Print Invoice.
- unread: none

## D392 How to download and use Customized Reports of HDPOS smart
- pages looked: 6/6
- topics: REPORTS
- Website http://www.hdpos.in/SampleReport.aspx. Search text, Report Search, Preview, Download Report. Save as `<reportname.report>`. Example Customer wise daily Sales Tax.
- Import in Set-Up Reports. Import or Ctrl+I. Open dialog `Select Report file to Import`. Filter `Report Files`.
- Report Import Result: `Report Definition 'Customer wise daily Sales Tax' imported successfully` OK.
- Double click the report name to run.
- Website download is outside the POS. In-app Import still counts.
- unread: none

## D393 How to easily select the functionality to assign access rights
- pages looked: 3/3
- topics: ACCESS_RIGHTS
- PDF title: How to copy the functionality name to assign access rights.
- Alt + right-click copies one functionality name.
- Shift + Alt + right-click copies one or more functionalities.
- Example: Composite Sales Return on the POS main screen.
- Access Rights. Manage Access Rights. Right click to create a functionality group. Enter a name. Save.
- Select the group. Right click. Paste.
- unread: none

## D394 How to edit a GRN
- pages looked: 8/8
- topics: GRN, STOCK
- 1st page GRN.
- Cleared paid-in-cash GRN: Edit GRN. Add/remove items. Edit price and item quantity. Edit date and time. Edit supplier invoice date. Save.
- Pending GRN that is NOT paid in CASH: Edit can change Supplier Invoice Number & Supplier Invoice Date only. Save.
- p06 text extract says “Select the cleared GRN”; the p07 screenshot is the pending GRN. Screenshot used.
- unread: none

## D395 How to edit a purchase return
- pages looked: 2/2
- topics: PURCHASE_RETURN
- CUSTOM_FONT text extract. Contact and full pages readable.
- Set-Up → Purchase Returns. Select the entry. Convert To Draft.
- Information: `Selected Purchase Return will be delete when convert to draft. Do you want to delete this Purchase Return ?` Yes.
- Information: `Do you want to delete associated supplier credit Note ?` Yes deletes it if a credit note exists.
- Information: `Purchase Return successfully deleted and converted to draft.` OK.
- Edit Purchase Return. Save or Save & Print.
- p02 is only a blog link. Not downloaded.
- unread: none

## D396 How to edit a receive item entry (not Paid in Cash) in HDPOS smart
- pages looked: 4/4
- topics: RECEIVE_ITEM, STOCK
- 1st page Receive Item. View Receive Item Entry. Clone.
- New entry number. Add/remove items. Edit price and item quantity. Edit date and time of Received Item Entry. Edit supplier invoice date. Save.
- Select the old Receive Item Entry. Delete Receive Item Entry.
- unread: none

## D397 How to edit advance booking document with delivery date
- pages looked: 9/9
- topics: ADVANCE_BOOKING
- 5th page Advance Booking. Select Advance Booking document. Edit. Loads Main screen.
- Change Item Quantity dialog. Change (F8) / Cancel.
- Hold Invoice, Pick Held Invoice, Cancel Invoice and Express Pay are not visible.
- Pay Now (F8) and Cancel Edit (F10).
- Note: total Invoice Amount is equal or greater than the Advance Booking Amount. Not less than the Advance Booking Amount paid.
- Callout: `Total invoice amount can not be less than the amount of advance booking`.
- Pay Now can edit customer, sales executive, payment modes. Save Booking.
- Advance Booking Delivery Details: Deliver By Date, On Exact Date, Delivery Mode `...` to add a mode. OK / Cancel.
- Overpay shows Returnable Amount.
- Manage Advance booking lists old and edited documents.
- First create: Is Closed = No. Edit creates a new entry with Is Closed = No. Original becomes Is Closed = Yes. Is Closed Yes cannot be edited.
- unread: none

## D398 How to edit an appointment
- pages looked: 6/6
- topics: APPOINTMENTS
- 4th page Appointment.
- Simple: Edit Appointment. Change date, time, status. Add or delete items. Save. Email and SMS to customer and employee.
- Repeating: double-click prefix. Change date, time, status, items. Checkbox `Apply changes to all repeating appointments with same set number`. When checked, start date, end date and duration are disabled. Save. Email and SMS.
- Buttons Save (F8) / Cancel. Send Email / Send SMS.
- p06 is a blank last page. Opened.
- unread: none

## D399 How to edit GRN in HDPOS smart
- pages looked: 6/6
- topics: GRN
- Complete edit if payment status is pending and there is no supplier payment document against the GRN (Partially cleared).
- Add Simple GRN. Save. Select Pending. Complete Edit GRN toolbar. Edit GRN. Save.
- unread: none

## D400 How to edit label numbers while making a sales invoice
- pages looked: 3/3
- topics: LABELS, BILLING
- Scan Label Number from barcode field. Pay Now (F8). Add Item Label toolbar. Select label. Edit Label. Save (F8).
- Note: `Changes made from Edit Label window will update the label permanently.`
- Updated label displayed. Save and continue creating invoice.
- unread: none

## D401 How to edit purchase returns
- pages looked: 7/7
- topics: PURCHASE_RETURN, ACCOUNTS
- 2nd page Purchase Return. 2nd page Financial Transactions.
- Edit only if saved as draft. Otherwise convert to draft first.
- Toolbar spelling on p03: `Covert to Draft`.
- Information: `Selected Purchase Return will be delete when convert to draft.` `Do you want to delete this Purchase Return ?` Yes / No.
- Information: `Purchase Return successfully deleted and converted to draft.` OK.
- Edit Purchase Return. Purchase Return Details. Save. Recheck Financial Transactions.
- unread: none

## D402 How to edit sales tax, purchase tax and sales price of an existing item in bulk
- pages looked: 2/2
- topics: ITEMS, TAX, EXCEL
- CUSTOM_FONT text extract. Pages readable.
- Set-Up → Items. Export Item List to Excel.
- Edit `SALESTAXNAME` and `PURCHASETAXNAME`.
- Of `SALESPRICEBEFORETAX` and `SALESPRICEAFTERTAX` keep one column and blank the other.
- Change `SALESPRICEBEFORETAX` or `SALESPRICEAFTERTAX`.
- Upload Items. Backup warning: Yes to backup, No if already saved. Note: recommended to take backup.
- Select Business Location. OK. Start Import. OK on successful upload. Close Import Data For Items.
- unread: none

## D403 How to edit the name of an offer type
- pages looked: 4/4
- topics: OFFERS
- Default names: Buy X Get Y Free; Discount on Category; Discount on Invoice Amount; Discount on Category Quantity per quantity; Discount on Item; Free Item on Invoice.
- 3rd page Offers. Add New Offer. 3-dot Offer Type. Manage Offer Type.
- Grid Name, Sort Index. Total Records 6. Also listed Shiyana.
- Select offer type. Modify Offer Type. Offer Type, Sort Index, Change Photo, Remove Photo. OK / Cancel.
- New name shows on Manage Offer Type. Continue creating the offer.
- unread: none

## D404 How to edit the offer given for a coupon
- pages looked: 3/3
- topics: COUPONS
- 5th page Coupon. Edit Coupon.
- Update coupon details: Coupon Name. Offer 3-dot. Description. Use Unlimited Number of Times or Use Fixed Number of Times. Update coupon (F8) / Cancel.
- unread: none

## D405 How to edit the opening stock given for an item
- pages looked: 8/8
- topics: ITEMS, STOCK
- 1st page Item. Edit Item. Edit Opening Stock.
- Grid S No., Quantity, Warehouse(s). Total Opening Stock Quantity.
- Change Transaction Date, Quantity, warehouse. OK (F8) / Cancel.
- Edit Item Update (F8) to save the changes.
- unread: none

## D406 How to edit the sales tax of an item while making a sales invoice
- pages looked: 7/7
- topics: TAX, BILLING
- Edit applies only to the current invoice. Actual tax definition is not changed.
- Show Tax Details. Edit Tax. Edit Tax Definition.
- Fields: Code, Name, Tax Name, Base Price, Tax Percent, Tax Amount, New Sales Price. OK / Cancel.
- Help Text: `Any changes in the tax definition of the selected invoice item, will be applicable only for selected invoice item, and it will not make any change in actual tax definition.`
- Example: Tax Percent 11. Tax Amount 93.22. New Sales Price 940.68.
- Pay Now. Re-add same item: tax unchanged because edit applied only to that invoice item.
- p07 shows tax columns after re-add: Tax Name IGST@18, Tax Percent 18.00.
- unread: none

## D407 How to Empty My Cash Register
- pages looked: 3/3
- topics: CASH_REGISTER, CASH_TRANSFER
- 2nd page Set-Up Transfer Cash. Cash Transfer Manager. Add Cash Transfer.
- Add New Cash Transfer. Select From Cash Register and To Cash Register. Check Empty Cash Register. Select Adjustment Cash Register.
- Cash Details: enter Cash Amount. Rest shown as Missing Cash Amount and transferred to the selected adjustment cash drawer.
- Card Details: Approval Number, Date, Amount. Check slips to transfer to To Cash Register. Unchecked slips shown as Missing Card Amount and transferred to Adjustment Cash Register.
- Food Coupon Details: enter Submitted Food Coupon Amount. Rest shown as Missing Food Coupon Amount and transferred to the selected adjustment cash drawer.
- Cheque Details: check cheques to transfer to To Cash Register. Rest displayed as Missing Cheque Amount. Those cheques marked Lost in Manage Cheques.
- Save. Also Save & Print (F5) / Save (F8) / Cancel on the dialog.
- unread: none

## D408 How to End Cash Register in HDPOS Smart
- pages looked: 2/2
- topics: CASH_REGISTER
- Master Cash Register is required to Start and End Cash Register. Tutorial link not downloaded.
- Toolbar End Cash Register.
- End Cash Register: Cash Amount, Select Denomination, Note, Pick Message. Save / Cancel.
- Denomination list on filled dialog: 200(1); 100(1); 50(2); 20(2); 10(10); 5(10).
- Success Information: `Cash Register Closed Successfully.` OK.
- Cash Transfer document is created with the description and the total amount submitted. Cash transfers to the Master Cash Register configured for the business location.
- unread: none

## D409 How to Enter Details of free Items Received from Suppliers
- pages looked: 5/5
- topics: GRN, STOCK
- 1st page GRN. Add Advanced GRN.
- Select supplier, warehouse, and the free item. Received Free Qty/ weight column gets the free quantity.
- Note: Received paid qty/ weight column can be left as 0 if no paid quantity is received.
- Save.
- unread: none

## D410 How to enter details of Goods Delivered after invoice is made
- pages looked: 6/6
- topics: BILLING, DELIVERY
- Pay Now checkbox Goods Delivered is checked by default. Uncheck and Save. Invoice saves Delivery Status Not Delivered.
- Sales Invoice Manager. Select Not Delivered invoice. Mark As Delivered.
- Confirm: `Are you sure you want to mark invoice as delivered?` Yes / No.
- Invoice Delivery Details: Employee, Invoice Delivery Date, Receiver's Name, Note, Pick Message. Create (F8) / Cancel.
- Status changes from Not Delivered to Delivered.
- unread: none
