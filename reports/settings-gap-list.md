# SmartPOSv1 Settings: gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/19_Settings/` (0168-0204).

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).
Every dialog is described as data in `Views/SettingsDialogs.cs` and drawn by `SettingsWindow`; values are kept in
`Models/AppSettings.cs` (defaults = the values the shots show). Apply (F8) saves and writes an event log line;
Cancel / Esc closes without saving.

| Ref | Screen | SmartPOSv1 |
|---|---|---|
| 0168 | Settings hub, 27 buttons | `SettingsHubView` (180 x 36 buttons, three columns, blue icon squares `sg_*.png`) |
| 0169-0172 | Invoice Settings, Page1 / Page2 / Page3 / Customer Display Settings | `SettingsDialogs.Invoice()` |
| 0173 | Printer Setting | `"printer"` |
| 0174 | Currency Setting (with live samples) | `Currency()` |
| 0175, 0176 | Technical Settings, Application / Database tabs | `Technical()` |
| 0177-0184 | General Settings, eight tabs | `General()` |
| 0185 | Date Format Setting (live samples) | `"date"` |
| 0186 | Backup Setting (folder picker) | `"backup"` |
| 0187 | Email Setting Manager | `SetUpListSpecs.EmailSettings()` |
| 0188 | Weighing Scale Setting | `SerialDialog(...)` |
| 0189 | Code Format (sample code worked out) | `CodeFormat()` |
| 0190-0194, 0204 | Manage FA / Item / Customer / Supplier / Customer Item / TimeToken User Field | `SetUpListSpecs.UserFields(...)` (Appointment and Employee Fields use the same page; no shot of them) |
| 0195 | Rearrange | the Setup Button Reorder Manager built earlier |
| 0196 | Cloud Settings | `"cloud"` (Close only) |
| 0197 | Pole Display Setting | `PoleDisplay()` |
| 0198 | User Interface Setting | `UserInterface()` (colour lists with swatches, Factory Reset) |
| 0199 | Online Shop Settings | `"online_shop"` |
| 0200 | Financial Account Settings (Change... picks an account) | `FaSetting()` |
| 0201 | Category Tree Manager | `CategoryTreeWindow` |
| 0202 | Send Sms Setting | `Sms()` |
| 0203 | Additional Licenses | `AdditionalLicensesWindow` |

## Settings the app now acts on
| Setting | Effect (in `ViewModels/BillingViewModel.cs`) |
|---|---|
| Show warning for negative stock | the negative stock warning shows only when ticked (on by default, as before) |
| Show warning when sales price is less than purchase price | new warning when an added line's price is below the item's cost |
| Show warning when item expiration date is earlier than today | new warning for an expired batch |
| Use Customer Group Price | when unticked, choosing a customer no longer re-prices lines by the customer group |
| Is Customer Mandatory | Pay Now and Express Pay refuse to save without a customer ("Error" box) |
| Number of invoices to print | Pay Now with Print prints that many copies |
| Show Returnable Amount PopUp | Pay Now shows the returnable amount box only when ticked |
| Show Invoice Express Pay Warning | Express Pay asks to confirm first |
| Print Invoice In Express Pay | Express Pay prints the invoice (on by default, as in the shot; it warns when no invoice report is set) |
| Default payment mode of Express Pay / Ask for payment mode | the mode saved on an Express Pay invoice, or a Cash / Card / Cancel question |

## Still different / guessed
- Every other setting is saved and shown again but changes nothing yet: the app has no matching behaviour (printers, scales, pole display, SMS gateway, online shop, cloud sync, database tools, translation, fonts, grid colours, code formats, financial year, back date, labels).
- Currency and date formats are saved but the screens still use the system format.
- Group header and item text colours are read from the shots by eye; the exact shades are guesses.
- Invoice Settings Customer Display: only the Idle tab is drawn; In Progress and Complete are not.
- Gateway Password (0202) is not stored; the dialog says so instead of showing a password box.
- Additional Licenses (0203): the Computer Id is worked out from the computer's name; no key is ever accepted.
- Change Logo, Change Font, Install Sql Server, Convert Database To SQL, Sync and the eShop buttons say "not built yet".
- Long tabs (General > Application, Invoice > Page1) scroll where the reference fits on screen, because WPF text is slightly wider.
