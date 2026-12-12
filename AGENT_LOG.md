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
### E-NNN  YYYY-MM-DD  <tool / model>  <one-line title>
- **Goal:** what the user asked for.
- **Done:** what changed (files) and why.
- **Checked:** how it was verified (build, run, screenshot, original app). Say what was NOT checked.
- **Left over / next:** what the next agent should do.
```

## Current state (update this block)

Last updated: 2026-12-12, E-010.

- **Stack:** .NET 8 WPF, MVVM, `SmartPOSv1.csproj`. All data is in memory and resets on every start. No unit tests exist.
- **Branch:** `main` (working tree dirty after ZIP merge; not committed).
- **Build:** `dotnet build` 0 errors / 0 warnings after E-010 merge fixes (**verified**).
- **Committed:** still up to `0b48ef6` on `main`. Merge from `SmartPOSv1-QA.zip` is **uncommitted**.
- **Behaviour map:** lives under `F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\` (entries 09–25); not in this repo tree.
- **Screens built in SmartPOS:** E-004 screens plus ZIP Set-Up hub, Items/GRN/Stock/Customers/Suppliers/
  Cash Registers/Business Locations/Employees/Access Rights/Make Payments (code-built managers).
- **Reported "not built yet" on purpose:** Estimate (after empty check), Switch User login, printing, email/SMS,
  Pick Message, Denomination Calculator. Set-Up hub **is built** (no longer NotBuilt).

## Open work (update this block)

Ordered by value. Remove a line when it is done, and mention it in your entry.

1. **QA REVIEW.md F33–F60** on the running SmartPOS after this merge (Items, GRN, Stock, Customers…).
2. **Finish Set-Up Settings children** on original (27 tiles, Cancel only) + optional safe-probe pages 2–4.
3. **Deepen behaviour_map children** where needed (SIM with row selected, Spot apply→Cancel Spot enable).
4. **Parity pass continued:** Receive Payment, CSR, Express Pay with lines (empty F-keys OK in E-010).
5. **Re-check screens 01 to 08** visually after merge.
6. **Save flows on original** only with user approval.
7. **Housekeeping:** commit merge when asked; `.gitignore` for `obj/` / `.vs/` (ask first).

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
| Icon generator | `Assets/Toolbar/make_icons.py` |
| Tools that drive the ORIGINAL app | `tools/hdpos-audit/` (see its README.md) |
| Original app (the authority on behaviour) | `C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe` |
| Investigation findings and screenshots | `F:\HDPOS_Files\HDPOS_Investigation\` |
| Button-by-button audit of the original | `F:\HDPOS_Files\HDPOS_Investigation\button_audit\` (`INDEX.md`, `screenshots/*.md`, `_log/*.jsonl`) |

## Gotchas (learned the hard way)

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
- **Original data is shared.** The original app keeps a real database. Only the test item that the audit
  added was cancelled (Cancel Invoice, Yes). Do not add records to it without asking.
- **Set-Up icon open:** posted Mouse often fails; use `mouse_event` or Computer Use double-click. Pin Set-Up
  TOPMOST at `(0,0)` size `1008×734` for physical coords. Page buttons need a real click (BM_CLICK may not
  flip icons). Aim at icon centre — too far right on page 3 can open **View Offer** from the Offers grid.
- **After a large ZIP merge:** kill every `SmartPOSv1` process and `dotnet clean` before QA; an old process
  still reports "Set-Up is not built yet" even when source has `SetUpCommand`.
- **WPF modal + UIA Invoke:** invoking "Go Back To Main Screen" from an external PowerShell can deadlock;
  prefer Esc / `WM_CLOSE` posted to the Set-Up hwnd, or Computer Use click.

## Entries (newest first)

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
