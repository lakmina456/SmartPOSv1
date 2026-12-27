# SmartPOS target architecture

Goal: SmartPOS behaves like the original (ORIGINAL_SYSTEM.md, docs/knowledge/LOGIC.md) under our brand. This is a plan,
not a description of today's code; today's code is described in docs/knowledge/GAPS.md with file:line references.
Nothing here has been built or tested.

## 1. Principles
1. **Every value from configuration.** A function asks a service for its value, device, number, message or default (LOGIC §0). No literal printer names, prefixes or modes in view models.
2. **Business location is the hub.** Printer setting, second/additional receipt printers, file setting, SMS/email settings, warehouse, registers, tax override and Code Format hang off the location (ORIGINAL_SYSTEM §3).
3. **One engine per concern.** Pricing, tax, offers, numbering, posting and printing each live in one service, used by billing, returns, purchases and reports alike.
4. **Views stay thin.** WPF windows bind to view models; view models call application services; services call repositories in a unit of work.

## 2. Layers today and target

```mermaid
flowchart TD
  subgraph Today
    V1[Views 183 files] --> VM1[ViewModels\nBillingViewModel 2,123 lines]
    VM1 --> SD[StoreData partial classes\n~5,700 lines, in-memory lists + persist]
    SD --> R1[Repositories / SQL Server]
  end
  subgraph Target
    V2[Views] --> VM2[ViewModels]
    VM2 --> APP[Application services\nSaleService, ReturnService, PurchaseService,\nCashRegisterService, StockService]
    APP --> DOM[Domain engines\nPricing, Tax, Offers, Loyalty, Numbering, Posting]
    APP --> XC[Cross-cutting\nSettings, Rights, Printing, Messaging, EventLog,\nSingleInstance, Backup, Devices]
    APP --> UOW[Unit of work + repositories]
  end
```
The move is gradual (§6): new services wrap `StoreData` first, then take its code over area by area.

## 3. Domain model (core entities)

```mermaid
classDiagram
  Company "1" --> "*" BusinessLocation
  BusinessLocation "1" --> "1" PrinterSetting
  BusinessLocation "1" --> "0..1" SecondReceiptPrinter
  BusinessLocation "1" --> "*" AdditionalReceiptPrinter
  BusinessLocation "1" --> "1" FileSetting
  BusinessLocation "1" --> "*" CodeFormat
  BusinessLocation "1" --> "*" CashRegister
  BusinessLocation "1" --> "*" Warehouse
  PrinterSetting "1" --> "*" DocumentFormat : DocumentType -> ReportFormat
  Item "1" --> "*" Batch
  Item "1" --> "*" Label
  Item --> TaxStructure
  Item --> Category
  Customer --> CustomerGroup
  Customer --> LoyaltyAccount
  SalesDocument "1" --> "*" SalesLine
  SalesDocument "1" --> "*" Payment
  SalesDocument --> Customer
  SalesDocument --> CashRegister
  SalesLine --> Item
  SalesLine --> Batch
  StockMovement --> Warehouse
  FaTransaction "1" --> "*" FaEntry
  class PrinterSetting{Name; IsSystem}
  class DocumentFormat{DocumentType; ReportFormat}
  class SecondReceiptPrinter{Enabled; Ask; PrinterName; ReportFormat; Copies}
  class AdditionalReceiptPrinter{Name; Active; PrinterName; ReportFormat; Copies; WithInvoice; WithEstimate; WithABO; PrintOnSave}
  class CodeFormat{DocumentType; Prefix; Start; Digits}
```
- `SalesDocument` covers invoice, estimate, held invoice, advance booking, delivery challan by a `DocumentType` and a state (§4), so numbering, printing and posting treat them the same way.
- `PrinterSetting` system rows `Default_Laser` and `Default_Text` are read-only; custom ones are cloned (D114, D565, D690).

## 4. Lifecycles
- **Sales document:** Draft → Held ↔ Draft; Draft → Estimate → Draft; Draft → Saved → (Pending → Paid) → Edited / Returned / Deleted (ORIGINAL_SYSTEM §6). Each change goes through `SaleService`, which re-runs posting and writes the event log.
- **Cash register:** Closed → Open (start of day count) → Closed (end of day, difference, move to master register) (ORIGINAL_SYSTEM §7).
- **Purchase:** PO → GRN (held GRN has no stock effect, PO status follows) → payment → return.
- **Cheque:** Received → Deposited → Cleared / Bounced; Issued → Cleared / Cancelled.
- **Setting change:** Saved → applied now, or flagged "restart required" (SETTINGS §restart list) and shown so.

## 5. Cross-cutting services

| Service | What it must do (original) | Sources |
|---|---|---|
| SingleInstance | Detect a running copy for this Windows session; bring it forward and exit (exact behaviour pending Q1). Keep the existing open-bill mutex role. | APPLICATION.md, Q1 |
| PrintService | `Print(document, documentType, location, reason)` resolves: ask-every-print dialog (format + printer rows, Do not print) or location PrinterSetting → report format; printer = configured printer or Windows default (Q2); copies = Number of invoices to print; then second receipt printer (ask if set) and active additional receipt printers for that document type; then file setting (PDF/XML to folder). Never shows a Save-As dialog unless the resolved printer is itself a PDF printer. Reprint from managers uses the same route. | D004, D017, D114, D117, D366, D377, D565, D602, D603, D677, D680, D690 |
| NumberingService | Next number per location + document type from Code Format (prefix, start, digits), atomic in the database (existing `DocumentNumberAllocator`), register prefix in disconnected mode; manual numbers step over taken ones. | SETTINGS §6, D570 |
| RightsService | Functionality-based rights per role (1/0), checked at service level as well as hiding buttons; some changes need restart. | RIGHTS cards, D393 |
| SettingsService | Typed settings with defaults, level (company / location / register / machine), restart flag, change event, event log entry on save. | SETTINGS.md |
| MessagingService | Switchable warnings (negative stock, price below cost, expired item, item not found) and confirmation texts from one catalogue; SMS and email templates per location. | D004, D114 |
| EventLog | One `LogEvent` for every save, edit, delete, setting change and right change. Exists today (`StoreData.SetUp.cs:70`); make it mandatory in services. | D109 |
| BackupService | Backup reminder, backup on close, backup before Excel import and close database. Exists in part (`Infrastructure/Data/DatabaseBackup.cs`). | D357, DB_OPS cards |
| DeviceService | Scale, pole display, customer display, card terminals, SMS device per machine. | CONNECTIONS.md |

## 6. Refactor plan (order)
1. **PrintService first** (closes the Express Pay gap): add PrinterSetting + DocumentFormat tables, a resolver, and route `DialogService.PrintInvoice`, `ReportRunner.PrintInvoice` and `InvoicePrint` through it. Wire the existing location fields `PrintSecondReceipt`, `AskToPrintSecondReceipt`, `SecondReceiptPrinter`, `SaveInvoiceAsFile`.
2. **SingleInstance** after Q1 is answered (small, isolated in `App.xaml.cs`).
3. **NumberingService** on `DocumentNumberAllocator` with Code Format per location and document type; move `StoreData.InvoiceStem` / `NextInvoiceNumber` onto it.
4. **SettingsService** wrapper over `AppSettings` with levels and restart flags.
5. **SaleService** extracted from `BillingViewModel` (save, express pay, pay now, hold) and `StoreData.cs` sale code; then Pricing/Tax/Offers engines.
6. Returns, purchases, stock, cash register services in that order, each with its own tests.

## 7. Traceability (original rule → target component → gap)

| Original rule | Source | Target | Gap |
|---|---|---|---|
| Second copy does not start | owner report; no guide | SingleInstance | G1, Q1 |
| Express Pay prints at once on configured printer | D004, D532, D677 | PrintService | G2, Q2 |
| Report format per document type from location printer setting | D114, D565, D602, D603, D690 | PrinterSetting + PrintService | G3 |
| Ask format and printer on every print | D017 | PrintService dialog | G4 |
| Second receipt printer | D680 | PrintService | G5 |
| Additional receipt printers / KOT | D117, D377, D527 | PrintService | G6 |
| Save invoice as PDF/XML file | D366 | PrintService file step | G7 |
| Number from Code Format per location and type | SETTINGS §6, D570 | NumberingService | G8 |
| Disconnected mode | D015, D370, D624, D625, D687 | (later) Sync | G9 |
| Settings levels and restart | SETTINGS.md | SettingsService | G10 |
| Conflicting guide rules | CONFLICTS.md | decided per Q-list | Q3-Q16 |
