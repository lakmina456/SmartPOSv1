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
