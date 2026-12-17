# SmartPOSv1 Sales Return screens: gap list

Compared on 12 Dec 2026 against every image in `HDPOS_Investigation/screenshots/03_Sales_Return`:

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0011 | Sales Return Manager | `Views/SalesReturnManagerWindow.xaml(.cs)` (new) |
| 0012 | View Sales Return (Hyp-SR00002) | `Views/CompositeSalesReturnWindow.xaml(.cs)` in View mode, `ViewModels/SalesReturnViewModel.cs` |
| 0013 | New Sales Return (Add) | same window in New mode |

Not built or run. The .NET SDK can't be used in the container, so every item is **untested** until it is built on
Windows. XAML was checked as well-formed XML, and event handler names were checked against the code.
Measurements: shots are 1019 px wide (1 px ≈ 1.88 WPF units).

## 0011 Sales Return Manager

### Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Tool strip "Sales Return" | said "not built yet" | opens Sales Return Manager |
| Manager window | missing | Add (Insert), View (Enter) and Delete tiles, Show In Date Range filter, search (Ctrl+F) with next (F3), grid Sales Return Number, Date, Customer Name, Inv Number, Return Amount, Total Item Qty, Refund Mode, Cash Register |
| Sample data | none | two seeded returns SP-SR00001 and SP-SR00002 against seeded invoices |
| Add | n/a | opens New Sales Return; saved return appears in the grid |
| View / double-click / Enter | n/a | opens the return read-only (0012) |
| Delete | n/a | asks, then deletes the return, puts the returned quantities back on the invoice and reverses the cash refund or store credit (refuses when that store credit was already spent) |

### Still different / guessed
- The grid runs past the right edge of the reference; columns after Return Amount are a guess.
- Tile pictures are redrawn shapes, not copies; small shape differences are expected.

## 0012 View Sales Return

### Fixed
| Area | Was | Now |
|---|---|---|
| View mode | n/a | same layout as Composite Sales Return, every field read-only, tiles greyed (redrawn `_off` tiles), only Close active |
| Header | n/a | return number and date shown as in the reference, customer and invoice filled from the saved return |

### Still different / guessed
- Print from this screen is not built.

## 0013 New Sales Return

### Fixed
| Area | Was | Now |
|---|---|---|
| New mode | n/a | blank return with next return number (Peek, so cancelling doesn't use a number), customer "..." opens Customer Manager, invoice pick, line grid, totals, Save (F8) / Cancel |
| Tax column | n/a | Enter / Show Tax opens Show Tax Definition |

### Still different / guessed
- Item and return discount tiles are shown greyed, as in the reference; their dialogs are not built.
- Refund Mode (cash or store credit) comes from the earlier Composite Sales Return work; the reference doesn't show how it is chosen.

### Closed upstream (merged 12 Dec 2026)
- "Show In Date Range" in the Sales Return Manager was clipped; the user narrowed the search box (120), Search
  button (70) and date pickers (104) to fit it (AGENT_LOG E-003). The merge kept those widths.

### From the behaviour map (13 Dec 2026, unverified)
- Composite Sales Return live pass: F3 above MRP shows our own message, not `New MRP cannot be less than New Sales Price.` (BM-1); Add All does not move focus to Barcode (BM-2); a second Add All re-adds and shows a status line where the original does nothing (BM-3); printing and Composite Print / Email / SMS are still stubs (BM-4, BM-8). Details in `behaviour-map-gap-list.md`.

### From the coverage check (15 Dec 2026, unverified)
- Missing: Expiry Warning when an expired batch is added (BM-5).
Full table: `hdpos-coverage.md`.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Accept & Print and Print in view mode print a SALES RETURN slip (F120). Refund mode Issue GiftCard issues a real gift card; deleting the return removes it, refused once the card is used (F119).
- Still open: Expiry Warning (BM-5), BM-1 to BM-3, Select Item label, Send Email / SMS.
