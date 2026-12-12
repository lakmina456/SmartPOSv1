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
