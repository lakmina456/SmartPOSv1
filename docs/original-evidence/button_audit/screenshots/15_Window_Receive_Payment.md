# 15 Window - Receive Payment

Records: 18. Screenshots: `screenshots/15_Window_Receive_Payment/`.

## Control inventory (what the window contains)

```
button|push|Pick Message
button[DISABLED]|push|
button[DISABLED]|push|
button|push|Save && Print (F5)
button|push|Save (F8)
button|push|Cancel
button|push|
button[DISABLED]|push|...
button[DISABLED]|push|Show Customer Pending Cheque
button[DISABLED]|push|Send SMS to Customer
button[DISABLED]|push|
button|push|...
button|push|Send email to Customer
tile|tile|Show Penalty Calculation
tile|tile|View Sales Invoice
tile|tile|Select All Invoice
tile|tile|Unselect All Invoice
tile|tile|Invert Invoice Selection
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Pick Message | Opens **Manage Document Note**: Window.8:'toolStrip1'; [Search]; [!]; [->]; EDIT; Total Records : 0; [OK]; [Close] | ![](15_Window_Receive_Payment/001_button_Pick_Message__Manage_Document_Note.png) |
| 002 | button @1389,802 (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/002_button_1389_802_disabled__after.png) |
| 003 | button @837,628 (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/003_button_837_628_disabled__after.png) |
| 004 | button: Save && Print (F5) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](15_Window_Receive_Payment/004_button_Save_Print_F5_NOT_CLICKED_persists_destructive__after.png) |
| 005 | button: Save (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](15_Window_Receive_Payment/005_button_Save_F8_NOT_CLICKED_persists_destructive__after.png) |
| 006 | button @1392,199 | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/006_button_1392_199__after.png) |
| 007 | button: ... (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/007_button_disabled__after.png) |
| 008 | button: Show Customer Pending Cheque (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/008_button_Show_Customer_Pending_Cheque_disabled__after.png) |
| 009 | button: Send SMS to Customer (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/009_button_Send_SMS_to_Customer_disabled__after.png) |
| 010 | button @663,303 (disabled) | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/010_button_663_303_disabled__after.png) |
| 011 | button: ... | Opens **Customer Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; Collections; [Show Images]; field=0[disabled]; [Show Only Customer With Pending Payment]; Days; [Search]; [!]; [->]; EDIT; [Show Inactive]; [Also Show InActive] | ![](15_Window_Receive_Payment/011_button__Customer_Manager.png) |
| 012 | button: Send email to Customer (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](15_Window_Receive_Payment/012_button_Send_email_to_Customer_NOT_CLICKED_persists_destructive__after.png) |
| 013 | tile: Show Penalty Calculation | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/013_tile_Show_Penalty_Calculation__after.png) |
| 014 | tile: View Sales Invoice | Opens **Information**: There is no Invoice in the grid.; [OK] | ![](15_Window_Receive_Payment/014_tile_View_Sales_Invoice__Information.png) |
| 015 | tile: Select All Invoice | Opens **Information**: There is no Invoice in the grid.; [OK] | ![](15_Window_Receive_Payment/015_tile_Select_All_Invoice__Information.png) |
| 016 | tile: Unselect All Invoice | Opens **Information**: There is no Invoice in grid.; [OK] | ![](15_Window_Receive_Payment/016_tile_Unselect_All_Invoice__Information.png) |
| 017 | tile: Invert Invoice Selection | Opens **Information**: There is no Invoice in the grid.; [OK] | ![](15_Window_Receive_Payment/017_tile_Invert_Invoice_Selection__Information.png) |
| 018 | button: Cancel | No window opened, nothing visible changed. | ![](15_Window_Receive_Payment/018_button_Cancel__after.png) |