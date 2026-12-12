# SmartPOSv1 Items (Set-Up > Items): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/07_Items/` (0053-0060).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0053, 0058 | Item Manager (empty search; after the test item is added) | `Views/ItemManagerView.xaml(.cs)` (new, page inside Set-Up) |
| 0054, 0057 | Add New Item (empty; filled with the test item) | `Views/ItemFormWindow.xaml(.cs)` (new; also Edit Item and View Item) |
| 0055 | Category Manager picker | `Views/CategoryManagerWindow.xaml(.cs)` (new) |
| 0056 | Tax Manager picker | `Views/TaxManagerWindow.xaml(.cs)` (new) |
| 0059 | Bulk Edit | `Views/BulkEditWindow.xaml(.cs)` (new; also Assign Sales Price to Multiple Items) |
| 0060 | Item Sales History (Corn Flakes) | `Views/SalesInvoiceManagerWindow` restored and filtered by `SalesInvoiceManagerContext.ItemCode` |
| (none) | small Add / Edit / View forms, list pickers, history lists | `Views/FieldFormWindow.cs`, `Views/PickerWindow.cs`, `Views/ListReportWindow.xaml(.cs)` |

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Item Manager tool strip | n/a | 40 px tiles in groups 4/3/3/2/2/2/2/7/3/2, help tile at the right |
| Filter panel | n/a | list / filter-like / category / expand / collapse tiles, refresh and clear mini tiles, ticked Category, Brand and Type lists; the panel hides with the back tile |
| Item list | n/a | pictures (Show Images), bold wrapped rows, the 17 columns of 0053, Show Inactive Items Only, Show Purchase Price, search / ! / -> , Next Page, record count; new items list first (0058) |
| Add New Item (0054, 0057) | n/a | every field of the form at the reference positions; pickers for category (0055), tax (0056), units, brand, type and supplier; picture Add / Remove / Save; Define Barcode; F6 save and clone, F7 save and continue, F8 create |
| Saving an item | n/a | appears at the top of Item Manager and can be sold at once on the billing screen (unless Not For Sale or inactive) |
| Category Manager (0055) | n/a | 788x522, tiles, Show Images, large rows, Name / Description / Barcode Prefix / Not For Portal / Display Index; Add / Edit / View / Delete work |
| Tax Manager (0056) | n/a | 823x467, Tax Name / Tax Percent / Is Tax Structure / In State; "VAT" (5.5%) as in the reference; Add / Edit / View / Delete work |
| Bulk Edit (0059) | n/a | 976x560 with every group of the reference: flags, online, HSN, category, supplier, keywords, accessories, description, pricing increase / decrease, packaging, taxes, brand / type; Apply To Selected / Apply To All |
| Item Sales History (0060) | n/a | the Sales Invoice Manager opened restored, listing only invoices that sell the item |
| History tiles | n/a | Purchase Price History, Sales Price History, Purchase History and Sales Return History open lists |
| Show Stock, Batch Detail, Change Price, Export | n/a | open Item Stock Details, the batch list, a price prompt and a CSV export |

## Still different / guessed
- Seven tiles at the right end of the Item Manager show no tooltip in the reference; their names are guesses (Item Variants, Variant Groups, Customer Wise Item Price, Item Expiry Report, Upload Item Pictures, Label Manager, Merge Items).
- Not built (the tile says so): Bill Of Material, Send to Weighing Scale, Sort Definition, Upload Items, Item Group, Purchase Return History, Purchase Order History, Label Manager, Item Sales Graph, Merge Items, Item Variants, Variant Groups, Customer Wise Item Price, Item Expiry Report, Upload Item Pictures, Show Items As Tiles.
- Tax Manager tiles after Delete: "Lower Tax Rate" and "Raise Tax Rate" (not built) and "Tax Structure Detail" are guessed names.
- The tax list also holds CGST@6, CGST@14, GST@12, GST@28 and IGST@18, which the reference does not show; the sample items use them.
- A new item with no tax is saved as Exempt.
- Show Variants also changes nothing: items have no variants yet.
- The small Add / Edit / View forms of Category, Tax and Supplier never appear in the screenshots; they follow the other SmartPOS dialogs.
- Item pictures are kept only while the app runs.
