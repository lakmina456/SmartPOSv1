# 17 Window - Pictorial Billing > Employee Manager

Records: 15. Screenshots: `screenshots/17_Window_Pictorial_Billing_Employee_Manager/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|Show Images
button[DISABLED]|push|Show All
button[DISABLED]|push|Show Inactive Employees only
button[DISABLED]|push|Show Active Employees only
button|push|
button|push|OK
button|push|Cancel
tile|tile|Show Filters
tile|tile|Delete Employee
tile|tile|Export Employees
tile|tile|Send SMS
tile|tile|Send Email
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](17_Window_Pictorial_Billing_Employee_Manager/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](17_Window_Pictorial_Billing_Employee_Manager/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/003_button_Search__after.png) |
| 004 | button: Show Images | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/004_button_Show_Images__after.png) |
| 005 | button: Show All (disabled) | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/005_button_Show_All_disabled__after.png) |
| 006 | button: Show Inactive Employees only (disabled) | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/006_button_Show_Inactive_Employees_only_disabled__after.png) |
| 007 | button: Show Active Employees only (disabled) | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/007_button_Show_Active_Employees_only_disabled__after.png) |
| 008 | button @1368,281 | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/008_button_1368_281__after.png) |
| 009 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Employee_Manager/009_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 010 | tile: Show Filters | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/010_tile_Show_Filters__after.png) |
| 011 | tile: Delete Employee (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Employee_Manager/011_tile_Delete_Employee_NOT_CLICKED_persists_destructive__after.png) |
| 012 | tile: Export Employees | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'Employee List.xlsx'; field=Employee List.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](17_Window_Pictorial_Billing_Employee_Manager/012_tile_Export_Employees__Save_As.png) |
| 013 | tile: Send SMS (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Employee_Manager/013_tile_Send_SMS_NOT_CLICKED_persists_destructive__after.png) |
| 014 | tile: Send Email (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Employee_Manager/014_tile_Send_Email_NOT_CLICKED_persists_destructive__after.png) |
| 015 | button: Cancel | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Employee_Manager/015_button_Cancel__after.png) |