# cbatch_79 — D662 to D666

> Deep pass added 2026-12-20: every screenshot was pulled out of the PDF at full size (strips joined back into whole screens, small dialogs enlarged 2x) and read on zoomed views; text recognition could not be installed here, so crops were read by eye. Each guide below has a "Deep pass" block listing what was added or corrected. Investigation only; nothing here is PARITY_OK.

## D662 How to use user/item fields to filter items in Item Manager
Pages looked: 1–8 (all viewed). TEXT_OK. sha b3afc39c7f564d38.
- p1: Set-Up page 4 (Settings, Estimate Invoice, Delivery Details, Data Movement, Make Plan, Customer Item, Customer Reciept, SMS, Close Database, Password, Scheduler, AMC, Tax Structure, Company, C.R Session, Appointment) → Settings.
- p2: **System Setting** buttons: INVOICE, PRINTER, CURRENCY, TECHNICAL SETTINGS, GENERAL, DATE FORMAT, BACKUP, EMAIL SETTINGS, WEIGHING SCALE, CODE FORMAT, FA FIELDS, ITEM FIELDS, CUSTOMER FIELDS, SUPPLIER FIELDS, C.I. FIELDS, REARRANGE, CLOUD SETTINGS, CUSTOMER DISPLAY, USER INTERFACE, ONLINE SHOP, FA SETTINGS, CATEGORY TREE, SMS SETTINGS, APPOINTMT FIELDS. → **Manage Item User Field**: grid Field Name, Field Type, Display Index, Is New Field, Rename Field Name, Current Version, Current Definition Date, Display On Web Page; Search; Total Records; Close.
- p3: **Add New Item User Field**: Field Name, Field Type (Lookup Value), Display Index, "Use In Category Tree"; group For Online Shop: Display On Page, Display as Filter; Create, Cancel.
- p4: field definitions; on Close: **Restart?** "Changes to custom field definition will not take effect till you restart the application. Do you want to restart the application now?" Yes / No.
- p5–6: Add New Item shows "User Field List" group with the new field (Brand) + browse button.
- p7: browse opens **Manage Brand** (Show Images, grid Name, Sort Index, OK, Cancel) → **Add Brand** (Brand, Sort Index, Change Photo / Remove Photo, OK, Cancel).
- p8: Manage Items filter panel: filter-mode button, "Refresh Filters" button; checkbox lists per Category and per user field (Brand: Axe, Garnier, Nivea); ticking filters the Items grid. Four filter buttons on the tool strip.
Domain: ITEMS / CUSTOM FIELDS / SETTINGS.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 4 of 13 views read in detail. Changed: yes (additions; relevant to D2-015 item filter strip). The guide shows a real brand's logo as sample data; not copied.
  - Add (Manage Item User Field, exact): toolbar Add, Edit, View, Delete, Import (down arrow), Export (up arrow), Reorder (coloured bars); search + Search + "!"; columns Field Name (sorted), Field Type, Display Index (sorted), Is New Field, Rename Field Name, Current Version, Current Definition Date, Display On Web Page; Total Records; Close.
  - Add (Add New Item User Field, exact): "Field Name:", "Field Type:" combo (Lookup Value …), "Display Index:", "Use In Category Tree" checkbox; group "For Online Shop": Display On Page, Display as Filter; Create / Cancel.
  - Add (Add Brand lookup value, exact): "Brand:" (the field name is used as the caption), "Sort Index :", Change Photo / Remove Photo links over a picture; OK / Cancel.
  - Add (Manage Items filter mode, exact): the category pane's second icon (funnel) switches the pane into filter mode; a mini-strip with red refresh ("Refresh Filters") and yellow ✕ (clear) appears; below it one checked list per filterable field, captioned "Category" and then each user field ("Brand"); ticking boxes in several lists ANDs them (Personal Care + Garnier → 1 item); "Total Records : 1".

## D663 How to use JioMoney as a payment mode
Pages looked: 1–8 (all viewed). TEXT_OK. sha ccd856d6194aabd2.
- p1–2: Settings → General → **General Setting** tabs Application, Item Definition, All Documents, Label, Stock Transfer, Customer Item. Application tab: Logo Setting (Change Logo, Remove Logo); Back Date (Use Max Back Date Period; Number of Days / Calendar Date of Month, Day in Month); Advance Functionalities (Show Image with Selection Box, Support Advance Tax Structure, Enable AMC Management, Enable Advance booking Management, Use Container Stock Transfer, Use Multiple Credit Card Terminals, Use Multiple Types of Credit Cards, Use Multiple Types of Food Coupons, Enable JioMoney Interface); Application (Idle Time For Logout minutes, Startup Windows "Billing Window", Warn To Change HDAdmin Password, Warn to change SQLite Database to SQL Server, Remind Database Backup); On Screen Numpad Keyboard group. Ticking "Enable JioMoney Interface" prompts **JioMoney Interface Password** ("Enter JioMoney Interface Activation Password", OK, Cancel).
- p3: Restart? "JioMoney interface setting will not take effect till you restart the application. Do you want to restart the application now?" Yes/No. After restart, System Setting shows a JioMoney button (plus ADDITIONAL LICENCES, EMPLOYEE FIELDS, TIME TOKEN FIELDS, Online Shop Synch).
- p4: **JioMoney Setting**: MID, TID, Sales Request Type, IMEI, Mobile ID, Merchant Name, Merchant Mobile No, Business Name, Merchant Address, JioMoney Server Url, Merchant City, Merchant State, Merchant Pincode, Merchant Category, Dealer Id, Dealer Sub Id, Dealer Name; Apply, Cancel.
- p5–6: Pay Now tabs scroll to Gift Card, Bank Transfer, Food Coupon, Sales Return, Advance Booking Amt, Exchange, JioMoney. JioMoney tab: Amount (Alt+A, Ctrl+P), "Enter or Scan Code", links "Specify JioMoney Activation" (→ **Add JioMoney Activation Code**, Activation Code, OK (F8), Cancel) and "View JioMoney Transactions".
- p7: Save Invoice; FA note: JIOMONEY account debited, Sales credited.
- p8: Manage Sales Invoice (search box "JioMoney"; Show Invoices Only Cleared / Pending / Delivered / Not Delivered / Web Order) → **JioMoney Transaction**: From/To Date, Show In Date Range, Show Only Success, Show Only Failed; grid Business Location, Cash Register, HDTransaction Number, Amount, Transaction Date, Status (Sucess / Failed).
Classification: payment-gateway integration specific to India → OUT_OF_APP_SCOPE for gateway; the pattern (wallet tab with amount + code, transaction log) is relevant to SmartPOS card/QR payments.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 2 of 10 views read in detail (others are settings screens already covered in D640/D642). Changed: yes (additions). The wallet gateway itself stays OUT_OF_APP_SCOPE; the screenshots show partly masked activation and scan codes — not copied.
  - Add (Pay Now payment tabs, full list in a 2017 build with every option on): Cash, Card, Cheque, Store Credit, Advance Amount, Approved Pending, Gift Card, Bank Transfer, Food Coupon, Sales Return, Advance Booking Amt, Exchange, <wallet>; the tab strip scrolls with ◄ ► arrows. Tax Details line format in VAT builds "Vat@5.5   0.07".
  - Add (wallet tab layout, exact): "Amount :" box + "Alt+A" + purple fill (Ctrl+P); "Enter or Scan Code :" box; two blue links "Specify … Activation" and "View … Transactions"; the right summary shows the mode name in maroon ("<Wallet> :  1.25"). Activation dialog: "Activation Code :" box, OK(F8) / Cancel.

## D664 How to use the on-screen numpad keyboard
Pages looked: 1–5 (all viewed). TEXT_OK. sha d5d20fce42fcaf7b.
- p1–2: Settings → General → Application tab → group **On Screen Numpad Keyboard**: radio "Show When Keyboard is Not Connected", "Always Show", "Never Show"; Apply. (Same tab also shows Financial Year Day/Month + "Apply date to existing records", Weighing Scale Barcode Sticker Settings: Barcode Prefix, Item Barcode Length, Including Prefix, Qty Length in Barcode, Decimal Points in Qty, Total Barcode Length.)
- p3: clicking Amount Received opens **Keypad**: display box; keys 1–9, 0, "."; Backspace, Del, Clear, "<-", "->", Settings, Done. **Keypad Settings**: Layout (1-2-3 top or 7-8-9 top), Show (three radios as above), OK, Cancel.
- p4–5: Pay Now (Tax Details e.g. Catering Levy, Service Tax, VAT) → Save Invoice (F8).
Logic: numpad appears for every amount entry (Express Pay popup, Pay Now, Receive Item) when Always Show.
Domain: SETTINGS / TOUCH INPUT.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 of 5 views read in detail. Changed: yes (important for D2-013 numpad and the billing screen).
  - Add (2016 main screen, exact): right panel order "Total Before Discount :" (blue link, orange-brown box), "Discount Included :" (blue box), "Total :" (gold, large, bold label), "Quantity Total :" (blue link, grey box), then "Customer :" blue link + …, "Sales Executive :" + …; Express Pay (F5) tile carries an orange running-man icon and Pay Now (F8) a coin-stack icon (2016 builds; V2 2019 tiles have no icons); Estimate (F11) / Save & Print Estimate (Alt F11) stacked; grid columns S No., Barcode, Item Name, Qty / Weight, Unit Price with Tax, Total with Tax, Item Level Discount Amount, Measuring Unit (column order is configurable); toolbar includes pink "%" (invoice discount) and teal "%" (item discount), a "TYXG" tax icon, a calculator and a customer icon.
  - Add (General Setting → Application 2016, exact): "Idle Time For Logout : [200] Minutes"; Back Date example "Use Max Back Date Period" ✓ with "Calendar Date of Month" and "Day in Month : 14"; group "Financial Year": "Day : [01 ▼]" "Month : [04 ▼]" + button "Apply date to existing records"; group "Weighing Scale Barcode Sticker Settings": Barcode Prefix [W], Item Barcode Length [6 ▼] "Including Prefix", Qty Length in Barcode [6 ▼], Decimal Points in Qty [3 ▼], "Total Barcode Length : 12" (computed); Advance Functionalities list in this build ends with "Use Stock In Transit" ✓.
  - Add (Keypad, exact): window "Keypad" with a display box at the top left; 3×3 digit grid (layout per setting), wide 0 and "." on the bottom row; right column Backspace (wide), Del / Clear, "<-" / "->", Settings (wide), Done (tall, large font). "Keypad Settings": group "Layout" with two radios drawn as digit grids (1-2-3 on top, or 7-8-9 on top, 0 below), group "Show" with Show When Keyboard is Not Connected / Always Show / Never Show; OK / Cancel. The keypad opens when an amount box (e.g. Amount Received) is clicked.

## D665 How to use the same EAN code for multiple items
Pages looked: 1–7 (all viewed; p7 blank last page; screenshots on p3–6 render clipped in the PDF). TEXT_OK. sha dddea6cbdc48ac75.
- p1: V2 Settings grid (Invoice, Printer, Currency, Technical, General, Date Settings, Backup, Email, Weighing Scale, Code Format, FA Fields, Item Fields, Customer Fields, Supplier Fields, Customer Item Fields, Rearrange, Cloud Settings, Pole Display, User Interface, Online Shop, FA Setting, Category Tree, SMS Settings, Appointment Fields, Additional Licenses, Employee Fields, Time Token); Manage Item User Field.
- p2–3: Add New Item User Field: Field Name "EAN", Field Type **Alternate Barcode**, Display Index; Display On Page; Create. Restart? prompt.
- p4: second item with same EAN → warning, Yes saves (warning text not visible in clipped image).
- p5–6: scanning the EAN in Barcode field opens **Select Item For Alternate UserField Barcode**: checkbox "Do not show negative stock"; grid Item Name, Barcode, SalesPrice, MRP, Stock; OK. Works in Sales Invoice, GRN, Transfer Stock, Sales Return, Purchase Return.
Logic: alternate barcode not unique; scan with several matches shows a picker.
Domain: ITEMS / BARCODE / BILLING.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 3 views read; four screenshots are black below their top strip inside the PDF (confirmed, not a render fault), so the duplicate-EAN warning and the "Select Item For Alternate UserField Barcode" picker stay UNREADABLE as pictures (first-pass text reading stands). Changed: yes (minor additions; relevant to D2-014).
  - Add (Add New Item User Field V2, exact): underlined mnemonics N (Field Name), T (Field Type), I (Display Index); Field Type list includes "Alternate Barcode"; for that type the "Use In Category Tree" box and "Display as Filter" are not shown — only "Display On Page" under "For Online Shop". Restart? text: "Changes to custom field definition will not take effect till you restart the application." / "Do you want to restart the application now ?" (space before "?"), Yes / No.

## D666 How to view batch details of an item
Pages looked: 1–3 (all viewed). TEXT_OK. sha ded813768ce8c559.
- p1–2: Manage Items → "Show Batch Detail" → Item Batch Manager (as D653) with rows Total Quantity, Sales Measuring Unit, Batch Number, Expiry Date, Supplier Name, Manufacturing Date; Total Records : 2; Close.
- p3: toolbar buttons: Update Batch details; View Item Batch Detail; Delete Item Batch Detail ("Once a transaction is made with any batch, you won't be able to delete that batch."); Item Batch Sales History (→ Sales Invoice Manager); Item Batch Sales Return History (→ Return Item Manager); Item Batch Purchase History (→ Receive Item Manager); Item Batch Purchase Return History (→ Purchase Return Manager).
Domain: ITEMS / BATCH.
- **Deep pass (zoomed crops, 2026-12-20):**
  - 1 new view (2016 build). Changed: minor. Adds that the "Show Batch Details" icon sits in the Items toolbar next to the stock icons (yellow box with batch symbol), and the 2016 Item Batch Manager uses the XP-style window with the same toolbar (Update, View, Delete, sales/purchase cart icons, van icons) and fields as D641.

Next: D667
