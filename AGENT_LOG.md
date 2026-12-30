# AGENT_LOG.md: shared handoff log for every AI agent

This file is the memory of the project. Several AI agents (Claude Code, Cursor, others) work on SmartPOS
one after another, and none of them remembers the last session. **Read this file before you change anything.
Add an entry before you stop.** A human reads it too.

## Rules for using this log

1. **Read first.** Read "Current state", "Open work" and the newest three entries before you start.
2. **Append at the end of your session.** Add one entry at the top of "Entries" (newest first). Do not edit or
   delete older entries. If an old entry turns out to be wrong, add a line to your own entry that says so
   (for example "E-004 claim X is wrong because ...").
3. **Be factual.** Say what you did, in which files, and how you checked it. Mark every claim as one of:
   **verified** (you ran it and saw the result), **unverified** (written but not run) or **not done**.
   Never write "works" for something you did not run.
4. **Keep "Current state" and "Open work" true.** Update them when your work changes them.
5. **Record the dead ends.** If something failed or surprised you, put it under "Gotchas" so the next agent
   does not repeat it.
6. **No secrets, no HDPOS branding in the app.** This log may mention HDPOS because it is the reference.
   Nothing in this file may be copied into the app UI (see AGENTS.md section 2).
7. Use ISO dates (2026-12-12). Name yourself (tool and model if you know it).

Entry template:

```
### E-187  2026-12-27  Claude Code (Sonnet 5.6)  Guide knowledge pack merged, planning prompt

- Merged `F:\HDPOS_Files\HDPOS_Investigation\knowlege\docs` (another agent's work) into `docs/knowledge/` and
  `docs/architecture/`. Kept our `SOURCES.csv`; appended its section to `START_HERE.md`.
- Corrected: 475 of 693 cards are now marked `text only` (the index had said every page image was opened); gaps G4, G8
  and the card-terminal row were wrong about the code. Details in `docs/knowledge/VERIFICATION.md`.
- New `reports/MASTER_PROMPT_PLAN.md`: a new session joins the ledger with the knowledge and writes one plan.
- Checked: cards D004 and D690 against their page images (sample only). NOT checked: the other cards, the rules
  documents, the diagrams, most gaps. No code changed, no build run. Not pushed.

### E-NNN  YYYY-MM-DD  <tool / model>  <one-line title>
- **Goal:** what the user asked for.
- **Done:** what changed (files) and why.
- **Checked:** how it was verified (build, run, screenshot, original app). Say what was NOT checked.
- **Left over / next:** what the next agent should do.
```

## Current state (update this block)
- **Printer Settings and Additional Receipt Printers are built (E-201):** change them only through `Services/StoreData.Printing.cs`; an invoice picks its report with `ReportRunner.InvoiceReport(store, location)`. Other document types do not use the setting yet. Business Location add / edit / delete are saved now. P1 done; next is S1.

Last updated: 2026-12-27, E-190.

- **One copy (E-197):** a second start is refused. No second-computer check (owner). Build parts: see `docs/architecture/BUILD_PROGRESS.md`; F2 done (E-198); next is S3.
- **The one plan is `docs/architecture/MASTER_PLAN.md`** (E-190). Change `tools/parity/plan.py`, never the file.

- **Owner (E-191): one computer, no internet, SMS on hold, SQL Server installed by hand.** Until KNOW-10 is built, nothing stops a second computer, and it can erase invoices (KNOW-02).

- **App icon (E-180, E-181):** regenerate the EXE icon with `python -I Assets/Toolbar/make_icons.py app`. The mark is a
  red tile and a white outline cart, handle on the right. Sizes 16–32 are painted on the pixel grid; 40 and up use the
  smooth cart. `logo.png` is the WPF fallback; `NativeAppIcon` sets the multi-size `app.ico` frames on each window.
  The billing header and the login window use the same cart inside the round badge `Assets/Toolbar/logo_round.png`
  (62px on the billing header). A store logo still replaces that badge. Rewrite `logo_round.png` from `logo_round()`
  only; a full `make_icons.py` run also rewrites the toolbar tiles.

- **Edit Sales Invoice (E-158):** save an edited bill only through `StoreData.ReplaceInvoice`. A new action that saves the screen bill must call `RefusedWhileEditing` or handle `Editing`.
- **Bill of material (E-168):** stock of components moves only through `StoreData.RecordMakeBreak` and `CancelMakeBreak`.
- **Wave-1 rows:** being checked one by one since E-157; see the entries.
- **Email (E-175):** invoices are mailed by `Services/EmailSender.cs`; D2-205 is BUILT_UNPROVEN (no real mail provider tried). The user put the other 7 open wave-1 rows aside for now.
- **Advance Booking (E-174):** change bookings only through `Services/StoreData.Bookings.cs`; a bill with a booking is finished by Pay Now only.

- **Unsaved bill (E-156):** stored per computer and restored at start. Save a screen bill only through `StoreData.EndOpenBill`.

- **GRN charges (E-155):** they stay out of the GRN total, as in the original. `ChargesSeparate` is false only on GRNs saved before E-155 without the setting.

- **Open, needs the user (E-153):** item level sales commission (D612) needs a salesperson panel on the locked main billing screen.
- **Round off (E-154):** Express Pay now rounds off like Pay Now.

- **Keypad (E-151):** a click on any right aligned, editable TextBox opens `Views/KeypadWindow.cs` when the setting asks for it. So right align a box only when it takes a number.

- **GRN discount and charges (E-150):** what a GRN owes the supplier is `Grn.Payable` (grand total and supplier charges), not `GrandTotal`. A GRN keeps the way it was saved (`ChargesSeparate`), whatever the setting is now.

- **Pay Now charges (E-149):** `SavedInvoice.Charges` (freight, packing, additional tax) is part of `Total` and not of any line. Code that shares `Total` over the lines must take `Charges.Total` out first, as `NetUnitPrice` does. Apply them before the round off and the payments.

- **Six General Settings work (E-145):** phone number length, maximum back date, days for sales return, default credit limit, negative transfer warning, zero MRP. A new way to set a document date must call `Access.AllowsDate`. Settings tabs now switch with Ctrl+Tab and Left / Right.

- **Nineteen more Invoice Settings work (E-144):** see "Settings the app now acts on" in `reports/settings-gap-list.md`. Read a setting through its property in `AppSettings`. The billing screen reads its columns and buttons again when Set-Up closes (`BillingViewModel.ScreenSettingsChanged`).

- **Startup Windows works and five more areas have access rules (E-143):** held invoices, estimates, categories, taxes and settings. Save the values of a Settings window only through `StoreData.ChangeSettings`. A functionality added later joins its group by itself (`AddNewFunctionalities`).
- **Hold note (E-142):** two settings, both off by default: "Show Hold Note Panel" and "Ask For Hold Note".

- **Remind Database Backup works (E-139):** at the first sign-in of a start, `DatabaseActions.RemindBackup` offers a backup when the last one (`bak.last` in the settings) was made before yesterday. The interval and the text are our own choice. A UI test on a copy meets this box first: set `bak.last` to today, or answer No.
- **Backup and Restore Database are real (E-138):** `Infrastructure/Data/DatabaseBackup.cs` (SQL Server work) and `Views/DatabaseActions.cs` (boxes). "Backup on Application is Close" is on by default, so closing SmartPOS now writes a dated file to Settings > Backup > Backup Folder (`C:\SmartPOS\Backup`) and keeps the newest 10. A test that closes the app normally does this too: set `bak.folder` on the copy first.
- **Access rights are enforced (E-137):** the store refuses the save itself (`StoreData.Require`, or `Post("<functionality>", ...)`) and the pages hide the tile (`AddTile(..., right:)`, `v:Access.Right` with `Access.HideDenied`) and stop the key (`UseRights`, `Access.Allows`). `StoreData.CurrentLogin` is the signed-in login; empty means no checks (start-up, onboarding, probe). A new save or delete must ask its functionality in the store.
- **Access Rights is saved and can be exported and imported (E-136):** change rules, groups and computers only through `Services/StoreData.AccessRights.cs`. D2-038 is BUILT_UNPROVEN. Only four functions ask `LoginService.CanUse`; see Open work.
- **Item picker, Access Rights, Category Manager and Tax Manager size their columns (E-135):** the item picker's filter panel holds a real category tree now. Left of LIVE-G07: see Open work.
- **Select Company filters the statements (E-134):** postings by their business location, stock by the location of its warehouse; an empty box is every company. D2-066 stays BUILT_UNPROVEN, because the original's company filter was not run. The working database has sample stock in two warehouses that are not in the warehouse list (Nugegoda, Maharagama, 70 units); it counts for the first location's company.
- **Items, GRN, Manage Stock, Sales Invoice Manager and Sales Return Manager size their columns (E-133):** `AutoGrid`, with `AutoGrid.PickColumns` for Show / Hide Columns. `GridAutoSize` has a short way for lists over 60 rows (5,000 rows in 0.3 s instead of 13 s); keep it when you change the sizer. LIVE-G07 still lacks: Batch Manager, item picker, Access Rights, report results, hidden modules' lists and small windows.
- **Set-Up lists are stored now (E-132):** a list in a `SetUpRecord` (tree order, collection members, price list prices, document and purchase order lines, loyalty ranges, offer groups and locations) used to be written as its .NET type name and was lost at the next start. It is JSON now; a new list type must be added to `ListKinds` in `SetupMiscRepository.cs`, or saving is refused. Read names with `SetUpRecord.List(key)`. A Set-Up page that writes no event log must call `Store.PersistTables(...)` itself. Category trees work in Stock Transactions, the three drill downs and Pictorial Billing (`StoreData.CategoryTreeOrder`, `DrillTree`).
- **Statements measured on the live original (E-129):** Profit And Loss, Balance Sheet and Trial Balance follow its rules, a group opens its accounts, Stock Transactions opens unfiltered. D2-066 stays BUILT_UNPROVEN: Select Company filters nothing yet.
- **All trees have the original's classic look (E-119):** `WinTree` with a replaceable `TreeIcon`.
- **The three drill downs go down to brand and type (E-120):** they share `Views/DrillTree.cs`.
- **Date box, thin scroll bar and sort arrow are the original's everywhere but on the billing screen (E-121).**

- **Plain buttons, check boxes and radio buttons have the original's Windows 11 look (E-118):** one template and two unkeyed styles in `Themes/Theme.xaml`; the main billing screen did not change.

- **Merge Suppliers is saved (E-117):** `StoreData.MergeSuppliers` does the whole merge in one `Post`. `Post` now also puts back the supplier list, opening balances and the supplier of GRNs and returns. How the original merges was not looked at.

- **Manage Item User Field built (E-116):** `Services/ItemUserFields.cs`, `Views/ItemUserFieldWindows.cs`; LIVE-G14 is BUILT_UNPROVEN, because no save was run in the original. A list page can size its columns with `TablePageSpec.AutoSize`. D2-016, D2-021, D2-365, D2-362 and LIVE-G11 need the user.

- **Master-only cash transfers (E-115):** Add New Cash Transfer locks To Cash Register to the master register; LIVE-G13 is PARITY_OK. Next: LIVE-G14 (Manage Item User Field).

- **Cash transfer delete built and proven (E-114):** `StoreData.DeleteCashTransfer`; LIVE-G15 is PARITY_OK. The live original holds Hyp-TD00002 and a new Hyp-TD00003 from these tests; its balances are the starting figures. Next: LIVE-G13.

- **Transfer Cash page laid out like the original (E-113):** columns sized to their content through `RecordManagerView.UseAutoColumns`, no Amount column, sort arrow. LIVE-G15 stays OPEN for Is Deletable and the delete of an ordinary transfer.

- **D2-020 Start Cash Register proven live (E-112):** its Save was run in the original and compared; the row is PARITY_OK. A cash transfer inside one shop posts no account entries any more, and a started register's transfer is marked "Started CashRegister" (migration 0021). The live original has two more transfers now, Hyp-TD00002 and Hyp-TD00003 (1.00 there and back). New row LIVE-G15 (Transfer Cash page). Next: LIVE-G15 or LIVE-G13.

- **Purchase return upload, convert and edit proven live (E-111):** all six purchase return ledger rows are PARITY_OK.

- **Purchase return proven live (E-110):** one 1-unit return was saved, read and deleted in the original with the user's approval. SmartPOS now posts the same entries.

- **Purchase Returns (E-109):** a purchase return is a real document now: it takes stock out of the warehouse, clears the supplier's pending GRNs (the rest becomes advance) and posts its account entries, all in one `StoreData.Post`. Tables `SupplierReturns`, `SupplierReturnItems`, `SupplierReturnAllocations` (migration 0020). Its ledger rows are BUILT_UNPROVEN: the original's save was not run.

- **Phase 3 all documents (E-107):** sales returns, customer receipts, cash transfers and stock documents go through `StoreData.Post` too, so every document that moves stock, cash or balances is saved whole or not at all. The next number of every series except cash transfers is stored with the document (`PersistSeries`); cash transfers are never deleted, so theirs is worked out at load. Next in Phase 3: posting to the accounts (FA entries).

- **Phase 3 sales documents (E-106):** Express Pay, Pay Now, hold / pick held, cancel, delete, estimates (save, delete, convert), receiving a pending amount, delivery status and change of customer go through `StoreData.Post`. A saved invoice that the work changes must be named in `changedInvoices`. Next: sales returns, customer receipts (Receive Payment), cash transfers, stock documents. FA entries are not posted yet.

- **Phase 3 posting core started (E-105):** purchase documents (GRN save / hold / draft / edit / delete, supplier payments) are saved whole or not at all through `StoreData.Post` (`Services/StoreData.Posting.cs`) and `UnitOfWork.BeginShared`. Next: put sales, returns, received payments, cash transfers and stock documents through `Post` too (extend `CaptureForUndo` with what they change) and keep their document series in the same transaction, as `PersistPurchaseSeries` does. FA entries are not posted yet.

- **D2-016 Item Unique name Template (E-104):** window, field insertion and confirm match the live original; the row stays BUILT_UNPROVEN because the update run renames every live item. All five Phase 2 rows are now checked as far as possible without a password login or a live write. Next: Phase 3 (posting core, no original needed) or LIVE-G11 / the two live writes if the user approves.

- **D2-021 / D2-365 login (E-103):** both stay BUILT_UNPROVEN. The original shows no login window and no password prompt while "Login Only With Password" is off; turning it on needs the HDAdmin password from the user (lock-out risk). SmartPOS windows now follow tutorial D698 p3. Next: D2-362 (spot-discount limit), D2-016, LIVE-G11. The original's trial key expires on 08 Jan 2027: finish live proofs before that.

- **D2-020 Start Cash Register (E-102):** dialog, Currency Denominations, entry rules and the master register flag match the live original. The row stays BUILT_UNPROVEN: what the original's Save posts was not run (live DB write, ask first). New row LIVE-G13 (the master-only setting must lock Add New Cash Transfer). SchemaVersion 18. The original was put back as it was and left running at billing. Next: D2-021 / D2-365 (login wording), D2-362, D2-016, LIVE-G11. There is no E-101 entry: commit 6bbb85ba has that title but holds only bin/ and obj/ files.

- **Gaps fixed (E-100):** LIVE-G10 (Item Manager export is now Item List.xlsx, 67 original columns) and LIVE-G12 (GRN free quantity: grid, upload, migration 0017, stock) PARITY_OK. Ledger: OPEN 558, VERIFY 191, BUILT_UNPROVEN 5, PARITY_OK 11, POST_RELEASE 38, OUT_OF_SCOPE 1, DUPLICATE 64. Still open from E-099: LIVE-G11 (import run vs original, DB write: ask). Next: D2-016 / D2-020 / D2-021 / D2-362 / D2-365 (settings changes in the original: ask first).

- **Phase 2 live proofs (E-099):** D2-005 (Import Data for Items) and D2-007 (GRN template / upload) PARITY_OK against the live original. New Theme `WhiteButton`, `GreenOkButton`. New gaps: LIVE-G10 (item export should be Item List.xlsx, 67 columns), LIVE-G11 (import run vs original, needs a DB write), LIVE-G12 (GRN free quantity). LIVE-G09 likely a non-issue (fresh original Items window has 40 px tiles too). Ledger: OPEN 560, VERIFY 191, BUILT_UNPROVEN 5, PARITY_OK 9, POST_RELEASE 38, OUT_OF_SCOPE 1, DUPLICATE 64. Next BUILT_UNPROVEN: D2-016, D2-020, D2-021, D2-362, D2-365 (settings changes in the original: ask first). The original was left running, minimized at billing.

- **Phase 2 live proofs (E-098):** D2-015 Item Manager filter strip PARITY_OK (Categories List grid, by-level Category > Brand cascade, 15 px filter rows). New shared Theme `WinTree` (classic +/- tree, dotted lines, blue `tree_folder.png`, `Infrastructure/TreeLineConverter`) now draws the Item Manager and Daily Sales trees. Ledger: OPEN 558, VERIFY 190, BUILT_UNPROVEN 7, PARITY_OK 7, POST_RELEASE 38, OUT_OF_SCOPE 1, DUPLICATE 64. Next: D2-005 / D2-007, then D2-020 / 021 / 362 / 365 (settings changes in the original: ask first), LIVE-G09 (maximized original Items capture). The original is closed: ask before starting it.

- **Phase 2 live proofs (E-097):** D2-001, D2-002, D2-004, D2-363 PARITY_OK (evidence in `F:\HDPOS_Files\HDPOS_Investigation\live_parity\<id>\`). New shared parts: `Services/GridAutoSize` + `Views/AutoGrid` (grid sizes from a hidden DataGridView, exact to the original), Theme `GridFrame`, `Services/DateFormatting` (Date Format app-wide). Ledger: PARITY_OK 6, BUILT_UNPROVEN 8. Next: D2-015 / D2-005 / D2-007, then D2-020 / 021 / 362 / 365 (each needs a settings change in the original: ask first), then Wave 1. Set-Up icons in the original open only with a real mouse double-click (ask first).

- **Phase 2 live proofs (E-094):** D2-001 (Quantity Drill Down) and D2-363 (message boxes) are PARITY_OK with evidence in `F:\HDPOS_Files\HDPOS_Investigation\live_parity\<id>\`. Every SmartPOS message box now matches the original to 1 px. Next: the 10 other BUILT_UNPROVEN rows (`ledger.py next`), then Wave 1.

- **Parity ledger (E-093):** `reports/PARITY_LEDGER.csv` (855 rows) built by `tools/parity/ledger.py` from every gap source; see `tools/parity/README.md`. Status today: OPEN 550, VERIFY 190, BUILT_UNPROVEN 12, POST_RELEASE 38, OUT_OF_SCOPE 1, DUPLICATE 64. Pick work with `ledger.py next`; close a row only with `set <id> PARITY_OK --proof <folder>`. Next: Phase 2, live proof of the 12 BUILT_UNPROVEN rows against the original (observe only), then Wave 1.

- **Master parity plan (E-092):** approved plan at `C:\Users\LENOVO\.claude\plans\mutable-swinging-tide-of-57587592-3f9f-4b8b-b7ca-365540518bcc.md` (copy the outline from E-092 if that file is gone). Phases: 0 finish D2-016 (done), 1 one parity ledger `reports/PARITY_LEDGER.csv`, 2 live inventory of the original, 3 posting core, 4 Waves 1-9, 5 retail hidden modules, 6 whole-system QA. User decisions: keep SmartPOS tables (map them in `reports/db-feature-map.csv`); saves in the original allowed but ask before each one; retail scope first, restaurant / salon / garments / payroll are POST_RELEASE.
- **D2-016 Item Unique name Template (E-092):** built and tested live. Next: Phase 1 parity ledger.

- **D2-015 Item Manager filter strip (E-091):** the five filter modes, Hide Filters and Picture View are built and tested live. Next: D2-016 apply the item name template to all items.

- **D2-007 GRN Excel (E-090):** New GRN has Create Excel Template for GRN and Upload Items for GRN. Tested live; no GRN saved. Next: D2-015 Item Manager filter strip.

- **D2-005 Upload Items (E-089):** built. Warning Yes/No/Cancel, then `ImportItemsWindow` reads .xlsx (ClosedXML 0.105.1), .csv and '|' .txt through `Services/ItemImport.cs`. Tested live in SmartPOS; test items removed from the DB. Next: D2-007 GRN Excel template / upload.

- **Doc2 live check (E-084, E-085):** Top 20 + D2-362–D2-365 checked on the live original and SmartPOS. Report `reports/doc2-live-check/LIVE_CHECK.md`. D2-363 gap text corrected to the live original Yes/No add prompt. Access Rights stopped on request; D2-022 stays open. Wave 1 not started. Next recommended slice, only when the user says go: D2-001, D2-363, D2-021, D2-365, then D2-362. App code unchanged. Original still has the unsaved test invoice line; SmartPOS test invoice was cancelled. Both apps left running.

- **Doc2 audit merged from the other AI (E-081):** Reading is complete on `develop`. Findings now include `cbatch_66.md`–`cbatch_83.md` (D563–D704, OLD1; Deep pass blocks). Four reports are in `reports/`: `reference-docs2-pdf-catalogue.md` (706 unique PDFs), `reference-docs2-logic-map.md`, `reference-docs2-full-gap-list.md` (D2-001–D2-365), `reference-docs2-build-backlog.md`. No PARITY_OK. Mapping was done against GitHub main `252dd46`. Live check of the Top 20 is E-084. Do not implement waves until the user asks.

- **Reports live on `develop` (E-079, E-080):** Branch `develop` holds the full investigation tree, including `reports/reference-docs2-extract/` and `reports/reference-docs-extract/`. Local `main` is at `dd172bb3`: it tracks **241** `reports` files, tracks **0** extract files, and ignores those two folders. Working tree is on `develop`.

- **Doc2 page-read audit (E-079 recount):** superseded by E-081. Earlier stop was D563; that reading and the four reports are now merged.

- **Doc2 page-read audit handoff (E-078):** superseded by E-081. The 14:12 snapshot in `HANDOFF.md` is kept below a current-status banner.

- **Original system map (E-077):** Map written under `reports/original-system-map/`. 206 + 704 PDFs hashed to 695 unique documents. Original SQL catalog read-only: 903 tables, 0 FKs, 298 OM objects, 442 OBJREF. 122 component cards. Live original and SmartPOS **not** opened. No app change.

- **System-map master prompt (E-076):** superseded by E-077.

- **Login / onboard (E-075):** Startup requires SQL, first-run Onboard, then Login before billing. Switch User uses the same Login window. Passwords are PBKDF2. No activation window. `dotnet build` **0/0** (**verified**).
- **Tutorials link list (E-074):** Listing crawl only. 34 pages, Found 707, 707 card rows, 706 unique download URLs. No PDF downloaded by this agent. Link files under `F:\HDPOS_Files\HDPOS_Investigation\tutorials_en_hdpos_smart\logs\`.

- **Tutorials crawl prompt (E-073):** superseded by E-074. User now wants the link list only, no PDF download.

- **Help-PDF audit (E-072):** 203 original help PDFs mapped. Catalogue `reports/reference-docs-pdf-catalogue.md`. Gap list `reports/reference-docs-uiux-gap-list.md` (DOC-001–DOC-073). No PARITY_OK. App UI not changed.

- **Help-PDF audit (E-072):** 203 original help PDFs mapped. Catalogue `reports/reference-docs-pdf-catalogue.md`. Gap list `reports/reference-docs-uiux-gap-list.md` (DOC-001–DOC-073). No PARITY_OK. App UI not changed.

- **Stack:** .NET 8 WPF, MVVM, `SmartPOSv1.csproj` + `Microsoft.Data.SqlClient`. Phase 3 slices **2–13** complete. Migrations **14–15** added original catalog tables **without** `tbl_DYN_`.
- **Branch:** `develop` for investigation extracts. `main` is the app branch and must stay free of extract dumps.
- **Build:** E-075 `dotnet build` → **0/0** (**verified**).
- **Strategy:** UI-first + DB Phase 3 slice plan finished. Next: optional 2-location fix, WPF SyncMasters QA.
- **SQL Server:** `.\SQLEXPRESS` / DB **`SmartPOS`** at SchemaVersion **15** — **verified** (922 user tables, **0** `tbl_*` names). All 903 original names exist unprefixed (`Appointments`, `BankAccounts`, `OM_Objects`, …). 27 names already used by SmartPOS app tables were kept as the SmartPOS schema. App still reads/writes the 0001–0013 tables. Leftover `SmartPOSv1` DB **dropped** (E-071) after backup. DB still has 1 location from early slice-3 push.
- **DB Phase 1 subset:** analysis was **133 keep / 770 skip**; user asked for all original tables, then without `tbl_DYN_` (E-068, E-070).
- **Committed:** local `main` is `dd172bb3` (ahead of `origin/main` by 1). `develop` holds the extract tree and the E-079 / E-080 log. Neither branch was pushed.
- **Main billing:** locked (`MainWindow.xaml`) — do not restyle unless user asks.

## Open work (update this block)

- **One plan (E-187):** run `reports/MASTER_PROMPT_PLAN.md` in a new session: ledger joined with `docs/knowledge/`.
- **Access Rights (E-137):** not covered by any functionality: held invoices, estimates, Start Cash Register, categories, taxes, settings, purchase orders and the other Set-Up lists. Item saves and deletes are refused by the forms and pages, not by `ProductCatalog`. Copy, Paste and the default rules are built (E-140).
  Then D2-037 (copy a functionality name with Alt + right-click, Paste), Allow / Block Access By Default, and a real Backup Database.
- **Purchase Returns leftovers (E-109):** not built: Supplier Credit Note, Return Discount (%), Select Item label, the Purchase
  Return tile of Manage Stock. Not compared live: Adjust Pending GRN with a
  pending GRN, and a printed return.
- **Accounts (after E-108):** Not built: card and coupon commission, exchange, opening balances, the account
  group filter of Financial Accounts. D2-065 to D2-093 are not proven row by row yet.

- **Statements (E-129):** Select Company filters nothing. The places of Capital Account and Indirect Incomes are assumed.
- **Category trees (E-132):** Available Fields is a fixed list (Category, Brand, Type, Unit, Supplier); the original lists the item user fields. In Stock and Sales Invoice Quantity Drill Down the first column header stays "Category" at every level.
- **Lost Set-Up lists (E-132):** lines, members and prices saved before E-132 cannot be recovered. In the working database this is the sample data of customer receipts, exchanges, loyalty, make plans, packages and wish lists; they open with no lines.
- **LIVE-G07 (after E-135):** not auto-sized on purpose or not looked at: Batch Manager and Select Item With Batch (own fonts, measured before), report results, Invoice Details, stock ledger, drill downs and the small picker windows (`PickerWindow`, `SelectItemByNameWindow`, `ListReportWindow`). The hidden modules' lists are `TablePageSpec` pages and size themselves.
- **Trees (E-119, E-120):** the type level of Stock and Sales Invoice Quantity Drill Down is not confirmed in the original. Access Rights > Functionalities is a list without
  the original's dotted lines.
- **Item user fields (E-116):** the item form has no value boxes for added fields, so [uf...] of an added field stays empty; Rename
  Field Name is kept but renames nothing yet. The original's own .UserFields file cannot be read.

Ordered by value. Remove a line when it is done, and mention it in your entry.

- **Posting core, accounts (E-107):** no document writes FA (accounts) entries yet; the FA pages work them out from the documents.
- **Posting core, leftovers (E-107):** item batch edit / delete, break / make stock and CR sessions do not use `StoreData.Post`.
0. **Database Phase 3 wrap:** Optional: fix locations to 2 shops. Full WPF SyncMasters still probe-only; commit Phase 3 when user asks. Original tables are present unprefixed and empty; app persist is still the SmartPOS 0001–0013 tables unless the user asks to switch.
1. **Post-E-039 QA (cont):** pixel compare vs HDPOS / screenshots; remaining Set-Up modules not sample-walked; SIM print tiles; Pay Now print path.
2. **UI Wave A (cont):** visual re-QA 01–08; SIM Edit load-to-billing later. Items/GRN PO/template/batch-expiry depth still deferred.
3. **UI Wave B (cont):** Switch User now uses `LoginWindow` (E-075). Live original login chrome still not compared.
4. **UI Wave C (cont):** Reports Run is sample stand-in.
5. **UI Wave E:** Settings rebuilt from `19_Settings_Deep` (E-052); compare each dialog by eye on Windows and open the grandchild dialogs.
6. **Later:** PDF plain-text stand-in; GiftCard/Cheque/Bank return ledgers deferred (DB depth also deferred beyond cheque manager tables).
7. **Exchange picker / KOT rows:** empty until modules have sample docs.
8. **Investigation still U:** original GiftCard radio enable rules; Accept/Print on live original only with user OK.
9. **Help-PDF gaps (after E-072):** implement from `reports/reference-docs-uiux-gap-list.md` only when the user asks. Highest: Edit invoice to billing, offer apply, gift-card sale/pay dialogs, GRN against PO, CR Sessions / Start-Open-End register, Labels / Make Plans / Transfer Data from the PDFs. Live original Help F1 vs Keyboard Shortcuts still needs a user-approved check.
10. **Tutorials PDF download (after E-074):** link list is done. Download PDFs only if the user asks. Keep them in `tutorials_en_hdpos_smart\`, not `referance_document\`.
11. **Original system map live pass (after E-077):** map files exist. Live original and SmartPOS were not opened. Next: user-approved live doubt pass for Help `?`, GST UI, CR Sessions, Pay Now tabs, hidden modules. Then page-read the 8 non-identical `(1)` PDFs and the loyalty hash-conflict pair. Do not implement from `11_SMARTPOS_GAP.md` until the user asks.
12. **Doc2 gaps (after E-085):** live check is in `reports/doc2-live-check/LIVE_CHECK.md`. Recommended next build, only when the user says go: a small Wave 1 slice of the live-confirmed billing/login gaps D2-001, D2-363, D2-021, D2-365, then D2-362. Do not start all 47 Wave 1 rows or all 365 gaps. D2-022 Edit Login stays closed unless the user reopens Access Rights. Original unsaved test invoice line is still on billing; cancel it only if the user asks. Do not commit extract crops onto `main`.

## Where things live

| What | Where |
|---|---|
| Rules for every agent | `AGENTS.md` (Claude reads it through `CLAUDE.md`), `.cursor/rules/smartpos-ui.mdc` |
| This log | `AGENT_LOG.md` |
| Other agent's change list (unverified when written) | `REVIEW.md` |
| Other agent's gap lists per screen | `reports/*-gap-list.md` |
| Business rules | `ViewModels/BillingViewModel.cs` and the other view-models |
| Colours, fonts, control styles | `Themes/Theme.xaml` |
| Dialog opening | `Services/DialogService.cs` |
| In-memory data | `Services/StoreData.cs`, `Services/ProductCatalog.cs` |
| DB Phase 1 analysis | `reports/db-analysis.md`, `reports/db-*.csv`, `reports/db-metadata/`; builder `tools/db_phase1_build.py` |
| DB Phase 2 layer | `Infrastructure/Data/**`, `Views/DatabaseConnectionWindow.cs`, `docs/database.md`, `reports/db-phase2-design.md` |
| Icon generator | `Assets/Toolbar/make_icons.py` |
| Tools that drive the ORIGINAL app | `tools/hdpos-audit/` (see its README.md) |
| Original app (the authority on behaviour) | `C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe` |
| Investigation findings and screenshots | `F:\HDPOS_Files\HDPOS_Investigation\` |
| Help-PDF extracts and Doc2 findings | branch `develop`: `reports/reference-docs2-extract/`, `reports/reference-docs-extract/`, plus `reports/reference-docs2-pdf-catalogue.md`, `-logic-map.md`, `-full-gap-list.md`, `-build-backlog.md` |
| Button-by-button audit of the original | `F:\HDPOS_Files\HDPOS_Investigation\button_audit\` (`INDEX.md`, `screenshots/*.md`, `_log/*.jsonl`) |

## Gotchas (learned the hard way)

- **App icon small frames (E-180):** do not downscale the outline cart to 16–32px. The basket fills in and the taskbar shows a white slab. Paint those shells in `_small_mark`. A window search for title text `SmartPOS` also matches the editor window `SmartPOSv1 - Grok Build`; match the process id.
- **Header badge (E-181):** rewrite `Assets/Toolbar/logo_round.png` from `logo_round()` alone. Running `make_icons.py` with no `app` argument also rewrites the toolbar tiles.
- UI Automation `Toggle()` on a list filter check box raises no Click, so the list does not reload. Focus it and post Space (E-177).

- **Set-Up Title flip (E-038):** same HWND; Title becomes the module name when a page hosts. Wait out `Initializing` before UIA Invoke on main.
- **CardSlip seed (E-038):** do not gate known Find-slip approvals on `CardSlips.Count == 0` — today's Card seed invoice already adds a generated slip.
- **UIA script quoting (E-044):** write Invoke/SetValue bodies to a temp .ps1 file; outer PowerShell expands $i inside double-quoted here-strings.
- **Set-Up nav UIA (E-043):** `ItemsControl` + custom `NavTile` templates drop sibling tiles from the UIA tree after Host shows a DataGrid. Build the tiles in a `WrapPanel` in `ShowNav`. Page dots need unique names (`Set-Up Page 2`), not `2`.
- **The original is a WinForms app.** Its toolbar tiles are not windows. Read them with MSAA (`IAccessible`);
  UI Automation shows only one pane. The helper is `tools/hdpos-audit/msaa.cs.txt`.
- **Window order:** `EnumWindows` lists top-most first. "The front dialog" is the first item, not the last.
- **Close dialogs by caption** (No, Cancel, Close, Go Back To Main Screen, OK). Never press Enter blindly: the
  default button of a Confirm box may be Yes.
- **Posted clicks reach WinForms buttons (`BM_CLICK`) but not WPF.** For SmartPOS use UI Automation
  `InvokePattern` on the SmartPOS window, or posted keys after posting `WM_ACTIVATE`/`WM_SETFOCUS` to it.
  Never use SendKeys, AppActivate or full-screen capture (the user works on the same machine).
- **Some original Cancel buttons ignore `BM_CLICK`.** Use mouse-posted click `[HD]::Click($hwnd, $true)`.
  Confirm boxes: never default to Yes; match caption `&Yes` / `&No` / `&OK`.
- **Main toolbar tile Idx 1 is MSAA-named `Composite Sales Return`**, not Refresh. `Sales Return` is a
  separate tile (Sales Return Manager).
- **Sales Invoice Manager tiles without a selected row:** some show Information; others throw a WinForms
  unhandled exception (`Object reference not set...`). Dismiss with **BM_CLICK** on `&Continue` (not Quit).
- **Pictorial Billing / Switch User MSAA click coords go bad if the main window is not maximized.**
- **Do not put `.cs` files under the project folder** unless they are part of the app: the SDK compiles every
  `*.cs`. Tool sources are stored as `*.cs.txt`.
- **File encoding:** write `.cs`, `.xaml` and `.md` as UTF-8 without BOM and keep the file's existing line
  endings. Windows PowerShell 5.1 `Set-Content` writes the system code page and breaks characters such as
  `×`, `·` and `—`. Use `[IO.File]::WriteAllText` with `UTF8Encoding($false)`.
- **PowerShell aliases win over functions:** do not name a function `rd`, `rm`, `sc`, `mv`.
- **Modal box convention in the original:** a refused action opens a modal box titled `Information` or `Error`
  with one OK button. It does not write to a status line. SmartPOS now does the same (E-004).
- **The original's live database is `C:\ProgramData\HDPOSsmartV2.SA\Database.db3` (E-102):** an encrypted SQLite file. The app had
  no connection to the SQL Server catalog `HDPOSsmartV2.2026.11.12`, which did not change when a setting was applied. Use
  that catalog for the schema only, never to check what the original saved. Check through the original's own windows.
- **General tile in the original's Settings (E-102):** after one Apply, posted clicks on the tiles do nothing. Go Back To
  Main Screen, open Set-Up again, then click.
- **Original data is shared.** The original app keeps a real database. Only the test item that the audit
  added was cancelled (Cancel Invoice, Yes). Do not add records to it without asking.
- **Set-Up icon open:** posted Mouse often fails; use `mouse_event` or Computer Use double-click. Pin Set-Up
  TOPMOST at `(0,0)` size `1008×734` for physical coords. Page buttons need a real click (BM_CLICK may not
  flip icons). Aim at icon centre — too far right on page 3 can open **View Offer** from the Offers grid.
- **After a large ZIP merge:** kill every `SmartPOSv1` process and `dotnet clean` before QA; an old process
  still reports "Set-Up is not built yet" even when source has `SetUpCommand`.
- **WPF modal + UIA Invoke:** invoking a control that opens a modal from an external PowerShell **blocks** until
  the modal closes (deadlock if the same process must then Cancel). Use a **child PowerShell** for Invoke, then
  Esc/`WM_CLOSE` / Computer Use to dismiss; or Computer Use for the whole path. Same for Set-Up "Go Back".
- **Posted Esc to WPF** often fails unless the dialog is really focused; Computer Use Escape works when helpers hold the UI.
- **Toolbar tile MSAA:** maximize HDPOS before tile click; unmaxed CSR tile Cx/Cy can be ~32000 and miss.
- **CSR Cancel is dirty-gated:** empty CSR Cancel → main with no Confirm; after Add All / lines → Confirm Exit.
- **Cash Register Amount Details:** Esc **does** close (E-007/first CLOSED claim that Esc fails was wrong).
- **Add New Cash Transfer:** Esc closes (no Confirm); empty Save → `Please specify 'Adjustment Cash Register'.`;
  Select Denomination → Currency Denominations; To Bank → Select Bank Branch.
- **WPF Window.Icon + .ico:** `BitmapImage` on an `.ico` often loads the 16×16 frame. Taskbar then shows a tiny
  blurry cart inside the Win11 button. Use `Assets/logo.png` for `AppIcon` / `Window.Icon` as the fallback;
  `NativeAppIcon` then sets the multi-size `Assets/app.ico` frames. Keep `app.ico` as `ApplicationIcon` in the
  csproj. Regenerate with `python -I Assets/Toolbar/make_icons.py app`. The 16px outline cart used to collapse
  into a white blob; small frames now use a filled pixel cart.
- **Help PDFs with custom fonts (E-072):** 37 files in `referance_document` extract as garbage with PyMuPDF / `ref_text`. Render pages and use Windows OCR; do not classify those PDFs from filenames.
- **Original SQL DB has 0 FKs** (E-055): relationships live in `tbl_OM_ObjAttributes` (`AttributeRefType=OBJREF`).
  Sales return lines are `InvoiceItem` OBJECTs (`SalesReturns_SalesReturnItems` link), not a separate ReturnItems table.
  Held/Estimate are Status columns on `SalesInvoices`, not separate tables.
- **Leftover `SmartPOSv1` DB** was dropped in E-071 after backup. Active DB is `SmartPOS`. Never write to `HDPOSsmartV2.2026.11.12`.
- **Seed persist after SQL attach (E-075):** `DatabaseSession.Current` is set before `new StoreData`. Any persist helper that seed calls must return while `_seeding` is true, or sample employees overwrite real password hashes.
- **WPF + `Path`:** in WPF projects `Path` can fail to bind to `System.IO.Path` in some compile passes — use `System.IO.Path` /
  `System.IO.File` fully qualified in data-layer code (E-056).
- **Active DB name is `SmartPOS`** (E-056). Do not migrate into leftover `SmartPOSv1` or the original HDPOS catalog.
- **SQL Server 2012:** no `DROP TABLE IF EXISTS` / `CREATE OR ALTER`. Column name `Percent` is reserved — use `[Percent]` (E-058).
- **Do not put `.cs` under `tools/` without excluding it:** SDK compiles every `*.cs` under the project folder. E-058 added
  `<Compile Remove="tools\**" />` to `SmartPOSv1.csproj`. Prefer `*.cs.txt` for audit helpers (existing gotcha).
- **Register cash vs location pull (E-061):** `ApplyLocations` replaces registers from `CashRegisters`. If sales were
  pushed earlier without updating balances, those rows are stale. First cash sync captures seed money before the pull
  and restores it when `CreditCardSlips`/`CashTransfers` are still empty, then writes balances.
- **Doc2 audit resume (E-078):** `HANDOFF.md` goes stale if the first reader keeps writing. Recompute unread IDs from `findings/*.md` vs `extract.json` before continuing. Do not restart inventory/extract/OCR. Do not Glob the whole extract tree.
- **Set-Up tile open (E-084):** On the original, posted double-click opened some Set-Up modules earlier on 2026-12-21, then stopped. A stuck search filter can hide page buttons even after the search box is cleared. Go Back To Main Screen and open Set-Up again restored the four pages. Do not use Close-HdFront on a hosted Set-Up page: the title becomes the module name.
- **Extract dumps on `main` (E-079):** Auto-commits after E-078 added thousands of `_view_tmp` JPGs to `main` under messages that claimed agent-log E-080–E-099. Those log entries were never written. Keep extract work on `develop`. Do not treat those commit messages as log entries. Checking out `main` removes the extract folders from the working tree; check out `develop` to get them back.
- **Other-AI zip is a snapshot (E-081):** `new_finding` zips contain a full SmartPOS tree plus the finished Doc2 audit. Copy the findings and the four reports. Do not unpack the zip over this repo: app source matches after newline normalisation, and `AGENT_LOG.md` inside the zip uses E-079 / E-080 for the other AI's audit, which already mean the branch split here.
- **Document numbers (E-105):** every document save is delete + insert by number, so a number used twice silently replaces the older document. A counter must be stored with the document or worked out from the documents at load, never taken from `DocumentNumberSeries` alone.
- **Shared transaction (E-105):** inside `StoreData.Post`, a read that opens its own connection waits for the rows the transaction holds. Load data before `Post`, not in it.

## Entries (newest first)

### E-221  2026-12-30  Claude Code (Sonnet 5.6)  S7 part 2: Upload Customers
- **Built:** Customers > Import Customers (.xlsx / .csv / '|' text; backup question first; known CustomerCode updates,
  blank code adds; empty cell keeps the value; loyalty opening points given once). Export Customers now writes .xlsx with
  the same columns (replaces the CSV), so the file can be edited and uploaded.
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1167 PASS, ALL PASS.
- **NOT checked:** the dialogs clicked in the running app; not compared with the original (it shows a log window with
  Start Import; SmartPOS shows one summary box); no startup-file button.

### E-220  2026-12-30  Claude Code (Sonnet 5.6)  S7 part 1: loyalty points bug, store credit to cash
- **Bug fixed:** points redeemed or adjusted in Customer Manager were kept only in memory. After a restart the points came
  back while the store credit stayed, so the same points could be redeemed again. Now saved (Set-Up row table
  `loyalty_moves`), in one transaction, and a redemption posts Loyalty Point Expense / Store Credit (D233). Redemptions
  made before this cannot be recovered.
- **Built:** Convert Store Credit To Cash (D235): a cash payment from this computer's drawer to the Store Credit account;
  deleting that payment gives the credit back. The tile reuses the Redeem icon.
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1163 PASS, ALL PASS.
- **NOT checked:** the form clicked in the running app; the cash register statement line on screen; not compared live.
- **Left in S7:** customer import, attachments, customer fields, documents, email / SMS, offers, group tree, collections,
  OTP for redemption (needs SMS or email).

### E-219  2026-12-30  Claude Code (Sonnet 5.6)  S6 part 2 (user: "continue all things with recommend")
- **Built:** Buy X get Y and Free Item On Invoice offers (form and engine); Clone Offer (D219); Export / Upload Item Price List
  as .xlsx (D364), replacing the CSV export on Price Lists.
- **Choices made, not verified:** a free item is discounted when it is scanned, never added by itself (F12 and the status
  line say one is due); the same item as buy and free means every X+Y pieces; the free item does not count towards the
  invoice total; an uploaded item left at its default price and MRP stays off the list.
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1157 PASS, ALL PASS.
- **NOT checked:** the offer forms, Clone, and the file dialogs were not clicked; not compared with the original.
- **Left in S6:** collection and category quantity offers, coupon-only offers, basic-price discounts, price list header
  fields, Lower / Raise Tax Rate and Increase / Decrease Tax Percent (no guide says what they change, so not guessed).

### E-218  2026-12-30  Claude Code (Sonnet 5.6)  S6 part 1: offers apply to bills (user: "do recommend": S6 before S5 leftovers)
- **Built:** `Services/OfferEngine.cs` (Discount On Item, On Category, On Invoice Amount); the offer form's items / categories
  and Set Discount Level; line columns OfferDiscount and OfferName (migration 0045); the F12 panel names the offer; a used
  Preference Weightage is refused. `InvoiceLine.Discount` reads hand + offer discount and writes the hand part.
- **Rules from the original (read only, its HDPOSsmartV3 data):** item and invoice offers add up (E-212); an invoice offer is
  shared over the lines by amount; weightage is unique.
- **Choices made, not verified:** a line takes one item or category offer, the smallest weightage first; a flat level gives
  once unless Repeat is ticked; percent repeats cover complete sets only; an edited old bill uses offers valid at its sale time.
- **Difference from the original:** an invoice offer shows in the line's discount and total; the original's screen shows the
  line without it and only the bill total lower.
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1151 PASS, ALL PASS; billing view model gave 10 off at two
  units and none at one; offer form rendered.
- **NOT checked:** the offer form clicked or saved by hand; a restart of the running app with an offer bill on screen.
- **Left in S6:** Buy X Get Y, category quantity, collection, free item offers; coupons-only and customer-collection offers
  (skipped by the engine); apply on basic price; price list upload / export; tax structure tiles; Lower / Raise Tax Rate.

### E-217  2026-12-30  Claude Code (Sonnet 5.6)  S5 returns and exchanges (user: "next start s5")
- **Built:** a cash sales return first pays off the customer's pending invoices, the returned one first, then the oldest
  (D124); only the rest leaves the drawer (migration 0043, invoice payment mode "Return Adjusted", undone when the return is
  deleted; such an invoice cannot be cancelled or deleted before that). Cheque and bank transfer refunds ask the shop's bank
  account (and cheque number, date) and post to that account (0044). View Composite Sales Return on Invoice Details.
- **Behaviour change:** Return Cash now asks "Are you sure, you want to return invoice amount by cash?"; cheque and bank
  transfer need a customer and a bank account under Set-Up > Bank Accounts.
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1145 PASS, ALL PASS.
- **NOT checked:** nothing clicked in the running app (confirm box, bank dialog, View button); not compared with the original.
  The bank dialog's layout is our own: the guide names the fields, the original was not driven.
- **Choices made:** the pay-off applies to Return Cash only (the guide states it for cash); Pay Now's Finance / Exchange tabs
  untouched.
- **Left in S5:** email / SMS of a return (CODE-a2ab2e1a), the pending-invoice screen for Save Advance Amount (D580), the
  "next invoice not below store credit" rule (D416), exchange purchases (old-goods module), Get Weight (D418), BM-2, BM-8.

### E-216  2026-12-30  Claude Code (Sonnet 5.6)  S4 finished (user: "do left items in s4 and complete")
- **Looked at the original (posted messages, nothing saved):** Show Item Manager opens Item Manager searched for the line's
  barcode; Return Selected Item opens New Sales Return locked to that line; Missing Numbers has four tiles (Previous-Next,
  Shift Selected, Shift All, Make Invoice). Location and register are greyed on the reference screenshot.
- **Built:** those three; filling missing numbers (D520) with migration 0041 (the old number stays as Reference Number), one
  transaction and a restart; item level sales executive and commission (D128) with migration 0042, the panel under the grid
  shows only with "Show Invoice Item Level Sales Executive Panel".
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy 1138 lines PASS, ALL PASS (shift and item executive
  included); Missing Numbers, details and the billing panel rendered to PNG from a copy.
- **NOT checked:** any of it clicked in the running app; the shift dialogs and the restart; side-by-side with the original.
  The shift rules come from the guide's two examples; the original was not asked to shift anything.
- **Choice made:** renumbering leaves the stock history of already deleted invoices under their old numbers.
- **Left out of S4:** selling a gift card item (D2-141), loading document (D2-188), email of an estimate (D2-328), Make
  Invoice tile.

### E-215  2026-12-30  Claude Code (Sonnet 5.6)  S4 part 2: Return Selected Item, Finance Agency on Invoice Details
- **Built:** Return Selected Item opens New Sales Return with the invoice picked and what is left of the line
  (`SalesReturnViewModel.StartReturn`); the Finance Agency field and link show the agency payments.
- **Verified:** build 0 errors, 0 warnings. A scratch harness rendered Invoice Details, Change Sales Executive and the
  prefilled return to PNG from a database copy (closes the "not seen on screen" point of E-214 for the look).
- **NOT checked:** clicking the buttons in the running app; saving a return opened this way; an invoice paid by an agency;
  no side-by-side with the original, and what the original does for these two buttons was not looked at.

### E-214  2026-12-30  Claude Code (Sonnet 5.6)  S4 part 1: Invoice Details buttons
- **Built:** Change Sales Executive (link "Invoice Sales Executive Name", tutorial D168; `ChangeSalesExecutiveWindow`,
  `StoreData.ChangeInvoiceSalesExecutive`, commission worked out again); Change Customer on the details window (it said "not built");
  F7 prints the delivery challan (it said "not built").
- **Verified:** build 0 errors, 0 warnings; posting probe on a copy: all pass, with rollback and restart checks for the executive.
- **NOT checked:** the window and the three buttons on screen; no side-by-side with the original.
- **Not built:** item-level sales executive (SmartPOS keeps one per invoice), Return Selected Item, Show Item Manager, Business
  Location, Cash Register and Finance Agency on the details window, missing-number move up/down (behaviour unknown).

### E-213  2026-12-30  Claude Code (Sonnet 5.6)  Unpaid GRN edit on the original (owner approved mouse and save; no SmartPOS code change)
- **Verified on the original:** unpaid GRN: plain Edit = supplier invoice number and date only; Complete Edit = everything.
- **Gap, read in code only:** SmartPOS `GrnManagerView` Edit opens a full edit of a saved GRN.
- **Left in the original:** GRN Hyp-R00005, unpaid, 5.00.
- **NOT done (15 minute limit):** edit after a part payment (Q9), auto batch pick (Q16).

### E-212  2026-12-29  Claude Code (Sonnet 5.6)  Behaviour checks on the original with saves (owner approved; no SmartPOS code change)
- **Answered:** item and invoice offers add up (Q23); preference weightage is unique; reorder quantity = maximum - stock (Q11).
  Details and the data left behind in `QUESTIONS_FOR_ORIGINAL.md`, last section.
- **For S6 / S10:** SmartPOS has not been checked against these three rules.
- **NOT done:** pending GRN edit (Q9) and auto batch pick (Q16): New GRN took no item from posted messages; real mouse not approved.

### E-211  2026-12-29  Claude Code (Sonnet 5.6)  Capture pass on the original (no saves, no code change)
- **Done:** exported from HDPOSsmartV3 (SELECT only) the account lines, stock moves, stored rules, object fields and the 875 report
  definitions; screenshotted the Add Offer form of all seven offer types. Folder `live_parity/CAPTURE_1229`; answers in
  `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md` (last section). SmartPOS sales and purchase return postings match those records (read in code).
- **The original:** started by the agent, posted messages only, one Edit Offer window opened and cancelled, closed again.
- **NOT checked:** anything that needs a save there (Q9, Q11, Q15, Q16, Q23); return refund windows; Close Database.

### E-210  2026-12-29  Claude Code (Sonnet 5.6)  S3b: cash payout from the drawer (Open Cash Register)
- **Done:** tool strip "Open Cash Register" opens its own window (it opened CR Sessions before): Transaction Number ...-CP00001, Date,
  Paying To (only accounts with the new "Allow Transaction from Billing Screen" tick), Cash Amount, Note + Pick Message, Save / Cancel.
  `Services/StoreData.Payouts.cs`: Dr the account, Cr the shop's petty cash, drawer down, in one transaction; listed in the register's
  transactions and Financial Transactions, where delete puts the cash back. A Set-Up journal entry that credits petty cash now asks the
  Cash Register and does the same. Refused: more than the drawer's cash. Right: "Cash Register - Cash Transfer" (none of its own).
- **Choices not measured on the original:** no "register must be started" rule (guide D628 says so); delete returns the cash; the refusal
  above the drawer's cash.
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,121 PASS, 0 FAIL (acceptance: pay 250, delete, restart, rollback). On a copy
  the button was put on the tool strip and the window opened in the running app.
- **NOT checked:** a save from the screen; the "..." picker, Pick Message, the account tick in the Financial Account form, the journal
  entry's Cash Register box.

### E-209  2026-12-29  Claude Code (Sonnet 5.6)  S2 (3): several cards, several food coupons, card terminals
- **Done (from tutorials D479, D481, D483; the original was not driven for these):** General Settings "Use Multiple Types of Credit
  Cards" turns the Card tab into a list with Add / Remove ("Add Card For Payment", approval number required); "Use Multiple Types of
  Food Coupons" does the same for coupons ("Add Food Coupon For Payment"); "Use Multiple Credit Card Terminals" enables Payment Gateway.
  New lists: Credit Card Terminal Manager and Food Coupon Manager (`Views/PaymentSpecs.cs`, tables `card_terminals`, `food_coupons`),
  opened from the "..." buttons. Each card / coupon is its own payment (migration 0040: Terminal, CouponName). A card through a terminal
  with an Account Name is debited to that account.
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,107 PASS, 0 FAIL. Card list in Pay Now on a copy; Add windows and coupon
  list drawn off screen.
- **NOT checked:** the Add windows and the two managers by hand; a sale with several cards saved from the screen. The terminal
  account rule is inferred (D479 shows an Account Name). Receive Payment keeps single fields (D546 shows a coupon list there: not built).
  Express Pay takes neither.

### E-208  2026-12-29  Claude Code (Sonnet 5.6)  S2 (2): finance agency in Pay Now
- **Done:** Pay Now > Approved Pending > Use Finance Agency works (live original, Q24): Agency Name picker, Finance Agency Pending Amount
  (Ctrl+Q), "Allow Customer Pending Also" (else Customer Pending is greyed), customer required, "Consider Credit Limit" of the agency
  checked against its account. The share is a payment of mode "Finance Agency" (migration 0039, `InvoicePayments.FinanceAgency`): it counts
  as received, is not owed by the customer, and is debited to "<agency> A/c". Invoice Settings "Is Use Finance Agency" gates it. Bookings
  refuse it. Approved Pending tab rows tightened and the Ctrl+P / Ctrl+Q hints moved beside the arrows (cut off at 175% scaling).
- **Differs from the original:** the original keeps the invoice "pending" for the agency (PendingAmount 100); SmartPOS shows it as paid by
  the agency, so it never appears in the customer's pending invoices. The original's picker is a manager with Add; ours only picks.
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,095 PASS, 0 FAIL. Tab drawn in Pay Now on a copy (unticked) and off screen (ticked).
- **NOT checked:** a sale through an agency saved from the screen; the picker by hand. Receiving the agency's money (processing fee) is not
  built (receipts part). A sales return of such an invoice refunds as for any sale (the original was not measured).
- **Left (S2):** multiple cards / food coupons / card terminals.

### E-207  2026-12-29  Claude Code (Sonnet 5.6)  S2 (1): card and food coupon commission
- **Done:** `InvoicePayment.CommissionAmount / CommissionCollected / Gross` (migration 0038). Invoice Settings "Collect Credit Card and Food
  Coupon Commission Expense From Customer" now acts in Pay Now: on, only amount less commission counts and "Final Total" shows; off, the
  amount counts in full. The register (card slip, food coupon, transactions) gets the gross. Ledger: Dr Cc/Fc CommissionExpense, Cr the tender
  account; when collected also Dr the tender account, Cr Cc/Fc CommissionCollection. Cancel / delete post none and take the gross back out.
  Bookings post the same pairs. "Default Credit Card Commission Percent" fills the card percent. Card tab rows 24 -> 22 (the Commission row
  was cut off at 175% scaling).
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,082 PASS, 0 FAIL (the original's figures: 149 at 2% = 2.98; 156.84 at 5% = 149.00
  + 7.84). Pay Now on screen on a copy: card 71.58 at 5% counts 68.00; Final Total on the food coupon tab.
- **NOT checked:** an invoice saved from the screen with commission; a booking with commission; card with the setting on in the original
  (inferred); what Ctrl+P fills when the customer pays the commission (it fills the amount due, so the commission stays pending).
  Receive Payment still shows commission only and does not save it (the original's receipts were not measured). Express Pay takes none.
- **Left (S2):** multiple cards / coupons / terminals; finance agency.
- **Left over:** `SmartPOS_S2.bak` in SQL Server's DATA folder.

### E-206  2026-12-29  Claude Code (Sonnet 5.6)  S2: commission and finance agency measured on the live original
- **Done:** no SmartPOS code. Three test sales in the original (Hyp-I00016 to I00018), agency "QA Test Agency" added, collect-commission
  setting turned on and back off. Findings in `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md` (Q24).
- **SmartPOS today (read in code, not run):** commission is shown but never counted or saved; `inv.card_commission_from_customer`,
  `gen.card_types`, `gen.card_terminals`, `gen.coupon_types`, `inv.finance_agency` act on nothing; "Use Finance Agency" is greyed.
- **Next:** build commission (amounts, payment row, two or one ledger pairs, register gets the gross amount), then multiple cards /
  coupons / terminals, then finance agency. The owner has not yet said to start building.
- **Gotchas:** original's Set-Up tiles and the Settings buttons need a real click (computer-use full control); everything else takes
  posted messages. Its Pay Now tabs are clicked with `[HD]::Mouse` on the SysTabControl32.

### E-205  2026-12-29  Claude Code (Sonnet 5.6)  Proof pass of P1b and S1 in the running app
- **Done:** ran SmartPOS on a copy of the database, driven by UI Automation and posted keys (no mouse), signed in as Admin.
  Six defects found and fixed: Get Weight did not close on Esc; its disabled OK did not look disabled (and was enabled when empty);
  Quantity Total added the weight of a measured line (the original counts it as 1, `live_parity/S1/27, 29`; only the billing screen
  number changed, saved documents keep the sum); "Additional Receipt Printers" was greyed until the second receipt box was ticked
  (the original keeps it enabled, `STEP0/bl_edit.png`); Manage Printer Setting's left list was unreadable at 150% scaling
  (`GridAutoSize` fixed widths are screen pixels); after "Yes, create new setting" then Cancel, the location form kept the old name, so
  Update would have undone the new setting. Also: "Document Type :" colon was cut off; the Yes / No box now has the information icon;
  `FormBits.Tile` buttons have accessible names; the location form's button reads "Update (F8)".
- **Checked in the running app:** barcode twice = one line qty 2; Item Name "Br" suggests Brown Sugar with picture, "Sugar" suggests
  nothing; Get Weight 2.5 Kg = 320.00, Esc adds nothing; Manage Printer Setting, the system-setting question, Edit Report Format,
  Additional Receipts Printer Manager and Add a new printer open and look right. Build 0 / 0; posting-probe on a fresh copy 1,067 PASS.
- **NOT checked:** Copy / Clear / Reset buttons, saving an additional receipt printer on screen, printing, scale labels on screen.
  The original's Additional Receipts manager shows one tile (View Printer) where we show Add / Edit / Delete (tutorial D377); left as is.
  "Is Printed With Estimate" is stored but estimates do not print additional receipts.
- **Gotchas:** offscreen renders hide DPI and Esc faults; check windows in the running app. In the driver script do not name a
  function `Sp` (alias of Set-ItemProperty).
- **Note:** commit `f9c004e3` ("F3: implement End Cash Register feature...") holds only bin/ and obj/ files, no source.
- **Left over:** `SmartPOS_QA.bak` in SQL Server's DATA folder (with the F1, P1b, S1 ones).

### E-204  2026-12-28  Claude Code (Sonnet 5.6)  S1: Get Weight and weighing scale labels
- **Original (posted messages, nothing saved, test bill cancelled; pictures `live_parity/S1/20-30`):** scanning an item that is measured at
  sale (T00001 Zespri Potato, T00003 Zespri Banana) opens **Get Weight**: Code, Name, Unit Price (red), "Enter Weight :" + unit, "Price For
  Weight :" (right-aligned, bold), OK (disabled until a weight is entered). Weight 2.5 shows price 60.00 (24.00 each); a price shows the
  weight. Enter adds the line with that weight; the same item scanned again merges (2 Kg + 1 Kg = 3 Kg, total 90.00); Esc adds nothing.
  Over the stock it asks "Negative Stock Warning Message" first (No leaves the bill empty). "Quantity Total" stayed 1 for 3 Kg of one line.
- **SmartPOS:** new `Views/GetWeightWindow.cs` + `DialogService.GetWeight`; `BillingViewModel.AddProduct` asks it for items with
  `MeasuredAtSale` (not Use Measuring denomination). `ProductCatalog.ScaleLabel` reads a scale label by the General Settings values
  (prefix length, item length, qty length, decimals, checksum length, includes prefix) from D391 and adds the item with that weight when the
  item is measured at sale AND uses the weighing scale.
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,067 PASS, 0 FAIL (3 new scale-label checks); Get Weight drawn off screen and compared by eye.
- **NOT checked:** the scale label layout is from the guide only (the original has no scale item and no scale barcode setting on); whether
  "includes prefix" means the item barcode in the item holds the prefix is a guess; no real scale / COM port; SmartPOS not run on screen;
  "Quantity Total" for weighed lines is not copied (original showed 1); Phoenix scale, price-for-weight typing rules of the original box
  (posted backspace did not clear its box) not matched.
- **Left over:** `SmartPOS_S1.bak`.

### E-203  2026-12-28  Claude Code (Sonnet 5.6)  S1: entry boxes checked on the live original
- **Original (posted messages only, nothing saved; the test bill was cancelled, Hyp-I00016 unused). Pictures in
  `HDPOS_Investigation/live_parity/S1/`:** a barcode scanned twice gives one line with quantity 2 (01, 02). The Item Name box
  suggests names that START with the text ("Bri" lists the four Britannia items, "Bread" lists none although two names hold it;
  11, 13, 14), fills the box with the first one and shows the item picture; Down + Enter adds the second one with quantity 1 (03-05).
  An unknown barcode asks `Item not found with barcode "ZZ999". Do you want to add this item ?` Yes / No (06). No item in its data
  has a search code, and none is auto batch, so Search Code and the auto-batch rule were not tested there.
- **SmartPOS:** barcode merge, the unknown-barcode question and the picture popup already matched. Changed: the Item Name suggestions
  now match the start of the name (`ProductCatalog.Search(nameStartsWith: true)`, only from the Item Name box; pickers and Search with
  Stock still match anywhere, not tested in the original).
- **Checked:** build 0 / 0; posting-probe on a fresh copy 1,064 PASS, 0 FAIL (new check for the prefix rule). Copy dropped. Ledger: no row changed (BM-1 was set by mistake and put back to VERIFY).
- **NOT checked:** SmartPOS was not run on screen; weighing items, EAN-13 labels and denominations (rest of S1) not touched; after
  Item Name Enter the original's caret went to Search Code (seen once, maybe a side effect of posted keys) - not copied.
- **Gotcha:** in the original, a posted Enter can reach a focused toolbar tile: once it opened "Change Business Location Warning
  Message" (closed with Do Nothing). Click the box first or avoid Enter on an empty box.
- **Left over:** `SmartPOS_S1.bak` in SQL Server's DATA folder.

### E-202  2026-12-28  Claude Code (Sonnet 5.6)  S1 (part): Has Auto Batch takes the earliest expiry
- **Done:** `BillingViewModel.AutoBatch`: an item with Has Auto Batch (and not Has Manual Batch) adds the batch that expires first and has stock left
  without opening Select Item With Batch; it still asks when the batches in stock have different sales prices (tutorial D700, rule [S]).
- **Checked:** build 0 errors, 0 warnings only.
- **NOT checked:** no probe, not run on screen, the live original was not tested (its data has no auto-batch item, C10 / Q16). The rest of S1
  (see MASTER_PLAN S1) is NOT started. Ledger not changed.

### E-201  2026-12-28  Claude Code (Sonnet 5.6)  P1b: Printer Settings and Additional Receipt Printers
- **Done:** migration 0037 (own tables `PrinterSetting`, `PrinterSettingFormat`, `AdditionalReceiptPrinter`, column `BusinessLocations.PrinterSettingId`;
  the empty `PrinterSettings` / `AdditionalReceiptses` of migration 0014 are NOT used, a first try with those names failed). `Models/PrinterSetting.cs`
  holds the two system settings (Default_Laser 38 rows, Default_Text 35 rows, copied from the live original's database, SELECT only).
  `Services/StoreData.Printing.cs`: every change goes through it and is saved at once. A location with no setting gets "<shop>_Printer Setting"
  (copy of Default_Laser, Sales Invoice = default invoice report). `Views/PrinterSettingWindows.cs`: Manage Printer Setting (Add, Edit, Delete,
  Clone, Show All Business Location; Edit Report Format, Copy Selected / All To, Clear, Reset Selected / All; 15 rows a page, Next Page),
  Edit Report Format, and on a system setting the Yes / No question "You cannot modify report format in System Printer Setting. Do you want
  to create new setting for current business location ?" (Yes makes a copy for the location and uses it). `Views/AdditionalReceiptWindows.cs`:
  Additional Receipts Printer Manager (Active / Inactive / Show All, search, Add / Edit / Delete). Edit Business Location: Printer Setting "..." ,
  "Invoice Printer Settings" and "Additional Receipt Printers" now work. `ReportRunner.InvoiceReport(store, location)` uses the location's
  Sales Invoice format (print, preview, PDF, mail, file, Format And Printer Setting); active additional printers ticked "with invoice" print
  their copies after the second receipt. Icons `ps_*` from `python -I Assets/Toolbar/make_icons.py printersetting`.
- **Also fixed (was lost before):** Add / Delete Business Location and the Edit form were never written to the database (only warehouses and
  cash register edits were). They call `PersistLocations()` now.
- **Checked:** build 0 errors, 0 warnings. posting-probe on a copy: 1,063 PASS, 0 FAIL (16 new checks: system settings, per-location setting,
  refusals on system settings, edit / clear / reset / clone / copy, delete rules, restart persistence, invoice report choice, additional
  printers, new location). The three windows drawn off screen to PNG and compared by eye with `live_parity/STEP0/bl_*.png`.
- **NOT checked:** side by side with the live original (ledger stays BUILT_UNPROVEN); a real print to a printer; the windows opened from the
  running app with the mouse; Copy / Clear / Reset confirm wording (taken from tutorial D565, not the live app); Additional Receipt Add form
  wording (from tutorial D377); the "token" printers are stored but nothing prints them yet. Estimate, Advance Booking, Cash Register and the other
  document types still print through built-in slips, not through the setting's report format (no report layouts exist for them).
- **Gotchas:** never `Show()` a window from a test program (it appears on the user's screen and a hidden hang followed); render offscreen:
  put the content in a `Border`, Measure / Arrange, `RenderTargetBitmap`. A test program needs `_resourceAssembly` set by reflection so
  `/Assets/..` pack URIs resolve. The posting-probe refuses the saved database name, so leave `connection.json` alone.
- **Left over:** `SmartPOS_F1.bak` and `SmartPOS_P1b.bak` in SQL Server's DATA folder (admin rights needed to delete). Copy database dropped.

### E-200  2026-12-28  Claude Code (Sonnet 5.6)  P1a: printing and files
- **Done:** Pay Now Save & Print shows "Format And Printer Setting" when "Ask For Print Format..." is on (Express Pay never
  asks); Business Location second receipt prints on its printer and format after a printed sale; File Setting writes each
  saved invoice and sales return as PDF (page pictures, `Services/PdfFile.cs`, no new package) or XML; report format and
  printer lists on the location form; reprint from invoice manager / details prints straight to the default printer.
- **Bug fixed:** 14 Business Location fields (File Setting, ESIC, LBT, CST, PT, Fax, Service Tax, Udyam, FSSAI) were never
  saved and were lost at each start. Migration 0036. Anything typed in them before this is gone.
- **Checked:** build 0 errors, 0 warnings. posting-probe on a copy: 1,047 PASS. On a copy: PDF and XML files written and read;
  bad path reports and keeps the sale; Pay Now shows the window, prints, asks for and prints the second receipt; Express Pay
  shows no window and writes its file.
- **NOT checked:** "Do not print"; the location form pickers by hand; reprint on screen; sales return file from the return
  screen (only through the same method from a harness); a real receipt printer. PDF text is not selectable (owner saw the
  choice; recommended option taken).
- **Left (P1b):** Printer Setting profiles and Additional Receipt Printers.

### E-199  2026-12-28  Claude Code (Sonnet 5.6)  S3: End Cash Register and Empty Cash Register
- **Done:** tool-strip End Cash Register opens `EndCashRegisterWindow` (Cash Amount, Select Denomination, Note, Pick Message,
  Save / Cancel), moves the counted cash to the location's master register as a transfer marked "Ended CashRegister" and says
  "Cash Register Closed Sucessfully." (`StoreData.EndCashRegister`, `BillingViewModel.EndCashRegister`). Add New Cash Transfer
  with "Empty Cash Register" now shows the Adjustment Cash Register and the Missing Cash / Card / Total amounts (layout from the
  live original, `live_parity\STEP0\S3_02_empty_mode.png`); the cash and unticked slips left over go to the adjustment register as
  a second transfer (`StoreData.SaveWithMissing`). Cash transfers now keep their Note (migration 0035, Transfer Cash Note column).
- **Checked:** build 0 errors, 0 warnings. posting-probe on a copy: 1,045 PASS, 0 FAIL (new checks: End marks and note, same after
  a restart, no account entries, Empty sends and keeps the missing part, non-adjustment register refused). Both windows rendered
  to images from a test program and compared with the guide pages and the original's screenshot.
- **NOT checked:** the windows were not clicked by hand; the End Cash Register tile on the real tool strip; printing; what the
  original does when the counted cash differs from the drawer (Q21): here the counted cash moves and the rest stays in the register.
- **Gotchas:** register changes are saved with `PersistLocations()`; in a test, cash put into a drawer by hand breaks the
  drawer-versus-accounts check unless it is taken out again. Left over: nothing (all test databases dropped).

### E-198  2026-12-28  Claude Code (Sonnet 5.6)  F2: stored settings and flags now act
- **Done:** service items keep no stock (`ProductCatalog`, `Product.IsServiceItem`). "Negative Stock Warning Message" asks
  Yes/No before an item goes on the bill and when F2 raises the quantity; without the new right "POSMain - Accept Negative
  Stock" it has only OK and blocks (`BillingViewModel.StockAllows`). "Scanning with Label Allow only From Current Warehouse"
  filters and refuses other warehouses' labels. New probe checks in `tools/posting-probe`.
- **Checked:** build 0 errors, 0 warnings. posting-probe on a copy: 1,037 PASS, 0 FAIL. On screen on a copy: Yes/No box (No, Yes),
  F2 box, and as kasun with the right denied the OK-only box. Copy dropped, saved connection restored.
- **NOT checked:** Add Labels window on screen; phone length and spot-discount limit (already built, not re-tested); purchase
  return of a service item. "POSMain - Accept Expired Batch" not built (no guide).
- **Limit:** stock is checked when an item goes on the bill, not when a held or cloned bill is picked and saved.
- **Left over:** `SmartPOS_F1.bak` in SQL Server's DATA folder (no access to delete it).

### E-197  2026-12-28  Claude Code (Sonnet 5.6)  F1: one copy at a time
- **Done:** a second start shows "SmartPOS is already running." with OK and closes, before it touches the database
  (`App.xaml.cs`, mutex `Global\SmartPOSv1.Running`). The restart after Restore Database releases the mutex first
  (`App.AllowNextCopy`, `Views/DatabaseActions.cs`). `StoreData.KeepsOpenBill` removed: only one copy can run.
- **Owner correction:** the planned refusal of a second computer (KNOW-10) was never asked for. It is not built; the row is
  POST_RELEASE and the plan and build prompt say so. Two computers on one database can still overwrite invoices (KNOW-02).
- **Checked:** build 0 errors, 0 warnings. On a copy of the database (dropped afterwards, saved connection restored): second
  start shows the box, first copy stays; the box closed with the window's close command; after a Task Manager kill the next
  start opens. Box next to the original's: `live_parity\KNOW-01`.
- **NOT checked:** the restart after Restore Database; a second Windows user; pressing OK with a real click or key.
- **Left over:** `SmartPOS_F1.bak` in SQL Server's DATA folder (no access to delete it). `bin/` and `obj/` are tracked and
  show as modified after a build; not committed.

### E-196  2026-12-28  Claude Code  Step 0 closed: Q17, Q22, Q23 answered with live saves
- **Done:** with the owner's approval, made small test saves in the live original. Q17: Financial Transactions makes JV or
  CP from the chosen accounts; petty cash to expense is saved as "Cash Payment". Q22: Open Cash Register (tool-strip button)
  makes the same Cash Payment, and its Paying To list shows only accounts with "Allow Transaction from Billing Screen".
  Q23: a second Discount On Item offer for the same item and quantity is refused at save. Answers are in
  `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md`; C11 and the new offer row are in `CONFLICTS.md`; Step 0 is marked DONE in BUILD_PROGRESS.
- **Live data left:** account QA Test Expense (Dr 2.00), Hyp-CP00001 and Hyp-CP00002 (1.00 each), offer "QA Offer A 5 off Amul"
  (inactive). The tool strip was put back (Open Cash Register added and removed). The test bill with the offer was cancelled, not saved.
- **Checked:** each result read back from `tbl_DYN_FATransactions` / `tbl_DYN_CashRegisterTransactions` (SELECT) and screenshots
  `Q17_*`, `Q22_*`, `Q23_*` in `live_parity\STEP0`. No SmartPOS code changed, no build run. Original left at billing.
- **NOT checked:** Q4 (skipped by the owner); an item offer together with a category or invoice offer on the same line.
- **Gotchas:** grid cells in the original's offer form need a real double-click to open the cell editor; then WM_SETTEXT on the
  EDIT that appears, and a click elsewhere to commit. Posted WM_CHAR does not reach the grid. The tile left of the offer item grid is
  Excel import (it opens a file box).

### E-195  2026-12-28  Claude Code  Step 0: questions answered from the live original and its database
- **Done:** Q11 answered with the real mouse (owner allowed it). Q3, Q6, Q8, Q9, Q10, Q12 to Q16, Q18 to Q21 answered in full
  or in part from the original's own SQL Server database (SELECT only) and screens. Knowledge written into
  `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md` (answers), `docs/knowledge/CONFLICTS.md` (new "Settled on the live original"
  table) and `docs/knowledge/SETTINGS.md` (§8 answered, new §9 storage levels).
- **Key findings:** settings are rows in `tbl_DYN_ConfigSettings`; about 190 per database, 37 per computer (key starts with the
  computer id, e.g. Ask For Print Format), 26 per login. Invoice cost is the item's purchase price with tax at sale time, not FIFO.
  Returns post normal double entry. Paid GRN: only supplier invoice number and date can be edited. Default number has no fiscal year.
- **Checked:** every answer cites a screenshot in `F:\HDPOS_Files\HDPOS_Investigation\live_parity\STEP0\` or a SELECT on the
  live database. Nothing saved: Assign ReOrder Quantity closed with Cancel, Edit GRN closed with Close + Yes (close without save).
- **NOT checked:** Q4, Q17, Q22, Q23 and the parts listed under "Still open" (new saves or a second printer needed).
  I did not decode the base64 setting values; some hold keys.
  No SmartPOS code changed, no build run. Original left running at billing.
- **Gotchas:** the original's database is `HDPOSsmartV3` on `localhost\SQLEXPRESS` (see `HD.Settings.Config`), not the
  `Database.db3` file. Set-Up tiles in the original stop reacting to posted clicks after a while; a real-mouse click works, but
  only use it with the owner's consent, and check first that the window under the pointer belongs to the HDPOS process.
  In PowerShell, `$s` and `$S` are the same variable.

### E-194  2026-12-28  Claude Code  Step 0: Q2, Q5, Q7 answered on the live original
- **Done:** owner approved live sales for Q2, Q7, Q11. Answers and paths at the end of `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md`.
  Express Pay and reprint print straight to the Windows default printer, even with "Ask For Print Format..." ON; only Pay Now >
  Save & Print shows "Format And Printer Setting". Round off step 1: 101.40 becomes 101.00 (round off -0.40), receipt shows 101.00.
- **Live data changed:** invoices Hyp-I00013, Hyp-I00014, Hyp-I00015; stock Amul Butter -2, Corn Flakes -1. Invoice settings
  were changed and restored (Ask OFF, round off 0.01). The original was closed and restarted once (Yes on "Do you want to close
  the application ?").
- **NOT checked:** Q2 step 4 (only one printer on this PC); Q11: Set-Up tiles stopped opening from posted clicks (page 1 and 2,
  also via the Set-Up search); cause unknown. No SmartPOS code changed, no build run. Original left running at billing.
- **Next:** Q11 needs the owner's click or the real mouse; then Step 0 is close to done (rest need more live writes).

### E-193  2026-12-27  Claude Code (Sonnet 5.6)  Step 0 started: checks on the live original
- **Done:** started the original (Continue Trial; 13 days left, key ends 08 Jan 2027). Q1: a second start shows a title-less box
  "HDPOSsmartV2.SA is already running" with OK (no full stop) and ends; the first copy is untouched. Captured, read-only:
  Set-Up hub pages 1, 3, 4, Settings hub, Business Locations list, View / Edit Business Location, Additional Receipts Printer
  Manager, Manage Printer Setting, Edit Report Format (system setting refusal box and the editable window).
  Answers and paths: `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md` (end of file). Created `docs/architecture/BUILD_PROGRESS.md`.
- **Checked:** live, with posted messages only. A wrong click opened "Enter License Key" once; I closed it with Esc, nothing entered.
  Nothing was saved: Cancel on Edit Business Location, No on the system-setting box, Cancel on Manage Printer Setting.
- **NOT checked:** Q1 with another Windows user or a tray copy; Q2 to Q23 (live sale or save needed); "Format And Printer
  Setting" window; no SmartPOS code changed, no build run. The original is left running at billing (pid 54188).
  Open window Set-Up > Business Locations was not closed: see next line.
- **Next:** owner approves which live sales/saves are allowed (start with Q2 Express Pay, Q7 round off, Q11 reorder), then
  continue Step 0, or says Step 0 is enough and F1 starts.

### E-192  2026-12-27  Claude Code (Sonnet 5.6)  Build prompt
- **Done:** `reports/MASTER_PROMPT_BUILD.md` (one part per session); second start shows "SmartPOS is already running."
  (owner's wording of the behaviour) in `plan.py`. The second-computer refusal is kept; the owner did not object.
- **Checked:** plan regenerated. No application code changed, no build.

### E-191  2026-12-27  Claude Code (Sonnet 5.6)  Owner decisions applied to the plan
- **Goal:** owner: one computer; offline mode yes; SMS service on hold; "this is offline device"; SQL Server installed by hand.
- **Done:** ledger rows for multi-computer, disconnected mode, SMS, schedules, unbuilt email and online services set
  POST_RELEASE with a note; KNOW-10 (refuse a second computer) and KNOW-11 (header register switch, D622) added;
  `plan.py` / `MASTER_PLAN.md` updated, S15 removed; DAY_STORIES holes H-06, H-08, H-10 closed.
- **Read as:** "offline mode" = the program works with no internet on one computer, not the original's client that syncs
  to a server. A grep found no network use except the database and the invoice email; NOT tested with the network off.
- **Left over / next:** build F1, F2, S3 when the owner asks. No application code changed.

### E-190  2026-12-27  Claude Code (Sonnet 5.6)  Planning passes 3 (part) and 4: master plan
- **Done:** cards D408, D589, D622, D628 read from page images; `docs/architecture/MASTER_PLAN.md` (from
  `tools/parity/plan.py`); ledger dependencies; questions Q21-Q23; `BUILD_PLAN.md` points to the plan.
- **Checked:** the plan script asserts every ledger row is in one slice or listed outside. NOT checked: most guide cards
  behind the slice rules, the placement of each row (by title and file), no build, no run, original not started.
- **Left over / next:** owner decisions (number of computers, offline, SMS, devices, installer); then build F2 and S3.
  Deepen a slice's cards before building it.

### E-189  2026-12-27  Claude Code (Sonnet 5.6)  Planning pass 2: day stories
- **Done:** `docs/architecture/DAY_STORIES.md` (holes H-01..H-13); two ledger rows set BUILT_UNPROVEN.
- **Found (read in code, NOT run):** Open and End Cash Register buttons only open the session list (no money moves);
  offers are not applied; two computers on one database overwrite each other.
- **Checked:** code and guide cards read. NOT checked: no build, no run, original not started.
- **Left over / next:** Pass 3, then Pass 4.

### E-188  2026-12-27  Claude Code (Sonnet 5.6)  Planning pass 1: ledger joined with the knowledge
- **Goal:** `reports/MASTER_PROMPT_PLAN.md`, plan only.
- **Done:** `docs/architecture/CROSSWALK.csv` and `PLAN_PROGRESS.md`; `tools/parity/crosswalk.py` and its map; `ledger.py add`
  marks KNOW-* rows as source `knowledge`; new and corrected ledger rows (see PLAN_PROGRESS.md). No application code changed.
- **Found (read in code, NOT run):** `InvoiceRepository.UpsertSalesInvoiceAsync` deletes by number then inserts, and the next
  number is kept in memory, so a second computer on one database can erase an invoice (KNOW-02). Stock is saved as an
  absolute value (KNOW-03). Service items move stock (KNOW-04).
- **Checked:** crosswalk script runs with 0 problems; D366 p5 and D511 p2 page images opened. NOT checked: the title
  matches against guide pages; no build, no run, original not started.
- **Left over / next:** Pass 2 (day stories).
- **Note:** E-187 was written inside the entry template's code block above; it is left where it is.

### E-186  2026-12-27  Claude Code (Sonnet 5.6)  Knowledge pack about the original
- Added `docs/knowledge/START_HERE.md` and `SOURCES.csv` (706 guides: 696 with page images, 55 with crops, 650 with a
  topic) and `docs/original-evidence/` (2,960 files, 126 MB, copied from `HDPOS_Investigation` by
  `tools/knowledge_pack.py`; one vendor default password removed from a tutorial text). Master prompt points at them.
- Not checked: the evidence was copied, not reviewed file by file; images were not searched for passwords. Not pushed.

### E-185  2026-12-27  Claude Code (Sonnet 5.6)  Master prompt rewritten for a cloud AI (knowledge only)
- `reports/MASTER_PROMPT_FULL_PARITY.md` now asks a cloud AI, with no original app, to read the guides in
  `reports/reference-docs2-extract/` (696 with page images) and write `docs/knowledge/` and `docs/architecture/`,
  with no code changes. The earlier version is in commit abcdbc9e.
- Confirmed in code: `DialogService.PrintInvoice` prints to the Windows default printer and Printer Setting is not
  built (D2-019). Not checked: how the original picks the Express Pay printer.

### E-184  2026-12-27  Claude Code (Sonnet 5.6)  Master prompt for full parity
- Wrote `reports/MASTER_PROMPT_FULL_PARITY.md` at the user's request. No code changed.
- Seen while checking their examples (not tested against the original): SmartPOS lets a second copy start (the mutex
  in `App.xaml.cs` only decides which copy keeps the unsaved bill); this PC's Windows default printer is "Microsoft
  Print to PDF", so which printer the original uses for Express Pay still has to be checked. About 263 guides are
  `UNVERIFIED` in `reference-docs2-full-gap-list.md` and have no ledger row.

### E-183  2026-12-27  Claude Code (Sonnet 5.6)  Bank transfer rows read (follow-up to E-182)
- On the copy, after the on-screen save: SP-TD00001, no to-register, bank 1000234567, cash 1,000.00, card 1,280.50,
  drawer 4,650.00, 4 account entries 2,280.50 debit = credit, no card slips left. Only the Transfer Cash list and its
  Delete tile remain unchecked on screen.

### E-182  2026-12-27  Claude Code (Sonnet 5.6)  Daily screens run; Cash Transfer to a bank built
- **Run on a database copy:** sale (Pay Now 149), GRN of 5, Composite Sales Return for cash, Manage Stock and Manage
  Cash Register views, Cash Transfer. Stock 42 -> 41 -> 46 -> 47 and drawer 5650 -> 5799 -> 5650, as expected.
- **Gap found and built (D2-353, tutorial D636):** Add New Cash Transfer showed To Bank but refused every save with
  "Please specify 'Adjustment Cash Register'". It now saves to a bank account: `SaveCashTransferToBank`, migration
  `0034_cash_transfer_bank.sql`, journal Petty Cash / Credit Card A/c to the bank, delete gives cash and card slips
  (with their dates) back. The bank lists were hard-coded sample names; they now come from Set-Up > Bank Accounts.
  Without an account it says "Please specify 'Bank Account'." (our wording; the original's was not checked).
- **Checked:** posting probe 1033 ALL PASS; app build 0/0 into a scratch folder (`bin` was locked by a SmartPOS I did
  not start); on the copy, through the window: refused without an account, then 1,000.00 cash and 1,280.50 card to
  account 1000234567.
- **NOT checked:** the database rows and the Transfer Cash list after that save on screen (the script failed to read
  them, then another SmartPOS had started on the test copy, so I stopped; the probe covers entries and delete); the
  window against the original; cheques and food coupons in a transfer (not built); the printed slip.
- **Test copy left in place:** `SmartPOS_test_E112ui` was not dropped, because a SmartPOS started at 10:56 (not by me)
  was still connected to it. `connection.json` is back on "SmartPOS". Close that window, then drop the copy.
- **Not pushed. Not mine, left uncommitted:** `Assets/Toolbar/make_icons.py`, `logo_round.png`, `__pycache__`.

### E-181  2026-12-27  Cursor (Composer)  New cart badge placed on the billing header
- **Goal:** User asked to place the new logo on the main window as well, fitted to that screen.
- **Done:**
  - Redrew `logo_round()` in `Assets/Toolbar/make_icons.py`. Same outline cart as the app icon, handle on the right,
    inside the existing metal ring and a red disc. Cart is scaled to 64% so the handle and wheels stay inside the circle.
  - Wrote `Assets/Toolbar/logo_round.png` only. Did not rerun the full tile generator.
  - `MainWindow.xaml` still shows that file at 62px with "SmartPOS v1" under it. Login window uses the same file.
    A store logo from Settings still replaces the badge.
- **Checked:** `dotnet build SmartPOSv1.csproj` 0 errors, 0 warnings (**verified**). PrintWindow of the login window
  shows the new round badge (**verified**). Signed in and PrintWindow of the billing window shows the same badge in
  the header, left of the store name (**verified**). Did **not** set a custom store logo. Did **not** capture the
  About window.
- **Left over / next:** none for this badge.

### E-180  2026-12-27  Cursor (Composer)  App icon redrawn to the outline cart the user picked
- **Goal:** The E-178 filled cart and pixel cart were rejected. The user asked for the third screenshot: a white outline cart with a grid basket on a red tile, readable on the taskbar and in Explorer.
- **Done:**
  - Redrew `app_mark` in `Assets/Toolbar/make_icons.py`. Plate is red, about `#92050C` at the top and `#D4242B` at the bottom. Cart is a white outline: short handle on the right, grid basket, lower rail, two solid wheels.
  - Sizes 16, 20, 24 and 32 are drawn in `_small_mark` on the pixel grid. A downscaled outline closed the basket at those sizes.
  - Regenerated `Assets/logo.png` and `Assets/app.ico` (PNG frames 16, 20, 24, 32, 40, 48, 64, 96, 128, 256).
  - Header `logo_round.png` and `MainWindow.xaml` were not changed. The header badge still has the handle on the left.
- **Checked:** `dotnet build SmartPOSv1.csproj` 0 errors, 0 warnings (**verified**), after the running SmartPOS process was stopped because it locked the EXE. Extracted EXE frames 16, 24, 32, 48 and 256 show the outline cart (**verified**). Login window `SmartPOS v1`: `WM_GETICON` returned small and big handles; PrintWindow of that window shows the new cart on the title bar (**verified**). Did **not** capture the live taskbar, Start menu or Explorer (full-screen capture is forbidden). Did **not** sign in.
- **Left over / next:** Restart SmartPOS to load the new EXE. If a pinned shortcut still shows the old art, unpin and pin again so Windows drops the icon cache. The previous SmartPOS process was stopped with Stop-Process, so close-backup did not run for that exit.

### E-179  2026-12-27  Claude Code (Sonnet 5.6)  Booking Edit / Convert / Cancel / Delete run; three tiles drawn
- **Run in the app on a database copy (advance 10, 20, 30, 40):** Edit booking 1 (one more item, 5 more paid): same
  number, total 298.00, advance 15. Convert booking 2: Pay Now asked for 129.00, invoice SP-I00012, booking closed.
  Cancel booking 3: marked canceled. Delete booking 4: row gone. Delete of the invoiced booking: refused. Drawer cash
  5650 -> 5750 -> 5755 -> 5884 -> 5854 -> 5814, as expected at each step. Copy dropped, connection.json on "SmartPOS".
- **Tiles:** new `su_advance_bookings` (calendar, red arrow), `sim_book_invoice`, `sim_book_cancel` after the
  original's. `sim_clone` / `sim_cancel` are unchanged for the other windows.
- **NOT checked:** the new tiles inside the running app; the printed booking slip; journal entries on screen (the
  posting probe covers them); Edit / Cancel with a customer or non-cash money.
- **Gotcha:** `make_icons.py setup` or `sim` rewrites every tile on this PC (another Pillow rendering). Restore the
  ones you did not mean to change.
- **Shared tree:** Cursor's E-178 (app icon) is uncommitted in the same files; only this entry's lines were committed.

### E-178  2026-12-27  Cursor (Composer)  App icon redrawn for taskbar, Start and title bar
- **Goal:** User asked for a more premium, visible app logo that stays intact on the taskbar and Start menu.
- **Done:**
  - Redrew `app_mark` in `Assets/Toolbar/make_icons.py`: crimson squircle, filled white cart, dark rim.
    Sizes 16/20/24/32 use a pixel cart so the mark does not collapse. ICO now holds 16, 20, 24, 32, 40, 48,
    64, 96, 128 and 256 as PNG frames, written by `_write_ico`.
  - Regenerated `Assets/logo.png` and `Assets/app.ico`.
  - Added `Infrastructure/NativeAppIcon.cs`. `App.xaml.cs` watches every window and sets the DPI-matched
    small/big ICO frames. WPF `Window.Icon` still uses `logo.png` as the fallback.
  - Header `logo_round.png` and `MainWindow.xaml` were not changed.
- **Checked:** `dotnet build` 0 errors, 0 warnings (**verified**). Extracted EXE frames 16/24/32/48/256
  (**verified**): 16px is a cart, not the old white blob. Login window `WM_GETICON` returned 16×16 and 32×32;
  PrintWindow of that window shows the cart on the title bar (**verified**). Did **not** capture the live
  taskbar or Start menu (full-screen capture is forbidden). Did **not** sign in. SmartPOS was closed after
  the login capture.
- **Left over / next:** If a pinned shortcut still shows the old art, unpin and pin again, or restart Explorer
  so Windows drops the icon cache.

### E-177  2026-12-27  Claude Code (Sonnet 5.6)  Advance Booking compared with the original; repeated document numbers
- **Original (user approved, was idle):** ticked Settings > General > Advance Functionalities > "Enable Advance booking
  Management", Apply; opened Set-Up > Advance Bookings (page 4) with one real double-click and looked; opened Pay Now
  on an unsaved bill (F6 / F7 buttons seen, not pressed), cancelled it; unticked the box, Apply. Pay Now then showed no
  booking buttons again. No booking, sale or other record was saved. It is left running at billing.
- **SmartPOS brought to match:** window title "Advance Bookings"; "Creation From / To Date" starting today, "Show
  Deliveries of Date" + "Apply Delivery Date" + "On Exact Date", then "Show only Open Booking Documents" (new
  `TablePageSpec.DateRangeStyle` and `Deliveries`); the original's 16 columns (tax, item qty, login, mobile, email and
  the rest; a booking now keeps the login); tiles in its order with its names; the Set-Up tile sits before Time In
  Time Out. Pay Now's two booking buttons already matched.
- **Bug fixed (old, not only bookings):** a save through `StoreData.PersistTables` wrote a list's rows but not its
  number counter, so after a restart the next document repeated a number (seen: two SP-AB00001).
  `ReplaceTableAsync` now writes the counter in the same transaction. Posting probe got one check for it.
- **Checked:** build 0/0; posting probe 1009 ALL PASS; on a database copy F6 and F7 saved a booking each, both
  listed, "On Exact Date" showed only the exact one; copy dropped, connection.json on "SmartPOS". The working
  database's counters agree with its rows. Pictures: `HDPOS_Investigation/live_parity/E-177_advance_booking/`.
- **NOT checked:** an original booking row (its list is empty: date format, Yes/No look), the Delivery Details window
  and printed slip against the original, what its unnamed orange tile does (left out), "Apply Delivery Date" with a
  different day, Edit / Convert / Cancel / Delete tiles on screen.
- **Still differs:** our pictures for the Set-Up tile, Convert and Cancel are not drawn like the original's.
- **Test artefact:** one "DialogResult can be set only after Window is created" in error.log at 10:04 came from the
  script pressing OK on the batch picker after it had closed.

### E-176  2026-12-27  Claude Code (Sonnet 5.6)  Pay Now compared with the original
- **Original (read only, user said yes):** signed in as HDAdmin with no password window. Added T00071 to an unsaved
  bill, opened Pay Now, pressed Cancel, then Cancel Invoice (Yes) to clear the bill. Nothing saved, deleted or posted;
  no setting changed. It is left running on the billing screen.
- **Seen:** same fields and buttons as SmartPOS; the cursor starts in Amount Received; two-line button captions are
  centred. The booking buttons do not show, so Advance Booking is off there.
- **Fixed:** `TintButton` now centres captions written as their own TextBlock (7 Pay Now buttons, 1 in
  StockDocumentWindow).
- **Correction to E-175:** SmartPOS does put the cursor in Amount Received when Pay Now opens (checked by typing
  straight after opening, on a database copy). The note there came from a test script that moved first.
- **Checked:** build 0/0; Pay Now window capture on a database copy; copy dropped, connection.json on "SmartPOS".
- **NOT checked:** the StockDocumentWindow button on screen; the Advance Booking screens against the original (the
  setting is off there and Set-Up needs real mouse double-clicks); whether the original greys "Send email to Customer"
  when "Email Invoice to Customer" is off (SmartPOS does; the original's box was enabled, its setting not read).

### E-175  2026-12-27  Claude Code (Sonnet 5.6)  Email every invoice (D2-205)
- **User decisions:** of the 8 open wave-1 rows build only D2-205 now; the others stay open. The original may be
  started for a read-only comparison (next step, not part of this entry).
- **Done:** Settings > Email has a third row "Sales Invoice Email" (added on first use). Edit Email Setting: SMTP
  server, port, SSL, user, password, subject, Cc, Bcc. Send Test Email and Clear now work. With Settings > Invoice >
  "Email Invoice to Customer" on, a sale saved by Express Pay or Pay Now is mailed with the invoice as a PDF: to the
  customer (Pay Now's "Send email to Customer", greyed out when the setting is off) and to Cc / Bcc; without a
  customer only when "Always Send Email" is on. A failed send opens an Error box; the invoice stays saved.
  New: `Services/EmailSender.cs`, `Services/ImagePdf.cs` (pages drawn as pictures into a PDF, no printer needed).
  The password is encrypted with DPAPI per computer (`Password.<computer>`), never shown back.
- **Checked:** build 0 errors / 0 warnings. A scratch program with the in-memory store against a fake SMTP server on
  127.0.0.1: off, no settings, no customer, two customers, always send, bad address, server down, password not
  stored in plain text; the PDF read back. In the app on a database copy: edited the row, Send Test Email, an
  Express Pay sale (mail to Cc), a Pay Now sale with a typed address (mail to customer and Cc). Copy dropped,
  connection.json back on "SmartPOS".
- **NOT checked:** a real mail provider (SSL, login, Gmail); the Clear tile; the greyed Pay Now box with the setting
  off; the Error box after a real sale; returns, bookings and estimates send nothing. Port 465 (implicit SSL) is not
  supported by .NET's SmtpClient; use 587. Pay Now does not put the cursor in Amount Received when it opens (not
  compared with the original, not changed).

### E-174  2026-12-27  Claude Code (Sonnet 5.6)  Advance Booking
- **Goal:** wave-1 rows D2-193 and D2-200 (tutorials D265, D230, D397, D490).
- **Done:** Pay Now has "Save & Print Booking (F6)" and "Save Booking (F7)" when Settings > General > Enable
  Advance booking Management is on, then Advance Booking Delivery Details. A booking moves no stock; the money goes
  into the register and is owed on "Advance Booking A/c". Set-Up > Advance Booking lists bookings (view, convert to
  invoice, edit, cancel with refund, delete, show in date range, open only). Converting loads the bill; Pay Now asks
  only the balance and closes the booking; cancelling or deleting that invoice reopens it. Store work is in
  `Services/StoreData.Bookings.cs` (one transaction each). The unsaved bill keeps the booking (`OpenBill.Booking`).
  Pay Now's buttons now use their declared widths (the style's minimum of 120 made the row overlap with the pair).
- **Choices that may differ from the original:** an edit updates the same booking (no linked edit documents, no
  linked documents window); Delivery Mode is typed or picked from earlier ones (no mode manager); only the
  booking-date range filter (no delivery-date filters); Hold, Pick Held and Express Pay stay on the locked billing
  screen and refuse; advance by Cash, Card, Bank Transfer or Food Coupon only; no additional charges or additional
  tax on a booking; rights are the Sales Invoice Add, Delete and Cancel rights; the slip is the token print.
- **Checked:** build 0/0; posting probe 1008 ALL PASS (save, edit, convert, reopen, cancel, delete, rollback,
  restart, drawers and accounts). Database copy, dropped afterwards, through the screen: F7, delivery details,
  manager row, edit (F8 refused, then F7), convert, F8, change box, booking closed with the invoice number.
- **Not checked:** how any of it looks (window captures came out blank; only button positions were read), the
  printed slip, F6, Cancel and Delete tiles through the screen, zero-total booking, a restart with a booking on the
  screen, two computers using one booking. Nothing was compared with the original.
- **Probe note:** an earlier probe block renames customers in memory only, so a new block that saves a sale to one
  of them sees the customer balance check fail. Give the block its own customer.

### E-173  2026-12-27  Claude Code (Sonnet 5.6)  Pictorial Billing filters by category and user fields
- **Goal:** wave-1 row D2-191 (tutorial D373). The ledger note said items have no user fields; that was wrong:
  Brand and Type are the item's user fields.
- **Done:** Show Hierarchy Filter now shows one ticked list per field (the picked tree's levels, then Category,
  Brand and Type). Ticks in one list widen the choice; each list with a tick narrows it. Before, only the tree's
  first field had a list.
- **Checked (database copy, dropped afterwards):** build 0/0; 14 items, tick Grocery 5, plus Paddy Fields 2.
- **Not checked:** another category tree, Refresh Filters and Unselect All on screen, comparison with the original.

### E-172  2026-12-27  Claude Code (Sonnet 5.6)  Change Purchase Tax on the GRN
- **Goal:** the GRN half of wave-1 row D2-178 (tutorial D134 step 2): no tool button to change the tax of GRN lines.
- **Done:** GRN tool bar button Change Purchase Tax (`gr_change_tax.png`) opens the Purchase Tax Manager with Apply
  To Selected Items / Apply To Complete GRN and Remove Tax; the line grid now selects more than one row.
- **Checked (database copy, dropped afterwards):** build 0/0; new GRN with two items, Apply To Complete GRN put
  the selected tax on both and the tax total changed (7.43 to 20.80).
- **Not checked:** Apply To Selected Items with Ctrl+click, Remove Tax, saving such a GRN.
- **Left open, needs the user's decision:** TCS itself. D134 charges TCS on the price including GST
  (0.075% of 23,000.01 = 17.25). A tax structure here adds its parts on the same basic price, so TCS needs a
  "charged on the amount with tax" part, which changes tax figures, reports and account entries.

### E-171  2026-12-27  Claude Code (Sonnet 5.6)  Warehouse per customer
- **Goal:** wave-1 row D2-179 (tutorial D139).
- **Done:** the Warehouse form has a Customer lookup (usable with Settings > General > Allow To Associate Customer
  With Warehouse) and the list a Customer column. With the setting on, a customer with a warehouse at this location
  is billed only items that have stock there (search list, barcode and save), and the invoice takes its stock from
  it. Cancel and delete return stock to the warehouse the sale took it from. New column `Warehouses.CustomerCode`
  (migration `0033_customer_warehouse.sql`). The old "Is Associated With Customer" tick was never saved; it is
  replaced by the customer.
- **Checked (database copies, dropped afterwards):** build 0/0. Posting probe 961 ALL PASS. Screen: added a
  customer warehouse (name in the list), put the customer on the bill, scanning an item gave the refusal.
- **Not checked:** a sale from the customer's warehouse through the screen (probe only), the search list filter on
  screen, the customer picker button, sales return (goes to the warehouse the return screen uses, not the
  customer's), comparison with the original.

### E-170  2026-12-27  Claude Code (Sonnet 5.6)  Label numbers on the invoice (Add Labels)
- **Goal:** wave-1 row D2-180 (tutorial D144). Only the Set-Up Labels list existed.
- **Done:** the tool button Add Label (and Ctrl+L / Alt+L) opens `Views/LabelsWindow` for the selected line;
  before, it opened the Set-Up list. Labels are kept on the line (`InvoiceItems.LabelNumbers`, migration
  `0032_line_labels.sql`, also in the unsaved bill). `Services/StoreData.Labels.cs`: a sale marks them Sold and adds
  unknown ones; cancel and delete put them back In Stock, inside the invoice's own transaction. A sold number, or
  more numbers than pieces, is refused.
- **Checked (database copies, dropped afterwards):** build 0/0. Posting probe 952 ALL PASS. Screen: label typed
  into Select Label, "does not exist" question, Express Pay, line and label row stored as Sold.
- **Not checked:** Ctrl+L and Alt+L on screen, the "..." label picker, Remove Label, printing (labels are not on
  the print layouts), sales return (does not change label status), comparison with the original. The other three
  small buttons of the original's window are unknown and were not drawn.

### E-169  2026-12-27  Claude Code (Sonnet 5.6)  Tool strip: item note, invoice from Excel, licenses
- **Goal:** wave-1 row D2-204: seven catalogue buttons of the billing tool strip did nothing.
- **Done:**
  - Add Invoice Item Note (tutorial D074): `Views/ItemNoteWindow`, `InvoiceLine.Note`, column
    `InvoiceItems.ItemNote` (migration `0031_line_item_note.sql`), kept with the unsaved bill, shown as the
    S No. cell's tooltip.
  - Create Invoice From Excel (D292): columns Barcode and Quantity, read by `ItemImport.ReadInvoiceRows` (.xlsx,
    .csv, '|' .txt). Bad rows are listed and left out.
  - Additional Licenses opens the existing Settings window. Its two labels carried the original's brand names;
    they now say "Payroll Component" and "CRM Component" (`tools/settings-layout/overrides.json`, generator rerun).
  - Break Invoice Item (E-168) is now greyed when the selected line has no bill of material.
  - OK buttons of the two E-168 windows no longer say "(F8)" (F8 still accepts).
- **Checked (database copies, dropped afterwards):** build 0/0. Posting probe 940 ALL PASS (note saved and kept
  with the unsaved bill; file rows read and refused). Screen: Excel file with a bad row gave the message and two
  lines; note added and shown again; unsaved bill holds it; licenses window opens.
- **Not checked:** the S No. tooltip on screen, Pick Message and Delete Note, an .xlsx file through the button, the
  note on printed bills (not added to print layouts), the greyed Break button on screen.
- **Gotchas:** `settings_gen.py` needs the screenshot folder as its argument on this PC
  (`F:/HDPOS_Files/HDPOS_Investigation/screenshots/19_Settings_Deep`); `tools/settings-layout/__pycache__` is
  tracked by git.
- **Left over:** Add Money To Cash Register and Currency Calculator have no reference picture of their windows;
  Apply Offer needs an offer engine, which SmartPOS does not have. They still say "not built yet".

### E-168  2026-12-27  Claude Code (Sonnet 5.6)  Bill of material: BOM Management, auto make, auto break, Break Invoice Item
- **Goal:** wave-1 rows D2-181 (D152), D2-182 (D153) and D2-189 (D320). Only the HasBOM / Auto Make / Auto Break
  flags existed; nothing moved component stock.
- **Done:**
  - `Services/StoreData.Bom.cs` (new): a bill of material is kept in the Set-Up table `item_bom` (one row per
    component, with labour and packaging). `SaveBom` asks the item right. `ActiveBom` is the BOM only while HasBOM
    is ticked.
  - `RecordMakeBreak` / `CancelMakeBreak` now run in `Post` and also move the components; the record keeps what it
    moved (`Components`), so a later BOM change cannot unbalance a cancel. Manual Make therefore takes component
    stock now (before, it only added the made item).
  - Auto make: a sale makes only what the warehouse is short of; cancel and delete of the invoice unmake it.
  - Auto break: a GRN breaks what it receives; deleting or editing the GRN takes the pieces back and is refused
    once some of them have left the warehouse.
  - `Views/BomWindow` (BOM button replaces the HasBOM caption on the item form; OK can change the sales price),
    `Views/BreakItemWindow` and the tool strip button Break Invoice Item. It breaks at most the packs in stock and
    bills the ticked components at their own prices. A sale of an auto-make item warns about short components, not
    about the pack's own stock. An item used as a component cannot be deleted.
- **Checked (database copies, dropped afterwards):** build 0/0. Posting probe 937 ALL PASS (before the last two
  billing-view changes, which touch no posting code). Screen run on a copy: tick HasBOM, BOM button, two
  components by barcode, charges, margin, Apply, price warning, save; then sell the item, Break Invoice Item with
  one component unticked; bill shows the other component and stock moved -1 / +1 / +1. Screenshots of both new
  windows looked at against D320 p4 and D152 p11.
- **Choices to confirm (not verified on the original):** Break Invoice Item moves stock at once, so it stays if the
  bill is then cancelled. Break with no pack in stock moves nothing and only bills the components. The BOM OK
  price question uses the basic (before tax) price.
- **Not checked:** auto make and auto break through the screen (probe only); purchase return of an auto-broken
  pack (it takes the pack's stock back, not the pieces); the stock warning text on screen; Item Name and Search
  Code pickers in the BOM window; removing a component with Del; a clone of an item with a BOM; the original app.
- **Left over / next:** the remaining wave-1 rows.

### E-167  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: restart invoice numbers by prefix (D2-206)
- **Done:** tutorial D570. Code Format > Invoice stored "Document Prefix" and nothing used it. A new prefix (1 to 6
  letters; a leading "-" is dropped) now asks "Invoice numbers will start again under the new prefix..." and restarts
  the series: `SP-I00012` becomes `SP-INV00001`. Back to an old prefix goes on after its last number. Setting
  `code.prefix.invoice`; `StoreData.InvoiceStem` / `RestartInvoiceNumbers`; `ResetInvoiceSeriesAsync`; the "never
  below a used number" rule at load now counts only the current prefix. Missing Numbers and Print Token no longer
  assume "-I".
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (897). On a copy, by UI Automation: Code Format,
  Invoice, "-INV", Apply, Yes; billing shows SP-INV00001.
- **NOT checked:** the other Code Format fields (template, length, start number, other document types) still do
  nothing. Which confirmation the original shows is not known.

### E-166  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: stock search settings, Set-Up layout (D2-192, D2-039)
- **Done:** tutorial D380: billing's "Search with Stock" ignored Search with Stock Settings. `ProductCatalog
  .SearchWithStock` now looks in the ticked fields (category, name, barcode, search code), takes barcode / search code
  whole with "Exact Match" and shows items without stock only with "Show Zero Item Stock". The user-field and
  location boxes have nothing to search here. Tutorial D468: the Set-Up layout was lost at each start and "Copy setup
  layout from login" knew only "Admin". It is now kept per login (setting `ui.setup.<login>`) and any login's saved
  layout can be copied.
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (894): partial and exact barcode, an unticked
  field, the layout's stored form.
- **NOT checked:** neither on screen. D2-197 (Search Code while billing) was already built (Item Name
  honours Accept Barcode / Search Code) and is marked from the code.

### E-165  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: missing invoice numbers window (D2-171/172/173)
- **Done:** tutorial D045. "Missing Sales Invoice Numbers" was a message box; it is now `Views/MissingNumbersWindow`:
  Prefix, From, To, Load Missing Numbers, and a grid of Prefix, Missing Absolute Number, Missing Document Number.
  `StoreData.MissingInvoiceNumbers` takes the date range.
- **Already built, marked in the ledger after reading the code against the tutorials:** D2-171 clone invoice
  (`CloneInvoice`), D2-172 scan order (`Views/ScanCodeOrderWindow`, used by `ProductCatalog.Scan`).
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (891). On a copy with one invoice removed, by UI
  Automation: the window lists SP-I00005; compared with the tutorial picture.
- **NOT checked:** the four tool buttons at the top of the original window (their use is not described) are not
  built. Clone and scan order were not run on screen in this session.

### E-164  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: delivery details, change customer (D2-183, D2-196)
- **Done:** tutorial D410: Mark As Delivered (Sales Invoice Manager, Invoice Details, Deliveries list) opens
  "Invoice Delivery Details" (`Views/DeliveryDetailsWindow`): employee, date and time, receiver, note with Pick
  Message. `StoreData.DeliverInvoice` marks the invoice and writes its `deliveries` row in one transaction; Mark As
  Not Delivered clears the row's delivery date. Tutorial D161: `ChangeInvoiceCustomer` now refuses an invoice with a
  credit, approved-pending, advance, cheque or store-credit payment (it moved such money's customer before).
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (890): credit invoice refused, cash invoice
  changed, delivery details kept after a restart and rolled back on a failed save. On a copy, by UI Automation: Mark
  As Not Delivered, then Mark As Delivered, the window, Create; row and flag in the database.
- **NOT checked:** the employee and Pick Message pickers from the new window; the Invoice Details and Deliveries
  paths on screen. Whether the original also refuses a bill paid later through Receive Payment is our reading of
  "credit transactions".

### E-163  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: "No Time" (D2-199)
- **Done:** tutorial D448. Date Setting > Time Format "No Time" did nothing: the text "No Time" became the culture's
  time pattern and almost every date-and-time column had its own fixed format. `DateFormatting.Localise` / `Stamp`
  now give the date alone under "No Time": list columns (`AutoColumn`, `ReportColumn`), report pages, printed
  invoices and documents, invoice details, payments, cash and loyalty transaction grids. Other formats unchanged.
- **Checked:** build 0/0; on a copy the Sales Invoice Manager shows 18/12/2026 with no time.
- **NOT checked:** other lists, prints and report pages on screen; date-and-time entry boxes keep their time, as they
  must take one. Texts that are saved (cheque notes) keep the time.

### E-162  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: tax of a bill line; tool strip kept (D2-184/185/187/194)
- **Done:** tutorials D406, D171, D188, D172. Two Manage Tool Strip buttons, "Edit Tax" and "Change Sales Tax" (not
  on the default strip; icons `ts_edit_sales_tax` / `ts_change_sales_tax`). Edit Tax opens `Views/EditTaxWindow`
  (percent or amount, the price before tax stays). Change Sales Tax opens the Tax Manager as "Invoice Tax Manager"
  with Remove Tax and Apply To Selected Items / Complete Sales Invoice; the bill grid now allows Ctrl+click
  (`SelectionMode="Extended"`, look unchanged). A change that would price a line above its MRP is refused.
  `InvoiceLine.SetTax` / `TaxNameOverride` / `TaxName` hold it; migration `0030_line_tax_name.sql` adds `TaxName` to
  InvoiceItems and SalesReturnItems. Sales return Change Sales Tax used to change only the price and kept the item's
  tax percent; it now uses `SetTax`. Change Item Price used the item's percent, now the line's.
- **Also:** the Manage Tool Strip layout was never saved (back to the default at each start). It is now kept per login
  (setting `ui.toolstrip.<login>`).
- **Both need** the right "Sales Invoice - Change Price" (our choice; the original's right is not known).
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (885): price before tax kept; name and rate kept
  with a held bill, the open bill and a sales return. On a copy, by UI Automation: a layout put in the setting loads;
  Edit Tax 149.00 at 18% to 5% gives 132.58; Change Sales Tax CGST@14 on the whole bill gives 143.95; both windows
  compared with the tutorial pictures.
- **NOT checked:** Ctrl+click and Apply To Selected Items on screen; Remove Tax on screen; saving the layout from the
  Manage Tool Strip window and loading it after a restart; the sales return buttons on screen; account entries of a
  sale whose tax was changed to a tax with parts (the accounts read the line's tax name, not run with a structure).

### E-161  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: price lists on the bill (D2-176, D2-177, D2-198)
- **Done:** tutorials D127, D131, D446. Billing an item that a price list with typed prices and no customer group
  holds now opens "Item Additional Price Manager" (`Views/PriceChoiceWindow`): the list prices and "Default Price";
  OK bills the picked sales price and MRP, Cancel adds nothing. A customer whose group has its own price for the item
  is not asked. Price Lists > Add Item now takes an MRP (kept in the list's `Mrps` field) and refuses a price above it.
  The form no longer refuses a typed-price list for one customer group ("Only a fixed-margin price list can be tied
  to a customer group"), which blocked D127.
- **Gotcha:** `Views/ItemPriceWindow` already exists (Invoice Item Price). I overwrote it by mistake, restored it
  from git before building anything on it, and named the new window `PriceChoiceWindow`. Check `ls Views` before
  adding a window.
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (882): list prices with tax and MRP after a
  reload; a group's list prices only its group and is not offered. On a copy, by UI Automation: the chooser for a
  price-listed item, OK bills 145.00, Cancel adds nothing; the window compared with D446.
- **NOT checked:** adding an item price in Set-Up with the new MRP box on screen; a group customer's price on screen;
  Pictorial Billing and Item Name search paths (they call the same `AddProduct`, not run). The rule "one chooser for
  every list without a group" is our reading of the tutorials; the live original was not asked.

### E-160  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: manual discount (D2-170)
- **Goal:** the user asked to build the wave-1 gaps without stopping.
- **Done:** tutorial D005. With Settings > Invoice > "Use Only Manual Discount" the spot discount tile reads
  "Apply Manual Discount" and opens `Views/ManualDiscountWindow` for the selected line: amount or percentage, after
  or before tax (the two boxes are one choice), the worked figures, a reason, and Cancel Discount. The reason is
  `InvoiceLine.DiscountNote` (migration `0029_manual_discount_note.sql`, column `InvoiceItems.DiscountNote`; also in
  the stored open bill). Apply Coupon is refused while the setting is on. The employee's "Maximum Spot Discount"
  limits it too (our choice; the tutorial does not say). No new icon: the spot discount tile art stays.
- **Checked:** build 0/0. `tools/posting-probe` on a copy ALL PASS (880): the reason survives a held bill and the
  stored open bill, and an old stored bill without it still reads. On a copy, by UI Automation: the tile tooltip, the
  window's figures (10.00 of 149.00 = 6.71 %, 8.47 before tax), OK (bill 139.00), reopening shows the amount and the
  reason, Cancel Discount (149.00); the window compared with the tutorial picture.
- **NOT checked:** the before-tax box and the percentage mode on screen; a manual discount line saved, returned or
  printed. The reason is stored but no report or print shows it yet.

### E-159  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: new customer from a mobile number (D2-175)
- **Done:** tutorial D063. Enter or Tab in the billing Customer box with a number no customer has asks "Do you want
  to Create Customer with this Mobile Number ?" (needs Customer - Add). Yes opens Add New Customer with the number
  filled in; saving without a first name asks "Do you want to keep first name as 'Mobile number' ?". The saved
  customer goes on the bill. "Keep Focus on Mobile Textbox for Customer" (`gen.focus_mobile`, did nothing before)
  puts the cursor in Mobile Number (`DetailFormWindow.FocusKey`). First Name lost its `Required` flag, because that
  check ran before the question; the form's own check still refuses an empty first name. The billing screen's look
  is unchanged.
- **Checked:** build 0/0. On a copy, by posted keys and UI Automation: the question and its text, the number in the
  focused box, the saved row (first name = number, on the bill), a registered number asks again correctly or not at
  all, No leaves the typed text, Tab asks too, a typed name asks nothing.
- **NOT checked:** the Add New Customer button for a login without Customer - Add.

### E-158  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: Edit Sales Invoice was only a view
- **Found:** the Edit tile of the Sales Invoice Manager opened the details screen and changed nothing (row D2-202, tutorial D496).
- **Built:** Edit opens the invoice on the billing screen (number, date, customer, lines, discount, executive, hold note; Pay Now gets its note, delivery flag and charges). Pay Now saves it under the same number: `StoreData.ReplaceInvoice` takes back the old money, stock, balances and account entries and writes the new ones in one transaction. Hold, Express Pay and Estimate are refused while editing; Cancel leaves the invoice unchanged. It needs both the Add and Delete rights. Refused: canceled, with sales returns, with received payments, with a used coupon, made at another location, or with charges while charges are switched off. The unsaved bill keeps the edit through a restart.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 879 (failed save keeps the original; one invoice under the number; stock and register follow; same after restart; a replaced original is refused). On screen on a database copy: SP-I00011 edited from 421.00 to 476.00, same number and date, one record, debits equal credits, Express Pay refused, the screen empty afterwards and the next number back to SP-I00012.
- **Not checked:** an edit of a credit, gift card or card invoice on screen; an edit that lowers a batch item's quantity; printing the edited invoice.
- **Known limit:** a percentage spot discount comes back as the same amount, not as a percentage.

### E-157  2026-12-27  Claude Code (Sonnet 5.6)  Wave-1 rows: chosen invoice number and date
- **Built:** double-click on Invoice # or Date opens Edit Document Number And Date (row D2-201, tutorial D492). A used number is refused. A chosen number leaves the series where it is, and the series steps over numbers already taken. The look of the billing screen is unchanged.
- **Checked (verified):** build 0 errors, 0 warnings; posting probe ALL PASS, 868.
- **Not checked:** the double-click on screen (posted clicks do not reach WPF) and the box it opens.

### E-156  2026-12-26  Claude Code (Sonnet 5.6)  Remove the test item from the original; keep the unsaved bill
- **Original, approved (verified):** Cancel Invoice, then Yes, removed the test item of E-155. A normal close asks "Do you want to close the application ?"; after Yes and a restart the bill is empty, invoice number still Hyp-I00013. It is closed. No Save, Delete or Post.
- **Built:** the bill on the billing screen is stored in `dbo.OpenBills` (migration 0028, one row per computer) as it changes and comes back at the next start: lines, customer, sales executive, invoice discount, coupon, hold note, removed item count. Saving, holding and estimating drop the stored copy in the same transaction (`StoreData.EndOpenBill`). Cancelling removes it. A second SmartPOS window on the same PC neither restores nor overwrites it. A stored bill that cannot be read is skipped with an error text. The estimate preview now opens after the bill is cleared. AGENTS.md section 6 has the rule.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 864 (restart keeps the bill; a failed sale keeps it; a saved sale and an emptied screen drop it). On screen on a database copy: killed and restarted, the bill, customer and executive come back; a normal close keeps it; a second window starts empty and does not change it; Express Pay, Pay Now, Hold, Estimate and Cancel leave nothing stored. Copy dropped, `connection.json` back to `SmartPOS`, no SmartPOS running.
- **One unexplained action during the test:** in one run the screen was empty after a normal close. The bill had been saved as estimate SP-E00003 (110.00) on the test copy, so nothing was lost. Only the Estimate button and F11 save an estimate, and the test sent neither, so it is probably a real click on the window. Three later runs of the same sequence kept the bill.
- **Not checked:** idle logout with a bill on screen; a bill with a registered customer, a spot discount, a coupon, a batch item or a measuring denomination on screen (the probe covers discounts, coupon and note in the stored form); two different Windows users on one PC (the single window rule is per Windows session).
- **Known limit:** a database restore brings back the bill that was open when the backup was taken; the cashier can cancel it.

### E-155  2026-12-26  Claude Code (Sonnet 5.6)  Look at the original's New GRN and Pay Now; GRN charges stay out of the total
- **Original, approved read-only visit (verified):** no Save, Delete, Post or settings change was clicked. Evidence in `live_parity/E155_grn_paynow`.
  - New GRN with the current settings has Additional Charges and Apply For Effective Price, and no Apply To Supplier Payment and no Discount Amount. With one item (135.00) and 100 in Additional Charges, ticked for effective price or not, Total Amount and Grand Total stay 135.00.
  - Pay Now with the current settings has no Additional Charges and no Additional Tax block. It has "Total Commision Expense", 0.00 with either Sales Executive; both employees have Sales Commission Percent 0.
  - After the process was killed, the original opened again with the unsaved bill still on the billing screen (invoice number still Hyp-I00013).
- **Fixed:** SmartPOS added GRN additional charges to the total when "Allow to Pay Additional Charges in GRN to Supplier" was off. Charges now stay out of the total and the account entries; the setting only shows "Apply To Supplier Payment". A GRN saved before keeps its total. A held or draft GRN takes the new rule when it is continued. This answers the open question of E-150.
- **Checked (verified):** build 0 errors, 0 warnings (app and probe); `tools/posting-probe` on a copy ALL PASS, 857. On screen on a database copy: setting off, charge 100 leaves Total Amount and Grand Total at 46.00 and hides the box; setting on shows the box and the totals stay 46.00. Copy dropped, `connection.json` back to `SmartPOS`, no SmartPOS running.
- **Left behind in the original:** one test item (T00071) is on its unsaved bill, because Cancel Invoice was not approved. The original is closed. A GRN form with one item and a typed charge was open when I ended the process; it was not saved by me. The GRN list was not opened again to confirm that it still has four rows.
- **Not checked:** where the original posts GRN discount, supplier charges and Pay Now charges (needs a save); commission with a percent above 0 (needs an employee save); the Pay Now and GRN blocks that only show with their settings on; whether a normal close (not a kill) also keeps the bill.
- **Gotchas:** `git checkout -- obj` puts old generated `.g.cs` files back and breaks the build; delete `obj/Debug`, build, then restore only the deleted tracked files. A Windows Search panel can cover the original; move the original's window instead of sending keys.

### E-154  2026-12-26  Claude Code (Sonnet 5.6)  Express Pay rounds off like Pay Now
- **Fixed:** with Settings > Invoice "Round off" above 0.01, Express Pay (and a converted estimate, which uses the same save) stored the unrounded total while Pay Now rounded it. `SaveInvoiceCore` now applies the round off, and the Express Pay pop-up and warning show the rounded total. With the default 0.01 nothing changes.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 856 (rounded total, fully paid, restart, balanced entries).
- **Not checked:** the pop-up on screen with a round off set. The original was not started.
- **Not changed:** the billing screen total stays unrounded until the save, as with Pay Now.

### E-153  2026-12-26  Claude Code (Sonnet 5.6)  Invoice sales executive commission (tutorial D442, D2-158)
- **Built:** a saved invoice stores the sales executive's "Sales Commission Percent" of its total (migration `0027`), shown as "Invoice Sales Commission Amount" in Sales Invoice Details. "Calculate Sales Executive Commission on Grand Total with Additional Charges" (on by default) decides whether Pay Now charges count.
- **Own decisions:** the commission applies whenever the executive has a percent, because the item level panel does not exist yet. No account entry is made (none seen in the tutorial). A sales return does not take commission back. "Total Commision Expense" on Pay Now was left alone: the tutorial shows 0.00 there with a 2% executive.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 852 (with and without charges, no executive, restart). Evidence: `live_parity/E153_sales_commission`.
- **Not checked:** the figure on the Sales Invoice Details screen, Express Pay with an executive. The original was not started.
- **Not built:** item level executives and commission, "Apply Commission only for Items without Item Level Executive", commission reports.

### E-152  2026-12-26  Claude Code (Sonnet 5.6)  Four more settings act
- **Built:** "Change Price On Enter Key" (Invoice): Enter with the bill grid or an empty Barcode, Item Name, Search Code or Stock box focused opens Change Price. "Allow Duplicate Supplier Invoice Number in GRN" (General): when off, the store refuses a saved GRN that repeats the same supplier's invoice number. Default Sales Tax, Default Purchase Tax, Default Sales Unit and Default Purchase Unit fill a new item.
- **Own decisions:** which boxes Enter acts in; the duplicate check covers saved GRNs only, not held or draft ones.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 845; on screen on a copy: Enter on the empty Barcode box opened Change Price, and a new item showed the default taxes and sales unit.
- **Not checked:** Enter from the grid or the other boxes, the duplicate message on the GRN screen, the default purchase unit. The original was not started.

### E-151  2026-12-26  Claude Code (Sonnet 5.6)  On Screen Numpad Keyboard (tutorial D664, D2-013)
- **Built:** General Settings > Application > On Screen Numpad Keyboard now acts. A click or touch on a number box opens "Keypad" (digits, decimal point, Backspace, Del, Clear, arrows, Settings, Done); "Keypad Settings" changes the layout (1-2-3 or 7-8-9 on top, `gen.numpad_layout`) and when it shows. The default, "Show When Keyboard is Not Connected", asks Windows for its keyboards.
- **Own decisions:** a "number box" is a right aligned, editable TextBox. The keypad opens with the value selected, so the first key replaces it. Enter is Done, Esc closes without change.
- **Checked (verified):** build 0 errors, 0 warnings. With a temporary harness inside the posting probe (removed again), on a database copy: the box's mouse event opened the keypad with its value, the keys, one decimal point only, arrows, Backspace, Del, the layout saved, Done put the number back, Never Show and the default with a keyboard kept it closed (all 7 checks passed). Screenshots match D664 p3: `live_parity/E151_numpad`.
- **Not checked:** a real click or touch in the running app (UI Automation cannot click a text box), a PC without a keyboard, a number cell inside a grid, a box that saves only when it loses the focus.

### E-150  2026-12-26  Claude Code (Sonnet 5.6)  GRN Discount Amount and charges paid to the supplier (tutorials D130, D068; D2-078, D2-072)
- **Built (General Settings, All Documents, GRN):** with "Allow to Add Discount in GRN with No Effect on Purchase Price" the GRN has Discount Amount under the totals (typed, or a percent of the sub total before tax by the link or a double click). It lowers what is paid and posts to Purchase Discount A/c; the items' purchase price does not change. With "Allow to Pay Additional Charges in GRN to Supplier" the charges stay out of Total Amount and Grand Total, "Apply To Supplier Payment" and "Total Credit Amount To Supplier" appear, and the applied charges post to Purchase Freight A/c. Migrations `0025`, `0026`.
- **Own decisions:** with the second setting off, GRNs work as before (charges in the total), so no default behaviour changed. The tutorial's picture suggests the original never adds them to the total; this needs a live check. Purchase Discount A/c is in Indirect Incomes and Purchase Freight A/c in Direct Expenses (groups not seen). A purchase return takes back neither.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 840 (totals, pending, cash, account entries, restart, delete, discount above the amount refused). On screen on a copy: typed and percent discount, the credit line, and a saved GRN with both (row and balanced account entries). Evidence: `live_parity/E150_grn_discount_charges`.
- **Not checked:** the screen with the settings off after a restart, viewing or editing a saved GRN that has them, a held GRN with them, Save & Print, Pay In Cash from the screen. The original was not started.

### E-149  2026-12-26  Claude Code (Sonnet 5.6)  Additional Charges and Additional Tax on Pay Now (tutorials D090, D004, D2-364)
- **Built:** with Settings > Invoice > "Apply Additional Charges", Pay Now has Freight and Packing. With "Apply Additional Tax" it has Additional Tax (picker, Default Additional Tax filled in), "Apply on basic" and Additional Tax Amount. The amounts are added to the total before the round off, saved on the invoice (migration `0024`), shown in the fields Sales Invoice Details already had, and printed on the sample bills (A4 and both 3 inch layouts show one "Charges" figure; the plain print lists each part). `AdditionalCharges` is a new report field. Both settings are off by default, so Pay Now is unchanged without them.
- **Own decisions:** the charges are credited to the Sales account (the difference of total and tax, as sales returns already do); the original's accounts for them were not seen. A sales return does not give the charges back. An estimate cannot be saved while charges are entered, because estimates do not keep them. The window is 180 wider when a block shows, and the tax block sits left of Tax Details instead of the original's place. Enter opens the tax picker, Delete clears the tax.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 818 (total, account entries, return price, restart, rollback, negative amount refused, delete, the three printed layouts). On screen on a copy: default tax filled, Freight 100, Packing 50, Apply on basic, F12 refused, saved with F8 at 312.41 with the database row and account entries, and the three fields of Sales Invoice Details. Rendered bills looked at. Evidence: `live_parity/E149_additional_charges`.
- **Not checked:** the tax picker from Pay Now, Delete on the tax box, one block without the other, "Print as Original Invoice" (no print dialog appeared for automation and no error box). The original was not started, so its rounding and its printed bill are unknown.
- **Not built:** the charges on estimates, held bills and sales returns, and the commission on charges (D2-158).

### E-148  2026-12-26  Claude Code (Sonnet 5.6)  Measuring Denomination (tutorial D659, D2-003)
- **Built:** adding an item with "Use Measuring denomination" opens the Measuring Denomination window (Consider Only Number of Pieces, S No. / Qty / No of Pieces). The line quantity is the sum of the sizes times their pieces. Change Quantity (F2) reopens it. Ticking the item attribute ticks "Is Measured at the time of sale". The pieces are stored per invoice line (`InvoiceItems.Denominations`, migration `0023`) and the Sales Invoice Details tile shows them, read only.
- **Own decisions:** closing the window on a new item adds nothing. Each entry is a line of its own. Enter and Tab walk the cells and open the next row.
- **Found while testing:** the first version left the cursor in the pieces cell after the last row, so the next size overwrote the piece count. Fixed before commit.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 801. On screen on a copy: 1 x 1.2 and 2 x 1.3 typed by keyboard billed 3.8 at 566.20; F8; the held bill stored the pieces. Evidence: `live_parity/E148_measuring_denomination`.
- **Not checked on screen:** F2 on such a line, the Invoice Details tile, pieces only, the tick in the item form, Pay Now and picking the held bill again.
- **Not built:** the denomination on a sales return, on purchase documents and in Pictorial Billing beyond the same window.

### E-147  2026-12-26  Claude Code (Sonnet 5.6)  Change Logo and Remove Logo (tutorial D180, D2-186)
- **Built:** Settings > General > Application shows the chosen picture, and Apply saves it. It replaces the cart badge on the billing header; "SmartPOS v1" stays under it. Remove Logo brings the badge back.
- **Own decision:** the picture is kept in `ConfigSettings` (`gen.logo`) as a PNG of at most 256 pixels a side, so backups and other computers have it. It is not put on printed documents or the sign-in window.
- **Checked (verified):** build 0 errors, 0 warnings. On screen on a copy: the logo chosen from the keyboard, shown in the form and on the billing screen, kept after a restart; with no logo the billing screen is pixel for pixel as before. Evidence: `live_parity/E147_store_logo`.
- **Not checked on screen:** Remove Logo, a file that is not a picture, and the change when Set-Up closes without a restart was seen only in one run.

### E-146  2026-12-26  Claude Code (Sonnet 5.6)  Specify Order To Scan From Barcode (tutorial D582, D2-320)
- **Built:** the link in Settings > General > All Documents opens the two-list window of the tutorial (Save(F8), Cancel; default Barcode, CustomFieldBarcode, AlternateBarcode). The Barcode box on the billing screen follows the order. A scanned batch number adds the item with that batch, without the batch question.
- **Partial:** SmartPOS stores barcodes and batch numbers only, so CustomFieldBarcode, AlternateBarcode and LabelNumber can be chosen but never match. The tutorial says every screen that scans an item follows the order; here only the billing screen does.
- **Own decision:** a batch number that several items share (a GRN number is used as batch number) adds nothing and says so.
- The blue links of the Settings forms now also work with Enter and Space.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 799; on screen on a copy: the window opened from the keyboard, the order saved, a batch number scanned. Evidence: `live_parity/E146_scan_order`.
- **Not checked on screen:** the shared batch number message, Remove and Down in the window.

### E-145  2026-12-26  Claude Code (Opus 5.6)  General Settings that did nothing: phone length, back date, return days and three more
- **References:** tutorials D692 (phone number length, with its two exact messages and the Updating Customer window) and D474 (back date, with its dates and message). The other four follow their labels. The original was not started.
- **Phone Number Length (D2-012):** mobile numbers are compared by their last N digits, without spaces and signs; 0 compares the whole number. "Update Existing Customer Database" asks first, because the cut digits are not kept, then cuts each number and lists the ones it left alone. It needs Customer - Edit.
- **Back date (D2-312):** a number of days, or the last time the chosen day of the month came round. Checked where a document date is chosen: GRN, purchase return, stock documents, Edit Document Number And Date. Nothing else in SmartPOS lets a user pick an earlier document date.
- **Default Credit Limit:** 0 means not set, so the customer's own limit stays. Without that rule the default of 0 would have removed every limit of a customer marked "use system default".
- **Zero MRP:** off by default, as in the original, so Add Item and Upload Items now refuse an MRP of 0.
- **Settings tabs** could only be switched with the mouse; Ctrl+Tab and Left / Right now work.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 796. On screen on copies: an invoice older than the return days is refused; back date of 6 days refused with the tutorial's message and 5 days accepted on a stock transfer; the tabs from the keyboard; the update of all customers. Evidence: `live_parity/E145_general_settings`.
- **Not checked on screen:** Ctrl+Tab (posted keys cannot hold Ctrl), the back date in the other three places, the transfer warning, the credit limit on Pay Now, zero MRP in the item form and import.

### E-144  2026-12-26  Claude Code (Opus 5.6)  Hold invoice settings and other Invoice Settings that did nothing
- **References:** the settings page (`19_Settings_Deep/01_Invoice`) and the setting names in `reports/original-system-map/08_SETTINGS_GATES.csv`. They give names and defaults, not behaviour. The original was not started, so what follows is what the labels say, not proven behaviour.
- **Number of days to hold invoice (default 1):** Held Invoice (F7) lists bills held today or in the last N days; 0 lists all. Older bills are not deleted: a count is shown under the list, and a larger number brings them back. Deleting them would have been a guess that loses data.
- **Tokens:** "Print Token on Hold Invoice" prints the items without prices. The slip carries the hold note or the time, because a held bill has no number and the next bill takes the one on screen. "Print Token for Removed Items" prints a "REMOVED ITEM" slip. If printing fails the bill is still held or the item removed, and the status text says so.
- **Also built:** the settings listed in `reports/settings-gap-list.md` with the mark E-144.
- **Changed by a default:** a bill with a total of 0.00 is refused ("Invoice amount is zero.") unless "Allow Invoice OR Advance Booking with Zero Grand Total" is ticked. The Item Name box finds search codes only with "Accept Search Code in Item Name" ticked. Both follow the original's defaults.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 792. On screen on copies: with the default settings the billing screen is pixel for pixel as before; the new columns, the quantity question, the missing sales executive, the first control, the hold days with an old bill, the removal limit, both tokens as far as the printer's own window, the Pay Now tab, the hidden Express Pay button and the offer panel. Evidence: `live_parity/E144_invoice_settings`.
- **Not checked on screen:** the printed token itself, the price question, the zero total refusal, one line per item, the added % in Show Purchase Price, the number of receipts, and a settings change that takes effect when Set-Up closes.
- **Known limits:** the removal count starts again when the bill is held and picked up. The place and width of the new columns are our own.
- **Not built on purpose:** "Cash Register Start is required to make Invoice": a start with a zero balance is not stored today, so such a register could never bill. "Delete Attached Tokens when Invoice is Cancelled": SmartPOS keeps no tokens for an invoice.

### E-143  2026-12-26  Claude Code (Opus 5.6)  Startup Windows, and access rules for held invoices, estimates, categories, taxes and settings
- **References:** tutorial D227 (Startup Windows is "user (login) specific"). The names of the new functionalities are our own; no reference shows the original's. The original was not started.
- **Startup Windows (Settings > General):** Billing Window, Setup Window or Dashboard opens over the billing screen after sign-in, also after an idle logout. Each login has its own value, kept as `gen.startup@<login>`; `gen.startup` is the default. A login without access to Set-Up stays on billing.
- **New functionalities:** Held Invoice - Add / Pick, Estimate - Add / View / Delete, Category - Add / Edit / Delete, Tax - Add / Edit / Delete, Settings - Change. The store refuses held invoices, estimates and settings. Categories and taxes are refused by their windows, the item form and the item import, because `ProductCatalog` does not know the login. The pages hide the tiles; the buttons on the locked billing screen stay and show the refusal.
- **Settings are saved first and used after that:** a failed save used to leave the new values in memory (`StoreData.ChangeSettings`).
- **Rules that exist already:** a new functionality is put into its group when older rows or an older export file are loaded, so a rule for the whole group covers it. One that the user takes out stays out. "Settings - Change" alone does not open Set-Up, or a login kept out by a rule for each Set-Up functionality would have got in again.
- **Converting an estimate** needs Sales Invoice - Add, not Estimate - Delete.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 789 (13 new). On screen on copies: Setup Window for one login and Dashboard for another, closing both; the value set in General Settings, kept after a restart and not used for the other login; with everything denied, the refusals of hold, pick, estimate and settings, and the hidden tiles of Estimates, Tax Management and Category Manager. Evidence: `live_parity/E143_startup_and_rights`.
- **Not checked on screen:** the tiles of Tax Manager, the refusals in the item form and the item import, the estimate buttons in Pay Now, a login kept out of Set-Up with Setup Window as its start, and the start window after an idle logout.
- **Known limits:** a rule for a group that the user renamed or made does not get new functionalities. "Print Estimate" follows Estimate - View. The manager pages behind Settings (Email, Fields, Category Tree) are closed only by their opener.
- **Test traps:** Set-Up takes the title of its open page, so keep its handle. The probe's `Load()` does not read `ConfigSettings`; use its `SavedSettings()`.
- **Left over / next:** the rest of LIVE-G07 has no picture to compare with. D2-016, D2-021, D2-365, D2-362 and LIVE-G11 need the user.

### E-142  2026-12-26  Claude Code (Opus 5.6)  Hold note on a held invoice (tutorial D661)
- **Reference:** tutorial D661 only. The original was not started for this.
- **Panel:** Settings > Invoice > "Show Hold Note Panel" (off by default) shows a strip under the billing grid as soon as the bill has an item: Choose, Hold Note with "..." (Manage Document Note, type Hold Note) and Alt+H, and Hold. With the setting off the billing screen looks as before.
- **"Ask For Hold Note":** F6 asks for the note when it is empty; Cancel stops the hold. The tutorial does not show this window, so its look is our own.
- **Where the note goes:** `SalesInvoices.HoldNote` (migration `0022_hold_note.sql`). It stays with the held invoice, comes back on pick and is saved with the sale or estimate. Held Invoice (F7) shows and searches it first; Sales Invoice Manager shows it in "Hold Invoice Note".
- **Fixed on the way:** an action that needs an empty bill went on after "Hold Invoice" even when the bill was not held.
- **Own decisions:** the panel follows the setting at once, so there is no "Restart?" box. The "..." list shows only hold notes. "Choose" says that the other bottom panels are not built yet.
- **Checked (verified):** build 0 errors, 0 warnings; `tools/posting-probe` on a copy ALL PASS, 776. On screen on copies: panel off, on with an empty bill, on with an item; add and pick a note; Hold; F6 with Cancel and with a note; search with and without a match; pick; Express Pay (the note is on the sale). Evidence: `live_parity/E142_hold_note`.
- **Not checked:** Alt+H, the Choose message, and Pay Now or an estimate with a note on screen (the probe covers their save). "Number of days to hold invoice" and "Print Token on Hold Invoice" were not looked at.
- **Test trap:** closing Returnable Amount cancels an Express Pay by design; a test must press OK. With OK the sale prints, which opens the PDF printer's "Save Print Output As" window on this PC.

### E-141  2026-12-26  Claude Code (Opus 5.6)  View Ledger, Stock Ledger, Held Invoice and Item Stock Details follow the original (LIVE-G07, part)
- **References:** `02_Sales_Invoice_Manager/0010`, `live_parity/purchase-return/18`, `Manage_Stock_tile_Stock_Ledger.png`, `17_SetUp_Page2/0151`, `01_Main_Billing_Screen/0024`, `05_Test_Sale_Workflow/0029`, `behaviour_map/23` probe 03.
- **Ledgers:** both use `AutoGrid`, with the date column fixed at 141 as in the original. The Stock Ledger has its columns: Document Number, Warehouse Name and Company Name instead of Warehouse and Item Name.
- **Held Invoice (F7):** laid out as the original, with Hold Note, Customer Name, Mobile Number, Billing Mobile Number and Cash Register first, and Search, "!" and "->". The original's further columns are out of sight in the picture, so Held At, Sales Executive, Items and Total after them are our own.
- **Item Stock Details:** laid out as the original, with "..." for the Item Manager and a search over the list. An unknown item gives a box instead of red text. The window looks items up itself (`StoreData`), so its three callers no longer pass a lookup.
- **Not changed on purpose:** Invoice Details: the original has fixed widths there and cuts the text with "...".
- **Checked (verified):** build 0 errors, 0 warnings. On screen on a copy: both ledgers with rows, stock of an item by barcode, unknown barcode, the item picker opens, hold, search without a match, show all, pick. Evidence: `live_parity/LIVE-G07/E141`.
- **Not checked:** the last width change (Customer Name and Warehouse Name to 120) was built but not photographed. "Force Reload Invoice" is ticked and has no effect, because SmartPOS always loads the bill as held; what it does in the original is not known. Hold Note is always empty: SmartPOS has no hold note yet.
- **Left over / next:** LIVE-G07: report results and `PickerWindow` lists have no picture to compare with. The hold note (tutorial D661).

### E-140  2026-12-26  Claude Code (Opus 5.6)  Access Rights: copy a functionality from a button, Paste, Allow / Block Access By Default (D2-037)
- **Original:** tutorials D393 (Alt + right click copies one functionality, Shift + Alt + right click adds to those copied, Paste on a functionality group) and D048 (Block Access By Default on a functionality).
- **Done:** `Access.WatchCopy` listens to every button of the app and copies its `Access.Right`. All tiles with a right have one, also the tool strip, Express Pay, Pay Now and the Manage Stock function. Paste is grey while nothing is copied. Allow / Block Access By Default, on functionality groups and on functionalities, makes a rule for every login and computer; any rule for a login, group or computer wins over it, and administrators are never blocked.
- **Fixed on the way:** the store refused a rule without a login or computer, so a default rule could not be saved.
- **Checked (verified):** build 0 errors, 0 warnings. Probe on a copy: ALL PASS, 771 checks (3 new). Copy, add, Paste and the grey state were run on the real pages in memory. On screen on a copy: block and allow for a group, block for one functionality, saved, and a cashier then does not see Add GRN. The billing screen looks the same. Evidence: `live_parity/D2-037`.
- **Not checked:** the real Alt + right click with a mouse (a posted click does not reach WPF; the key and button logic was called directly), and what the original shows after a copy. A grey button cannot be copied, because it gets no mouse input.
- **Left over / next:** LIVE-G07.

### E-139  2026-12-26  Claude Code (Opus 5.6)  Settings > General > "Remind Database Backup" does its work
- **Goal:** the user asked for the reminder next.
- **Original:** only the check box is documented (`19_Settings_Deep/05_General`, on by default; ConfigSettings name `RemindForDatabaseBackup`). No tutorial, screenshot or note shows the reminder itself, its text or its interval, so these are **our own choice**, not a copy.
- **Done:** after the first sign-in of a start (not after an idle logout) a Yes/No box says when the database was last backed up, or that it never was, and offers Backup Database. It appears when the last backup was made before yesterday, the setting is on, and the login may use Database - Backup. The time is kept in the setting `bak.last`, written by Backup Database and by the backup on close.
- **Also:** the backups on close are named as the original names its own: `<database> - 2026-12-26 19-44-23-270.bak` (read from the original's backup folder). This corrects the name given in E-138.
- **Checked (verified):** build 0 errors, 0 warnings. Probe on a copy: ALL PASS, 768 checks. On screen on a copy: never backed up (No goes on to billing), old (Yes backs up, time stored), recent (no box), switched off (no box), login without the right (no box), time stored on close. Evidence: `live_parity/E139_backup_reminder`.
- **Not checked:** when and how the original reminds. A backup made outside SmartPOS is not counted.
- **Left over / next:** D2-037. "Startup Windows" in the same dialog is saved but does nothing yet.

### E-138  2026-12-26  Claude Code (Opus 5.6)  Backup Database, Restore Database and the backup on close (D2-315, CODE-9ad8bce6, CODE-cd955091)
- **Goal:** the second part of the user's request: a real Backup Database.
- **Original:** tutorials D629, D571, D148 and D019, and the screenshots `footer_Backup_Database`, `footer_Restore_Database` and `s06_Backup` in `behaviour_map/25_Set_Up`. Titles, file type and texts are copied from them (with SmartPOS as the name).
- **Done, backup:** Set-Up > Backup Database, Databases > Backup Database and "Yes" in the bulk-change warning ask for a file and write a checked .bak. A bulk change now stops when that backup is cancelled or fails; before, "Yes" only said it was not built and went on. SQL Server's service cannot write to the user's folders, so the file goes through `%LOCALAPPDATA%\SmartPOSv1\Backup`, where only the user and that service have access, and is then copied. An older file at the chosen place stays until the new one is complete.
- **Done, restore:** two warnings and a file, as in the tutorial. The file is restored beside the current database and checked (a SmartPOS database, not from a newer version), the current database is backed up as `<name>_before_restore_<time>.bak` in the backup folder, and then the two change places. Until then a failure changes nothing. SmartPOS then starts again. It is refused while SmartPOS is open on another till, or when the database is on another computer.
- **Done, close:** Settings > Backup is used: on close, folder, number to keep. Only files named `<database>_<date>_<time>.bak` are ever deleted.
- **Rights:** Database - Backup and Database - Restore are asked. The backup on close asks no right.
- **Checked (verified):** build 0 errors, 0 warnings. `tools/posting-probe` on a copy: ALL PASS with 16 new checks (damaged, missing, foreign and newer files refused, other till refused, tables equal after the restore, the safety backup brings the data back, no database or file left over). On screen on a copy: backup, a changed row, restore, the row is back, SmartPOS starts again at the login window, and on close a dated backup is written and only 10 are kept. Evidence: `live_parity/E138_backup_restore`.
- **Not checked:** the original's restore (it would replace the live database) and its box while it restores; the look of the wait box "Database backup in progress" (a see-through window cannot be captured; its title was seen); the default folder `C:\SmartPOS\Backup`; the Databases tile and the bulk-change "Yes" on screen; a SQL Server on another computer; a user who may not back up in SQL Server.
- **Known limits:** SQL Server lists another till only while it holds a connection, so close the other tills before a restore. "Remind Database Backup" (Settings > General) still does nothing.
- **Left over / next:** Remind Database Backup, D2-037, the rest of LIVE-G07.

### E-137  2026-12-26  Claude Code (Opus 5.6)  Access rights are enforced in every document, master and stock function
- **Goal:** the user asked to enforce the access rules of E-136 first, then to build Backup Database.
- **Done:** `StoreData.CurrentLogin`, `May`, `Require`, `NoAccess` and `ActsAsAdministrator` (`Services/StoreData.AccessRights.cs`). Every public save and delete of the store asks its functionality, most of them through a new `Post(functionality, failure, work)` overload, so no screen can get round a rule. `Views/Access.cs` (new) hides denied tiles and shows "You do not have access to <functionality>." in an `Error` box. `RecordManagerView` has `right:` on `AddTile` and `UseRights` for Insert, Enter and Delete. The billing screen asks before Express Pay, Pay Now, Receive Payment, Sales Return, Cash Transfer, adding an unknown barcode and a permanent price change; its look did not change. An import asks "Supplier - Add" before it creates anything.
- **Security fix:** before this, a login that could edit employees could set the administrator's password, or give someone the Manager designation and so the Administrators group. Now only an administrator can add, change or delete an administrator's login (`AdministratorProblem`).
- **New functionalities:** Receive Payment - Delete, Purchase Return - Add / View / Delete, Business Location - Delete. As before, no rule means allowed, so nothing changes for existing logins.
- **Choices to know:** cancelling a received payment and converting a purchase return to draft need the Delete right. Merge Suppliers needs Supplier - Delete. Customer groups and loyalty points need Customer - Edit. "View" rights stop the details, not the list; only Manage Stock - View stops the whole page. Start Cash Register has no right, because every cashier needs it.
- **Checked (verified):** build 0 errors, 0 warnings. `tools/posting-probe` on a copy: ALL PASS, 752 checks; the new ones try 38 denied saves and deletes and find tables and memory unchanged, then the same login without rules. On screen on a copy, signed in as a cashier with ten deny rules: tiles hidden in Items, GRN, Customers, Receive Payments, Cash Registers, Employees and Sales Invoice Manager; Insert, Enter and Delete refused; Manage Stock refused; Express Pay and Pay Now refused with no new invoice; saving the administrator's employee refused. Evidence: `live_parity/E137_access_enforced`.
- **Not checked:** the original's own message for a refused function (tutorial D439 only says the user cannot see the function), Suppliers, Make Payments, Purchase Returns, Transfer Stock, Business Location and Sales Return pages on screen with deny rules, Item Batch Manager, the import refusal on screen.
- **Left over / next:** Backup Database.

### E-136  2026-12-26  Claude Code (Opus 5.6)  Access Rights: groups, rules, export and import are real and saved (D2-038)
- **Original:** not started. Read from `13_Business_Location_Employees/0096` and the tutorials D082, D285, D296, D393, D422, D439 (pictures of the pages, not only their text).
- **Bugs found and fixed:** a removed rule was never saved and came back after a restart; deleting an employee deleted every rule of the login groups; rules of a renamed login were lost; computers and the computer and functionality
  groups were fixed sample lists; saving an employee put the login back into the group of its designation; two export tiles had each other's names.
- **Done:** `Services/StoreData.AccessRights.cs` holds it all. `ChangeAccess` saves in one transaction and puts memory back on failure. Computers, computer groups and functionality groups are rows of the Set-Up table `access_groups`;
  login groups, logins and rules keep their own tables. The page has trees with members, Create New Group, Create New Computer, Rename, Delete, drag and drop, and the rule menu Allow / Do Not Allow Access and Remove This Access Rule.
  The list shows every rule (it used to be filtered by what is picked), Access is 1 or 0.
- **Export / import (`Services/AccessRightsFile.cs`):** `ACCESSRIGHTS.SPART` (template: groups) and `ACCESSRIGHTS.SPARD` (data: also login groups of logins, computers, rules), JSON, never a password. A file is checked whole before anything
  changes. Unknown logins and functionalities are left out and named in the message. Reset keeps Administrators and its logins.
- **Rules of our own, for safety (not seen in the original):** the Admin login cannot be restricted or moved (D439 says so for the original's super user); only an administrator can change who the administrators are, also through an
  import, or change an administrator's password; every change needs "Access Rights - Change". The exact rule wins over its group, and at the same level Deny wins.
- **Checked on database copies:** build 0/0; posting probe ALL PASS with 20 new access checks (restart, failed save, ten damaged or wrong files, import twice). On screen: groups, computer with a bad IP address, rule menu, Delete key, both
  exports, reset and import, wrong file, rename, delete, restart. The drop rules were run in memory without a mouse. No new line in error.log. Pictures and files in `live_parity/D2-038/`. Copies dropped, connection.json put back.
- **Not checked:** dragging with a real mouse; the original's own files (SmartPOS does not read them); saving an employee on screen after a group change (the probe covers it); the reset and import of data on screen (the probe covers it).
- **Not built:** Paste, Allow / Block Access By Default (they say so) and Alt + right-click to copy a functionality name (D2-037, stays OPEN); the original's Password pane protects functionalities with a password, ours sets login passwords.
  "Yes" in the backup question still says that the backup is not built. Only Change Price, Spot Discount, opening Set-Up and Access Rights changes obey the rules today; the other functionalities can be set but nothing asks for them.
- **Note:** commit `25825fc3` ("... E-133") holds only build output and has no entry here; it was not made in this session.

### E-135  2026-12-26  Claude Code (Opus 5.6)  Item picker, Access Rights, Category and Tax Manager size their columns (LIVE-G07, part)
- **Original:** not started. Read from `07_Items/0055`, `07_Items/0056` and `13_Business_Location_Employees/0096`.
- **Done:** the four lists use `AutoGrid`. The item picker (billing, Item Name "...") filters by the picked category tree on every level; "!" goes back to all items.
  Category and Tax Manager: "!" and "->" were dead buttons called Previous / Next page; they clear the search and go to the next match, as everywhere else.
- **Checked on a database copy:** build 0/0. Item picker: 14 items, tree node Dairy 2, Show Images, F8 passes the item on. Category Manager: search, clear, next, Show Images, OK fills the item form. Tax Manager and Access Rights opened
  and compared with their pictures. No new line in error.log. Pictures in `live_parity/LIVE-G07/E135/`. Copy dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** real mouse use; "..." in the item picker with another tree; "!" and "->" in Tax Manager (the same code as Category Manager); Access Rights with many rules; Remove Rule by Delete key. The posting probe was
  not run after E-134: no posting code changed.

### E-134  2026-12-26  Claude Code (Opus 5.6)  Select Company filters Profit And Loss, Balance Sheet and Trial Balance (D2-066)
- **Original:** not started. `live_parity/D2-066/original/bs1.png` shows an empty Select Company box; the live figures of E-129 were read with it empty, so empty means every company.
- **Done:** `ProfitAndLoss`, `BalanceSheet`, `TrialBalance`, `AccountBalances`, `AccountsOfLine` and `StockValue` take a company. A line opened with Enter shows the accounts and balances of the company in the statement.
  Delete empties the box.
- **Found:** stock moves of two warehouses that are not in the warehouse list would have dropped out of every company; they count for the first location. Negative stock counts as nothing within its company, so the stock values
  of the companies can add up to more than the whole.
- **Checked:** build 0/0. Posting probe on a copy ALL PASS, 685 checks, 7 new with two companies (accounts, Trial Balance, Profit And Loss and stock per company, a company without locations). On a second copy: Trial Balance from
  01/01/2020 for all, for the only company (the same figures) and after Delete. No new line in error.log. Copies dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** the original with a company picked (its rule for stock and for shared accounts is assumed); two companies on the screen, because the sample data has one; the accounts window with a company; real mouse use.

### E-133  2026-12-26  Claude Code (Opus 5.6)  Items, GRN, Manage Stock and both sales managers size their columns; the sizer is fast on long lists (LIVE-G07, part)
- **Original:** not started. Read from `07_Items/0058`, `08_GRN_Purchase/0067`, `09_Stock/0068`, `02_Sales_Invoice_Manager/0007`, `03_Sales_Return/0011` and `live_parity/D2-015`.
- **Done:** the five lists use `AutoGrid` in the original's frame, so names, dates and amounts are not cut. Next Page adds 25 rows on Items (was 50) and Manage Stock (was 100, and it turned the page instead of adding).
  Items: the category tree of the filter panel follows the picked tree ("..." was off), all levels of it.
- **Found and fixed, speed:** the hidden WinForms grid needs 2 to 4 ms a row, so a list of 5,000 invoices would have taken 13 s. For more than 60 rows only the rows with the widest texts of each column go through it, and
  a row height is measured once per wrapping pattern. On 32 random lists of 80 to 230 rows the widths were equal in 31 (one column of very long random texts was 70 px narrower).
  Row heights differ on purpose: the old way left some rows one line too high, never too low.
- **Checked on a database copy:** build 0/0. Items with 70 items: 25, 50, 70 rows, Show Images, Show Purchase Price, picture view, tree node Dairy; Manage Stock Next Page, Show Images, a hidden column; GRN with a hidden column;
  Sales Invoice Manager with 3,011 invoices: open about 1 s, search 0.3 s, Pending filter. No new line in error.log. Pictures in `live_parity/LIVE-G07/E133/`. Copy dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** real mouse use; the tree "..." on Items with another tree (the same code as in E-132); "Next" (->) search over more than one page; the managers as pickers and as item or register history. The posting
  probe was not run: no posting code changed. Show Categories by Level still has its "..." off.

### E-132  2026-12-26  Claude Code (Opus 5.6)  Category trees are saved and used; Set-Up lists survive a restart (D2-247)
- **Original:** not started. Used `live_parity/D2-066/original/st_open.png` (Stock Transactions shows no tree until Apply, white tree box) and tutorial D237 p4 to p6 (a new tree starts empty,
  "Category Tree Name", "Saved successfully.").
- **Cause of the empty Selected Order:** Default was seeded as the text "Category, Brand, Type" and every reader wanted a list. Behind it were two larger faults: `SetupMiscRepository.ToXml` wrote every
  list as its .NET type name, so its content was lost at the next start, and the tree window never saved at all. Six rows (one in each of six tables) of the working database hold only such a type name.
- **Done, storage:** lists are stored as JSON with their kind; an unknown list type is refused; an old lost list is read as empty. One reader for names, `SetUpRecord.List`. `PoLine` moved to `Models`.
- **Done, saving:** Category Tree, Collections, Price Lists, Document Notes, graph groups, Access Requests (delete), Event Logs (delete all) and deleting a manual journal now save at once. Before, their change
  reached the database only if some later action saved the Set-Up tables.
- **Done, trees:** `DrillTree` / `DrillNode` follow the order of the picked tree. Apply on Stock Transactions builds that tree and a click filters by the node; Expand All and Collapse All work on every level. "..." on the
  Daily Sales, Stock and Sales Invoice Quantity Drill Down opens the Category Tree Manager (it was a "not built yet" box).
- **Checked:** build 0/0. Posting probe on a copy ALL PASS, 678 checks, 9 new (each list kind after a reload, an old lost list, a refused list type). On a second copy: Default shows Category, Brand, Type; tree
  "By Unit" added, ordered, saved, still there after a restart; Stock Transactions, all three drill downs and Pictorial Billing follow a picked or changed tree; a copied collection is in the database at once.
  No new line in error.log. Pictures in `live_parity/D2-247/E132/`. Copies dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** the original's own Category Tree Manager in use; real mouse use; rename, delete and Use This Tree For EShop; on screen: saving Price Lists, collection members, Document Notes, graph groups,
  Access Requests, Event Logs, journals and purchase order lines (the storage of the lists is covered by the probe). A tree by Supplier shows only All, because no demo item has a supplier.
- **Assumed:** a tree without fields counts as Default when it is applied, and Save refuses it.

### E-131  2026-12-26  Claude Code (Opus 5.6)  All manager pages size their columns to the content; Stock Transactions laid out as the original (LIVE-G07, part)
- **Original:** not started. Read from the pictures 0074 to 0097, 0134 to 0159, 0205, 0215, 0217, 0221 and from the Stock Transactions capture of E-129 (`D2-066/original/st1.png`).
- **Done, lists:** `RecordManagerView.AddColumn` and `SidePane.Column` take no width any more; the last column fills. Estimates uses `AutoGrid` too. Image columns are an `AutoColumn` with `IsImage`.
  Yes / No, quantities and rates stand left as in 0149, 0156, 0159 and 0221; money stands right. The left panes (Warehouses, Customer Group, PriceLists, Business Locations) use the same large cells.
- **Done, text:** a text cell has a right margin of 1, not 3. WPF broke "Demo Store" and "Best Sellers" where WinForms does not, so the second line was cut. A fill column may now wrap (Note of Cheques) but
  keeps room for its longest word. This replaces the rule of E-130 that it is never narrower than its content.
- **Done, pages:** one `UsePages` in the base page instead of five copies: bold "Next Page" above "Showing "25" Records", gone when nothing is left. The search now looks through all rows; it used to look only at
  the rows already shown on Item Locations, Reorder Manager, Profit & Loss, Price Lists and the paged spec lists.
- **Done, Stock Transactions:** filters over the full width, category pane (272 px) and the hide / show arrow below them, "..." beside Default opens the Category Tree Manager. That window now opens at the
  original's 830 x 464; at 560 x 300 it cut its right-hand buttons.
- **Found on the way and repaired before the commit:** Item Locations, Reorder Manager and Collections did not open, because their left pane selects a row before the list has columns.
- **Checked on a database copy:** build 0/0; every changed Set-Up page opened (`live_parity/LIVE-G07/E131/`), no new line in error.log after the repairs. Next Page 25, 50, 75, 80 rows; pane hidden and shown; Show Images
  off on Customers; sort by Customer Code; pickers Customer Manager, Business Locations, Select GRN, Category Tree. Copies dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** real mouse use; Show Images on Employees, Suppliers and Reports; the pickers for suppliers, employees, cash registers, warehouses and reports; the search over more than one page;
  long lists (speed). The posting probe was not run: no posting code changed.
- **Assumed:** the other paged lists drop "Next Page" at the end like Stock Transactions does.

### E-130  2026-12-26  Claude Code (Opus 5.6)  Every TablePageSpec list sizes its columns to their content (LIVE-G07, part)
- **Original:** not started. Read from the full-screen pictures 0140, 0144, 0156, 0157, 0216, 0218, 0219 and 0220: columns fit their content, "Yes" stands left, the last column takes the free width.
- **Done:** `TablePageSpec.AutoSize` is the default (18 pt, header as high as its captions); the fixed widths are gone from `Col(...)`. A fill column in `GridAutoSize` is never
  narrower than its content needs, which also counts for Transfer Cash and the statements.
- **Checked on a database copy:** build 0/0; 15 pages opened on Set-Up pages 2 to 4, 14 of them spec lists without cut text (`live_parity/LIVE-G07/E130/`). The From after To box of the
  statements (open in E-129) shows the original's words. Copy dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** the lists of `HiddenModuleSpecs.cs`, picker windows, sorting by a click on a header, Transfer Cash after the fill change, lists with many hundred rows (speed).
  The posting probe was not run again: no posting code changed after E-129.

### E-129  2026-12-26  Claude Code (Opus 5.6)  Statements measured on the live original, accounts behind a group, Stock Transactions dates (D2-066, part)
- **Original:** started with the user's approval, Balance Sheet and Stock Transactions opened with one real double-click each, only viewed, nothing saved, no setting changed, closed again.
  My quick clicks on another statement while one was loading raised its error "Busy dialog box with name "LOADLEFTPART" is already being displayed!"; Continue, no harm seen.
  Pictures: `live_parity/D2-066/original/`.
- **Measured rules:** Current Assets = banks, cash and debtors; Current Liabilities = creditors and duties & taxes (6,350.82 = 3,548.63 + 2,802.19 of the 92 captured entries).
  Every line stands by the sign of its balance: debit left on Profit And Loss and Trial Balance, right on the Balance Sheet. A profit stands left, a loss right.
  "Diff. in Opening Balances" is what balances the sides: the opening stock entered WITHIN the period (booked 01/04/2016), left on the Balance Sheet, right on the Trial Balance. From a later
  date it is 0 (or a cent of rounding). The Balance Sheet counts the CHANGE of the stock in the period, inside Current Assets or as the line Closing Stock. FIFO changes the stock value only,
  not the opening stock entered and not the Trial Balance. The page starts empty with today in both dates; another statement loads at once, a tick or a date waits for View Details.
  From after To gives an Information box. Double-click on a group opens Manage Financial Account with the group's accounts that have entries, balances as of To, a debit negative;
  Profit & Loss A/c opens the four profit and loss accounts; a stock line opens nothing.
- **Correction of E-128:** it took the whole closing stock and the stock before From as the difference. That holds only when the period starts with the books.
- **Stock Transactions in the original:** opens with every transaction though the dates say today; View Details applies the dates. Double-click on a sale opens Sales Invoice Details.
  "Showing "16" Records" and Next Page only while there is more, else "Total Records". Two more columns: Document Type, Document Number Number (its caption).
- **Built:** one `Statement` record and `ProfitAndLoss` / `BalanceSheet` / `TrialBalance` / `AccountsOfLine` in `StoreData.SetUp.cs`; the page laid out as the original (no tiles, no search,
  framed totals); `SetUpListSpecs.AccountsOfStatementLine`; `AutoColumn.Value` and `TableColumn.Value` for a worked-out column; Stock Transactions as above, a sale or purchase row opens its document.
- **Checked:** build 0/0; posting probe ALL PASS, 669 checks, on a copy. On a second copy: three statements from 01/01/2020 agree on both sides, ticks and dates wait, Enter on a group opens its
  accounts and they add up to the line, Stock Transactions shows all, 0 for today, all again from 2020, a sale and a purchase open. Copies dropped, connection.json put back, SmartPOS stopped.
- **Not checked:** a real mouse double-click in SmartPOS (Enter was used), the From after To box in SmartPOS, a loss on the SmartPOS screen, what a purchase row opens in the original.
- **Assumed:** the places of Capital Account and Indirect Incomes (the original has no such figures).

### E-128  2026-12-26  Claude Code (Opus 5.6)  Balance Sheet and Trial Balance by account group (D2-066, part)
- **Original:** not started. Rules worked out from the figures in the tutorials D197 and D212: closing stock 1,24,282.06 - 33,800 = Current Assets 90,482.06; opening stock
  17,647.06 = "Diff. in Opening Balances", left on the Balance Sheet, right on the Trial Balance, where it is also part of Current Assets.
- **Changed behaviour:** both statements list the main groups (Current Assets, Current Liabilities, Profit & Loss A/c, Purchase / Sales Accounts ...). Before, the Balance Sheet
  listed smaller groups and made up a Capital Account to balance, and the Trial Balance listed accounts. The Trial Balance tile on Financial Transactions still lists every account.
- **Built:** Show Closing Stock (Balance Sheet only), Diff. in Opening Balances, FIFO on both.
- **Checked:** build 0/0; posting probe 651 of 651 on a copy, 24 of them these statements from four start dates, with and without FIFO and Show Closing Stock. On a second copy
  the three pages were opened from 01/12/2026: 99,150.00 on both sides, 99,150.00 with the stock shown, 100,666.10. Copies dropped, connection.json put back.
  Picture: `live_parity/D2-066/`.
- **Assumed:** Bank Accounts, Cash-in-hand and Sundry Debtors belong to Current Assets, Sundry Creditors and Duties & Taxes to Current Liabilities; a profit stands left, a loss right.
- **Not built:** double-click on a group (the original opens Manage Financial Account on that group). The filter rows are not indented as the original's.

### E-127  2026-12-26  Claude Code (Opus 5.6)  No cut amounts or captions on the Set-Up lists (LIVE-G07, part)
- **Original:** not started, no new measurement. This is a repair of SmartPOS, not the original's exact sizes.
- **Done, in `RecordManagerView`:** the header is as high as its wrapped captions need (at least 30), and a number column added with `AddColumn` grows to its widest amount.
  The Warehouses list on Item Locations and Reorder Manager has the same header rule.
- **Checked on a database copy:** build 0/0; 23 lists on Set-Up pages 1 to 3 opened and looked at (`live_parity/LIVE-G07/smartpos_lists_*.png`). Copies dropped, connection.json put back.
- **Not checked:** the lists on page 4 and the pickers. Long names, barcodes and dates are still cut where a page has fixed widths; only `UseAutoColumns` pages size those.

### E-126  2026-12-26  Claude Code (Opus 5.6)  Daily Sales, Profit & Loss, statements and Stock Transactions sized as the original (LIVE-G07, part)
- **Original:** not started. Read from `0165`, `0166`, `0150` and `0214`; both sets side by side in `live_parity/LIVE-G07/`.
- **Done:** these four pages use `UseAutoColumns`, so no amount is cut (Opening Stock 89,639.00 read "9,639.00"). The two statement lists share the width equally and have the same
  font. The filters of Daily Sales and the statements stand on the original's rows (location or company, then Time Range / From / To / View Details, then Total Amount).
- **Checked on a database copy:** build 0/0; the four pages opened with rows and compared with the pictures. Copy dropped, connection.json put back.
- **Not checked / not built:** the original's Profit & Loss has a further column after Total Purchase whose caption is cut in the picture ("Tot... Ret..."); Next Page on the new lists.

### E-125  2026-12-26  Claude Code (Opus 5.6)  Dates of the statements, Time Range on the Set-Up pages, FIFO stock value
- **Original:** not started. Read from `20_SetUp_Page4/0213`, `0214`, `18_SetUp_Page3/0165` and the tutorials D197 / D212 (Balance Sheet and Trial Balance drill down).
- **Changed behaviour:** on Daily Sales and on Profit And Loss / Balance Sheet / Trial Balance the From and To dates always count and Time Range only adds the times. Before,
  Daily Sales showed today and the statements showed everything until Time Range was ticked. From of the statements starts at today (was 1 January), so pick the start of the year
  for a full Balance Sheet, as the tutorial says.
- **Built:** Time Range with the time in the box on Daily Sales, the statements, Stock Transactions and Financial Transactions (`DateTimeBox.BindRange`; `RecordManagerView.AddDate`
  now makes a `DateTimeBox`). Use FIFO To Get Stock Value did nothing; `StockValue(asOn, fifo)` now values what is left at the newest GRN prices, else at the last purchase price.
  `AccountBalances` and the statements take exact moments. View Details on Stock Transactions reads the list again; it used to open the selected row (Enter / double-click still do).
- **Checked:** build 0/0; posting probe 629 of 629 on a copy, 3 new ones with the tutorial's FIFO example. On a second copy: Daily Sales of 25/05/2026 1,648.00, to noon 1,106.00;
  Profit And Loss, Balance Sheet (58,096.60) and Trial Balance (56,715.41) have equal sides; Stock Transactions to 10:41 AM leaves out the later sale. Copies dropped, connection.json put back.
- **Not checked / assumed:** what View Details does on the original's Stock Transactions; FIFO for opening stock and returns (last purchase price is used); the original's
  "Diff. in Opening Balances" line and Show Closing Stock box are not built; the original lists account groups in the Trial Balance, SmartPOS lists accounts.
- **Found:** amounts and headers are cut on Daily Sales, the statements and Stock Transactions (fixed column widths, LIVE-G07).

### E-124  2026-12-26  Claude Code (Opus 5.6)  Time inside the date box (LIVE-G08); Apply Time Range in View Ledger
- **Original:** not started. Read from `live_parity/D2-002/original_time_range.png`. That View Ledger shows its times the same way is assumed.
- **Done:** new `Views/DateTimeBox.cs`, a date box that shows "10/12/2026 12:00 AM" while its Time Range box is ticked; Up / Down change the part at the caret,
  Alt+Down opens the calendar, a text that is no date goes back. Used by Daily Sales Drill Down (was a separate time box) and View Ledger, where Apply Time Range
  was not built. To counts to the end of its minute. `ShowTime` is bound to the tick; a Click handler misses a tick set through UI Automation.
- **Checked on a database copy:** build 0/0. 25/05/2026: whole day 1,648.00, to 12:00 PM 1,106.00, 12:00 PM to 3:06 PM 542.00, as the invoices say. Ledger of one
  customer: nothing to 12:44 PM, both rows to 12:45 PM, opening balance 429.00 from 12:46 PM. A wrong text, Up / Down on all six parts, and the tick off again.
  Copy dropped, connection.json put back. Pictures: `live_parity/LIVE-G08/`.
- **Not checked:** Alt+Down, a date picked in the calendar while the time shows, typing with a real keyboard. The other Set-Up pages with a Time Range box still
  filter by whole days (Daily Sales, Profit & Loss, Stock Transactions, FA Transactions).

### E-123  2026-12-26  Claude Code (Opus 5.6)  Grid headers never break a word; New GRN header and buttons
- **Original:** not started. Read from `08_GRN_Purchase/0065`, `live_parity/D2-007/original_new_grn.png` and `02_Sales_Invoice_Manager/0008`.
- **Done:** `HdGridHeader` cuts a word that is too long instead of breaking it (theme, every grid without its own header). New GRN: header 16 px and centred (was 20 px,
  top), "Qty/Weight" kept together, Save In Draft (Ctrl+S), Save & Print (F5) and Pick Message show their whole caption.
- **Checked on a database copy:** build 0/0; New GRN with one item compared with 0065 (`live_parity/GRN-header/`); the billing screen is unchanged (empty, three lines,
  tax details; the only differing pixels are the caret and a mouse-over frame). Nothing saved. Copy dropped, connection.json put back.
- **As the original, left alone:** Sales Invoice Details cuts long amounts to "25..."; the original does too (0008).
- **Not checked:** the other grids' headers were not opened one by one.

### E-122  2026-12-26  Claude Code (Opus 5.6)  Maximized dialogs fill the screen again
- **Original:** not started. Compared with the saved `live_parity/D2-007/original_new_grn.png`.
- **Done:** `DialogBase.FitToScreen` leaves a maximized window alone. It used to wrap New GRN in a Viewbox (blank band on top, no line area; found in E-121).
- **Checked on a database copy:** build 0/0; New GRN, Sales Invoice Manager and Sales Invoice Details opened and fill the screen. Copy dropped, connection.json put back.
- **Not checked:** a screen of another size or scaling; restoring such a window from maximized to normal.

### E-121  2026-12-26  Claude Code (Opus 5.6)  Date box, scroll bar, sort arrow (LIVE-G05, LIVE-G06)
- **Original:** not started. Measured on saved pictures; the mouse, focus and disabled states come from the Windows theme parts drawn off-screen.
  Evidence and numbers: `live_parity/LIVE-G05-G06/`.
- **Done, all in `Themes/Theme.xaml`:** `HdDatePicker` has its own template and is now also the look of every `DatePicker` without a style; an unkeyed
  `ScrollBar` style; the sort arrow moved from `AutoGridHeader` to `HdGridHeader`, so every grid has it; `HdGrid` has a template in which the vertical
  bar runs up beside the headers. The main billing screen is locked: its grid uses the new base style `BillingGrid` and its window keeps the old scroll bars.
  The item list shows the arrow on Item Name only while its rows are in name order (new items come first, 0058).
- **Checked on a database copy:** build 0/0. The billing screen (empty, three lines, tax details) equals the previous build pixel for pixel except the blinking
  caret. Looked at Items, GRN, Manage Stock, Stock Drill Down, Held Invoice and New GRN. Item list scrolled to its end in both directions, GRN sorted by a header,
  calendar opened, a typed date taken. The resting scroll bar equals the Windows part exactly; under the mouse the arrows differ by a few edge pixels.
- **Not checked:** the real mouse (hover, dragging the thumb, a click on the calendar button): the hover look was only drawn off-screen. A billing list long enough
  to scroll. The other windows with a date box or a grid were not opened. The drop-down calendar is still WPF's.
- **Found, not caused by this and not fixed:** New GRN opens with a blank band on top and no room for its lines; the previous build does the same. A maximized
  window is a few pixels larger than the work area, so `DialogBase.FitToScreen` puts it in a Viewbox. Sales Invoice Manager and Invoice Details are also maximized
  `DialogBase` windows and may suffer from it (not looked at).

### E-120  2026-12-26  Claude Code (Opus 5.6)  Brand and type levels in two drill downs
- **Original:** not started. The tree All > Category > ufBrand > ufType, and the empty list under a type, were seen live only in Daily Sales Drill Down
  (`live_parity/D2-002`). Stock and Sales Invoice Quantity Drill Down are assumed to do the same.
- **Done:** new `Views/DrillTree.cs` (the tree and its nodes), used by Daily Sales, Stock and Sales Invoice Quantity Drill Down; Daily Sales had its own
  copy. Show Next level lists the groups one level down, with the header Category, ufBrand or ufType. Enter or a double-click opens the group. Under a type
  the list is empty and Total Records keeps its last count. Backspace goes up one level (before: straight to All).
- **Checked on a database copy:** build 0/0. By keyboard: Quantity and Daily Sales from All down to a type; Stock from All to a type, Backspace, Show Items
  and Apply; Show Items in Quantity. The Stock and Quantity numbers equal the database. Copy dropped, connection.json put back. Pictures: `live_parity/LIVE-G02/smartpos_*.png`.
- **Not checked:** mouse double-click; Show Items and Apply in Daily Sales after the change, and its numbers against the database; an item without a brand or a type (it
  should give a row with no name that does not open). Posting probe not run (no posting code changed).
- **Left over / next:** see Open work.

### E-119  2026-12-26  Claude Code (Opus 5.6)  Classic trees (LIVE-G02)
- **Original:** not started; saved pictures only. Evidence: `live_parity/LIVE-G02/`.
- **Done:** `WinTree` for Stock Drill Down, Sales Invoice Quantity Drill Down, Reports, Graph, Modify Report (own ring picture `tree_object.png`) and
  Access Rights > Logins (person picture). `TreeLineConverter` draws the line between several top nodes. The captions over the Reports and Graph trees
  are not bold any more, as in the pictures. The yellow `sd_folder*.png` had no use left and are gone, from `make_icons.py` too.
- **Checked on a database copy:** build 0/0; each tree opened and compared with the original's picture; picking a node filters the list in Stock Drill Down,
  Reports and Quantity Drill Down; the Down key moves the selection; a node of Modify Report and of Daily Sales Drill Down opens. The trees of
  Items and Daily Sales Drill Down look as before. Copy dropped, connection.json put back.
- **Not checked:** mouse clicks and double-clicks on a node, the Report Navigator picker, the picture of the column nodes in Modify Report (the original's
  was not seen; they have the ring too). Posting probe not run (no posting code changed).
- **Left over / next:** see Open work.

### E-118  2026-12-26  Claude Code (Opus 5.6)  Windows 11 buttons, check boxes and radio buttons (LIVE-G01, LIVE-G03)
- **Original:** not started. Colours and sizes were read from pictures saved earlier. Evidence and numbers: `live_parity/LIVE-G01-G03/`.
- **Done:** `WindowsButtonTemplate` for `WinButton`, `PlainButton`, `WhiteButton` and the item form's and Bulk Edit's own button styles; unkeyed
  `CheckBox` and `RadioButton` styles; `GridCheck` / `GridEditCheck` for the two grids with a tick column. The settings forms had private copies of the check
  box and radio button; they use the shared ones now. Three buttons without a style (Setup Reorder, Print Preview) got `WinButton`.
- **Checked on a database copy:** build 0/0; the main billing screen is identical pixel for pixel before and after; looked at Items, GRN, Manage Stock, Access
  Rights, Sales Invoices, Add New Item, Edit / View Item User Field, the bulk change warning, General Settings, Make Payment, Receive Payment.
  A check box and a radio button changed with the Space key; Select All ticked the rows of both payment grids. Copy dropped, connection.json put back.
- **Not checked:** a mouse click on a tick inside a grid, the pointer-over and pressed looks, and every window that is not named above. Posting probe not run (no
  posting code changed).
- **Known differences:** our tick is slightly bolder; the focused button keeps WPF's dotted line; combo boxes, date boxes and Close buttons are as before.
- **Left over / next:** see Current state.

### E-117  2026-12-26  Claude Code (Opus 5.6)  Merge Suppliers is saved
- **Problem:** the merge changed memory only, so the first supplier and its documents were back at the next start.
- **Done:** `StoreData.MergeSuppliers` in one transaction: GRNs, payments and purchase returns get the second supplier; advance, other pending and
  opening balance are added; the account lines, journal lines too, go to the second supplier's account; preferred supplier of items, purchase orders,
  supplier cheques, credit notes and manual round offs take the new name; the first supplier is deleted; one event log line. The undo steps of
  the accounts are now general (`_undoSteps`). Two side effects: a renamed customer, supplier or shop account now renames its journal lines too, and
  saving a document of a supplier that was deleted or merged is refused instead of bringing the supplier back.
- **Checked:** build 0/0. Posting probe 626 of 626 on a copy, 42 of them new: a failed write in each of seven tables changes nothing in memory or in the
  database, restart, books, account balances, merge into a supplier without an account. Through the Suppliers page on another copy: No changes nothing,
  Yes merges, still merged after a restart. Copies dropped, connection.json put back, the working database has its 3 suppliers.
- **Not checked:** the original's Merge Suppliers (its window, question and rules); a failed merge shown on the screen; old event log lines keep the old name.
- **Gotcha:** supplier names are unique in the database (UX_Suppliers_Name), so a lookup by name is safe. The picker's button is named `OK` for UI Automation.
- **Left over / next:** Merge Employees and the merge tile of Financial Accounts are still not built.

### E-116  2026-12-26  Claude Code (Opus 5.6)  Manage Item User Field (LIVE-G14)
- **Original, looked at only, start approved by the user:** list, Add, Edit, View, Export, Import and Add Suggested. Nothing was saved, and Brand and
  Type were unchanged at the end. My helper pressed No instead of Cancel on the import warning once; that only opened the file picker, which was
  cancelled. Closed. Evidence and numbers: `live_parity/LIVE-G14/`.
- **Done:** 13 auto-sized columns, the seven field types, the Add / Edit / View window, Export and Import, Add Suggested with the original's seven
  business types. Brand and Type are now real rows, put in at start when missing. `AutoGrid` takes a cell size and `SetUpRecord` rows. The
  backup question is shared with Upload Items (`MessageWindow.ConfirmBulkChange`). Disabled `WinEntryBox` boxes are grey now, which also changes the
  disabled amount box in Adjust Pending GRN (not looked at).
- **Our own choices, not seen in the original:** the export file format (XML), every message after Create, Update, Import, OK and Delete, suggested
  fields as Lookup Value, version 1 for a new field, import adds missing fields only, Brand and Type cannot be deleted.
- **Checked:** build 0/0; posting probe 584 of 584 on a copy. On a second copy through the windows: create, edit, view, delete, refusals (no name, used
  name, no type, index 0), export, import (good file, Cancel, bad name, unknown type, DTD, nothing new), suggested fields, rows
  still there after a restart, sorting, search. Transfer Cash, Customer Fields and Upload Items still open. Pictures compared side by side.
- **Not checked:** a failed database write while importing, Is New Field after a save in the original.
- **Known differences:** combo and check boxes have the classic WPF look, Close is green, Field Name columns are 2 px narrower.
- **Left over / next:** see Open work.

### E-115  2026-12-26  Claude Code (Opus 5.6)  Cash transfers only to the master register (LIVE-G13)
- **Original, settings changes approved by the user:** with the setting on and 02 - Cashier as master, To Cash Register is filled with the
  master and disabled with its "...". Unticking Transfer To Cash Register empties it and opens To Bank. Without a master the choice is free.
  No transfer was saved. Both settings were put back and checked, the original is closed. Evidence: `live_parity/LIVE-G13/`.
- **Done:** `CashTransferWindow` (used by the tool strip, Cash Registers and Transfer Cash).
- **Our own choice:** a transfer out of the master register itself keeps a free choice; the original was not tried there.
- **Checked:** build 0/0; on a copy the three cases above, opened from Transfer Cash, and F8 with the locked register. Not checked: the window
  opened from the tool strip and from Cash Registers (same class).
- **Known difference:** To Cash Register is a drop-down in SmartPOS, a box with a "..." picker in the original.
- **Tip:** the original may show "Continue Trial" at start and closes it by itself or by a click. Its trial ends on 8 January 2027.

### E-114  2026-12-26  Claude Code (Opus 5.6)  Delete of a cash transfer: run in the original, built (LIVE-G15 done)
- **Original, live writes approved by the user:** Hyp-TD00003 was deleted. It asks "Are you sure, you want to delete transfer document?",
  shows no message afterwards, puts the cash back and gives the number out again. A new 1.00 transfer from 01 to 02 (again Hyp-TD00003)
  set the balances right: 87,17,044.68 and 12,56,101.96, checked. Closed. Evidence: `live_parity/LIVE-G15/` del_01 to del_08.
- **Done:** `StoreData.DeleteCashTransfer` (one save: cash, card slips, account entries, row), `ICashRepository.DeleteTransferAsync`,
  Is Deletable Yes for an ordinary transfer, delete on the page with a line in the event log.
- **Our own choice:** the delete is refused when the receiving register holds less cash than the transfer, or a moved card slip has left it.
  The original was not tried in those cases, nor with card slips.
- **Checked:** build 0/0; posting probe 584 of 584 on a copy (failed delete changes nothing, slips go back, restart, number, started
  register refused, other shop); on a second copy the delete through the window.

### E-113  2026-12-26  Claude Code (Opus 5.6)  Transfer Cash page: layout as the original (LIVE-G15, first part)
- **Done:** `TransferCashView` uses `AutoGrid` through the new `RecordManagerView.UseAutoColumns`; the Amount column is gone; filters and
  search are on one line. `AutoColumn` got `Fill` (last column takes the rest, sized again when the window changes), `Sortable` and `Sorted`.
- **Shared with Daily Sales Drill Down and the For Item windows:** the header style `AutoGridHeader` now draws the original's sort arrow and
  wraps where the original does (23 px at the right). The drill-down's first column opens with the ascending arrow, as in the original.
- **Checked on a copy:** column widths equal the original's maximized picture (200,144,140,200,167,121,56,126 and the rest), row 90;
  sorting, search, Show Approved by the Space key, a smaller window and back; the drill-down's header with no sales. Build 0/0.
  Evidence: `live_parity/LIVE-G15/`.
- **Not checked:** the two For Item windows after the header change; dragging a column edge with the mouse; the drill-down with rows.
- **Known differences:** the original uses a smaller cell font in its small window (15.75 pt, measured), SmartPOS keeps 18 pt. Long dates are
  cut 8 px before the column line, in the original at the line.
- **Gotcha:** setting `HeaderStyle = null` on a WPF column hides the grid's header style. UI Automation's Toggle does not raise Click, so test
  the filter boxes with a posted Space key.

### E-112  2026-12-26  Claude Code (Opus 5.6)  D2-020 Start Cash Register: the original's Save run live and compared
- **Original, live writes approved by the user:** master-only setting on, 02 - Cashier made master, tool strip button added, then register 01
  started with 1.00. The transfer Hyp-TD00002 (02 to 01, Approved) has Is Deletable "No" and Start /End Cash Register "Started CashRegister".
  Both balances moved by 1.00. Save shows no message. Evidence: `live_parity/D2-020/` save_01 to save_36 and NOTES.md.
- **No account entries:** Financial Transactions showed nothing for it, nor for an ordinary transfer of the same day.
- **Delete was refused:** after "Are you sure, you want to delete transfer document?" an Error box says "You can not delete this document.This
  Document was created in older version." So the 1.00 was sent back with an ordinary transfer, Hyp-TD00003 (approved by the user).
- **State of the original afterwards:** both balances as before (87,17,044.68 and 12,56,101.96), but both new transfers stay in the list.
  The three settings were put back: the General Settings picture is identical, 02 is not master, the tool strip list is the same. Closed.
- **Corrects E-108:** SmartPOS posted a Petty Cash credit and debit for every cash transfer. Now none inside one shop.
- **Done:** migration 0021 (`CashTransfers.StartEndRegister`), `StoreData.StartCashRegister`, the column on Transfer Cash, the original's
  delete question and refusal for such a transfer, `EntriesOf(CashTransferRecord)`.
- **Checked:** build 0/0; posting probe 568 of 568 on a copy, with new checks for the start and for a transfer to another shop; on a second copy
  1.00 started through the tool strip button, then Transfer Cash and the refused delete in the window (sp_40 to sp_44).
- **Not checked:** a transfer between two shops in the original (it has one shop). SmartPOS keeps posting Petty Cash of the one to the other
  there, which is our own choice. Also not run: Start with 0.00 in the original, and deleting an ordinary transfer there.
- **Working database:** not opened by the new build yet, so it gets the waiting migrations, 0021 included, at the next normal start.
- **Tip:** General on the original's Settings page is a label (click it with the mouse message), and Settings is on Set-Up page 3.

### E-111  2026-12-25  Claude Code (Opus 5.6)  Purchase return: upload, Convert To Draft and Edit run live, compared
- **Original, live write approved by the user:** a return without a GRN from a one-line Excel file (T00061, 1 unit, 100.00) was saved
  as Hyp-PR00003, converted to a draft, edited (note only), saved again and deleted. Afterwards: two returns, no entries of that day,
  stock 55, next number Hyp-PR00003. Evidence: `live_parity/purchase-return/` 24 to 35, SmartPOS `sp_27`, `sp_32`.
- **Same as SmartPOS already:** convert question and message, the draft keeps number and date, a saved draft posts the entries again,
  CGST and SGST each on their own purchase tax account.
- **Copied now:** without a GRN the item boxes stay closed until warehouse and supplier are picked; the message "Only Draft status
  Purchase Return can be edit."; a draft cannot change its business location; Ctrl+S = Save In Draft; Tax Percent shows *** for a tax
  made of other taxes; Maximum Return Free is empty without a GRN.
- **Known differences, kept:** the original's two GST halves were 7.63 + 7.63 (credits 100.01 against a debit of 100.00); SmartPOS splits
  15.25 as 7.63 + 7.62 so the entries balance. The original shows a maximum of 0 for a draft without a GRN; SmartPOS shows the stock.
  Picking the supplier also fills the default warehouse in SmartPOS.
- **Upload file of the original:** it refused a file with the sheet named Sheet1 and inline text ("Excel file does not contain the
  required column "Barcode""). It took one with the sheet named ItemList and shared strings. Which of the two mattered was not tested.
- **Checked:** build 0/0, probe 552 of 552 on a copy, and the whole flow in the window on a copy with an .xlsx file. **Not run:** Ctrl+S.
  **Not compared live:** Adjust Pending GRN with a pending GRN, a printed return, the original's template file.

### E-110  2026-12-25  Claude Code (Opus 5.6)  Purchase return: one real save and delete in the original, compared
- **Original, live write approved by the user:** saved Hyp-PR00003 (GRN Hyp-R00002, a cash GRN; T00061, 1 unit, 100.00), read it,
  then deleted it. Afterwards: two returns, no entries of that day, stock 55 again, next number Hyp-PR00003 again.
  Evidence: `live_parity/purchase-return/` 14 to 23.
- **Entries of the original:** Purchase A/c Cr 94.79, VAT - Purchase A/c Cr 5.21, supplier Dr 100.00; all of type "Purchase Return", no
  cash register, no Petty Cash line. Stock went 55 to 54 and the maximum return 15 to 14. The supplier ledger shows 100.00 Db.
  No Adjust Pending GRN window opens when nothing is pending (SmartPOS did this already).
- **Corrects E-109:** a cash GRN does not post as type "Cash" with the register. The sample returns of 2016 in the original
  have that, but the program does not write it today. Now "Purchase Return" without a register in every case.
- **Also matched:** the delete question, the "deleted successfully" box, and the question "Do you want to cancel purchase return ?" when
  a return with items is closed without saving (seen on Cancel; SmartPOS asks it on Esc and X too).
- **Known difference, kept:** the original gives the number of a deleted last return out again; SmartPOS never reuses a number.
- **Probe fix:** one run failed 25 "same after a restart" checks, because SQL Server `datetime` rounds 48.999 s to 49.000. The
  check now compares the time as the database stores it. No program fault.
- **Checked:** build 0/0, probe 552 of 552 on a copy, and in the window on a copy: cancel empty, cancel with items (No keeps
  the form), save, delete with both messages. **Not compared live:** upload, Edit / Convert To Draft save, Adjust Pending GRN with a pending GRN.

### E-109  2026-12-25  Claude Code (Opus 5.6)  Purchase Returns as a real document (stock, supplier balance, accounts)
- **Original, read live** (looked only, nothing saved; the user signed in): the list, a new return, Add All Item, quantities, a
  return without GRN, a returned GRN and a saved return. Evidence: `live_parity/purchase-return/` (01 to 13 original, `sp_*`
  SmartPOS). Adjust Pending GRN comes from tutorial D374 p8. Money never goes back into the cash drawer.
- **Before:** Purchase Returns was a sample list that changed nothing.
- **Done:** migration 0020, `Models/PurchaseReturn.cs`, `PurchaseReturnRepository`, `Services/StoreData.PurchaseReturns.cs`,
  `Views/PurchaseReturnManagerView.cs`, `PurchaseReturnWindow`, `PurchaseReturnDialogs.cs`. Save, Save In Draft, Edit draft, View,
  Convert To Draft, Delete, Excel template and upload, F2 / F4 / F5 / F8 / F9. A GRN, supplier or item used by a return cannot be
  deleted. Item, batch and supplier histories, the supplier ledger and warehouse / shop renames include returns.
  `RecordManagerView` takes a line height (25 px on these two lists, 29 px elsewhere as before).
- **Our own choice, not seen in the original:** a return takes its share of the GRN's invoice discount and round off; round
  off and adjustment go to Round Off A/c; the type is "Purchase Return" for a credit GRN and "Cash" for a cash GRN; Edit on a saved
  return says to convert it to draft first; the text of the delete question; the Tax Detail list; the freight columns show 0.00.
- **Changed on purpose:** the old sample row SP-PR00001 (240.00) is no longer listed. It stays in `SetUpTableRows` and new numbers
  go on after it.
- **Checked:** build 0/0; `tools/posting-probe` 552 of 552 on a copy (refusals, forced failures, delete, restart, Trial Balance).
  In the window on the copy: list, pick a GRN, Add All Item, too large a quantity, draft, edit, save with Adjust Pending GRN,
  view, convert, save again, forced failure (error shown, nothing saved, the same return saved afterwards), a GRN already
  returned, return without GRN with round off, delete, template, upload of a .csv, F4, tax list, FIFO list. Side by side with the original:
  the item grid's lines are on the same pixels, the rest compared by eye. The list row height and the picker buttons were
  changed after the probe run and checked in the window. The working database was not opened by the new build; it gets migrations 0019
  and 0020 at the next start of SmartPOS.
- **Found by the window test and fixed:** the upload read every barcode as empty (`ItemImport.Read` keys are lower case).
- **Not checked:** a printed return (F5 reached the PDF printer's file dialog, which was closed); upload of a real .xlsx; Save & Print;
  Select GRN by Item Name; Show Images; what the original posts for its own save. The shared list frame still differs from the
  original by a few pixels (tiles 2 px, search buttons, grid border), as on the other Set-Up lists.
- **Gotcha:** migration 0014 already holds empty tables with the original's names (`PurchaseReturns` and more). Give a new SmartPOS table another
  name, or `IF OBJECT_ID IS NULL` skips it without a word.

### E-108  2026-12-25  Claude Code (Opus 5.6)  Phase 3: every document posts its account entries in the same save
- **Original, read live** (looked only, nothing saved; the user signed in when it asked for the password): all 92 financial
  transactions, the accounts and the 11 account groups. Evidence: `live_parity/FA-posting/`. A sale credits Sales A/c before
  tax and `<tax> - Sales A/c` for each tax, and debits Petty Cash, Credit Card or the customer (credit and cheque). The
  Transaction Type is the payment mode. A purchase, a return, a receipt and a supplier payment follow the same pattern.
  The page opens with every transaction, 15 a page, newest first; the filters count only after View Details.
- **Before:** SmartPOS worked the entries out on screen with other account names, stored nothing, and left out receipts,
  cash transfers and discounts.
- **Done:** migration 0019 (`AccountEntries`, `SupplierPayments.AdvanceUsed`), `Services/StoreData.Accounts.cs`,
  `AccountEntryRepository`. Entries are written, replaced or removed inside `StoreData.Post`. Documents saved earlier are
  posted once at load. Clearing a cheque posts bank and customer. A new customer, supplier or shop name renames its account.
  Profit And Loss, Balance Sheet and Trial Balance use the account groups. Twelve sample accounts that the new ones replace
  go away at load unless a journal entry or a setting uses them. Financial Transactions follows the original's columns,
  widths, paging and View Details.
- **Two older faults fixed on the way:** cancelling or deleting an invoice did not give back store credit and advance that
  paid it; deleting a supplier payment that used advance put the advance into the cash drawer.
- **Our own choice, not seen in the original's data:** the entries for discount, round off, food coupon, gift card, store
  credit, bank transfer, cash transfer, cleared cheque, kept change and withdrawn invoices.
- **Checked:** build 0/0; `tools/posting-probe` 442 of 442 on a copy (each document balances; drawers, customers and suppliers
  agree with their accounts; a forced failure of the entries undoes the document; same after a restart). The page widths were
  changed after that run. In the window, on the copy: Express Pay with a forced failure (error, nothing saved, bill kept),
  then saved with 4 entries; Financial Transactions with View Details. The working database was not changed: 39 tables equal
  to the backup `SmartPOS_before_E108.bak`. It gets migration 0019 at the next start of SmartPOS.
- **Not checked:** Pay Now, returns, receipts, GRN, supplier payments, cheques, journal entries and the statement pages in
  their windows (probe only, journal entries not at all); the page side by side within 1 px; D2 rows stay as they were.
- **Gotcha:** `tools/hdpos-audit` listed the text of every box, also a filled password box of the original. `HD` now skips
  password boxes. Never go back to an older copy of `hd.cs.txt`. `[Msaa]::Grid(hwnd)` reads a grid of the original.

### E-107  2026-12-25  Claude Code (Opus 5.6)  Phase 3: returns, receipts, cash transfers and stock documents saved whole or not at all
- **Found:** on a copy database a failed sales return left stock, cash and the return changed, and could not be tried again
  because the items already counted as returned. The working database has no stock correction warehouse, which the Stock
  Correction form needs.
- **Done:** the save, delete and cancel of these documents run in `StoreData.Post`. `CaptureForUndo` also covers returns,
  receipts, cash transfers, stock documents and the event log. The five copies of the "keep the next number" SQL are now
  `DocumentNumberAllocator.SetNextAsync`. The driver of a container transfer and a gift card taken back with a deleted
  return are now stored. A location without a stock correction warehouse gets one at load (`MasterDataSync`); it reaches
  the database when locations are next saved. Windows show the reason when a save, delete or cancel fails.
- **Checked:** build 0/0; `tools/posting-probe` 308 of 308 on a copy. In the windows, on the copy: Stock Correction,
  Composite Sales Return and Receive Payment each with a forced failure (error shown, nothing changed), then saved; the
  next return and receipt numbers were right after a restart. Working database equal to its backup; copy dropped,
  connection restored.
- **Not checked:** cash transfer in its window (the database has one cash register); stock transfer, container transfer and
  delete / cancel of returns and receipts in their windows (probe only); printing; two PCs at the same time.
- **Commit:** the code went in with 233731f3, which was made while this work was running and not by this agent. It also
  holds bin/ and obj/ files.

### E-106  2026-12-25  Claude Code (Opus 5.6)  Phase 3: sales documents saved whole or not at all
- **Found (reproduced on a copy database):** a failure in any part of Express Pay or Pay Now left stock, cash or the
  invoice changed. Lost at a restart: gift card balances and coupon uses, the delivery status and the customer changed in
  Sales Invoice Manager. Loyalty points were worked out before the loyalty settings were loaded. A deleted last invoice
  gave its number out again after a restart.
- **Done:** all sales saves, cancels and deletes run in `StoreData.Post`; `CaptureForUndo` also covers invoices, estimates,
  held bills, customers, gift cards and coupons (`SavedInvoice.CaptureForUndo`). The coupon is recorded inside the save
  (`CouponUse`), not after it. `SetupMiscRepository.ReplaceTableAsync` writes one Set-Up table. Invoice and estimate
  numbers are kept in the same transaction. New `ConvertEstimate`, `ReceivePendingPayments`, `SetInvoiceDelivered`,
  `ChangeInvoiceCustomer`. Billing shows an `Error` box when a save fails and keeps the bill. Round Offs lists an
  invoice's round off from the invoice itself, so there is no second row to keep in step.
- **Checked:** build 0/0; `tools/posting-probe` 171 of 171 on a copy (a 3-line sale takes about 6 ms). In the windows, on
  the copy: Express Pay, Pay Now and Hold each with a forced failure (nothing changed, bill kept), then again without it;
  the held bill was picked up after a restart. Working database equal to its backup; copy dropped, connection restored.
  Read-only look at the working database: no invoice was saved twice under one number, and there are no cash transfers.
- **Not checked:** cancel, delete, estimates, delivery, change of customer and coupons in their windows (probe only);
  printing; two PCs at the same time; whether an estimate was replaced in the past (estimates leave no other trace).
- **Known limits:** deleting many invoices by condition is whole per invoice, not for the whole list. When Pay Now fails
  the bill stays, but the payment has to be typed again.

### E-105  2026-12-25  Claude Code (Opus 5.6)  Phase 3: purchase documents saved whole or not at all; document numbers not reused
- **Found (reproduced on a copy database):** a failure half-way through a GRN save left stock, batches, cash and payments
  changed, in the tables and in memory. Held and draft GRNs were never written to the database. After a restart the next
  sales invoice, estimate or cash transfer took a number already in use, and saving it replaced the older document. A GRN
  also took a used number; its save failed on the batch row that number already had (the E-100 failure).
- **Done:** `Services/StoreData.Posting.cs` `Post`: one transaction, and the store in memory is put back on failure.
  `UnitOfWork.BeginShared`: repository writes join it. GRN save, hold, draft, edit (old one out and new one in together),
  delete, Pay Supplier, Make Payment and Delete Payment use it. GRN and payment numbers are kept in the same transaction.
  At load the next number of every document type is above the highest in use. Deleting a GRN now writes only the rows it
  changes, not the whole purchase set. `GrnWindow` gets the cash an edit gives back from the payment, not its narration.
- **Checked:** build 0/0. `tools/posting-probe` (new, refuses the working database): 70 checks pass on a copy: a forced
  failure in each table a cash GRN writes, plus one or more for held, edited, paid and deleted ones, leaves tables and
  memory as before; after each save a fresh load equals memory. New GRN window on the copy: forced failure shows the error
  and changes nothing, F8 again saves it, and after a restart Hold is stored with the next number. Working database
  compared equal by table checksum with the backup taken before; copy dropped, connection file restored.
- **Not checked:** edit, delete, draft auto-save and supplier payments in the windows (probe only); returns, receipts and
  stock document numbers after a restart (same change, no probe case); two PCs saving at the same time.
- **Left over / next:** see Open work. A last invoice that is deleted before a restart gives its number out again, until
  the sales series is stored with each save.

### E-104  2026-12-25  Claude Code (Opus 5.6)  D2-016 Item Unique name Template matched to the live original
- **Original (user approved):** opened from Settings > Item Fields, two fields added by double-click, Apply to all Items
  answered No, Close. Reopened: template unchanged. Nothing applied.
- **Done:** `ItemNameTemplateWindow`: a field no longer replaces the selected template, exact fonts / colours / positions,
  bevelled buttons, Apply without a key, template saved only after Yes. Manage Item User Field has the original's tiles
  (own icons `uf_*`, `make_icons.py setup2`) and column order. Theme `WinEntryBox` (base of `WinNumberBox`),
  `ClassicListItem`, `ListFrameBrush`.
- **Checked:** build 0/0. SmartPOS live: tile, both insertions (Enter), Confirm > No, saved template still [Name]. Pay Now >
  Denomination Calculator puts 300.00 in Amount Received (open since E-102). Database equal to before by table checksum
  after the first run; the last run was cancelled without saving.
- **Not checked:** the update run after these changes, in either app; mouse double-click in SmartPOS; Add New Cash Transfer
  > Select Denomination (plain text link, needs the real mouse).

### E-103  2026-12-25  Claude Code (Opus 5.6)  D2-021 / D2-365 tried live; Password Change laid out as in the tutorial
- **Original (user approved):** Switch User > Yes restarts the program and returns to billing without a login window, so no
  wrong password was entered. "Warn To Change HDAdmin Password" on, applied, restarted: no prompt. Setting off again,
  checked by reopening the form. The modification date of the settings may have changed.
- **Done:** `LoginService` prompt has the information icon and two separate lines; `ChangeAdminPasswordWindow` has labels
  beside the boxes, Show Password at the bottom left, white Save / Cancel.
- **Checked:** build 0/0. SmartPOS live: two wrong passwords, forgot question, login, prompt, Password Change, empty Save
  refused, Cancel. Password hash unchanged; test setting removed.
- **Not checked:** the original's login window, wrong-password box, reset dialog and prompt; a real Save in Password
  Change; Show Password in the new layout; Switch User restart is not copied (SmartPOS opens its login window).

### E-102  2026-12-25  Claude Code (Opus 5.6)  D2-020 Start Cash Register seen live and matched; master register flag
- **Original (user approved each step):** turned on General Settings > "Allow Cash Transfer to Only Master Cash Register",
  made 02 Cashier the master, added the Start Cash Register button, opened the dialog and Select Denomination, tried the
  entry rules, Cancel. Then removed the button, unticked master and turned the setting off, each checked by reopening the
  form. Save was not clicked. The modification dates of register 02 and of the settings may have changed.
- **Finding:** the master box shows only while that setting is on, and master is not the main register. SmartPOS had used
  the main register as the master.
- **Done:**
  - `Views/StartCashRegisterWindow.cs`, `Views/CurrencyDenominationsWindow.cs` rebuilt at the original positions (row
    totals, small coins, counts kept for the next visit). `Infrastructure/AmountEntry.cs`: digits and one separator only.
  - Theme `GreenBevelButton`, `WinNumberBox`.
  - `CashRegisterInfo.IsMaster`, `RegisterRepository`, migration `0018_master_cash_register.sql`, master box in
    `CashRegisterManagerView`. One master per location is our own rule, not seen in the original.
  - Cash register add / edit / delete / disable are now written to the database (before, they were lost on restart).
  - Pay Now's Denomination Calculator and Add New Cash Transfer open the new window with counts at 0.
- **Checked:** build 0/0. SmartPOS run live: register 02 added with the master box and still there after a restart; dialog
  and denominations within 1 px; every entry case as in the original; Save of 250 moved cash 02 to 01 and wrote one
  cash transfer; 5000 refused (over the master's cash); Cancel posts nothing. Test register, transfer, cash and setting
  removed; registers, slips, warehouses, locations and settings compared equal with a backup taken before.
- **Not checked:** what the original's Save posts, its limit check and its message when the current register is the master;
  which control has the first focus there; Pay Now and Add New Cash Transfer with the new window; edit / delete /
  disable of a register (same save call as add).

### E-100  2026-12-25  Claude Code (Opus 5.5)  Fix LIVE-G10 (item export) and LIVE-G12 (GRN free quantity)
- **Done:**
  - `Services/ItemImport.cs`: `ItemListColumns` (the original's 67 headers) and `WriteItemList` (sheet ItemList, flags 1/0,
    STOCK empty as in the original). `ItemManagerView.Export_Click`: Save As "Item List.xlsx" (Excel Workbook), "Success"
    box with the original's text, opens the file. Old CSV helpers removed.
  - GRN free quantity: `GrnLine.FreeQuantity` / `TotalQuantity` (Models/Purchase.cs), grid columns "Received Free
    Qty/Weight" and "Total Qty/Weight", save check and stock posting on paid + free (`StoreData.Purchases`), amounts stay
    on paid quantity, upload reads RECEIVEDFREEQTYORWEIGHT (free-only rows allowed), `GrnRepository` reads / writes
    FreeQuantity, migration `0017_grn_free_quantity.sql`.
- **Checked:** build 0/0. Export run live: 67 headers equal to the original file, Success text equal. GRN run live
  with a test file (paid 2 + free 1, free 3 only): grid totals 3 / 3, saved rows 2/1 and 0/3, stock +3 / +3. Migration
  applied on start. The test GRN SP-R00007 was deleted with its stock moves, ItemBatchs row and item stock / purchase
  price; series back to 7. A first revert missed the ItemBatchs row, which made one rerun fail half-way (stock move
  written, rest not): also cleaned. That shows GRN save is not atomic (Phase 3 posting core).
- **Not checked:** the original's posting of free units (needs a saved GRN there); export of items with batches or
  gift cards (GIFTCARDVALUE / batch columns are written empty).

### E-099  2026-12-25  Claude Code (Opus 5.5)  D2-005 and D2-007 proven live against the original
- **Goal:** close D2-005 (Upload Items) and D2-007 (GRN Excel template / upload). User OK'd starting the original.
- **Original observed:** started it (Continue Trial), opened Items and GRN by one real double-click each. Item tile 14
  = Upload Items (backup Warning, then Import Data for Items), tile 15 = export Item List.xlsx (Save As to the
  scratchpad, deleted after). New GRN: Create EXCEL Template For GRN (3 templates, ItemListForGRN.XLSX, File exists
  Yes/No with rename of the old file, opens Excel) and Upload Item For GRN (Open dialog, Excel only; cancelled). No
  import, no GRN saved. Test template files in Documents\HDPOS and Documents\SmartPOS deleted (copies kept in the
  evidence folders). Evidence and NOTES: `live_parity/D2-005/`, `live_parity/D2-007/`, `live_parity/LIVE-G09/`.
- **Done:**
  - `Views/ImportItemsWindow.cs`: original coordinates on a Canvas, Verdana, white panes, `WhiteButton`.
  - `Views/GrnTemplateWindow.cs` rebuilt: three options, original positions, `GreenOkButton`, `Columns` property.
  - `Services/ItemImport.cs`: GRN column sets as the original writes them (Simple / Batch / Advanced),
    `GrnTemplatePath`, `WriteGrnTemplate(folder, columns, out keptAs)` (sheet ItemList, renames the old file).
  - `Views/GrnWindow.xaml(.cs)`: File exists question, the original's messages, Excel-only Open dialog, tile captions
    "Create EXCEL Template For GRN" / "Upload Item For GRN".
  - `Themes/Theme.xaml`: `WhiteButton`, `GreenOkButton`.
- **Checked (run live in SmartPOS by UIA):** build 0/0. Import window: banner, link captions and Select File ink boxes
  equal to the original to the pixel, checkboxes / Start Import within 1-2 px. Backup warning text equal. GRN
  template dialog text equal to the pixel (title 1 px high). Template run twice: first writes ItemListForGRN.XLSX
  with the original's Simple columns, second asks File exists, Yes renames the old file and shows both lines; a third
  run answered No and wrote nothing.
- **Not checked:** an import / upload run compared with the original (LIVE-G11); message box icons (original none);
  checkbox glyph style; Batch / Advanced files from SmartPOS (only Simple was opened and read); the 1 px title offset
  was left.

### E-098  2026-12-25  Claude Code (Opus 5.5)  D2-015 Item Manager filter strip proven live; classic tree style
- **Goal:** close D2-015 against the live original (observed 2026-12-25, read-only, Items opened with one real
  double-click the user approved).
- **Done:**
  - `Views/ItemManagerView.xaml(.cs)`: Show Categories List is a grid "Category Name" (`CategoryPickGrid`, first row
    picked, light salmon) with Search, `!` (clear search), `->` (next category) and "Total Records : N". Show
    Categories by Level is now the tree selector, Refresh Filters / Unselect All tiles, a ticked Category list and a
    ticked Brand list that appears with the brands of the ticked categories (old Category + Type multi-select
    removed). Filter lists use 15 px rows. Tree selector: label on its own line, box 99, white.
  - `Themes/Theme.xaml`: `PickRowBrush`, `SmallGridHeader`, `PickGridCell`, and the classic tree `WinTree` /
    `WinTreeItem` / `WinTreeExpander` / `TreeDotBrush`. `Infrastructure/TreeLineConverter.cs` (Root / Middle / Last
    for the dotted lines). `make_icons.py` `tree_folder()` (pixel-drawn 16 px blue folder, written with the `setup`
    group; generated alone this time, no other PNG touched).
  - `Views/DailySalesDrillDownWindow` uses `WinTree` too; tree nodes carry plain text headers now.
  - AGENTS.md: rule for `WinTree`.
- **Checked:** build 0/0 (verified). SmartPOS run live at 1008x734, every mode captured by UIA (verified):
  `live_parity/D2-015/side_by_side_modes2.png`, `side_by_side_tree.png`, `NOTES.md`. Measured equal to the original:
  grid header 15 px, header text position and width, 30 px rows, 4 px cell text offset, tree box / folder /
  highlight offsets and 16 px rows. Daily Sales tree recaptured (`live_parity/D2-002/smartpos_wintree.png`).
  By-level cascade checked with Breakfast ticked (Brand list shows its brand).
- **Not checked:** the panes sit about 60 px lower in SmartPOS (40 px Set-Up tiles; the original shows small
  tiles at this window size); a maximized original capture was not taken (ledger LIVE-G09). `!` / `->` / Apply /
  Refresh on the by-level pane were not clicked live. Picture view and Collection List unchanged in this pass.

### E-097  2026-12-21  Claude Code (Opus 5.5)  D2-002 Daily Sales Drill Down proven live; auto-size grids like the original

- **Original (user approved one real mouse double-click):** Set-Up page 3 > Daily Sales opened with one real double-click (window under the point checked first, cursor put back); all else posted. Observed with 10/12/2026 to 21/12/2026 (4 categories, 4,547.89): levels Category > ufBrand > ufType, path label, Total Amount = rows shown, leaf level empty with the old Total Records, items mode, both item tiles ("Sales Invoices For  Item" with a fixed 140 px Date, "Sales Returns For Item"), Time Range, tree click. Read only; nothing saved; windows closed; original minimized. Original DB read with SELECTs only.
- **Sizing rule:** a hidden WinForms DataGridView with Verdana 18 pt bold cells, 12 pt bold headers, wrap and AllCells gives every original width exactly. `Services/GridAutoSize.cs` runs it (`UseWindowsForms` on, global usings of System.Windows.Forms / System.Drawing removed in the csproj) and `Views/AutoGrid.cs` applies widths, row heights and header height to a WPF DataGrid (GDI text metrics, word joiners after - and / so lines break only at spaces like GDI, text taller than its row starts at the top). Theme: `AutoGridHeader`, `AutoGridCell`, `AutoGridNumberCell`, `GridFrame`, `GridFrameInnerBrush`.
- **SmartPOS changes:** `DailySalesDrillDownWindow` rebuilt (measured layout; tree All > category > brand > type; next-level drill by double-click / Enter; leaf behaviour; Total Amount of the rows shown; tiles only in items mode). New `ItemDocumentsWindow` for the two tiles, fed by `StoreData.ItemInvoiceLines` / `ItemReturnLines` (period and location of the drill down). Grey `05_sales_invoice_off` / `06_sales_return_off` tiles (`make_icons.py flow`).
- **Proof:** `live_parity\D2-002\` (NOTES.md, original*.png, smartpos*.png, side_by_side_*.png). Grid frame, column lines, cell text gaps, labels, boxes, search rows, Total Records and Close within 1 px.
- **Checked:** build 0 errors 0 warnings; SmartPOS run live by UIA through every level, items mode, both tiles, Show all.
- **Not checked / left:** button chrome, check and radio glyphs, date picker, tree look and scroll bar stay as the global rows LIVE-G01/02/03/05/06; Time Range time box (LIVE-G08); other list grids do not use AutoGrid yet (LIVE-G07); the original's Search / ! / -> in this window.

### E-096  2026-12-21  Claude Code (Opus 5.5)  D2-002 blocked: original Set-Up icons need a real mouse

- **Tried (original, posted messages only):** restored with SW_SHOWNOACTIVATE; Set-Up opens with BM_CLICK (a posted mouse click on that button does nothing); page 3 with BM_CLICK on the "3" button. The Daily Sales icon (49 x 49 `Window.8` child) did not open with a posted double-click on the icon, on its 89 x 70 panel or on its label, nor with a single click. The Set-Up search box (BM_CLICK the magnifier, type, Enter) filters the icons (Sales Invoices, Sales Returns, Daily Sales) but does not open one. Tab + Enter from the search box opened About Us by accident; it was closed with SC_CLOSE. Then Go Back To Main Screen and the original was minimized again. Nothing was saved.
- **Finding:** `reports/doc2-live-check/orig_daily_sales.png` is only the Set-Up hub, and `behaviour_map/25_Set_Up/deep/p3_04_Daily_Sales.md` marks the Daily Sales Drill Down tile [SKIP], so the original drill-down window has never been captured. D2-002 stays BUILT_UNPROVEN until the user allows one real mouse double-click on the original.
- **Not checked:** MSAA DoDefaultAction on the Set-Up icons (they are not listed by `Get-HdTiles`).

### E-095  2026-12-21  Claude Code (Opus 5.5)  Phase 2: D2-004 Item Batch Manager proven; Date Format applied app-wide

- **D2-004 Item Batch Manager (`Views/ItemBatchManagerWindow.xaml`):** rebuilt on a Canvas from the live original capture (`reports/doc2-live-check/orig_batch_manager.png`): 739 x 554, seven 40 px tiles (new `bm_update` tile drawn in `make_icons.py`), labels right-aligned at x 99, boxes from x 108, Search 66 / ! 22 / -> 22, grid with a 1 px black frame (2 px top, grey and white lines under it), header 75 px with 16 px text that wraps (right padding 24), rows 32 px, Total Records centred, Close 79 x 23 at client 639,486.
- **Date Format:** `date.format` was stored but never applied, so every WPF DatePicker showed the US format. `Services/DateFormatting.cs` sets the app culture (short date and time patterns) from the settings at startup and on every change (`App.xaml.cs`). Batch Manager now shows `21/12/2026` like the original. Ledger LIVE-G04.
- **Proof:** `F:\HDPOS_Files\HDPOS_Investigation\live_parity\D2-004\` (original.png, smartpos.png, side_by_side.png, NOTES.md with the measured table). Every measured edge, line and text box is within 1 px.
- **Ledger:** D2-004 and LIVE-G04 PARITY_OK. New OPEN rows LIVE-G05 (WinForms DatePicker look) and LIVE-G06 (Win11 thin scroll bar, sort glyph at the right of the header).
- **Checked:** build 0 errors 0 warnings; SmartPOS opened live (Set-Up > Items > Corn Flakes > Show Batch Detail, UIA only) and captured after the last change.
- **Not checked:** the original was not opened today (the capture is from E-084); the batch tiles were not clicked in this pass; the alternate row colour could not be compared (the original test item had one batch); a date format other than `dd/MM/yyyy` was not tried.

### E-094  2026-12-21  Claude Code (Opus 5.5)  Phase 2: D2-001 and D2-363 proven against the original; message boxes; Pick Held order

- **Method:** capture SmartPOS with PrintWindow, compare with the original capture pixel by pixel (scripts measure edges, column lines, text ink boxes), fix, repeat until within 1 px. Evidence and NOTES.md per row under `live_parity\`.
- **D2-001 Sales Invoice Quantity Drill Down:** window 1008 x 715, tree 0-233, grid 236-998, column lines 397/505/667, header 42 px with 16 px wrapping text, rows 24 px font, Total Records line, Close 66 wide, Total Quantity `#006400` (`DrillTotalBrush`). All measured equal.
- **Message boxes (`Views/MessageWindow`):** ToolWindow caption with no system menu (no icon, no X), Verdana 11 px (`MessageFont`), 13 px lines, text at x 51 / y 12, 62 x 21 buttons; Error without icon text at x 8; MaxWidth 900 so the long in-progress Error stays one line (709 wide). Plain kind (Change Business Location Warning Message) keeps icon and X, bold 8.25pt, buttons 73 / 100 / 73. Six box kinds measured within 1 px.
- **Live original today (observe only):** original was minimized; restored with SW_SHOWNOACTIVATE (foreground unchanged), posted T00001 + Enter (weighed item: Get Weight, 1), F7, OK, F10, Yes, minimized again. Row counts of all 278 non-empty tables equal before and after. Finding: F7 with a line and no held invoices shows the in-progress Error first; SmartPOS checked the held list first. Fixed in `BillingViewModel.PickHeldInvoice` (ledger LIVE-B01).
- **Ledger:** `ledger.py add` for live findings (kept across rebuilds). New rows LIVE-G01 (white Win11 buttons), LIVE-G02 (WinForms tree look), LIVE-G03 (Win11 radios), LIVE-B01. Status: PARITY_OK 3.
- **Checked:** build 0 errors 0 warnings after every change; each capture re-taken after the last change.
- **Not checked:** drill-down Search / Items radio / -> in the original; Yes path of the not-found box in the original; Upload Items warning (also Plain kind) was not re-captured after the button change.
- **Gotcha:** the original ignores posted Enter while minimized; restore it with ShowWindow(4) (no activation) first and minimize it again after.

### E-093  2026-12-21  Claude Code (Opus 5.5)  Phase 1: one parity ledger for every gap source

- **Added:** `tools/parity/ledger.py` (build / status / next / set, standard library only) and `tools/parity/README.md`; output `reports/PARITY_LEDGER.csv`.
  - Sources merged: 365 D2 rows (Doc2 gap list, all parsed), 73 DOC rows (64 marked DUPLICATE through the `DOC-0xx` references inside D2 rows), 14 BM rows, 158 Set-Up tile names from the behaviour-map deep pass (re-checked against today's source), 117 "Still different" bullets of the older screen gap lists, 128 "not built" messages / NotBuilt clicks / NotBuilt tiles in today's source.
  - BUILT_UNPROVEN: D2-001, 002, 004, 005, 007, 015, 016, 020, 021, 362, 363, 365 (built and logged, no side-by-side proof yet). D2-022 and D2-364 stay OPEN.
  - POST_RELEASE by regex (decision Q3); two false hits fixed with `set` (D2-018 back to OPEN, OLD setup-page4 list to VERIFY). Manual rows survive a rebuild (checked).
- **Checked:** script runs; every D2 / DOC header parses (fixed: tags with digits, mixed DOC headers); ids are unique; counts add up per source; `next` lists the BUILT_UNPROVEN rows first, then Wave 1.
- **Not checked:** OLD and TILE rows are not de-duplicated against D2 rows (they are VERIFY / OPEN so a live look settles them); dependencies (`depends_on`) are still empty — fill them while planning Phase 3 (posting core).

### E-092  2026-12-21  Claude Code (Opus 5.5)  D2-016 Item Unique name Template; master parity plan approved

- **Built (D675 p1-p3, capture `19_Settings_Deep/12_Item_Fields/child_Item_Fields_Item_Unique_name_Template.png`):**
  - `Services/ItemNameTemplate.cs`: setting `item.name_template` (default `[Name]`), fields [Name] [Category] [Barcode] [SearchCode] plus `[uf<Field>]` for each item user field, `Build` and `Rename`.
  - `Views/ItemNameTemplateWindow.cs`: Item Unique name Template (568 x 562, double-click or Enter adds a field at the caret, example block in the reference colours, Apply to all Items / Apply (F8) / Close) and Change Item Name With Template (Start Update, green success pane, error pane, footer `"n"  Completed out of  "n".  "n"  Successful.  "n"  Failed.`, then Information "All Item names are updated successfully.").
  - Confirm text: "This will change all the existing item's unique name. Are you sure, you want to continue ?"
  - `Product.BaseName` / `TypedName` and migration `0016_item_base_name.sql`: Name is the unique name, BaseName the typed name, so a template applied twice never stacks. `ItemRepository` reads and inserts BaseName.
  - Item form: Name shows the typed name; Item Unique Name follows the template live (Barcode, Category, Search Code, Brand, Type boxes); the Item Name Template button opens the dialog (was "not built yet"). Item Manager reloads after a rename even when Edit Item is cancelled.
  - Generator: `overrides.json` key `item.name_template`, default `[Name]`; `SettingsLayouts.cs` regenerated (one line).
  - Theme keys `TemplateSampleBrush`, `TemplateFieldBrush`, `TemplateResultBrush`.
  - Note: the code itself was committed by the user in 6ba0f2e6 (message says D668). This entry's commit adds only the button padding fix and the docs.
- **Checked live in SmartPOS (Admin, UIA + PrintWindow):**
  - Dialog opens from Edit Item; capture matches the reference. Fixed: "Apply to all Items" was clipped (theme padding); now fits.
  - Apply with `[Name] - [Category]`: Item Unique Name showed "Basmati Rice - Grocery", Name box kept "Basmati Rice".
  - Apply to all Items: confirm text exact; 14 success lines; footer 14 / 14 / 14 / 0; Information text exact. DB: Name "Basmati Rice - Grocery", BaseName "Basmati Rice".
  - Ran it again with the same template: names unchanged (no stacking).
  - Set back to `[Name]` and ran Apply to all Items: all 14 names identical to the backup taken before the test. Setting stored as `[Name]`.
  - Build 0 errors 0 warnings.
- **Not checked:** the original's dialog live (layout from the capture, behaviour from D675 only); the error pane (no failing item to provoke one); double-click adding a field (posted mouse does not reach WPF); Settings > Item Fields does not open this dialog yet (the original capture says "Opened from tab ''", source unknown).
- **Master plan:** see Current state. Phase 1 next: build `reports/PARITY_LEDGER.csv` and `tools/parity/ledger.py`.

### E-091  2026-12-21  Claude Code (Opus 5.5)  D2-015 Item Manager filter strip: five modes, Hide Filters, Picture View

- **Changed (`Views/ItemManagerView.xaml(.cs)`):**
  - The filter panel now has the five modes of D668 / live `o_items.png`:
    - Show Categories List: Categories, Show All, search, list.
    - Show Filter (the default): Refresh Filters, Unselect All, and the Category / Brand / Type ticked lists, ANDed.
    - Show Categories Tree: Select Category Tree "Default" with a disabled `...` and Apply; then a tree of All > category > brand.
    - Show Categories by Level: Category and Type lists with Extended multi-select. Lists are ANDed; entries within a list are ORed.
    - Show Collection List: Collections with Search / ! / ->, the Collection Name / Description / Display Index grid, and Total Records. It reads Item collections from Set-Up > Collections.
  - Only the active mode filters the items. The active tile has a pale blue frame (new theme keys `ActiveModeFrameBrush` and `ActiveModeBackBrush`).
  - The items strip now has Hide Filters / Show Filters (the panel collapses and the grid takes the full width) and Show Picture View / Show List:
    - Picture View shows white tiles on grey, with the picture and the name on two lines, and a frame on the selected tile.
    - A Size box (Default 110 / Small 80 / Large 160) sits beside the search.
    - Picture View shares the grid's selection, so Enter, Delete and every tool tile keep working.
  - The old "Show Items As Tiles" placeholder is gone.
  - `make_icons.py` adds `im_list_view`. Only that tile and its `_off` copy are committed; the other regenerated PNGs were restored.
- **Verified (SmartPOS live, UIA plus messages posted to SmartPOS):**
  - `dotnet build` gives 0 errors and 0 warnings.
  - Captures of all five modes and of Picture View look right.
  - Item counts:
    - All gives 14.
    - Filter: Dairy gives 2; Dairy + brand Lanka Dairy gives 2; adding Type Bread gives 0; Unselect All gives 14.
    - Tree: Dairy node gives 2.
    - Level: Bakery gives 1, and Dairy alone gives 2.
    - Collection: Best Sellers gives 0, which is correct because the sample collections have no members.
  - Hide Filters gives the grid the full width.
- **Not checked:**
  - Ctrl/Shift multi-select in the Level lists. Posted Ctrl does not set WPF's modifier state, so only single selection was driven.
  - A collection with members.
  - The Size box sizes.
  - The original's user-field lists (SmartPOS has Brand and Type, not custom fields).
  - The original was not opened this session; the layout comes from the earlier capture and D668.

### E-090  2026-12-21  Claude Code (Opus 5.5)  D2-007 GRN Excel template and Upload Items for GRN

- **Changed:**
  - **New GRN toolbar:** the old "Import Items From Excel" tile became two tiles: Create Excel Template for GRN (`gr_excel_template`) and Upload Items for GRN (`gr_excel_upload`). Both are drawn in `make_icons.py`; only these 4 PNGs are committed, and the other regenerated PNGs were restored.
  - **Template:** new `Views/GrnTemplateWindow.cs` is "Item Template for Received Item Entry", with the Simple Item Template and ItemTemplate with Batch radios and their D651 column lists. OK writes `Documents\SmartPOS\ItemListForGRN.xlsx`, or a timestamped copy if that file exists, then shows "Your start up Import data file is created as "...". " and opens the file.
  - **Upload:** `ItemImport.ReadGrnRows` finds each item by Barcode, then by ItemName (the item must already exist). It reads quantity, item discount, unit price before tax (or works it back from SubTotalAfterTax), SalesPrice and MRP. It logs `LineNo: "n" Item with barcode "x" added successfully.` or the row's errors, and the log is shown in a "Processing Excel File" list. A blank cell keeps the line's value, because repeated items merge into one line.
- **Verified (SmartPOS live, UIA plus Win32 messages to SmartPOS's own Open dialog):**
  - `dotnet build` gives 0 errors and 0 warnings.
  - The template dialog shows the right texts. It was cancelled.
  - The upload of 3 lines added 2 lines and logged 1 error (`NOPE999` does not exist). Basmati Rice got qty 12, unit 100 and 5% discount: subtotal 1,140.00, tax 57.00, total 1,197.00.
  - The first run showed two bugs, both fixed:
    - a `|` in the Open dialog filter made the filter invalid and crashed the dialog
    - a blank discount on a merged row reset the discount to 0.
  - The GRN was never saved; the DB has no SP-R00007.
- **Not checked:**
  - Template OK, because it would write a file and open Excel on the user's desktop.
  - BatchNumber and ExpiryDate are read but not applied, because GRN lines have no batch field yet.
  - The original's GRN Excel flow, because its upload would change the live DB.

### E-089  2026-12-21  Claude Code (Opus 5.5)  D2-005 Upload Items: Import Data for Items window and file import

- **Changed:** `SmartPOSv1.csproj` adds the ClosedXML 0.105.1 package. New `Services/ItemImport.cs`:
  - reads .xlsx, .csv (quoted values) and '|' .txt files; the first row holds the column names, with case and spaces ignored
  - checks every row (Category and ItemName required; blank Barcode uses the item code; barcode special characters; repeats in the file; tax names; units; warehouse and supplier existence when the "Do not Create" boxes are ticked; `catalog.Validate`, which includes price above MRP)
  - creates the items, new categories and suppliers, and (only when the file has no errors) the opening stock in the named warehouse
  - holds the Simple and Standard template columns from D652.

  New `Views/ImportItemsWindow.cs` copies the live original's window (`o_upload.png`, 777x668):
  - banner and four icon links (Excel 2007+ = .xlsx template, older Excel = .csv template, column help, '|' text template)
  - Select File with `...`, a grey Start Import button (F8), the four check boxes, and progress / error panes
  - a success box titled "Import": `Import of "<path>" is completed successfully.`
  - when any row has errors and Ignore Errors is off, an Error box appears and no item is created.

  Other changes:
  - Item Manager Upload Items now shows the Warning text copied from the live original ("This functionality makes bulk changes ... Do you want to backup your database now?"), with Yes / No / Cancel. Yes reports that backup is not built yet, then opens the window.
  - `ProductCatalog.Add` takes an optional warehouse for the opening stock.
  - `make_icons.py upload` draws `up_xlsx`, `up_xls` and `up_txt`.
- **Verified (SmartPOS live, UIA only):**
  - `dotnet build` gives 0 errors and 0 warnings.
  - The Warning text is correct, and No opens the window. Its size and layout match the original's capture.
  - An .xlsx with 4 rows and errors off gave the Error box, the row errors "Row 4: ItemName cannot be empty." and "Row 5: Sales Price cannot be more than the MRP.", and created nothing.
  - With Ignore Errors on, 2 items were created (T00085 with barcode ZZIMP001, and T00086 whose barcode is its own code). The category was created and there was no stock.
  - A '|' .txt row was created.
  - A .csv row with a quoted comma and Stock 7 was created with stock 7 (an OPENING STOCK transaction).
  - The DB rows matched. Item Manager listed the new items on top.
  - The template prompt (Simple / Standard / Cancel) opened the Save Template dialog, which was then cancelled.
  - All 4 test items, their stock transaction and the "ZZ Import Test" category were deleted from the DB afterwards (counts 0).
- **Not checked:**
  - Saving a template file. This would open Excel on the user's desktop, so `WriteTemplate` has not been run.
  - Standard-template columns with measuring units.
  - Supplier and warehouse creation with the boxes unticked.
  - .xls files are refused with a message, not read.
  - The original's Start Import was not run, because the original is a live DB.
- **Next:** D2-007 GRN Excel template and Upload Items for GRN (reuse `ItemImport`).

### E-088  2026-12-21  Claude Code (Opus 5.5)  Start Cash Register Save proven; D2-004 Item Batch Manager built; Upload Items wizard seen live

- **D2-020 Save path (verified, SmartPOS):** inserted a temporary register `99 - TEST Kasun` (login kasun) in `dbo.CashRegisters`, logged in as kasun, added Start Cash Register through Manage Tool Strip (in memory), Select Denomination 100 x 2 + 50 x 1: the box filled 250.00 and showed `100(2); 50(1);`. Save: master 5650.00 -> 5400.00, test register 250.00, `dbo.CashTransfers` row SP-TD00001, status text shown. **Reverted and checked:** transfer row and test register deleted, master Cash set back to 5650.00, 1 register, 0 transfers, 0 slips (transfer numbers are in-memory counters).
- **Original, live (real mouse, guarded):** `rm.ps1`-style RealClick now checks that the top-level window under the point is the original before clicking (an unguarded first click went to the inactive Set-Up window and opened nothing). Set-Up > Items opened. The yellow table tile is an Excel export (Save As `Item List.xlsx`, cancelled). The orange table tile is Upload Items: first a `Warning` Yes/No/Cancel "This functionality makes bulk changes to your data. We suggest that you backup your database before making bulk changes to your data. Do you want to backup your database now?"; No opens **Import Data for Items** (Excel 2007+ / older Excel / help / `|` text-file template links, Select File + `...`, Start Import, Do not Create new Suppliers [on], Do not Create new Warehouses [on], Allow Special Characters in Barcode, Ignore Errors and Import valid records, two log panes). Closed without importing. Start Import with no file was not pressed (blocked by the permission check). Show Batch Detail on a non-batch item: Information "Selected Item is not a batch item, to view batch wise stock details please select a batch item." The original's batch window itself was not opened (no batch item found in its test data). Original returned to billing, empty invoice.
- **D2-004 (code):** new `Views/ItemBatchManagerWindow` from tutorial D666: tiles Update Batch details, View Item Batch Detail, Delete Item Batch Detail, Item Batch Sales History, Item Batch Sales Return History, Item Batch Purchase History, Item Batch Purchase Return History; Barcode / Item Name / Search Code (with `...` batch-item picker), From, To, Apply Creation Date, Show Batches With Zero Stock, search, grid Total Quantity / Sales Measuring Unit / Batch Number / Expiry Date / Supplier Name / Manufacturing Date (+ Sales Price, MRP), Total Records, Close. Supplier and creation date come from the GRN named like the batch. Delete is refused once any GRN, sale or return used the batch, or while it holds stock. `ProductCatalog.UpdateBatch` / `DeleteBatch`. Items > Show Batch Detail now opens it, or shows the original's non-batch message.
- **Verified (SmartPOS live):** build 0 errors, 0 warnings. Non-batch message; Corn Flakes opens with 2 batches (30 and 12); View shows details; Delete refused ("A transaction is made with batch 569820 ..."); Sales History lists SP-I00009 and SP-I00004.
- **Not checked:** Update Batch details save (would change data); a real Delete; date filters; the `...` picker; purchase history for a GRN batch; manufacturing date is not modelled (column empty).
- **Next:** D2-005 Upload Items wizard, now that the original's window is captured (needs an Excel reader decision).

### E-087  2026-12-21  Claude Code (Opus 5.5)  Original Daily Sales Drill Down opened live; D2-020 Start Cash Register built

- **Original, live (user approved the real mouse and one tool-strip change):**
  - Set-Up tiles open only with a real mouse click (posted clicks and MSAA do nothing). Used `SetCursorPos` + `mouse_event`, cursor put back. Daily Sales Drill Down opened: same captions and order as tutorial D667 and as SmartPOS. The tree lists every catalogue category even with no sales; the tiles are greyed with no item row.
  - Manage Tool Strip: added Start Cash Register, Apply, then removed it and Apply again. The final strip is the same 14 tiles as before (checked).
  - Start Cash Register with a line on the invoice: Information `Invoice is in progress, you cannot start cash register.` On an empty invoice: Information `You will have to set master cash register for <location>` (this install has no master register), so the Start dialog itself was **not** reached. Its layout is from tutorial D684 p3.
  - To get an empty invoice I cancelled the original's old unsaved test line (F10, Yes). Nothing was saved.
  - The original was left on billing, empty invoice, restored (not minimized).
- **SmartPOS (code):** `DailySalesDrillDownWindow` tree now lists all catalogue categories. New `Views/StartCashRegisterWindow` (Cash Register, Add Opening Balance, Select Denomination link with counts like `100(2); 50(2);`, Save, Cancel). `CurrencyDenominationsWindow.Summary`. Billing tool-strip `start_register` now runs `BillingViewModel.StartCashRegister`: refuses with a bill in progress (original text), refuses without a master (original text; SmartPOS's master is `IsMain`, the original's "Is Main Cash Register" / `IsMasterCashRegister`), and saves a cash transfer from the master to this register. The master register itself is refused with a SmartPOS message (original behaviour unknown). End / Open Cash Register still open the sessions page.
- **Verified:** `dotnet build` 0 errors, 0 warnings. SmartPOS live (button added through Manage Tool Strip, in memory only): master refusal and invoice-in-progress refusal both shown.
- **NOT checked:** the Start dialog and its Save in SmartPOS. This DB has one register (Admin's, the master), so testing needs a second register. The original's Start dialog with a master set.

### E-086  2026-12-21  Claude Code (Opus 5.5)  D2-002 Daily Sales Drill Down built; D2-020 blocked on the original

- **Done (code):** new `Views/DailySalesDrillDownWindow` from tutorial D667 p2-p4: tiles View Sales Invoices / View Sales Returns (enabled on an item row), Select Category Tree (Default, `...`, Apply), tree All > categories > brands, Select Business Location, Time Range (adds 12:00 AM / 11:59 PM time boxes), From, To, View Details, Total Amount, path text, Show Next level / Show Items Under Selected Group, search with `!` and `->`, grid Category (or Brand, or Barcode / Item Name / Search Code / Category) with Sales Quantity, Sales Amount, Return Quantity, Return Amount, Total Amount, Total Quantity, Total Records, Close. Daily Sales page has a new "Daily Sales Drill Down" tile (`st_drill_down`). `StoreData.ItemSales` got `withTime` for Time Range. View Sales Invoices reuses the Sales Invoice Manager item history; View Sales Returns lists returns in `ListReportWindow`.
- **Shared fix:** `FormBits.Dots` set `MinWidth = 0`; `PlainButton`'s MinWidth 84 had stretched every Set-Up `...` lookup button. Radios in both drill-down windows now use `Checked` (works from mouse, Space and UI Automation) with an `IsLoaded` guard.
- **Verified:** `dotnet build` 0 errors, 0 warnings. SmartPOS live: Set-Up page 3 > Daily Sales > tile opens the window; From 12/1/2026 to today shows 6 categories, Total Amount 2,269.00; Beverages lists brand Highland Leaf; Items radio lists 10 items; View Sales Invoices opens Sales Invoice Manager. My test processes were stopped.
- **Original:** Set-Up tiles still ignore posted clicks and MSAA (they are plain panes with no default action), so the original Daily Sales Drill Down window was **not** opened; the spec is the tutorial only. The original was returned from Set-Up to billing (it is minimized; the earlier unsaved test line is still there, not mine).
- **Not checked:** Time Range with typed times; View Sales Returns (no returns in range); search / `->`; double-click drill; Category Tree `...`; the visual detail of the original window (row colours in the PDF are an old theme).
- **D2-020 Start Cash Register not started:** the original dialog has never been opened. Reaching it needs Manage Tool Strip > Apply in the original (a settings write to its live DB) and Start would post a cash transfer from the Master Cash Register. Waiting for the user.

### E-085  2026-12-21  Cursor (Composer / Grok Build)  Next-target advice after the Doc2 live check
- **Goal:** User asked what to do next after the live check.
- **Done:** Answered in chat. No app code, gap-list, or extract change. Recommended a small Wave 1 slice of gaps confirmed live today: D2-001 Quantity Total drill-down, D2-363 item-not-found Yes/No box, D2-021 wrong-password wording, D2-365 admin password Yes/No prompt, then D2-362 spot-discount limit. Leave D2-020 until the original Start Cash Register dialog is opened, and leave D2-022 closed. Do not build the other Wave 1 PDF rows until each is live-checked. `MainWindow.xaml` stays locked.
- **Checked:** Read `AGENT_LOG.md` current state and open work, `reports/doc2-live-check/LIVE_CHECK.md`, Wave 1 list in `reports/reference-docs2-build-backlog.md`, and the gap-list Top 20 (**read**, not a new live pass).
- **Not checked:** Live original. SmartPOS UI. `dotnet build`.
- **Left over / next:** Wait for the user to approve that slice. Original unsaved test invoice line is still on billing.

### E-085  2026-12-21  Claude Code (Sonnet 5.5)  Wave 1 first slice: live proof of D2-362 / D2-365, build gate, drill-down polish

- **Done:** Closed the old SmartPOS and ran `dotnet build`: **0 errors, 0 warnings** (verified, also after the last edit). Category Tree box in `QuantityDrillDownWindow` is now white like the original (text stays "Default").
- **Live-checked in SmartPOS (verified, via posted messages and UI Automation on my own process only):**
  - D2-365: with `gen.warn_admin_password` on, Admin login shows "Password change" "We suggest you to change the password for Admin. Do you want to change it now?" Yes / No. Yes opens Password Change (Login Id, Password, Re-Type Password, Show Password, Save (F8), Cancel). Save with empty fields shows the 4-character error. Cancel: password unchanged.
  - D2-362: kasun with a 2% limit, spot discount 5% then OK: Information `You cannot give spot discount more than "2" percentage.`, dialog stays open. 1.5%: accepted.
- **Test data changes, all reverted and checked:** inserted then deleted the `gen.warn_admin_password` row in `dbo.ConfigSettings`; set kasun to limited 2%, then back to not limited / 0. Invoice count unchanged. Nothing saved on the invoices.
- **Not checked:** Show Password toggle and a real Save of the new password; the No button of the not-found box; the second-failure "Did you forget your password ?" path; drill-down tree click, search, Items radio; D2-363 for search-code misses in the original.
- **Next:** live-check D2-020 Start Cash Register and Daily Sales Drill Down in the original, then ask before building them.

### E-084  2026-12-21  Cursor (Composer / Grok Build)  Doc2 live check finished; Access Rights stopped
- **Goal:** User said stop the Access Rights investigation, decide that item from the live evidence already gathered, and continue the rest of the Top 20 + D2-362–D2-365 live check.
- **Done:** Continued posted / UIA observation only. No Save, Delete, Post, Apply, or import. Wrote `reports/doc2-live-check/LIVE_CHECK.md`. Corrected D2-363 in `reports/reference-docs2-full-gap-list.md`, `reports/reference-docs2-logic-map.md`, `reports/reference-docs2-build-backlog.md`, and `reports/main-billing-gap-list.md` to the live original Yes/No add prompt. No app code change. No commit.
- **Access Rights decision:** Stopped. Live today the Access Rights screen opened. Double-click on the login raised `Index was out of range`; Continue was used. Edit Login never opened. SQL: one login, Super User on, Allow Multiple Login off, and those columns exist. D2-022 stays open.
- **Checked, live today:** Original D2-001 drill-down, D2-363 Yes/No not-found box, D2-362 and D2-364 dialogs opened and cancelled, D2-004 batch manager, D2-015 filters, Set-Up pages 1–4 (Gift Cards absent), GRN manager, Business Locations list, Manage Tool Strip cancelled. SmartPOS D2-001 message box, D2-363 wording, Pay Now, Spot Discount, Daily Sales, Price Lists, Collections add, Items filters, Upload Items file dialog cancelled, Batch Detail report, Item Name Template not-built box, New GRN Import Items From Excel and no template tile, Edit Business Location printer/second-receipt placeholders, General numpad radios, phone length 10, Invoice Settings warn-on and additional charges/tax off, wrong-password Error `The password is not correct.` Settings dialogs were cancelled. SmartPOS test invoice cancelled.
- **Not checked:** Original Edit Login form. Original Upload Items wizard, item-name template, New GRN Excel dialogs, Daily Sales / Price Lists / Collections windows after tile open stopped, Start Cash Register dialog, Gift Card history, denomination popup (no such item), alternate-barcode picker (tables empty), spot-limit refusal, Pay Now with additional charges on, admin password prompt, original login wording (no login window). SmartPOS keypad, phone-length enforcement, Gift Card manager, Start Cash Register Session form. `dotnet build` (no app code changed).
- **Left over / next:** Wave 1 only when the user asks. Original billing still holds the unsaved test line; Cancel Invoice there was not clicked. Both apps left running.

### E-084  2026-12-21  Claude Code (Sonnet 5.5)  Wave 1 first slice: D2-001, D2-363, D2-021 / D2-365, D2-362

- **Done (code):**
  - D2-001: new `Views/QuantityDrillDownWindow` (Category Tree row, tree, Show Next level / Items Under Selected Group, search, grid Category / Quantity / Total Sales Price / Total Purchase Price, Close). `BillingViewModel.ShowQuantityTotal` opens it through `DialogService.ShowQuantityDrillDown`. The empty-invoice Information box and the locked `MainWindow.xaml` are unchanged. `StockDrillDownWindow.TreeHeader` is now `internal`.
  - D2-363: unknown barcode with `inv.warn_not_found` on asks `Information` "Item not found with barcode "<code>". Do you want to add this item ?" Yes / No. Yes opens Add New Item with the barcode filled in (`ItemFormWindow` got a `presetBarcode`, `DialogService.AddItemForBarcode`). Needs Set-Up access. Search-code misses keep the old OK box (not checked live in the original).
  - D2-021: wrong password shows Error with the PDF wording and a Close button ("Send Error to Support Team" is vendor-only, left out). Repeat failure on Admin asks Confirm "Did you forget your password ?", then the existing recovery-code reset.
  - D2-365: with `gen.warn_admin_password` on, Admin login asks "Password change": "We suggest you to change the password for <login>. Do you want to change it now?" Yes / No. Yes opens `ChangeAdminPasswordWindow` (Login Id, Password, Re-Type Password, Show Password, Save, Cancel). `LoginService.SetAdminPassword` is now shared with the recovery reset.
  - D2-362: `LoginService.SpotDiscountLimit` feeds `SpotDiscountWindow`; OK above the limit shows Information `You cannot give spot discount more than "<n>" percentage.` and keeps the dialog open.
- **Live-checked (SmartPOS, build run from a scratch folder because an older SmartPOS held the exe):** wrong-password Error text and Close button; unknown barcode, Yes opens Add New Item with the barcode (cancelled, nothing saved); Quantity Total with one line opens the drill down with the same numbers as the original (1 / 149.00 / 135.00, Total Quantity 1.00). Original live: Yes on item-not-found opens Add New Item (cancelled).
- **NOT checked:** D2-362 (no employee with a limit was set up, so the new box was never shown); D2-365 and the forgot-password question (warn flag is off; the second-failure path was not driven); the No button of the not-found box; drill-down tree click, search and the Items radio; Category Tree box is grey read-only, the original's is white. A final `dotnet build` into `bin/` was blocked by the running old SmartPOS; the scratch build has 0 errors and no CS warnings. Rerun `dotnet build` after closing it.
- **Left alone:** the original app still shows an unsaved test line on its billing screen (not mine). An older SmartPOS (PID 29424) is still running.
- **Next:** run `dotnet build`, exercise D2-362 and D2-365 with a limited employee / warn flag, then ask before the next slice. Not committed.

### E-083  2026-12-21  Claude Code (Sonnet 5.5)  Live check, part 1 (Top 20 + D2-362..365), test-login rule

- **Done:** Added AGENTS.md section 8 and a pointer in `.cursor/rules/smartpos-ui.mdc`: where SmartPOS test logins live (they are in section 8 of AGENTS.md, not in this log). Started the live check with the user's go-ahead. Only posted messages and BM_CLICK via `tools/hdpos-audit/`. No Save, Delete or Post. Original left on an empty invoice. Both apps closed.
- **Original, live (verified):**
  - Opens straight on billing as HDAdmin, no Login window (cannot check D2-021 / D2-365 login wording there).
  - D2-363 differs from the gap list. Unknown barcode shows a `Information` box: `Item not found with barcode "<code>". Do you want to add this item ?` with **No / Yes** buttons (not "Item Not Found." with `OK (F8)`). Re-check the list text before building.
  - D2-001 confirmed. Quantity Total link with no item: `Information` "There is no item in invoice." (SmartPOS already matches). With an item: window `Sales Invoice Quantity Drill Down`: Category Tree `Default` + `...` + Apply, Total Quantity, category tree on the left, radios Show Next level / Show Items Under Selected Group, search box + `!` + `->` + Search, grid Category / Quantity / Total Sales Price / Total Purchase Price, Total Records, Close. Screens in the session scratchpad only, not saved to the repo.
  - F10 Cancel Invoice: `Confirm` "Are you sure, you want to cancel the current invoice ?" Yes/No (as in AGENTS.md).
  - Spot Discount dialog opens (cancelled, nothing applied). The limit check for D2-362 was **not** exercised.
- **SmartPOS, live (verified):** Built 0 errors, 0 warnings. Login window appears at start. Admin login works. Unknown barcode shows status text `Item with barcode "ZZNOPE99" not found.` No modal box was seen by UIA or by window enumeration, although `inv.warn_not_found` defaults to True (`ViewModels/BillingViewModel.cs:1388`); the installed DB value was not read. So SmartPOS differs from the original on D2-363 (wording, Yes/No add prompt).
- **Not checked:** D2-362 spot limit in both apps, D2-364 Pay Now additional charges, D2-365 admin password prompt, login wording (D2-021), the rest of the Top 20 (items 2-19), SmartPOS Quantity Total link with an item. Whether the missing SmartPOS modal is a setting value or a bug.
- **Next:** Finish the remaining live checks, correct D2-363 in `reports/reference-docs2-*`, then ask before Wave 1.

### E-082  2026-12-21  Cursor (Composer / Grok Build)  Next target after Doc2 investigation merge
- **Goal:** User asked whether the investigation phase is complete, and whether the next target is to finish SmartPOS so UI and functionality match the original.
- **Done:** Answered in chat. No app code, report, or extract change. Recommended next target: live-check the Top 20 and D2-362–D2-365, then build Wave 1 only after the user says go. Full original parity stays the product goal, in waves, with SmartPOS branding and the locked main billing look.
- **Checked:** Read `AGENT_LOG.md` current state, open work, `reports/reference-docs2-build-backlog.md` wave list, gap-list Top 20, and catalogue status counts (**read**, not a live UI pass).
- **Not checked:** Live original. SmartPOS UI. Any gap row on screen. `dotnet build`.
- **Left over / next:** Wait for the user to approve the live check and/or Wave 1. Ask before driving the original app.

### E-081  2026-12-21  Cursor (Composer / Grok Build)  Merge other-AI Doc2 deep-pass findings and reports
- **Goal:** User pointed at `F:\HDPOS_Files\HDPOS_Investigation\new_finding` (another AI's complete investigation: four zip parts plus four reports) and asked to unzip and merge what belongs in this project.
- **Done:** Unpacked and compared all four zips against `develop`. App source in the zips matched this tree after newline normalisation, so no `.cs` / `.xaml` / theme / icon file was overwritten. Copied the deep-pass findings `reports/reference-docs2-extract/findings/cbatch_66.md`–`cbatch_83.md` and the four reports `reports/reference-docs2-pdf-catalogue.md`, `-logic-map.md`, `-full-gap-list.md`, `-build-backlog.md`. Appended the doc2 billing notes to `reports/main-billing-gap-list.md`. Marked `HANDOFF.md` complete. Pages zip (3796 jpgs) and crops zip contacts / `_view_tmp` images already matched this extract; kept the current `ocr_one.ps1`. Left zip `AGENT_LOG.md`, `.vs`, and first-pass (pre-deep) findings unused. No commit. `main` not touched.
- **Checked:** Deep-pass zip reports match the loose four `.md` files (**verified**). Existing findings `cbatch_01`–`65` and `parent_manuals.md` match the other AI's first-pass copies after newline normalisation (**verified**). New findings files **18** (**verified**). Catalogue unique IDs **706** (**verified**). Gap IDs **D2-001–D2-365** (**verified**). Pages zip vs current: **3796** same size (**verified**). Crops contacts **1210** same; `_view_tmp` **4499** present (**verified**). `git status` stayed on `develop` (**verified**).
- **Not checked:** Live original. SmartPOS UI. Pixel match of PDF pages. Whether every Deep pass block is visually complete. `dotnet build` (no app code changed). Re-mapping citations against today's login / onboard source. Push. Commit.
- **Gotcha:** The other AI numbered its own log E-079 / E-080 for the audit and deep pass. Those numbers already mean the branch split in this log. This merge is E-081. The other AI mapped SmartPOS at `252dd46`; generated gap rows need a source re-check before building. Do not copy the zip project over this repo: it is a snapshot, not a newer app.
- **Left over / next:** User decides whether to live-check the Top 20 and D2-362–D2-365, then which backlog wave to build. Commit on `develop` only when asked. Keep extract dumps off `main`.

### E-080  2026-12-21  Cursor (Composer / Grok Build)  Confirm main cleanup and restore develop working tree
- **Goal:** Finish the E-079 branch split: strip extract dumps from `main`, then leave the working tree on `develop` so the audit files stay on disk.
- **Done:** On `main`, committed `dd172bb3`, which deletes the two extract folders from the index, adds `.gitignore`, `reports/README.md`, and the `main` copy of E-079. Checked out `develop` afterwards. `origin/main` was not updated. No app code changed.
- **Checked:** After the `main` commit, tracked `reports` files **241** and tracked extract files **0** (**verified**). After `git checkout develop`, `cbatch_65.md`, `HANDOFF.md`, and `reference-docs-extract/readable_all.md` were present, and `reference-docs2-extract` had **11315** files (**verified**). `git ls-tree` on `main` showed **241** report paths and **0** doc2 extract paths; `develop` still had **11315** doc2 extract paths (**verified**).
- **Not checked:** Push. History rewrite. Live original. SmartPOS UI. `dotnet build`.
- **Left over / next:** Continue the Doc2 audit on `develop` from D563. Ask before pushing `develop` or the cleaned `main`. Ask before any force-push that would drop extract blobs from `origin/main` history.
- **Note:** E-079 on `develop` was written before the `main` cleanup commit, so that entry does not itself record `dd172bb3`. This entry does.

### E-079  2026-12-21  Cursor (Composer / Grok Build)  Move Doc2 audit extracts onto develop
- **Goal:** User asked to keep the referance_document2 parity-audit research, move those reports onto `develop`, and keep `main` free of bulky reports.
- **Done:** Created local branch `develop` from `main` at `252dd46c`, which keeps the full `reports/` tree. Recounted Doc2 progress. No app code changed. Live original and SmartPOS not opened. Audit reading was not continued.
- **Checked:** Findings IDs **561** (**verified**). Unique unread **140** / **622** pages (**verified**). Resume **D563** (**verified**). Newest findings file `cbatch_65.md` (**verified**). Four `reports/reference-docs2-*.md` files absent (**verified**). `reports/` on disk **792.5 MB** / **12247** files; `reference-docs2-extract` **724.3 MB** / **11315** files; `reference-docs-extract` **61.8 MB** / **692** files (**verified**). Tracked `reports` files **12247** (**verified**). Origin has `main` and `merge-ui-update` only, no `develop` (**verified**).
- **Not checked:** Live original. SmartPOS UI. Visual completeness of earlier findings. Whether a reader chat is still writing crops.
- **Left over / next:** Continue the Doc2 audit on `develop` from D563. Do not implement. Push `develop` only when the user asks. Shrinking `origin/main` history needs a separate history rewrite and an explicit force-push OK.

### E-078  2026-12-20  Cursor (Composer / Grok Build)  Handoff log for doc2 PDF audit resume
- **Goal:** User asked what the other chat was doing, then asked to save a log and give a prompt so another agent can continue that same referance_document2 parity audit from the stop point.
- **Done:** Read `AGENT_LOG.md`. Snapshotted progress from `reports/reference-docs2-extract/findings/` vs `extract.json`. Wrote `reports/reference-docs2-extract/HANDOFF.md` with resume PDF, unread list, and remaining deliverables. No app code changed. Live original and SmartPOS not opened. The first reader chat was not stopped.
- **Checked:** Findings IDs **559** (**verified**). Unique unread **142** / **633** pages (**verified**). Resume **D561** (**verified**). D560 findings in `cbatch_63.md` (**verified** by read). Four `reports/reference-docs2-*.md` files absent (**verified**). D561 crops still being written at 14:12 (**verified** by file time).
- **Not checked:** Whether every earlier findings file is visually complete. Live original. SmartPOS UI. Page images of unread PDFs.
- **Left over / next:** Stop the first reader before starting another. Continue from HANDOFF.md / the continuation prompt. Do not implement.

### E-077  2026-12-19  Cursor (Composer / Grok Build)  Original POS system map
- **Goal:** User turned caveman off and asked to run the E-076 master prompt: map original workflow, component connections, and database using both help-PDF folders. Investigation only.
- **Done:** Wrote `reports/original-system-map/` (`00_INDEX.md` through `13_IMPLEMENTATION_ORDER.md`, `05_COMPONENT_CARDS/` 122 cards, CSVs). Hashed every PDF in both folders. Read-only SQL on `HDPOSsmartV2.2026.11.12`. Read Mastering extract, Accounting Basics opening, workflow report, behaviour_map notes. No XAML / ViewModel / migration change. No commit. ConfigSettings values not kept; temp dump deleted. 68 non-identifier setting keys omitted.
- **Checked:** Folder A PDFs **206**, folder B **704**, unique SHA-256 **695** (**verified**). Name overlap 204, only-A 2, only-B 500, same-name different hash 1 (**verified**). SQL tables **903**, PKs **898**, FKs **0**, indexes **3227**, OM objects **298**, attributes **3164**, OBJREF **442** (**verified**). SalesInvoices **25**; Status Saved 21 / Canceled 2 / Estimate 1 / In Progress 1 (**verified**). ConfigSettings **352** (**verified**). Table list in `06_DB_CONNECTION.md` has **903** rows (**verified**). PDF catalogue **695** rows (**verified**). Settings CSV **256** names (**verified**).
- **Not checked:** Live original. SmartPOS UI. Page images of all 695 PDFs. Write-path joins from a new save. SQLite vs SQL for the running EXE.
- **Gotcha:** ConfigSettings includes encoded/license-like keys. Do not publish values. Folder A is 206 PDFs now, not the E-072 count of 203.
- **Left over / next:** Live doubt pass when the user allows opening the original. Do not implement gaps until asked.

### E-076  2026-12-19  Cursor (Composer / Grok Build)  Master prompt for original system map
- **Goal:** User asked to compare with the original, map full workflow and how every small component connects, including the database, using `referance_document` and `referance_document2`. They asked for the master prompt first, not the mapping yet.
- **Done:** Read `AGENT_LOG.md`, investigation folders, E-072 catalogues, `reports/db-analysis.md`, `docs/database.md`, existing `MASTER_INVESTIGATION_PROMPT.md`, and the in-progress `reports/reference-docs2-extract/` inventory. Gave a copy-paste master prompt in chat. No mapping files written. No app code changed. Live original not opened.
- **Checked:** Folder listing: `referance_document` 206 files from glob (PDF set previously logged as 203, later 205). `referance_document2` glob **704** files (**verified** by glob). `reference-docs2-extract/inventory.md` reports doc2 **704** PDFs, 694 unique hashes, only-in-doc2 **500**, doc1-only **2** (**read**, not re-hashed this pass). `extract.json` reports count **706**, ok **706**, pages_doc2 **3844**, images_doc2 **21022** (**read**). No `reports/reference-docs2-*.md` catalogue exists yet (**verified** by glob).
- **Not checked:** Live original. PDF contents. SQL catalog this pass. Whether the doc2 extract/OCR pass is finished. SmartPOS UI.
- **Left over / next:** User pastes the E-076 prompt and says go. Then write `reports/original-system-map/`. Do not start mapping until they ask.

### E-075  2026-12-19  Cursor (Composer / Grok Build)  Login, required SQL, first-run onboard
- **Goal:** Implement the approved login / secure database / first-run onboard plan. No product activation window. Do not edit the plan file.
- **Done:** Startup in `App.xaml.cs` attaches SQL, loads masters, shows Onboard when `app.onboarded` is missing, then Login. Cancel on Database Connection, Onboard or Login shuts the app down. Removed Continue without database. Added `Views/LoginWindow`, `Views/OnboardWindow`, `Services/LoginService`, `Services/OnboardService`. Passwords use PBKDF2; old SHA-256 hashes upgrade on login. Admin recovery uses the onboard code after two failed Admin attempts. Switch User Confirm then the same Login window. Access Rights gate Change Price and Set-Up. Associated non-admin login cannot change register/location. Idle timeout returns to Login without ending a CR session. `MainWindow.xaml` look unchanged. `docs/database.md` updated. No commit.
- **Checked:** `dotnet build` **0/0** (**verified**). This PC already had `connection.json` Enabled, so Database Connection was not shown (**verified**). First start showed Onboard, recovery code, then Login (**verified**). Restart skipped Onboard and opened Login (**verified**). Wrong Admin password showed Error `The password is not correct.` (**verified**). Cancel on Login closed the app (**verified**). Admin login opened Main with shop name, address and `Login : Admin` (**verified**). Switch User Confirm then the same Login window; Cancel returned to billing (**verified**). `kasun` with a password could not Change Price after the sample Cashiers deny rule was present (**verified**). `connection.json` uses Windows auth and has no SQL password (**verified**). Login window opened and compared with PDF 016 pages 7 and 9: light blue panel, logo, product name, User Name, Password, black OK / Cancel (**verified**). Not a pixel match: SmartPOS title bar, our cart logo, SmartPOS v1 wording.
- **Not checked:** Fresh machine with no `connection.json`. Live original login. Idle logout. Warn To Change Admin Password. NeedsAdministratorPermission without a CR session. nadeesha login. Pixel overlay of the login window.
- **Gotcha:** Attaching SQL before `new StoreData` made seed `SaveEmployee` persist empty passwords, because `PersistEmployee` did not honour `_seeding`. That wiped the onboard Admin hash on the next start. Persist now skips while seeding. This database had **0** AccessRights rows, so the sample Cashiers Change Price deny was inserted for the QA check. This database still has one cash register (`01 - Manager's Drawer` / Admin), so kasun had no associated register to lock.
- **Left over / next:** User should keep the Admin password and the one-time recovery code from this first onboard. Optional: restore a second location/register if kasun should be tied to Counter One.

### E-074  2026-12-19  Cursor (Composer / Grok Build)  Tutorial listing link list, no PDF download
- **Goal:** User asked: do not download; fetch the listing URLs; give the full link list; modify the master prompt.
- **Done:** GET listing pages 1–34 with 1 s throttle. Parsed every card. Wrote `F:\HDPOS_Files\HDPOS_Investigation\tutorials_en_hdpos_smart\logs\links.csv`, `links.txt`, and `download_urls.txt`. No PDF GET. No file written into `referance_document\` or `ref_text\` by this agent.
- **Checked:** Live Found **707** (**verified**). Listing pages **34** (**verified**). Card rows **707** (**verified**). Unique download URLs **706** (**verified**). Unique view URLs **706** (**verified**). Duplicate listing row: page 3 card 10 repeats `How-to-do-email-settings-for-different-transactions-in-HDPOS-smart` (first seen page 3 card 1) (**verified**). Empty titles **0**. Host check **0** off-host URLs. PDFs saved under `tutorials_en_hdpos_smart\` **0** (**verified**). `ref_text` still **203** txt (**verified**).
- **Not checked:** Whether each download URL still returns a PDF. View URL bytes vs download URL bytes, except the one sample from E-073.
- **Gotcha:** `referance_document\` PDF count is now **205**, not 203. Two files have CreationTime today: `How to make a sales invoice using multiple credit cards (without collecting commission from customer).pdf` at 12:15:10 and `How to get started with HDPOS smart.pdf` at 12:16:12. This agent did not save those files. `_incoming` LastWriteTime kept changing while the folder stayed empty. Another process may still be writing there. Do not delete those files without asking.
- **Left over / next:** User decides whether to download the 706 unique PDFs. Use the rewritten link-list prompt unless they ask to download.

### E-073  2026-12-19  Cursor (Composer / Grok Build)  Master prompt for 707 HDPOS smart tutorials
- **Goal:** User asked to keep a separate folder and first rewrite the master prompt for `https://tutorials.hyperdrivesolutions.com/tutorials?p=HDPOS%20smart&l=English&q=&a=1&c=All`, 707 tutorials, download every PDF exactly. Do not run the crawl yet.
- **Done:** Read-only probe of the live listing and one sample tutorial (**verified**). Listing HTML reports Found 707; page size 21; Next uses keyset tokens (`np`, `pp`, `sc0`, `sc1`), not `a=2`. Each card has View `tutorials/<slug>` and Download `tutorials/download/<slug>`. Both URLs returned the same PDF for the sample (`How to install HDPOS smart SA(Stand alone).pdf`, SHA-256 `C51783D2BCF9F39DBE5011E52AC182DE2846E54F3A533E1B8E16CABAC86AA66F`), already present in `referance_document` with the same hash. Gave the user a copy-paste master prompt. No PDF saved. `referance_document\` and `ref_text\` not modified. Crawl not started.
- **Checked:** Listing status 200, Found 707, 21 Download hrefs on page 1 (**verified**). Sample Download `Content-Type: Application/pdf`, starts `%PDF-1.5` (**verified**). View URL is also `Application/pdf`, not an HTML article (**verified** for that one slug only). Existing archive still 203 PDFs, 184.14 MB (**verified**). `referance_document\_incoming` exists and is empty (**verified**).
- **Not checked:** Remaining 706 tutorials. Pages 2–34. Total download size of the 707 set. Hindi/Tamil or other products. Knowledge-base crawl.
- **Left over / next:** User pastes the new prompt and says go. Do not mix new PDFs into `referance_document\`. Raise the old 500 MB stop: 203 existing PDFs are already 184 MB, so 707 may exceed 500 MB.

### E-072  2026-12-19  Cursor (Composer / Grok Build)  Help-PDF UI/UX gap audit
- **Goal:** Run the approved help-PDF investigation: read all 203 original tutorials, map UI/UX to current SmartPOS, write gap reports. No app fixes.
- **Done:** Inventoried `F:\HDPOS_Files\HDPOS_Investigation\referance_document` (**verified** 203 PDFs, 1150 pages, 5616 images, 203 `ref_text` twins). Extracted text; 37 custom-font PDFs rendered and read with Windows OCR plus page images. Wrote `reports/reference-docs-pdf-catalogue.md` (203 rows) and `reports/reference-docs-uiux-gap-list.md` (DOC-001–DOC-073, Top 30, conflicts, out-of-scope, not-checked). Working extracts stay under `reports/reference-docs-extract/`. No XAML / ViewModel / theme / icon change. No commit.
- **Checked:** Catalogue row count 203 (**verified**). SmartPOS main window opened (**verified**): empty bill SP-I00012; F1 opened Keyboard Shortcuts; F12 showed `There are no offers applied to this invoice.`; empty F8 opened Information `Invoice Quantity is zero.` Process closed. Source map for billing, Pay Now tabs, GRN PO checkbox, hidden modules, Make Payment, settings keys (**verified** by reading current files).
- **Not checked:** Live original. Pay Now / Set-Up / GRN / Gift Cards / Labels / CR Sessions on screen. Pixel match. 57 UNVERIFIED catalogue rows.
- **Left over / next:** User decides which DOC gaps to build. Ask before opening the live original for the Help F1 conflict.

### E-071  2026-12-19  Cursor (Composer / Grok Build)  Drop leftover SmartPOSv1 database
- **Goal:** User asked to drop leftover `SmartPOSv1`.
- **Done:** Confirmed app `connection.json` uses `SmartPOS`. Inspected leftover DB: 11 tables, 0 items/customers, SchemaVersion 1 (`0001_master_data.sql`). Backed up to `C:\Program Files\Microsoft SQL Server\MSSQL11.SQLEXPRESS\MSSQL\Backup\SmartPOSv1_pre_drop.bak`, then `DROP DATABASE [SmartPOSv1]`. Updated `docs/database.md`.
- **Checked:** `SmartPOSv1` no longer in `sys.databases` (**verified**). `SmartPOS` still online, SchemaVersion 15, 922 tables, 7 customers, 14 items (**verified**). Original catalog `HDPOSsmartV2.2026.11.12` still present (**verified**).
- **Not checked:** Restore of the `SmartPOSv1` backup; live SmartPOS UI.
- **Left over / next:** Phase 3 wrap remaining items (2-location option, WPF SyncMasters QA, commit when asked).

### E-070  2026-12-19  Cursor (Composer / Grok Build)  Original tables without tbl_DYN_ prefix
- **Goal:** User said the original tables should be present without `tbl_DYN_`, matching the names already used for the SmartPOS tables.
- **Done:**
  - Regenerated `0014_original_tables.sql` with unprefixed names (`tbl_DYN_X` → `X`, `tbl_OM_X` → `OM_X`).
  - Added `0015_original_tables_unprefixed.sql`: drops leftover prefixed tables from the first 0014, then creates any missing unprefixed original tables.
  - Kept existing SmartPOS tables when the unprefixed name already existed (27 names, e.g. `Customers`, `Items`, `Grns`).
  - Dump script `tools/original-schema/dump_original_tables.ps1` gained `-StripPrefixes` and `-DropPrefixedFirst`.
  - Backup before 0015: `C:\Program Files\Microsoft SQL Server\MSSQL11.SQLEXPRESS\MSSQL\Backup\SmartPOS_pre_0015.bak`.
  - `docs/database.md` updated.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion **15** (**verified**). 922 user tables, 0 `tbl_*` names, 0 missing unprefixed original names (**verified**). `BankAccounts` columns match original `tbl_DYN_BankAccounts` (**verified**). New tables empty; `Customers` still 7 rows (**verified**). Original catalog still 903 tables (**verified**).
- **Not checked:** SSMS refresh on the user machine; live SmartPOS UI; replacing the 27 SmartPOS tables with original column layouts.
- **Left over / next:** App still uses SmartPOS tables. The 27 shared names keep SmartPOS columns, not the original `char(36)` / `float` layout. Leftover `SmartPOSv1` drop still needs OK.

### E-069  2026-12-19  Cursor (Composer / Grok Build)  Master prompt for help-PDF UI/UX gap audit
- **Goal:** User pointed at `F:\HDPOS_Files\HDPOS_Investigation\referance_document` and asked first for a master prompt (not the investigation itself) to deeply find missing UI/UX versus the original help documentation.
- **Done:** Listed the folder: **203 PDFs** (**verified** by directory listing). Confirmed the repo has no prior `referance_document` mapping (**verified** by search). Existing `reports/*-gap-list.md` and `reports/hdpos-coverage.md` were built from screenshots / `button_audit` / `behaviour_map`, not from these PDFs. Gave the user a copy-paste master prompt. No app code changed. No PDF opened or read.
- **Checked:** Folder count and filenames only. Help PDF contents **not** read. SmartPOS UI **not** run. Live original **not** opened.
- **Left over / next:** Run the master prompt: inventory every PDF, extract screens/dialogs/keys/messages, map to SmartPOS, write `reports/reference-docs-uiux-gap-list.md`. Do not change app UI until the user asks.

### E-068  2026-12-19  Cursor (Composer / Grok Build)  Create all 903 original catalog tables
- **Goal:** User asked to create every original table in `SmartPOS` (not the Phase 1 133-table subset).
- **Done:**
  - Read-only dump of original catalog `HDPOSsmartV2.2026.11.12` via `tools/original-schema/dump_original_tables.ps1`.
  - Migration `0014_original_tables.sql`: 903 tables, 898 PKs, 856 defaults, 2206 indexes. No original row data copied. Original DB not written.
  - Existing SmartPOS app tables from 0001–0013 kept. App still persists to those tables.
  - Pre-migrate backup: `C:\Program Files\Microsoft SQL Server\MSSQL11.SQLEXPRESS\MSSQL\Backup\SmartPOS_pre_0014.bak`.
  - `docs/database.md` updated.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion **14** (**verified**). SmartPOS has 949 user tables; original name set matches 903/903; column/PK/index EXCEPT vs original = 0 (**verified**). `tbl_DYN_*`/`tbl_OM_*` row counts 0; SmartPOS `Customers` still 7 (**verified**). Original catalog still 903 tables (**verified**).
- **Not checked:** SSMS tree refresh on the user machine; live SmartPOS UI; wiring the app to the original table names.
- **Left over / next:** App still uses SmartPOS tables. Switch persist to `tbl_*` only if the user asks. Leftover `SmartPOSv1` drop still needs OK.

### E-067  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 13 — Set-Up misc
- **Goal:** Persist remainder Set-Up masters (cheques, graphs, generic lists, extras) and save AppSettings to ConfigSettings.
- **Done:**
  - Migration `0013_setup_misc.sql` (`Cheques`, `Graphs`, `SetUpTableRows`, `SetUpExtras`, `SetUpNumberSeries`).
  - `SetupMiscRepository`; `DatabaseSession.SetupMisc`; sync after reports; hidden modules seeded before first push.
  - `PersistSetupMisc` / `PersistSettings`; wired from table LogEvent, cheque status (via LogEvent), graphs, Settings Apply.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 13; 1 cheque / 6 graphs / 44 tables / 95 rows / 27 extras push + pull — **verified**.
- **Not checked:** Set-Up UI against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** Phase 3 wrap (ask to drop leftover DB / commit); optional 2-location fix.

### E-066  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 12 — reports / stickers
- **Goal:** Persist report groups, report definitions (layout XML), and sticker sheet settings.
- **Done:**
  - Migration `0012_reports.sql` (`ReportGroups`, `ReportDefinitions`, `StickerSheetSettings`, `StickerSheetLines`).
  - `ReportRepository`; `DatabaseSession.Reports`; sync after receive payments.
  - Report XML via `ReportCatalog.ToXml` / `FromXml` (export format + HotKey/IsActive/IsSystem/LastRunDate).
  - Persist from Report Manager / run last-run / sticker save-delete / sticker design layout.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 12; 27 groups / 54 reports push + pull — **verified**.
- **Not checked:** Report Manager UI against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 13 Set-Up misc.

### E-065  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 11 — receive payment
- **Goal:** Persist customer receive payments (tenders + invoice allocations).
- **Done:**
  - Migration `0011_receive.sql` (`ReceivedPayments`, `ReceivedPaymentTenders`, `ReceivedPaymentAllocations`).
  - `ReceivePaymentRepository`; `DatabaseSession.ReceivedPayments`; sync after stock.
  - `HasAnyReceiptsAsync` also treats `DocumentNumberSeries` Series=`ReceivedPayment` as synced (seed has 0 receipts).
  - `ReceiveCustomerPayment` / `CancelReceipt` / `DeleteReceipt` persist; invoice/register/customer side-effects unchanged.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 11; series SP/NextValue=1; empty push then pull via series — **verified**.
- **Not checked:** Receive Payment UI / manager cancel-delete against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 12 reports (or ask user about leftover DB drop).

### E-064  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 10 — stock docs / ledger
- **Goal:** Persist stock transfers/corrections and the stock transaction ledger.
- **Done:**
  - Migration `0010_stock.sql` (`StockDocuments`, `StockDocumentItems`, `StockTransactions`).
  - `StockRepository`; `DatabaseSession.Stock`; sync after purchases; series `StockTransfer` / `StockCorrection`.
  - Persist documents on save/hold/delete; `MoveStock` / GRN receive-reverse / opening stock insert ledger rows;
    `MoveStock` also persists item stock when it counts.
  - Warehouse add/edit/delete rewrites locations+warehouses (keeps register cash from memory); rename rewrites stock snapshot.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 10; 3 docs / 80 moves push + pull — **verified**.
- **Not checked:** Transfer Stock / Stock Correction UI against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 11 receive payment.

### E-063  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 9 — GRN / suppliers
- **Goal:** Persist suppliers, GRNs, GRN lines, and supplier payments (with allocations).
- **Done:**
  - Migration `0009_grn.sql` (`Suppliers`, `Grns`, `GrnItems`, `SupplierPayments`, `SupplierPaymentAllocations`).
  - `GrnRepository` (`IGrnRepository`); `DatabaseSession.Purchases`; sync after returns.
  - `SaveGrn` / `DeleteGrn` / `PaySupplier` / `MakeSupplierPayment` / `DeleteSupplierPayment` / `SaveSupplier` /
    `DeleteSupplier` persist; Delete GRN rewrites the purchase set (allocations can reshape payments).
  - `ReceiveStock` / `ReverseStock` now `PersistItem` when a session is attached.
  - `docs/database.md` + probe counters for suppliers/GRNs/payments.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 9; push 3/6/4 then pull round-trip
  (16 GrnItems, 4 allocations) — **verified**.
- **Not checked:** GRN / Supplier Manager / Make Payment UI against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 10 stock.

### E-062  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 8 — sales returns
- **Goal:** Persist sales returns and return lines; rebind to invoices/customers on pull.
- **Done:**
  - Migration `0008_returns.sql` (`SalesReturns`, `SalesReturnItems`).
  - `SalesReturnRepository`; sync after sales; `NextReturnNumber` / `SetReturnSeries`.
  - `SaveReturn` / `DeleteReturn` persist return + invoice returned qty + customer/register side effects.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 8; 2 returns (store credit + cash);
  pull round-trip — **verified**.
- **Not checked:** Composite Sales Return UI against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 9 GRN / suppliers.

### E-061  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 7 — cash / card slips
- **Goal:** Persist card slips, cash transfers, and keep CashRegisters money fields current.
- **Done:**
  - Migration `0007_cash.sql` (`CreditCardSlips`, `CashTransfers`, `CashTransferSlips`).
  - `CashRepository`; `DatabaseSession.Cash`; sync restores seed register money when cash tables empty
    (avoids stale balances after location pull).
  - Persist register state on pay/cancel/delete/receive/transfer; persist transfer + slips on SaveCashTransfer.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe SchemaVersion 7; 3 slips; Manager's Drawer Cash 5650 —
  **verified**. Pull path second run — **verified**.
- **Not checked:** live Cash Transfer dialog / Find-slip UI against DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 8 sales returns.

### E-060  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 6 — sales invoices
- **Goal:** Persist sales invoices, lines, payments; held bills and estimates share SalesInvoices.DocumentType.
- **Done:**
  - Migration `0006_sales.sql` (`SalesInvoices`, `InvoiceItems`, `InvoicePayments`).
  - `InvoiceRepository` (ReplaceAll / LoadAll / Upsert sales·estimate·held / Delete / SyncDocumentSeries).
  - `MasterDataSync` sales branch; rebinds customers and return→invoice refs on pull.
  - `StoreData.HeldInvoices`; Hold/Pick via store; persist on save/pay/cancel/delete/estimate/hold.
  - `BillingViewModel` uses `_store.HeldInvoices`; `HeldInvoice.HoldKey`; `SavedInvoice.RestoreReturnedQuantities` /
    `RebindInvoice` on returns.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe → SchemaVersion 6, push 11 invoices + 2 estimates;
  second run pull OK — **verified**.
- **Not checked:** WPF Pay Now / Hold / SIM against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 7 cash/card slips & transfers; then returns.

### E-059  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 5 — customers
- **Goal:** Persist customer groups and customers (push-if-empty / pull-if-populated).
- **Done:**
  - Migration `0005_customers.sql` (`CustomerGroups`, `Customers`).
  - `CustomerRepository` (LoadAll / ReplaceAll / ReplaceGroups / Upsert / Delete); `DatabaseSession.Customers`.
  - `MasterDataSync` customer branch; on pull, rebinds invoice/estimate/return `CustomerInfo` via `RebindCustomer`
    (SavedInvoice `SetCustomer` refuses canceled bills — sync must not use it).
  - `SaveCustomer` / `DeleteCustomer` / loyalty redeem / return credit balances / Customer Group Manager persist when DB attached.
  - `docs/database.md` + `tools/db-sync-probe` customer counts.
- **Checked:** `dotnet build` → **0/0** (**verified**). Probe migrated to SchemaVersion 5 and pushed 7 customers / 2 groups;
  second run pulled OK — **verified**. sqlcmd row sample (C00003 StoreCredit 390 from seed return) — **verified**.
- **Not checked:** WPF Customer Manager against live DB; leftover `SmartPOSv1` drop.
- **Left over / next:** slice 6 sales invoices (hold/pay/cancel/estimate).

### E-058  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slice 4 — catalogue / items
- **Goal:** Persist categories, measuring units, taxes, items and item batches (push-if-empty / pull-if-populated).
- **Done:**
  - Migration `0004_items.sql` (`Categories`, `MeasuringUnits`, `TaxDefinitions`/`TaxStructureElements`, `Items`, `ItemBatchs`).
  - `ItemRepository` (`LoadAll` / `ReplaceAll` / `ReplaceMasters` / `UpsertItem` / `DeleteItem`); `DatabaseSession.Items`.
  - `MasterDataSync` catalogue branch; `ProductCatalog.CaptureSnapshot` / `ApplySnapshot` / persist on Add/Replace/Remove/UpdatePrice
    and category/tax master changes; `TaxCatalog.ReplaceAll`; Tax Manager calls `PersistMasters`.
  - `docs/database.md` migration table; csproj excludes `tools/**` from compile; `tools/db-sync-probe` for sync smoke.
- **Checked:** `dotnet build` → **0/0** (**verified**). sqlcmd applied 0004 on `SmartPOS` (SchemaVersion 4) — **verified**.
  `dotnet run --project tools/db-sync-probe` → push then pull: 14 items / 8 categories / 15 taxes — **verified**.
- **Not checked:** WPF MainWindow start → SyncMasters UI path; Set-Up Add/Edit Item against live DB from the UI;
  leftover `SmartPOSv1` drop (still needs user OK).
- **Left over / next:** slice 5 customers; then sales invoices.

### E-057  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 3 slices 2–3 — users + locations
- **Goal:** Start Phase 3 vertical slices: users/employees/access and business locations/registers/warehouses, with StoreData sync.
- **Done:**
  - Migrations `0002_users.sql`, `0003_locations.sql` (LoginGroups, Employees, Logins, AccessRights, BusinessLocations,
    CashRegisters, Warehouses, DocumentNumberSeries).
  - `UserRepository`, `RegisterRepository`, `MasterDataSync`; `DatabaseSession` exposes Users/Registers;
    `DatabaseBootstrap.SyncMasters`; `MainWindow` calls sync when DB enabled.
  - `SaveEmployee` / `DeleteEmployee` / `SetAccessRight` persist when `DatabaseSession.Current` is set.
  - `Employee.RestorePasswordHash`; docs table list updated.
- **Checked:** `dotnet build` → **0/0** (**verified**). sqlcmd applied 0002/0003 on `SmartPOS`; SchemaVersion 1–3;
  smoke rows for location/register/warehouse/employee/login — **verified**. Index key-length warning fixed (FunctionalityName only).
- **Not checked:** launching the WPF app to exercise SyncMasters load path; Switch User against DB passwords;
  leftover `SmartPOSv1` drop (still needs user OK).
- **Left over / next:** slice 4 items/catalogue; then customers and sales.

### E-056  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 2 — ADO.NET foundation + migrator + connection dialog
- **Goal:** Implement Phase 2 design layer from the master prompt / Phase 1 plan: native SQL Client, migrator, options,
  repos ports, DPAPI config, connection dialog, docs — without wiring full StoreData persistence yet.
- **Done:**
  - Packages: `Microsoft.Data.SqlClient` 5.2.2, `System.Security.Cryptography.ProtectedData` 8.0.0; embed `Migrations/*.sql`.
  - `Infrastructure/Data/**`: `DbOptions`, `SqlConnectionFactory`, `ConnectionConfigStore`, `DbMigrator`, `UnitOfWork`,
    `DatabaseSession` / `DatabaseBootstrap`, `PasswordHasher`, `DocumentNumberAllocator`, `SettingsRepository`,
    repository contract stubs.
  - Migration `0001_schema_version.sql` → `SchemaVersion` + `ConfigSettings`.
  - `Views/DatabaseConnectionWindow.cs` (DialogBase, theme keys); `DialogService.ConfigureDatabase()`;
    `MainWindow` optional attach; `AppSettings.Snapshot()`.
  - Docs: `docs/database.md`, `reports/db-phase2-design.md`.
- **Checked:** `dotnet build` → **0/0** (**verified**). Created DB `SmartPOS` and applied `0001` with `sqlcmd` on
  `.\SQLEXPRESS` — SchemaVersion row 1 + ConfigSettings columns **verified**. Did **not** drive the WPF connection
  dialog or full C# `DbMigrator.Migrate()` in-process this session. Did **not** drop leftover `SmartPOSv1`. Did **not**
  read/write original HDPOS business data.
- **Left over / next:** Phase 3 slice 2+ (users/locations/items…); interactive connection smoke; optional Settings
  Technical hook; ask before dropping `SmartPOSv1`.

### E-055  2026-12-18  Cursor (Composer / Grok Build)  Database Phase 1 analysis (no code, no DB writes)
- **Goal:** Implement Phase 1 of the SQL Server 2012 persistence plan: inventory SmartPOS data, extract original
  catalog/OM metadata (read-only), feature→table map, subset, type/key decisions, 2012 matrix, hot spots, slice plan.
- **Done:**
  - Wrote `reports/db-analysis.md` (full analysis).
  - CSVs: `reports/db-feature-map.csv`, `db-keep-tables.csv` (133), `db-skipped-tables.csv` (770), `db-table-map.csv`
    (column conversions).
  - Metadata dump under `reports/db-metadata/` (tables, columns, PKs, indexes, defaults, OM objects/attributes/objrefs,
    core index sample) — catalog/definition only.
  - Regenerable builder: `tools/db_phase1_build.py`.
  - Recommendations locked in the report: `Microsoft.Data.SqlClient`, drop `tbl_DYN_` prefix, `uniqueidentifier` +
    real FKs, `decimal` money, slim audit, held/estimate as invoice states, Windows auth to `.\SQLEXPRESS`.
- **Checked (verified):** `sqlcmd` against `.\SQLEXPRESS` — version 2012 SP4; original DB 903 tables / 898 PKs / 0 FKs /
  442 OBJREFs; leftover `SmartPOSv1` empty; workbook/schema alignment. SmartPOS model/`StoreData` inventory from source.
- **Not checked / not done:** no app code, no NuGet, no migrations, no connection dialog, no DB DROP/CREATE, no business
  row reads from original, no UI round-trip, no `dotnet build` this session.
- **Left over / next:** User reviews Phase 1; then Phase 2 design (`Infrastructure/Data/**`); Phase 3 vertical slices
  starting with SchemaVersion + ConfigSettings. Ask before dropping leftover `SmartPOSv1`.

### E-054  2026-12-17  Claude Code (Sonnet 5.5)  QA of the merged build against the live original (main billing + Pay Now)
- **Method:** started `HDPOSsmartV2.SA.exe` and SmartPOS side by side; posted keys/clicks to each window handle only
  (`tools/hdpos-audit/hd.ps1`, UIA Invoke for SmartPOS); `PrintWindow` captures. Never clicked Save, Delete, Post, Cancel
  Invoice or Estimate in the original. Both processes stopped afterwards (the original's unsaved in-progress invoice was dropped).
- **Parity OK (verified live):** F8 / F4 / F5 / F2 / F11 on an empty invoice show the same `Information` text as the original
  ("Invoice Quantity is zero.", "There is no item to remove.", "Invoice amount is zero.", "There is no item to Change the
  Quantity.", "There is no invoice in progress."). F12 offer panel (text, 3 boxes). Pay Now layout, fields, tabs, tile row, buttons.
- **Gaps (original -> SmartPOS -> fix):**
  1. Show Tax Details: original keeps column widths and scrolls the grid sideways; SmartPOS squeezes all 13 columns
     ("S N", "Qt y", "12...", "GS..."). Pre-existing, not from the merge. Fix: fixed widths + horizontal scroll when tax columns are on.
  2. F2 on an item that is not in `ProductCatalog._batches` (e.g. T00072): original opens "Change Item Quantity"; SmartPOS
     opens "Enter Batch Quantity" (`BillingViewModel.ChangeQuantity` always calls `EnterQuantity`). Fix: call
     `DialogService.ChangeItemQuantity` unless `IsBatchItem` (the Sales Return VM already does this).
  3. Pay Now: caption "Total  Before roundoff :" and "Total Received  Amount :" lose their first letter ("otal"); the Customer box is grey,
     in the original it is white.
  4. Item Stock Details: original has an extra unlabeled box plus `Search`, `!` and `->` buttons and no batch/expiry columns
     for a non-batch item; SmartPOS has Search only. (Row height also differs; stock numbers are sample data.)
  5. F10 on an empty invoice: neither app shows a box (the posted key reaches neither). Not a gap, but not proven for a real F10.
- **Not checked:** printing, saving a sale, F3 Change Price field-by-field (shots captured, not compared), Hold/Pick Held, Express Pay,
  customer/price list, Settings dialogs in the original. The original showed an extra T00084 line the moment T00071 was added; I did not add it and cannot explain it.

### E-053  2026-12-17  Claude Code (Sonnet 5.5)  Merged SmartPOSv1-2026-12-17-settings.zip and smoke-tested on Windows
- **Goal:** merge the other agent's updated codebase (E-048..E-052) into this repo, then QA against the original.
- **Done:** three-way merge, base `3093525` (the zip's origin), ours HEAD `c491da0`, theirs the zip. Compared with line
  endings ignored (the zip is CRLF, many "differences" were noise, 116+ PNGs pixel-identical). Only 3 files changed on both
  sides: `Themes/Theme.xaml`, `Views/SetUpWindow.xaml`, `Views/SetUpWindow.xaml.cs`; the conflicts (Theme `LineHeight`,
  `TextFormattingMode`, `CreatePage` -> static `BuildPage`) were settled in favour of the zip, and our own page-dot
  `Binding` fix and UniformGrid nav in HEAD were kept. All other zip changes copied over: 13 new Views/Services files,
  `tools/settings-layout/`, 12 new/changed icons, gap lists, REVIEW.md, AGENTS.md. `AGENT_LOG.md` taken from the zip
  (it already contains HEAD's E-047 unchanged). Nothing committed.
- **Checked (verified):** `dotnet build` 0 errors, 0 warnings. SmartPOS launched; every Set-Up function on pages 1-4
  (52 pages) opened by UIA with no crash and no error box. Settings hub and Settings > Invoice (Page1) compared with
  `19_Settings_Deep/01_Invoice/0001`: layout, captions, defaults and colours match. Main billing screen unchanged vs
  AGENTS.md section 3. Test sale T00071 -> batch picker -> Pay Now opens with Round Off row, as in `05_Test_Sale_Workflow/0034`.
- **Not checked:** the live original (`HDPOSsmartV2.SA.exe`) was not started or driven. Other 47 Settings dialogs and
  grandchild dialogs, the 20 hidden Set-Up modules (not on default nav), Save & Print / printing, gift card, coupon,
  loyalty and round off in a saved sale, Pictorial Billing changes, Express Pay.
- **Found:** Invoice Settings: the caption "Ask For Email Template On Every Send Email to" is clipped; the original
  continues "Customer.". Our screenshots through `win.cs.txt` come out cropped at about 1480 px on this DPI (tool limit, not an app bug).

### E-052  2026-12-17  Claude (claude.ai project thread)  Settings dialogs rebuilt from the 19_Settings_Deep capture
- **Goal:** the user added the deep Settings capture (E-047, Cursor) and asked that every Settings interface and its
  logic match it exactly.
- **Done:** REVIEW.md F126 to F131. New generator `tools/settings-layout/` (`settings_gen.py`, `capture.py`,
  `classify.py`, `combos.json`, `overrides.json`, output report `keys.tsv`) writes `Views/SettingsLayouts.cs`
  (48 layouts: 16 form tiles and 32 child dialogs, captured coordinates, defaults, combo lists, enable rules, popups).
  New renderer `Views/SettingsForms.cs` (`SettingsFormWindow`, `SettingsData`). `SettingsDialogs.Open` sends the form
  tiles there; manager windows got the captured sizes; user field columns the captured widths; `AppSettings` defaults
  follow the capture. Reference-product names replaced by SmartPOS wording or live values. Gap list
  `reports/settings-gap-list.md` has a new deep-pass section; AGENTS.md describes the generator.
- **Checked:** the whole project **compiled** on Linux (same recipe as E-051): 0 errors, 0 warnings. The generator
  reports no unused override and no unmatched enable rule except two "..." buttons that sit inside gated pick boxes.
  **Not checked:** running anything (WPF cannot run on Linux); layouts by eye against the PNGs.
- **Left over:** see the deep-pass list in `reports/settings-gap-list.md` (InProgress / Complete tabs empty,
  grandchild dialogs not opened, font and folder dialogs replaced, most new settings change nothing yet). The old
  `SDialog` data in `SettingsDialogs.cs` and `AdditionalLicensesWindow` are now unused fallbacks. Nothing was
  committed or pushed.

### E-051 [renumbered at merge, was E-048]  2026-12-15 to 2026-12-17  Claude (claude.ai project thread)  Billing, dialogs, printing and UI review fixes
- **Goal:** the user asked to fix every gap in `reports/hdpos-coverage.md` and `reports/ui-review.md` so the screens
  match HDPOS exactly: missing pickers and dialogs, Save & Print, gift cards / coupons / loyalty / round off in billing,
  offers / price lists / location tax, the 37 tool strip catalogue buttons.
- **Done:** REVIEW.md F88 to F125. Message boxes restyled; unknown barcode box; crash handler; dialogs fit small
  screens; Sales Executive, Item Manager and Category Tree pickers; Pictorial Billing tool bar; Credit Card Transaction
  Detail; Manage Document Note; Denomination Calculator; location tax and price lists in billing; gift card payment and
  sales return gift card refund; round off on save; loyalty earning from settings, Redeem / Adjust Loyalty Points;
  Apply Coupon To Invoice; Receive Payment Manager and Invert Invoice Selection; `Views/DocumentPrint.cs` slips for
  receive payment, sales return, cash transfer, GRN, stock documents and payment vouchers; 30 tool strip catalogue
  buttons wired (`SetUpWindow.BuildPage` static, `PageHostWindow`). New icon `rp_invert` in `make_icons.py`.
  Merged E-047's pending notes (REVIEW F97 to F106, setup-hub gap notes, coverage hidden-module rows). Gap lists and
  `hdpos-coverage.md` updated.
- **Checked:** the whole project **compiled** on Linux (dotnet-sdk-8.0 8.0.134 from Ubuntu plus the
  Microsoft.NET.Sdk.WindowsDesktop folder from Microsoft's 8.0.428 package, `dotnet build -p:EnableWindowsTargeting=true`):
  0 errors, 0 warnings after every change. **Not checked:** running anything (WPF cannot run on Linux), printing,
  layouts by eye. All behaviour is unverified until built and opened on Windows.
- **Left over:** offers are not applied in billing (the reference keeps no discount rule on an offer); seven tool strip
  buttons still say "not built yet"; a held invoice drops an applied coupon; Expiry Warning (BM-5); slip layouts are our
  own. Nothing was committed or pushed.

### E-050 [renumbered at merge, was E-047]  2026-12-15  Claude (claude.ai project thread)  Set-Up hidden functions (20 placeholder pages)
- **Goal:** the user asked for every interface to match the HDPOS investigation; the 20 Set-Up functions hidden by
  default (Gift Cards, Coupons, Loyalty Points, Round Offs, Packages, Exchange Items, Finance Agencies, Penalties,
  Appointments, Dining Tables, Customer Receipts, Make Plans, Customer Items, Data Movement, Make & Break, Notes,
  Labels, CR Sessions, Wish Lists, Transfer Data) still opened the "not built yet" placeholder.
- **Done:** new `Services/StoreData.HiddenModules.cs` (tables, lazy sample rows, billing API for gift cards, coupons,
  loyalty, round off, exchange, CR sessions, penalties, make & break), `Views/HiddenModuleSpecs.cs` (one list page
  per function on TablePageView), `Views/HiddenModuleForms.cs` (Issue / Recharge Gift Card, loyalty forms,
  appointment, reserve table, start session, labels, manual make, shared `DocumentWindow` for item-line documents,
  `LoyaltySettingWindow`). One line in `SetUpWindow.xaml.cs` `CreatePage` routes the 20 ids. No new icons.
- **Reference:** HDPOS_Investigation has **no screenshot** of any of the 20 (hidden in V2), so every layout is
  inferred from the reference database fields and, for gift cards and loyalty, the vendor tutorials in `ref_text/`.
- **Checked:** Roslyn parse of the 4 files: 0 syntax errors; Roslyn type check of the project without WPF: no errors
  in the new code apart from missing WPF types (it caught a duplicate `FindRegister`, fixed). **Not checked:**
  build, run, XAML (no WindowsDesktop SDK here). All of it is **unverified** until built on Windows.
- **Left over / next:** REVIEW entries and gap notes are in `reports/pending-setup-modules-notes.md` for merging.
  Billing does not call the new API yet. Print tiles, Sell Package, Data Movement and Transfer Data actions say
  "not built yet".

### E-049 [renumbered at merge, was E-046]  2026-12-14  Claude (claude.ai project thread)  Pull of 3093525; HDPOS unchanged
- **Goal:** the user pushed new work to both repos and asked to get the latest.
- **Done:** backed up the working copy (`backups/SmartPOSv1-*-20261214-1710*`), reset to `origin/main` = `3093525`
  (E-043/E-044 by Cursor) and laid the 13 Dec docs back on top (REVIEW F85, `merge-report.md`, gap-list notes,
  `behaviour-map-gap-list.md`). Only clash: this file, where both sides had used E-043; the local one is now E-045.
  Added REVIEW F86, notes in four gap lists and a new top section in `reports/merge-report.md`.
- **Checked:** 116 + 136 PNGs flagged modified on the mount are pixel-identical to git (sync noise). HDPOS_Investigation
  `ls-remote` shows only `main` = `5fd7380` (13 Dec), so nothing new there. **Not checked:** compile, run (no .NET).
- **Left over / next:** Ctrl+F in Set-Up now always opens function search (E-043), so embedded pages that have their
  own Ctrl+F list search (Items, GRN, Estimates, RecordManagerView pages, Access Rights) no longer get it. Decide which
  the original does with a page open; see REVIEW F86.

### E-048 [renumbered at merge, was E-045]  2026-12-13  Claude (claude.ai project thread)  Pull of dcb8967 and HDPOS 5fd7380; behaviour-map gap list
- **Note:** written as E-043 on 13 Dec but never pushed; renumbered after upstream used E-043/E-044.
- **Goal:** the user updated both repos and asked to get the latest and merge with the local work.
- **Done:** backed up the local tree; found it identical to `SmartPOSv1-QA.zip`, which E-039 already merged, so the
  working copy became plain `dcb8967` (no code change). Read `HDPOS_Investigation/behaviour_map` (5fd7380) and wrote
  `reports/behaviour-map-gap-list.md` (BM-1 to BM-14, Set-Up deep tile table, Settings labels) plus notes in nine
  gap lists; `reports/merge-report.md`; REVIEW.md F85.
- **Checked:** file-by-file compare of local vs upstream (589 identical, 32 newer upstream, 0 local-only); gap items
  by reading code and text search only. **Not checked:** compile, run, look (no .NET SDK there).
- **Left over / next:** BM-1 (CSR F3 MRP message), BM-2/BM-3 (Add All focus and second press), then the missing
  Set-Up tile names in the gap list.

### E-047  2026-12-17  Cursor (Grok Build)  Deep capture of the original's Settings hub (19_Settings_Deep)
- **Goal:** user wants the Settings screens rebuilt exactly; first investigate every tile of the original and store it in
  `HDPOS_Investigation`. (Also: user asked me to discard the unpushed commit `e6b7ff9` "database foundation"; done with
  `git reset --hard origin/main`, recoverable via reflog. Working tree was clean before that.)
- **Done (investigation only, no app code changed):**
  - New tools in `tools/hdpos-audit/`: `remote.cs.txt` (read-only tab captions/rects and combo reads via `SendMessage` with
    remote buffers), `settings_deep_capture.ps1` (every tab of every tile: PNG, controls table with x/y/w/h, tick state read
    from pixels because the original's check boxes are owner-drawn, combo drop-down PNGs), `settings_children_capture.ps1`
    (child dialogs, one level), `settings_dependencies.ps1` (click each check / radio, diff enabled state, click back, Cancel).
  - Output: `F:\HDPOS_Files\HDPOS_Investigation\screenshots\19_Settings_Deep\` with `INDEX.md`, per tile folder `NN_<Tile>\`
    (`NOTES.md`, `controls.json`, `CHILD_DIALOGS.md`, `DEPENDENCIES.md`, PNGs). All 27 tiles done; 135 PNGs.
- **Checked:** **verified**: re-opened Invoice and General after the dependency pass and compared every control's text, enabled
  and tick state with the first capture: 0 differences (Cancel discards). Only window-targeted posted messages and PrintWindow
  were used; Apply / OK / Save / Delete / Sync / Reset / Import / Export were never clicked. HDPOS was minimised at the start; I
  restored and maximised it and left it on the Settings hub.
- **NOT checked:** grandchild dialogs, file/folder dialogs beyond Browse For Folder, Rearrange horizontal scroll state, tab order,
  tooltips, exact fonts/colours (read from PNGs), effect of Apply.
- **Gotchas:** original check boxes are `BUTTON` windows that report as `push` (owner-drawn); `BM_GETCHECK` is useless, use the
  blue-pixel test in the scripts. `Additional Licenses` has no Cancel; close it with `WM_SYSCOMMAND SC_CLOSE` (`[HD]::Sys(h,0xF060)`).
  A posted click on a tile's caption `STATIC` opens the tile (no double click needed). Combo item text is not readable with
  `CB_GETLBTEXT` (owner data), so the drop-down is screenshotted via `CB_SHOWDROPDOWN`.
- **Left over / next:** rebuild Settings pages in SmartPOS from these notes (Open work item 4); compare against `Views/SettingsDialogs.cs`.

### E-046  2026-12-15  Cursor (Composer / Grok Build)  Set-Up page dots show 1–4
- **Goal:** user shot — green/red page balls with no numbers.
- **Cause:** `SetUpPageDot` used `TemplateBinding Content` onto `TextBlock.Text`; int Content did not convert, so labels stayed blank.
- **Done:** bind with `{Binding Content, RelativeSource=TemplatedParent}`; set `Content = Number.ToString()` in `ShowNav`.
- **Checked:** build 0/0; crop `reports/wave_e_qa/setup_page_dots_crop.png` (**verified** numbers visible).

### E-045  2026-12-15  Cursor (Composer / Grok Build)  Fix Set-Up nav back to 2 columns
- **Goal:** user shot — side tiles in one column; previously two.
- **Cause:** E-043 replaced `ItemsControl`+`WrapPanel` with a direct `WrapPanel` that had `Margin=4` inside the 196px column. Available width fell under 196 (two × 98px tiles), so wrap became 1 column. An `ItemsControl` retry still failed because each item's `ContentPresenter` stretches to full line width.
- **Done:** `NavList` is a `UniformGrid Columns="2" Width="196"`; tiles still built in code with UIA names.
- **Checked:** `dotnet build` 0/0; shot `reports/wave_e_qa/setup_nav_2col_wide.png` shows Items|GRN, Manage Stock|Transfer Stock, … (**verified**).
- **Left over / next:** same as E-044 open work.

### E-044  2026-12-14  Cursor (Composer / Grok Build)  Finish E-043 leftovers: kasun switch, Estimate Convert, Reports/Barcode/Dash
- **Goal:** user asked to fix issues not done after E-043.
- **Done:**
  - `DetailFormWindow`: Automation Name = field Label (Login "User Name").
  - `EstimateManagerView.xaml`: Automation Names on toolbar tiles.
  - `RecordManagerView.AddTile`: Automation Name = toolTip.
  - Scripts: fixed `wave_e_switch_user.ps1` (temp .ps1, named Edit SetValue); `wave_e_estimate_convert.ps1`; `wave_e_reports_barcode_dash.ps1` (open Reports via Search to avoid UIA flood).
- **Checked:**
  - `dotnet build` → 0/0 (**verified**).
  - Switch User → Yes → set User Name `kasun` → Login (F8): header Login kasun, status "Switched user to kasun." Shot `switch_after_kasun.png` (**verified**).
  - Estimate Convert: Confirm Yes → Info OK; Total Records 2→1; leftover `SP-E00001`. Shots `estimate_convert_*.png`, `p3_estimates_after_convert.png` (**verified**). Did not open Sales Invoices to confirm the Credit invoice row.
  - Reports / Barcode Printing / DashBoard open + shots `p1_reports.png`, `p1_barcode.png`, `dashboard.png` (**verified** open). Report Run / print **not** clicked.
- **Left over / next:** pixel compare vs original; Settings field depth; SIM / Pay Now print; remaining Set-Up modules.
- **Gotcha:** outer PowerShell expands `$i` inside `"SET|$i|"` — write Invoke/SetValue scripts to a temp file. Open Reports via Search, not page-1 tile walk.

### E-043  2026-12-14  Cursor (Composer / Grok Build)  Post-QA2 Set-Up UIA nav + sample walk + Switch User + estimate seed
- **Goal:** continue after E-039/E-042: QA Set-Up pages, Settings Invoice, Switch User.
- **Done:**
  - Set-Up side tiles / page dots are real `Button`s in `WrapPanel`/`StackPanel` (`SetUpWindow`), not `ItemsControl` DataTemplates. After a manager page opens, UIA was dropping page dots and sibling tiles (only Search/Reorder/selected Items remained).
  - Page dots named `Set-Up Page n`; footer `Go Back To Main Screen`; search/reorder names; Settings hub `AutomationProperties.Name` on each tile.
  - Ctrl+F search of functions works with a page already open (was Welcome-only).
  - Seeded two `Store.Estimates` so `EstimateManagerView` is not empty (QA2 table seed did not fill this list).
  - Scripts: `tools/hdpos-audit/wave_e_setup_walk.ps1`, `wave_e_switch_user.ps1`. Shots in `reports/wave_e_qa/`.
- **Checked:**
  - `dotnet build` → 0/0 (**verified**).
  - Walk HIT: Items, Cheques (1 cheque), Credit Card Slips, Measuring Units (9 units), Daily Sales, Estimates (2 after seed), Settings, Invoice Settings Cancel, Graph. Go Back **verified**.
  - Switch User: Confirm? text + No; Yes → Login (Admin) → F8; status "Switched user to Admin" (**verified**). Typing kasun **not done** (script SetValue quoting).
  - Pixel compare vs HDPOS / investigation shots **not done**. Reports / Barcode / DashBoard **not opened**. Estimate Convert after seed **not clicked**.
- **Left over / next:** remaining Set-Up modules + Reports UIA; Switch User vs original login chrome; Settings field depth; Estimate Convert UIA.
- **Gotcha:** `ItemsControl` nav tiles vanish from UIA once Host has a DataGrid. Do not walk Reports first (huge button tree). `Open-Mod | Out-Null` swallows `Log` Write-Output; read the log file.

### E-042  2026-12-13  Claude Code (Sonnet 5.5)  Express Pay: Returnable Amount dialog restored after the QA2 merge
- **Bug:** after E-039 F5 saved at once. The QA2 side of the `ExpressPay` conflict had no `ExpressReturnable` call, so the
  Returnable Amount dialog (behaviour_map/24) was never shown. Found by pressing F5 on the merged build.
- **Fix:** `BillingViewModel.ExpressPay` asks `_dialogs.ExpressReturnable` before saving when mode is Cash and the new
  `AppSettings.ExpressReturnablePopup` (`inv.express_returnable_popup`, default True, Settings > Invoice) is on. Cancel / Esc keeps
  the invoice open. Status line now says received and change. `ExpressReturnableWindow.xaml` retuned to the reference shot
  (Number not bold, 150px boxes, row spacing, centred OK/Cancel, window 410 wide so the Ctrl+P arrow is not clipped).
- **Checked (SmartPOS only, window-targeted, built into the scratchpad because the user's own SmartPOS held `bin`):** F5 shows
  the dialog; 20 on a 46 total gives the Error box and the dialog stays; Esc closes it and keeps the invoice; 100 + F8 saves and
  shows "Received 100.00, change 45.00". `dotnet build` 0/0.
- **NOT checked:** pixel compare with the original's dialog; Ctrl+P; the Card mode and "ask mode" paths; the original's real
  behaviour when the popup setting is off. F5 now also opens the PDF "Save Print Output As" box because QA2 defaults
  `inv.express_print` to True and the default printer here is a PDF printer.

### E-039  2026-12-13  Claude Code (Sonnet 5.5)  Merge of SmartPOSv1-QA2.zip (Claude thread's Reports / Barcode / Set-Up 2-4 / Settings pass)
- **Goal:** merge the other agent's updated UI zip into this tree, then QA.
- **How:** 3-way merge, base = `SmartPOSv1-QA.zip` (E-010 merge point), theirs = `SmartPOSv1-QA2.zip`, ours = this tree.
  192 new/unchanged-by-us files copied in (Reports engine, Set-Up pages 2-4, `TablePageView`, `AppSettings`, charts,
  dashboard/about, ~150 new tiles, `reports/` gap lists). 11 files merged by `git merge-file` (CRLF normalised, BOM kept).
- **Conflicts resolved:** `SetUpWindow.xaml.cs` (QA2 routing + our `EstimateManagerView`; `OpenManagerWindow` now
  returns false when no window), `DialogService.ShowSetUp` (our `InitializingWindow.FlashAccess` kept, QA2 `PrintInvoice`
  kept), `BillingViewModel.PayNow` (our estimate branch kept, QA2 print/returnable body kept), `InvoiceDetailsWindow.Accept`
  and the SIM / GRN tiles (QA2 `ReportRunner.PrintInvoice` replaces our `InvoicePrint.ShowDialog`; SIM estimate/challan
  tiles now call `PrintEstimate_Click` / `PrintChallan_Click`).
- **Superseded by QA2 and removed (copies kept outside the repo, session scratchpad only):** our `BarcodePrintingView`,
  `ReportsManagerView`, `SettingsHubView`/`SettingsChildWindow`/`PosSettings`, `CreditCardSlipsView`, `MeasuringUnitsView`
  and `StoreData.Settings`. QA2's equivalents (`AppSettings`, `SettingsDialogs`, `SetUpPages2.cs`, `ReportManagerView`,
  `BarcodePrintingView` in `.cs`) are now live. **Lost with them:** E-038 Settings-child shells and Find-slip-free
  Credit Card Slips shell behaviour (QA2's pages replace them; not re-compared).
- **Build fixes needed after merge (name clashes):** `Path` ambiguity in `ReportEngine.cs`, `TableColumn` in
  `CashRegisterAmountWindow` / `InvoicePrint`, `AddTile` click made optional, two nullable warnings in `SetUpPages2.cs`.
- **Checked:** `dotnet build --no-incremental` -> 0 errors, 0 warnings (verified). App starts, main screen draws, Set-Up opens,
  Items page draws with pictures (UIA + PrintWindow, SmartPOS only).
- **NOT checked:** no screen compared against the live original or the screenshots yet. The UIA walk of the side tiles was
  unreliable (side buttons vanish from the UIA tree once a page is open; the access-check flash swallows invokes), so
  Reports, Barcode Printing, Settings, Dashboard, page 2-4 screens, Pay Now/Print, Estimates, Find-slip, Switch User are all
  **unverified after the merge**. Regression risk is highest where both agents touched the same area: `PayNow`, SIM print
  tiles, Set-Up routing, `Credit Card Slips`, `Measuring Units`, `Estimates`.

### E-041  2026-12-13  Claude (claude.ai project thread) [imported from SmartPOSv1-QA2.zip, was E-008]  Screen folders 17 to 21: Set-Up pages 2-4, Settings, DashBoard, About
- **Goal:** the user asked to build every screen of folders 17_SetUp_Page2, 18_SetUp_Page3, 19_Settings,
  20_SetUp_Page4 and 21_Dashboard_About to match the screenshots, working with the store data.
- **Done:** `AppSettings` (every setting, reference values as defaults) and billing wiring for ten of them; a
  declarative list page (`TablePageView` + `SetUpListSpecs`, 22 pages plus user-field and email pages); page 2
  screens (`SetUpPages2.cs`), page 3 and 4 screens and graphs (`SetUpPages34.cs`, `ChartControl.cs`); the Settings
  hub and dialogs as data (`SettingsDialogs.cs`); DashBoard and About Us (`DashboardAboutWindows.cs`); routing in
  `SetUpWindow`; 46 redrawn tiles (`make_icons.py setup2`). Details in REVIEW.md F74-F84 and the five new gap
  lists `reports/setup-page2-`, `setup-page3-`, `setup-page4-`, `settings-` and `dashboard-about-gap-list.md`.
- **Checked:** brackets balance in every new .cs file (string-aware script; two hits were `pack://` URLs); no
  duplicate type names (one found and removed: `NameRow`); every StoreData / Catalog member the new code calls
  exists; no BOM; tile pictures exist and were looked at. **Not checked:** compile, run, look. No .NET SDK here.
- **Left over / next:** Open work item 0d. Most settings are saved but have no effect yet; the settings gap list
  names the ten that act on billing.

### E-040  2026-12-13  Claude (claude.ai project thread) [imported from SmartPOSv1-QA2.zip, was E-007]  Screen folders 14 to 16: Reports, invoice layouts, Barcode Printing
- **Goal:** the user asked to build every screen of folders 14_Reports, 15_XML4_Invoice_Format_Test and
  16_Barcode_Printing to match the screenshots, working with the store data.
- **Done:** report and sticker models with a seeded catalog (27 groups, about 45 reports, 11 sticker designs);
  a layout engine that reads the reference's layout XML and draws pages; printing through WPF print queues;
  Report Manager, Report Navigator, Set Parameter Values, Print preview, result grid, Modify Report, layout
  designer and Layout Xml forms; Barcode Printing page and sticker sheet form with GRN / transfer / invoice / CSV
  imports; Set-Up routing; invoice printing from Sales Invoices, Invoice Details and Pay Now; Print Barcode Labels
  from GRN and Manage Stock; 27 redrawn tiles. Details in REVIEW.md F61-F73 and `reports/reports-gap-list.md`,
  `invoice-layout-gap-list.md`, `barcode-printing-gap-list.md`.
- **Checked:** XAML parses as XML; brackets balance in every .cs file (string-aware script); no duplicate type
  names; every static member the new code calls on the report classes exists; tile pictures exist and were
  looked at. **Not checked:** compile, run, look. No .NET SDK in that environment.
- **Left over / next:** Open work item 0c. The XML4 layout from the reference is not shipped (it holds a real
  shop's details). Query parts of Modify Report do not change rows. Purchase-order import, script reports,
  linked folders, Mail PDF and SMS are not built.

### E-038  2026-12-13  Cursor (Composer / Grok Build)  Wave D Settings children + Find-slip QA + Credit Card Slips shell
- **Goal:** continue UI-first: Settings children, then Wave B Find-slip with slips, then next Set-Up shell.
- **Done:**
  - Wave D already in tree: `Models/PosSettings.cs`, `Views/SettingsChildWindow.cs`, hub → child Apply/Cancel; Estimate convert in `EstimateManagerView`; card-slip seed intent in `StoreData`.
  - Fixed seed: `712345` / `798001` now always ensured (Card seed invoice filled `CardSlips` so `Count==0` never ran).
  - `CashTransferWindow.xaml`: `AutomationProperties.Name` on slip tool tiles (Find slip / select all / …).
  - `Views/CreditCardSlipsView.cs` + `SetUpWindow` case `credit_card_slips` — list slips across registers; Mark Received / matching = Information shells.
  - `Views/MeasuringUnitsView.cs` + `measuring_units` case — lists `ProductCatalog.Units`; Add/Modify/Delete = Information shells.
  - QA scripts: `tools/hdpos-audit/wave_d_settings_qa.ps1` (wait for Initializing + Set-Up title flip), `wave_b_findslip_qa.ps1`.
- **Checked:**
  - `dotnet build` → 0/0 (**verified**), including Measuring Units wire-up.
  - Wave D UIA: MAIN→Set-Up→page 3→Settings→Invoice Settings→Cancel; shot `reports/wave_bc_qa/06_invoice_settings.png` (**verified**).
  - Find-slip UIA: open Cash Transfer → Find slip → `712345` → row checked, Submitted Card Amount 450.00; shots `07_…` / `08_findslip_selected.png` (**verified**). Earlier false-green used generated slip `787109` only.
  - Credit Card Slips: Set-Up page 2 → title `Credit Card Slips`; shot `09_credit_card_slips.png` (**verified** open). Go Back UIA name miss (newline caption) — closed via process kill; not a product bug.
  - Measuring Units: build only — open/UIA **not done**.
- **Left over / next:** Switch User Yes→Login live compare; more page-2 shells (Cheques, …); Settings field parity vs HDPOS screenshots; Measuring Units open QA; do not claim Mark Received works.
- **Gotcha:** Set-Up HWND keeps same handle; Title flips `Set-Up` → module name when a page hosts. Wait out FlashAccess `Initializing` before UIA Invoke on main. Modal UIA Invoke still needs child PowerShell.

### E-037  2026-12-13  Cursor (Composer)  Fix taskbar app icon (PNG Window.Icon + multi-size ICO)
- **Goal:** User screenshot — taskbar logo tiny / padded / soft; fix properly and apply elsewhere suitable.
- **Done:**
  - Root cause: `Theme.xaml` `AppIcon` was `BitmapImage` on `Assets/app.ico` → WPF picks 16×16 → taskbar upscales.
  - `AppIcon` + `LogoImage` now load `Assets/logo.png` at 256 (`DecodePixelWidth=256`). Covers MainWindow,
    DialogWindow style (all dialogs / Set-Up title bar), PictorialBilling.
  - Regenerated full-bleed `Assets/logo.png` + multi-size `Assets/app.ico` (16/20/24/32/40/48/64/128/256) via
    new `app_mark` / `write_app_icons` and `python -I Assets/Toolbar/make_icons.py app`.
  - Documented in `AGENTS.md` §2 and Gotchas.
- **Checked:** `dotnet build` → **0/0** after killing locked `SmartPOSv1` (**verified**). Asset sizes verified with Pillow.
  Did **not** capture a live taskbar screenshot after relaunch (user must restart app to see it).
- **Left over / next:** User restart SmartPOS; if a pinned shortcut still shows old art, unpin/re-pin or clear
  icon cache. Header `logo_round.png` unchanged (round badge, not taskbar).

### E-036  2026-12-13  Cursor (Composer)  Wave C shells + Wave B/C QA
- **Goal:** User asked continue + QA. Wave C Reports/Barcode/Settings shells; QA Wave B empty paths vs live HDPOS + SmartPOS.
- **Done:**
  - `ReportsManagerView`, `BarcodePrintingView`, `SettingsHubView`; wired in `SetUpWindow`.
  - `AutomationProperties.Name` on Set-Up nav tiles + page dots.
  - QA: `tools/hdpos-audit/wave_bc_qa.ps1`, `wave_c_page3_qa.ps1`; artifacts `reports/wave_bc_qa/`.
- **Checked (verified):**
  - HDPOS empty F11 → Information `There is no invoice in progress.`; Switch User Confirm? body match → No.
  - SmartPOS empty F11 / Switch User Confirm+No match.
  - SmartPOS Set-Up: Reports (sample list), Barcode Printing (`Total Records : 0`), Settings (tile grid), Estimates (`Total Records : 0`).
  - `dotnet build` → **0/0**.
- **NOT checked:** F11 with lines / Pay Now Save Estimate; Switch User Yes→Login; Find-slip with card slips; pixel crop vs HDPOS Reports/Settings.
- **Left over / next:** Wave D Settings children; Estimate convert-to-invoice; Find-slip with slips.

### E-035  2026-12-13  Cursor (Composer)  Initializing loader = busy only (no text spam)
- **Goal:** User: stop cycling other status texts; loader only; smarter.
- **Done:** `InitializingWindow` rewritten — caption fixed `Initializing`, one `BusyKind` status (`Please wait...` or access-check line), no ProgressBar / RunSteps. Startup + Backup/Restore use `While` with static text. Set-Up access flash only on first open of a function (re-select instant).
- **Checked:** `dotnet build` → **0/0** (**verified**). UI not run.
- **Left over / next:** Visual timing QA vs original flash length.

### E-034  2026-12-13  Cursor (Composer)  HDPOS Initializing loader (startup / Set-Up / backup)
- **Goal:** Apply original "Initializing" busy dialog (blue caption, white body, no close) to SmartPOS startup, Set-Up access checks, and Backup (user screenshot + enhance).
- **Done:**
  - `Views/InitializingWindow.xaml` + `.cs`: Flash / FlashAccess / Run / RunSteps helpers; optional progress bar for backup steps.
  - Theme keys: `InitializingTitleBrush`, `InitializingBorderBrush`, `InitializingTitleTextBrush`.
  - `App.xaml` / `App.xaml.cs`: drop `StartupUri`; startup loader then `MainWindow.Show()`.
  - `DialogService.ShowSetUp`: FlashAccess `"Set-Up"` before hub.
  - `SetUpWindow.Open`: FlashAccess `"Set-Up - {caption}"` (Databases → `"Database Management"` to match screenshot).
  - Footer Backup / Restore: RunSteps with percent text, then existing Information boxes (still no real DB file).
- **Checked:** `dotnet build` → **0/0** (**verified**). Did **not** run the app UI; did **not** side-by-side screenshot crop vs original; did **not** drive live HDPOS.
- **Left over / next:** Visual QA of loader timing/colours; real backup file when DB lands; Wave C Set-Up placeholders.

### E-033  2026-12-13  Cursor (Composer)  Wave B: Estimates + Switch User + Find-slip
- **Goal:** Continue UI-first — Wave B Estimate manager, Switch User login, Cash Transfer Find-slip.
- **Done:**
  - `Models/SavedEstimate.cs` + `StoreData` `Estimates` / `SaveEstimate` / `DeleteEstimate` / `PeekEstimateNumber` (no stock/cash).
  - `EstimateManagerView` Set-Up page (0205 columns + View/Delete/Clone/Print/KOT shells); wired in `SetUpWindow`.
  - Billing F11 / Alt+F11 + Pay Now Save Estimate / Save & Print Estimate → `CommitEstimate` + optional `InvoicePrint.ShowEstimateDialog`.
  - Switch User: after Confirm → `DialogService.SwitchUserLogin` (`DetailFormWindow` user/password); updates mutable `LoginName`. Password checked only when employee has one (seeded users have none).
  - Cash Transfer Find-slip: approval-number prompt, select + scroll matching `CardSlip`.
- **Checked:** `dotnet build` → **0/0** (**verified**). Did **not** run app UI; did **not** compare live HDPOS Switch User / Estimate flows.
- **Left over / next:** Wave C Set-Up placeholders; visual re-QA; Estimate convert-to-invoice if needed.

### E-032  2026-12-13  Cursor (Composer)  Wave A: Items/GRN tile UI shells
- **Goal:** Continue UI-first Wave A — replace Items Manager + GRN Manager/Window `NotBuilt` tiles with dialog/report/file shells (no DB).
- **Done:**
  - `ItemManagerView.xaml`: Show Items As Tiles → `ShowAsTiles_Click` (other tiles already wired earlier in session).
  - `ItemManagerView.xaml.cs`: shells already present — BOM, scale, sort, upload items/pictures, item group, PR/PO history, label print, sales graph table, merge picker, variants/groups, customer prices, expiry report, tiles info.
  - `GrnManagerView.xaml` + `.cs`: Add GRN From Purchase Order / By Template → empty `PickerWindow` + info; Cancel leaves list focused.
  - `GrnWindow.xaml` + `.cs`: Print Barcode Labels (PrintDialog + FlowDocument), Calculator (`calc.exe`), Import Excel (`OpenFileDialog` + deferred parse), Set Expiry Dates (date prompt, UI-only note — `GrnLine` has no expiry field), Item Variants (`ListReportWindow` empty).
- **Checked:** `dotnet build` → **0 errors / 0 warnings** (**verified**). Did **not** run the app or compare screenshots to HDPOS; did **not** drive original.
- **Left over / next:** Wave A visual re-QA; Wave B (Estimate manager, Switch User, Cash Transfer Find-slip); or deeper GRN PO/template when user asks.

### E-031  2026-12-13  Cursor (Composer)  Wave A: CSR refund radios + charges
- **Goal:** Continue UI-first Wave A — Composite/New Sales Return refund modes + charges fields.
- **Done:** All six refund radios selectable when editable (StoreCredit / Cash / GiftCard / Cheque / Bank Transfer / Save Advance). Freight, Packing, Additional Tax editable; included in Grand Total. `SalesReturnRecord` stores charges; Save/Delete refund paths handle StoreCredit vs Advance vs Cash; GiftCard/Cheque/Bank recorded only. XAML `CompositeSalesReturnWindow.xaml` + `SalesReturnViewModel.cs` + `StoreData.cs`.
- **Note:** Live original often left GiftCard+ **DIS** (enable rules still U); UI-first enables them so modes are usable.
- **Checked:** `dotnet build` 0/0. SmartPOS CSR UI **not** driven this entry.
- **Left over / next:** Items/GRN tile stubs or Wave B Estimates.

### E-030  2026-12-13  Cursor (Composer)  Wave A: SIM Print/Edit/KOT/PDF shells
- **Goal:** Continue UI-first Wave A — Sales Invoice Manager stub tiles → real UI shells (no DB).
- **Done:**
  - Print Original / Estimate / Challan + Details F7/F8 → Windows `PrintDialog` + FlowDocument (`InvoicePrint.cs`).
  - Download Pdf → SaveFileDialog + plain-text stand-in file.
  - Export GRN tiles → CSV via `CsvExport` (empty → Error `Please select invoice to export item.`).
  - Show Invoice KOTs / Show All KOTs → `KotListWindow` empty grid (empty selection keeps Clone wording).
  - Change Customer → Customer Manager picker + `SavedInvoice.SetCustomer`.
  - Clear Old Shopping Cart → Confirm then "no entries".
  - Edit → opens Invoice Details shell (full load-to-billing later).
- **Checked:** `dotnet build` 0/0. Live SIM row-selected Print/Edit on original **not** completed (probe hung; killed). SmartPOS UI of new tiles **not** driven.
- **Left over / next:** CSR polish / Items-GRN tiles / Wave B Estimates.

### E-029  2026-12-13  Cursor (Composer)  Wave A: Pay Now / RP payment tab UI
- **Goal:** Start UI-first Wave A — finish missing Pay Now / Receive Payment tab bodies (no DB).
- **Original (**verified** via hdpos-audit):** Pay Now Sales Return = read-only `Amount Received : 0.00`; Exchange = `Amount Received :` + `Select Exchanges` → Information `There is no Exchange.`; RP Exchange = `Exchange Amount :` + Select Exchanges; RP last tab = **Financial Account** (not Finance Agency) with `Amount :` + Ctrl+P + `Select Financial Account :` + `...`. Shots under `behaviour_map/_parity_qa_2026-12-13/pay_*` and `rp_*`. Cancelled test invoice after probe.
- **Done:** `PaymentTabs.xaml(.cs)`, `PaymentDetailViewModel.cs`, `ReceivePaymentViewModel.cs` — tab UIs + Bank Branch/Account pickers (sample) + Financial Account picker; Select Exchanges matches empty message.
- **Checked:** `dotnet build` 0/0. SmartPOS UI of new tabs **not** driven this entry.
- **Left over / next:** Wave A continue (SIM shells / other built-screen chrome) or user pick.

### E-028  2026-12-13  Cursor (Composer)  Phase 0 + UI-first plan (no DB)
- **Goal:** Phase 0 smoke; user said no database yet — finish all UI/UX like original first; ask for UI plan before building.
- **Done:** No SmartPOS/HDPOS process found. `dotnet clean` + `dotnet build` → 0/0 (**verified**). Strategy + UI Wave A–E plan delivered in chat. No feature code.
- **Checked:** Build only. Did **not** launch app or drive UI this entry.
- **Left over / next:** User picks Wave A start (re-QA 01–08) or jump to first placeholder screen (Reports / Estimates / Settings hub).

### E-027  2026-12-13  Cursor (Composer)  Deep missing-parts report from HDPOS_Investigation
- **Goal:** User asked to analyse `F:\HDPOS_Files\HDPOS_Investigation` deeply and report what SmartPOS still must implement.
- **Done:** Read investigation tree (workflow report, screenshots 01–21, `button_audit/`, `behaviour_map/` 09–25 + Set-Up deep 58 + settings 27),
  SmartPOS `SetUpWindow.CreatePage` / `OpenExisting` / gap lists / AGENT_LOG / `ReportNotBuilt` sites. No code changes.
- **Checked:** File inventory and cross-map only (**unverified** against running apps this entry).
- **Verdict (summary):** Investigation maps billing toolbar 09–25 as CLOSED+DEEP; SmartPOS still missing foundation (DB, print),
  ~59/78 Set-Up modules as placeholders, Settings hub UI, and many tile-level stubs inside "built" screens (SIM print/edit,
  Estimates, Reports, Barcode Printing, payment Exchange/Finance, email/SMS). Full priority report delivered in chat.
- **Left over / next:** Pick a priority band and implement; or save report to `reports/` if user wants a file.

### E-026  2026-12-13  Cursor (Composer)  Wave 3 Settings children Cancel-only
- **Goal:** Wave 3 of 15–25 plan — deepen Settings 27 children Cancel-only; light parity on built overlaps only.
- **Original (**verified**):** Opened all 27 Settings tiles; inventory + Cancel/Close/Esc. Titles include Invoice Settings,
  Printer Setting, Currency Setting, Technical/General Settings, Date Format Setting, Backup Setting,
  Email Setting Manager, Weighing Scale Setting, Code Format, Manage * User Field family, Setup Button Reorder Manager,
  Cloud sync dialog, Pole Display / User Interface / Online Shop / FA Settings, Category Tree Manager,
  Send Sms Setting, Additional Licenses, Manage TimeToken User Field. Apply **never** clicked.
  Artifacts: `behaviour_map/25_Set_Up/deep/settings/` (+ README index). Tools: `wave3_settings_children.ps1`
  (hub must already be Settings; real mouse_event for tiles; child-job BM_CLICK for Go Back).
- **SmartPOS:** no new Settings dialogs (deferred). Gap table: Reorder → `SetupReorderWindow`; Category Tree →
  `CategoryManagerWindow`; rest stay placeholder.
- **Checked:** live opens for 0–26 (**verified** titles in log). SmartPOS build not re-run (no code).
- **NOT checked:** Apply inside any child; MSAA check/tab Kind often 0 (use STATIC/BTN + shots).
- **Gotchas:** `HD::Click(..., true)` and some `Get-HdKids` after open can hang the shell; use child-job /
  Computer Use Esc / Close. Posted Mouse misses Set-Up icons — mouse_event required.
- **Left over / next:** QA F33–F60; SIM selected-row deepen; SmartPOS UI QA of E-025 Express/Pictorial.

### E-025  2026-12-13  Cursor (Composer)  Wave 2 Pictorial / Switch User / Express Returnable
- **Goal:** Wave 2 of 15–25 plan after user "continue".
- **Done:**
  - Pictorial: Customer / `...` → `PickCustomerCommand`; Pay Now → `PayNowCommand`; Estimate tiles → `EstimateCommand`
    ([PictorialBillingWindow.xaml](Views/PictorialBillingWindow.xaml)).
  - Switch User: Confirm already matched; `DialogService.Confirm` now defaults to **No**; Yes still `ReportNotBuilt` login.
  - Express Pay: pre-save `ExpressReturnableWindow` (Number, before-roundoff, roundoff 0, Final Total, editable Received,
    Ctrl+P fill, Returnable Balance); Error if Received &lt; Final; Cancel skips save; OK saves cash with no Confirm
    ([ExpressReturnableWindow.xaml(.cs)](Views/ExpressReturnableWindow.xaml), DialogService, BillingViewModel).
  - Maps 21, 22, 24 DEEP + INDEX.
- **Checked:** `dotnet build` 0/0 (**verified**). No live original re-probe (with-item save already documented; no new DB write).
  SmartPOS UI of new Returnable / Pictorial buttons **not** driven this entry.
- **NOT checked:** Received &gt; Final change path in UI; print-on-express; Switch User login; Pictorial SE lookup.
- **Left over / next:** Wave 3 (Set-Up Settings children Cancel-only).

### E-024  2026-12-13  Cursor (Composer)  Wave 1 parity 15–20 + 23/24 empty
- **Goal:** Execute Wave 1 of 15–25 plan: deepen maps + Phase-B safe gaps (no Express with-item, no Set-Up Settings).
- **Original (**verified** via `tools/hdpos-audit/wave1_keys.ps1`):** F3 empty → `There is no item to Change the Price.`;
  F5 → `Invoice amount is zero.`; F8 → `Invoice Quantity is zero.`; F11 → `There is no invoice in progress.`;
  Change Business Location opens + Esc; Purchase/Spot/Cancel Spot tiles **DIS** on empty; Receive Payment Save →
  Information `Please Select 'Customer'.` Shots: 15/202, 17/201.
- **Done in SmartPOS:** Spot add/cancel refusals use `Notify` Information ([BillingViewModel.cs](ViewModels/BillingViewModel.cs));
  Receive Payment: Save modal `Please Select 'Customer'.`, Pick Message → Manage Document Note, empty-grid View/Select/Unselect
  Information strings ([ReceivePaymentViewModel.cs](ViewModels/ReceivePaymentViewModel.cs), window XAML/CS). `DialogService.PickName`
  optional `emptySelectionMessage`. Maps 15–20, 23, 24(empty) DEEP + INDEX.
- **Checked:** `dotnet build` 0/0. Original key/tile probes above. SmartPOS UI run of RP Pick Message **not** re-driven this
  entry (build only). Stopped hung `wave1_deep.ps1` (hd.ps1 cold-load hang); used `wave1_keys.ps1` instead.
- **NOT checked:** Spot with line → Cancel Spot enable; Express Pay Returnable Amount; Change Location with invoice in progress;
  RP Invert tile; RP Save with customer.
- **Left over / next:** Wave 2 (Pictorial, Switch User, Express with lines); Wave 3 (Set-Up Settings children).

### E-023  2026-12-13  Cursor (Composer)  Parity 11–14 Phase B (maps DEEP + safe gaps)
- **Goal:** Phased parity for behaviour_map 11–14: deepen original maps, implement safe non-module gaps only
  (no Print/Email/KOT/PDF/Export GRN). Original probes validation-only (2.A).
- **Original (**verified**):** 12 Esc/Cancel + Register `...` → Manage Cash Register Cancel; 13/14 `!` → Advanced Search
  Cancel; Esc closes managers. Invoice-in-progress on Change Register **U** (barcode edit not reached). Empty-selection
  tile strings reused from first-pass 13 probes. Shots under each folder `screenshots/200+` and `deep_probes.txt`.
- **Done in SmartPOS:**
  - 11: Bank Branch / Bank Account pickers; Manage Document Note Pick Message (`PickerWindow` empty-OK message);
    Find-slip + printing remain stubs. Files: `CashTransferWindow.xaml(.cs)`, `PickerWindow.cs`.
  - 12: Register `...` opens `CashRegisterManagerWindow` picker (was cycle-next). `ChangeRegisterWindow.xaml.cs`.
  - 13/14: `AdvancedSearchWindow.cs`; `!` opens it; empty-selection Information/Error messages; tiles stay enabled.
    `SalesInvoiceManagerWindow` / `SalesReturnManagerWindow`.
  - Maps: 11 gap table; 12–14 README/controls/flows + INDEX → **DEEP**.
- **Checked:** `dotnet build` 0/0. SmartPOS UIA: Change Register → Manage CR (**verified** shots
  `behaviour_map/_parity_qa_2026-12-13/12_*.png`). Computer Use: SRM Advanced Search opens (**verified**); Cash Transfer
  window opens; Pick Message click **not** confirmed on screen. SIM Advanced Search same window class (not separately
  clicked). Stopped SmartPOS/HDPOS processes started this session.
- **NOT checked:** Bank path Save; OK on Change Register; SIM empty-filter tile messages live; Cash Transfer Empty-mode
  Manage CR control; column-scoped Advanced Search filtering (UI only applies search text).
- **Left over / next:** Receive Payment / Express Pay parity; SIM Print/Edit/KOT; Cash Transfer Find-slip + print;
  SIM row-selected deep probes.

### E-022  2026-12-13  Claude Code (Sonnet 5.5)  Current Cash Register Amount: Print built, layout re-measured
- **Goal:** User asked to finish the missing parts of `behaviour_map/10_Current_Cash_Register_Amount` by comparing with the original.
  Only Print (F5) was missing ("not built yet"). User approved one click on Print in the live original.
- **Original, live (**verified**):** Print (F5) opens the standard Windows print dialog titled "HDPOSsmartV2.SA - Print" (no preview:
  "This app doesn't support print preview"; printer list, orientation, print to file, pages). Cancel returns to the dialog, which stays
  open and enabled. F5 on the dialog does the same. Esc closes the dialog. Shots: `behaviour_map/10_.../screenshots/200..203_*.png`.
  Closed the print dialog with Cancel. Never pressed its Print button, so **what the original prints is unknown** (no preview).
- **Done in SmartPOS:** `CashRegisterAmountWindow.xaml.cs`: Print (button and F5) opens a WPF `PrintDialog` and prints a plain
  table of the dialog's own lines; the window stays open afterwards (was: closed and said "not built yet"). `DialogService.
  ShowCashRegisterAmount` now returns void; `BillingViewModel.ShowCashRegisterAmount` no longer calls `ReportNotBuilt`.
  `CashRegisterAmountWindow.xaml`: width 455, label/value columns, row pitch 29/26/30/27/29, font 11.3, footer 24px buttons,
  Total gap re-measured from `200_parity_open.png`.
- **Checked:** `dotnet build` 0 errors / 0 warnings. Fresh SmartPOS, UIA invoke on the tile, `PrintWindow` shot compared with the
  original shot: layout matches within a few px. Posted F5 opened "SmartPOSv1 - Print"; Cancel left the dialog open; Esc closed it (needs the
  dialog focused, posted keys do nothing without focus). Stopped the SmartPOS and HDPOS processes I started.
- **NOT checked:** the printed page itself (layout is my own, the original's is unknown); an actual print to a device; sub-pixel layout
  (title bar height differs, 268 vs 255 outer, from `DialogBase` chrome, not changed); multi-register values after Change Cash Register.
- **Left over:** if the user prints from the original once (Microsoft Print to PDF) the page layout can be copied.

### E-021  2026-12-13  Claude Code (Sonnet 5.5)  Fix the five small CSR gaps from E-020
- **Done:** (1) Reference Number stays blank after an invoice is picked (`SalesReturnViewModel.SelectInvoice`). (2) Warehouse box
  white, still picker-only (`CompositeSalesReturnWindow.xaml`). (3) Change Item Quantity label has no `*`
  (`DialogService.ChangeItemQuantity`; empty/zero still refused by its validator). (4) By Item Name grid header row 44px
  (`SelectItemByNameWindow`). (5) Sales Executive lock is sticky: once an invoice is picked it stays greyed after Allow
  (`_executiveLocked`; only the one live observation backs this, not whether untick re-enables it in the original).
- **Checked:** `dotnet build` 0/0 to a scratch `OutDir`. UIA run on a fresh scratch SmartPOS: Reference blank, Sales Executive
  disabled after Allow, Warehouse white, By Name headers fully visible (screenshots). The F2 label was **not** re-opened.
- **Not done:** E-020 gaps 6 (status line), 7 (Select Item columns), 8 (customer fill, needs a seeded customer invoice).

### E-020  2026-12-13  Claude Code (Sonnet 5.5)  Ran the E-019 CSR flows in SmartPOS and compared with the original
- **Method:** launched my own scratch build (`OutDir` in the session scratchpad, not the user's exe) and drove only that
  process with UI Automation (InvokePattern/ValuePattern/TogglePattern, PrintWindow). Stopped it after. Seeded invoices
  `SP-I00011` (2 lines, no customer) and `SP-I00006` were used; nothing was saved.
- **Matches the original (verified in SmartPOS):** initial enable state; Invoice Manager OK loads the invoice and enables
  Select Item; Add All = 2 lines, totals 421.00, second Add All silent; F2 → `Change Item Quantity`, `Cannot Return more than
  "2" quantity.`, dialog stays open; F3 above sold price → `Item 'Price' cannot be more than selected Item 'Price'.`, dialog
  stays open; Allow ticked with lines clears grid/invoice and unlocks Select Item; Select Item OK adds 1 unit at catalog price;
  By Item Name lists invoices (Total Records : 2), OK loads invoice + adds 1 unit; Cancel with lines → Confirm Exit, Yes closes.
- **Gaps found (not fixed):** (1) Reference Number is filled with the invoice number; the original leaves it blank.
  (2) Warehouse box is grey in SmartPOS, white in the original. (3) Customer/Email/Mobile were empty because the seeded invoice
  has no customer; fill from a customer invoice **not tested**. (4) `Quantity : *` label in Change Item Quantity; original has no
  star. (5) By Name grid header row is too short, titles clip. (6) Sales Executive stays editable after Allow; original stays grey.
  (7) Status text line at bottom-left (not in original). (8) Select Item list is the plain picker, not the original's columns.
- **Not tested:** original Sales Executive fill (SmartPOS invoice has none), Accept paths, Accept & Print, expiry Warning,
  keyboard F-keys (UIA invoked buttons only), Edit Document dialog, Customer/Warehouse/Employee pickers.

### E-019  2026-12-13  Claude Code (Sonnet 5.5)  CSR parity pass against the LIVE original
- **Goal:** User asked for a full comparison of Composite Sales Return with the original (code vs map, plus the live app).
- **Live original, probed through `tools/hdpos-audit/` posted input** (details in
  `behaviour_map/09_Composite_Sales_Return/live_pass_2026-12-13.md`). Nothing saved; every dialog cancelled; CSR left via Confirm Exit - Yes.
  I restored/maximised the HDPOS main window (`WM_SYSCOMMAND` restore + maximise), so its size may differ from before.
- **Fixed in SmartPOS (from what the live app did):**
  - Picking an invoice now fills **Sales Executive** from it and greys the box + `...` (`CanEditSalesExecutive`).
  - Ticking **Allow to Return Without Invoice** with an invoice loaded drops the invoice, Invoice/Ref text and Customer (email, mobile, executive stay). Before, `_invoice` stayed set, so items still came from the invoice.
  - **F2** without batches opens **Change Item Quantity** (`DialogService.ChangeItemQuantity`, a `DetailFormWindow`), Code/Name/Quantity, Change (F8)/Cancel. Batch items keep Enter Batch Quantity. Too much shows Information `Cannot Return more than "N" quantity.` and the dialog stays open (new `DetailFormWindow.InfoTitle`).
  - **F3** above the sold price shows Information `Item 'Price' cannot be more than selected Item 'Price'.` inside the dialog (new `maxPrice` on `ChangePriceWindow`/`DialogService.ChangePrice`); before it closed first and used a different text.
  - **Select Item By Name** now has the real columns (Inv Number, Invoice Status, Payment Status, Delivery Status, Total Item Qty, Grand Total, Invoice Date, Employee Login, Customer Name), footer `Total Records : N`, plain OK/Cancel, and OK adds one line of the picked item to the grid (`PickInvoiceByItem` returns invoice + item).
- **Checked:** `dotnet build` 0 errors / 0 warnings (**verified**, scratch `OutDir`; the running SmartPOSv1.exe locks `bin\`).
  Parity decisions come from live observation. **Not run:** the rebuilt SmartPOS was never opened, so none of these changes was exercised or compared visually.
- **Already matched (read in code, not re-run in SmartPOS):** Add All twice (SmartPOS rebuilds the same lines, no message when something is left), View Sales Invoice with and without invoice, dirty-gated Confirm Exit text, Select Item OK adds one unit at the catalog price.
- **Not checked / differs:** Select Item list is still the plain `PickerWindow` (original: Is Gift Card, Has Label... columns, Next Page, `Showing "21" Records`). Delivery Status text for undelivered ("Not Delivered") is a guess. Empty-OK message in By Item Name is ours. Sales Executive stays greyed after Allow in the original, ungreyed here. After Select Item OK the original focuses Search Code; not copied. Expiry Warning on Add All, Accept with lines, Accept & Print, Send Email/SMS: not probed (live database / print).

### E-018  2026-12-13  Claude Code (Sonnet 5.5)  CSR: Select Item By Name + Select Item pickers
- **Goal:** Finish the CSR parts E-017 left over ("By Item Name still opened the invoice picker"), from `behaviour_map/09_Composite_Sales_Return` (`069_by_item_name.png`, `110_select_item.png`, `button_audit/.../Select_Item_By_Name.md`).
- **Done:**
  - **By Item Name** now opens a new `Views/SelectItemByNameWindow.cs` (Barcode, Item Name `...`, SearchCode `...`,
    "Show Sales Invoice List Made In Last [100] days", "Sales Invoice List :" grid, OK / Cancel). Pick an item, the grid lists
    saved, non-canceled invoices of the last N days that contain it; OK loads the chosen invoice as the CSR source invoice.
    Wired as `PickInvoiceByItemCommand` -> `DialogService.PickInvoiceByItem`.
  - **Item Name / Search Code `...`** now open **Select Item** (`PickItemCommand` -> `DialogService.PickItem`, a `PickerWindow`
    with Name / Barcode / Search Code), then add the line. Invoice mode lists the invoice's items only; Allow-without-invoice lists the catalog.
  - `PickerWindow` got an optional `searchOf` argument so Search matches name + barcode + search code (before: code only).
- **Checked:** `dotnet build` 0 errors / 0 warnings (**verified**, built to a scratch `OutDir` because the user's running
  SmartPOSv1.exe (pid 30212) locked `bin\`; I did not stop it, so `bin\` still holds the old build).
  **Not run:** the new dialogs were never opened, and no visual compare against 069/110 was done.
- **Not checked / guessed:** the original's populated "Sales Invoice List" columns and what OK does with it were never probed
  (only the empty dialog is in the map), so the columns (Invoice Number, Date, Customer, Item Qty, Total) and the empty-OK text
  "Please select an invoice." are ours. Select Item in the original also has `!` (Advanced Search), `->` (Excel export),
  Next Page, "Showing N Records" and an "Is Gift Card / Has Label" grid: not built (SmartPOS uses the plain `PickerWindow`).
- **Left over:** probe the original's By Item Name with a populated list (needs user OK, live DB); Send Email / Send SMS (View mode) still "not built yet";
  Accept & Print; live visual QA of the two new dialogs.

### E-017  2026-12-13  Cursor (Composer / Grok Build)  CSR toolbar: real HDPOS tax tiles + lookups
- **Goal:** User hit "Item Discount is not built yet"; wants functions working; compare original.
- **Done:** Live HDPOS CSR toolbar = **Edit Sales Return Tax** + **Change Sales Return Tax** (not Item/Return Discount).
  - Replaced CSR toolbar tiles; wired Edit → Tax Definition / Information `Please select the Item…`;
    Change → Tax Manager (browse or pick+apply to line).
  - Warehouse / Sales Executive / Pick Message → real pickers (`DialogService.PickName` / ShowTaxManager).
  - Send Email/SMS still NotBuilt (HDPOS SMS DIS; email not probed to send).
- **Checked:** `dotnet build` 0/0 after killing locked SmartPOSv1.exe (**verified**). Live SmartPOS UI **not** re-run after rebuild.
- **Left over:** Select Item By Name (still invoice picker); By Item Name path; Accept&Print; email/SMS send.

### E-016  2026-12-13  Cursor (Composer / Grok Build)  Apply 11 Cash Transfer behaviour to SmartPOS
- **Goal:** Apply behaviour_map 11 deep findings to SmartPOS.
- **Done:**
  - `CashTransferWindow.xaml(.cs)`: empty Save → Information `Please specify 'Adjustment Cash Register'.`;
    Number/Date → Edit Document Number And Date; Select Denomination → new dialog; mode gates
    To-register vs bank lookups; Pick Message → `Please select note.`; refusals use Information modals.
  - New `CurrencyDenominationsWindow.cs` (notes/coins, Clear / OK / Cancel).
  - Esc/Cancel still no Confirm (IsCancel).
- **Checked:** `dotnet build` 0/0 (**verified**). Live UI **not** run.
- **Left over / next:** Select Bank Branch / Manage Cash Register / Manage Document Note real pickers;
  next toolbar parity (12+) or Receive Payment.
- **Not done:** Persist path already existed; bank transfer save still blocked (to-register required).

### E-015  2026-12-13  Cursor (Composer / Grok Build)  Apply 10 CR Amount behaviour to SmartPOS
- **Goal:** Apply behaviour_map 10 deep findings to SmartPOS.
- **Done:** `CashRegisterAmountWindow.xaml(.cs)`:
  - Labels verbatim (`Business Location:`, `with amount:`, spaces on other captions).
  - Close left of Print (F5); Esc via IsCancel Close.
  - F8 no-op (was wrongly closing).
  - Total footer = cash + cheques + cards + food coupon (explicit sum).
  - `CashRegisterInfo.Total` already matched; Print still returns true → Billing "not built yet".
- **Checked:** `dotnet build` 0/0 (**verified**). Live UI **not** run.
- **Left over / next:** Apply **11 Cash Transfer** parity.

### E-014  2026-12-13  Cursor (Composer / Grok Build)  Apply 09 CSR behaviour map to SmartPOS
- **Goal:** User asked to apply investigated behaviour starting from 09 (not docs-only).
- **Done:** Parity against `behaviour_map/09_Composite_Sales_Return` deep notes:
  - Empty Accept (F8) → Information `Please Select at least one item` (modal).
  - Dirty-gated Cancel/Esc → Confirm Exit exact wording; empty closes immediate.
  - Remove Item → Confirm Delete `Are you sure, you want to remove "…" from list?` (No default).
  - F2/F3/F4 empty grid → silent no-op; View Sales Invoice without invoice → silent.
  - Sales Tax Detail enabled only with lines; no selection → Information tax message.
  - SR# / Date links → new `EditDocumentNumberDateWindow` (Change Number/Date unlock OK).
  - Send SMS disabled on Composite; NotBuilt / Print refusals → Information modal.
  - Files: `SalesReturnViewModel.cs`, `CompositeSalesReturnWindow.xaml(.cs)`,
    `EditDocumentNumberDateWindow.cs`, `DialogService.cs`.
- **Checked:** `dotnet build` 0 errors / 0 warnings (**verified**). Live SmartPOS UI run **not** done.
- **Left over / next:** Apply 10 + 11 the same way; CSR visual toolbar tiles (Edit/Change Sales
  Return Tax vs Item/Return Discount) still differ from HDPOS; By Item Name still opens invoice picker.
- **Not done:** Accept&Print path, GiftCard enablement, expiry Warning on Add All, warehouse/exec pickers.

### E-013  2026-12-12  Cursor (Composer / Grok Build)  Deepen behaviour_map 11 Cash Transfer
- **Goal:** Deepen `11_Cash_Register_Transfer_Document` like 09–10.
- **Done:** Live deep pass. Updated `behaviour_map/11_Cash_Register_Transfer_Document/` + `INDEX.md`.
  - Number/Date → Edit Document Number And Date.
  - Select Denomination → **Currency Denominations** (Cancel).
  - Save (F8) no dest → Information `Please specify 'Adjustment Cash Register'.`
  - Esc + Cancel → main, no Confirm.
  - Empty mode extra `...` → **Manage Cash Register**.
  - To Bank `...` → **Select Bank Branch**.
  - Help `?` no dialog. Select All stay-on-window.
  - Bank Account unlock after branch OK **not** fully verified (OK skipped).
- **Checked:** live HDPOS (**verified**). Save/Print with persist **not** clicked. SmartPOS parity **not** checked.
- **Left over / next:** entry 12 deepen, or parity passes.
- **Gotchas:** some child Cancel paths can hang the probe script — kill PS and mouse-Cancel; prefer timed jobs.

### E-012  2026-12-12  Cursor (Composer / Grok Build)  Deepen behaviour_map 10 CR Amount
- **Goal:** Deepen `10_Current_Cash_Register_Amount` like E-011 did for 09.
- **Done:** Live deep pass. Updated `behaviour_map/10_Current_Cash_Register_Amount/` (`README.md`,
  `controls.md`, `flows.md`, `deep_probes.txt`, shots `100`–`105`) and `INDEX.md`.
  - Modal: main disabled while open (**verified**).
  - **Esc closes** (corrects first CLOSED note).
  - Close (mouse) closes.
  - Total = cash + cheques + cards + food coupon (**verified** arith).
  - Labels verbatim (spaces before `:` on several captions).
  - Print (F5) still **not** clicked.
- **Checked:** live HDPOS (**verified**). Print path **not** tested. SmartPOS parity **not** checked.
- **Left over / next:** entry 11 deepen, or CSR/CR Amount SmartPOS parity.

### E-011  2026-12-12  Cursor (Composer / Grok Build)  Deepen behaviour_map 09 CSR
- **Goal:** Continue behaviour map from `09_Composite_Sales_Return` using prior session method; intelligently
  deepen (09–25 already CLOSED — do not remake 10–25).
- **Done:** Live deep pass on HDPOS CSR. Updated `behaviour_map/09_Composite_Sales_Return/` (`README.md`,
  `controls.md`, `flows.md`, `deep_probes.txt`, shots `100`–`118`) and `INDEX.md`.
  - SR# / Date → **Edit Document Number And Date** (Change Number/Date unlock OK; Cancel only).
  - Empty Accept (F8) → Information `Please Select at least one item`.
  - Empty Cancel → main direct; dirty Cancel → Confirm Exit (corrects first CLOSED note).
  - Invoice `...` and Ref `...` both → Sales Invoice Manager.
  - Empty View Sales Invoice → silent no-op (button can stay enabled).
  - GiftCard/Cheque/Bank/Advance + Freight/Packing/SMS still DIS with lines.
- **Checked:** live HDPOS via `tools/hdpos-audit/` (**verified**). Accept-with-lines / Accept&Print / Send
  email / doc-edit OK **not** clicked. SmartPOS CSR parity **not** checked.
- **Left over / next:** CSR SmartPOS parity against these notes; or Settings children / next deepen target.
- **Gotchas:** maximize before tile click; CSR Cancel dirty-gated.

### E-010  2026-12-12  Cursor (Composer / Grok Build)  Merge SmartPOSv1-QA.zip + empty-invoice QA
- **Goal:** intelligently merge `F:\work\SaaS\SmartPOSv1\Claude_repos\SmartPOSv1-QA.zip` into this project;
  QA empty-invoice messages and Set-Up against live HDPOS.
- **Done:**
  - Extracted ZIP; took ZIP UI (Set-Up / Items / GRN / Stock / Customers / …), Theme, BillingViewModel,
    MainWindow `SetUpCommand`, reports, assets. Kept project-only `tools/hdpos-audit/behaviour_*.ps1`,
    `setup_*.ps1`, and AGENT_LOG E-007–E-009 history.
  - Removed obsolete XAML `CustomerManagerWindow` / `BusinessLocationManagerWindow` (replaced by code-built
    `CustomerManagerView` / `BusinessLocationManagerView`).
  - Build fixes: `MakePaymentsView` advance parse (`TextBlock` vs `TextBox`); nullable `_imageColumn` /
    `_showAll` init to silence CS8602.
  - Backup of pre-merge hot files: `F:\work\SaaS\SmartPOSv1\Claude_repos\_pre_merge_backup_20261212-221256\`.
  - Parity script `tools/hdpos-audit/parity_empty_qa.ps1`; summary `reports/parity_empty_qa/SUMMARY.md`.
- **Checked (verified):**
  - `dotnet build` → 0 errors, 0 warnings (after clean rebuild).
  - Live HDPOS empty bill: F3/F5/F8/F11 Information messages match SmartPOS verbatim.
  - SmartPOS Set-Up opens (UIA Invoke after clean restart); screenshot `reports/parity_empty_qa/sp_Set_Up.png`.
  - HDPOS Set-Up opens and Go Back works.
- **Not checked:** REVIEW F33–F60, module deep parity, pay-with-lines, pixel Set-Up icon compare. Not committed.
- **Gotchas:** stale SmartPOS.exe keeps old NotBuilt Set-Up — kill process + clean rebuild. UIA Invoke on
  modal "Go Back" can hang the calling PowerShell (UI thread). Do not OK Returnable Amount / Pay Now on
  original during empty probes when a bill is open.

### E-009  2026-12-12  Cursor (Composer)  Set-Up deep — all 58 sidebar modules
- **Goal:** deep-walk every Set-Up sidebar module in order; document right-pane tiles/filters/options.
- **Done:**
  - Added `tools/hdpos-audit/setup_deep.ps1` (+ `settings_children_deep.ps1` draft).
  - Wrote `behaviour_map/25_Set_Up/deep/p*_*.md` for **all 58** modules (pages 1–4) with tile/button/filter
    inventories; `deep/README.md` + QUEUE.
  - Page-1 Items/GRN/…Customers: selective safe opens (View/Show/History); InventoryOnly for pages 2–4.
  - Settings hub: 27 config tile names inventoried; Invoice Settings Cancel sample remains from E-008.
- **Checked:** live HDPOS (verified inventory). SmartPOS parity **not** checked. Settings children beyond
  Invoice **not** fully Cancel-walked this session (click coords / host hangs mid-dialog).
- **Left over / next:** Settings children Cancel-pass; safe-probe pages 2–4; avoid DashBoard / Show Invoice KOTs.
- **Gotchas:** wrap `[HD]::Click`/`Get-HdKids` in timed jobs — some dialogs hang PS; never open Edit GRN without
  ready Cancel path; pin Set-Up @ 0,0 for physical coords.

### E-008  2026-12-12  Cursor (Composer)  Behaviour map 24 Express Pay + 25 Set-Up
- **Goal:** continue live HDPOS investigation; finish Express Pay and deep Set-Up (sidebar pages + Settings);
  caveman off; Computer Use allowed.
- **Done:**
  - **24 Express Pay:** empty → Information `Invoice amount is zero.`; with item → **Returnable Amount**;
    Received &lt; Final → Error `Received amount cannot be less than final invoice total.`; equal → commits
    with no Confirm (invoice advanced; may show Save Print Output As). README under `behaviour_map/24_Express_Pay/`.
  - **25 Set-Up:** pages 1–4 icon map (58 modules); `inventory/inv_*.txt` for pages 2–4 + page-1 samples in
    `probes.txt`; footer Backup/Restore Cancel-only; DashBoard Error on this install; **Settings** right pane
    27 tiles; opened **Invoice Settings** (Page1) Cancel-only — Express Pay toggles documented. README under
    `behaviour_map/25_Set_Up/`. INDEX updated. App left on main.
- **Checked:** live HDPOS via `tools/hdpos-audit/` + Computer Use / `mouse_event` (verified). SmartPOS parity
  **not** checked. Settings children other than Invoice **not** opened. Backup/Restore proceed **not** clicked.
- **Left over / next:** deepen Settings children if needed; SIM selected-row; parity pass vs SmartPOS.
- **Gotchas:** Set-Up icons need real double-click (posted mouse flaky); TOPMOST @ 0,0 1008×734; page circles
  need real click to turn red; double-click right of icon can open Offers **View Offer** — Esc/Close, never Save.

### E-007  2026-12-12  Cursor (Composer)  Behaviour map entries 12–23 (full toolbar + main)
- **Goal:** continue all remaining main-toolbar entries without stopping; document under behaviour_map.
- **Done:** Live probes via `tools/hdpos-audit/behaviour_one.ps1` for Change Cash Register through Switch User,
  plus main right/pay/header empty-state pass (23). READMEs + INDEX updated. App left on clean main.
- **Key verified messages:** F3 empty `There is no item to Change the Price.`; Pay Now empty
  `Invoice Quantity is zero.`; Switch User Confirm `Are you sure, you want to switch the user ?`;
  SIM tiles can throw NRE without selection (Continue). Purchase/Spot DIS empty, enable with item;
  Cancel Spot stays DIS until spot applied.
- **Checked:** live HDPOS (verified). SmartPOS parity **not** checked. Express Pay / Yes on Switch User /
  OK on Change Register **not** clicked.
- **Left over:** deepen selected-row SIM flows; Set-Up hub map; invoice-in-progress register/location warnings.
- **Gotchas:** maximize before Pictorial/Switch tiles; exception dialogs need **BM_CLICK Continue** not mouse;
  Cancel/Close must be probed last.

### E-006  2026-12-12  Cursor (Composer)  Behaviour map entries 10–11
- **Goal:** continue master investigation loop on live HDPOS after CSR.
- **Done:**
  - **10 Current Cash Register Amount** → window **Cash Register Amount Details**: modal read-only
    summary; Close via `BM_CLICK`; Esc does not close; Print (F5) skipped; opens with empty or
    in-progress invoice. Notes under `behaviour_map/10_Current_Cash_Register_Amount/`.
  - **11 Cash Register Transfer Document** → **Add New Cash Transfer**: Empty vs Transfer mode gates
    To Bank vs To Cash Register; Select To Cash Register; Credit Card Transaction Detail tile; Pick
    Message → Information `Please select note.` if OK with no note; Cancel closes with **no** Confirm;
    Save/Print not clicked. Notes under `behaviour_map/11_Cash_Register_Transfer_Document/`.
  - Updated `behaviour_map/INDEX.md`.
- **Checked:** live app via `tools/hdpos-audit/` (verified). SmartPOS parity not checked. Test invoice
  used for entry 10 with-item probe was cancelled (Confirm Yes).
- **Left over / next:** Change Cash Register. Gotcha: Manage Document Note must be closed with **Close**,
  not OK (OK without selection → Information loop).

### E-005  2026-12-12  Cursor (Composer)  Behaviour map entry 09 — Composite Sales Return
- **Goal:** run the master investigation prompt on live HDPOS; start at Composite Sales Return; document
  end-to-end under `F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\`; do not change SmartPOS code.
- **Done:**
  - Saved `MASTER_INVESTIGATION_PROMPT.md` and `behaviour_map/INDEX.md`.
  - Opened CSR from main toolbar MSAA tile `Composite Sales Return` (Idx 1; distinct from `Sales Return`).
  - Inventoried controls; probed Allow-without-invoice mutual exclusion; lookups; Add All Items (expiry
    Warning); F2/F3/F4/F11; tax tiles; View Sales Invoice; refund radios; Cancel → Confirm Exit.
  - Wrote `09_Composite_Sales_Return/README.md`, `controls.md`, `flows.md`, and PrintWindow screenshots.
  - Did **not** click Accept / Accept & Print / Send email (live DB). Returned to main via Confirm Exit Yes.
- **Checked:** live app driven with `tools/hdpos-audit/` (verified). SmartPOS parity **not** checked.
- **Left over / next:** queue item Current Cash Register Amount; CSR unknowns (GiftCard/Cheque/Bank/Advance
  enablement, Send SMS enablement, Help `?`, Freight editable, Accept validation). Gotcha: some Cancel
  buttons need mouse-posted click (`[HD]::Click($hwnd,$true)`), not only `BM_CLICK`.

### E-004  2026-12-12  Claude Code (Sonnet 5.5)  Live audit of the original app, main-screen fixes, this log
- **Goal:** compare SmartPOS with the live `HDPOSsmartV2.SA.exe`, click every button and record what happens
  with screenshots in `HDPOS_Investigation`, fix every difference, and leave a log for all agents.
- **Done (audit):**
  - Built a window-targeted driver for the original (`tools/hdpos-audit/`): lists controls with their handles,
    reads toolbar tiles through MSAA, posts `BM_CLICK` or mouse messages, waits for dialogs to settle,
    screenshots every new dialog with `PrintWindow`, closes it by caption, and writes one JSON line per click.
  - Ran screens 01 to 08: main billing with an empty invoice (35 controls), main billing with one item
    (16), Change Item Quantity, Change Price, Invoice Item Price, Spot Discount, Item Stock Details, Pay Now.
    Screens 09 to 20 (Composite Sales Return, cash register dialogs, Sales Invoice Manager, Sales Return,
    Receive Payment, Change Business Location, Pictorial Billing, Manage Tool Strip Button, Item Manager)
    were started in the background.
  - `tools/hdpos-audit/report.ps1` turns the logs into one markdown note per screen plus `INDEX.md`
    in `button_audit/`.
- **Done (SmartPOS fixes, `ViewModels/BillingViewModel.cs`, `MainWindow.xaml`):**
  - Refused actions now open a modal box like the original: Change Quantity / Change Price / Show Purchase
    Price / Show Stock / Remove Item with no item ("There is no item to ..."), Hold and Estimate with an empty
    bill ("There is no invoice in progress."), Express Pay ("Invoice amount is zero."), Pay Now ("Invoice
    Quantity is zero."), Pick Held with none held ("There are no held invoices.", title Error), Pick Held with a
    bill open (Error box, longer text).
  - Remove Item and Cancel Invoice ask first (title `Confirm`, "Are you sure, you want to ..."). Cancel Invoice
    on an empty bill does nothing, as in the original.
  - Change Cash Register / Change Business Location with a bill open use the title "Change Business Location
    Warning Message" and the text "There is an Invoice in progress.Please cancel or hold current invoice."
    (no space after the full stop, copied from the original).
  - Set-Up no longer refuses while a bill is open (the original opens it). It still reports "not built yet".
  - Estimate (F11, Alt+F11) and Switch User have their own commands (`EstimateCommand`, `SwitchUserCommand`).
- **Checked:** `dotnet build` 0 errors, 0 warnings (verified). The messages above come from the original's
  screenshots and JSON logs (verified). The fixed SmartPOS screen was **not yet re-driven** after the change
  (unverified).
- **Left over / next:** Open work items 1 to 4. The crawl output for screens 09 to 20 is not yet compared.
  Stale rule in AGENTS.md section 5 about Pick Held and Set-Up was corrected in this entry.

### E-003  2026-12-12  Claude Code (Sonnet 5.5)  Merge of the other agent's UI zip, first QA, label fixes
- **Goal:** merge `Claude_repos/SmartPOSv1-updated.zip` into the repo and QA it against the original.
- **Done:** the zip was based on commit `b155c1f`, so a 3-way merge was done (base `b155c1f`, ours `HEAD`,
  theirs the zip). One real conflict: the QA section of `AGENTS.md` (kept the newer HEAD text). 148 files were
  new, 133 differed. `.cursor/rules/smartpos-ui.mdc`, `.claude/settings.local.json` and `CLAUDE.md` were kept.
  Fixed three clipped labels: Pay Now "Available Credit Limit", Receive Payment left labels and
  "Show Customer Pending Cheque" (`Views/ReceivePaymentWindow.xaml`), Sales Return Manager "Show In Date
  Range" (`Views/SalesReturnManagerWindow.xaml`).
- **Checked:** build 0/0 (verified). Launched SmartPOS and compared main billing, Pay Now, Returnable Amount,
  Sales Invoice Manager, Sales Return Manager and Receive Payment with the investigation screenshots
  (verified, by eye). A sale of 2 x 149.00 paid with 500.00 gave total 298.00, tax 45.46, change 202.00.
  **Not checked:** Sales Return add form, Composite Sales Return, Invoice Details, Select Item With Batch,
  held-invoice flows, mouse-only actions. The live original was not run (only screenshots).
- **Left over:** the user committed this as `14f7685`. Receive Payment toolbar colours and the Customer
  Manager mismatch were listed as gaps and are still open (see Open work).

### E-002  2026-12-12  Another AI agent (tool not recorded; delivered as a zip)  Second UI pass
- **Goal (from `REVIEW.md`):** sales invoice, return, receive payment, pay now and customer flows.
- **Done:** new `PayNowWindow`, `PaymentTabs` (shared by Pay Now and Receive Payment), `ReturnableAmountWindow`,
  `ReceivePaymentWindow`, `SalesReturnManagerWindow`, `CustomerManagerWindow`, `BatchPickerWindow`,
  `TaxDefinitionWindow`, `ViewLedgerWindow`; view-models `PayNowViewModel`, `PaymentDetailViewModel`,
  `ReceivePaymentViewModel`; models `Customer`, `SalesReturnRecord`; large changes to `StoreData`,
  `SalesInvoiceManagerWindow`, `InvoiceDetailsWindow`, `Theme.xaml`, `make_icons.py` (new `sim`, `sid` and
  `flow` icon modes) and the toolbar PNGs. Gap lists were written to `reports/`.
- **Checked:** by its own words, **never built or run** (the .NET SDK was unavailable). Only the XML was
  checked. E-003 later built it: it compiled with 0 errors and 0 warnings.
- **Left over:** see `REVIEW.md` for the claims it asked a tester to check.

### E-001  2026-12-11 to 2026-12-12  Earlier agents and the user  Foundation (from git history)
- `9d11086` first commit. `b155c1f` MainWindow layout, dialog services, product categories, keyboard shortcuts,
  tool strip management, visibility converter. `9876068` AGENTS.md and Cursor rules got the "QA against the
  original software" workflow. The main billing screen was approved and locked (AGENTS.md section 3).
- A first main-billing pass by another agent is described in `REVIEW.md` (findings F1 and following).
- On 2026-12-11 a simulated barcode test went into the user's own chat window, because an earlier agent used
  global input. That is why AGENTS.md section 7 forbids SendKeys, AppActivate and full-screen capture.
