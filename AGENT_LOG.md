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

Last updated: 2026-12-12, E-004.

- **Stack:** .NET 8 WPF, MVVM, `SmartPOSv1.csproj`. All data is in memory and resets on every start. No unit tests exist.
- **Branch:** `merge-ui-update` (pushed to `origin`). `main` does not have the UI update yet.
- **Build:** `dotnet build SmartPOSv1.csproj` gave 0 errors and 0 warnings at the end of E-004 (verified).
- **Committed:** everything up to commit `14f7685` (merge of the other agent's UI update plus label fixes).
- **Uncommitted at the time of E-004:** `MainWindow.xaml`, `ViewModels/BillingViewModel.cs` (message-box and
  confirm fixes from the live audit), `tools/hdpos-audit/`, `AGENT_LOG.md`, `AGENTS.md`.
- **Live audit of the original app:** screens 01 to 08 are complete. Screens 09 to 20 were still running when
  E-004 was written. Open `F:\HDPOS_Files\HDPOS_Investigation\button_audit\INDEX.md` for the real status.
- **Screens built in SmartPOS:** main billing, Pay Now, Returnable Amount, Receive Payment, Sales Invoice
  Manager, Invoice Details, Sales Return Manager, Composite Sales Return, Customer Manager (picker),
  Select Item With Batch, Change Price, Spot Discount, Item Stock Details, cash register dialogs,
  Change Register/Location, Business Location Manager, Manage Tool Strip Button, Pictorial Billing.
- **Reported "not built yet" on purpose** (button kept, status text says so): Set-Up hub, Estimate
  (F11 / Alt+F11), Switch User login, printing, email/SMS, Pick Message, Denomination Calculator.

## Open work (update this block)

Ordered by value. Remove a line when it is done, and mention it in your entry.

1. **Finish the audit comparison.** For each note in `button_audit/screenshots/*.md` (screens 09 to 20),
   compare the original's behaviour with SmartPOS and fix the gaps. Report each as:
   original behaviour, SmartPOS today, change made (or "parity OK").
2. **Re-check screens 01 to 08 in SmartPOS** against their audit notes after the E-004 fixes. The fixes were
   built but not yet re-driven in the running SmartPOS window.
3. **Receive Payment toolbar:** icons are grey with no customer in SmartPOS. Check the original's enabled
   state per tile in the audit note and match it.
4. **Show Tax Details / Show Offer Details:** the audit log marks these as "nothing visible changed" because the
   change is in the main grid and a bottom panel. Compare the two screenshots (`006`, `008`) with SmartPOS.
5. **Save flows were not run on the original** (Save Invoice, Save Estimate, Save and Print, Delete). They
   would write to the original's database. The saved-sale flow is already recorded in
   `screenshots/05_Test_Sale_Workflow`. Ask the user before running more.
6. **Housekeeping:** the repo tracks 238 files under `obj/` and `.vs/` and has no `.gitignore`. Add one and
   run `git rm -r --cached obj .vs` (ask the user first, it is a large diff).
7. Build the "not built yet" items above when the user asks for them.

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

## Entries (newest first)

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
