# 11 Cash Register Transfer Document

- **Id:** T11
- **Parent:** Main billing
- **Source note:** `behaviour_map/11_Cash_Register_Transfer_Document/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 11 Cash Register Transfer Document

Status: **CLOSED** + **DEEP** (2026-12-12 night)  
Parent entry: Main billing toolbar tile **Cash Register Transfer Document** (MSAA Idx 4)  
Window title: **Add New Cash Transfer**  
Date: 2026-12-12 (initial + deep)  
Verified against: live `HDPOSsmartV2.SA.exe` via `tools/hdpos-audit/`  
Screenshots: `screenshots/` (incl. `100`–`129` deep)  
Probe log: `deep_probes.txt`  
Cross-link: `../../button_audit/screenshots/11_Window_Add_New_Cash_Transfer.md`

## Corrections vs older notes

- Mode radios **Empty Cash Register** vs **Transfer To Cash Register** change which destination lookups are enabled.
- **Cancel** and **Esc** both close back to main **without** Confirm (**verified** deep).
- Cash Transfer Number + Date → **Edit Document Number And Date** (same pattern as CSR).
- **Select Denomination** (static label, clickable) → **Currency Denominations** (Clear / OK / Cancel; qty edits). OK not clicked.
- Empty-ish **Save (F8)** (no destination) → Information `Please specify 'Adjustment Cash Register'.` (does not save).
- Default open: **To Cash Register** `...` enabled → **Select To Cash Register**.
- **Empty Cash Register** click: enables an extra `...` (~1255,293) → **Manage Cash Register** (Show All / Show Adjusted / Show General / Search / OK / Cancel). Classic **To Bank** `...` (@1256,239) stayed DIS in this state.
- Toggling **Transfer To Cash Register** can flip to bank path: To Cash DIS, **To Bank** `...` en → **Select Bank Branch**.
- **Select Bank Account** `...` stayed DIS until a bank is chosen (**still lightly U** after branch OK — hung risk; Cancel used).
- Help `?`: no new dialog (**verified**).
- Pick Message → Manage Document Note; OK with no selection → Information `Please select note.` Use **Close** on note picker.

## 1. Entry

| | |
|---|---|
| From | Main billing |
| Trigger | Toolbar tile `Cash Register Transfer Document` |
| Enabled on empty invoice | Yes (**verified**) |
| Modal | Yes — main disabled while open (**verified** deep) |
| Opens | **Add New Cash Transfer** |

Default (this DB): Cash Transfer Number `Hyp-TD00003`; Date today; Business Location locked; From Cash Register `01 - Manager's Drawer` locked; To Cash Register lookup enabled; Cash Amount prefilled with current cash.

## 2. Window anatomy

1. Header: Cash Transfer Number · Date · Business Location (locked) · Help `?` · **Empty Cash Register**  
2. Transfer block: From Cash Register (locked) · **Transfer To Cash Register** · To Cash Register + `...` · To Bank + `...` · Select Bank Account + `...`  
3. **Cash Details**: Current Cash Amount Expected · Cash Amount (editable) · **Select Denomination**  
4. **Card Details**: amounts, slip counts, grid + tiles Select All / Unselect All / Invert Selection / Show Additional Transaction Detail  
5. **Food Coupon Details** · **Cheque Details**  
6. Note + Pick Message · Total Expected · Total Submitted · Save & Print (F5) · Save (F8) · Cancel  

## 3. Mode / destination enablement (**verified** deep)

| State | To Cash Register `...` | To Bank `...` | Extra / notes |
|---|---|---|---|
| On open (transfer-oriented) | **en** → Select To Cash Register | **DIS** | BizLoc / From Register `...` DIS |
| After **Empty Cash Register** | stayed **en** this session | stayed **DIS** | new `...` ~1255,293 **en** → **Manage Cash Register** |
| After toggle **Transfer To Cash Register** | **DIS** | **en** → **Select Bank Branch** | Bank Account `...` still DIS until branch chosen |

Cash Amount edit stays enabled. Save / Save & Print stay enabled (Save empty → Information only).

## 4. Controls

See [controls.md](controls.md).

## 5. Flows

See [flows.md](flows.md).

## 6. Keyboard

| Key | Action | Notes |
|---|---|---|
| F5 | Save & Print | **NOT CLICKED** |
| F8 | Save | Empty dest → Information (**verified**); with dest **NOT CLICKED** |
| Esc | Close window | Closes to main, **no Confirm** (**verified** deep) |

## 7. Messages

| Title | Body (exact) | Trigger |
|---|---|---|
| Information | Please select note. | Pick Message → OK with no note selected |
| Information | Please specify 'Adjustment Cash Register'. | Save (F8) without destination / adjustment register |

## 8. Children

| Child | Opened by | Deep |
|---|---|---|
| Edit Document Number And Date | Number or Date static | Cancel only |
| Select To Cash Register | To Cash Register `...` | Cancel |
| Manage Cash Register | Empty-mode extra `...` | Cancel (OK skipped) |
| Select Bank Branch | To Bank `...` (bank path) | Cancel |
| Select Bank Account (inferred) | Bank Account `...` after branch | **U** enable after OK |
| Currency Denominations | Select Denomination | Clear/OK/Cancel; Cancel used |
| Manage Document Note | Pick Message | Close |
| Credit Card Transaction Detail | Show Additional Transaction Detail tile | first pass |
| Information | Save empty / note OK empty | OK dismiss |

## 9. Not clicked

Save with valid destination, Save && Print (F5), Currency Denominations OK, Manage Cash Register OK, Select Bank Branch OK, Send paths N/A.

## 10. Unknowns / remaining U

- Exact enablement of Select Bank Account after confirming a bank branch (OK skipped; hang risk on some Cancel paths).
- Whether Empty vs Transfer are exclusive radios or independent toggles (UI behaves like toggles with asymmetric `...` targets).
- Help `?` further (no dialog).
- Invoice-in-progress on main while opening transfer.
- Card/cheque Select All effect beyond stay-on-window.

## 11. Close criteria

- [x] Inventory + mode enablement rechecked  
- [x] Number/Date, Denomination, Save validation, Esc, Cancel  
- [x] Safe lookups Cancelled  
- [x] Saves with persist skipped  
- [x] Back on main  

## Parity hint

SmartPOS Add New Cash Transfer: gate To Register vs To Bank / Manage Cash Register by mode; Cancel **and** Esc dismiss without Confirm; Select Denomination → denomination calculator dialog; empty Save → `Please specify 'Adjustment Cash Register'.`; Number/Date edit dialog; never a

## Controls note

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

