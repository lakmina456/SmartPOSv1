# Connections of the original: devices, services and other systems

| Connection | How it connects | Settings | Behaviour stated | Cards |
|---|---|---|---|---|
| Invoice / receipt printers | Windows printers ("all types of printers which Windows can recognize") | Printer Setting profile (report per document), second receipt printer, additional receipt printers, per-run printer picker | Prints on save without a dialog unless "Ask For Print Format And Printer On Every Print"; KOT split by item collection to counter printers | D004, D377, D527, D565, D614, D677, D680 |
| Fiscal printer | Peripheral setting | "Using Fiscal Printer" | U | D130 |
| Barcode / label sticker printing | Windows printer via sticker sheet reports | Sticker Sheet Setting (margins, spacing, blanks, per row), Rate Card mapping | Print from Barcode Printing, Manage Stock, Labels | D528, D531, D681 |
| Cheque printer | Windows printer | Cheque format per bank account, Cheque Printer on payment | Prints on Save | D506, D529 |
| Weighing scale (read) | Serial COM | Port, 9600/8/N/1, handshake, two-way request, allow change weight | Get Weight window; price-for-weight entry | D462, D463, D491 |
| Weighing scale (PLU download) | Serial COM or TCP/IP (IP, port, read timeout) | Use Phoenix Weighing Scale on items; delay 300 ms | Sends item range | D595 |
| Weighing-scale barcode labels | Barcode scanner input | Prefix length, item code length, qty length, decimals, EAN-13 presets | Scanned EAN adds item with weight | D391 |
| Pole display (VFD) | Serial COM | 9600 8N1, texts, templates | Shows item, total, balance; welcome after N seconds | D379 |
| Customer display (second screen) | U | Invoice Settings tab "Customer Display Settings" | U | D004 |
| Barcode scanner | Keyboard wedge (inferred) | Scan order list | Scans barcode, alternate barcode, custom field barcode, batch, label | D581-D584, D613 |
| Card terminals | Manual entry (approval number) or Pine Labs Plutus over IP + local controller | Terminal list tied to bank accounts; commission % | Plutus prints card slip; slip saved | D479-D482, D678 |
| Wallets (Paytm, JioMoney) | Paytm as card terminal; JioMoney interface (MID, TID, vendor password) | — | — | D341, D663 |
| SMS | GSM dongle on COM, or HTTP gateway | Per-transaction formats; queues; device test | SMS out (invoices, payments, appointments, packages), SMS in (RPT/TSK commands, approvals "code Y/N") | D372, D562, D599, D608, D694 |
| Email | Gmail or SMTP (SSL, port) | System Email + mail types per location | Invoices, estimates, reports as PDF attachment or text body, scheduler mails | D362, D390, D593, D598, D609 |
| Database | SQLite file (Database.db3) or SQL Server (connection in HD.Settings.config) | Technical Settings > Database: Install SQL Server, Convert to SQL, Rebuild index | Conversion restarts app | D460, D615-D619, D682, D683 |
| Client-server | IIS web service HDPOSServer; client asks server address | — | "Failed in server call" when unreachable | D456, D701 |
| Disconnected (offline) client | Local database + HDPOS Synchronization Service | Server and client sync keys; register prefixes | Sync both ways; limited features offline | D370, D381, D389, D624, D625, D691 |
| Head office / franchise | Excel stock-transfer files | — | Import Items into transfer | D554 |
| Tally | File (encrypted or XML) or direct TCP to Tally (port 9000) | Financial year dates, rounding | Export company, accounts, transactions | D596 |
| HDReports website | Separate IIS site pointing at HDPOSServer | ServerName.Dat | Run reports in a browser | D458, D576 |
| Online shop | Item flags (only for online shop, display on page/filter) and sync button | Online Shop Synch | U beyond flags | D310, D522, D662 |
| Government e-way bill | Excel export uploaded by hand | Transport details | — | D433 |
| Vendor services | Licence activation (email OTP), updates, support tickets, error submission | — | Licence moves once per 30 days | D412-D414, D621, D623 |
