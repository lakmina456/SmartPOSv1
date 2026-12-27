# 11 Add New Cash Transfer — controls

Legend: **V** = verified · **S** = skipped safety · deep = 2026-12-12 night

| ID | Region | Caption | Type | Enabled (open) | Enablement / action | Risk | Evidence |
|---|---|---|---|---|---|---|---|
| H1 | Header | Cash Transfer Number | static | — | click → Edit Document Number And Date | V | `102` |
| H2 | Header | Date | static | — | same Edit Document dialog | V | `103` |
| H3 | Header | Business Location + `...` | edit+btn | DIS | locked | V | `101` |
| H4 | Header | Empty Cash Register | check/radio | en | enables Manage Cash Register `...`; see README modes | V | `120`/`121` |
| H5 | Header | Help `?` (empty) | button | en | no dialog | V | `104` |
| F1 | From | From Cash Register + `...` | edit+btn | DIS | locked to current | V | `101` |
| M1 | Mode | Transfer To Cash Register | check/radio | en | toggles To Cash vs To Bank path | V | `124` |
| T1 | Dest | To Cash Register + `...` | edit+btn | en on open | Select To Cash Register | V | `121` |
| B1 | Dest | To Bank + `...` | edit+btn | DIS on open | Select Bank Branch when en | V | `129` |
| B2 | Dest | Select Bank Account + `...` | edit+btn | DIS | after bank branch; U after OK | U | — |
| B3 | Dest | extra `...` ~1255,293 | btn | en after Empty | Manage Cash Register | V | `121` |
| C1 | Cash | Current Cash Amount Expected | display/edit | — | display / prefill context | V | `101` |
| C2 | Cash | Cash Amount | edit | en | prefilled; editable | V | live |
| C3 | Cash | Select Denomination | static click | en | Currency Denominations | V | `114`/`125` |
| K1 | Card | Card amounts / slips / grid | statics+grid | — | display | V | `101` |
| K2 | Card | Select All / Unselect All / Invert | tiles | en | stay on window | V | `126` |
| K3 | Card | Show Additional Transaction Detail | tile | en | Credit Card Transaction Detail | V | `022` |
| FC | Food | Food coupon amounts | static | — | display | V | `101` |
| CH | Cheque | Cheque amounts / counts | static+grid | — | display + selection tiles | V | `101` |
| N1 | Footer | Note + Pick Message | edit+btn | en | Manage Document Note; OK empty → Information | V | `021` |
| N2 | Footer | Total Expected / Submitted | static | — | display | V | `101` |
| S5 | Footer | Save && Print (F5) | button | en | **NOT CLICKED** | S | — |
| S8 | Footer | Save (F8) | button | en | empty dest → Information; persist S | V/S | `116` |
| X1 | Footer | Cancel | button | en | closes to main, no Confirm | V | `127` |
| X2 | — | Esc | key | — | closes to main, no Confirm | V | deep |
