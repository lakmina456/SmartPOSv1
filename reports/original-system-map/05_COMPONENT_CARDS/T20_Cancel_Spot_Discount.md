# 20 Cancel Spot Discount

- **Id:** T20
- **Parent:** Main billing
- **Source note:** `behaviour_map/20_Cancel_Spot_Discount/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 20 Cancel Spot Discount

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Cancel Spot Discount**  
Primary window: **(tile)**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=True|Cx=598|Cy=23
DISABLED_ON_MAIN|Cancel Spot Discount
WITH_ITEM_DISABLED|True
```

## Open inventory (if captured)

```

```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 1)

No spot / empty: tile **DIS** (**verified**).  
SmartPOS: fade until `HasSpotDiscount`; if invoked → Information modal (was status).

