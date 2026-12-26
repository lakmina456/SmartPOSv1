# SmartPOSv1 Settings: gap list

## Deep pass, 17 Dec 2026 (against `HDPOS_Investigation/screenshots/19_Settings_Deep`, REVIEW F126-F131)

Not run, so **untested** until built and opened on Windows. The project compiles here with 0 errors and 0 warnings.
Form tiles and their child dialogs are now drawn by `SettingsFormWindow` from the generated `Views/SettingsLayouts.cs`
(captured window coordinates). The older table below (13 Dec, `19_Settings`) describes the earlier `SDialog` version,
which is now only a fallback.

| Tile | Capture | SmartPOSv1 now |
|---|---|---|
| 01 Invoice | 821 x 796, Page1-3 + Customer Display Settings | same layout; Search with Stock Settings and Select Tax Definition open; Use Only Manual Discount popup |
| 02 Printer | 508 x 234, five report picks | same; each "..." opens Report Navigator listing SmartPOS reports |
| 03 Currency | 586 x 537 | same; live samples for amount, price, quantity and both symbols; Change Font opens a font list |
| 04 Technical | 994 x 604, Application / Database | same; folder "..." buttons; cache and Auto Rebuild Index rules |
| 05 General | 891 x 678, eight tabs | same; tax picks open Select Tax Definition, unit picks list units; two captured popups |
| 06 Date | 268 x 222 | same; live date and time samples |
| 07 Backup | 577 x 209 | same; folder shows the saved folder, Change... opens the Windows folder dialog |
| 08 Email | 713 x 573 manager | `EmailSettings()` page at the captured size |
| 09 Weighing Scale | 327 x 412 | same; port settings follow "Weighing scale used while selling" |
| 10 Code Format | 450 x 442 | same; sample code worked out; location "..." opens Business Location Manager; Change opens Change Fiscal Year |
| 11-15, 24, 26, 27 Fields | 904 x 448, 898 x 442, 768 x 411 managers | `UserFields(...)` pages at the captured sizes and column widths |
| 16 Rearrange | 900 x 730 | the Setup Button Reorder Manager built earlier (size not changed) |
| 17 Cloud | 494 x 459 | same; Change... opens Online Shop Server URL (saved as `shop.url`) |
| 18 Pole Display | 520 x 666 | same; Advance Settings... opens Pole Display Advanced Settings |
| 19 User Interface | 847 x 605 | same; colour squares, font buttons, tool-size tiles, Factory Reset, SmartPOS preview grid |
| 20 Online Shop | 577 x 557 | same; seven child dialogs open; delivery slot Clear buttons |
| 21 FA Setting | 466 x 407 | same; Change... asks the captured Confirm, then picks an account |
| 22 Category Tree | 830 x 464 | `CategoryTreeWindow` at the captured size |
| 23 SMS | 684 x 652, three tabs | same; device, gateway and POST rules per tab |
| 25 Additional Licenses | 609 x 205 | same; Apply shows the licence errors |

### Guessed or not built (deep pass)
- Customer Display "InProgress" and "Complete" tabs: the capture shows only the tab headers, so these pages are empty.
- Pole Display measured-item lines: which captured value belongs to which of the two lower boxes is a guess
  (`[Name]` first, the total / price / unit template second).
- Code Format sample: the order location prefix + template + document prefix + number, and the template tokens
  (dd, MMM, CASHREGISTER, FISCAL YEAR) are worked out by us; the capture shows one sample only.
- The system Font dialog and Browse For Folder are not copied: a font list (437 x 348) and the Windows folder dialog
  are used. Font size and style are kept as they were.
- Picker columns (tax name / % / type, location / prefix, report name / group / description) are ours; the capture
  shows the grids empty.
- Report Navigator's "Report Def Groups" list and its filter boxes are drawn but do not filter yet.
- Grandchild dialogs (Add / View user field, Item Unique name Template, No Selection, banner and payment gateway
  sub-dialogs) are generated in `SettingsLayouts.cs` but not opened; the Fields managers keep their own add form.
- Buttons whose work is not built (Delete All Cache, Update all picture location, CleanUp Logs, Reduce Database Size,
  Rebuild Indexes Now, Sync Data / Images, Refresh Preview, Take Picture and the like) say "... is not built
  yet." Customer Display Apply only reports the chosen register.
- Fonts and tab order were not captured; the dialogs use the app font at 11 and the order of the capture's table.
- Most new settings are saved but change nothing in the app yet (only the keys listed under "Settings the app now acts
  on" below are read).

## First pass, 13 Dec 2026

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
| Number of days to hold invoice | Held Invoice lists the bills of the last days (0 = all); older ones are kept and counted under the list (E-144) |
| Print Token on Hold Invoice / Print Token for Removed Items | prints a token slip on hold / on Remove Item (E-144) |
| Max Items can be removed from Sales Invoice | refuses Remove Item above the number (0 = no limit) (E-144) |
| Always ask for quantity / price change once item is added | opens the quantity / Change Price window after each item (E-144) |
| Is Sales Executive Mandatory, Allow Invoice with Zero Grand Total | Pay Now and Express Pay refuse to save (E-144) |
| Show Measuring Unit, Item Description, MRP Column, Show HSN Code While Billing | columns of the billing grid (E-144) |
| Show Express Pay Button, Show Offer Details, First Control on Billing Window | hides the button and F5; opens the offer panel at start; where the cursor goes (E-144) |
| Accept Barcode / Search Code in Item Name | what the Item Name box searches (E-144) |
| Default payment mode | the tab Pay Now opens with (E-144) |
| Add Every Invoice Item as a New Line Item | no merging with an equal line (E-144) |
| While Showing purchase price add % Amount | added to the costs in Show Purchase Price (E-144) |
| Number of Receipts Payment to Print (General) | copies of a Receive Payment receipt (E-144) |
| Phone Number Length, Update Existing Customer Database | mobile numbers are unique by their last digits; the button cuts the stored numbers (E-145) |
| Use Max Back Date Period (days or day of month) | GRN, purchase return, stock documents and the date of a sales return or cash transfer (E-145) |
| Number of days for Sales Return | an older invoice cannot be returned against (0 = no limit) (E-145) |
| Default Credit Limit for Customers | the limit of a customer with "Use System Default Credit Limit", once it is above 0 (E-145) |
| Show Warning for Negative Stock in Transfer | asks before a stock transfer takes a warehouse below zero (E-145) |
| Allow Creation of Items with Zero MRP | off: Add Item and Upload Items refuse an MRP of 0 (E-145) |
| Specify Order To Scan From Barcode | the order the Barcode box tries barcodes and batch numbers in (E-146) |
| Change Logo / Remove Logo | the store's picture in place of the cart badge on the billing header (E-147) |
| Apply Additional Charges, Apply Additional Tax, Default Additional Tax | Freight, Packing and Additional Tax on Pay Now (E-149) |
| On Screen Numpad Keyboard | the Keypad opens on a click on a number box (E-151) |
| Calculate Sales Executive Commission on Grand Total with Additional Charges | the invoice executive's commission, with or without the charges (E-153) |
| Change Price On Enter Key | Enter on the bill or an empty entry box opens Change Price (E-152) |
| Allow Duplicate Supplier Invoice Number in GRN | off: a saved GRN may not repeat the supplier's invoice number (E-152) |
| Default Sales / Purchase Tax and Unit | filled in on a new item (E-152) |
| Allow to Add Discount in GRN with No Effect on Purchase Price | "Discount Amount" under the GRN totals, posted to Purchase Discount A/c (E-150) |
| Allow to Pay Additional Charges in GRN to Supplier | charges kept out of the GRN totals, "Apply To Supplier Payment", Purchase Freight A/c (E-150) |

## Still different / guessed
- Every other setting is saved and shown again but changes nothing yet: the app has no matching behaviour (printers, scales, pole display, SMS gateway, online shop, cloud sync, database tools, translation, fonts, grid colours, code formats, financial year, back date, labels).
- Currency and date formats are saved but the screens still use the system format.
- Group header and item text colours are read from the shots by eye; the exact shades are guesses.
- Invoice Settings Customer Display: only the Idle tab is drawn; In Progress and Complete are not.
- Gateway Password (0202) is not stored; the dialog says so instead of showing a password box.
- Additional Licenses (0203): the Computer Id is worked out from the computer's name; no key is ever accepted.
- Change Logo, Change Font, Install Sql Server, Convert Database To SQL, Sync and the eShop buttons say "not built yet".
- Long tabs (General > Application, Invoice > Page1) scroll where the reference fits on screen, because WPF text is slightly wider.

### From the behaviour map (13 Dec 2026, unverified)
- All 27 Settings children from `behaviour_map/25_Set_Up/deep/settings` have their titles and nearly every label in SmartPOS. Not found: `Copy setup layout from "login"`, `Apply date to existing records`, `Add all quantity in invoice for total quantity`, the Online Shop support sentence, and branded lines left out on purpose. Details in `behaviour-map-gap-list.md`.
