# 16 Window - Change Business Location > Business Location Manager

Records: 6. Screenshots: `screenshots/16_Window_Change_Business_Location_Business_Location_Manager/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|
button[DISABLED]|push|OK
button|push|Cancel
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](16_Window_Change_Business_Location_Business_Location_Manager/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](16_Window_Change_Business_Location_Business_Location_Manager/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location_Business_Location_Manager/003_button_Search__after.png) |
| 004 | button @1287,298 | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location_Business_Location_Manager/004_button_1287_298__after.png) |
| 005 | button: OK (disabled) | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location_Business_Location_Manager/005_button_OK_disabled__after.png) |
| 006 | button: Cancel | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location_Business_Location_Manager/006_button_Cancel__after.png) |