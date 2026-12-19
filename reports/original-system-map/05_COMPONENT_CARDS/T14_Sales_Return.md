# 14 Sales Return

- **Id:** T14
- **Parent:** Main billing
- **Source note:** `behaviour_map/14_Sales_Return/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 14 Sales Return

Status: **CLOSED** + **DEEP** (2026-12-13)  
Toolbar MSAA tile: **Sales Return**  
Primary window: **Sales Return Manager**  
Verified: live HDPOSsmartV2.SA.exe  
Screenshots: `screenshots/` · probes: `probes.txt`, `deep_probes.txt`

## Deep findings (2026-12-13)

- `!` → **Advanced Search** (same dialog family as SIM).
- Show In Date Range can empty the grid (`Total Records : 0`).
- Esc closes.
- MSAA only clearly named **Delete Sales Return**; Add/View tiles exist in UI (SmartPOS has all three).

## Gap table (parity)

| Original | SmartPOS before | Change |
|---|---|---|
| `!` → Advanced Search | cleared search/date | **Fixed:** `AdvancedSearchWindow` |
| Empty View/Delete | tiles greyed / silent | **Fixed:** Information prompts |
| Footer Total Records | present | Parity OK |
| Composite Print / Email / SMS | not built | **Still stub** (Phase B) |

## Close criteria

- [x] Open + Advanced Search + date filter + Esc  
- [x] Empty-selection messaging applied  
- [ ] Add/View MSAA names + with-row delete (skipped Delete)  
- [ ] Composite print/email (deferred)  


## Controls note

# 14 Sales Return Manager — controls

Legend: **V** = verified · deep = 2026-12-13

| ID | Caption | Notes | Evidence |
|---|---|---|---|
| D1 | From/To Date | en | deep |
| D2 | Show In Date Range | filters; can yield Total Records : 0 | deep |
| S1 | Search | en | deep |
| S2 | `!` | → Advanced Search | `202` |
| S3 | `->` | next (SmartPOS); crawl may skip as export | — |
| T1 | Delete Sales Return | MSAA-named; Add/View may be unnamed tiles | deep |
| F1 | Total Records : n | footer | deep |
| X | Esc | closes | deep |

