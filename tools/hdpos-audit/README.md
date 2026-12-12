# tools/hdpos-audit

PowerShell + small C# helpers that drive the **original** HDPOS Smart V2 (`C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe`),
click its controls, screenshot what happens and write the findings to `F:\HDPOS_Files\HDPOS_Investigation\button_audit\`.

These tools never touch SmartPOS and are not part of the app build. The C# files end in `.cs.txt` on purpose:
the .NET SDK compiles every `*.cs` under the project folder and would break the build.

## Safety rules (do not weaken)

- **Window-targeted only.** Everything is posted to the original's own window handles (`BM_CLICK`, posted mouse and key
  messages) and captured with `PrintWindow`. No SendKeys, no AppActivate, no full-screen capture, no moving the real
  mouse. The user works on the same machine.
- Only run these when the user has asked for testing the original. It is a live app with a real database.
- Controls whose caption matches Delete, Remove, Yes, Backup, Restore, Load Sample, Clear All, Reset, Purge,
  Cancel Invoice, Save, Estimate, Post, Approve, Finalise, Print, Email, Send or SMS are **listed, not clicked**
  (`crawl.ps1`, `$script:Skip`). Do not shorten that list or click them without asking the user.
- Dialogs are closed by button caption (No, Cancel, Close, Go Back To Main Screen, OK), never by a blind Enter.

## Files

| File | Purpose |
|---|---|
| `hd.cs.txt` | Win32 helper class `HD`: list windows and child controls (class, text, rect, enabled, button kind and check state), post clicks, keys and text, `PrintWindow` screenshot. |
| `msaa.cs.txt` | MSAA reader. The original's toolbar tiles are not windows; this lists them with names, state and position. |
| `hd.ps1` | Loads the helpers. `Get-HdMain`, `Get-HdTop`, `Get-HdKids`, `Get-HdTiles`, `Save-HdShot`. |
| `audit.ps1` | `Invoke-HdProbe` (one action: before/after snapshot, waits for dialogs, screenshots, JSON record) and `Close-HdFront`. |
| `crawl.ps1` | `Invoke-HdCrawl`: inventory a window, click every control, recurse one level into dialogs it opens. |
| `main_pass1/2/3.ps1` | Main billing screen: right-hand buttons, toolbar tiles and header controls, item-dependent controls. |
| `batch1.ps1`, `batch2.ps1` | One crawl per dialog or window (Change Quantity ... Item Manager). |
| `report.ps1` | Turns the logs into `button_audit\INDEX.md` and one markdown note per screen with screenshot links. |
| `win.cs.txt` | Capture/post helper for the **SmartPOS** window (used for QA of our own app). |

## Typical run

1. Start the original and leave it on the main billing screen. Maximise it once (`[HD]::Sys($main, 0xF030)`).
2. `. .\tools\hdpos-audit\audit.ps1` then `& .\tools\hdpos-audit\main_pass1.ps1`. Add an item (type `T00071` in the
   barcode box, Enter) before `main_pass3.ps1` and the item-dependent batches. Cancel that test invoice when done.
3. `& .\tools\hdpos-audit\report.ps1` and read `button_audit\INDEX.md`.

## Known limits

- Posted mouse clicks reach WinForms (the original) but not WPF (SmartPOS). Use UI Automation `InvokePattern`
  for SmartPOS buttons.
- The crawl can sit for minutes on large pickers (Customer Manager has 33 controls). It writes after each click,
  so a partial log is still usable.
- Paths to `F:\HDPOS_Files\...` are hard-coded in `hd.ps1` (`$script:Audit`) and `report.ps1` (`-Root`).