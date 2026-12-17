# SmartPOSv1 DashBoard and About Us: gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/21_Dashboard_About/` (0228-0230).

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0228, 0229 | DashBoard (normal and maximized) | `Views/DashboardAboutWindows.cs` `DashboardWindow` |
| 0230 | About Us | `Views/DashboardAboutWindows.cs` `AboutWindow` |

## Fixed
| Area | Was | Now |
|---|---|---|
| Set-Up's DashBoard button | "not built yet" box | opens the DashBoard |
| DashBoard panels | n/a | 2 x 2 panels that scroll; three graphs (Brand Wise Stock, Date Wise Profit Analysis, Brand Wise Sales) and an item sales grid (TOTALVALUE, WAREHOUSENAME, SALESQTY, SALESPRICE, NAME, SMESUNIT, CNAME, BARCODE) from the store's own sales and stock |
| DashBoard tiles | n/a | per graph: view large (Graph View Setting), change chart type, copy figures, 3D on / off; per grid: export to CSV, fit columns; top: choose the panel graphs, period, refresh (F5) |
| Resize | n/a | resizable and can be maximized (0229) |
| Set-Up's About Us button | a two-line box | About Us window: header with the SmartPOS logo, "SmartPOS v1 for single cash register", copyright year, All Rights Reserved; License Agreement button; Email, Website, Product Version, Computer Id; copyright warning |

## Still different / guessed
- The three top tiles and what each panel tile does are guesses from their pictures; the panel tiles are redrawn.
- The DashBoard period is the last 30 days until changed (guess; the shot does not show it).
- About Us shows SmartPOS's own names. Email `support@smartpos.example` and website `https://www.smartpos.example` are placeholders until the user gives real ones.
- Computer Id is worked out from the computer's name, so it differs from the reference's.

### From the coverage check (15 Dec 2026, unverified)
- DashBoard tile icons are probably blank (ui-review 4.1); About Us is built.
Full table: `hdpos-coverage.md`.
