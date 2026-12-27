# 12 Change Cash Register — controls

Legend: **V** = verified · **S** = skipped safety · deep = 2026-12-13

| ID | Caption | Type | Enabled (open) | Action | Risk | Evidence |
|---|---|---|---|---|---|---|
| L1 | Select Location + `...` | edit+btn | DIS | locked to current location | V | `201` |
| R1 | Select Cash Register + `...` | edit+btn | en | → **Manage Cash Register** | V | `202` |
| A1 | Address | multiline edit | DIS | read-only | V | `201` |
| OK | OK | button | en | changes register (**NOT CLICKED**) | S | — |
| X1 | Cancel | button | en | closes to main, no Confirm | V | deep |
| X2 | Esc | key | — | closes to main, no Confirm | V | deep |

## Child: Manage Cash Register

Opened by Cash Register `...`. Filters: Show General / Show Adjusted / Show All. Footer `Total Records : 2` (this DB). Cancel returns to Change Cash Register.
