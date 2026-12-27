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
