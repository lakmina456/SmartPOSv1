# 11 Window - Add New Cash Transfer

Records: 20. Screenshots: `screenshots/11_Window_Add_New_Cash_Transfer/`.

## Control inventory (what the window contains)

```
button[DISABLED]|push|...
button|push|Empty Cash Register
button|push|
button[DISABLED]|push|...
button|push|Transfer To Cash Register
button[DISABLED]|push|...
button|push|
button[DISABLED]|push|...
button|push|...
button|push|Save && Print (F5)
button|push|Cancel
button|push|Save (F8)
button|push|Pick Message
tile|tile|Select All
tile|tile|Unselect All
tile|tile|Invert Selection
tile|tile|Select All 
tile|tile|Unselect All 
tile|tile|Invert Selection
tile|tile|Show Additional Transaction Detail
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: ... (disabled) | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/001_button_disabled__after.png) |
| 002 | button: Empty Cash Register | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/002_button_Empty_Cash_Register__after.png) |
| 003 | button @1361,186 | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/003_button_1361_186__after.png) |
| 004 | button: ... (disabled) | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/004_button_disabled__after.png) |
| 005 | button: Transfer To Cash Register | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/005_button_Transfer_To_Cash_Register__after.png) |
| 006 | button: ... (disabled) | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/006_button_disabled__after.png) |
| 007 | button @2189,188 | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/007_button_2189_188__after.png) |
| 008 | button: ... (disabled) | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/008_button_disabled__after.png) |
| 009 | button: ... | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/009_button__after.png) |
| 010 | button: Save && Print (F5) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](11_Window_Add_New_Cash_Transfer/010_button_Save_Print_F5_NOT_CLICKED_persists_destructive__after.png) |
| 011 | button: Save (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](11_Window_Add_New_Cash_Transfer/011_button_Save_F8_NOT_CLICKED_persists_destructive__after.png) |
| 012 | button: Pick Message | Opens **Manage Document Note**: Window.8:'toolStrip1'; [Search]; [!]; [->]; EDIT; Total Records : 0; [OK]; [Close] | ![](11_Window_Add_New_Cash_Transfer/012_button_Pick_Message__Manage_Document_Note.png) |
| 013 | tile: Select All | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/013_tile_Select_All__after.png) |
| 014 | tile: Unselect All | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/014_tile_Unselect_All__after.png) |
| 015 | tile: Invert Selection | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/015_tile_Invert_Selection__after.png) |
| 016 | tile: Select All | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/016_tile_Select_All__after.png) |
| 017 | tile: Unselect All | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/017_tile_Unselect_All__after.png) |
| 018 | tile: Invert Selection | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/018_tile_Invert_Selection__after.png) |
| 019 | tile: Show Additional Transaction Detail | Opens **Credit Card Transaction Detail**: Billing Reference Number :; STATIC; Merchnat Address :; STATIC; Approval Code :; STATIC; Merchnat City :; STATIC; Host Response :; STATIC; Plutus Version :; STATIC; Card Number :; STATIC | ![](11_Window_Add_New_Cash_Transfer/019_tile_Show_Additional_Transaction_Detail__Credit_Card_Transaction_Detail.png) |
| 020 | button: Cancel | No window opened, nothing visible changed. | ![](11_Window_Add_New_Cash_Transfer/020_button_Cancel__after.png) |