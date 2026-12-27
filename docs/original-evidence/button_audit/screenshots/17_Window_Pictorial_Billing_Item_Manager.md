# 17 Window - Pictorial Billing > Item Manager

Records: 8. Screenshots: `screenshots/17_Window_Pictorial_Billing_Item_Manager/`.

## Control inventory (what the window contains)

```
button|push|Show Images
button|push|->
button|push|!
button|push|Search
button|push|OK (F8)
button|push|Cancel
tile|tile|tsbShowHierarchyFilter
tile|tile|Show Filters
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Show Images | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Item_Manager/001_button_Show_Images__after.png) |
| 002 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](17_Window_Pictorial_Billing_Item_Manager/002_button__Save_As.png) |
| 003 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](17_Window_Pictorial_Billing_Item_Manager/003_button__Advanced_Search.png) |
| 004 | button: Search | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Item_Manager/004_button_Search__after.png) |
| 005 | button: OK (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing_Item_Manager/005_button_OK_F8_NOT_CLICKED_persists_destructive__after.png) |
| 006 | tile: tsbShowHierarchyFilter | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Item_Manager/006_tile_tsbShowHierarchyFilter__after.png) |
| 007 | tile: Show Filters | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Item_Manager/007_tile_Show_Filters__after.png) |
| 008 | button: Cancel | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing_Item_Manager/008_button_Cancel__after.png) |