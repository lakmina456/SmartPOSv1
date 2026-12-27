# 17 Window - Pictorial Billing > Sales Invoice Manager

Records: 29. Screenshots: `screenshots/17_Window_Pictorial_Billing_Sales_Invoice_Manager/`.

## Control inventory (what the window contains)

```
button|push|Web Order
button|push|Not Delivered
button|push|Delivered
button|push|Pending
button|push|Cleared
button|push|->
button|push|!
button|push|Search
button|push|Apply Date
button|push|
tile|tile|View Invoice
tile|tile|Cancel Invoice
tile[DISABLED]|tile|Mark As Delivered
tile|tile|Mark As Not Delivered
tile|tile|securedToolStripButton1
tile|tile|securedToolStripButton2
tile|tile|Clone Invoice
tile|tile|Delete Invoice
tile|tile|Missing Sales Invoice Numbers
tile|tile|securedToolStripButton1
tile|tile|Complete Export Item
tile|tile|Receive Payment For Selected Customer
tile|tile|Delete Sales Invoice With Matching Condition
tile|tile|Clear Old Shopping Cart
tile|tile|Change Customer
tile|tile|Show Invoice KOTs
tile|tile|Show All KOTs
tile|tile|Mark In Progress Invoice As Held
tile|tile|Download Pdf
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Web Order | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/001_button_Web_Order__after.png) |
| 002 | button: Not Delivered | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/002_button_Not_Delivered__after.png) |
| 003 | button: Delivered | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/003_button_Delivered__after.png) |
| 004 | button: Pending | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/004_button_Pending__after.png) |
| 005 | button: Cleared | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/005_button_Cleared__after.png) |
| 006 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/006_button__Save_As.png) |
| 007 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/007_button__Advanced_Search.png) |
| 008 | button: Search | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/008_button_Search__after.png) |
| 009 | button: Apply Date (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/009_button_Apply_Date_NOT_CLICKED_persists_destructive__after.png) |
| 010 | button @1334,270 | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/010_button_1334_270__after.png) |
| 011 | tile: View Invoice | Opens **Information**: Please Select Record to View; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/011_tile_View_Invoice__Information.png) |
| 012 | tile: Mark As Delivered (disabled) | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/012_tile_Mark_As_Delivered_disabled__after.png) |
| 013 | tile: Mark As Not Delivered | Opens **Information**: Please Select Record to Mark as Not Delivered.; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/013_tile_Mark_As_Not_Delivered__Information.png) |
| 014 | tile: securedToolStripButton1 | Opens **Sales Invoice Manager**: Unhandled exception has occurred in your application. If you click Continue, the application will ignore this error and attempt to continue. If you click Quit, the application will close immediately. Object reference not set to an instance of an object.; [Details]; [Continue]; [Quit] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/014_tile_securedToolStripButton1__Sales_Invoice_Manager.png) |
| 015 | tile: securedToolStripButton2 | Opens **Sales Invoice Manager**: Unhandled exception has occurred in your application. If you click Continue, the application will ignore this error and attempt to continue. If you click Quit, the application will close immediately. Object reference not set to an instance of an object.; [Details]; [Continue]; [Quit] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/015_tile_securedToolStripButton2__Sales_Invoice_Manager.png) |
| 016 | tile: Clone Invoice | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/016_tile_Clone_Invoice__Information.png) |
| 017 | tile: Delete Invoice (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/017_tile_Delete_Invoice_NOT_CLICKED_persists_destructive__after.png) |
| 018 | tile: Missing Sales Invoice Numbers | Opens **Missing Sales Invoice Numbers**: Window.8:'toolStrip1'; COMBOBOX:'Hyp-I'; Prefix :; [Search]; [!]; [->]; EDIT; [Load Missing Numbers]; To :; From :; [Close] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/018_tile_Missing_Sales_Invoice_Numbers__Missing_Sales_Invoice_Numbers.png) |
| 019 | tile: securedToolStripButton1 | Opens **Error**: Please select invoice to export item.; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/019_tile_securedToolStripButton1__Error.png) |
| 020 | tile: Complete Export Item | Opens **Error**: Please select invoice to export item.; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/020_tile_Complete_Export_Item__Error.png) |
| 021 | tile: Receive Payment For Selected Customer | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/021_tile_Receive_Payment_For_Selected_Customer__after.png) |
| 022 | tile: Delete Sales Invoice With Matching Condition (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/022_tile_Delete_Sales_Invoice_With_Matching_Condition_NOT_CLICKED_persists_destructive__after.png) |
| 023 | tile: Clear Old Shopping Cart | Opens **Manage Old Shopping Cart**: Window.8:'toolStrip1'; [Search]; [!]; [->]; EDIT; field=30; Show cart older than; days; SCROLLBAR; Total Records : 0; [Close] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/023_tile_Clear_Old_Shopping_Cart__Manage_Old_Shopping_Cart.png) |
| 024 | tile: Change Customer | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/024_tile_Change_Customer__Information.png) |
| 025 | tile: Show Invoice KOTs | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/025_tile_Show_Invoice_KOTs__Information.png) |
| 026 | tile: Show All KOTs | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/026_tile_Show_All_KOTs__Information.png) |
| 027 | tile: Mark In Progress Invoice As Held | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/027_tile_Mark_In_Progress_Invoice_As_Held__Information.png) |
| 028 | tile: Download Pdf | Opens **Information**: Please Select Invoice to Clone; [OK] | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/028_tile_Download_Pdf__Information.png) |
| 029 | tile: Cancel Invoice (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Sales_Invoice_Manager/029_tile_Cancel_Invoice_NOT_CLICKED_persists_destructive__after.png) |