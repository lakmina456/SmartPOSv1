# 17 Change Business Location

- **Id:** T17
- **Parent:** Main billing
- **Source note:** `behaviour_map/17_Change_Business_Location/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 17 Change Business Location

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Change Business Location**  
Primary window: **Change Business Location**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=False|Cx=443|Cy=23
OPENED|Change Business Location
CLICK|...|OPENS|Business Location Manager|MSG|Total Records : 0
EXIT|Cancel|NOW|HDPOS Smart V2
FINAL|HDPOS Smart V2
```

## Open inventory (if captured)

```
WINDOW=Change Business Location
CTRL|Window.8||en=en|L=877|T=592|W=291|H=36|
CTRL|BUTTON|push|en=en|L=1087|T=598|W=75|H=23|Cancel
CTRL|BUTTON|push|en=DIS|L=1007|T=598|W=75|H=23|OK
CTRL|Window.8||en=en|L=877|T=445|W=291|H=183|
CTRL|Window.8||en=en|L=880|T=512|W=283|H=74|
CTRL|EDIT||en=DIS|L=880|T=512|W=283|H=74|
CTRL|Window.8||en=DIS|L=880|T=486|W=283|H=23|
CTRL|EDIT||en=DIS|L=880|T=486|W=257|H=20|
CTRL|Window.8||en=DIS|L=1137|T=486|W=26|H=23|
CTRL|BUTTON|push|en=DIS|L=1137|T=486|W=26|H=20|...
CTRL|Window.8||en=en|L=880|T=459|W=283|H=23|
CTRL|EDIT||en=en|L=880|T=459|W=257|H=20|
CTRL|Window.8||en=en|L=1137|T=459|W=26|H=23|
CTRL|BUTTON|push|en=en|L=1137|T=459|W=26|H=20|...
CTRL|Window.8||en=en|L=751|T=445|W=126|H=183|
CTRL|STATIC||en=en|L=820|T=513|W=51|H=13|Address :
CTRL|STATIC||en=en|L=784|T=461|W=87|H=13|Select Location :
CTRL|STATIC||en=en|L=759|T=488|W=112|H=13|Select Cash Register :
```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 1)

Opened **Change Business Location**; Esc → main. Labels: Select Location, Select Cash Register, Address.  
Invoice-in-progress warning: cross-check E-004 / SmartPOS `EnsureNoInvoiceInProgress` (not re-probed with item).  
Parity OK with shared `ChangeRegisterWindow(locationMode: true)`.

