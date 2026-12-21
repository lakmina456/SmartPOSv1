# cbatch_83 — D695 onward

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

## D695 What happens to the purchase order when its GRN is on hold
Pages looked: 1–5 (all viewed). TEXT_OK. sha b5fe9231a048e06e.
- p1–3: New GRN: tick "Receive Items with existing Purchase Order" → PO Number browse → **Select PO**: grid PONumber, POStatus (Auto Generated / Active), POType (General PO), PODate, Supplier Name, Created By; Total Records; OK, Cancel.
- p4: "Add All Items" fills grid incl. Ordered Quantity column; Hold → GRN list Status "Held".
- p5: Set-Up page 2 (Warehouses, Item Locati…, Cheques, Transfer Cash, Financial A…, Financial Tr…, Make & Break, Sortings, Categories, Reorder Ma…, Stock Tran…, Stock Ledger, Purchase O…, Purchase R…, Credit Card …, Measuring …) → **Purchase Orders**: radios Show All / Show Active / Show Pending / Show Complete / Auto Generated; PO status becomes "HELD".
Logic: holding a GRN against a PO sets PO status Held.
Domain: PURCHASE ORDER / GRN.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 7 views read in detail. Changed: yes (exact PO picker and list).
  - Add (Select PO, exact): search + Search + "!" + "->"; columns PONumber, POStatus (Auto Generated / Active), POType (General PO), PODate (sorted ▼, with time), Supplier Name, Created By; Total Records; OK / Cancel (grey).
  - Add (Purchase Orders manager, exact): toolbar Add, Edit, View, Delete, then Create GRN (van), Cancel PO (✕, greyed until a row qualifies), Show related GRNs (magnifier); radios Show All (default), Show Active, Show Pending, Show Complete, Auto Generated; same columns as the picker; after the GRN is held the PO status reads "HELD" in capitals. V2 Set-Up page 2 in this build: Warehouses, Item Locati…, Cheques, Transfer Cash, Financial A…, Financial Tr…, Make & Break, Sortings, Categories, Reorder Ma…, Stock Tran…, Stock Ledger, Purchase O…, Purchase R…, Credit Card …, Measuring ….

## D696 Item collections and how to create one
Pages looked: 1–12 (all viewed; LOW_TEXT, OCR plus rendered images). sha 224c9d7bb10d9ce6.
- p1–3: purpose: show only a subset of items (e.g. one company/category) while billing. Set-Up page 5 (Wish Lists, Dining Tables, Advance Booki…, Appointments, Coupons, Penalties, Event Logs, Finance Agenci…, Exchange Items, Collections, Packages, Credit Note, Supplier Cheque, Graph, Time In Time Out) → **Collections**: left "Object Type" grid (Object Name), right "Collection List" (Collection Name, Display Index, Show On Website, Description, Is Qu… Collection); Add.
- p4–6: **Add Collection Detail**: Object Name (combo; default Customer, change to Item), Collection Name, Display Index, Description, "Define Collection Definition..." button, image add/remove/save, "Show On Website", Create, Cancel.
- p7–10: **Field List** query builder: left object tree (AbsentHistory … Cheque…), Primary Object tree (Item → fields incl. Category (Category) → Name (String)), Secondary Objects, Dynamic Objects, Select Columns (Item.Id), Search Conditions (right-click: Create Search Condition, Paste; on node: Create Sub Search Condition, Edit, Operators ▶, Copy, Paste, Remove Condition, Clear Complete Tree), Secondary Join, GroupBy Clause, Having Clause; OK, Cancel. Drag field onto condition → **Create Search Condition** (Item_Category.Name, Operator "=", Value, "Select Value From LookUp List", Save, Cancel) → condition "Item_Category.Name = 'Switches'".
- p11–12: collection listed under Object Name "Item".
Domain: ITEMS / COLLECTIONS / BILLING FILTER (advanced; likely PLACEHOLDER in SmartPOS).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 5 of 10 views read in detail. Changed: yes (exact screens; reference for D2-017 Collections).
  - Add (Collections, exact): toolbar Add, Edit, View, Delete, Copy, then three icons (download/import, two export icons); two panes "Object Type" (column Object Name) and "Collection List" (columns Collection Name (sorted), Display Index, Show On Website, Description, Is Qu(ick) Colle(ction)…), each with search + Search + "!" + "->" and "Total Records : 0". Set-Up page 5 (V2, 5 page bubbles) exact order: Wish Lists, Dining Tables, Advance Booki…, Appointments, Coupons, Penalties, Event Logs, Finance Agenci…, Exchange Items, Collections, Packages, Credit Note, Supplier Cheque, Graph, Time In Time Out.
  - Add (Add Collection Detail, exact): underlined mnemonics; "Object Name :" drop-down (default Customer), "Collection Name :", "Display Index :", "Description :" (multi-line), wide grey button "Define Collection Definition...", picture strip with + / − / download icons over a grey picture box, "Show On Website" checkbox, Create / Cancel.
  - Add (Field List query builder, exact): three columns — left: every data object of the application as a tree (AbsentHistory, AccessRequest, AccessRight, AccountGroup, ActiveLogin, AdditionalImage, AdditionalReceipts, Address, AlternateBarcode, AMC, AMCHistory, AppliedItem, AppliedItemBatch, Appointment, …); middle: "Primary Object" (Item tree with typed fields, e.g. "Name (String)", "Category (Category)" expandable, icons A = field, R = reference, V = collection), "Secondary Objects", "Dynamic Objects"; right: "Select Columns" (Item.Id), "Search Conditions", "Secondary Join", "GroupBy Clause", "Having Clause"; OK / Cancel. Condition context menu: Create Sub Search Condition, Edit, Operators ▶, Copy, Paste, Remove Condition, Clear Complete Tree.
  - Add (Create Search Condition, exact): field path box ("Item_Category.Name"), "Operator:" drop-down (=), "Value:" editable drop-down, button "Select Value From LookUp List", Save / Cancel.
  - Note for SmartPOS: a full query builder is beyond a POS clone; a simpler rule editor (field / operator / value) would give the same result for item collections.

## D697 What the computer ID is and where to find it
Pages looked: 1–3 (all viewed; p3 blank last page). TEXT_OK. sha 8e45e9b09cbe1437.
- **Product Registration** window: "Thank you for trying our software. Get your trial key by registering with us.", "Your Computer Id is : <id>"; Registration (Your Name, Business Name, Business Type, City, Country, E-Mail, Phone); Referred By (How did you hear about us combo, Referred By Name, Referred By Phone); Register..., Cancel, "I already have a key..."; contact links.
- **Continue Trial**: 'You have "15" more days left to try this software. Your trial key expires on "<date>".', computer id, progress bar with start/end dates, Continue Trial, Enter License Key.
- Set-Up → About Us: product name/edition, copyright, License Agreement tab, Email, Website, Product Version, Computer Id, copyright warning text.
Classification: INSTALL_LICENSE (vendor branding not to be copied). SmartPOS About screen should show its own version and machine id.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 4 views read. Changed: minor layout facts only. These screens carry the vendor's logo, product name, support address and website — none copied; SmartPOS keeps its own licensing/About design.
  - Add (Continue Trial, layout only): banner across the top; bold "Thank you for trying <product>"; blue line 'You have "15" more days left to try this software. Your trial key expires on "<dd Mon yyyy>".'; "Your Computer Id is : <id>"; a progress bar with the start date under its left end and the expiry date under its right end; two blue rounded buttons "Continue Trial" and "Enter License Key"; footer with contact and website links.

## D698 Default user id and password and how to change it
Pages looked: 1–3 (all viewed). TEXT_OK. sha 392d562c7058588d.
- Login window (User Name, Password, OK, Cancel). Default admin login exists and its user id cannot be changed (credential values are in the PDF; not copied here).
- Set-Up → Access Rights: panes Login Groups, Logins, Functionality, Functionalities, Password; Computer Groups, Computers; grid Login, Login Group, Computer Name, Computer Group Name, Functionality Name, Functionality Group Name, Access. Right-click login: Evaluate Access Rights, List Functionality Access, Properties..., Copy.
- **Edit Login**: Login Id, Password, Re-Type Password, Active, Super User, Allowed on Any Computer, Allow Multiple Logins, Allow All Functions By Default; Save, Cancel.
- Start-up prompt **Password change** (Information icon): "We suggest you to change the password for HDAdmin. Do you want to change it now?" Yes/No → **Password Change** (Login Id, Password, Re-Type Password, Show Password, Save, Cancel). Setting "Warn To Change HDAdmin Password" (General → Application).
Domain: LOGIN / ACCESS RIGHTS (maps to LoginWindow and user management).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 5 views read in detail. Changed: yes (exact login and Edit Login layouts; relevant to D2-021 / D2-022). Default credentials are NOT copied.
  - Add (V2 login window, layout only): textured brown background; product logo top-left; labels "User Name:" and "Password:" in a dark handwriting-style italic font; white rounded text boxes; two black buttons "OK" / "Cancel" with white bold text; no title bar. (SmartPOS keeps its own brand and logo; only layout and behaviour are references.)
  - Add (Edit Login, exact): "Login Id :" text; "Password :", "Re-Type Password :" (masked); checkboxes laid out in two columns — left: Active, Allowed on Any Computer, Allow All Functions By Default; right: Super User, Allow Multiple Logins (caption in red/pink); for the built-in admin login, Super User and Allow All Functions By Default are ticked and greyed (cannot be changed); Save / Cancel.
  - Add (start-up prompt, exact): title "Password change", "i" icon, "We suggest you to change the password for <admin login>." / "Do you want to change it now?" Yes / No; then "Password Change": "Login Id :" text, Password, Re-Type Password, "Show Password" checkbox, Save / Cancel.

## D699 Default username and password
Pages looked: 1 (viewed; CUSTOM_FONT, read from rendered page). sha 41c28bee83c16ae5.
- One line stating the default admin credentials (not copied). DUPLICATE content of D698 (different file).
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D700 Auto batch versus manual batch
Pages looked: 1 (viewed; text-only). TEXT_OK. sha e21ec743d2b431a9.
- Auto Batch: sells earliest expiry first (FEFO); wrong batch possible when shelf has mixed expiry; if two batches have different sales prices the cashier must always pick the batch; once only one price remains, no prompt.
- Manual Batch: cashier always selects batch at sale; batch barcode stickers help.
Domain: BATCH / BILLING LOGIC.
- **Deep pass (zoomed crops, 2026-12-20):**
  - the PDF holds only the small tutorial logo images; no screenshots. Changed: no.

## D701 Client shows "Failed in server call" while the server is on the same LAN
Pages looked: 1–2 (all viewed; CUSTOM_FONT, OCR plus rendered page). sha 69df5e25037cfe01.
- Network checklist (cable, ping server IPv4, ipconfig, enter "IPv4 Address/<server app>" or "Computer name/<server app>" in the Server name dialog on client start).
Classification: OUT_OF_APP_SCOPE (client-server networking). Note: client start-up shows a Server name prompt when the server is unreachable.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D702 What to do when the admin password is forgotten
Pages looked: 1–2 (all viewed). TEXT_OK. sha e2ec115d1f0d37e7.
- Login: wrong password → Error "Invalid Password. Password is case sensitive please check upper/lower casing of your password while typing." (Send Error to Support Team..., Close). Second failure → Information (question icon) "Did you forget your password ?" Yes/No → **Reset Password** "Reset HDAdmin Password" — "To reset HDAdmin password, please enter your license key." License Key field, buttons Reset HDAdmin Password, Cancel (server licence key for client-server). Success "Your HDAdmin password has been reset to <default>" OK. (Default credential and sample key not copied.)
Logic: admin password reset gated by licence key after repeated wrong password.
Domain: LOGIN (maps to LoginWindow).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 3 views read. Changed: yes (exact login-refusal box; relevant to D2-021). The licence key and the default reset password in the screenshots are NOT copied.
  - Add (older login window, layout only): peach textured background, company line under the logo, same handwriting-style labels and black OK / Cancel buttons as V2; the user name is accepted in any case (typed in lower case here).
  - Add (wrong password, exact): borderless "Error" box: "Invalid Password. Password is case sensitive please check upper/lower casing of your password while typing." with "Send Error to Support Team..." and "Close" (default).
  - Add (reset dialog, layout only): plain window "Reset Password" with a bold heading line, one sentence asking for the licence key, a "License Key :" box, buttons "Reset <admin> Password" and "Cancel"; success box titled "Success" with one OK.

## D703 "Document number already exist" when invoicing in disconnected mode
Pages looked: 1 (viewed; CUSTOM_FONT, rendered page). sha 887f35f30293bc28.
- Fix: run regular delta sync (black button), then Advanced Disconnected Sync → "Force Complete Sync Data", then invoice.
Domain: OFFLINE / SYNC.
- **Deep pass (zoomed crops, 2026-12-20):**
  - this PDF holds no screenshots (text only), so there was nothing to zoom; the first-pass reading of the text stands. Changed: no.

## D704 "Work as Disconnected Client" toolbar button not available
Pages looked: 1–5 (all viewed). TEXT_OK. sha 568aa831bc4fdeb5.
- Solution 1: Set-Up page 4 → Settings (older grid incl. ADDITIONAL LICENCES, OFFLINE, TIME TOKEN FIELDS) → Additional Licenses; enter sync key if box blank ("Already Applied" text otherwise); restart.
- Solution 2: billing toolbar gear → Manage Tool Strip Button: Available Buttons incl. Advance Booking, Redeem Loyalty Points, Exchange, Change Sales Tax, Edit Sales Tax, Sell Package, Sales History For Package, Break Invoice Item, Time Token, Work As Disconnected Client, Sync Data To Server, Advanced Disconnected Sync; Up arrow moves it to the strip; Apply (F8).
Domain: OFFLINE / BILLING TOOLBAR CUSTOMISATION.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 of 4 views read in detail (others repeat Settings / Additional Licenses). Changed: yes (full list of optional toolbar buttons).
  - Add (Manage Tool Strip Button, available list seen across D684/D704, exact captions): Advance Booking, Redeem Loyalty Points, Exchange, Change Sales Tax, Edit Sales Tax, Sell Package, Sales History For Package, Break Invoice Item, Time Token, Time In Time Out, Add Stock Transfer, Open Cash Register, End Cash Register, Start Cash Register, Work As Disconnected Client, Sync Data To Server, Advanced Disconnected Sync. A button moved into the strip disappears from the list; it is inserted at the left end of the toolbar.

## OLD1 How to know how many loyalty points a customer has (old folder only)
Pages looked: 1–3 (all viewed). TEXT_OK. sha d5f7ba5ceb53b778.
- p1–2: Set-Up page 1 → Customer → **Manage Customer**: checkboxes Show Images, "Show Only Customer With Pending Payment", "Pending for more than Days"; radios Show Active / Show Inactive / Show All; grid Customer Code, Name, Search Code, Customer Group Name, Is Enrolled For Loyalty Points, Loyalty Number, Curr… Store…; toolbar "Redeem Loyalty Points". Insufficient points → Information '"Deepa" only has "11.85" points, Minimum points that can be redeem are "1000". You cannot redeem any points at this time.' OK. **Redeem Loyalty Points**: Customer Name (browse), Current Loyalty Points, Current Store Credit, Minimum Loyalty Points To Redeem, Number of Loyalty Points For 1 Store Credit, "Convert [n] points into [x] store credit"; Note: "Loyalty points to redeem cannot be greater than current loyalty points." / "…cannot be less than minimum loyalty points to redeem."; Cancel.
- p3: main billing: Customer link → **Customer Details**: Customer Name, Customer Since, Mobile Number, Email, Birth Date, Phone Number, Anniversary Date, Address1/2, City, State, Zipcode, Advance Amount, Outstanding Balance, Credit Limit, Available Credit Limit, Is Enrolled For Loyalty Points, Loyalty Number, Loyalty Point Balance, Equivalent Store Credit, Store Credit Balance, Secured Balance; photo; buttons Customer Purchase History, Redeem Loyalty Points (F8), Cancel.
Domain: LOYALTY / CUSTOMERS / BILLING (customer link).
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 5 views read in detail. Changed: yes (exact dialogs; relevant to D2-034 loyalty, and one billing-screen detail). Sample customer contact data not copied.
  - Add (Manage Customer 2015 toolbar): the "Redeem Loyalty Points" icon is the blue gift box after the gold "customer card" icon; other icons as D600.
  - Add (refusal, exact): "Information" box: '"<customer>" only has "11.85" points, Minimum points that can be redeem are "1000".' / 'You cannot redeem any points at this time.' OK.
  - Add (Redeem Loyalty Points, exact): "Customer Name :" + …; bold labels with right-aligned values: Current Loyalty Points, Current Store Credit, Minimum Loyalty Points To Redeem (1,000.00), "Number of Loyalty Points For 1 Store Credit:" (100.00); "Convert [n] points into [x] store credit" (box greyed when under the minimum); "Note:-" with two "- " lines; when blocked only a Cancel button is shown (no OK).
  - Add (Customer Details from the billing Customer link, exact): group "Details": Customer Name, Customer Since, Mobile Number, Email, Birth Date, Phone Number, Anniversary Date, Address1, Address2, City, State, Zipcode, Advance Amount (green), Outstanding Balance, Credit Limit, Available Credit Limit; right column: photo box, "Is Enrolled For Loyalty Points" (tick), Loyalty Number, Loyalty Point Balance, Equivalent Store Credit (green), Store Credit Balance, Secured Balance; buttons Customer Purchase History, Redeem Loyalty Points (F8), Cancel.
  - Correct/Add (billing screen): in this 2015 build "Quantity Total :" on the main screen is plain text, not a link; the link appears in 2016+ builds (D664, D669). The Quantity Total drill-down therefore belongs to the newer builds that SmartPOS copies.

Reading complete: all unread unique PDFs D563–D704 and OLD1 now have findings. Next: mapping and reports.
