# 09 Window - Composite Sales Return > Tax Manager

Records: 8. Screenshots: `screenshots/09_Window_Composite_Sales_Return_Tax_Manager/`.

## Control inventory (what the window contains)

```
button|push|->
button|push|!
button|push|Search
button|push|
button|push|OK
button|push|Cancel
tile|tile|Add Advance Tax Structure
tile|tile|toolStripButton1
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: -> | Opens **Save As**: ReBarWindow32; SearchEditBoxWrapperClass; ToolbarWindow32:'Address: C:\ProgramData\HDPOSsmartV2.SA'; ToolbarWindow32:'Address band'; ToolbarWindow32:'Navigation buttons'; ToolbarWindow32:'Up band'; ComboBox:'DataExport.xlsx'; field=DataExport.xlsx; ComboBox:'Excel Workbook(*.xlsx)'; [Save]; [Cancel]; ToolbarWindow32; ScrollBar | ![](09_Window_Composite_Sales_Return_Tax_Manager/001_button__Save_As.png) |
| 002 | button: ! | Opens **Advanced Search**: [Do Not Apply Number Formatting]; [OR]; ( Search text could be present in ANY of the selected columns ); [AND]; ( Search text MUST be present in ALL selected columns ); [OR Comma separated values in search box]; ( Any of the comma separated text may be present in the row ); COMBOBOX:'Contains'; Comparison Operator :; Columns to Search :; LISTBOX; Select All; Clear All; [OK] | ![](09_Window_Composite_Sales_Return_Tax_Manager/002_button__Advanced_Search.png) |
| 003 | button: Search | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Tax_Manager/003_button_Search__after.png) |
| 004 | button @1358,257 | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Tax_Manager/004_button_1358_257__after.png) |
| 005 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](09_Window_Composite_Sales_Return_Tax_Manager/005_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 006 | tile: Add Advance Tax Structure | Opens **Add Tax Structure Detail**: EDIT; Tax Structure Name :; RichEdit20W; Description :; [Show Advanced Options]; [Allow Price Range for Tax Definition]; [Allow Flat Tax Value]; Window.8:'toolStrip1'; [Save(F8)]; [Cancel] | ![](09_Window_Composite_Sales_Return_Tax_Manager/006_tile_Add_Advance_Tax_Structure__Add_Tax_Structure_Detail.png) |
| 007 | tile: toolStripButton1 | Opens **View Tax Definition**: BUTTON; field=CGST@2.5[disabled]; &Tax Name :; field=2.5[disabled]; Tax &Value :; %; [Close] | ![](09_Window_Composite_Sales_Return_Tax_Manager/007_tile_toolStripButton1__View_Tax_Definition.png) |
| 008 | button: Cancel | No window opened, nothing visible changed. | ![](09_Window_Composite_Sales_Return_Tax_Manager/008_button_Cancel__after.png) |