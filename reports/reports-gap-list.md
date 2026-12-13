# SmartPOSv1 Reports (Set-Up > Reports): gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/14_Reports/` (0097-0114, 0131-0133).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.88 WPF units).
`HDPOS_Investigation/button_audit` has no entries for reports, so behaviour comes from the screenshots alone.

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0097-0100, 0131 | Report Manager (Set-Up page) | `Views/ReportManagerView.cs` |
| 0101, 0132 | Set Parameter Values / Choose Report Action | `Views/ReportParameterWindow.cs` (`ReportParameterWindow`, `ReportRunner`) |
| 0102, 0103 | Print preview | `Views/PrintPreviewWindow.cs` |
| 0104 | Modify Report (query definition) | `Views/ModifyReportWindow.cs` |
| 0105-0107, 0110-0114 | Report Layout Designer Form | `Views/ReportLayoutDesignerWindow.cs` |
| 0108, 0109 | Layout Xml (Show Layout XML) | `Views/LayoutXmlWindow.cs` |
| 0133 | Report result grid | `Views/ReportResultWindow.cs` |
| data | reports, groups, layouts, queries, printing | `Models/Reports.cs`, `Services/ReportCatalog.cs`, `Services/ReportEngine.cs`, `Services/ReportLayouts.cs`, `Services/ReportQueries.cs`, `Services/ReportPrinting.cs`, `Services/StoreData.Reports.cs` |
| icons | rp_ tiles | `Assets/Toolbar/make_icons.py reports` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Set-Up > Reports | placeholder page | Report Manager page: 16 tiles in groups 4 / 1 / 2 / 4 / 2 / 1 / 2 as 0097, "Report Def Groups" tree (All and 27 groups), the five filters, Name / Description / Search Code / Hot Key / Report Format / Last Run Date, 27 reports a page with Previous Page / Next Page and `Showing "27" Records` |
| Report list | n/a | about 45 reports: the 0097 first page in order, the SalesInvoice group of 0098-0100, grid reports for sales, stock, GRN, tax and returns, and 11 sticker designs |
| Run | n/a | Enter, double-click or the Run tile opens Set Parameter Values (0101) or Choose Report Action (0132, no parameters); a report's hot key runs it from the page |
| Set Parameter Values | n/a | the five small tiles (PDF, Excel, Mail PDF, Text, SMS), the parameter row with "..." (Sales Invoice picker), Printer, Preview Report, Print Report (F8), Cancel |
| Print preview | n/a | maximized window: print tile, zoom box (Auto, 500% to 10%), 1 / 2 / 3 / 4 / 6 page buttons, Close, Page number with up / down; grey ground with shadowed pages; PageUp / PageDown, Ctrl+P, Ctrl +/- |
| Layout engine | n/a | reads the layout XML of 0108 / 0109 (page settings, report header, page header, item template with composite groups, report footer, total fields, fonts, lines, rectangles, images, barcodes) and draws pages; roll receipts grow with their lines |
| Invoice layouts | n/a | Sales Invoice_Grocery (3 inch, the default invoice report), Loyalty MRP 3 inch, A4 invoice and a text invoice, all with SmartPOS sample data only |
| Result grid | n/a | grid reports with no layout open the read-only grid of 0133 with a Save menu (CSV); Print uses a generated A4 grid layout |
| Modify Report | n/a | Report Name, Format with Define Layout / Change / Add Image, Search Code, Hot Key, the three checks, Description, DB objects tree, Primary / Secondary / Dynamic objects, Select Columns, Parameters, Search Conditions, Sort Order, Join / Group By / Having, Update (F8) |
| Layout designer | n/a | maximized form, menu Show Layout XML / Set Layout XML / Remove Layout, bands drawn as 0105, selectable and draggable elements (arrow keys nudge, Shift x10, Delete), Selected / Fixed / Total Fields, Report / Page / Element property grids, Save / Cancel |
| Clone, export, import | n/a | Clone makes "Copy of X" (then "Copy (n) of X") under the original; Export / Import write and read a `<SmartPOSReport>` XML file; Reload System Reports puts back missing system reports |
| Groups | n/a | New / Modify / Remove Group and Remove Reports From Group (greyed on All); Activate / Deactivate |
| Invoice printing | "not built" | Sales Invoices' Print Original Invoice and Download Pdf tiles, Invoice Details' F8 and Pay Now's Print use the default invoice report |

## Still different / guessed
- 0131 shows a search error in the reference (a bug). SmartPOS searches every page without an error; the bug is not copied.
- When "Show All Reports Under report group" is unticked SmartPOS shows only reports whose first group is the selected one (guess).
- Show Images shows a picture per Report Format (guess: the reference column is not visible).
- Paging links sit around the record count under the list (their exact place is cut off on 0097).
- The Hot Key list offers Ctrl+Shift+F1 to F12 only (guess).
- Tooltips of the five Set Parameter Values tiles are guesses from their pictures. Mail PDF and SMS are not built; Text works for text reports only.
- A sticker report run on its own previews the first 12 items for sale (guess; the reference never shows this).
- The query parts in Modify Report are kept but do not change the rows: every report runs from a fixed SmartPOS source. The DB objects tree lists SmartPOS's own tables, not the reference's.
- Unit of Measurement in the designer is fixed to Pixel. Table and Conditional Group elements say "not built yet".
- New Script Report and Linked Folders say "not built yet".
- PDF output goes through the "Microsoft Print to PDF" printer, which asks where to save.
- Pay Now's Print prints straight to the default printer with the default invoice report. Express Pay (F5) does not print (the reference behaviour is not recorded).
- Grid report columns beyond what 0133 shows are guesses.
