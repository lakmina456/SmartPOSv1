# Settings children (Cancel-only deep)

Status: **DEEP** (2026-12-13 Wave 3)  
All **27** hub tiles opened → inventory → Cancel/Close/Esc. Apply/Save **not** clicked.  
Artifacts: `sNN_*.md` · `sNN_*.inv.txt` · `screenshots/` · `settings_log.txt`  
Tool: `tools/hdpos-audit/wave3_settings_children.ps1` (hub must already be Settings).

| # | Tile | Opened title |
|---|---|---|
| 0 | Invoice | Invoice Settings |
| 1 | Printer | Printer Setting |
| 2 | Currency | Currency Setting |
| 3 | Technical | Technical Settings |
| 4 | General | General Settings |
| 5 | Date Settings | Date Format Setting |
| 6 | Backup | Backup Setting |
| 7 | Email | Email Setting Manager |
| 8 | Weighing Scale | Weighing Scale Setting |
| 9 | Code Format | Code Format |
| 10 | FA Fields | Manage FA User Field |
| 11 | Item Fields | Manage Item User Field |
| 12 | Customer Fields | Manage Customer User Field |
| 13 | Supplier Fields | Manage Supplier User Field |
| 14 | Customer Item Fields | Manage Customer Item User Field |
| 15 | Rearrange | Setup Button Reorder Manager |
| 16 | Cloud Settings | Synchronize data with online shop server |
| 17 | Pole Display | Pole Display Setting |
| 18 | User Interface | User Interface Setting |
| 19 | Online Shop | Online Shop Settings |
| 20 | FA Setting | Financial Account Settings |
| 21 | Category Tree | Category Tree Manager |
| 22 | SMS Settings | Send Sms Setting |
| 23 | Appointment Fields | Manage Appointment User Field |
| 24 | Additional Licenses | Additional Licenses |
| 25 | Employee Fields | Manage Employee User Field |
| 26 | Time Token | Manage TimeToken User Field |

## SmartPOS gap (Phase-B)

| Original | SmartPOS |
|---|---|
| Settings hub 27 tiles | Placeholder caption only — **deferred** (do not build 27 dialogs this wave) |
| Rearrange → Setup Button Reorder Manager | **Built:** `SetupReorderWindow` from Set-Up toolbar reorder |
| Category Tree → Category Tree Manager | **Built:** `CategoryManagerWindow` |
| Invoice Settings Express Pay toggles | Behaviour known (entry 24); settings UI deferred |
| Other * Settings / User Field managers | Not built |

Checks/tabs often invisible to MSAA Kind=check/tab (counts 0); prefer STATIC/BTN lists + screenshots.
