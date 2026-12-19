# 16 Change Item Price

- **Id:** T16
- **Parent:** Main billing
- **Source note:** `behaviour_map/16_Change_Item_Price/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 16 Change Item Price (F3)

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Change Item Price (F3)**  
Primary window: **Change Price / Information**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=False|Cx=399|Cy=23
OPENED|Information
SKIP_DESTRUCTIVE|&OK
FINAL|HDPOS Smart V2
EMPTY_MSG|There is no item to Change the Price.
WITH_ITEM_OPENS|Change Price
```

## Open inventory (if captured)

```
WINDOW=Information
CTRL|Window.8||en=en|L=813|T=540|W=293|H=35|
CTRL|BUTTON|push|en=en|L=928|T=543|W=64|H=23|&OK
CTRL|Window.8||en=en|L=813|T=497|W=293|H=43|
CTRL|Window.8||en=en|L=855|T=497|W=251|H=43|
CTRL|STATIC||en=en|L=860|T=506|W=221|H=13|There is no item to Change the Price.
CTRL|Window.8||en=en|L=813|T=497|W=42|H=43|
```

## Summary (verified)

| State | Result |
|---|---|
| Empty invoice | **Information**: `There is no item to Change the Price.` |
| Invoice with selected line | Opens **Change Price** dialog (Cancel used) |
| Tile enablement | Enabled even on empty invoice (shows Information) |

Same empty message pattern as Pictorial Billing F3.

## DEEP (2026-12-13 Wave 1)

Re-verified empty F3 → Information `There is no item to Change the Price.`  
Parity OK with SmartPOS `RequireSelection` / Notify.

