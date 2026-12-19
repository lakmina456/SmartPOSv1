# cbatch_36 visual findings

Investigation only. Every page image for D517 through D519 was opened. Small screenshot figures were re-checked on cropped page images. Live original and SmartPOS were not opened.

## D517 How to manage TCS on Sale of Goods in HDPOS smart
- pages looked: 6/6
- contacts: 2
- topics: TCS, TAX_STRUCTURE, CURRENCY, GST
- Title: How to manage TCS on Sale of Goods in HDPOS smart?
- The central govt of India has introduced a new provision of TCS on Sale of Goods. As per the Finance Act 2020, TCS is required to be collected on transactions of goods.
- A seller is liable to collect tax on the sale of goods only if the turnover in the previous financial year exceeds 10 crores. For example, for the current financial year 2020-21, turnover for the FY 2019-20 needs to be checked.
- The second step is to identify the buyers with whom the seller has transactions of more than Rs. 50 lakhs in the previous year. If the buyer has more than 50 lakhs of transactions with the seller then the seller should collect a TCS of 0.075% or 1% of the sale considering the total exceeding 50 lakhs.
- TCS of 0.075% is to be collected from the buyer if the buyer provides a valid PAN or Aadhaar number, in case the buyer fails to provide his valid PAN or Aadhaar number a higher rate of 1% should be applied instead of 0.075%.
- To manage the TCS on Sale of Goods in HDPOS smart, follow the below steps:
- Step 1: Change the Number Format Setting.
- 1) Run HDPOS Smart V2.
- 2) From the main screen, click on Set-Up. Sample Hyper Drive Grocery Store, Site#167, Hyper Drive lane, Sobha Apartment Road, Sarjapur ORR, Bellandur, Bangalore, Karnataka. Invoice # Hyp-I00023, Date 26/10/2020, Login HDAdmin, Cash Register 01 - Manager's Drawer. Window title HDPOS Smart V2. Right button caption on the crop is Hide Offer Details F12. Total 0.00. Arrow points at Set-Up. Footer Hyper Drive Solutions Inc.
- 3) From the 4th page of Set-Up, go to the Settings module and then click on the Currency option. Currency is marked.
- 4) Change the number of decimal places to 3 and click on Apply. Currency Setting: Number Format Number of Decimal Places 3, first format radio selected, Sample 12,34,56,789.000. Unit Price Format Number of Decimal Places in Unit Price blank, Sample 12,34,56,789.000. Quantity Format Number of Decimal Places in Quantity blank, Sample 12,34,56,789.000. Currency Symbol with Normal Font blank, Symbol Position Right selected, Sample 12,34,56,789.000. Currency Symbol with Specialized Font blank, Currency Symbol Font Setting Verdana, 8.25, style=Regular, Change Font, Symbol Position Right, Sample 12,34,56,789.000. Apply, Cancel. Arrow points at Apply.
- 5) You will see a confirmation message, click on Yes. Confirm: Do you want to apply setting on all items ? Yes, No.
- Page 3: You will then get a warning message to take the database backup as this will apply the changes to your Items. Click on Yes to take the backup otherwise click on No to continue without database backup. Warning: This functionality makes bulk changes to your data. We suggest that you backup your database before making bulk changes to your data. Do you want to backup your database now? Yes, No, Cancel.
- 6) The application will then prompt you to restart to apply the settings. Click on Yes. Restart?: Changes to currency settings will not be applied to main invoice screen until you restart the application. Do you want to restart the application now ? Yes, No.
- Step 2: Create Tax Structure with TCS.
- 1) From the POS main screen, click on Set-Up. On the 4th page of Set-Up, go to the Tax Structures module and then click on the Add Tax Structure toolstrip button. Tax Structures Total Records : 6. Rows: In State GST 5%, In State GST 5% will have 2.5% SGST and 2.5% CGST that will applied on basic price., Out State 0, Is Tax Range Applied No. In State GST 12%, 6% SGST and 6% CGST, 0, No. In State GST 18%, 9% SGST and 9% CGST, 0, No. Out State GST 5%, 5% IGST, 1, No. Out State GST 12%, 12% IGST, 1, No. Out State GST 18%, 18% IGST, 1, No. The Add button is marked.
- 2) Enter the Tax Structure Name and add the GST taxes applicable to your business. In the below screenshot, we have considered the GST tax for 5%. Now click on the Add Tax Structure Element toolstrip button to add TCS tax. Add Tax Structure Detail: Tax Structure Name In State GST 5% with TCS 0.075%, Description TCS 0.075% applicable if PAN or Aadhar number is specified, State In State, Tax Type Regular. Show Advanced Options, Allow Price Range for Tax Definition, Allow Flat Tax Value unchecked. Rows A Basic Price After Discount 0.000 -; B CGST@2.5 2.500 A; C SGST@2.5 2.500 A. Save(F8), Cancel.
- 3) From the Add Tax Structure Element Detail window, click on the 3 dotted button. Dialog title Add Tax Structure Element Detail. D =. Select Tax blank, Tax Value blank %, Calculation Base blank. OK (F8), Cancel.
- 4) You will then see the Tax Manager window, click on the Add Tax toolstrip button. Tax Manager Business Locations: Hyper Drive Grocery Store, Document Prefix Hyp. Taxes visible: SGST@9 Default Value 9, SGST@2.5 2.5, CGST@2.5 2.5.
- 5) Give the Tax Name and its value. Click on Add to create the tax. New Tax Definition: Tax Name TCS 0.075%, Tax Value 0.075 %, In State selected, Out State not selected. Add, Cancel.
- 6) From the Tax Manager, select the tax and click on OK. Business Location Hyper Drive Grocery Store, Prefix Hyp, Total Records 1. Taxes Total Records 10: CGST@9 9, SGST@9 9, SGST@2.5 2.5, CGST@2.5 2.5, CGST@6 6, SGST@6 6, IGST@5 5, IGST@12 12, IGST@18 18, TCS 0.075% 0.075 selected. OK, Cancel.
- 7) Once the tax is selected, enter the calculation base as A+B+C which will apply the TCS on the total price inclusive of GST taxes. Click on OK. Add Tax Structure Element Detail: D =, Select Tax TCS 0.075%, Tax Value 0.075 %, Calculation Base A+B+C. OK (F8), Cancel.
- 8) You will then see a total of 3 taxes added to your Tax Structure: CGST 2.5%, SGST 2.5%, and TCS 0.075%. Click on Save. Add Tax Structure Detail name In State GST 5% with TCS 0.075%, description TCS 0.075% applicable if PAN or Aadhar number is specified. Rows Basic Price After Discount 0.000; CGST@2.5 2.500 A; SGST@2.5 2.500 A; TCS 0.075% 0.075 A+B+C. Arrow points at Save(F8).
- 9) You can then repeat the above steps to create a Tax Structure with TCS for 1%. The second screenshot window title is Edit Tax Structure Detail, not Add. Tax Structure Name In State GST 5% with TCS 1%. Description TCS 1% applicable if PAN or Aadhar number is not specified. State In State, Tax Type Regular. Rows Basic Price After Discount 0.000; CGST@2.5 2.500 A; SGST@2.5 2.500 A; TCS 1% 1.000 A+B+C. Update(F8), Cancel.
- The tutorial stops at creating the two tax structures. It does not show assigning the structure to an item or collecting TCS on a sales invoice. The intro uses Aadhaar. The structure descriptions use Aadhar.
- unread: none

## D518 How to manage workflow of customer item
- pages looked: 6/6
- contacts: 2
- topics: CUSTOMER_ITEM, TAILORING, WORKFLOW
- Title: How to manage workflow of customer item?
- To manage workflow of customer item, you need to follow below steps:
- 1. Run HDPOS smart. Click on Set-up button from Main Screen. HD Tailoring & Alternation Shop, Site#167, Hyper Drive lane, 2nd Cross, Sobha Apartment Road, Sarjapur ORR, Bangalore, Karnataka, 560103. Invoice # HD-I00001, Date 15/12/2016, Login HDAdmin, Cash Register 01 - Manager's Drawer. Total 0.00, Discount Included 0.00, Quantity Total 0. A dotted arrow points from Set-Up to a separate Set-Up tile.
- 2. Go to 4th Page, click on Customer Receipt icon. From Manage Customer Receipt screen, select customer of which you want to manage workflow and click on Edit Customer Receipt button.
- Page 2 window title Customer Receipt. From Date 15/12/2016, To Date 15/12/2016, Apply Date unchecked. Rows: HD-CR00003 Kirti Saha C00003 15/12/2016 05:10 PM Received By HDAdmin. HD-CR00002 Rahul Sharma C00002 15/12/2016 05:09 PM HDAdmin. HD-CR00001 Sangita Parida C00001 15/12/2016 04:34 PM HDAdmin, selected. Total Records : 3. The Edit toolbar button is marked. Side tile Customer Rece... is marked.
- 3. In New Customer Receipt window click on Edit Customer Item. The screenshot window title is Edit Customer Receipt, not New Customer Receipt. Select Business Location HD Tailoring & Alternation Shop, Customer Receipt Number HD-CR00001, Date 15/12/2016, Customer Sangita Parida, Show Images unchecked. Row Customer Item Code CI00001, Item Name Dress Material, Quantity 1.00, Shoulder Length 14, Salware or Pant Colour Sky, Chest 32, Waist 28. Note blank. Change Quantity F2, Number of Receipts to Print 1, Update & Print (F5), Update (F8), Cancel. Arrow points at the Edit toolbar button on the selected row.
- The selected manager row is HD-CR00001 Sangita Parida, and the edit screen opens HD-CR00001.
- 4. In Edit Customer Item Details screen, under Work flow section, click on Change Status button to add workflow.
- Page 4 Edit Customer Item Details: Customer Name Sangita Parida, Item Code CI00001, Auto-Generate, Define my own, Name Dress Material, Description Bandhani Dress Material 3 Pieces, Instruction Stich a kruta and salware. Business Location HD Tailoring & Alternation Shop, Godown blank. Notes: Date : 15/12/2016, Creator : HDAdmin, Customer collect after 15 days. WorkFlow tab selected. Quantity 1.00, Status Received. Billable Items rows: Godown HD Tailoring ..., Item code T00003, Item Name Button, Price 50.00; T00002 Cotton 200.00; T00001 Stiching Price 500.00. Total Quantity 3.00, Total Amount 750.00. Update & Print (F5), Update (F8), Cancel. Arrow points at the Change Status icon under WorkFlow.
- 50.00 + 200.00 + 500.00 = 750.00. Instruction spelling is Stich a kruta and salware. Billable item name is Stiching Price.
- 5. Give a new status and click on OK. You can also send an email or SMS to customer regarding the status.
- Page 5 Change Status: Quantity 1, New Status Stiching Done, Comments Stiching is completed. Customer Details: Customer Name Sangita Parida, Customer Email sangita@abc.com, Send email to Customer checked, Customer Mobile Number 9999999999, Send sms to Customer checked. Specify the Template: Hello [CustomerName], Your dress is ready to Pick up. Placeholder list includes [CustomerName], [Status], [LocationMobileNumber], [TelephoneNumber], [Email], [BusinessLocationName], [BusinessLocationAddress1], [BusinessLocationAddress2]. OK, Cancel. Arrow points at OK.
- You can see the new status as shown below. WorkFlow crop: Quantity 1.00, Status Stiching Done.
- 6. Click on Update. Page 6 repeats the same item details and billable totals. WorkFlow Status Stiching Done, Quantity 1.00. Arrow points at Update (F8).
- Note: When you receive customer item then system generated status is received by default. When you make invoice of that customer item then system generated status is delivered by default.
- unread: none

## D519 How to mark a cheque as cleared
- pages looked: 8/8
- contacts: 2
- topics: CHEQUE, RECEIVE_PAYMENT, FINANCIAL_ACCOUNT
- classification: CUSTOM_FONT. Text extract is readable enough for the step sentences. Page images were opened.
- Title: How to mark a cheque as cleared?
- There are 2 places in HDPOS where we can receive a cheque.
- 1. When creating a sales invoice and selecting cheque mode of payment.
- 2. In Receive Payment when customer tries to clear a pending invoice via cheque.
- All cheques received from customer can be viewed in Cheque manager.
- 1. Run HDPOSsmart.
- 2. Click on Setup.
- 3. From the 2nd page of setup select Cheque.
- Page 2 Cheques window: filters Deposited To Bank, Received, Bounced, Returned To Customer, Cleared, Lost all unchecked. Columns Business Location, Customer Name, Cheque Number, Cheque Date, Cheque Status, Cheque Amount, Received Cheque Bank N... Grid empty. Total Records : 0. Cheques tile marked.
- To record clearance of cheque from bank follow the below steps:
- 1. Select the cheque and click on 'Mark as cleared' option from the tool strip.
- Page 3 Total Records : 4. Selected row Hyper Drive Mobile Store, Vaibhav Jain, Cheque Number 874554, Cheque Date 14/06/2019, Deposited To Bank, Cheque Amount 52,900.00, SBI. Next row Reshma Mirza, 874554, 14/06/2019, Deposited To Bank, 20,490.00, SBI. Vipin Jose, 874554, 31/03/2016, Cleared, 42,900.00, SBI. Reshma Mirza, 65894512, 31/03/2016, Cleared, 20,490.00, HDFC. Arrow points at a toolbar icon. Filters remain unchecked.
- Note: Only cheque with status 'Deposited to Bank' can be marked as cleared.
- 2. Selecting this option will bring up the Pending Invoice Detail screen where you can see details of the selected cheque like the cheque issue date time, the date of which it was deposited to the bank.
- Page 4 Pending Invoice Detail: Customer Name Vaibhav Jain, Customer EMail vaibhavjain@xyz.com, Send EMail to Customer unchecked, Other Pending Amount 0.00, Customer Mobile 9000000019, Send SMS to Customer unchecked, Clear Other Pending Amount unchecked, Current Payable Amount 0.00. Pending Invoice Details row unchecked: Invoice Number Hyp-I00013, Invoice Date 14/06/2019, Pending Amount 52,900.00, Adjusted Amount 0.00, Adjusted Penalty Amount 0.00, Adjust Balance Adjust. Cheque Details: Business Location Hyper Drive Mobile Store, Cheque Amount 52,900.00, Pending Cheque Amount 52,900.00, Cheque Clearing Date 14/06/2019 06:28 PM. Cheque detail: Created for Sales Invoice Reference Number: Hyp-I00013 on 14/06/2019 06:25 PM. Deposited To Bank on 2019-06-17 11:26:00.000. Pending Invoice Amount 52,900.00, Total Pending Amount 52,900.00, Total Selected Payable Amount 0.00, Remaining Amount After This Payment 0.00. Save & Print (F5), Save (F8), Cancel.
- Cheque Date on the manager is 14/06/2019. Deposit note says Deposited To Bank on 2019-06-17 11:26:00.000. Opening Cheque Clearing Date is 14/06/2019 06:28 PM.
- 3. Select the cheque that you are clearing by selecting the checkbox under 'Select for payment' in 'Pending invoice Details' section.
- Page 5: the Hyp-I00013 row is checked. Adjusted Amount 52,900.00. Pending Cheque Amount 0.00. Total Selected Payable Amount 52,900.00. Cheque Clearing Date still 14/06/2019 06:28 PM. Pending Invoice Amount and Total Pending Amount still 52,900.00. Remaining Amount After This Payment 0.00.
- 4. Select the date on which cheque is cleared and click on Save.
- Page 6 crop: Cheque Clearing Date 17/06/2019 12:00 PM. Pending Cheque Amount 0.00. Cheque Amount 52,900.00. Deposit note still Deposited To Bank on 2019-06-17 11:26:00.000. Arrow points at Save (F8).
- 5. This will mark the cheque as cleared and also change the payment status of the selected invoice as Cleared.
- Page 7: Vaibhav Jain cheque 874554 date 14/06/2019 status Cleared amount 52,900.00 SBI. Reshma Mirza 874554 14/06/2019 still Deposited To Bank 20,490.00 SBI. Vipin Jose 874554 31/03/2016 Cleared 42,900.00 SBI. Reshma Mirza 65894512 31/03/2016 Cleared 20,490.00 HDFC. Total Records : 4.
- Three different customers share cheque number 874554.
- 6. If you check the FA transaction in the 2nd page of Setup you will see a transaction passed in the back end where Customer A/c will receive a Credit and the selected bank where the cheque is deposited will receive a Debit.
- Page 8 Financial Transactions: From 14/06/2019, To 14/06/2019, Apply Time Range unchecked, Show FA Transactions selected, Show FA Transaction Documents and Show Related Transactions unchecked. Visible Cheque rows, all Hyper Drive Mobile Store: Vaibhav Jain[C-C00007] A/c, 17/06/2019 12:00 PM, Credit 52,900.00, Debit 0.00, narration starts Credited based on the clear... cheque with cheque number. 100000005001 (B-State Bank Of India) A/c, 17/06/2019 12:00 PM, Credit 0.00, Debit 52,900.00, narration starts Debited based on the cleare... with cheque number 874554. CGST - Sales A/c 14/06/2019 06:25 PM Credit 4,034.75. SGST - Sales A/c 14/06/2019 06:25 PM Credit 4,034.75. Sales A/c 14/06/2019 06:25 PM Credit 44,830.51. Vaibhav Jain[C-C00007] A/c 14/06/2019 06:25 PM Debit 52,900.00, narration starts Debited based on the Invoic... Hyp-I00013, ChequeNumber: 874554, ChequeDate: 2019-06-14 18. CGST - Sales A/c 14/06/2019 05:49 PM Credit 1,562.80. SGST - Sales A/c 14/06/2019 05:49 PM Credit 1,562.80. Next Page. Showing "16" Records.
- 4,034.75 + 4,034.75 + 44,830.51 = 52,900.01, while the invoice debit is 52,900.00. The clearing credit and bank debit are dated 17/06/2019 12:00 PM, matching the clearing date, and they appear even though the FA date filter is 14/06/2019 to 14/06/2019 and Apply Time Range is unchecked. The step says Customer A/c Credit and bank Debit. The screenshot also shows the earlier invoice debit to the customer account.
- unread: none
