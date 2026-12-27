# 12 Window - Change Cash Register

Records: 4. Screenshots: `screenshots/12_Window_Change_Cash_Register/`.

## Control inventory (what the window contains)

```
button|push|Cancel
button|push|OK
button|push|...
button[DISABLED]|push|...
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: OK (NOT CLICKED: persists/destructive) | Not clicked (it saves or deletes data in the original). See the notes in the investigation report. | ![](12_Window_Change_Cash_Register/001_button_OK_NOT_CLICKED_persists_destructive__after.png) |
| 002 | button: ... | Opens **Manage Cash Register**: Window.8:'toolStrip1'; Window.8:'Manage Cash Register'; [Search]; [!]; [->]; EDIT; [Show General Cash Register]; [Show Adjusted Cash Register]; [Show All]; SCROLLBAR; Total Records : 2; [OK]; [Cancel] | ![](12_Window_Change_Cash_Register/002_button__Manage_Cash_Register.png) |
| 003 | button: ... (disabled) | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register/003_button_disabled__after.png) |
| 004 | button: Cancel | No window opened, nothing visible changed. | ![](12_Window_Change_Cash_Register/004_button_Cancel__after.png) |