# SmartPOSv1 Cash Registers (Set-Up > Cash Registers): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/10_Cash_Registers/` (0081-0083).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.89 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0081 (and 08/0066 as picker) | Manage Cash Register | `Views/CashRegisterManagerView.cs` (new; `CashRegisterManagerWindow` host; old XAML window deleted) |
| 0082 | Cash register transactions | `Views/CashRegisterTransactionWindow.xaml(.cs)` (new) |
| 0083 | Add New Cash Register | form in `Views/CashRegisterManagerView.cs` (built on `Views/DetailFormWindow.cs`) |
| data | registers, cash in / out, transfers | `Models/StoreSetup.cs`, `Services/StoreData.Inventory.cs` (`AddCashRegister`, `SaveCashTransfer`) |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Manager | picker window only | Set-Up page with 16 tiles in groups 4 / 4 / 5 / 3; tooltips from the button audit of this screen; Show General / Adjusted / All; two-line rows with the 0081 columns |
| Picker (0066) | 1000 x 560 | 887 x 497 with the picker's four-line rows and the 0066 column widths |
| Add form (0083) | n/a | Business Location, Cash Register Number / Name / Prefix, Associate with this Login (unlocks For Login), Is Main (greyed), Is Adjustment, Advance, Create (F8) / Cancel; Edit and View use the same form |
| Transactions (0082) | n/a | every sale, return, receipt, GRN cash payment, supplier payment and transfer of the register, with the totals |
| Transfer Cash | separate dialog logic | one store method (`SaveCashTransfer`) used by both the billing screen and Set-Up |
| Sales invoices / returns per register | n/a | the two tiles open the Sales Invoice Manager and Sales Return Manager filtered on the register |
| Bug | n/a | the returns of a register were limited to today; now all of them |

## Still different / guessed
- Group 2's fourth tile (no-entry sign) is not in the audit; it is taken to disable / enable a register (a guess).
- Estimates, Advance Booking and Purchases Returns tiles say not built.
- The Advance button opens Is Limited Item (a column of 0081 that the form does not show). A guess.
- A register cannot be renamed on Edit, because saved invoices keep the register's name.
- Transaction columns past the right edge of 0082 (Company Name, Narration, Document Number) are guesses.
- Printing the cash register amount is not built.

### From the behaviour map (13 Dec 2026, unverified)
- Cash Transfer: Save & Print does not print (BM-6); the empty-mode `...` that opens Manage Cash Register is missing (BM-7). Set-Up Cash Registers lacks a "Mark as Not In Use" tile name. Details in `behaviour-map-gap-list.md`.

### From the coverage check (15 Dec 2026, unverified)
- Missing: Credit Card Transaction Detail dialog (from Cash Transfer and Credit Card Slips).
Full table: `hdpos-coverage.md`.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Cash Transfer Save & Print prints a CASH TRANSFER slip (BM-6, F125); Credit Card Transaction Detail opens from Cash Transfer and Credit Card Slips (F110). CR Sessions opens from the tool strip's Start / End / Open Cash Register (F123).
- Still open: the empty-mode `...` (BM-7); one select set for cheques and card slips.
