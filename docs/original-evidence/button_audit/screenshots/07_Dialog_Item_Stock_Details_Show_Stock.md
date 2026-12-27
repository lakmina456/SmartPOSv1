# 07 Dialog - Item Stock Details (Show Stock)

Records: 5. Screenshots: `screenshots/07_Dialog_Item_Stock_Details_Show_Stock/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|Close
button|push|...
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](07_Dialog_Item_Stock_Details_Show_Stock/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](07_Dialog_Item_Stock_Details_Show_Stock/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](07_Dialog_Item_Stock_Details_Show_Stock/003_button_Search__after.png) |
| 004 | button: ... | Opens **Select Item**: [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Next Page; Showing "16" Records; [OK]; [Cancel] | ![](07_Dialog_Item_Stock_Details_Show_Stock/004_button__Select_Item.png) |
| 005 | button: Close | No window opened, nothing visible changed. | ![](07_Dialog_Item_Stock_Details_Show_Stock/005_button_Close__after.png) |