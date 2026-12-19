# cbatch_21 visual findings

Investigation only. Every page image for D451 through D457, D462, D463 and D465 was opened (full page JPG). Live original and SmartPOS were not opened.

## D451 How to Import items in Purchase Order
- pages looked: 9/9
- contacts: 3
- topics: PURCHASE_ORDER, EXCEL_IMPORT
- Add barcode or item name and quantity in Excel and upload into a PO instead of adding each item.
- Main billing, Set-Up. 2nd page Purchase Order. Purchase Orders manager, Create PO. Filters Show All, Show Active, Show Pending, Show Complete, Auto Generated. Columns PO Number, PO Status, PO Type, PO Date, Supplier Name, Created By. Total Records 0 in the empty sample.
- New General PO. Tool strip Create Template for PO. Information: `Your start up Import data file is created as "C:\Users\HD111\Documents\HDPOS\ItemListForPurchaseOrder.XLSX".` OK.
- Excel ItemListForPurchaseOrder.XLSX, sheet ItemList. Headers BARCODE, ITEMNAME, QUANTITY. Step: enter the Barcode, item name (optional) and required quantity.
- Sample rows: T00001 qty 15, T00002 qty 5, T00003 qty 10, T00004 qty 12. Save.
- Import Items from Excel. Open dialog, type Excel Files, file ItemListForPurchaseOrder. Open.
- Processing Excel File: `Done processing Excel file.` Lines 3 to 6: `Item with barcode "T00001" was added successfully.` through T00004. Close.
- Grid after import: 1 Zespri Potato T00001 Paid Qty 15 Free 0 Total 15 Item Unit Price 17.86 Discount 0.00; 2 Zespri Apples T00002 qty 5 price 44.64; 3 Zespri Banana T00003 qty 10 price 22.32; 4 Zespri Green Capsicum T00004 qty 12 price 11.61. Total Tax 102.43, Total Amount 956.05.
- Select supplier and delivery location, Save or Save & Print. Sample Supplier National Traders, Supplier's Email mallnnl@gmail.com, Supplier's Number 9191910000, Deliver To HD Fruits. Buttons Save & Print (F5), Save (F8), Cancel.
- unread: none

## D452 How to import new (customized) reports to software
- pages looked: 1/1
- contacts: 1
- topics: REPORTS, IMPORT
- Text-only. Shorter duplicate of the D449 flow, without screenshots or the success caption.
- Go to Set-Up → Reports. Click Import from tool strip. Select the report file and Open. Confirmation message of report imported successfully, OK. The added report can then be used.
- unread: none

## D453 How to increase stock of a new item using GRN (where item name has item template used)
- pages looked: 16/16
- contacts: 4
- topics: GRN, ITEM_TEMPLATE, USER_FIELDS, CATEGORY_TREE, EXCEL_IMPORT, STOCK
- Stores that use item name templates to make item names unique from a combination of user fields. In GRN the user can create new items and enter user field values so items are created as defined by the item name template.
- Flow: create user fields and define an item name template; define a Category tree; Create GRN and upload items using Item entry by template.
- Set-Up 4th page Settings, Item Fields. Manage Item User Field, Add Item User Field. Add New Item User Field: Field Name, Field Type, Display Index, For Online Shop checks Display On Page, Display As Filter, Select For Oneup. Create / Cancel.
- Sample field Brand, Field Type Lookup Value, Display Index 1, Display On Page checked. Two more fields Color and Size.
- Manage Item User Field after create, Total Records 3: Brand Lookup Value Display Index 1, Is New Field Yes, Current Version 1, Current Definition Date 08/04/2016; Color index 2; Size index 3.
- Item Unique Name template. Template sample `[Name]-[ufColor]-[ufSize]-[ufBrand]`. DOUBLE CLICK the field name to add it. Fields listed: [Name], [Category], [Barcode], [SearchCode], [ufBrand], [ufColor], [ufSize].
- Example item Cotton Shirt with Color Red, Size XXL, Type Designer Shirts, Code 144567. Sample templates and names: Template 1 `[Name] - [Color] - [Size] - [Type] - [Code]` name `Cotton Shirt - Red - XXL - Designer Shirts - 144567`; Template 2 `[Name] ([Type]) ([Code]) (C- [Color])_[Size]` name `Cotton Shirt (Designed Shirts) (144567) (C- Red)_XXL`; Template 3 `[Name]-[Size]_[Type], Color: [Color] ([Code])` name `Cotton Shirt-XXL_Designer Shirts, Color: Red(144567)`. Apply to all items / Apply / Close.
- Category tree sets the order user fields are displayed on New GRN. Set-Up 4th page Settings, Category Tree. Category Tree Manager. Add Category Tree, Category Tree Name View1, OK / Cancel.
- Select the created tree. Move fields from Available fields to Selected Order. Sample order Category-Brand-Color-Size. Save, Close. Total Records 2: Default Is Used For EShop No; View1 No.
- Set-Up 1st page GRN. GRN Manager, Add simple GRN. Sample GRNs dated 07/06/2019, Total Records 8.
- New GRN: check Item Entry By Template, select Filter Hierarchy (Category Tree name). Grid columns then change to the Category tree columns. Sample GRN Number Hyp-R00021, Filter Hierarchy View1, Date 11/06/2019, Received Items On Date 11/06/2019, State Code Karnataka - 29. Columns S No., Category, Name, Brand, Color, Size, Barcode, Item Name. Checks Auto Save in Draft Every 2 Minutes, Keep Focus on Last Added Item, Show Images, Item Entry By Template, Create Item If not Exist.
- For Excel upload: select Create Item If not Exist. Create Excel Template for GRN. Excel ItemListForGRN.XLSX sheet ItemList. Headers include CATEGORY NAME, HSN, UFBRAND, UFCOLOR, UFSIZE, RECEIVEDPAIDQTYORWEIGHT, ITEMUNITPRICEBEFORETAX, ITEMLEVELDISCSUBTOTALAFTERTAX, SALESPRICE, MRP. Enter Category, Name, Brand, Color, Size and save.
- Sample Excel rows: Clothes Shirt-1 Lee White S qty 10 sales 1000 MRP 1000; Shirt-2 Puma Black XL 8 / 1200 / 1200; Shirt-3 Lee Blue S 5 / 800 / 800; Shirt-4 Puma Gray XL 20 / 1400 / 1400; Shirt-5 Lee Black S 10 / 1500 / 1500; Shirt-6 Puma White XL 15 / 1600 / 1600; Shirt-7 Lee Gray S 12 / 1800 / 1800; Shirt-8 Puma Blue S 5 / 1000 / 1000.
- Upload Item for GRN. Processing Excel File shows errors. Create Item If no exist creates any new item that does not already exist.
- Sample added rows: T00097 Shirt-6-White-XL-Puma qty 15; T00098 Shirt-7-Gray-S-Lee qty 12; T00099 Shirt-8-Blue-S-Puma qty 5. Measuring Unit Qty.
- Processing result: `Done processing Excel file.` LineNo 6 Item with name "Shirt-6-Black-S-Lee" added successfully; LineNo 7 Shirt-6-White-XL-Puma; LineNo 8 Shirt-7-Gray-S-Lee; LineNo 9 Shirt-8-Blue-S-Puma. Close.
- After upload GRN grid shows Clothes Shirt-5 Lee Black S T00096 Shirt-5-Black-S-Lee; Shirt-6 Puma White XL T00097 Shirt-6-White-XL-Puma; Shirt-7 Lee Gray S T00098 Shirt-7-Gray-S-Lee; Shirt-8 Puma Blue S T00099 Shirt-8-Blue-S-Puma. Supplier National Traders, Warehouse Hyper Drive Grocery Store, Place of Supply Karnataka - 29, Number of Packages 85.00. Buttons Hold, Save In Draft (Ctrl+S), Save & Print (F5), Save (F8), Cancel.
- 1st page Item, Manage Items. Total Records 8. Shirt-1-White-S-Lee T00092 MRP 1,000.00 Sales Price 1,000.00 Qty Qty; through Shirt-8-Blue-S-Puma T00099 1,000.00 / 1,000.00.
- unread: none

## D454 How to increase the sales price of all items in stock by certain percentage
- pages looked: 7/7
- contacts: 2
- topics: ITEMS, SALES_PRICE, EXCEL_IMPORT, BACKUP
- Set-Up, Item. Manage Items. Export Item List to Excel. Save As File name Item List, type Excel Workbook(*.xlsx), Save.
- SUCCESS: `"Item List" was saved successfully as "C:\Documents and Settings\SRUJANA\Desktop\Item List.xlsx".` OK. Excel opens.
- Rename column SALESPRICE to Old Sales Price. Add SALESPRICE after Old Sales Price. Add the increase formula to SALESPRICE and MRP.
- Example 5 percent: new sales price = old sales price + (old sales price * 5%). Sample formula `=N2+(N2*5%)` where old sales price column is L.
- Sample Toys rows before change: Hot wheels Blue T00001 1100 / 1050 / 1050; Teddy Bear T00003 1200 / 1260 / 1260. Sheet ItemList_20150524130947.
- Manage Items, Upload Items. Warning: `This functionality makes bulk changes to your data.` `We suggest that you back up your database before making bulk changes to your data. Do you want to back up your database now?` Yes / No / Cancel. Yes.
- Save Database backup File As type Database Backup Files (*.bak). File name BackUp.
- Database backup in progress: `Trying to back up the database, please wait...` Success: `Database is backed up successfully.` OK.
- Import Data for Items: `You can create many items in the system by uploading a Microsoft EXCEL file.` `If you do not have Excel installed, you can upload a text file with values separated by '|' characters.` For Excel 2007 and later / For Older versions of Excel / For '|' separated values in a text file. Select File, 3-dotted button. Start Import.
- Checks: Do not Create new Godowns and Suppliers; Ignore Errors and Import valid records (In case of errors Stock will not be created.); Allow Special Characters in Barcode.
- Log: Line No: 2 Item "Bat Man" updated successfully through Line No: 12 Item "Teddy Bear" updated successfully. Import: `Import of "C:\Documents and Settings\SRUJANA\Item List.xlsx" is completed successfully.` OK.
- Manage Items after import, Sales Price and MRP highlighted. Donald Duck soft toy T00007 1,155.00 / 1,155.00; Dora Doll T00005 1,260.00; Hot wheels Blue T00001 1,260.00; Micky Mouse Club set T00006 1,260.00; Play Session T00040 630.00; Process Story Book T00010 1,575.00; Remote Helicopter T00002 1,575.00; Sand play tools T00004 525.00; Spiderman Mask T00009 1,413.00; Teddy Bear T00003 1,260.00. Total Records 11.
- unread: none

## D455 How to increase the toolbar buttons' size and change color of rows in HDPOS smart
- pages looked: 4/4
- contacts: 1
- topics: USER_INTERFACE, SETTINGS, BILLING_UI
- Set-Up, 4th page Settings, User Interface. User Interface Setting, Tabular Setting.
- Colours: Normal Row Back Color, Normal Row Text Color, Alternate Row Back Color, Alternate Row Text Color, Selected Row Back Color, Selected Text Color, Back Ground Color For Empty Grid, Column Header Text Color, Column Header Back Color.
- Checks: Allow To Resize and Reorder Columns in Search Grids; Remember Column Sizes and Order After Application Close; Factory Reset.
- Fonts: Column Header Font verdana,8.25,style=Bold. Cell Font verdana,8.25,style=Regular. Change Col Header Font / Change Cell Font.
- Toolbar Button Size default 25. Sample sizes 25, 50 and 75 are displayed. Sample grid columns First, Sample Column Second, values HDPOS / Hyper Drive Information Technology Pvt Ltd.
- Change background, text and row colours. Click the colour, pick from Colour palette, OK. Toolbar Button Size sample changed to 50.
- Apply. Restart the application so the changes take effect on the main invoice screen. After restart, button sizes and colours follow the settings. Sample invoice shows 6 lines, Total 1,787.00.
- unread: none

## D456 How to install HDPOS smart CS(Client Server)
- pages looked: 9/9
- contacts: 3
- topics: CS, INSTALL, IIS, CLIENT_SERVER
- OUT_OF_APP_SCOPE installer. 30 days FREE TRIAL. Client-server can be installed on PCs with different hardware/software subject to Basic System Requirement.
- Download from http://www.hyperdrivesolutions.com/hdpos-smart/download, Download HDPOS CS. Needed for multiple cash registers and a single database server.
- Start, type cmd. Right-click cmd.exe, Run as administrator. Type cd\ and Enter to root. cd to the download folder. Sample command `"hdpossmartv2-server-setup.msi"`.
- Welcome to the HDPOS Smart Server V2 Setup Wizard. Next.
- Select Installation Address: Site Default Web Site, Virtual directory HDPOSServer, Application Pool DefaultAppPool. Disk Cost. Next. Confirm Installation. Next.
- Yes if prompted. Installing HDPOS Smart Server V2, Please wait. Installation Complete: `HDPOS Smart Server V2 has been successfully installed.` Close.
- Start, type iis, Internet Information Services(IIS) Manager. Application Pools, DefaultAppPool, Advanced Settings. .NET CLR Version v4.0, OK. DefaultAppPool then shows Started v4.0 Integrated.
- Windows 7 and higher: Enable and configure IIS. Control Panel, Programs, Turn Windows features on or off. Internet Information Service, Web Management Tools, IIS6 Management Compatibility, IIS Metabase and IIS6 configuration compatibility.
- Collapse Web Management Tools. World Wide Web Services, Application Development Features. Select ASP.net and .NET Extensibility if not selected. Screenshot also highlights ASP NET 3.5 and ASP NET 4.7. OK.
- Client browser page `http://<your server's ip address>/HDPOSServer/Home.aspx`, sample `http://192.168.13.105/HDPOSServer/Home.aspx`. Download HDPOS. Version Number : 3.0.0.22, Release Date : 29 Nov 2018, Status : Healthy.
- Which Server? Server Name to Connect sample `http://192.168.13.105/HDPOSServer/`. Do not ask again. OK.
- Register client, enter key from mail. Register server, enter key from mail. Trial mode.
- NOTE 1: Both Server and Client systems need Dotnet 4.0 or higher. NOTE 2: On the server, IIS has to be configured with Dotnet 4.0 for DefaultAppPool.
- p09 is a blank branded page with footer only.
- unread: none

## D457 How to install HDPOS smart SA(Stand alone)
- pages looked: 3/3
- contacts: 1
- topics: INSTALL, STANDALONE
- OUT_OF_APP_SCOPE installer. 30 days FREE TRIAL. Stand-alone can be installed subject to Basic System Requirement.
- Download HDPOS SA from http://www.hyperdrivesolutions.com/hdpos-smart/download. This is full functionality software download. Register for free and get a trial license key for 30 days.
- Note: if you are running Windows XP and facing problems with application installation, most likely you need framework 3.5 runtime.
- Double-click the downloaded file. Welcome to the HDPOS smartV2 SA Setup Wizard. Next.
- Select Installation Folder default `C:\Program Files (x86)\HDS\HDPOS\HDPOS-smartV2.SA\`. Everyone / Just me. Next. Confirm Installation. Next. Yes if prompted.
- Installing HDPOS smartV2.SA, Please wait. Installation Complete: `HDPOS smartV2.SA has been successfully installed.` Launch HDPOS smartV2.SA. Close and run the application.
- unread: none

## D462 How to integrate a Phoenix weighing scale with HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: WEIGHING_SCALE, HARDWARE, SETTINGS
- HARDWARE_DEPENDENT. Set-Up, 4th page Settings, Weighing Scale.
- Weighing Scale Setting. Check `Weighing scale used while selling`. Serial Port sample COM4.
- Port Setting sample before Phoenix change: Bits per second 2400, Data bits 8, Parity None, Stop bits 1, Handshake None. Needs 2Way Communication to Get Weight unchecked. Allow to Change Weight checked. Apply / Cancel.
- Select the Serial Port. For Phoenix, select 9600 in Bits per second. Apply. Screenshot then shows Bits per second 9600, Data bits 8, Parity None, Stop bits 1, Handshake None.
- unread: none

## D463 How to integrate weighing scale with HDPOS smart
- pages looked: 3/3
- contacts: 1
- topics: WEIGHING_SCALE, HARDWARE, SETTINGS
- HARDWARE_DEPENDENT. Same Weighing Scale Setting dialog as D462, with field explanations.
- Check Weighing scale used while selling. Select Serial Port, sample COM4. Screenshot before change shows Bits per second 2400.
- Change Port settings as required, then Apply.
- a. Bits per second: value specified by the manufacturer. Usually 9600.
- b. Data bits: default 8.
- c. Parity: no parity bits by default.
- d. Stop Bits: default 1 stop bit.
- e. Handshake: No handshake by default.
- f. Need 2Way Communication to Get Weight: unchecked by default. Check if the scale needs two-way communication.
- g. Allow to Change Weight: if checked, the weight of the item being weighed can be changed. Else the weight sent from the weighing scale must be used.
- unread: none

## D465 How to Issue Gift Card to a Customer
- pages looked: 4/4
- contacts: 1
- topics: GIFT_CARD, CUSTOMER, SET_UP
- Issue Gift Card records gift cards already issued before this application, and can also issue a new gift card.
- Main Invoice Screen, Set-Up. 3rd page Gift Card. Manage Gift Card, Issue Gift Card.
- Sample Gift Cards Total Records 2 before issue: Hyper Drive Fashions ABC123 Gift Card Amount 1,000.00 Balance 1,000.00 Status Issued 31/03/2020 12:35 PM Has Gift Card Exp No; PMQTQM6BGD 500.00 / 500.00 Issued 14/04/2016 02:46 PM No.
- Filters: Show All, Show Issued Gift Card, Show Cancelled Gift Card, Show Zero Balance Gift Card, Show Expired Gift Card, Show Valid Gift Card.
- Issue Gift Card: Select Business Location Hyper Drive Fashions. Item Name Gift Card - 1000. Gift Card Price read-only, auto filled 1,000.00. Gift Card Value 1,000.00. Gift Card Number ABC123, Get Code for a new gift card. Print Gift Card. OK / Cancel.
- After issue Total Records 3, new row Hyper Drive Fashions DQ9ABCRNDL 200.00 / 200.00 Issued 14/04/2016 02:47 PM Has Gift Card Exp No.
- PDF page footer on the last image reads Page 4 of 3. Image count is 4.
- unread: none
