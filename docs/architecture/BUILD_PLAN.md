# Build plan

**The one plan is [MASTER_PLAN.md](MASTER_PLAN.md)** (slices, order, ledger rows). The text below is the detail for its
slice P1 (printing) and the earlier ideas; where the two differ, MASTER_PLAN.md wins.

Order of work to bring SmartPOS to the original's behaviour. Every step is untested until built and run on Windows, and
each step needs its open question answered first where one is named. Follow AGENTS.md for each change, add a REVIEW.md entry
per change, and keep the screen gap lists up to date.

## Phase 1: printing (closes the Express Pay problem)
Depends on: Q2, Q4, Q5.
1. Data: tables `PrinterSetting` (Name, IsSystem), `PrinterSettingFormat` (PrinterSettingId, DocumentType, ReportName), `AdditionalReceiptPrinter`; column `BusinessLocation.PrinterSettingId`; seed `Default_Laser` and `Default_Text` read-only (D114, D565, D690). New migration after `0034`.
2. Set-Up: Business Location > Document Settings > Printer Setting manager (add, edit, delete, clone, show locations, edit report format, copy selected/all, clear), following D114 p3-p4; Additional Receipts Printer Manager (D117).
3. `PrintService.Print(document, type, location, copies)` with the route in SMARTPOS_ARCHITECTURE §5; Invoice setting "Ask For Print Format And Printer On Every Print" with the Format And Printer Setting dialog (D017).
4. Route `Services/DialogService.cs:416`, `Views/ReportParameterWindow.cs:32`, `Views/InvoicePrint.cs:28` and the GRN, label and cash register prints through it.
5. Use the stored second receipt printer and Save Invoice as File fields (`Models/StoreSetup.cs:39-46`).
- Done when: Express Pay on a PC whose Windows default is a receipt printer prints with no dialog; with "Ask..." on, the dialog matches the capture from Q2.

## Phase 2: single instance
Depends on: Q1. Change only `App.xaml.cs` start-up; keep the open-bill mutex meaning.

## Phase 3: numbering and settings
Depends on: Q3, Q6.
1. Code Format per location and document type on `Infrastructure/Data/DocumentNumberAllocator.cs`.
2. Settings levels and restart flags (SETTINGS.md restart list); event log entry on every change.

## Phase 4: sale engine
1. Extract `SaleService` from `ViewModels/BillingViewModel.cs` (Express Pay `:1646`, Pay Now `:1690`) and the sale code in `Services/StoreData.cs`.
2. Offers engine (D313, D316-D319, D324, D337-D340, D347, D403), then price lists and tax structures to the full rules in LOGIC §3; settle C1, C2, C4 (Q7, Q8, Q10) first.

## Phase 5: other areas
Returns (LOGIC §4), purchases (§5), stock (§6), cash registers and cheques (§7), accounting and Tally (§8), devices (card terminals, scale, pole and customer display), scheduler (§10), salary, close database. Each area: settle its conflicts, write tests from the guide examples, then build.

## Phase 6 (decide later): client-server and disconnected mode
Large; only if the owner wants it (D015, D370, D624, D625, D687).

## Tracking
`docs/architecture/SMARTPOS_ARCHITECTURE.md` §7 maps each original rule to its component and gap; tick a row only after a Windows test.
