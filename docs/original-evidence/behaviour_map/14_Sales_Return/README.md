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
