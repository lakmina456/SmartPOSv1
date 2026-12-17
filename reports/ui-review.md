# SmartPOSv1 user interface review

Date: 2026-12-15. Code reviewed: commit 3093525 (working tree as found).
Reference: `HDPOS_Investigation/screenshots`, `HDPOS_Investigation/button_audit`, `HDPOS_Investigation/behaviour_map`.

How this was done: by reading the code and comparing it with the HDPOS screenshots and the
parity screenshot in `behaviour_map/_parity_qa_2026-12-13/00_main.png`. Nothing was built or run,
so every finding is unconfirmed until someone checks it on Windows. No code was changed.

Labels used on every item:

- **Effort:** S = under an hour, M = a few hours, L = a day or more.
- **Keeps match:** the fix makes SmartPOS closer to HDPOS, or does not change what HDPOS users see.
- **Departs (optional):** the fix would look or act differently from HDPOS. These are ideas only,
  never must-dos, because the channel goal is an exact match.

Items already listed in `reports/main-billing-gap-list.md`, `reports/behaviour-map-gap-list.md` or
the "Known gaps" part of `REVIEW.md` are not repeated unless there is something new to add.

---

## Top 10, ranked by daily-use impact and effort

| # | Problem | Where | Effort | Match |
|---|---------|-------|--------|-------|
| 1 | Unknown barcode or item code only shows small red status text, no box | Main billing, `ViewModels/BillingViewModel.cs` | S | Keeps match |
| 2 | Icons on tiles built by `FormBits.Tile` are probably blank | DashBoard, Category Tree, Purchase Order, Price Lists | S | Keeps match |
| 3 | Esc does not close the Add/Edit Item form, though its help text says "Esc : Cancel" | `Views/ItemFormWindow.xaml(.cs)` | S | Keeps match |
| 4 | Message boxes look different from HDPOS (bold text, wide, wrong icon, no &Yes/&No) | `Views/MessageWindow.xaml(.cs)` | S–M | Keeps match (one part optional) |
| 5 | Big dialogs run off the screen on 1366x768 or at 125–150% Windows scaling | Item form, Composite Sales Return, Make Payments, GRN, Invoice Details, Receive Payment | M | Keeps match |
| 6 | Sales Executive picker is missing on the main screen, Pay Now and Pictorial Billing | `MainWindow.xaml`, `Views/PayNowWindow.xaml` | S | Keeps match |
| 7 | Text in dialogs is softer than HDPOS's sharp text | All windows except `MainWindow` | S | Keeps match |
| 8 | "Save & Print Estimate (Alt F11)" button caption is cut off at the top | `Themes/Theme.xaml` ActionButton | S | Keeps match |
| 9 | Any unexpected error closes the app and loses the bill on screen | `App.xaml.cs` | S | Keeps match (no visual change) |
| 10 | About 120 settings and 20 Set-Up modules do nothing yet | `Models/AppSettings.cs`, `Views/SetUpWindow.xaml.cs` | M–L | Keeps match |

Suggested order of work: 1, 3, 8, 2, 7, 9, 6, 4, then 5 and 10.
Items 1, 2, 3, 7, 8 and 9 are each a few lines.

---

## 1. Main billing screen

Reference: `screenshots/01_Main_Billing_Screen/0001_Main_Invoice_Screen_Overview.jpg`.
Overall the layout, toolbar, grid and right panel are very close to HDPOS in the parity shot.
The problems are mostly behaviour.

### 1.1 Unknown barcode or code gives no box (Top 10 #1)
- **What's wrong:** When the cashier scans a code that isn't found, `BillingViewModel` calls
  `SetError`, which only writes red text in the status bar. A cashier looking at the customer or
  the scanner will miss it, and the item is simply not added. The setting
  `inv.warn_not_found` ("Warn when item not found on POS Main", default on) exists in
  `Models/AppSettings.cs` and the Settings dialog but nothing reads it. AGENTS.md also says refused
  actions should show a modal Information or Error box.
- **Fix:** When the code is not found and `inv.warn_not_found` is on, show the Information box
  (OK only) and put the focus back in the Barcode box with the text selected. Keep the status text
  as well. Do the same for "Not For Sale" and the "select an item first" messages that are
  status-only today.
- **Effort:** S. **Match:** keeps match (HDPOS warns by default).
- **HDPOS reference:** `button_audit/screenshots/01_Main_Billing_empty_invoice/001_Change_Quantity_F2__Information.png` for the box style.

### 1.2 Sales Executive `...` button is "not built yet" (Top 10 #6)
- **What's wrong:** The `...` beside Sales Executive runs `NotBuiltCommand` in `MainWindow.xaml`.
  The same picker is disabled in Pay Now (`Views/PayNowWindow.xaml` line 95, tooltip "Sales
  executive list is not built yet") and missing in Pictorial Billing (BM-12).
- **Fix:** `SalesReturnViewModel` (around line 666) already opens a "Select Employee" list through
  `DialogService.PickName`. Move that into one shared method and use it in all three places.
- **Effort:** S. **Match:** keeps match.
- **HDPOS reference:** `05_Test_Sale_Workflow/0034_Pay_Now_F8_open.jpg`, `01_Main_Billing_Screen/0019_Pictorial_Billing_Maximized.jpg`.

### 1.3 "Save & Print Estimate (Alt F11)" caption is clipped (Top 10 #8)
- **What's wrong:** The ActionButton template in `Themes/Theme.xaml` sets `LineHeight="14"` on its
  TextBlocks. The three-line 8.5pt caption does not fit, and the top line is cut off in the parity
  shot. HDPOS shows all three lines.
- **Fix:** Remove the fixed LineHeight (or set `LineStackingStrategy="BlockLineHeight"` with a
  value that fits three lines), and check the other two-line captions still sit in the same place.
- **Effort:** S. **Match:** keeps match.
- **HDPOS reference:** `01_Main_Billing_Screen/0001_Main_Invoice_Screen_Overview.jpg` compared with `behaviour_map/_parity_qa_2026-12-13/00_main.png`.

### 1.4 Grid gets a sideways scroll bar below 1920 wide
- **What's wrong:** The grid columns in `MainWindow.xaml` are fixed (44, 181, 79, 100, 189, 171,
  150) plus Item Name with a minimum of 200. On a 1366 wide screen about 1085 pixels are left for
  the grid, but the columns need 1114, so a horizontal scroll bar appears and Item Name (22pt
  bold) shows only a few characters. Many shops use 1366x768 POS screens.
- **Fix:** Keep today's widths at 1920. Below that, scale the fixed columns down in proportion
  (for example a converter on the window width), so Item Name always gets most of the space.
- **Effort:** M. **Match:** keeps match at 1920; a departure only on smaller screens, which HDPOS
  screenshots don't show.

### 1.5 Keyboard flow gaps
- **What's wrong:** Only the four header boxes have a TabIndex. The Customer and Sales Executive
  boxes have none, so Tab may jump in an order that differs from HDPOS. F9 is unused and Delete is
  not mapped to Remove Item (F4). When the grid has focus, a barcode scan types into the grid
  instead of the Barcode box.
- **Fix:** Set TabIndex on every header box in the HDPOS order. Check in HDPOS whether Delete
  removes a line and whether typing in the grid jumps to the Barcode box; copy what it does.
  Sending printable keys from the grid to the Barcode box is a common POS behaviour.
- **Effort:** S (after checking HDPOS). **Match:** keeps match if copied from HDPOS; otherwise departs (optional).

### 1.6 Customer "mandatory" check is easy to pass
- **What's wrong:** `CustomerMissing` passes as soon as any text is typed in the Customer box,
  even if it matches no customer.
- **Fix:** Require a picked customer when the setting asks for one, or show the customer picker
  with the typed text filled in.
- **Effort:** S. **Match:** check HDPOS first; it likely keeps match.

### 1.7 Exit and Switch User with an open bill
- **What's wrong:** Not yet compared with HDPOS: what happens on close or Switch User when there is
  an open bill or held invoices.
- **Fix:** Test in HDPOS, then copy its confirm message if it has one.
- **Effort:** S. **Match:** keeps match.

### 1.8 Estimate print asks for a printer every time
- **What's wrong:** Estimate printing (`InvoicePrint.cs`) shows `PrintDialog` each time, while
  invoice printing uses the default printer through `ReportRunner`.
- **Fix:** Use the same printer path for both, unless HDPOS also asks for estimates.
- **Effort:** S. **Match:** check HDPOS; likely keeps match.

---

## 2. Message boxes and dialogs

### 2.1 Message box style differs from HDPOS (Top 10 #4)
- **What's wrong:** `Views/MessageWindow.xaml` uses bold message text, a minimum width of 380 and
  a Segoe MDL2 glyph. HDPOS uses regular text, a compact box sized to the text, the classic Windows
  icons, and `&Yes` / `&No` with underlined letters. `MessageKind` has only Info, Question and
  Warning, so `BillingViewModel.Notify` shows the info icon even when the title is "Error"; HDPOS's
  Error box has no icon.
- **Fix:** Regular weight text, smaller minimum width, `SystemIcons.Information/Question/Warning`
  images, add `MessageKind.Error`, and access keys `_Yes` / `_No` so Y and N work.
- **Effort:** S–M. **Match:** keeps match.
- **Optional departure:** HDPOS makes Yes the default button on confirms. SmartPOS makes No the
  default, which is safer against a stray Enter on "Remove item?". Keeping No as default is a
  departure; your call.
- **HDPOS reference:** `button_audit/screenshots/01_Main_Billing_empty_invoice/004_Pick_Held_Invoice_F7__Error.png`, `.../001_Change_Quantity_F2__Information.png`, `button_audit/screenshots/02_*/007_Remove_Item_F4_answer_No__Confirm.png`.

### 2.2 Item form ignores Esc (Top 10 #3)
- **What's wrong:** `Views/ItemFormWindow.xaml` shows "Esc : Cancel" in its help text, but its
  Cancel button has no `IsCancel="True"` and there is no Escape handler. It is the only DialogBase
  window found without Esc handling. It also closes without asking when there are unsaved changes.
- **Fix:** Add `IsCancel="True"` to the Cancel button. Check whether HDPOS asks "discard changes?"
  and copy that if so.
- **Effort:** S. **Match:** keeps match.
- **HDPOS reference:** `07_Items/0054_Add_New_Item_Form.jpg`.

### 2.3 Tab order in hand-placed (Canvas) forms
- **What's wrong:** Item form (115 placed controls), GRN (87), Bulk Edit (81), Invoice Details (79)
  and Stock Document (51) use absolute positions with no TabIndex. Tab follows XAML order, which
  jumps backwards in places (2 to 4 jumps per form), so Tab may not follow the screen.
- **Fix:** Tab through each in HDPOS and set TabIndex to match.
- **Effort:** M. **Match:** keeps match.
- **HDPOS reference:** `07_Items/0057_Add_New_Item_Filled_TEST_item.jpg`, `08_GRN_Purchase/0062_New_GRN_Maximized_empty.jpg`.

---

## 3. Small screens and Windows scaling (Top 10 #5)

- **What's wrong:** At 1366x768 the usable height is about 728 pixels. These windows are taller:
  Item form about 770 with its window frame (NoResize, and its Create and Cancel buttons sit at
  Top 705, so they fall off screen), Composite Sales Return 800, Make Payments 735, GRN and Invoice
  Details 760, Receive Payment 716. At 125% or 150% Windows scaling the same happens on 1920x1080.
  `REVIEW.md` already says to test scaling; this names the windows.
- **Fix:** In `DialogBase`, after the window measures itself, if it is taller or wider than the
  screen work area, wrap the content in a ScrollViewer (or scale it down with a Viewbox) and
  centre it. No change at full HD and 100%.
- **Effort:** M. **Match:** keeps match at the screenshot size.

---

## 4. Set-Up, Settings and DashBoard

### 4.1 Blank tile icons from `FormBits.Tile` (Top 10 #2)
- **What's wrong:** In `Views/SetUpForms.cs`, `FormBits.Tile` sets the button's `Content` to an
  `Image` object. The `WindowToolTile` style's template binds `Image.Source` to `Content`, which
  expects a path string, so the icon is probably blank, and no `Tag` is set for the `_off`
  (disabled) icon. Callers: DashBoard and About (9 tiles), Category Tree (4), Purchase Order form
  (5), the chart control, and the Price Lists side pane (4). `RecordManagerView.AddTile` does it
  correctly (path string plus Tag).
- **Fix:** Pass the icon path string as Content and set Tag like `AddTile`. Confirm on Windows.
- **Effort:** S. **Match:** keeps match.
- **HDPOS reference:** `21_Dashboard_About/0228_Dashboard_Open.jpg`.

### 4.2 Settings that do nothing (Top 10 #10)
- **What's wrong:** There are 131 setting keys; only a handful are read by the app. Users can
  change about 120 options and see no effect.
- **Fix:** Wire the billing ones first (warn when not found, customer mandatory, print copies,
  rounding, stock warnings). Until a setting works, show it disabled with a "not built yet"
  tooltip so nobody relies on it.
- **Effort:** L overall, S per setting. **Match:** keeps match (disabling is a small temporary departure).
- **HDPOS reference:** `19_Settings/0169_Invoice_Settings_Page1.jpg` to `0172_*`.

### 4.3 Placeholder Set-Up modules
- **What's wrong:** 20 Set-Up tiles open the placeholder page: packages, exchange items, finance
  agencies, penalties, coupons, appointments, dining tables, customer receipts, make plans,
  customer items, data movement, gift cards, make/break, loyalty points, notes, labels, CR
  sessions, wish lists, transfer data, round offs. This is expected for the UI-first plan, but
  worth ranking: coupons, gift cards, loyalty points and round offs touch billing every day.
- **Effort:** L each. **Match:** keeps match.
- **HDPOS reference:** `06_SetUp_Hub/0047_SetUp_Page1_Maximized.jpg` to `0050_*`.

### 4.4 Built-in waits
- **What's wrong:** `InitializingWindow` shows a 350 ms "checking access" flash every time a Set-Up
  function opens, and Backup/Restore wait 450 ms on purpose.
- **Fix:** Keep them if HDPOS really pauses (matches the feel). Shortening them is an optional
  departure that makes the app feel faster.
- **Effort:** S. **Match:** keeping keeps match; shortening departs (optional).

---

## 5. Cross-cutting

### 5.1 Text sharpness (Top 10 #7)
- **What's wrong:** Only `MainWindow` sets `TextOptions.TextFormattingMode="Display"`. Every dialog
  and Set-Up page uses WPF's default, which looks softer than HDPOS's sharp Windows text,
  especially at the small 8–11pt sizes used everywhere.
- **Fix:** Set it once in the `DialogWindow` style (or on every window through an app-level style).
- **Effort:** S. **Match:** keeps match.

### 5.2 No safety net for crashes (Top 10 #9)
- **What's wrong:** `App.xaml.cs` has no `DispatcherUnhandledException` handler, so any unexpected
  error closes the app and the bill on screen is lost.
- **Fix:** Add the handler: write the error to a log file, show the Error box, and keep the app
  open when it is safe to.
- **Effort:** S. **Match:** keeps match (no visual change).

### 5.3 Everything runs on the screen thread
- **What's wrong:** There is no async code at all. That is fine with in-memory data, but once a real
  database or printer queue is added, searches, saves and printing will freeze the screen.
- **Fix:** Plan async loading for list screens and printing when the data layer arrives.
- **Effort:** M later. **Match:** keeps match.

### 5.4 Colours and fonts written directly in code
- **What's wrong:** About 181 colour values are written directly instead of using `Theme.xaml`
  keys (most in `ChartControl.cs` 36, `SettingsDialogs.cs` 21, `ItemFormWindow.xaml` 18,
  `ReportLayoutDesigner` 14). Font sizes vary a lot (11, 11.3, 12, 22 and others). 21 XAML files
  define their own small local styles with the same names (`L`, `Lookup`, `Box`).
- **Fix:** Move repeated colours and sizes into `Theme.xaml` keys, as AGENTS.md asks, a file at a
  time when each screen is touched. Merge the repeated local styles.
- **Effort:** M. **Match:** keeps match (no visual change if values are kept).

### 5.5 Repeated helper code
- **What's wrong:** Tile and label builders are written several times (`AccessRightsView`,
  `MakePaymentsView`, `FormBits`, the sticker sheet green button). Item 4.1 is a bug that exists
  because of this.
- **Fix:** One shared tile and label helper, based on `RecordManagerView.AddTile`.
- **Effort:** M. **Match:** keeps match.

### 5.6 Contrast and touch size (optional departures)
- **What's wrong:** Some text is hard to read: grid header text about 2.4:1, Alt key hints about
  2.8:1, white on the gold Total about 2.3:1 (4.5:1 is the usual readable minimum). Lookup `...`
  buttons are 24x18, small for a touch screen. All of these match HDPOS exactly.
- **Fix:** Only if you want to improve on HDPOS: darker header text, a darker Total colour, larger
  lookup buttons on touch screens.
- **Effort:** S. **Match:** departs (optional).

### 5.7 Icon font
- **What's wrong:** Some icons use the Segoe MDL2 Assets font, which exists on Windows 10 and 11
  but not on Windows 7 or 8 machines, which some shops still run.
- **Fix:** Use the redrawn PNG icons where possible, or confirm Windows 10+ is the minimum.
- **Effort:** S. **Match:** keeps match.

---

## Things checked that are fine

- No `MessageBox.Show` calls; every box goes through `MessageWindow`.
- Windows that don't use `DialogBase` (Initializing, Message, Print Preview, Pictorial, Set-Up,
  Report Result) all handle Esc.
- No HDPOS branding in the app (one code comment only).
- Main screen fits 768 pixels tall.
