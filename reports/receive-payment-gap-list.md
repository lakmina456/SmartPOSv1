# SmartPOSv1 Receive Payment screen: gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/04_Receive_Payment/0014_Receive_Payment_Open.jpg`.

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0014 | Receive Payment | `Views/ReceivePaymentWindow.xaml(.cs)`, `ViewModels/ReceivePaymentViewModel.cs` (new); payment tabs shared with Pay Now in `Views/PaymentTabs.xaml(.cs)` and `ViewModels/PaymentDetailViewModel.cs` |

Not built or run, so **untested** until built on Windows. Shot is 1019 px wide (1 px ≈ 1.88 WPF units).

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Tool strip "Receive Payments" | said "not built yet" | opens Receive Payment (930×716) |
| Header | n/a | Received Payment Number and Date as links, Business Location, cash register box (disabled) |
| Customer Info | n/a | Customer link / box / "..." (Alt+C) opening Customer Manager, Email, Mobile, Send Email check |
| Invoice Info | n/a | tiles (alert, view, select all, unselect all, adjust) and grid: tick, Invoice Number, Invoice Date, Days Due, Pending Amount, penalty columns, Adjusted Amount, Balance |
| Payment Detail | n/a | Total Selected Payable (olive), tabs in the reference order Cash, Card, Store Credit, Discount, Gift Card, Bank Transfer, Cheque, Food Coupon, Exchange, Finance with ◀ ▶ scroll buttons; Pending; Remaining Amount After This Payment; Note + Pick Message; commission; Total Received; Returnable; F4 keep as advance |
| Buttons | n/a | Save & Print (F5), Save (F8), Cancel |
| Logic | n/a | money received is spread over the ticked invoices oldest first; receipt number comes from the store counter; invoices show the payment in Sales Invoice Details |

## Still different / guessed
- The alert tile's purpose isn't visible; it selects invoices more than 30 days overdue (guess).
- Penalty columns always show 0.00 and Other Pending Amount is 0.00 (no penalty data).
- Discount, Exchange and Finance tab contents are not visible in the reference; Discount has one amount box, Exchange and Finance say "not built yet".
- Printing is not built; Save & Print saves and says so.

## Closed upstream (merged 12 Dec 2026)
- Clipped left labels and "Show Customer Pending Cheque" were fixed by the user (AGENT_LOG E-003): column widths
  170 / 170 / 120 / 135 and the Current Payable Amount box 76 wide. The merge kept those widths.
- Still open from the user's log: toolbar tiles are grey with no customer; check each tile's enabled state in
  `HDPOS_Investigation/button_audit/screenshots/15_Window_Receive_Payment.md`.

### From the behaviour map (13 Dec 2026, unverified)
- Invert Invoice Selection tile is missing (BM-9) and Save & Print does not print (BM-10). Set-Up Receive Payments page lacks Delete and Cancel Receive Payment tiles (deep pass table). Details in `behaviour-map-gap-list.md`.

### From the coverage check (15 Dec 2026, unverified)
- Missing: Receive Payment Manager. Set-Up > Receive Payments opens the entry window straight away; the original opens a list with Delete Receive Payment, Cancel Receive Payment, Show In Date Range and search.
Full table: `hdpos-coverage.md`.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Receive Payment Manager behind Set-Up > Receive Payments with Delete / Cancel Receive Payment, date range and search (F117); the list's columns are our own (the deep pass names no columns).
- Closed: Invert Invoice Selection (BM-9, F118); Save & Print prints a receipt slip (BM-10, F120); Pick Message opens Manage Document Note (F111); Gift Card tab takes a real card (F114).
