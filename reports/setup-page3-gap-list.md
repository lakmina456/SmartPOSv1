# SmartPOSv1 Set-Up page 3: gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/18_SetUp_Page3/` (0158-0167, 0205-0212).

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).

| Ref | Screen | SmartPOSv1 file | State |
|---|---|---|---|
| 0158, 0161-0163 | Offers, Add New Offer, Manage Offer Type | `SetUpListSpecs.Offers()`, `OfferTypes()`, `Views/SetUpForms.cs` `OfferWindow` | new |
| 0159 | Tax Management | `Views/SetUpPages34.cs` `TaxManagementView` | new (was the 0056 tax manager window) |
| 0160 | Banks | `SetUpListSpecs.Banks()` | new |
| 0164 | Bank Accounts | `SetUpListSpecs.BankAccounts()` | new |
| 0165 | Daily Sales | `Views/SetUpPages34.cs` `DailySalesView` | new |
| 0166 | Profit & Loss (item wise) | `Views/SetUpPages34.cs` `ItemProfitLossView` | new |
| 0167 | Document Notes | `SetUpListSpecs.DocumentNotes()` | new |
| 0168 | Settings | `Views/SettingsDialogs.cs` (see `settings-gap-list.md`) | new |
| 0205 | Estimates | `SetUpListSpecs.Estimates()` | new |
| 0206 | Deliveries | `SetUpListSpecs.Deliveries()` | new |
| 0207 | SMS | `SetUpListSpecs.Sms()` | new |
| 0208 | Databases | `SetUpListSpecs.Databases()` | new |
| 0209 | Access Requests | `SetUpListSpecs.AccessRequests()` | new |
| 0210 | Schedules | `SetUpListSpecs.Schedules()` | new |
| 0211 | Tax Structures | `SetUpListSpecs.TaxStructures()` | new |
| 0212 | Companies | `SetUpListSpecs.Companies()` | new |

## Fixed
| Area | Was | Now |
|---|---|---|
| Page 3 functions | "not built yet" page, Tax Management opened the 0056 window | each opens its page inside Set-Up |
| Tax Management (0159) | n/a | Business Locations on the left; Taxes with Default Value and this location's Override Value; add (opens the tax manager), edit override, view, remove override |
| Daily Sales (0165) | n/a | sales per invoice for the chosen location and time range, green "Total Amount" line, Export to Excel (CSV) |
| Profit & Loss item wise (0166) | n/a | every item with sales, purchase and difference, 25 per page with Next Page |
| Offers (0158, 0161) | n/a | offer list and Add New Offer form with the offer types of 0162 / 0163 |
| Tax Structures (0211) | n/a | the tax structures of the tax catalog (for example GST@5 = CGST@2.5 + SGST@2.5) |
| Deliveries (0206) | n/a | bills with delivery; the truck tile marks one as delivered |

## Still different / guessed
- Tax Management's last two tiles (red arrows: copy the overrides to every location; %: clear all overrides) are guesses at what the reference tiles do.
- Tax overrides are saved per location but billing still uses the item's own tax rate.
- Daily Sales' print tile says "not built yet". With Time Range unticked the page shows today (guess).
- Offers are saved and listed; billing does not apply them yet.
- SMS, Databases, Schedules, Access Requests and Companies are lists with seeded rows; sending SMS, changing database, running schedules and approving requests are not built (their tiles say so).
- Estimates is a list with seeded rows that can be edited; converting one to an invoice, printing, PDF, email and SMS are not built, and the billing screen's Estimate key is still "not built yet".

### From the behaviour map (13 Dec 2026, unverified)
- Set-Up deep pass, page 3: tile names not found for Databases (3), Daily Sales (3), Offers (3), Schedules (2), Tax Structures (2), Banks (Manage Bank Reconciliation), Companies (Manage Logins), SMS (Reply). Full table in `behaviour-map-gap-list.md`.

### Closed or changed upstream (14 Dec 2026, 3093525, unverified here)
- Estimates opens `EstimateManagerView` with two seeded estimates; Convert Estimate To Invoice was run on Windows (2 rows to 1, E-044). The line above about converting not being built is out of date. Printing, PDF, email and SMS are still not built.
