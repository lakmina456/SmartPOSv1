# 08 Dialog - Pay Now (F8)

Records: 17. Screenshots: `screenshots/08_Dialog_Pay_Now_F8/`.

## Control inventory (what the window contains)

```
button|push|Save Estimate (F12)
button|push|Save && Print Estimate (F11)
button|push|Save Invoice (F8)
button|push|Save && Print Invoice (F5)
button|push|Cancel
button[DISABLED]|push|Send sms to Customer
button|push|...
button|push|...
button|push|Send email to Customer
button|push|
button[DISABLED]|push|
button|push|Pick Message
button|push|
button|push|
button|push|
button|push|
tile[DISABLED]|tile|Edit Item Price Definition
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: Save Estimate (F12) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](08_Dialog_Pay_Now_F8/001_button_Save_Estimate_F12_NOT_CLICKED_persists_destructive__after.png) |
| 002 | button: Save && Print Estimate (F11) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](08_Dialog_Pay_Now_F8/002_button_Save_Print_Estimate_F11_NOT_CLICKED_persists_destructive__after.png) |
| 003 | button: Save Invoice (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](08_Dialog_Pay_Now_F8/003_button_Save_Invoice_F8_NOT_CLICKED_persists_destructive__after.png) |
| 004 | button: Save && Print Invoice (F5) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](08_Dialog_Pay_Now_F8/004_button_Save_Print_Invoice_F5_NOT_CLICKED_persists_destructive__after.png) |
| 005 | button: Send sms to Customer (disabled) | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/005_button_Send_sms_to_Customer_disabled__after.png) |
| 006 | button: ... | Opens **Customer Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; Customer Group; [Show Images]; [Show All]; field=0[disabled]; [Show Only Customer With Pending Payment]; Days; [Show Inactive]; [Also Show InActive]; [Show Active]; [Search]; [!] | ![](08_Dialog_Pay_Now_F8/006_button__Customer_Manager.png) |
| 007 | button: ... | Opens **Employee Manager**: Window.8:'toolStrip1'; BUTTON; Window.8:'toolStrip2'; BUTTON:'Show Active Employees only'[disabled]; BUTTON:'Show Inactive Employees only'[disabled]; BUTTON:'Show All'[disabled]; [Show Images]; [Search]; [!]; [->]; EDIT; SCROLLBAR; SCROLLBAR; Total Records : 2 | ![](08_Dialog_Pay_Now_F8/007_button__Employee_Manager.png) |
| 008 | button: Send email to Customer (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](08_Dialog_Pay_Now_F8/008_button_Send_email_to_Customer_NOT_CLICKED_persists_destructive__after.png) |
| 009 | button @716,770 | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/009_button_716_770__after.png) |
| 010 | button @1407,771 (disabled) | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/010_button_1407_771_disabled__after.png) |
| 011 | button: Pick Message | Opens **Manage Document Note**: Window.8:'toolStrip1'; [Search]; [!]; [->]; EDIT; Total Records : 0; [OK]; [Close] | ![](08_Dialog_Pay_Now_F8/011_button_Pick_Message__Manage_Document_Note.png) |
| 012 | button @575,770 | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/012_button_575_770__after.png) |
| 013 | button @931,607 | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/013_button_931_607__after.png) |
| 014 | button @1393,250 | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/014_button_1393_250__after.png) |
| 015 | button @1410,203 | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/015_button_1410_203__after.png) |
| 016 | tile: Edit Item Price Definition (disabled) | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/016_tile_Edit_Item_Price_Definition_disabled__after.png) |
| 017 | button: Cancel | No window opened, nothing visible changed. | ![](08_Dialog_Pay_Now_F8/017_button_Cancel__after.png) |