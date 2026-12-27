# 09 Window - Composite Sales Return > Manage Document Note

Records: 5. Screenshots: `screenshots/09_Window_Composite_Sales_Return_Manage_Document_Note/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|OK
button|push|Close
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Manage_Document_Note/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](09_Window_Composite_Sales_Return_Manage_Document_Note/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Manage_Document_Note/003_button_Search__after.png) |
| 004 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Manage_Document_Note/004_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 005 | button: Close | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Manage_Document_Note/005_button_Close__after.png) |