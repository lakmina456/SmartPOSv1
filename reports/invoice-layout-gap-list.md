# SmartPOSv1 invoice layouts (XML4 invoice format test): gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/15_XML4_Invoice_Format_Test/` (0115-0130, 0237-0241).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.88 WPF units).
This folder is a walk-through: clone the Grocery invoice report, paste a new layout XML, save, and preview invoice I00013.

| Ref | Step | SmartPOSv1 file |
|---|---|---|
| 0115, 0127, 0237 | Clone Sales Invoice_Grocery, the copies in the list | `Views/ReportManagerView.cs`, `Services/ReportCatalog.cs` (`Clone`) |
| 0116-0121 | Layout designer on the copy, Selected Fields list | `Views/ReportLayoutDesignerWindow.cs`, `Services/ReportQueries.cs` (`InvoiceFields`) |
| 0122, 0123, 0238 | Layout Xml Input Form (Set Layout XML) | `Views/LayoutXmlWindow.cs` (editable mode) |
| 0124, 0125, 0239 | Designer after the XML is applied, band zoom | `Views/ReportLayoutDesignerWindow.cs` |
| 0126 | Modify Report after the layout save | `Views/ModifyReportWindow.cs` |
| 0128 | Set Parameter Values for the copy | `Views/ReportParameterWindow.cs` |
| 0129, 0130, 0240, 0241 | Print preview of the new layout | `Views/PrintPreviewWindow.cs`, `Services/ReportEngine.cs` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Clone | n/a | "Copy of Sales Invoice_Grocery" appears right under the original with today's Last Run Date; a second clone is "Copy (2) of ..." (0237) |
| Rename | n/a | Modify Report renames the copy; the list shows the new name at once (0127) |
| Set Layout XML | n/a | the small "Layout Xml Input Form" with OK / Cancel; a layout that does not parse shows the reason and keeps the old one |
| Apply | n/a | the designer redraws the bands, fields and totals from the pasted XML (0124, 0239) |
| Save | n/a | Save in the designer, then Update (F8) in Modify Report, stores the layout on the copy; the next preview uses it, so a saved layout changes the preview |
| Preview | n/a | Run > parameter "Sales Invoice Number" > Preview Report draws the invoice with the copy's layout: header, item lines, totals, amount in words, tendered and change |
| Saved invoice data | no tendered / change | `SavedInvoice.TenderedAmount` and `ChangeDue` are kept when Pay Now saves, for the layout's Tendered / Balance fields |

## Still different / guessed
- The XML4 layout text itself is not shipped: it holds a real shop's name, phone and address. The sample layouts use SmartPOS data only.
- 0130 shows layout faults in the reference preview (overlapping fields). SmartPOS draws what the XML says, so the same XML gives the same overlaps; it does not copy the reference's rendering bugs beyond that.
- Font metrics differ from the reference (WPF text instead of GDI), so line breaks in long item names may differ.
- The invoice number in the walk-through (I00013) is the reference's; SmartPOS uses its own seeded invoice numbers.
