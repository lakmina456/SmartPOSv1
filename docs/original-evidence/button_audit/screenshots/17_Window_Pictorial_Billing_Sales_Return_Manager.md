# 17 Window - Pictorial Billing > Sales Return Manager

Records: 7. Screenshots: `screenshots/17_Window_Pictorial_Billing_Sales_Return_Manager/`.

## Control inventory (what the window contains)

```
button|push|Show In Date Range
button|push|->
button|push|!
button|push|Search
button|push|
button|push|
tile|tile|Delete Sales Return
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Show In Date Range | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/001_button_Show_In_Date_Range__after.png) |
| 002 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/002_button__Save_As.png) |
| 003 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/003_button__Advanced_Search.png) |
| 004 | button: Search | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/004_button_Search__after.png) |
| 005 | button @1321,284 | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/005_button_1321_284__after.png) |
| 006 | button @1319,282 | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/006_button_1319_282__after.png) |
| 007 | tile: Delete Sales Return (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Sales_Return_Manager/007_tile_Delete_Sales_Return_NOT_CLICKED_persists_destructive__after.png) |