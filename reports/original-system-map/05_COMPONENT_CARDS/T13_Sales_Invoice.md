# 13 Sales Invoice

- **Id:** T13
- **Parent:** Main billing
- **Source note:** `behaviour_map/13_Sales_Invoice/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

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


## Controls note

# 13 Sales Invoice Manager — controls

Legend: **V** = verified · **S** = skipped · deep = 2026-12-13

| ID | Caption | Notes | Risk | Evidence |
|---|---|---|---|---|
| F1 | From/To Date + Apply Date | stay on window | V | first + deep |
| F2 | Cleared/Pending/Delivered/Not Delivered/Web Order | stay on window | V | first |
| S1 | Search + Search button | filters grid | V | first |
| S2 | `!` | → **Advanced Search** | V | `202` deep |
| S3 | `->` | treated destructive (export) by crawl; SmartPOS = next row | U/S | — |
| T* | Toolbar tiles | empty selection → Information/Error; some NRE in original | V | first pass probes |
| X | Esc | closes manager | V | deep |

## Advanced Search (child)

Buttons: OR Comma separated… · Do Not Apply Number Formatting · AND · OR · Cancel · OK · Clear Search.  
Statics: comparison / columns help lines; Clear All / Select All.

## Empty-selection messages (first pass, no row)

| Tile | Title | Body |
|---|---|---|
| View Invoice | Information | Please Select Record to View |
| Cancel Invoice | Information | Please Select Record to Cancel |
| Mark As Not Delivered | Information | Please Select Record to Mark as Not Delivered. |
| Clone Invoice | Information | Please Select Invoice to Clone |
| Complete Export Item | Error | Please select invoice to export item. |
| Clear Old Shopping Cart | Information | Please Select Invoice to Clone |
| Change Customer | Information | Please Select Invoice to Clone |
| securedToolStripButton* (no row) | Exception NRE | Continue dismisses — SmartPOS must not crash |

