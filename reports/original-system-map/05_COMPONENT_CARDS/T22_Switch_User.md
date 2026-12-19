# 22 Switch User

- **Id:** T22
- **Parent:** Main billing
- **Source note:** `behaviour_map/22_Switch_User/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 22 Switch User

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Switch User**  
Primary window: **Confirm?**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=False|Cx=732|Cy=23
OPENED|Confirm?
CLICK|&No|OPENS|HDPOS Smart V2|MSG|0.00 || Quantity Total : || 0 || Total : || Discount Amount  : || 0.00 || &Customer : || &Sales Executive : || Alt+T || Date :
FINAL|HDPOS Smart V2
CONFIRM_MSG|Are you sure, you want to switch the user ?
```

## Open inventory (if captured)

```
WINDOW=Confirm?
CTRL|Window.8||en=en|L=796|T=531|W=328|H=35|
CTRL|BUTTON|push|en=en|L=963|T=534|W=64|H=23|&No
CTRL|BUTTON|push|en=en|L=894|T=534|W=64|H=23|&Yes
CTRL|Window.8||en=en|L=796|T=488|W=328|H=43|
CTRL|Window.8||en=en|L=838|T=488|W=286|H=43|
CTRL|STATIC||en=en|L=843|T=497|W=256|H=13|Are you sure, you want to switch the user ?
CTRL|Window.8||en=en|L=796|T=488|W=42|H=43|
```

## Summary (verified)

Opens **Confirm?** with body: `Are you sure, you want to switch the user ?` · **&Yes** / **&No**.

**No** returns to main. **Yes not clicked** (would leave current session / login).

## Notes

- Maximize main before clicking this tile; MSAA click coords can be wrong if window not maximized.

## DEEP (2026-12-13 Wave 2)

Confirm body and title already match. SmartPOS: `Confirm?` + `Are you sure, you want to switch the user ?`; **No** returns to billing; **Yes** → status "Switch User is not built yet" (login screen deferred). `DialogService.Confirm` now defaults focus to **No** (parity with MessageWindow.Confirm).

