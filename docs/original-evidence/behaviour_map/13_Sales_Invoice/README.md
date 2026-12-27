# 13 Sales Invoice

Status: **CLOSED** + **DEEP** (2026-12-13)  
Toolbar MSAA tile: **Sales Invoice**  
Primary window: **Sales Invoice Manager**  
Verified: live HDPOSsmartV2.SA.exe  
Screenshots: `screenshots/` · probes: `probes.txt`, `deep_probes.txt`

## Deep findings (2026-12-13)

- `!` → **Advanced Search** (not “clear filters”).
- Esc closes manager.
- Empty-selection Information/Error strings from first pass remain authoritative.
- Some tiles **NRE** with no selection in original — SmartPOS shows Information/Error instead.

## Gap table (parity)

| Original | SmartPOS before | Change |
|---|---|---|
| `!` → Advanced Search | cleared filters | **Fixed:** `AdvancedSearchWindow`; Clear Search resets filters |
| Empty View → Information | tiles greyed / silent | **Fixed:** tiles stay live; `Please Select Record to View` |
| Empty Cancel / Clone / Mark Not Delivered / Export | silent or greyed | **Fixed:** matching Information/Error text |
| Print / Edit / KOT / PDF / Export GRN / Clear Cart / Change Customer (with row) | not built yet | **Still stub** (Phase B) |
| `->` export | SmartPOS next-row | Documented difference; next-row kept (F3) |

## Close criteria

- [x] Open inventory + Advanced Search Cancel  
- [x] Esc  
- [x] Empty-selection messages documented + applied  
- [ ] Row-selected deep for every tile (queued)  
- [ ] Print/Edit/KOT modules (deferred)  
