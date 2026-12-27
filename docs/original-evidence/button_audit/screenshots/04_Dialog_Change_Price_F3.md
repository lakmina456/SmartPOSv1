# 04 Dialog - Change Price (F3)

Records: 8. Screenshots: `screenshots/04_Dialog_Change_Price_F3/`.

## Control inventory (what the window contains)

```
button|push|
button|push|Apply Change Permanently
button|push|Cancel
button|push|Change (F8)
button|push|
button|push|New &Base Price :
button|push|% &Increase By
button|push|% &Decrease By
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button @712,1097 | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/001_button_712_1097__after.png) |
| 002 | button: Apply Change Permanently (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](04_Dialog_Change_Price_F3/002_button_Apply_Change_Permanently_NOT_CLICKED_persists_destructive__after.png) |
| 003 | button: Change (F8) (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](04_Dialog_Change_Price_F3/003_button_Change_F8_NOT_CLICKED_persists_destructive__after.png) |
| 004 | button @837,522 | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/004_button_837_522__after.png) |
| 005 | button: New &Base Price : | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/005_button_New_Base_Price__after.png) |
| 006 | button: % &Increase By | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/006_button_Increase_By__after.png) |
| 007 | button: % &Decrease By | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/007_button_Decrease_By__after.png) |
| 008 | button: Cancel | No window opened, nothing visible changed. | ![](04_Dialog_Change_Price_F3/008_button_Cancel__after.png) |