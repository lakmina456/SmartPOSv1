# 13 Window - Sales Invoice Manager > Missing Sales Invoice Numbers

Records: 9. Screenshots: `screenshots/13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|Close
button|push|Load Missing Numbers
tile|tile|Show Previous- Next Invoice
tile|tile|Shift Numbers To Fill Selected Number
tile|tile|Shift Numbers To Fill All Numbers
tile|tile|Make Invoice
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/003_button_Search__after.png) |
| 004 | button: Load Missing Numbers | Opens **Information**: Missing numbers not found.; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/004_button_Load_Missing_Numbers__Information.png) |
| 005 | tile: Show Previous- Next Invoice | Opens **Information**: Please select document number to get next previous Invoices.; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/005_tile_Show_Previous_Next_Invoice__Information.png) |
| 006 | tile: Shift Numbers To Fill Selected Number | Opens **Information**: There is no missing number.; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/006_tile_Shift_Numbers_To_Fill_Selected_Number__Information.png) |
| 007 | tile: Shift Numbers To Fill All Numbers | Opens **Information**: There is no missing number.; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/007_tile_Shift_Numbers_To_Fill_All_Numbers__Information.png) |
| 008 | tile: Make Invoice | Opens **Information**: There is no missing number.; [OK] | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/008_tile_Make_Invoice__Information.png) |
| 009 | button: Close | No window opened, nothing visible changed. | ![](13_Window_Sales_Invoice_Manager_Missing_Sales_Invoice_Numbers/009_button_Close__after.png) |