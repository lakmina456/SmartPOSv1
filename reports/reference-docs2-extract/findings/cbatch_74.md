# cbatch_74 visual findings

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

Investigation only (2026-12-20, cloud session). Every page image below was opened. CUSTOM_FONT PDFs were read from the rendered page image (OCR used only as a cross-check). Live original and SmartPOS were not opened; nothing here is PARITY_OK.

## D624 How to sync the disconnected database to server
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha b005deb1c50f4b92. topics: CS_SYNC
- Text: "To sync the disconnected database to server and vice versa click on 'Sync Data To Server' button from tool strip".
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D625 How to synchronize data when working in disconnected mode in HDPOS smart
- pages looked: 3/3. TEXT_OK. sha 65060a8c6092c3dd. topics: CS_SYNC, MAIN_BILLING
- Disconnected mode: window title "HDPOS Smart (Disconnected Terminal)", different (dark) grid colour, Set-Up button hidden. Main toolbar adds Work As Online Client, Advanced Disconnected Sync, Sync Data To Server icons.
- Sync progress boxes: "Initializing Server — Initializing Cloud Server, please wait"; "Disconnected Terminal Sync — Generating sync data file on Disconnected Terminal, please wait... (5)"; "Adjusting data on Cloud Server, please wait...". Billing blocked during sync.
- **Work as Online Client?**: "Do you want to Work as Online Client? This need to synchronize your data with server and restart the application. This may take a long time depending upon your database size and network speed. Do you want to continue?" Yes/No. App restarts online.
- **Advanced Sync**: Data Sync (Last Data Sync was at: <ts>, Force Complete Sync Data, Sync Data to Server now); Image Sync (Last Image Sync was at: "Last Sync DateTime is not available", Force Complete Sync Images, Sync Images to Server now, Mark As Synced); Close. Note: "Force Complete Sync will delete all your data from the disconnected client."
- Client-server feature; HARDWARE/infra dependent; likely OUT_OF_APP_SCOPE unless SmartPOS adds CS mode.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 5 views read (2 are progress boxes). Changed: yes (additions). Stays OUT_OF_APP_SCOPE unless SmartPOS adds a client-server mode.
  - Add (disconnected main screen, exact): title "HDPOS Smart (Disconnected Terminal)"; Invoice # label greyed; empty grid area is dark grey (not light grey); toolbar starts with Work As Online Client (browser "e" icon), Advanced Disconnected Sync (blue arrows), Sync Data To Server (black/orange arrows), refresh (yellow); the Spot discount icon is greyed; a pink key icon appears at the end.
  - Add (dialogs, exact): "Initializing Server" box with one centred line and no buttons; "Work as Online Client?" box with blue "?" icon and three paragraphs, Yes / No.
  - Add (Advanced Sync, exact): groups "Data Sync" and "Image Sync"; "Last Data Sync was at: 2018/04/05 16:21:52.015" (yyyy/MM/dd HH:mm:ss.fff); grey buttons Force Complete Sync Data, Sync Data to Server now (large), Force Complete Sync Images, Sync Images to Server now (large), Mark As Synced; green Close.

## D626 How to take advance amount from customer
- pages looked: 2/2. CUSTOM_FONT (rendered pages read). sha f72f3bfc78c4acb6. topics: RECEIVE_PAYMENT, PAY_NOW, CUSTOMER
- Text: (A) Set-Up → Receive Payments (also on billing tool strip) → "Add Receive Payment" → customer → payment mode, amount → Save / Save & Print. (B) In billing: Pay Now, enter invoice + advance as amount received, tick "Save Returnable Amount as Customer Advance (F4)", Save Invoice / Save & Print Invoice.
- Logic: overpayment can be stored as customer advance via F4 checkbox.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D627 How to take backup of my database in HDPOS Smart
- pages looked: 2/2. TEXT_OK (fragmented, page read). sha 014ea8fdff57f55e. topics: SETUP_HUB
- Set-Up footer "Backup Database" → **Save Database backup file as** dialog, File name default "Database backup", Save as type "Database Backup Files (*.bak)", Save.
- **Deep pass (zoomed crops, 2026-12-20):**
  - screenshots are stored as 1-pixel strips, so both pages were rendered at 170 dpi and read whole. Changed: yes (additions).
  - Add: the guide mixes a 2014 Set-Up (4 page bubbles, tiles Item, Receive Item, Stock, StockTransfer, Cash Register, Sales Invoice, Customer, Rcv Payment, Supplier, Pay Supplier, Shop (BL), Sales Return, Employee, Access Rights, Reports, Stickers) and a 2016 Set-Up (5 bubbles + search icon). Backup Database and Restore Database are red buttons at the bottom left next to the purple collapse arrow; Go Back To Main Screen, About Us, Feedback green at the bottom right.
  - Add (save dialog, exact): title "Save Database backup file as"; default File name "database backup"; Save as type "Database Backup Files (*.bak)"; Save / Cancel. (No success message is pictured in this guide.)

## D628 How to take cash out of Cash Register
- pages looked: 2/2 (p2 text only). TEXT_OK. sha f0313891fc9b504d. topics: CASH_REGISTER, MAIN_BILLING, ACCOUNTS_FA
- Main toolbar first icon tooltip "Open Cash Register". Text: "The cash register must already be started for you to open a cash register."
- **Open Cash Register** dialog: Transaction Number (link, e.g. HD-CP00002), Date (link), Paying To (… financial account), Cash Amount, Note + Pick Message, Save, Cancel.
- Note: "You can only select the Financial Accounts that are allowed to make transactions from billing screen. If your account is not populated in the list, go to Financial Accounts→ Edit Account→ Select Allow Transactions from Billing Screen." "A Cash Transfer document will be created with both the description you entered and the total amount submitted."
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view. Changed: yes (additions).
  - Add (main toolbar 2020): the first icon "Open Cash Register" (register with ":" — tooltip exact), followed by a pink register-with-✕ icon (close register) and a register-with-tick icon (register details) before the invoice icons.
  - Add (Open Cash Register dialog, exact): "Transaction Number :" blue link (HD-CP00002, cash-payment series) and "Date :" blue link on one row; "Paying To :" box shows the account in bold with …; "Cash Amount :" right-aligned; "Note :" multi-line + tall "Pick Message"; Save / Cancel.

## D629 How to take database backup
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha 05cbf739e91c159a. topics: SETUP_HUB
- Text: Set-Up → Backup Database → choose path, name, Save.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D630 How to take payment for a sales invoice through Gift Card
- pages looked: 4/4 (p4 blank). TEXT_OK. sha bb6daa4b94086d32. topics: GIFT_CARD, PAY_NOW
- Pay Now Gift Card tab: grid Gift Card Number, Gift Card Amount, Gift Card Used Amount; Amount Received; Remove, Add.
- **Add Gift Card For Payment**: Gift Card Number + Refresh; Gift Card Amount (read-only, 480.00); Amount To Be Used (374.00) + purple fill arrow (Ctrl+P); OK(F8), Cancel. After OK, right panel shows "Gift Card : 374.00", Pending Amount 0.00.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 4 views read. Changed: yes (additions). Sample customer contacts not copied.
  - Add (Pay Now Gift Card tab, exact): grid Gift Card Number, Gift Card Amount, Gift Card Used Amount; "Amount Received : 0.00" label under the grid; grey buttons Remove and Add at the bottom right of the tab.
  - Add (Add Gift Card For Payment, exact): "Gift Card Number :" box + grey "Refresh" button (loads the balance); "Gift Card Amount :" plain text; "Amount To Be Used :" right-aligned box + purple ◄ fill button with "Ctrl+P" hint (fills with the smaller of pending amount and card balance); OK(F8) (no space) / Cancel.

## D631 How to track cash register transactions
- pages looked: 2/2 (no screenshots in export). TEXT_OK. sha 391f52a485e5d993. topics: CASH_REGISTER, SALES_INVOICE, SALES_RETURN, ESTIMATE, ADVANCE_BOOKING, RECEIVE_PAYMENT
- Manage Cash Register toolbar buttons: "Cash Register's Sales Invoices", "Cash Register's Sales Returns", "Cash Register's Estimates", "Cash Register's Advance Booking", "Cash Register's Receive Payment"; each opens the matching manager filtered to that register (Sales Invoice Manger, Return Item Manager, Estimate Sales Invoice Manger, Advance Booking Manger, Receive Payment Manager).
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D632 How to track the stock that is in transit
- pages looked: 4/4 (p4 text only). TEXT_OK. sha c92d4931192698e8. topics: STOCK, SETTINGS
- General Settings Stock Transfer tab: "Allow To Keep Stock In Transit" [x], "Allow Stock Transactions Between Companies", "Receive Stock in Transit of Current Location"; tabs Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer, Customer Item, GST, Employee.
- **Transfer Stock** manager: filters Show Only Stock Transfer, Show Only Stock Correction, Show Only Dump Stock Correction, Show Only Stock Transfer Request; columns Number, From Warehouse, To Warehouse, Employee, Comment, Stock Transfer Type, Date. Footer has Load Sample Database.
- Warehouse To Warehouse Stock Transfer fields (text): Select Business Location, Barcode, Item Name, Search Code, From Warehouse, To Warehouse, Received By; Stock Transit Info: Courier Company Name, Driver Name, Vehicle Number, Docket Number, Field One; quantities per item; Save. Status "In Transit" until received.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 views. Changed: yes (additions).
  - Add (Stock Transfer settings tab, exact): three blue-caption checkboxes in one group — Allow To Keep Stock In Transit, Allow Stock Transactions Between Companies, Receive Stock in Transit of Current Location; rest of the tab empty.
  - Add (Transfer Stock manager V2, exact): toolbar Add, View, Excel, Delete, then three transfer-type icons (yellow pages with arrows; one greyed), three Excel-style icons (tick, down, down-red), and a red van (in-transit receive); filters in a 2×2 grid: Show Only Stock Transfer, Show Only Stock Correction / Show Only Dump Stock Correction, Show Only Stock Transfer Request; numbers like HDI-SC00003 for stock corrections; Stock Transfer Type values in capitals ("STOCK CORRECTION"); From Warehouse "<location>-Stock Correction"; Date with time.

## D633 How to transfer cash from one cash register to bank account
- pages looked: 2/2. CUSTOM_FONT (rendered pages read). sha 7d79e7c8f81cddf3. topics: CASH_REGISTER, ACCOUNTS_FA
- Text: Set-Up → Transfer cash (or tool-strip "Cash Register Transfer Document") → "Add Cash Transfer" → From Cash Register → untick "Transfer To Cash Register" → "To Bank", bank account → "Cash Amount" → Save (F8) / Save & Print (F5). p2 "Related Tutorials: Transfer money from one cash register to another".
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D634 How to transfer cash from one register to another
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha 9070bc670af4b5fb. topics: CASH_REGISTER
- Text: same path; From Cash Register, To Cash Register, Cash Amount, Save (F8) / Save & Print (F5).
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

Next: D635
