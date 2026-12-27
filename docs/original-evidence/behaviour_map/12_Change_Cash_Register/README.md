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
