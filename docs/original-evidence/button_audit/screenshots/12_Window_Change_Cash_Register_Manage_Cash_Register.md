# 12 Window - Change Cash Register > Manage Cash Register

Records: 23. Screenshots: `screenshots/12_Window_Change_Cash_Register_Manage_Cash_Register/`.

## Control inventory (what the window contains)

```
button|push|Show All
button|push|Show Adjusted Cash Register
button|push|Show General Cash Register
button|push|->
button|push|!
button|push|Search
button|push|Cancel
button|push|OK
tile|tile|Add Cash Register
tile|tile|Edit Cash Register
tile|tile|View Cash Register
tile|tile|Delete Cash Register
tile|tile|Cash Register Amount Details
tile|tile|View Cash Register Transaction
tile|tile|Transfer Cash
tile|tile|Cash Registers Sales invoices
tile|tile|Cash Registers Sales Returns
tile|tile|Cash Registers Estimates
tile|tile|Cash Registers Advance Booking
tile|tile|Cash Register Receive Payment
tile|tile|Cash Register Purchases
tile|tile|Cash Register Purchases Returns
tile|tile|Cash Register Payment To Supplier
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Show All | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/001_button_Show_All__after.png) |
| 002 | button: Show Adjusted Cash Register | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/002_button_Show_Adjusted_Cash_Register__after.png) |
| 003 | button: Show General Cash Register | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/003_button_Show_General_Cash_Register__after.png) |
| 004 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/004_button__Save_As.png) |
| 005 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/005_button__Advanced_Search.png) |
| 006 | button: Search | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/006_button_Search__after.png) |
| 007 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/007_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 008 | tile: Add Cash Register | Opens **Add New Cash Register**: field=Hyper Drive Grocery Store; [...]; Business Location :; EDIT; Cash Register Number :; EDIT; Cash Register Name :; EDIT; Cash Register Prefix :; [Associate Cash Register with this Login]; EDIT[disabled]; BUTTON:'...'[disabled]; For Login :; BUTTON:'Is Main Cash Register'[disabled] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/008_tile_Add_Cash_Register__Add_New_Cash_Register.png) |
| 009 | tile: Edit Cash Register | Opens **Edit Cash Register**: field=Hyper Drive Grocery Store[disabled]; BUTTON:'...'[disabled]; Business Location :; field=01; Cash Register Number :; field=Manager's Drawer; Cash Register Name :; field=MD; Cash Register Prefix :; [Associate Cash Register with this Login]; EDIT[disabled]; BUTTON:'...'[disabled]; For Login :; BUTTON:'Is Main Cash Register'[disabled] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/009_tile_Edit_Cash_Register__Edit_Cash_Register.png) |
| 010 | tile: View Cash Register | Opens **View Cash Register**: field=Hyper Drive Grocery Store; BUTTON:'...'[disabled]; Business Location :; field=01; Cash Register Number :; field=Manager's Drawer; Cash Register Name :; field=MD; Cash Register Prefix :; BUTTON:'Associate Cash Register with this Login'[disabled]; EDIT[disabled]; BUTTON:'...'[disabled]; For Login :; BUTTON:'Is Main Cash Register'[disabled] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/010_tile_View_Cash_Register__View_Cash_Register.png) |
| 011 | tile: Delete Cash Register (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/011_tile_Delete_Cash_Register_NOT_CLICKED_persists_destructive__after.png) |
| 012 | tile: Cash Register Amount Details | Opens **Cash Register Amount Details**: Business Location:; Hyper Drive Grocery Store; Cash Register Number :; 01 - Manager's Drawer; Current Cash :; 87,17,644.45; STATIC; Number of Cheques :; 1; with amount:; 11,775.00; STATIC; Number of credit card slips :; 6,998.76 | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/012_tile_Cash_Register_Amount_Details__Cash_Register_Amount_Details.png) |
| 013 | tile: View Cash Register Transaction | Opens **Cash Register Transaction**: field=Hyper Drive Grocery Store[disabled]; BUTTON:'...'[disabled]; Business Location :; EDIT; [...]; Cr.; Credit Total :; 0.00; Currency Type :; STATIC; EDIT; [...]; field=Manager's Drawer[disabled]; Debit Total : | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/013_tile_View_Cash_Register_Transaction__Cash_Register_Transaction.png) |
| 014 | tile: Transfer Cash | Opens **Add New Cash Transfer**: BUTTON; BUTTON; Cash Transfer Number :; Hyp-TD00003; Date :; 12/12/2026; Select Business Location :; field=Hyper Drive Grocery Store[disabled]; BUTTON:'...'[disabled]; [Empty Cash Register]; EDIT[disabled]; BUTTON:'...'[disabled]; To Bank :; EDIT | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/014_tile_Transfer_Cash__Add_New_Cash_Transfer.png) |
| 015 | tile: Cash Registers Sales invoices | Opens **Sales Invoice Manager**: Window.8:'toolStrip1'; BUTTON; [Apply Date]; From Date :; To Date :; Show Invoices Only :; [Cleared]; [Pending]; [Delivered]; [Not Delivered]; [Web Order]; [Search]; [!]; [->] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/015_tile_Cash_Registers_Sales_invoices__Sales_Invoice_Manager.png) |
| 016 | tile: Cash Registers Sales Returns | Opens **Sales Return Manager**: Window.8:'toolStrip1'; BUTTON; BUTTON; [Search]; [!]; [->]; EDIT; [Show In Date Range]; From Date :; To Date :; SCROLLBAR; Total Records : 2 | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/016_tile_Cash_Registers_Sales_Returns__Sales_Return_Manager.png) |
| 017 | tile: Cash Registers Estimates (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/017_tile_Cash_Registers_Estimates_NOT_CLICKED_persists_destructive__after.png) |
| 018 | tile: Cash Registers Advance Booking | Opens **Advance Booking Manager**: Window.8:'toolStrip1'; [Show In Date Range]; Creation From Date :; Creation To Date :; [Apply Delivery Date]; [On Exact Date]; Show Deliveries of Date :; [Search]; [!]; [->]; EDIT; [Show only Open Booking Documents]; SCROLLBAR; [Close] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/018_tile_Cash_Registers_Advance_Booking__Advance_Booking_Manager.png) |
| 019 | tile: Cash Register Receive Payment | Opens **Receive Payment Manager**: Window.8:'toolStrip1'; BUTTON; [Search]; [!]; [->]; EDIT; [Show In Date Range]; From Date :; To Date :; SCROLLBAR; SCROLLBAR; Total Records : 4; [Cancel] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/019_tile_Cash_Register_Receive_Payment__Receive_Payment_Manager.png) |
| 020 | tile: Cash Register Purchases | Opens **GRN Manager**: Window.8:'toolStrip1'; BUTTON; [Show In Date Range]; From Date :; To Date :; [Show Only Pending]; [Show Only Held]; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Total Records : 6 | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/020_tile_Cash_Register_Purchases__GRN_Manager.png) |
| 021 | tile: Cash Register Purchases Returns | Opens **Purchase Return Manager**: Window.8:'toolStrip1'; BUTTON; [Show Only Draft]; [Search]; [!]; [->]; EDIT; [Show In Date Range]; From Date :; To Date :; SCROLLBAR; Total Records : 2; [Close] | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/021_tile_Cash_Register_Purchases_Returns__Purchase_Return_Manager.png) |
| 022 | tile: Cash Register Payment To Supplier | Opens **Make Payment To Supplier Manager**: Window.8:'toolStrip1'; BUTTON; [Search]; [!]; [->]; EDIT; [Show In Date Range]; From Date :; To Date :; SCROLLBAR; SCROLLBAR; Total Records : 4 | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/022_tile_Cash_Register_Payment_To_Supplier__Make_Payment_To_Supplier_Manager.png) |
| 023 | button: Cancel | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register_Manage_Cash_Register/023_button_Cancel__after.png) |