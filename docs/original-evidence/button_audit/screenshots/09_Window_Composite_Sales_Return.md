# 09 Window - Composite Sales Return

Records: 32. Screenshots: `screenshots/09_Window_Composite_Sales_Return/`.

## Control inventory (what the window contains)

```
button|push|Cancel
button|push|...
button|push|Accept (F8)
button|push|Pick Message
button|push|Accept && Print (F5)
button|push|Change Price F3
button[DISABLED]|push|Sales Tax Detail
button|push|View Sales Invoice
button|push|Show/Hide Taxes F11
button|push|Change Quantity F2
button|push|Remove Item F4
button[DISABLED]|push|Send SMS
button|push|Send email
button|push|
button|push|&Issue StoreCredit
button|push|&Return Cash
button[DISABLED]|push|Issue &GiftCard
button[DISABLED]|push|Issue &Cheque
button[DISABLED]|push|&BankTransfer
button[DISABLED]|push|Save &Advance Amount
button[DISABLED]|push|...
button[DISABLED]|push|...
button[DISABLED]|push|...
button|push|By Item Name
button|push|...
button|push|...
button[DISABLED]|push|Add All Items from Invoice
button|push|Allow to Return Without Invoice
button|push|...
button|push|...
tile|tile|Edit Sales Return Tax
tile|tile|Change Sales Return Tax
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: ... | Opens **Select Employee**: [Search]; [!]; [->]; EDIT; SCROLLBAR; Total Records : 2; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return/001_button__Select_Employee.png) |
| 002 | button: Accept (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/002_button_Accept_F8_NOT_CLICKED_persists_destructive__after.png) |
| 003 | button: Pick Message | Opens **Manage Document Note**: Window.8:'toolStrip1'; [Search]; [!]; [->]; EDIT; Total Records : 0; [OK]; [Close] | ![](09_Window_Composite_Sales_Return/003_button_Pick_Message__Manage_Document_Note.png) |
| 004 | button: Accept && Print (F5) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/004_button_Accept_Print_F5_NOT_CLICKED_persists_destructive__after.png) |
| 005 | button: Change Price F3 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/005_button_Change_Price_F3_NOT_CLICKED_persists_destructive__after.png) |
| 006 | button: Sales Tax Detail (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/006_button_Sales_Tax_Detail_disabled__after.png) |
| 007 | button: View Sales Invoice | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/007_button_View_Sales_Invoice__after.png) |
| 008 | button: Show/Hide Taxes F11 | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/008_button_Show_Hide_Taxes_F11__after.png) |
| 009 | button: Change Quantity F2 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/009_button_Change_Quantity_F2_NOT_CLICKED_persists_destructive__after.png) |
| 010 | button: Remove Item F4 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/010_button_Remove_Item_F4_NOT_CLICKED_persists_destructive__after.png) |
| 011 | button: Send SMS (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/011_button_Send_SMS_disabled__after.png) |
| 012 | button: Send email (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return/012_button_Send_email_NOT_CLICKED_persists_destructive__after.png) |
| 013 | button @1427,222 | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/013_button_1427_222__after.png) |
| 014 | button: &Issue StoreCredit | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/014_button_Issue_StoreCredit__after.png) |
| 015 | button: &Return Cash | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/015_button_Return_Cash__after.png) |
| 016 | button: Issue &GiftCard (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/016_button_Issue_GiftCard_disabled__after.png) |
| 017 | button: Issue &Cheque (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/017_button_Issue_Cheque_disabled__after.png) |
| 018 | button: &BankTransfer (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/018_button_BankTransfer_disabled__after.png) |
| 019 | button: Save &Advance Amount (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/019_button_Save_Advance_Amount_disabled__after.png) |
| 020 | button: ... (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/020_button_disabled__after.png) |
| 021 | button: ... (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/021_button_disabled__after.png) |
| 022 | button: ... (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/022_button_disabled__after.png) |
| 023 | button: By Item Name | Opens **Select Item By Name**: EDIT; &Barcode :; EDIT; [...]; Item &Name :; EDIT; [...]; &SearchCode :; field=100; days; Show Sales Invoice List Made In Last :; [Search]; [!]; [->] | ![](09_Window_Composite_Sales_Return/023_button_By_Item_Name__Select_Item_By_Name.png) |
| 024 | button: ... | Opens **Sales Invoice Manager**: [Apply Date]; From Date :; To Date :; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Next Page; Showing "11" Records; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return/024_button__Sales_Invoice_Manager.png) |
| 025 | button: ... | Opens **Sales Invoice Manager**: [Apply Date]; From Date :; To Date :; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Next Page; Showing "11" Records; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return/025_button__Sales_Invoice_Manager.png) |
| 026 | button: Add All Items from Invoice (disabled) | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/026_button_Add_All_Items_from_Invoice_disabled__after.png) |
| 027 | button: Allow to Return Without Invoice | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/027_button_Allow_to_Return_Without_Invoice__after.png) |
| 028 | button: ... | Opens **Select Warehouse**: [Search]; [!]; [->]; EDIT; Total Records : 3; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return/028_button__Select_Warehouse.png) |
| 029 | button: ... | Opens **Customer Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; Customer Group; [Show Images]; [Show All]; field=0[disabled]; [Show Only Customer With Pending Payment]; Days; [Show Inactive]; [Also Show InActive]; [Show Active]; [Search]; [!] | ![](09_Window_Composite_Sales_Return/029_button__Customer_Manager.png) |
| 030 | tile: Edit Sales Return Tax | Opens **Information**: Please select the Item to show the tax details.; [OK] | ![](09_Window_Composite_Sales_Return/030_tile_Edit_Sales_Return_Tax__Information.png) |
| 031 | tile: Change Sales Return Tax | Opens **Tax Manager**: Window.8:'toolStrip1'; BUTTON; [Search]; [!]; [->]; EDIT; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return/031_tile_Change_Sales_Return_Tax__Tax_Manager.png) |
| 032 | button: Cancel | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return/032_button_Cancel__after.png) |