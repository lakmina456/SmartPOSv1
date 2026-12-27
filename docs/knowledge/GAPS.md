# Gaps between the original and SmartPOS

Code read on branch `knowledge/original-system-docs` (from `develop` 569c042), files under the repository root.
"Found" means code exists at the place named; it does **not** mean it works. Nothing was built or run here (no .NET in
this environment). "Not found in code" means a search for the obvious names returned nothing; it may exist under other names.

## A. The two named examples

### G1 Second start of the program
- Original: owner reports the second copy does not start; no guide covers it (LOGIC §1, Q1).
- SmartPOS: `App.xaml.cs:24` creates mutex `SmartPOSv1.BillingScreen` with `out firstOnThisComputer` but does not stop. A second copy goes on to load the database and log in; the flag only sets `store.KeepsOpenBill` (`App.xaml.cs:63`, `Services/StoreData.Billing.cs:24-32`), so the second copy just does not keep the unsaved bill.
- Gap: no single-instance behaviour. Fix after Q1: in `Application_Startup`, if not first, bring the running window forward and `Shutdown()`.

### G2 Express Pay prints through a Save-As dialog
- Original: Express Pay with "Print Invoice In Express Pay" prints at once on the configured format and printer; no file dialog (LOGIC §2).
- SmartPOS: `ViewModels/BillingViewModel.cs:1681` calls `PrintCopies` (`:1749-1758`, loops `InvoicesToPrint`) → `Services/DialogService.cs:416-425` `PrintInvoice` → `ReportRunner.Print(..., ReportPrinting.DefaultPrinter())` (`Views/ReportParameterWindow.cs:131-156`) → `Services/ReportPrinting.cs:35-45` `DefaultPrinter()` = Windows default queue. On the test PC the Windows default is "Microsoft Print to PDF", which itself asks where to save. So the dialog comes from Windows, because SmartPOS has nowhere to name a printer.
- Gap: no printer setting; printer always the Windows default. See G3-G7.

## B. Printing

| # | Original | SmartPOS | Status |
|---|---|---|---|
| G3 | Location → Printer Setting profile → report format per document type (D114, D565, D602, D603, D690) | Report chosen as catalogue default or first active invoice report (`Views/ReportParameterWindow.cs:27-29`); no profile, no per-location or per-type map ("PrinterSetting" not found in code) | Missing |
| G4 | "Ask For Print Format And Printer On Every Print" dialog with Do not print (D017, D004) | Setting `inv.ask_print_format` is stored and shown (`Views/SettingsDialogs.cs:452`, `Views/SettingsLayouts.cs:36`); nothing reads it, no dialog | Stored, not used |
| G5 | Second receipt printer: named printer, format, ask (D680) | Fields exist and are edited (`Models/StoreSetup.cs:39-41`, `Views/BusinessLocationManagerView.cs:145-147,221`, `Infrastructure/Data/Repositories/RegisterRepository.cs:40,73`) but no print code reads them | Stored, not used |
| G6 | Additional receipt printers / KOT per location (D117, D377, D527) | Not found in code ("AdditionalReceipt" none); KOT text appears in manager views only | Missing |
| G7 | Save invoice as PDF/XML file at save (D366) | `Models/StoreSetup.cs:46` `SaveInvoiceAsFile` edited in `Views/BusinessLocationManagerView.cs:161,226`; no code writes the file | Stored, not used |
| G7a | Reprint from Sales Invoice Manager follows the same printer route | `Views/InvoicePrint.cs:28-29` opens the Windows print dialog every time; `Views/ReportParameterWindow.cs:51-63` "Download Pdf" prints to Microsoft Print to PDF | Different route |
| G7b | Other documents print on location format | `Views/GrnWindow.xaml.cs:1096`, `Views/ItemManagerView.xaml.cs:949`, `Views/CashRegisterAmountWindow.xaml.cs:48` each open a PrintDialog | Different route |

## C. Numbering, settings, start-up

| # | Original | SmartPOS | Status |
|---|---|---|---|
| G8 | Code Format per location and document type; register prefix offline (SETTINGS §6, D570) | Invoice number = location prefix + one letters setting + one `NextInvoiceNumber` (`Services/StoreData.cs:510-513`, restart `:519-529`); `Infrastructure/Data/DocumentNumberAllocator.cs` `SetNextAsync` stores the next number for the repositories (invoice, estimate, GRN, returns, payments, stock) | Partial |
| G9 | Client-server + disconnected mode with sync (D015, D370, D624, D625, D687) | "SmartPOS has no disconnected mode" (`Views/BookingSpecs.cs:52`) | Missing (by design so far) |
| G10 | Settings with levels and restart-required list (SETTINGS.md) | One key/value dictionary with defaults (`Models/AppSettings.cs:10-24`), saved by `ISettingsRepository.UpsertAsync` (`Infrastructure/Data/Repositories/ISettingsRepository.cs:6`); no level or restart flag found | Partial |
| G11 | Event log of edits, deletes, setting changes; event alerts by email/SMS (D109) | `Services/StoreData.SetUp.cs:70` `LogEvent`, called from some places (e.g. `Views/SettingsForms.cs:719`); alerts not found | Partial |
| G12 | Rights checked per functionality (RIGHTS cards, D393) | `Services/StoreData.AccessRights.cs:122` `Require`, `Views/Access.cs:27-38` copy functionality | Found (not verified) |
| G13 | Backup reminder / on close / before import (DB_OPS cards) | `App.xaml.cs:118,124`, `Infrastructure/Data/DatabaseBackup.cs` | Found (not verified) |

## D. Functional areas (search result only)

| Area | Original sources | SmartPOS search | Status |
|---|---|---|---|
| Offers engine (Buy X get Y, category, invoice amount, happy hours) | D313, D316-D319, D324, D337-D340, D347 | No offer engine in billing; only coupon check `Services/StoreData.HiddenModules.cs:221`; "Happy Hour" not found | Missing |
| Loyalty earn/redeem | D021, D334, D605 | Loyalty in 25 files (e.g. `Models/Customer.cs`) | Found (not verified) |
| Price lists (group, location, batch) | D127, D446, D515 | PriceList in 6 files (e.g. `ViewModels/BillingViewModel.cs`) | Partial |
| Tax structures (MRP, before/after discount, cess) | D326-D329, D344-D346 | TaxStructure in 3 files | Partial |
| Batches and labels | D400, D502, D590, D591, D700 | Batch in 9 files, LabelNumber in 6 | Partial |
| Gift cards, store credit, cheques | D486, D519, D630, D657 | Found in many files | Found (not verified) |
| Hold / pick held / dining tables / KOT | D489, D527, D563, D661 | HeldInvoice found; DiningTable only in hidden modules | Partial |
| Card terminals, food coupons with commission | D479-D484 | Setting `gen.card_terminals` is stored (`Views/SettingsDialogs.cs:682`), nothing reads it; food coupon code exists (`CashRepository.cs`, `RegisterRepository.cs`), commission not checked | Partial |
| Weighing scale, pole display, customer display | D391, D463, D491, CONNECTIONS.md | Scale/pole settings pages exist (`Views/SettingsDialogs.cs:421,838`); no serial port code found | Settings only |
| Scheduler email/SMS | D598, D599, D609-D611 | Only a report name in `Services/ReportCatalog.cs` | Missing |
| Tally export | D596 | Not found in code | Missing |
| Salary | D435 | Not found in code | Missing |
| Close database | D357 | Not found in code | Missing |
| Stock transfer / correction / PO / GRN / returns | D307, D352, D385-D388, D431, D453 | Found in Inventory, GrnWindow, TransferStockView, repositories | Found (not verified) |

## E. Not checked
- Screen-by-screen look (layout, icons, colours) is tracked per screenshot folder in `reports/*-gap-list.md`, not here.
- Each "Found" row needs a test on Windows against the original before it can be called matching.
