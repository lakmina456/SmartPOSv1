# The application as a whole (start-up, windows, navigation, rights, data safety)

## 1. Start-up sequence (stated)
1. First run: Product Registration (shows Computer Id) → trial key by email → Continue Trial → EULA (first time only) (D437, D677, D697).
2. Login with user name and password; built-in super user HDAdmin (cannot be restricted or renamed); warning to change its default password at start, can be turned off (D437, D439, D698). "Login Only With Password" option (PIN) (D162). Forgotten admin password resets with the licence key (D702).
3. Database choice on first run: blank or sample database (download .bak, restore, restart) (D437, D677).
4. If blank: create Company and Business Location first (D437, D677).
5. Select Business Location and Cash Register; a register in use elsewhere asks to take it over (D589, D622). Employees can require a cash register session to log in (D297). Logins with access to several companies see Select Company (D513).
6. Main billing window opens (D437).
- **Second copy of the program**: not mentioned in any guide → QUESTIONS_FOR_ORIGINAL.md Q1.

## 2. Main billing window
- Top-left: shop name, address, cash register, login; top-right: Invoice #, Date (double-click to edit), Barcode, Item Name, Search Code, Search with Stock (D437, D492, D677).
- Grid of lines; 9 general buttons: Change Quantity (F2), Remove Item (F4), Show Stock, Hold Invoice (F6), Pick Held Invoice (F7), Cancel Invoice (F10), Show Tax Details, Hide/Show Offer Details (F12), Set-Up (D437).
- Totals (Total, Discount included, Quantity Total with drill-down), Customer (name/mobile/code, "+" adds), Sales Executive, payment buttons Express Pay (F5), Pay Now (F8), Estimate (F11), Save & Print Estimate (Alt+F11) (D437, D669).
- Configurable tool strip per login (Manage Tool Strip: add/remove/order, Add Blank, copy layout from login, reset to factory, Alt-drag); default buttons listed in D534; size and colours in User Interface (D455, D534).
- Bottom panels: offers (available / applied / items still needed), hold note, dining tables (D437, D489, D661).
- Optional panels/features: pictorial billing (D373), item images (D384), on-screen numpad (D664), lock screen during register session (OLD2).

## 3. Set-Up window
- Icon area in 5 pages (green page buttons), search by title, rearrange/insert/group/hide icons per login (Setup Button Reorder Manager), copy layout between logins; working area on the right; bottom panel Backup, Restore, About (Computer Id, version, support, EULA), Go Back To Main Screen; selected feature shows red triangles (D445, D447, D468, D561, D677).
- Manager screens: top toolbar + datagrid with filters, search box (comma = AND terms; "!" advanced search with column choice, any/all, operators; persists per grid per login), sort by header (Ctrl for multi), reorder/resize columns (remember after close option), export grid to Excel when a search box exists, pagination (D421, D535, D677).

## 4. Rights and security
- Access Rights screen: login groups, logins, functionality groups, computers; drag functionality onto login → access 1, "Do Not Allow Access" → 0; changes apply after restart; Alt+right-click copies a functionality name from any control; export/import template or data (D393, D422, D439, D574).
- Function passwords (.pwd file option) and SMS approval requests with 4-digit code (D372). Spot discount limit per employee (D573). Negative stock blocked via functionality "POSMain – Accept Negative Stock" (D574).
- Idle logout minutes (D162); lock screen (OLD2); Switch User restarts the application (D573).

## 5. Data safety
- Backup Database (Set-Up bottom panel), Restore (two warnings, restart) (D571, D627). Backup prompted before every bulk change (Excel uploads, bulk delete, renumbering, access-rights import) (D302, D350, D422, D520). Remind Database Backup setting (D162).
- Close Database: new database with masters and opening balances, closed databases kept and switchable (read-only unless allowed) (D357).
- Folders: C:\ProgramData\HDPOSsmartV2.SA (BackUp, ImageCache, Log, Database.db3, HD.Settings*.config) (earlier map; D616, D683).

## 6. Messages and errors
- Error dialogs offer "Send Error to Support Team..." (D621, D702). Many confirmations Yes/No; restart prompts "Changes … will not take effect till you restart the application. Do you want to restart the application now?" (D310).
- Run-time translation of any text (Alt + middle click) when Apply Translation is on (D640).

## 7. Offline mode
See CONNECTIONS.md and D691: colour change, title "(Disconnected Terminal)", no Set-Up, limited payments and documents, same user and register as when going offline (D687).

## 8. Scheduling and remote requests
Scheduler: tasks on login/logout/time/repeat/SMS trigger send reports by SMS or email (D599, D609-D611). SMS commands RPT<code> (report) and TSK<code> (task) (D562, D599).
