# SmartPOSv1 Barcode Printing (Set-Up > Barcode Printing): gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/16_Barcode_Printing/` (0134-0139).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.88 WPF units).
`HDPOS_Investigation/button_audit` has no entries for stickers.

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0134 | Barcode Printing page (sticker sheet settings) | `Views/BarcodePrintingView.cs` |
| 0135, 0136 | Add New / Modify / View Sticker Sheet Setting | `Views/StickerSheetWindow.cs` |
| 0137 | Report Navigator (Stickers group picker) | `ReportNavigatorWindow` in `Views/ReportManagerView.cs` |
| 0138, 0139 | Sticker print preview | `Views/PrintPreviewWindow.cs`, `ReportRenderer.RenderStickers` in `Services/ReportEngine.cs` |
| data | settings, sticker lines, designs | `Models/Reports.cs`, `Services/StoreData.Reports.cs`, `Services/ReportCatalog.cs`, `Services/ReportLayouts.cs` (`Sticker`) |
| icons | bp_ tiles | `Assets/Toolbar/make_icons.py reports` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Set-Up > Barcode Printing | placeholder page | list page with New, Modify, View, Delete and the design tile as 0134; columns Sticker Sheet Setting Name / Description; starts at "Total Records : 0" |
| Form | n/a | 935 x 682 as 0135: eight tiles, Name, Description, Sticker Sheet Design Name with "...", Add Item box (Barcode, Item Name ..., Search Code ...), the four margins in Millimeters, Blank Stickers (0), Stickers In one Row (4), Print each page as a separate Print Job, Ask for batch when adding the item, Fill Field1 With Rate Card Text, the grid (SNo., Barcode, Item, Quantity, Packaging Date, Batch Number, Expiry Date, Sticker Field1, Sticker Field2), Total Sticker Quantity, Printer, Print Preview (F5), Print, Save (F8), Cancel |
| Adding items | n/a | Enter in Barcode (barcode or item code), Item Name or Search Code adds the item; "..." opens the item picker; the same item again adds one to its quantity; with "Ask for batch" a batch item opens Select Item With Batch |
| Imports | n/a | items from a GRN, a stock transfer, a sales invoice or a CSV file saved from Excel (cancel the file picker to save an empty template) |
| No design | n/a | Save, Print Preview and Print without a design say "You need to select a 'Sticker Layout'." (0136); Save then opens the Report Navigator |
| Design picker | n/a | "..." opens the Report Navigator on the Stickers group (0137, 11 designs from "Sticker -  48mmX24mm") |
| Print | n/a | stickers are laid out per the design's sticker size, margins, gaps, blank stickers and stickers per row; Quantity prints that many copies; the preview shows the item name, barcode and "Product Price" (0138) |
| Design tile | n/a | opens the layout designer on the chosen sticker design; a saved layout changes the next preview |
| Entry points | "not built" | GRN's and Manage Stock's "Print Barcode Labels" tiles open the form already filled with the GRN's items or the selected items |

## Still different / guessed
- Only the red Remove, the truck (GRN) and the "$$" design tile can be read on 0135. The other five tiles are guesses from their pictures: Add From Stock Transfer, Add From Purchase Order (not built: SmartPOS has no purchase orders), Add From Sales Invoice, Set Dates For All Items and Import From Excel.
- Seven of the 11 sticker design names are guesses; only four are readable on 0137.
- "Fill Field1 With Rate Card Text" writes "MRP x Our Price y" (or "Price y") into Sticker Field1 (guess).
- Dates in the grid are typed as dd/MM/yyyy (the reference column type is not visible).
- A part quantity from a GRN or transfer (2.5 kg) gives one sticker per started unit (guess).
- The page's design tile and the form's design tile change the shared sticker design, so every setting that uses it changes too.
