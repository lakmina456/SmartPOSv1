# 12 Change Cash Register

- **Id:** T12
- **Parent:** Main billing
- **Source note:** `behaviour_map/12_Change_Cash_Register/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 12 Change Cash Register

Status: **CLOSED** + **DEEP** (2026-12-13)  
Toolbar MSAA tile: **Change Cash Register**  
Primary window: **Change Cash Register**  
Verified against: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/`  
Screenshots: `screenshots/` (incl. `200`–`202`, `299`)  
Probe log: `deep_probes.txt` · earlier `probes.txt`

## Corrections / deep findings

- Location `...` **DIS**; Cash Register `...` → **Manage Cash Register** (Cancel).
- **Esc** and **Cancel** both return to main **without** Confirm (**verified** deep).
- OK skipped (would change register).
- Invoice-in-progress warning: **U** this session; SmartPOS already matches E-004 wording.

## Gap table (parity)

| Original | SmartPOS before | Change |
|---|---|---|
| Register `...` → Manage Cash Register | cycled next register name | **Fixed:** opens `CashRegisterManagerWindow` picker |
| Esc / Cancel no Confirm | DialogBase Cancel / Esc | Parity OK |
| Location locked | LocationLookup disabled | Parity OK |
| Invoice-in-progress warning | `EnsureNoInvoiceInProgress` | Parity OK (original re-probe U) |
| OK persist | works | Not re-tested on original |

## Close criteria

- [x] Inventory + lookup + Esc/Cancel  
- [x] Manage Cash Register Cancel  
- [ ] OK persist (skipped)  
- [ ] Invoice-in-progress live re-verify  


## Controls note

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

