# Merge report: upstream 3093525 (14 Dec 2026)

**Status: untested in this environment** (no .NET SDK). Your AGENT_LOG E-044 records `dotnet build` 0/0 for this code.

## Result in one line

The working copy is now `origin/main` = `3093525` with only documents on top. No code clash; one log clash.

## What was new

| Repo | New since last pull |
|---|---|
| SmartPOSv1 | 2 commits: `a1de5d9` (Set-Up tiles and page dots built in code so UI Automation sees them, Ctrl+F search with a page open, two seeded estimates) and `3093525` (Automation names on form fields, Estimate tiles, `RecordManagerView` tiles and Settings hub tiles; Switch User and Estimate Convert verified). 82 files: 7 source files, 4 `wave_e_*.ps1` audit scripts, `reports/wave_e_qa/` shots and logs, rebuilt `bin`/`obj`. |
| HDPOS_Investigation | Nothing. `git ls-remote` shows one branch, `main` = `5fd7380` (13 Dec 23:43 +0530), which this folder already had. No tags or other branches. |

## Local state before the pull

- SmartPOSv1: 128 files flagged modified. 116 PNGs (Assets, reports) are pixel-identical to git: sync noise on this
  shared folder. The 12 text files were the 13 Dec merge docs (REVIEW F85, `merge-report.md`, nine gap-list notes, an
  AGENT_LOG entry) plus the untracked `reports/behaviour-map-gap-list.md`. Backed up to
  `backups/SmartPOSv1-local-20261214-1710/` and `backups/SmartPOSv1-full-20261214-1710.tgz` (no bin/obj).
- HDPOS_Investigation: 1,455 image files flagged modified (1,211 PNG, 242 JPG, 2 WebP), no text changes; a 300-file
  sample of the PNGs is pixel-identical. Left as is.

## How the clash was settled

- Only `AGENT_LOG.md` changed on both sides. Both had written an entry called E-043 (yours on 14 Dec, the local one on
  13 Dec, never pushed). Your file was taken whole; the local entry was added back as **E-045** with a note, and this
  merge is **E-046**. "Last updated" now says E-046.
- Every other local doc applied cleanly on top of `3093525`.

## Something to check (not changed)

`SetUpWindow.Window_PreviewKeyDown` now takes Ctrl+F for function search on every page. Pages with their own
Ctrl+F list search (Items, GRN, Estimates, Access Rights, all `RecordManagerView` pages) never see the key now.
Details and test steps in REVIEW F86.

## Files added or changed by this merge

`AGENT_LOG.md` (E-045, E-046), `REVIEW.md` (F86), this report, and notes in `setup-hub-gap-list.md`,
`setup-page3-gap-list.md`, `main-billing-gap-list.md`, `behaviour-map-gap-list.md`.

---

# Merge report: upstream dcb8967 + local folders 09-21 work (13 Dec 2026)

**Status: untested in this environment.** Nothing was compiled or run here (no .NET SDK). Your own AGENT_LOG
E-038/E-039 record `dotnet build` 0/0 on Windows for this upstream code.

## Result in one line

The working copy is now exactly `origin/main` = `dcb8967`, with no local code changes left on top. Every local
screen built in this channel since the 12 Dec merge was already inside your upstream commits, so there was
nothing left to lay back on top. Only the documents listed under "Files added by this merge" are new.

## Starting point

| Side | State |
|---|---|
| Local | HEAD `b251f71` plus 624 uncommitted changes: folders 09-13 screens, Reports / layouts / barcode printing (REVIEW F61-F73), Set-Up pages 2-4 / Settings / DashBoard / About (F74-F84), gap lists |
| Upstream | `origin/main` = `dcb8967`, 13 new commits from `0b48ef6` to `dcb8967` (E-005 to E-042 in AGENT_LOG): behaviour-map parity for 09-24, Wave A-E UI work, Initializing loader, taskbar icon fix, and E-039 "Merge of SmartPOSv1-QA2.zip" |

## How the clashes were settled

1. **The local tree was byte-for-byte the last QA zip** (`exports/SmartPOSv1-QA.zip`, 13 Dec 11:59): `diff -r` found no difference.
2. **Upstream E-039 merged that same zip** (you called it `SmartPOSv1-QA2.zip`), fixed the name clashes it caused
   (`Path` in `ReportEngine.cs`, `TableColumn`, optional `AddTile` click, two nullable warnings) and built 0/0.
3. Of the 621 files the local work touched, all 621 also changed upstream:
   - **589 are identical** on both sides.
   - **32 differ, and upstream is the newer version in every case.** Upstream started from the local copy and
     kept building. Each line removed going from local to upstream was read: they are rewrites (for example the
     `NotBuilt_Click` tiles now call real handlers, `PickerWindow` gained a constructor), not lost features.
     Spot checks: the Sales Invoice Manager `!` reset, store-credit refunds, Receive Payment selection commands,
     Set-Up Backup / Reports routing, Change Price, Print Challan, `AppIcon`, Cheque Transactions and the page dots
     are all still present upstream.
   - **0 local-only files.** Nothing from the local work is missing upstream.
4. Decision: take upstream for all 32. Settled per file:

| File | Kept | Why |
|---|---|---|
| `AGENTS.md` | upstream | adds the app / taskbar icon rule (E-037) |
| `AGENT_LOG.md` | upstream (+ E-043 added by this merge) | entries E-005 to E-042 |
| `Assets/Toolbar/make_icons.py` | upstream | adds the `app` target for `logo.png` / `app.ico` |
| `Models/AppSettings.cs`, `Models/SavedInvoice.cs` | upstream | estimate and customer fields used by Wave B |
| `Services/DialogService.cs`, `Services/StoreData.cs`, `Services/ReportEngine.cs` | upstream | E-039 build fixes, estimates, find-slip seeds, Switch User login |
| `Themes/Theme.xaml` | upstream | PNG `AppIcon` instead of `.ico` (taskbar fix) |
| `ViewModels/BillingViewModel.cs`, `ViewModels/ReceivePaymentViewModel.cs` | upstream | E-039 PayNow merge, Express Pay returnable, RP validation |
| `Views/` (21 files: Set-Up, Items, GRN, SIM, Sales Return, pickers, managers) | upstream | Wave A-E handlers replace the local "not built" stubs |

The local deletions (`Views/BusinessLocationManagerWindow.*`, `Views/CustomerManagerWindow.*`) were made upstream too.

## What was not merged

- `bin/` and `obj/`: upstream commits them; this merge did not change or add any. The zip leaves them out.
- Images: after writing to the shared folder, about 100 PNGs show as modified in `git status` although their
  pixels are identical (checked with Pillow). This is the file store rewriting them, not a change. The zip is built
  from the clean git tree, so it carries the exact upstream bytes.

## HDPOS_Investigation

Fast-forwarded from `e944a48` to `5fd7380` (2 commits). Upstream only added files (1,041 new, nothing changed or
deleted): `behaviour_map/` (entries 09-25, Set-Up deep pass, 27 Settings children), `button_audit` windows 18-19,
`MASTER_INVESTIGATION_PROMPT.md`. The 780 local image files that showed as modified were left as they were (same
file-store effect as above); a copy is in the backup.

## Backups (outside the repos)

`/mnt/project-files/backups/` (13 Dec 18:20):
- `SmartPOSv1-full-20261213-1820.tgz`: the whole folder with `.git`, without `bin`/`obj`, as it was before the merge.
- `SmartPOSv1-tracked-20261213-1820.diff`, `SmartPOSv1-status-20261213-1820.txt`
- `HDPOS-modified-files-20261213-1820.tgz`, `HDPOS-status-20261213-1820.txt`

## Behaviour map: what the merged app does not match yet

See `reports/behaviour-map-gap-list.md` (new). Short version:
- Composite Sales Return (live pass 13 Dec): F3 above MRP shows our own wording, not `New MRP cannot be less than New Sales Price.`; Add All does not move focus to Barcode; a second Add All re-adds and shows a status line where the original does nothing; printing is still a stub.
- Still stubs from the map's own gap tables: Cash Transfer and Receive Payment Save & Print printing, Receive Payment Invert Invoice Selection, Cash Transfer empty-mode Manage Cash Register `...`, Pictorial Sub categories and Sales Executive `...`.
- Set-Up deep pass: about 150 toolbar tile names from the original's 58 modules are not found anywhere in the SmartPOS source (table in the new gap list). Settings: all 27 dialogs and nearly every label are present.

## Files added by this merge

- `reports/merge-report.md` (this section), `reports/behaviour-map-gap-list.md`
- Notes added to `reports/sales-return-gap-list.md`, `receive-payment-gap-list.md`, `cash-registers-gap-list.md`,
  `main-billing-gap-list.md`, `setup-hub-gap-list.md`, `setup-page2-gap-list.md`, `setup-page3-gap-list.md`,
  `setup-page4-gap-list.md`, `settings-gap-list.md`
- `REVIEW.md` F85, `AGENT_LOG.md` E-043

---

# Merge report: upstream b251f71 + local Set-Up / Items / GRN work (12 Dec 2026)

**Status: untested.** Nothing here was compiled or run (no .NET SDK in this environment). Build on Windows first.

## Starting point

| Side | State |
|---|---|
| Local | HEAD `b155c1f` plus 529 uncommitted changes: every screen pass done in the project chat (folders 01 to 08, REVIEW.md F1-F47) |
| Upstream | `origin/main` = `b251f71`, 3 new commits: `9876068` (AGENTS.md and Cursor rule, QA against the original), `14f7685` (E-003: the user's merge of our earlier zip for folders 01-05 plus clipped-label fixes, built 0/0), `b251f71` (E-004: live audit fixes, Estimate and Switch User commands, `AGENT_LOG.md`, `tools/hdpos-audit/`) |

Result: the working copy is on `origin/main` (`b251f71`) with the local work laid on top, **uncommitted** (no commit,
no push). Local changes now: 22 modified files and 264 new files (the Set-Up / Items / GRN pass, gap lists, notes and this report).

## Backup (outside the repo)

- `/mnt/project-files/backups/SmartPOSv1-local-20261212-1055/`: every changed and untracked file as it was, plus
  `local-changes.diff` and `status.txt`.
- `/mnt/project-files/backups/SmartPOSv1-full-20261212-1055.tgz`: the whole folder with `.git`, without `bin`.

## How files were sorted

- 269 files were changed on both sides. **253 were byte-identical**: the user had already committed the earlier zip.
- 91 files changed only upstream (`AGENT_LOG.md`, `.cursor/rules/smartpos-ui.mdc`, `tools/hdpos-audit/*`, and
  `bin/`/`obj/` build output): taken from upstream as they are.
- 264 files changed only locally (Set-Up / Items / GRN views, models, services, tiles, gap lists): kept.
- 16 files differed. Each was read on both sides:

| File | Upstream change | Local change | Resolution |
|---|---|---|---|
| `MainWindow.xaml` | Set-Up → `NotBuiltCommand`; Estimate buttons → `EstimateCommand` | Set-Up → `SetUpCommand` | **Combined:** Set-Up keeps `SetUpCommand`, Estimate uses `EstimateCommand`. The only text conflict of the merge. |
| `ViewModels/BillingViewModel.cs` | E-004: modal Information/Error boxes, Confirm questions, `EstimateCommand`, `SwitchUserCommand`, new warning title | Set-Up: `OpenSetUp`, `SetUpCommand`, `ForSale()` catalog, Not For Sale check | **3-way merge** (base `14f7685`), no text conflict. Then `OpenSetUp` lost its "invoice in progress" check, because the live audit (E-004) shows the original opens Set-Up with a bill open. |
| `AGENTS.md` | Section 0 (agent log), live original and QA rules, E-004 message conventions | Set-Up paragraph in section 5 | **Upstream text kept**, local Set-Up paragraph added to section 5. |
| `REVIEW.md` | none (same as the earlier zip) | F33-F47 | **Local kept**; F33 wording fixed (Set-Up no longer blocked); F48 added for this merge. |
| `Views/PayNowWindow.xaml` | "Available Credit Limit" column 110 → 130 (E-003, checked on a build) | none after the zip | **Upstream kept.** |
| `Views/ReceivePaymentWindow.xaml` | label columns 170/170/120/135, payable box 76 (E-003) | none after the zip | **Upstream kept.** |
| `Views/SalesReturnManagerWindow.xaml` | narrower search box, button and dates so "Show In Date Range" fits (E-003) | none after the zip | **Upstream kept.** |
| `Models/Product.cs`, `Services/ProductCatalog.cs`, `Themes/Theme.xaml`, `Assets/Toolbar/make_icons.py`, `Services/DialogService.cs`, `Services/SalesInvoiceManagerContext.cs`, `Services/StoreData.cs`, `Views/SalesInvoiceManagerWindow.xaml.cs`, `Views/SalesReturnManagerWindow.xaml.cs` | none after the zip | Set-Up / Items / GRN additions | **Local kept.** The local file is the upstream file plus additions; the few changed upstream lines (`PicturePath`, tax components, `Search`) were rewritten locally and still exist. |

Checks run here: every `.xaml` parses as XML; no class is defined twice outside partial classes and `obj/`;
`Themes/Theme.xaml` has no duplicate `x:Key`. `StoreData` is now `partial` (local), matching `StoreData.Purchases.cs`.

## Dropped, and why

- Local Pay Now, Receive Payment and Sales Return Manager column widths: replaced by the user's widths, which were
  checked on a build against the screenshots (E-003).
- Local "invoice in progress" refusal before Set-Up: the original doesn't refuse (E-004).
- Upstream `NotBuiltCommand` on the Set-Up button: Set-Up is built now.
- Nothing else was dropped.

## HDPOS_Investigation

- Updated to `origin/main` `e944a48`. New: `button_audit/` (654 files): `INDEX.md`, one note per screen with every
  control clicked in the live original and what it opened, 577 screenshots, and 76 JSON/inventory logs.
- The audit covers windows 01-17 (main billing, dialogs, Composite Sales Return and its pickers, cash register
  dialogs, Manage Cash Register, Sales Invoice Manager with Advanced Search and Missing Sales Invoice Numbers,
  Sales Return Manager, Receive Payment, Change Business Location, Pictorial Billing with Customer, Employee and
  Item Manager). Use these notes for later screen work, for example to check `CashRegisterManagerWindow` against
  `12_Window_Change_Cash_Register_Manage_Cash_Register.md` and the Item Manager's Excel export ("->" opens Save As
  `DataExport.xlsx`) and Advanced Search ("!").
- 242 local screenshot files showed as modified before the update. They were pixel-identical to the committed ones
  (only the file bytes differed), so they were reset. This folder's file sync seems to re-save images: right after
  the update, 385 audit PNGs again showed as modified, also pixel-identical. Ignore that noise or use
  `git diff --stat` before trusting a "modified" image.

## What to check on the Windows build

1. `dotnet build SmartPOSv1.csproj`: 0 errors, 0 warnings (AGENTS.md). Likely spots: `BillingViewModel.cs`
   (merged), anything that calls `Notify`/`Confirm` next to Set-Up code, new Set-Up files never compiled.
2. Start the app; a missing `StaticResource` only fails at run time.
3. With one item on the bill press Set-Up: Set-Up opens. Add an item there, go back, sell it. Deactivate an item
   that is already on the open bill and check that billing still behaves (new case now that Set-Up opens over a bill).
4. F11 on an empty bill: "There is no invoice in progress." Switch User: "Confirm?" box.
5. Pay Now "Available Credit Limit", Receive Payment left labels, Sales Return Manager "Show In Date Range": not clipped.
6. Then REVIEW.md F33-F48 in order.
7. `obj/icon_sheet.png`, `obj/products_sheet.png`, `obj/sheet_tail.png` are local preview sheets for the tiles
   (tracked by the repo). The build doesn't need them.
