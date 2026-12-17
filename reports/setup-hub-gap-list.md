# SmartPOSv1 Set-Up hub: gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/06_SetUp_Hub/` (0047-0052, 0227, 0236).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0047-0050 | Set-Up, pages 1 to 4 of the side functions tool bar | `Views/SetUpWindow.xaml(.cs)`, `Models/SetUpModule.cs`, `Services/SetUpContext.cs` (new) |
| 0051, 0052 | Setup Button Reorder Manager (normal and with hidden functions) | `Views/SetupReorderWindow.xaml(.cs)` (new) |
| 0227 | Set-Up search with no result | `Views/SetUpWindow.xaml(.cs)` |
| 0236 | Set-Up reopened restored | `Models/SetUpModule.cs` (`SetUpLayout.Maximized`, `Page`) |

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Main screen Set-Up button | said "not built yet" | opens Set-Up maximized (0047), also with a bill in progress, as the live audit of the original shows (AGENT_LOG E-004; changed in the 12 Dec merge) |
| Side functions tool bar | n/a | 196 px column, two columns of 49 px redrawn tiles, 16 per page, page dots 1-4 (5 when more are shown), Ctrl+PageUp / Ctrl+PageDown |
| Functions | n/a | the 39 functions of pages 1 to 4 in the reference order, each with a redrawn tile (`su_*.png`) |
| Selected function | n/a | red caption with red side triangles, as in 0053 / 0061 |
| Welcome page | n/a | "Welcome to Set-Up" (dark red, 40 px) and "Please select function from the side functions toolbar." |
| Search (0227) | n/a | search tile opens a box over the dots; only matching functions show; no match shows an empty bar |
| Reorder Manager (0051, 0052) | n/a | tile ring per page, Move Action (Insert / Interchange / Grouping / Copy), Show Hidden Buttons, Reset to Factory Defaults, Save / Cancel |
| Footer | n/a | purple back tile, pink Go Back To Main Screen / Backup / Restore / Load Sample Database, green DashBoard, About Us, Manual |
| Reopen (0236) | n/a | the order, hidden functions, page and window state last for the session |
| Opening functions | n/a | Items and GRN open inside the window; Categories, Tax Management, Suppliers and Cash Registers open their manager windows; Sales Invoices, Sales Returns, Receive Payments and Business Location open the screens built earlier; every other function shows a "not built yet" page |

## Still different / guessed
- Tiles are redrawn shapes, so they look alike but not identical.
- Backup, Restore, Load Sample Database, DashBoard, About Us and Manual are not built; their buttons say so (there is no database yet).
- Functions after page 4 (when hidden ones are shown again) have no reference picture; their tiles are guesses.
- The order and hidden functions are kept only while the app runs.

### From the behaviour map (13 Dec 2026, unverified)
- Set-Up deep pass, page 1: tile names from the original not found in SmartPOS for Items (16), Manage Stock (10), Customers (11), Transfer Stock (5), GRN (4), Suppliers (3), Access Rights (2) and others. Full table in `behaviour-map-gap-list.md`.

### Closed or changed upstream (14 Dec 2026, 3093525, unverified here)
- Side tiles and page dots are now plain buttons built in code, so UI Automation sees all of them; page dots are named `Set-Up Page n`.
- Ctrl+F opens function search even with a function open (before: Welcome page only). Side effect: an open page such as Items or GRN no longer gets its own Ctrl+F list search. Which one the original does with a page open is not recorded; see REVIEW F86.

### From the coverage check (15 Dec 2026, unverified)
- Correction to the footer line above: DashBoard and About Us are built now (Dashboard and About windows). Backup shows a message but writes no file; Restore says "not built yet"; Load Sample shows a message.
- Set-Up > Receive Payments opens the wrong screen (entry window instead of a manager list).
- The 20 hidden-by-default modules all open the placeholder page.
Full table: `hdpos-coverage.md`.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Set-Up > Receive Payments opens the Receive Payment Manager list (F117).
- Changed: the 20 hidden functions now open list pages (F97 to F106), see the notes below. `SetUpWindow.BuildPage` is static so the billing tool strip can open these pages in their own window (F123).

### Hidden Set-Up functions (15 Dec 2026, merged from pending-setup-modules-notes.md)
- All 20 hidden functions: built on the shared list frame; **layout inferred, no HDPOS screenshot** for every one. If HDPOS screenshots of these screens are captured later, compare and adjust.
- Not built yet (tiles say so): Print Gift Card, Print Coupon, Print Exchange Item, Print Customer Receipt, Print Make Plan, Print Label, Data Movement Export / Import, Transfer Data Send / Receive. Sell Package opens Packages from the tool strip but selling a package on a bill is not built.
- Billing now uses gift cards, coupons, loyalty points (through store credit) and round off (F114, F115, F121, F122). Exchange and penalties are still not used by billing.
- Exchange Items do not add the exchanged items to stock (the reference keeps them as an exchange purchase; how stock moves was not in the reference).
- Gift card items: the sample catalog has no item flagged Is Gift Card, so Issue Gift Card offers a plain "Gift Card" item with no price; flag an item Is Gift Card to see its price.
- Loyalty settings limited to item collections (IsUseItemCollection) and time difference (TimeDiff) from the reference table are not built.
