# 23 Main Right Pay Header

- **Id:** T23
- **Parent:** Main billing
- **Source note:** `behaviour_map/23_Main_Right_Pay_Header/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 23 Main right/pay/header

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Main right/pay/header**  
Primary window: **HDPOS Smart V2**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
CLICK|Change     Quantity   F2  |OPENS|Information|MSG|There is no item to Change the Quantity.
CLICK|Remove    Item    F4|OPENS|Information|MSG|There is no item to remove.
CLICK|Show Stock|OPENS|Item Stock Details|MSG|0.00 || - || - || Sales Price: || Barcode: || Item Name: || &Barcode : || &Item Name :
CLICK|Hold     Invoice  F6|OPENS|Information|MSG|There is no invoice in progress.
CLICK|Pick Held Invoice  F7|OPENS|Error|MSG|There are no held invoices.
CLICK|Cancel Invoice  F10|OPENS|HDPOS Smart V2|MSG|0.00 || Quantity Total : || 0 || Total : || Discount Amount  : || 0.00 || &Customer : || &Sales Executive :
CLICK|Show Tax Details|OPENS|HDPOS Smart V2|MSG|0.00 || Quantity Total : || 0 || Total : || Discount Amount  : || 0.00 || &Customer : || &Sales Executive :
CLICK|Show Offer Details  F12|OPENS|HDPOS Smart V2|MSG|0.00 || Quantity Total : || 0 || Total : || Discount Amount  : || 0.00 || &Customer : || &Sales Executive :
CLICK|Set-Up|OPENS|Initializing|MSG|0.00 || Quantity Total : || 0 || Total : || Discount Amount  : || 0.00 || &Customer : || &Sales Executive :
CLICK|Pay Now  (F8)|OPENS|Information|MSG|Invoice Quantity is zero.
CLICK|Estimate  (F11)|OPENS|Information|MSG|There is no invoice in progress.
SKIP|Express Pay (F5)|may save immediately
SKIP|Save && Print Estimate|persist
LOOKUP_DOT|1888,873|OPENS|Customer Manager
LOOKUP_DOT|1888,901|OPENS|Employee Manager
LOOKUP_DOT|1642,98|OPENS|Item Manager
LOOKUP_DOT|1854,74|OPENS|
```

## Open inventory (if captured)

```

```

## Summary — empty invoice (verified)

| Action | Result |
|---|---|
| Change Quantity F2 | Information: `There is no item to Change the Quantity.` |
| Remove Item F4 | Information: `There is no item to remove.` |
| Show Stock | **Item Stock Details** (empty item fields) |
| Hold Invoice F6 | Information: `There is no invoice in progress.` |
| Pick Held F7 | Error: `There are no held invoices.` |
| Cancel Invoice F10 | No dialog when empty (stays on main) |
| Show Tax Details | Stays on main (grid column toggle) |
| Show Offer Details F12 | Stays on main (offer panel toggle) |
| Set-Up | Opens **Set-Up** (saw **Initializing** then Set-Up); closed via Cancel/Close |
| Pay Now F8 | Information: `Invoice Quantity is zero.` |
| Estimate F11 | Information: `There is no invoice in progress.` |
| Express Pay F5 | **Skipped** (may save immediately) |
| Customer `...` | Customer Manager |
| Sales Executive `...` | Employee Manager |
| Item Name `...` (header) | Item Manager |

## Notes

- Screenshot paths failed once (format); probe text log is authoritative.

## DEEP (2026-12-13 Wave 1)

| Key | Result |
|---|---|
| F8 empty | Information `Invoice Quantity is zero.` |
| F11 empty | Information `There is no invoice in progress.` |

SmartPOS Pay Now / Estimate empty paths already match (**verified** messages).

