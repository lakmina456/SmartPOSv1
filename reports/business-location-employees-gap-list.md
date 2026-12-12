# SmartPOSv1 Business Locations, Employees and Access Rights (Set-Up): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/13_Business_Location_Employees/` (0091-0096).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.89 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0091 | Business Location Manager | `Views/BusinessLocationManagerView.cs` (new; `BusinessLocationManagerWindow` host; old XAML window deleted) |
| 0092, 0093 | Business Location form | form in `Views/BusinessLocationManagerView.cs` |
| 0094 | Employees | `Views/EmployeeManagerView.cs` (new Set-Up page) |
| 0095 | Employee form | form in `Views/EmployeeManagerView.cs` |
| 0096 | Access Rights | `Views/AccessRightsView.cs` (new Set-Up page) |
| data | locations, employees, logins, access rules | `Models/Inventory.cs`, `Services/StoreData.Inventory.cs` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Location Manager | picker window only | Set-Up page, four-line rows, the 0091 columns, Add / Edit / View / Delete |
| Location form | n/a | 839 x 794; Business Location Details (Company Name, Shop Name, the 0092 fields, Default Warehouse, Terms), picture, Document Settings, Additional Receipt Settings, Move Stock Setting, File Setting; Create (F8) on add |
| New location | n/a | adds its warehouse, its "-Stock Correction" warehouse and register "01 - {prefix} Main Drawer"; the shop name, prefix, warehouses and register name must be unique |
| Delete location | n/a | refused for the last location, or while it has invoices or returns (by its registers too), GRNs, supplier payments, stock documents, money in a register or stock moves |
| Employees | n/a | tiles, active / inactive / all, Show Images, the 0094 columns with 100 px picture rows, Employee List, CSV export |
| Employee form (0095) | n/a | 920 x 694; code with Define my own Code; Employee Details, Login Details (User Name with Check ID, password stored as a SHA-256 hash, Is Active), Address, Contact Info, Working Shift, Hour Rate, picture, Sales Commission, Spot Discount |
| Signed-in login | n/a | Admin cannot be deleted, renamed, made inactive or denied "Access Rights - Change" |
| Access Rights (0096) | n/a | login groups, logins, computer groups, computers, functionality groups and functionalities panes; Allow / Deny / Remove Rule; the rules grid with search and Delete; Set Password; the most exact rule wins (login over group, computer over computer group) |
| Icons | n/a | the ar_ tiles and the login person are redrawn in `Assets/Toolbar/make_icons.py` |

## Still different / guessed
- Employee tile names copy the Supplier strip (guesses). Not built: Upload, both mail tiles, Merge Employees, User Fields, Attachments, Take Picture with Attached Camera.
- The employee form's window-wide tabs (General Details / User Fields / Qualification / Attachments) are buttons.
- Department, Designation and Shift accept a typed new name (added to the list on save). A guess.
- Access Rights tile names come from the "Access Rights - ..." functionalities (guesses). Import / Reset tiles are not built. The context menu, double-click toggle and the Password pane's content are guesses.
- Access rules are stored and checked by `IsAllowed`, but the billing screen does not ask it yet; one sample Deny rule is seeded (Cashiers, Sales Invoice - Change Price).
- Location form: the picture has add / remove buttons that the reference lacks; Invoice Printer Settings sits after the Printer Setting box (left of it in the reference); Pin is on its own row (beside Country in the reference).
- Not built: printer, SMS, email and template settings, report formats, Additional Receipt Printers, Attachments.
- The City column of 0091 is a guess (cut off).
