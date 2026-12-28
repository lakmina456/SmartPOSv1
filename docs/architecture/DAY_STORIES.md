# Day stories: do the pieces fit?

Planning pass 2 (2026-12-27). Each story follows one working day across modules.

Labels: **observed** (seen in the running original), **stated** (a guide, `Dnnn`), **inferred**, **unknown**.
"SmartPOS" statements were read in the code (file:line), **not built and not run**. `H-nn` is a knowledge hole or a
break in the chain; the list is at the end.

Common to every document save: `StoreData.Post` (`Services/StoreData.Posting.cs:25-55`) runs the work in one database
transaction and puts memory back if it fails. Account entries are made by `PostAccounts(EntriesOf(document))`
(`Services/StoreData.Accounts.cs`). Every list and report reads the lists held in memory (`Services/ReportQueries.cs`).

## Story 1: a normal trading day

| # | Step | Original | SmartPOS: what changes | Read next by |
|---|---|---|---|---|
| 1 | Sign in | Login, password, cash register (stated D033); a register in use elsewhere asks to take over (stated D589) | Login window, start-up window per login. No take-over (H-01) | Every document takes the login and register |
| 2 | Start the register | Count denominations; opening balance leaves the master register; listed in Cash Transfer (stated D684, observed E-112) | `StartCashRegister` saves a cash transfer marked "Started CashRegister"; register cash moves; no account entry inside one shop (`Accounts.cs` `EntriesOf(CashTransferRecord)`, observed E-112) | Transfer Cash, register amount details |
| 3 | Receive stock (GRN) | Stock in, batches, labels, supplier pending, FA entries (stated D259, D260); a held GRN has no stock effect (stated D467) | `SaveGrnCore` (`Purchases.cs:44-125`): number, stock and purchase price per line (`:94`), supplier pending, entries: supplier credited, cash register when paid (`:117`) | Items, stock reports, Make Payments, FA |
| 4 | Scan items, discount, tax, offer | Price from item, group, price list, batch; tax structure; offers; spot discount (stated D006, D119, D313-D347, D446) | Price list and group price (`BillingViewModel.cs:559,700`), location tax override (`:2042`), spot discount. **Offers are not applied** (H-02) | The bill, stored per computer (`dbo.OpenBills`) |
| 5 | Pay mixed and on credit | Cash, card, cheque, store credit, advance, gift card; the unpaid part is pending, checked against the credit limit (stated D004, D306) | `SaveInvoice`: number, stock out per line (`Inventory.cs:291-304`), loyalty, gift card and coupon tables, register money, entries: sales, tax, discount, round off, tender accounts, customer (`Accounts.cs:193-236`) | Receive Payment, customer ledger, register, FA, reports |
| 6 | Print | Location printer setting gives the format; printer is the Windows default (inferred, Q2) | Windows default printer, catalogue default report (GAPS G2, G3). No file save, no second or additional printers (H-03) | Paper |
| 7 | Hold and pick a bill | Hold F6, Pick Held F7, no stock effect (stated D018, D661) | `HoldInvoice` / `RemoveHeldInvoice` write the held bill only (`StoreData.cs`) | Pick Held |
| 8 | Sales return | Stock back to the chosen warehouse; refund cash, store credit, cheque, bank, gift card or advance (stated D353, D416-D419, D485-D488) | `SaveReturnCore`: stock in, refund applied, register money, entries (`Accounts.cs:244-`) | Sales Return Manager, customer account, stock |
| 9 | Transfer cash, take cash out | Between registers or to a bank; Open Cash Register is a payout to a payable account (stated D628, D634) | Cash transfer exists. **The Open Cash Register button opens the session list, no payout** (`BillingViewModel.cs:1431`) (H-04) | Transfer Cash, FA |
| 10 | End the register | End Cash Register: count and note; a transfer to the master register is made (stated D408) | **The button opens the session list; `EndCrSession` only closes the session row** (`HiddenModules.cs:436-444`). No money moves (H-05) | Next morning's step 2 |
| 11 | Reports and accounts | Report manager, FA statements (stated D023, D203, D212; statements observed E-129) | Reports and statements read memory. Each report runs a fixed SmartPOS query (ledger OLD-reports-557dc741) | Owner |

## Story 2: first install

| # | Step | Original | SmartPOS | Hole |
|---|---|---|---|---|
| 1 | Install | SA or CS installer, license key (stated D456, D457); out of app scope | No installer is planned in the ledger | H-06 |
| 2 | Database | Create or restore at first start (stated D033, D615-D618) | `DatabaseBootstrap.PromptUntilReady`, `DatabaseConnectionWindow`; default `.\SQLEXPRESS` (`ConnectionConfigStore.cs:36`); SQL Server must already be installed | H-06 |
| 3 | First company | Company, location, prefix, start number (stated D033) | `OnboardService.Apply`: shop name, address, Admin password, recovery code (`OnboardService.cs:20-66`) | Prefix and start number: unknown whether asked |
| 4 | Sample or empty data | Blank database asks for a location first (stated D437) | The code has a seed path (`_seeding`); unknown what a new shop database holds | H-07 |
| 5 | Printer, taxes, items, opening stock | Settings, Tax Management, Excel upload, opening stock with accounts (stated D002, D112, D652-D656) | Item import and opening stock exist; printer setting does not (H-03) | |

## Story 3: a second computer

| # | Step | Original | SmartPOS | Hole |
|---|---|---|---|---|
| 1 | Connect | Client asks for the server address (stated D015, D370) | The connection window can point at another SQL Server | |
| 2 | Own register | Registers locked to one place (stated D589, D622) | Nothing stops two PCs using one register | H-01 |
| 3 | Both sell | Numbers and stock stay right (inferred: server owns them) | Each PC loads everything at start and keeps the next number in memory. Saving an invoice deletes any invoice with that number first (`InvoiceRepository.cs:232-238`); stock is saved as an absolute value (`ProductCatalog.cs:159-167`). **The second PC can erase the first PC's invoice and lose stock changes** | H-08 (KNOW-02, KNOW-03) |
| 4 | See each other's work | Server data (inferred) | Not until restart: lists are read at start-up | H-08 |

## Story 4: back-up and restore

| # | Step | Original | SmartPOS | Hole |
|---|---|---|---|---|
| 1 | Back up by hand, on close, reminder, before bulk changes | Stated D162, D302, D350, D627 | Backup, on close, reminder (E-138, E-139). Whether every bulk change asks first: not checked | H-09 |
| 2 | Restore | Two warnings, restart (stated D571) | `DatabaseBackup` restores through a renamed copy (`DatabaseBackup.cs:78-140`), refuses a newer schema (`:150`) | |
| 3 | After restore | Numbers and stock as at the back-up (inferred) | Reload on restart | |
| 4 | Year end | Close database carries balances (stated D220, D357) | Not built (ledger D2-047, D2-091) | |

## Story 5: the connection is lost

| # | Step | Original | SmartPOS | Hole |
|---|---|---|---|---|
| 1 | Server unreachable while selling | Work as disconnected client; limited payment modes; numbers carry the register prefix (stated D687, D691) | A document save fails, the transaction rolls back and memory is restored (`Posting.cs:44-50`); the bill stays on screen (inferred). No disconnected mode (GAPS G9) | H-10 |
| 2 | Connection drops during commit | unknown | The save may have reached the server although an error shows (inferred); a retry uses the same number and replaces it | H-11 |
| 3 | Saves outside `Post` (masters, settings, Set-Up lists) | unknown | Memory is not restored (inferred; not traced call by call) | H-11 |
| 4 | Back online | Sync both ways (stated D624) | Nothing to sync | H-10 |
| 5 | Start with no server | Stated D688: login fails with a message | "SmartPOS could not load the database" (`App.xaml.cs`), or the connection window | |

## Holes

| Id | Hole | Ledger | Who can close it |
|---|---|---|---|
| H-01 | No register lock or take-over between computers | KNOW-07 | Build; exact texts need the original |
| H-02 | Offers saved but never applied to a bill | CODE-6fa71857, OLD-setup-page3-820f2005, D2 offer rows | Guides state the offer kinds; preference order needs the original |
| H-03 | No printer settings, second or additional printers, file save | D2-019, D2-134, D2-018, KNOW-05 | Original: Q2, Q4, Q5 |
| H-04 | No cash payout (Open Cash Register) | D2-348 | Guide D628 states it; account entries need the original |
| H-05 | Ending a register moves no money | D2-127 | Guide D408; entries and printed session need the original |
| H-06 | SQL Server is set up by hand | none | Closed: owner installs it by hand (2026-12-27) |
| H-07 | What a new shop database contains is not known | none | Run SmartPOS on an empty database |
| H-08 | Two computers overwrite each other | KNOW-02, KNOW-03 | Decided: one computer (2026-12-27), no second-computer check (2026-12-28); KNOW-02/03 after release |
| H-09 | Backup-before-bulk-change not traced | none | Read code, then test |
| H-10 | No disconnected mode | D2-030, D2-347 | Closed for version 1: one computer, local database, no internet needed (2026-12-27) |
| H-11 | Behaviour of a half-lost save not proven | none | Test with the SQL Server service stopped |
| H-12 | How the original picks the printer for the main invoice | GAPS G3 | Original: Q2 |
| H-13 | Second start of the program | KNOW-01 | Original: Q1 |
