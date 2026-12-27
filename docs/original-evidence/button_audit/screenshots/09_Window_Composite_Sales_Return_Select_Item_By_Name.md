# 09 Window - Composite Sales Return > Select Item By Name

Records: 7. Screenshots: `screenshots/09_Window_Composite_Sales_Return_Select_Item_By_Name/`.

## Control inventory (what the window contains)

```
button|push|OK
button|push|Cancel
button|push|->
button|push|!
button|push|Search
button|push|...
button|push|...
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/001_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 002 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/002_button__Save_As.png) |
| 003 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/003_button__Advanced_Search.png) |
| 004 | button: Search | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/004_button_Search__after.png) |
| 005 | button: ... | Opens **Select Item**: [Search]; [!]; [->]; EDIT; SCROLLBAR; Total Records : 0; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/005_button__Select_Item.png) |
| 006 | button: ... | Opens **Select Item**: [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Next Page; Showing "16" Records; [OK]; [Cancel] | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/006_button__Select_Item.png) |
| 007 | button: Cancel | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Select_Item_By_Name/007_button_Cancel__after.png) |