# Settings of the original (HDPOS Smart V2)

Built from all 693 guide cards. Every line names the cards it comes from; open the card for page numbers.
Status words: **stated** (a guide says it), **inferred** (follows from several guides), **unknown** (no guide says).

## 1. Where settings live

| Level | What is set there | How it is reached | Cards |
|---|---|---|---|
| Database, whole system | General Settings tabs, Invoice Settings, Code Format, FA Settings, Currency, Date Format, Email Settings (system), SMS Settings, Category Tree, Item/Customer/Supplier fields | Set-Up page 4 > Settings (System Setting window with buttons Invoice, Printer, Currency, Technical Settings, General, Email Settings, Weighing Scale, Code Format, FA Fields, Item Fields, Customer Fields, Supplier Fields, Rearrange, Online Shop Synch, Customer Display, User Interface, Online Shop, FA Settings, Category Tree, SMS Settings, Appointment Fields, Additional Licences, Employee Fields, Time Token Fields) | D310 p2, D126, D130 |
| Business location | Prefix, start number, default warehouse, stock-correction warehouse, Document Settings profiles (Printer Setting, SMS Setting, Email Setting, Email Template Setting), Invoice Printer settings shortcut, Additional Receipt settings (second receipt printer, additional receipt printers), Move Stock of deleted invoices, File Setting (save invoice/return as file), Terms & Conditions, logo | Set-Up page 1 > Business Location (Shop (BL)) > Edit | D178, D266, D299, D362, D366, D377, D565, D602, D603, D680, D690 |
| Cash register | Number, name, prefix (must be unique for offline), login association, main/adjustment register, Need Cash Register Session To Login (employee), master cash register | Set-Up > Cash Register | D277, D297, D381, D389, D408, D684 |
| Login / employee | Access rights (functionality 1/0), functionality passwords, spot-discount limit, can approve SMS requests, can request reports by SMS, tool strip layout, Set-Up layout, advanced grid search conditions | Access Rights, Employee, Manage Tool Strip, Setup Button Reorder Manager | D372, D439, D468, D534, D573, D574, D677 |
| Machine (client) | Loading Document print settings (sequence printer), weighing scale / pole display ports, numpad, column sizes (remember after close), Search with Stock columns (unknown which level), printer drop-downs | Settings on that PC | D368 (stated per client), D379, D463, D535, D664 |
| Files on disk | HD.Settings.config (database connection: SQLite file or SQL Server catalog), HD.Settings.Config.Enc (encrypted copy), server address on client | C:\ProgramData\HDPOSsmartV2.SA, C:\inetpub\wwwroot\HDPOSServer | D615, D616, D683, D701 |

## 2. Settings that need a restart (stated)

Use India GST (D330, D499); Use Invoice Level Tax / Maintain separate tax for out of state (D330, D499, D642, D676); custom item/customer field definitions (D310, D662, D665); Use Loading Document (D368); Use Only Manual Discount (D441); Show Hold Note Panel (D661); Show Invoice Total Before Discount (D199); Apply Translation (D640); Enable Jio Money Interface (D663); toolbar size and colours (D455); currency symbol and decimals (D517, D604); access-rights changes (D372, D439, D574); company login access (D513); synchronisation licence key (D370, D686, D704); Close Database (D357); restore database (D571); Advance collection filter on cash register (earlier cards).
The original shows a "Restart?" box with Yes/No; No keeps the old value until next start (D310, D662).

## 3. General Settings (database level)

Tabs seen: Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer, Customer Item, GST (only with Use India GST), Loading Document, Penalty section, Pine Labs Device (when enabled) (D003, D126, D330, D368, D678).

- **Application**: Idle Time For Logout (minutes, e.g. 300), Startup windows, Remind Database Backup, Login Only With Password (PIN), Financial Year, Weighing Scale Barcode Sticker settings (prefix length, item barcode length 4-9, checksum, qty length, decimals, presets Phoenix / EAN-13), Back Date limit (Use Back Max Date Period: number of days or calendar date of month), On Screen Numpad (show when no keyboard / always / never), Use Multiple Types of Food Coupons (D162, D391, D473, D474, D483, D664).
- **Advance Functionalities**: Use India GST, Support Advance Tax Structure, Enable Advance Booking Management (default on), Use Container Stock Transfer, Use Loading Document, Apply Translation, Enable Pine Lab Device, Enable Jio Money Interface, Use Multiple Credit Card Terminal(s), Use Multiple Types of Card (D225, D265, D327, D330, D358, D368, D479-D481, D640, D663, D678).
- **Item Definition**: Use Alternate Barcode In Items (D315).
- **All Documents**: Issued Checks are Cleared Manually; Default Credit Limit for Customers; Customer Definition Phone Number Length (default 10, last-N-digit uniqueness); Specify Order To Scan From Barcode (Barcode, Custom Field Barcode, Alternate Barcode, Batch Number, Label Number) (D130, D464, D582, D607, D613, D692).
- **Label**: Item Label compulsory at Sales Invoice and Sales Return; Allow Label To Scan From Barcode; partial label match (D502, D583, D584).
- **Stock Transfer**: Allow Stock Transactions Between Companies; Allow To Keep Stock in Transit (D523, D632).
- **GST**: Invoice Tax: Use Invoice Level Tax, Maintain separate Tax for out of State for each Item (D330, D499).
- **Penalty**: Consider Fractional Days in Penalty Calculation (D342).
- **Peripheral** (All Documents page): Using Fiscal Printer; Use Attached Camera (D130).
- Other: warn to change HDAdmin password (D698); Adjust Cash register Prefixes and Document Number formats for Disconnected Terminal mode (D389).

## 4. Invoice Settings (database level unless noted)

Full Page 1 list (D004 p3, D127): Warnings (negative stock; sales price below purchase price; expired item), Operations (always ask quantity; always ask price change + mark down %; **Ask For Print Format And Printer On Every Print**; Ask For Email Template On Every Send; Ask For Hold Note; Change Price On Enter Key; Accept Search Code / Barcode in Item Name; Warn when item not found; **Number of invoices to print (1)**; Number of Customer Receipts to Print (1); Search with Stock Settings), Customer (Is Customer Mandatory [+ for selected cash register]; Use Customer Group Price; Email Invoice to Customer [+ Always Send Email]; SMS Invoice To Customer; Collect card/food-coupon commission from customer), Bottom Panels (Show Offer Details; Show Hold Note Panel; Show Dining Table Panel [+ mark table available on complete]), Invoice Screen Grid (measuring unit, description, MRP, item images), Totals (show total before discount; show basic amount; add all quantity; allow zero grand total; allow zero booking amount), Payment Settings (default payment mode Cash; show returnable popup; close popup after printing from Pay Now; round off to nearest 1; additional tax; additional charges; finance agency), **Invoice Express Pay Settings** (Show Express Pay Button; Show Invoice Express Pay Warning; **Print Invoice In Express Pay**; Default payment mode of Express Pay (Cash); Ask for payment mode in Express Pay; Show Express Pay Returnable Amount PopUp).
Page 2 (D005, D128, D612): Sales Executive (item-level panel, invoice-level, commission on grand total with additional charges), Invoice Delivery (ask for delivery information), Offer Setting (apply all offers on completion on current/all terminals), App Settings (Printer to Print Invoice from App), Invoice Token Settings (delete tokens on cancel; print token on hold; print token for removed items), Pictorial Billing settings, Use Only Manual Discount.
Tab 3: Customer Display Settings (D004).

## 5. Printing-related settings (all levels)

| Setting | Level | Effect | Cards |
|---|---|---|---|
| Printer Setting profile (Default_Laser, Default_Text = system, read-only; custom clones) | Business location | Document type → report format map (Sales Invoice, Estimate, Advance Booking, C.R. Session, Cash Register Amount Details, Cash Transfer, Change Price, Cheque, Customer Item, Customer Receipt, Delivery Challan, Dump Stock Correction, FA Transaction Document, Financial Account Transaction, Gift Card, Loading Document, Make Plan, more) | D565, D602, D690 |
| Invoice Printer settings | Business location | Shortcut to Edit Report Format for Sales Invoice | D603 |
| Older layout: Dot Matrix / Laser + Text/Laser format per document | Business location | Same idea in older version | D217 |
| Ask For Print Format And Printer On Every Print (off by default) | Invoice settings | When on, a dialog asks format and printer each time; when off the configured format prints directly | D004, D127 |
| Number of invoices to print | Invoice settings | Copies per invoice print (default 1) | D004 |
| Print Invoice In Express Pay | Invoice settings | Express Pay (F5) saves and prints at once | D004, D437, D677 |
| Print second receipt on different printer; Ask to print every time; Second Receipt Printer; Second Receipt Print Format; Number of second receipts | Business location | Second copy on a named printer | D178, D680 |
| Additional Receipt Printers (name, printer, report, copies, print as token, create as order token, items in collection, prefix, print on save, with invoice/estimate/advance booking, SMS) | Business location | KOT / extra copies routed per printer and per item collection | D377, D526, D527, D530, D614 |
| Loading sequence printer + report | Machine | Container sequence barcode | D368 |
| Cheque printing format | Bank account | Report for printed cheques; printer chosen on payment screen | D506, D529 |
| Printer drop-down in report parameter window | Each run | Reports and reprints choose printer each time | D185, D231, D311, D587 |
| Save Invoice as File (PDF default, .xml optional, path template with [InvNumber]) | Business location | Writes a file on save, separate from printing | D366 |
| Save as PDF button on reports | Each run | Needs a PDF creator installed | D577, D579 |
| Windows default printer | Windows | Used when no other printer is chosen; guide tells users without a printer to set XPS/PDF Creator as default | D677 p17 |
| Fiscal printer | All Documents > Peripheral | Unknown behaviour | D130 |

## 6. Numbering (Code Format)

- Per document type and per business location: Prefix Template (tokens include business location prefix, document prefix, CASHREGISTER, {FISCALYEAR}), Document Prefix, Minimum Code Length, Code Start Number, sample shown (D381, D564, D570).
- Types listed: Invoice, Invoice Reference No, Estimate, Customer, Loyalty Points, Customer Receipt, Sales Return, Advance Booking, FA Transaction Document (each FA type has its own format), Bank Payment, Sold Package, RIE, PO, Receive Payment, Make Payment and more (D284, D381, D564, D592).
- Each prefix has its own counter; changing the prefix restarts at 1 (D336, D570). Prefix may not end with a digit (D336).
- Number and date can be edited on the document with Edit Document Number And Date (double-click), with a sequence-break warning; back-dating can be limited (D169, D305, D336, D473, D474, D492).
- Missing numbers after deletes can be listed and shifted; invoices keep a reference number (D520).

## 7. Devices and messaging settings

- Weighing scale: enable, COM port, 9600/8/None/1/no handshake defaults, two-way request, allow change weight; send PLU data over COM or TCP (D462, D463, D595).
- Pole display (VFD): COM port 9600 8N1, welcome/thank-you/total/balance texts, wait seconds, line templates [Name:Width=20], [Price:FormatString=SysCurrency] (D379).
- SMS: device on COM port (test on Apply), or HTTP gateway (URL, POST template with [TONUMBER]/[MSGTEXT], country code, length, unicode), queues with expiry and resend count; per-location SMS Setting profile with per-transaction formats (D378, D562, D608, D694).
- Email: System Email and per-document mail types (Sales Invoice, Estimate, Appointment, Customer Item …) with Gmail or SMTP (server, SSL, port), Cc/Bcc, copy/paste between types; templates (D362, D382, D390, D537, D593, D597).
- Card terminals: multiple terminals tied to bank financial accounts, commission %, Pine Labs IP/port, JioMoney MID/TID (D341, D479-D482, D663, D678).

## 8. What is NOT stated anywhere (needs the original)

**Answered on the live original, 2026-12-28 (`QUESTIONS_FOR_ORIGINAL.md` Q1, Q2, Q3, Q5).** The three points below are now
**observed**:
- Second start: a box "HDPOSsmartV2.SA is already running" with OK; the new process ends (Q1).
- Main invoice printer: with Ask off, every print (Express Pay, Pay Now Save & Print, reprint) goes to the **Windows default
  printer** with a "Printing" progress box. With Ask on, only Pay Now > Save & Print shows "Format And Printer Setting" (Q2, Q5).
- Storage levels are read from the original's own database (see §9).

## 9. Where settings live, observed in the original's database (2026-12-28)

The original keeps every setting as one row in SQL Server table `tbl_DYN_ConfigSettings` (`SettingName`, `SettingValue`),
database `HDPOSsmartV3` on `localhost\SQLEXPRESS` (connection string in `C:\ProgramData\HDPOSsmartV2.SA\HD.Settings.Config`;
the `Database.db3` there is not a plain SQLite file). Read with SELECT only. The name shows the level:

| Level | Name shape | Count in live data | Examples |
|---|---|---|---|
| Database (all PCs share it) | plain name | about 190 | `RoundingFactor`, `NumberOfInvoiceToPrint`, `IsPrintInvoiceInExpressPay`, `ShowExpressPayReturnableAmountPopUp`, `IsCustomerMandatory`, `FinancialYearMonth` (04), `FinancialYearDay` (01), `OrderToScanFromBarcode`, `CalculateSalesExecutiveCommissionOnGrandTotalWithAddtionalCharges` (True), `ConsiderFractionalDaysInPenaltyCalcualtion` |
| Computer | `<ComputerId>_Name` (this PC: `9WDG9K3TX`) | 37 | `IsAskForFormatOnEveryPrint`, `PrintingFormatAndPrinter`, `UseCashRegister`, `CustomerFacingDisplay`, `OpenCashRegisterWhenPrintingReceipts`, `OpenCashRegisterHardwareCommand`, `IsAlwaysAskQuantityEnabled`, `KeepFocusToLastAddedItem`, `ApplyChangePricePermanently`, `NumPadShow`, `LoginWithPin`, `UseAttachedCamera`, `ImageCacheSettings`, card-terminal settings (Pine Labs, Paytm, Bolt, UPI, M-Pesa), `DoNotRunScheduler`, e-invoice upload switches |
| Login | `<Login>_<grid columns>---<window>` | 26 | column order and widths of each grid, per user |

So "Ask For Print Format And Printer On Every Print" sits on the Invoice Settings page but is stored **per computer**. Old
computer ids from earlier installs stay in the table as dead rows. Several values are base64 text with ≤ ≈ ⌡ as separators
(column layouts, image cache, keys); they are not encrypted.

Restart: pressing Apply on Invoice Settings (Ask on, round off 1) showed no message, and both changes worked at once
without a restart (Q3).

- Whether a second start of the program is blocked, and what message shows (no guide mentions it).
- Where the physical printer for the **main** invoice print is chosen when "Ask For Print Format And Printer On Every Print" is off (only second/additional receipt printers and report-run printers are named; D677 implies Windows default).
- Which of the device settings are stored per machine versus in the database (only Loading Document settings are stated per client, D368).

## Appendix: every settings line found in the cards

Generated from the cards (one line per mention); use it to find the source card.


### General Settings

- [D003](cards/D003.md): 1. Settings > General (General Settings), tab All Documents (picture p2 shows the checkbox in the Advance
- [D003](cards/D003.md): General Settings tabs: Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer,
- [D035](cards/D035.md): Setting > General Setting > Use India GST." [S p11,p13].
- [D126](cards/D126.md): General Settings tabs: Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer, Customer
- [D134](cards/D134.md): Change Tax works only when General Settings > GST > Invoice Tax > Use Invoice Level Tax is off [S p5].
- [D138](cards/D138.md): Older Invoice Settings layout (General Settings, Payment Settings, Invoice Express Pay Settings, Invoice Screen Setting, Label
- [D140](cards/D140.md): Untick "Use System Default Credit Limit" and type Credit Limit (5,000.00) [S p3]. System default comes from General Settings >
- [D146](cards/D146.md): General Setting: System Start Date; Show Overtime Related Fields in Payslip; Calculate Gratuity; Allow System To Calculate Leave
- [D265](cards/D265.md): General Settings > Advance Functionalities > Enable Advance Booking Management (default on; must be on) [S p2-p3].
- [D281](cards/D281.md): 'Support Advance Tax Structure' in 'General Settings'. Do you want to apply that setting now?" Yes/No [S p2].
- [D301](cards/D301.md): Needs General Settings "Use Item Level Tax" (item level purchase tax) so each RIE line takes the tax of the item [S p1-p2].
- [D315](cards/D315.md): Two ways: General Settings > Item Definition "Use Alternate Barcode In Items" (Apply) then Add Alternates on the item; or an item
- [D327](cards/D327.md): General Settings > Application > Advance Functionalities "Support Advance Tax Structure"; Apply [S p2].
- [D330](cards/D330.md): General Settings > Advance Functionalities "Use India GST" must be ON; only then a GST tab appears [S p2 notes].
- [D341](cards/D341.md): General Settings: tick "Use Multiple Credit Card Terminals"; Apply [S p3].
- [D342](cards/D342.md): Interest is applied only after payment terms + one interest period have passed, unless General Settings > Penalty "Consider
- [D342](cards/D342.md): Note calls it an Invoice setting, steps place it in General Settings Penalty section [S p4-p5].
- [D344](cards/D344.md): General Settings > Advance Functionalities "Support Advance Tax Structure"; Apply [S p3].
- [D358](cards/D358.md): General Settings > Advance Functionalities "Use Container Stock Transfer"; containers managed in Container Manager [S p1-p2].
- [D368](cards/D368.md): General Settings > Advance Functionalities "Use Loading Document"; restart asked; Set-Up 5th page then shows Material Loading [S p2-p3].
- [D368](cards/D368.md): General Settings > Loading Document tab: Loading Sequence Print Setting (Report format and Printer for container sequence barcode);
- [D389](cards/D389.md): General Settings: "Adjust Cash register Prefixes and Document Number formats for working in Disconnected Terminal mode" (only
- [D391](cards/D391.md): General Settings > Application > Weighing Scale Barcode Sticker Settings: Prefix Length, Item Barcode Length (4 to 9), Checksum
- [D464](cards/D464.md): General Settings > All Documents: "Issued Checks are Cleared Manually" [S p2].
- [D473](cards/D473.md): General Settings > Application > Back Date: "Use Back Max Date Period"; Calendar Date of Month (e.g. 14 → can go back to the 14th of
- [D479](cards/D479.md): General Settings "Use Multiple Credit Card Terminal"; Invoice Settings "Collect Credit Card and Food Coupon Commission Expense from
- [D480](cards/D480.md): General Settings "Use Multiple Credit Card Terminal" and "Use Multiple Types of Credit Cards"; untick collect commission [S p3-p4].
- [D481](cards/D481.md): General Settings "Use Multiple Types of Card"; Invoice Settings "Collect Credit Card and Food Coupon Commission Expense from Customer" [S p4-p5].
- [D483](cards/D483.md): General Settings > Application "Use Multiple Types of Food Coupons"; Pay Now > Food Coupon tab > Add > choose coupon, Amount Received,
- [D499](cards/D499.md): General Settings "Use India GST" (restart); GST tab > Invoice Tax "Use Invoice Level Tax", "Maintain separate Tax for Out of State for
- [D502](cards/D502.md): General Settings > Label tab "Item Label is compulsory at the time of Sales Invoice and Sales Return"; Apply [S p5-p6].
- [D516](cards/D516.md): "Issued Checks are Cleared Manually" (General Settings > All Documents) [S p2].
- [D523](cards/D523.md): General Settings > Stock Transfer tab "Allow Stock Transactions Between Companies" [S p5].
- [D547](cards/D547.md): General Settings > Customer Item tab: untick a checkbox (name unreadable in OCR) to allow the same customer item again; new Customer
- [D582](cards/D582.md): General Settings > All Documents > "Specify Order To Scan From Barcode": move Batch Number into the ordered list, Up/Down, Save, Apply [S p2-p4].
- [D583](cards/D583.md): General Settings > Label tab "Allow Label To Scan From Barcode" → same order list with Label Number; Save (F8); Apply [S p2-p3].
- [D607](cards/D607.md): General Settings > All Documents: Default Credit Limit for Customers; applies to new customers [S p2].
- [D613](cards/D613.md): General Settings > All Documents > Specify Order to Scan from Barcode: default Barcode, Custom Field Barcode, Alternate Barcode;
- [D632](cards/D632.md): General Settings > Stock Transfer tab "Allow To Keep Stock in Transit" [S p2].
- [D640](cards/D640.md): General Settings > Advance Functionalities > Translation Settings "Apply Translation"; restart [S p3-p4].
- [D663](cards/D663.md): General Settings "Enable Jio Money Interface" needs a vendor-supplied interface password; restart; Settings > JioMoney: MID, TID [S p2-p4].
- [D664](cards/D664.md): General Settings > Application > On Screen Numpad Keyboard: Show when Keyboard is not connected / Always Show / Never Show; numpad on
- [D678](cards/D678.md): General Settings > Advance Functionalities "Enable Pine Lab Device"; Pine Labs Device tab: IP Address, Port [S p2].
- [D692](cards/D692.md): General Settings > All Documents > Customer Definition: Phone Number Length (default 10); numbers compared on last N digits ignoring

### Currency / Date

- [D003](cards/D003.md): Transfer); Food Coupon Details (amounts, grid Food Coupon Currency Type, Sub Currency Type, Amount, Submitted Amount,
- [D010](cards/D010.md): Currency Type, Cash Register Name, Currency SubType, From/To, View Details, Opening Balance, Closing Balance, Credit
- [D010](cards/D010.md): Total, Debit Total, Net Total; grid Transaction Date, Transaction Type (Sales, SalesReturn), Currency Type, Currency Sub
- [D052](cards/D052.md): Settings window tiles: Invoice, Printer, Currency, Technical, General, Date Settings, Backup, Email, Weighing Scale, Code
- [D126](cards/D126.md): Settings window tile list: Invoice, Printer, Currency, Technical, General, Date Settings, Backup, Email, Weighing Scale, Code
- [D160](cards/D160.md): **Entry:** Settings > Currency > Currency Setting [S p2-p3].
- [D160](cards/D160.md): Currency: Currency Symbol with Normal Font (e.g. INR), Symbol Position Left/Right, Sample; Currency Symbol with Specialized
- [D160](cards/D160.md): Font, Currency Symbol Font Setting (Verdana 8.25), Change Font, Symbol Position, Sample; Apply / Cancel [S p3].
- [D171](cards/D171.md): Keyboard, Currency Calculator, Change Sales Tax ...); Copy setup layout from Login + Copy; Reset to Factory Defaults; Allow to
- [D379](cards/D379.md): [Price:FormatString=SysCurrency] (price after discount) [S p5].
- [D379](cards/D379.md): Measured item: second line [TotalAmount:FormatString=SysCurrency] ([Price:FormatString=SysCurrency] / [MeasuringUnit]) [S p5].
- [D448](cards/D448.md): Settings > Date Format > Time Format "No Time"; Apply; applies to all documents created afterwards [S p2-p3].
- [D517](cards/D517.md): Settings > Currency: decimal places 3; confirm; backup warning; restart [S p2-p3].
- [D534](cards/D534.md): Cancel Spot Discount, Calculator, On-Screen Keyboard, Currency Calculator, Pictorial Billing, Switch User, Add Label [S p1-p2].
- [D604](cards/D604.md): Install the rupee font; Settings > Currency > Change Font; "Currency Symbol with Specialized Font"; Symbol Position left/right; Apply;

### Invoice Settings

- [D004](cards/D004.md): ## Settings (Invoice Settings Page1, full list as seen p03, zoomed)
- [D005](cards/D005.md): ## Settings (Invoice Settings Page2, seen p07)
- [D055](cards/D055.md): Pay Now > Approved Pending tab: Amount, `Use Finance Agency`, Agency Name `...` [S p8]. Invoice Settings Page1 has "Is Use
- [D092](cards/D092.md): Invoice Settings Page1 here shows "Is Use Finance Agency" ticked and "Apply Additional Charges" [S p3].
- [D127](cards/D127.md): 3. Invoice Settings Page1 > Customer > Use Customer Group Price, Apply [S p9].
- [D127](cards/D127.md): ## Also seen: full Invoice Settings Page1 (p9)
- [D128](cards/D128.md): ## Settings (Invoice Settings Page2, Sales Executive section)
- [D128](cards/D128.md): ## Also seen: Invoice Settings Page2 (p3)
- [D164](cards/D164.md): Invoice Settings Page1 > Operations > Change Price On Enter Key [S p3].
- [D199](cards/D199.md): Invoice Settings Page1 > Totals > Show Invoice Total Before Discount; Apply -> "Restart?" "Show Invoice Amount Before Discount
- [D257](cards/D257.md): Invoice Settings Page1 > Totals > Allow Invoice OR Advance Booking with Zero Grand Total [S p2-p3].
- [D275](cards/D275.md): Invoice Settings Page2 > Invoice Delivery > Ask For Invoice Delivery Information [S p2-p3].
- [D380](cards/D380.md): Invoice Settings > Search with Stock Settings: Fields to Display Columns (default Category Name, Name, Barcode, Total Quantity, Sales
- [D384](cards/D384.md): Invoice Settings: "Show Item Images in Main Invoice Screen"; Apply [S p1].
- [D430](cards/D430.md): Invoice Settings: "Accept Search Code in the Item Name" and "Accept Barcode in Item Name"; Apply [S p4].
- [D441](cards/D441.md): Invoice Settings Page2 "Use Only Manual Discount": restart; then Add Manual Discount button (add via Manage tool Strip if missing);
- [D442](cards/D442.md): Invoice Settings Page 1 > Payment Settings "Apply Additional Charges"; Page 2 > Sales Executive "Calculate Sales Executive Commission
- [D489](cards/D489.md): Invoice Settings > Invoice Screen Settings "Show Dining Table Panel" and "Mark Table as Available on Invoice Complete" [S p2].
- [D490](cards/D490.md): Invoice Settings > Totals: "Allow Invoice or Advance Booking with Zero Grand Total" and "Allow Advance Booking Document with Zero
- [D493](cards/D493.md): Invoice Settings > Totals "Allow Advance Booking Document with Zero Booking Amount"; Save Booking (F7) [S p2-p5].
- [D532](cards/D532.md): Invoice Settings > Invoice Express Pay Settings: "Show Express Pay Returnable Amount Popup"; also "Ask for payment mode in Express Pay" [S p2, p5].
- [D537](cards/D537.md): Email Settings > Sales Invoice Email: Email Cc / Bcc get every invoice; Invoice Settings > Customer "Always Send Email" [S p3-p5].
- [D581](cards/D581.md): Invoice Settings Page 1 > Operations: "Accept Barcode in Item Name" and "Warn when item not found on POS Main"; unknown barcode gives a
- [D593](cards/D593.md): Invoice Settings "Email Invoice to Customer"; Email Settings > Sales Invoice Email (name, address, user, password, Cc, Bcc, Gmail or
- [D612](cards/D612.md): Invoice Settings Page 2 > Invoice Screen Settings: "Show Invoice Item Level Sales Executive Panel", "Show Invoice Level Sales Executive
- [D661](cards/D661.md): Invoice Settings > Invoice Screen Setting "Show Hold Note Panel"; restart [S p2-p3].

### Code Format

- [D015](cards/D015.md): Before using offline: each cash register in one business location needs a unique Cash Register Prefix; Code Format for
- [D015](cards/D015.md): Code Format window: Select Type (Invoice...), Current Code Format (e.g. FR-I-{CASHREGISTER}-201300001), Business Location,
- [D089](cards/D089.md): **Entry:** Set-Up page 4 > Settings > Code Format [S p1].
- [D089](cards/D089.md): Code Format per document type and business location: Select Type, Current Code Format (Hyp-I00001), Business Location,
- [D089](cards/D089.md): Information '"Code Format" Updated Successfully' [S p3].
- [D187](cards/D187.md): Settings > Code Format > type "Invoice"; Document Prefix default "I"; any alphabetic or alphanumeric prefix; Apply [S p1].
- [D284](cards/D284.md): Each type can have its own Code Format [S p3].
- [D381](cards/D381.md): Settings > Code Format: Select Type (Invoice, Invoice Reference No, Estimate, Customer, Loyalty Points, Customer Receipt, Sales
- [D381](cards/D381.md): Return, Advance Booking, FA Transaction Document, Bank Payment, Sold Package), Current Code Format, Business Location, Prefix
- [D564](cards/D564.md): Code Format: type (e.g. Invoice); Prefix Template must include {FISCALYEAR}; Change fiscal year value; sample updates; Apply; numbers
- [D570](cards/D570.md): Code Format > Invoice > change Document Prefix (e.g. I → INV); Apply; numbering restarts at 1 [S p2-p3].
- [D592](cards/D592.md): Packages > Sell Package; first use asks to set Code Format [S p2-p3].

### Business Location document settings

- [D033](cards/D033.md): TIN, ESIC, LBT, CST, PT Registration, Fax, Service Tax, GST No, Term & Condition, logo; Document Settings: Invoice Printer
- [D033](cards/D033.md): Template Setting; Additional Receipt Settings: Print second receipt on different printer, Ask to print everytime, Second
- [D033](cards/D033.md): Receipt Printer, Second Receipt Print Format, Number of second receipts to print (1), Additional Receipt Printers; Move
- [D035](cards/D035.md): Billing format per business location: Business Location > Edit > Document Settings > Invoice Printer Settings: message
- [D035](cards/D035.md): Edit Business Location also has "Select Your Default Godown" [S p19].
- [D078](cards/D078.md): **Rules:** GST No field on Edit Business Location, Edit Customer, Edit Supplier; Update [S p1-p7].
- [D078](cards/D078.md): Edit Business Location p03 shows Document Settings rows Printer Setting, SMS Setting, Enable Email, Email Setting, Email
- [D078](cards/D078.md): Template Setting each with `...`; Additional Receipt Settings; Move Stock Setting; File Setting; Select Your Default Godown
- [D079](cards/D079.md): **Rules:** needs Use India GST; Edit Business Location > Place of Supply `...` > State Manager (State Name, State Code; Add
- [D114](cards/D114.md): **Entry:** Business Location > Edit > Document Settings: Printer Setting, SMS Setting, Enable Email + Email Setting, Email
- [D117](cards/D117.md): **Entry:** Business Location > Edit > `Additional Receipt Printers` > Additional Receipts Printer Manager (Active Receipts,
- [D117](cards/D117.md): For Items in Collection, Additional Prefix for Token; Print Settings: Additional Receipt Print Format (KOT_Laser), Additional
- [D117](cards/D117.md): Receipt Printer (named Windows printer, e.g. "PDF Architect 4"), Number of Additional Receipts To Print, Print on Save; SMS
- [D117](cards/D117.md): Settings: Additional Receipt Sms Format, Send SMS to Customer, Send SMS on Save, Send SMS to Number; Print with Invoice / with
- [D177](cards/D177.md): Set-Up > Business Locations > Edit Business Location > "Invoice Printer Settings" > select the new report name > Update, OK,
- [D178](cards/D178.md): **Entry:** Set-Up page 1 > Business Location > Edit Business Location [S p1-p3].
- [D178](cards/D178.md): ## Screen: Edit Business Location (picture)
- [D178](cards/D178.md): Document Settings: Invoice Printer Settings button; Printer Setting (<location>_Printer Setting); SMS Setting; Enable Email;
- [D178](cards/D178.md): Additional Receipt Settings: Print second receipt on different printer; Ask to print every time; Second Receipt Printer;
- [D178](cards/D178.md): Second Receipt Print Format; Number of second receipts to print [1]; Additional Receipt Printers button [S p3].
- [D217](cards/D217.md): Additional Receipt Settings and Move Stock Setting as D178 [S p5].
- [D266](cards/D266.md): & Condition, image; Document Settings: Invoice Printer Settings button, Printer Setting (Default_Laser), SMS Setting (Default),
- [D266](cards/D266.md): Enable Email, Email Setting (Default), Email Template Setting; Additional Receipt Settings; Move Stock Setting; File Setting;
- [D299](cards/D299.md): Fields are the same as Edit Business Location (see D178, D266): company, shop name, prefix for documents, start number, address,
- [D299](cards/D299.md): tax numbers, default godown, Document Settings (printer, SMS, email setting profiles), Additional Receipt settings, Move Stock
- [D311](cards/D311.md): 1. Edit Business Location > Term & Condition field. Note: do not press Enter inside it, or the report shows nothing [S p2].
- [D312](cards/D312.md): 1. Edit Business Location > Add Photo (choose .jpg); Update [S p1-p2].
- [D362](cards/D362.md): Edit Business Location > Document Settings > Email Setting "..." opens Email Setting Manager: one row per mail type (e.g. Sales
- [D366](cards/D366.md): Edit Business Location > File Setting: tick "Save Invoice as File", choose Invoice Report Format and File Path Template; same block
- [D377](cards/D377.md): Edit Business Location > Additional Receipt Settings > Additional Receipt Printers > Additional Receipts Printer Manager > Add Printer [S p2-p3].
- [D377](cards/D377.md): Fields: Simple Name, Additional Receipt Printer (a printer), Additional Receipt Print Format (report), Number of Additional Receipts
- [D377](cards/D377.md): D178/D266 Edit Business Location (Print second receipt on different printer, Second Receipt Printer/Format, number) [S].
- [D378](cards/D378.md): Edit Business Location > SMS Setting: for each transaction an SMS format (report), a Copy SMS format, SMS Copy To (mobile numbers),
- [D382](cards/D382.md): Settings > SMS Settings: choose SMS Device or SMS Gateway; Apply; then Edit Business Location SMS formats for New/Update/Cancel
- [D526](cards/D526.md): Business location Additional Receipt Printer (D377) defined; Pictorial Billing > select items > "Print Invoice as Token" prints a
- [D527](cards/D527.md): Collection (counter), Additional Prefix For Token, Additional Receipt Print Format, Additional Receipt Printer, Number of Additional
- [D565](cards/D565.md): Edit Business Location > Printer Setting "..." opens Manage Printer Setting: list of printer settings (Name, Is System: Default_Laser
- [D602](cards/D602.md): Edit Business Location > Document Settings > Printer Setting "..." > Manage Printer Setting: Add Printer Setting (name), Edit, Delete
- [D603](cards/D603.md): Edit Business Location > "Invoice Printer settings" opens Edit Report Format for document type Sales Invoice; choose report from
- [D680](cards/D680.md): Edit Business Location > Additional Receipt Settings: "Print second receipt on different printer"; "Ask to print every time"; Second
- [D690](cards/D690.md): Document Settings: Printer Setting, SMS Setting, E-mail Setting, E-mail Template Setting profiles [S p2].

### SMS / Email

- [D033](cards/D033.md): Settings button, Printer Setting (Default_Laser `...`), SMS Setting (Default), Enable Email, Email Setting (Default), Email
- [D178](cards/D178.md): Email Setting; Email Template Setting [S p3].
- [D217](cards/D217.md): SMS Setting: Sales Invoice SMS Format + SMS Invoice; Sales Invoice Copy SMS Format + Send Copy SMS; SMS Copy To; Received
- [D362](cards/D362.md): Edit Email Settings: Your Name, Email address, User Name, Password, Email Cc, Email Bcc; "Using Gmail Account" or "Using Other
- [D362](cards/D362.md): Copy Email Setting / Paste Email Setting copies a setting from one mail type to another [S p8-p10].
- [D382](cards/D382.md): Set-Up 4th page > Email Settings > Appointment Email > Edit Email Settings; Update [S p2-p3].
- [D390](cards/D390.md): Settings > Email Settings > Email Manager Setting > "System Email" > Edit email setting: your name, email, logon email and password,
- [D562](cards/D562.md): Settings > SMS Settings: "SMS Device is attached to the computer" + COM port [S p4].
- [D566](cards/D566.md): Same pattern for SMS Setting profile: Reset Selected to Factory / Reset All to Factory per document type; Update [S p2-p5].
- [D594](cards/D594.md): Email Settings > Customer Item Email; Edit Customer Item > Change Status with customer email/mobile, Send Email/SMS, template [S p2-p5].
- [D597](cards/D597.md): Business location Email Settings > Estimate Invoice Email; Pay Now "Send Email to Customer"; Save Estimate / Save & Print Estimate [S p3-p9].
- [D608](cards/D608.md): SMS Settings: Transactional and Promotional; "Use SMS Gateway for outgoing …"; SMS Gateway URL; Use http POST call; POST Data Template
- [D610](cards/D610.md): SMS Settings: SMS gateway or SMS device (COM port); Apply [S p1-p2].
- [D694](cards/D694.md): SMS Settings: "SMS device is attached to this computer"; Serial Port (Apply tests port: "There is no SMS device attached to the specified

### Devices

- [D052](cards/D052.md): Run Scheduler on This Device. Weighing Scale Barcode Sticker Settings: Prefix Length, Barcode Prefix (W), Barcode Includes
- [D126](cards/D126.md): Format, FA Fields, Item Fields, Customer Fields, Supplier Fields, Customer Item Fields, Rearrange, Cloud Settings, Pole Display,
- [D162](cards/D162.md): Weighing Scale Barcode Sticker Settings: Prefix Length, Barcode Prefix [W], Barcode Includes Prefix, Item Barcode Length [6],
- [D261](cards/D261.md): Settings > Weighing Scale: Weighing scale used while selling, Serial Port (COM1), Bits per second (9600), Data bits (8), Parity
- [D379](cards/D379.md): Settings > Pole Display: "VFD used while selling" enables the rest; Serial Port; Port Settings default 9600 bps, 8 data bits,
- [D391](cards/D391.md): Item must have "Is Measured at the time of sale" and "Weighing Scale used while selling"; scanning the EAN adds the item with that
- [D462](cards/D462.md): Settings > Weighing Scale: "Weighing scale used while selling"; Serial Port; 9600 bps; Apply [S p2-p3].
- [D463](cards/D463.md): Settings > Weighing Scale: enable; Serial Port; Bits per second (usually 9600), Data bits 8, Parity None, Stop Bits 1, Handshake
- [D491](cards/D491.md): Item: Is Measured at the time of sale, Weighing scale used while selling, optional "Use Phoenix Weighing Scale" [S p2].
- [D595](cards/D595.md): Items > Send Data to Weighing Scale (items with "Use Phoenix Weighing Scale"); Serial Port + Baud Rate, or TCP-IP (scale IPs with

### User Interface

- [D052](cards/D052.md): Display, User Interface, Online Shop, FA Setting, Category Tree, SMS Settings, Appointment Fields, Additional Licenses,
- [D126](cards/D126.md): User Interface, Online Shop, FA Setting, Category Tree, SMS Settings, Appointment Fields, Additional Licenses, Employee Fields,
- [D455](cards/D455.md): Settings > User Interface: Toolbar Button Size (default 25; samples 25, 50, 75); background, text and row colours; Apply; restart
- [D535](cards/D535.md): Settings > User Interface: "Allow To Resize and Reorder Column in Search Grids"; "Remember Column Sizes and Order After Application

### Technical Settings

- [D460](cards/D460.md): Settings > Technical Settings > Database tab > Install Sql Server (hidden if already installed): pick downloaded Express installer,
- [D682](cards/D682.md): Technical Setting > Database: Auto Rebuild Index (every N days, default 7, runs after launch) or Rebuild Indexes Now [S p1-p2].
