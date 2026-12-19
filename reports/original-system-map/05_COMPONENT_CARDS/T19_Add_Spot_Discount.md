# 19 Add Spot Discount

- **Id:** T19
- **Parent:** Main billing
- **Source note:** `behaviour_map/19_Add_Spot_Discount/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 19 Add Spot Discount

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Add Spot Discount**  
Primary window: **Spot Discount Details**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=True|Cx=554|Cy=23
DISABLED_ON_MAIN|Add Spot Discount
WITH_ITEM_OPENS|Spot Discount Details|MSG|Reason for Discount : || 149.00 || Current Item Sales Price : || % || 141.90 || Current Item Basic Price : || 0.00 || Discount Percentage : || 149.00 || 0.00 || 149.00 || 0.00 || Total Item Sales Price After Tax : || 1.00 || Current Item Quantity :
```

## Open inventory (if captured)

```

```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 1)

Empty invoice: tile **DIS** (**verified**).  
SmartPOS: fade when `!HasLines`; if invoked → Information (was status SetError).

