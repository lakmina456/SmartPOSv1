# 16 Window - Change Business Location

Records: 4. Screenshots: `screenshots/16_Window_Change_Business_Location/`.

## Control inventory (what the window contains)

```
button|push|Cancel
button[DISABLED]|push|OK
button[DISABLED]|push|...
button|push|...
```

## What happens when each control is clicked

| # | Control | Result | Screenshot |
|---|---|---|---|
| 001 | button: OK (disabled) | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location/001_button_OK_disabled__after.png) |
| 002 | button: ... (disabled) | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location/002_button_disabled__after.png) |
| 003 | button: ... | Opens **Business Location Manager**: Window.8:'toolStrip1'; BUTTON; [Search]; [!]; [->]; EDIT; SCROLLBAR; Total Records : 0; BUTTON:'OK'[disabled]; [Cancel] | ![](16_Window_Change_Business_Location/003_button__Business_Location_Manager.png) |
| 004 | button: Cancel | No window opened, nothing visible changed. | ![](16_Window_Change_Business_Location/004_button_Cancel__after.png) |