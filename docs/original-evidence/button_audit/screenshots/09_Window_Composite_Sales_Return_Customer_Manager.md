# 09 Window - Composite Sales Return > Customer Manager

Records: 33. Screenshots: `screenshots/09_Window_Composite_Sales_Return_Customer_Manager/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|Show Active
button|push|Also Show InActive
button|push|Show Inactive
button|push|Show Only Customer With Pending Payment
button|push|Show Images
button|push|->
button|push|!
button|push|Search
button|push|Show All
button|push|
button|push|OK
button|push|Cancel
tile|tile|Show Filters
tile|tile|Show Categories List
tile|tile|Show Filter
tile|tile|Show Categories Tree
tile|tile|Show Categories by level
tile|tile|Show Collection List
tile|tile|Bulk Edit
tile|tile|Export Customer
tile|tile|Convert Store Credit To Cash
tile|tile|Send SMS
tile|tile|Send Email
tile|tile|Send SMS To All Customers With Matching Search Condition
tile|tile|Send SMS To Selected Customers With Matching Search Condition
tile|tile|Appointment History
tile|tile|Invoice History
tile|tile|Sales Return History
tile|tile|Item Sales History
tile|tile|Sold Package History
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Customer_Manager/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/003_button_Search__after.png) |
| 004 | button: Show Active | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/004_button_Show_Active__after.png) |
| 005 | button: Also Show InActive | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/005_button_Also_Show_InActive__after.png) |
| 006 | button: Show Inactive | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/006_button_Show_Inactive__after.png) |
| 007 | button: Show Only Customer With Pending Payment | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/007_button_Show_Only_Customer_With_Pending_Payment__after.png) |
| 008 | button: Show Images | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/008_button_Show_Images__after.png) |
| 009 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Customer_Manager/009_button__Save_As.png) |
| 010 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/010_button__Advanced_Search.png) |
| 011 | button: Search | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/011_button_Search__after.png) |
| 012 | button: Show All | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/012_button_Show_All__after.png) |
| 013 | button @1368,327 | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/013_button_1368_327__after.png) |
| 014 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Customer_Manager/014_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 015 | tile: Show Filters | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/015_tile_Show_Filters__after.png) |
| 016 | tile: Show Categories List | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/016_tile_Show_Categories_List__after.png) |
| 017 | tile: Show Filter | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/017_tile_Show_Filter__after.png) |
| 018 | tile: Show Categories Tree | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/018_tile_Show_Categories_Tree__after.png) |
| 019 | tile: Show Categories by level | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/019_tile_Show_Categories_by_level__after.png) |
| 020 | tile: Show Collection List | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/020_tile_Show_Collection_List__after.png) |
| 021 | tile: Bulk Edit | Opens **Information**: Please select a customer to edit.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/021_tile_Bulk_Edit__Information.png) |
| 022 | tile: Export Customer | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'Customer List.xlsx'; field=Customer List.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Customer_Manager/022_tile_Export_Customer__Save_As.png) |
| 023 | tile: Convert Store Credit To Cash | Opens **Information**: Please select customer.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/023_tile_Convert_Store_Credit_To_Cash__Information.png) |
| 024 | tile: Send SMS (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Customer_Manager/024_tile_Send_SMS_NOT_CLICKED_persists_destructive__after.png) |
| 025 | tile: Send Email (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Customer_Manager/025_tile_Send_Email_NOT_CLICKED_persists_destructive__after.png) |
| 026 | tile: Send SMS To All Customers With Matching Search Condition (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Customer_Manager/026_tile_Send_SMS_To_All_Customers_With_Matching_Search_Condition_NOT_CLICKED_persists_destructive__after.png) |
| 027 | tile: Send SMS To Selected Customers With Matching Search Condition (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Customer_Manager/027_tile_Send_SMS_To_Selected_Customers_With_Matching_Search_Condition_NOT_CLICKED_persists_destructive__after.png) |
| 028 | tile: Appointment History | Opens **Information**: Please Select 'Customer' to 'Receive Advance Payment'.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/028_tile_Appointment_History__Information.png) |
| 029 | tile: Invoice History | Opens **Information**: Please Select 'Customer' to 'Receive Advance Payment'.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/029_tile_Invoice_History__Information.png) |
| 030 | tile: Sales Return History | Opens **Information**: Please Select 'Customer' to 'Receive Advance Payment'.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/030_tile_Sales_Return_History__Information.png) |
| 031 | tile: Item Sales History | Opens **Information**: Please Select 'Customer' to 'Receive Advance Payment'.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/031_tile_Item_Sales_History__Information.png) |
| 032 | tile: Sold Package History | Opens **Information**: Please Select 'Customer' to 'Receive Advance Payment'.; [OK] | ![](09_Window_Composite_Sales_Return_Customer_Manager/032_tile_Sold_Package_History__Information.png) |
| 033 | button: Cancel | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Customer_Manager/033_button_Cancel__after.png) |