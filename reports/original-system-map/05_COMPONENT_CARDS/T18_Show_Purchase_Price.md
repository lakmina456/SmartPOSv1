# 18 Show Purchase Price

- **Id:** T18
- **Parent:** Main billing
- **Source note:** `behaviour_map/18_Show_Purchase_Price/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 18 Show Purchase Price

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Show Purchase Price**  
Primary window: **Invoice Item Price**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=True|Cx=510|Cy=23
DISABLED_ON_MAIN|Show Purchase Price
WITH_ITEM_OPENS|Invoice Item Price|MSG|14.00 || Difference in Invoice Total Selling Price and Invoice Total Purchase price : || 14.00 || Difference in Item's Total Selling Price and Item's Total Purchase price : || 14.00 || Difference in Item's Unit Sales Price and Item's Unit Purchase Price : || 149.00 || 149.00 || Total Sales Price : || Unit Sale Price : || 135.00 || 1.00 || 135.00 || T00071 || 24 Letter Mantra Organic Corn Flakes
```

## Open inventory (if captured)

```

```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 1)

Empty invoice: tile **DIS** (**verified**). SmartPOS fades when `!HasLines`. Parity OK.

