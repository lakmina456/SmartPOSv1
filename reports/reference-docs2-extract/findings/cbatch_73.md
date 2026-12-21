# cbatch_73 visual findings

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

Investigation only (2026-12-20, cloud session). Every page image below was opened. CUSTOM_FONT PDFs were read from the rendered page image (OCR used only as a cross-check). Live original and SmartPOS were not opened; nothing here is PARITY_OK.

## D615 How to start a new database for HDPOS smart.CS in Windows XP, 7 and 8
- pages looked: 2/2. TEXT_OK. sha d17a01f0dbf03c36. topics: INSTALL_LICENSE, CS_SYNC
- File-system procedure only (no app screen): server folder HDPOSServer under C:\inetpub\wwwroot\; SQLite: rename Database.db3 → app starts with a new database. SQL Server: rename HD.Settings(.config), copy, edit "initial catalog=" in the connection string, delete HD.Settings.Config.Enc, start app. Notepad screenshot shows the connection-string format.
- OUT_OF_APP_SCOPE for SmartPOS UI (deployment note); records that a fresh DB is created automatically when the DB file is missing.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view. Changed: no new UI facts. The Notepad screenshot shows a database connection string that includes a database password; NOT copied into findings. Still OUT_OF_APP_SCOPE (deployment).

## D616 How to start a new database for HDPOS smart.SA in Windows XP, 7 and 8
- pages looked: 2/2. TEXT_OK. sha cd25bd927996737c. topics: INSTALL_LICENSE
- Same as D615 for stand-alone (folder C:\ProgramFiles\HDIT\HDPOSsmart.SA on XP, C:\ProgramData\HDPOSsmart.SA on 7/8).
- **Deep pass (zoomed crops, 2026-12-20):**
  - the one screenshot is the same connection-string picture as D615 (contains a database password; not copied). Changed: no. OUT_OF_APP_SCOPE.

## D617 How to start a new database in HDPOSsmart CS if I am using SQL server database
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha b4c671d17137630c. topics: INSTALL_LICENSE, CS_SYNC
- Text page: "1. Go to → C:\inetpub\wwwroot\HDPOSServer 2. Open 'HD.Settings.Config' and change the 'catalog' name. 3. Go to Start → Run and type 'services.msc'. 4. Look for 'SQL Server(MSSQLSERVER) in the list of services and restart it … 5. Open the software and it will start with a blank database."
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D618 How to start a new database in HDPOSsmart SA if I am using SQL server database
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha 370d738b5aaa14fd. topics: INSTALL_LICENSE
- Same as D617 with path "C:\ProgramData\HDPOSsmartV2.SA".
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D619 How to Start and Restart SQL server
- pages looked: 1/1. CUSTOM_FONT (rendered page read). sha e0e185541d811035. topics: INSTALL_LICENSE, OUT_OF_APP_SCOPE
- Text: Start → Services (or Run "services.msc"); find "SQL Server (MSSQLSERVER)"; right-click Start/Restart.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D620 How to start subscription for HD Products
- pages looked: 6/6 (web-export; several screenshots render only their top edge; p6 blank). TEXT_OK. sha c189ac443634c1b2. topics: INSTALL_LICENSE, OUT_OF_APP_SCOPE (vendor web portal)
- Vendor web portal: Login | Sign Up, "Enter User Details" (company, email, phone, address, country, state, city, pin, GST, captcha), Sign up → Message "Please check your email box for email containing link to set your password." Set Password page → "Your Account Password is Set Successfully. Click Here to Login". Subscription: Create New Subscription, Cycle Monthly/Yearly, Product List "Add to Subscription", Payment Summary (Subscription No, Expiration Date), Start Subscription → payment gateway → "Thank you for your payment. The invoice will be sent to your registered email Id." Go Back to Subscription Window. Subscription list View; Sales Invoice Download / Email.
- Vendor licensing site; OUT_OF_APP_SCOPE.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 of 8 views read in detail (vendor's own web portal, two screenshots are black inside the PDF); the rest only confirm the first-pass flow. Changed: no. Stays OUT_OF_APP_SCOPE; nothing from this portal (branding, links) belongs in SmartPOS.

## D621 How to submit an error in HDPOS smart
- pages looked: 2/2. TEXT_OK. sha 74e744465249e44a. topics: HELP, OTHER (error reporting)
- Error box (title "Error") example text "Transaction failed due to insufficient amount in cash register", buttons "Send Error to Support Team..." and "Close".
- **Error Submit Form**: Your Name, Company Name, Email Address, Phone Number, Additional Notes; "Submit Error to Support", Cancel.
- Logic: unhandled/transaction errors offer a support-report path. Note the example message "Transaction failed due to insufficient amount in cash register" (cash-out larger than register balance is refused).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 views. Changed: yes (additions). Sample person details not copied.
  - Add (error box, exact): plain borderless box titled "Error", message centred, two grey buttons "Send Error to Support Team..." (with three dots) and "Close" (default, blue focus border); no icon.
  - Add (Error Submit Form, exact): labels "Your Name :", "Company Name :", "Email Address :", "Phone Number :", "Additional Notes :" (multi-line); grey buttons "Submit Error to Support" and "Cancel"; window close ✕ only. The guide's own example note: an error while saving an invoice from Pay Now with the food coupon payment mode.

## D622 How to switch Cash Register from POS main (Billing Screen)
- pages looked: 2/2. TEXT_OK. sha cac09348413d726d. topics: MAIN_BILLING, CASH_REGISTER, CR_SESSION
- Main screen header label "Cash Register : 01 - Manager's Drawer" is clickable (hand cursor). Opens **Select Cash Register** popup with one tile per register, e.g. 'CR - "02" ("Hyp")' (red border = in use) and 'CR - "01" ("GE")'. After pick, header shows "Cash Register : 03 - Cashier".
- Notes: "Cash Register currently in use will be displayed in Red color. Selecting Cash Register that is currently in use will end session of the user who is currently using the cash register." "Cash Register associated with logins will not be available for selection."
- V2 toolbar here starts with extra icons incl. an orange "i" info icon and refresh.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 view (three states). Changed: yes (additions).
  - Add (Select Cash Register popup, exact): small window titled "Select Cash Register" with ✕; one white tile per register with text on two lines 'CR - "02"' / '("Hyp")' (number, then the register code/name in brackets and quotes); the register in use elsewhere has a red border and red text, others a black border; the popup appears centred over the grid; while it is open the main window title greys out. After the pick, header reads "Cash Register : 03 - Cashier".
  - Add (V2 2020 main toolbar start): select/clear icon, customer-display icon, orange "i", refresh; grid columns end with "Item Level Discount Amount".

## D623 How to switch license key from one computer to another
- pages looked: 4/4. TEXT_OK. sha 7d0eccab501bc6ed. topics: INSTALL_LICENSE
- **Product Registration** window (vendor banner, "For single cash register", "Thank you for trying our software. Get your trial key by registering with us.", "Your Computer Id is : …"): Registration (Your Name, Business Name, Business Type, City, Country, E-Mail, Phone), Referred By (How did you hear about us, Referred By Name, Referred By Phone), "I already have a key...", Register..., Cancel, Contact Us / Website links.
- **Email Registration Form**: "Your registration key was emailed to <email>", "Please check your email and enter the registration key below", Registration Key, OK, Cancel.
- **Please enter your license key details**: Email Address Associated with License Key, License Key, Request Activation Code, "Send Activation Code by SMS", Activation Code, Activate License, Cancel.
- **Switch License** (question): "The license key provided is already in use by another device with Id <id>. You can force shift the key to current device right now but you can do this 1 time in 30 days. Do you want to switch your license key to the current computer now?" Yes/No. Success: "Your License key is activated successfully." OK.
- Note: "This action is reversible and can be performed only once in 30 days."
- SmartPOS: own licensing model; brand must not be copied. Likely OUT_OF_APP_SCOPE / own design.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 views. Changed: minor additions only; the screens carry the vendor's branding, support address, website, and a partly masked licence key — none copied. Stays own-design / OUT_OF_APP_SCOPE for SmartPOS licensing.
  - Add (layout facts only): registration window shows "Your Computer Id is : <id>" in bold blue; "I already have a key..." button sits to the right of the Referred By group; licence-key window has large fonts: "Email Address Associated with License Key :", "License Key :", "Request Activation Code" button + "Send Activation Code by SMS" checkbox, "Activation Code :", "Activate License" / "Cancel". The Switch License question box has a blue "?" icon, Yes / No.

Next: D624
