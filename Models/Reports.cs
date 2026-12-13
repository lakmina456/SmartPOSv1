namespace SmartPOSv1.Models;

/// <summary>How a report shows its result.</summary>
public enum ReportKind
{
    /// <summary>A query whose rows show in the Report Result grid (14_Reports/0133) unless a layout is defined.</summary>
    Table,

    /// <summary>A printed document drawn by a layout (the 3 inch sales invoice of 14_Reports/0102).</summary>
    Layout,

    /// <summary>A barcode sticker design, picked by the Sticker Sheet Settings (16_Barcode_Printing/0137).</summary>
    Sticker,
}

/// <summary>One parameter the report asks for in Set Parameter Values (14_Reports/0101): "Sales Invoice Number".</summary>
public sealed record ReportParameter(string Name, string Field);

/// <summary>
/// A report of the Report Manager (14_Reports/0097): its list columns (Name, Description, Search Code, Hot Key,
/// Report Format, Last Run Date), the query parts shown in Modify Report (0104) and the layout XML edited in the
/// Report Layout Designer (0105) or pasted through Set Layout XML (15_XML4_Invoice_Format_Test/0122).
/// </summary>
public sealed class ReportDefinition
{
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public string SearchCode { get; set; } = "";
    public string HotKey { get; set; } = "";
    public ReportKind Kind { get; set; }

    /// <summary>Groups of the Report Def Groups tree the report belongs to.</summary>
    public HashSet<string> Groups { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsActive { get; set; } = true;

    /// <summary>Shipped with SmartPOS (Reload System Reports puts these back).</summary>
    public bool IsSystem { get; set; }

    /// <summary>Plain text output for dot matrix and SMS (Show Only Text Reports).</summary>
    public bool IsText { get; set; }

    /// <summary>A4 / letter output (Show Only Laser Printer Reports).</summary>
    public bool IsLaser { get; set; }

    public DateTime? LastRunDate { get; set; }

    /// <summary>Key of the store query that fills the report (see ReportQueries).</summary>
    public string Source { get; set; } = "";

    // ---- Modify Report (14_Reports/0104) ----
    public string PrimaryObject { get; set; } = "";
    public List<string> SecondaryObjects { get; } = [];
    public List<string> DynamicObjects { get; } = [];
    public List<string> SelectColumns { get; } = [];
    public List<ReportParameter> Parameters { get; } = [];
    public List<string> SearchConditions { get; } = [];
    public List<string> SortOrder { get; } = [];
    public string SecondaryJoin { get; set; } = "";
    public string GroupBy { get; set; } = "";
    public string Having { get; set; } = "";
    public bool MultipleResultSets { get; set; }
    public bool DistinctValues { get; set; } = true;
    public bool LoadInDataPages { get; set; } = true;

    /// <summary>Layout XML (the Report element). Empty when the report has no layout: its rows show in a grid.</summary>
    public string LayoutXml { get; set; } = "";

    public bool HasLayout => LayoutXml.Trim().Length > 0;

    /// <summary>Report Format column: what the report prints on.</summary>
    public string Format => Kind switch
    {
        ReportKind.Sticker => "Sticker",
        _ when IsText => "Text",
        _ when HasLayout && IsLaser => "Laser",
        _ when HasLayout => "Roll",
        _ => "Grid",
    };

    public string LastRunText => LastRunDate?.ToString("dd/MM/yyyy HH:mm") ?? "";

    public ReportDefinition Clone(string name)
    {
        var copy = new ReportDefinition
        {
            Name = name,
            Description = Description,
            SearchCode = "",
            HotKey = "",
            Kind = Kind,
            IsActive = true,
            IsSystem = false,
            IsText = IsText,
            IsLaser = IsLaser,
            Source = Source,
            PrimaryObject = PrimaryObject,
            SecondaryJoin = SecondaryJoin,
            GroupBy = GroupBy,
            Having = Having,
            MultipleResultSets = MultipleResultSets,
            DistinctValues = DistinctValues,
            LoadInDataPages = LoadInDataPages,
            LayoutXml = LayoutXml,
        };
        copy.Groups.UnionWith(Groups);
        copy.SecondaryObjects.AddRange(SecondaryObjects);
        copy.DynamicObjects.AddRange(DynamicObjects);
        copy.SelectColumns.AddRange(SelectColumns);
        copy.Parameters.AddRange(Parameters);
        copy.SearchConditions.AddRange(SearchConditions);
        copy.SortOrder.AddRange(SortOrder);
        return copy;
    }
}

/// <summary>A folder of the Report Def Groups tree (14_Reports/0097).</summary>
public sealed class ReportGroup
{
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public bool IsSystem { get; init; }
}

/// <summary>One row of the Sticker Sheet Setting grid (16_Barcode_Printing/0135).</summary>
public sealed class StickerLine
{
    public int SNo { get; set; }
    public required Product Item { get; init; }
    public string Barcode => Item.Barcode.Length > 0 ? Item.Barcode : Item.Code;
    public string ItemName => Item.Name;
    public int Quantity { get; set; } = 1;
    public DateTime? PackagingDate { get; set; }
    public string BatchNumber { get; set; } = "";
    public DateTime? ExpiryDate { get; set; }
    public string StickerField1 { get; set; } = "";
    public string StickerField2 { get; set; } = "";

    public StickerLine Copy() => new()
    {
        SNo = SNo, Item = Item, Quantity = Quantity, PackagingDate = PackagingDate, BatchNumber = BatchNumber,
        ExpiryDate = ExpiryDate, StickerField1 = StickerField1, StickerField2 = StickerField2,
    };
}

/// <summary>A sticker sheet setting of Barcode Printing (16_Barcode_Printing/0134, 0135).</summary>
public sealed class StickerSheetSetting
{
    public required string Name { get; set; }
    public string Description { get; set; } = "";

    /// <summary>Name of the sticker design (a report of the Stickers group, picked in the Report Navigator 0137).</summary>
    public string DesignName { get; set; } = "";

    public decimal TopMargin { get; set; }
    public decimal LeftMargin { get; set; }
    public decimal RowGap { get; set; }
    public decimal ColumnGap { get; set; }
    public int BlankStickers { get; set; }
    public int StickersInOneRow { get; set; } = 4;
    public bool SeparatePrintJobs { get; set; }
    public bool AskForBatch { get; set; }
    public string Printer { get; set; } = "";
    public List<StickerLine> Lines { get; } = [];

    public int TotalQuantity => Lines.Sum(l => l.Quantity);
}
