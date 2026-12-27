# 17 Window - Pictorial Billing

Records: 22. Screenshots: `screenshots/17_Window_Pictorial_Billing/`.

## Control inventory (what the window contains)

```
button|push|Search
button|push|...
button|push|...
button|push|...
button|push|Cancel Invoice F10
button|push|Change Price F3
button|push|Pick Held Invoice F7
button|push|Hold Invoice F6
button|push|Remove Item F4
button|push|Change Quantity F2
button|push|Keep this window open for next bill
button|push|
button|push|Save && Print Estimate (Alt F11)
button|push|Estimate (F11)
button|push|Pay Now (F8)
button|push|Express Pay (F5)
tile|tile|tsbShowHierarchyFilter
tile|tile|Show Categories by level
tile|tile|Sales Invoice
tile|tile|Invoice Estimate
tile|tile|Print Invoice As Token
tile|tile|Sales Return
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Search | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing/001_button_Search__after.png) |
| 002 | button: ... | Opens **Item Manager**: Window.8:'toolStrip1'; [Show Images]; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Next Page; Showing "20" Records; [OK (F8)]; [Cancel] | ![](17_Window_Pictorial_Billing/002_button__Item_Manager.png) |
| 003 | button: ... | Opens **Customer Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; Collections; [Show Images]; field=0[disabled]; [Show Only Customer With Pending Payment]; Days; [Search]; [!]; [->]; EDIT; [Show Inactive]; [Also Show InActive] | ![](17_Window_Pictorial_Billing/003_button__Customer_Manager.png) |
| 004 | button: ... | Opens **Employee Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; BUTTON:'Show Active Employees only'[disabled]; BUTTON:'Show Inactive Employees only'[disabled]; BUTTON:'Show All'[disabled]; [Show Images]; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Total Records : 2 | ![](17_Window_Pictorial_Billing/004_button__Employee_Manager.png) |
| 005 | button: Change Price F3 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/005_button_Change_Price_F3_NOT_CLICKED_persists_destructive__after.png) |
| 006 | button: Pick Held Invoice F7 | Opens **Error**: There are no held invoices.; [OK] | ![](17_Window_Pictorial_Billing/006_button_Pick_Held_Invoice_F7__Error.png) |
| 007 | button: Hold Invoice F6 | Opens **Information**: There is no invoice in progress.; [OK] | ![](17_Window_Pictorial_Billing/007_button_Hold_Invoice_F6__Information.png) |
| 008 | button: Remove Item F4 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/008_button_Remove_Item_F4_NOT_CLICKED_persists_destructive__after.png) |
| 009 | button: Change Quantity F2 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/009_button_Change_Quantity_F2_NOT_CLICKED_persists_destructive__after.png) |
| 010 | button: Keep this window open for next bill | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing/010_button_Keep_this_window_open_for_next_bill__after.png) |
| 011 | button @1431,179 | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing/011_button_1431_179__after.png) |
| 012 | button: Save && Print Estimate (Alt F11) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/012_button_Save_Print_Estimate_Alt_F11_NOT_CLICKED_persists_destructive__after.png) |
| 013 | button: Estimate (F11) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/013_button_Estimate_F11_NOT_CLICKED_persists_destructive__after.png) |
| 014 | button: Pay Now (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/014_button_Pay_Now_F8_NOT_CLICKED_persists_destructive__after.png) |
| 015 | button: Express Pay (F5) | Opens **Information**: Invoice amount is zero.; [OK] | ![](17_Window_Pictorial_Billing/015_button_Express_Pay_F5__Information.png) |
| 016 | tile: tsbShowHierarchyFilter | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing/016_tile_tsbShowHierarchyFilter__after.png) |
| 017 | tile: Show Categories by level | No window opened, nothing visible changed. | ![](17_Window_Pictorial_Billing/017_tile_Show_Categories_by_level__after.png) |
| 018 | tile: Sales Invoice | Opens **Sales Invoice Manager**: Window.8:'toolStrip1'; BUTTON; [Apply Date]; From Date :; To Date :; Show Invoices Only :; [Cleared]; [Pending]; [Delivered]; [Not Delivered]; [Web Order]; [Search]; [!]; [->] | ![](17_Window_Pictorial_Billing/018_tile_Sales_Invoice__Sales_Invoice_Manager.png) |
| 019 | tile: Invoice Estimate (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/019_tile_Invoice_Estimate_NOT_CLICKED_persists_destructive__after.png) |
| 020 | tile: Print Invoice As Token (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/020_tile_Print_Invoice_As_Token_NOT_CLICKED_persists_destructive__after.png) |
| 021 | tile: Sales Return | Opens **Sales Return Manager**: Window.8:'toolStrip1'; BUTTON; BUTTON; [Search]; [!]; [->]; EDIT; [Show In Date Range]; From Date :; To Date :; SCROLLBAR; Total Records : 4 | ![](17_Window_Pictorial_Billing/021_tile_Sales_Return__Sales_Return_Manager.png) |
| 022 | button: Cancel Invoice F10 (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](17_Window_Pictorial_Billing/022_button_Cancel_Invoice_F10_NOT_CLICKED_persists_destructive__after.png) |