using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Linq;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>A layout XML that cannot be read or does not have the shape of a report layout.</summary>
public sealed class LayoutException(string message) : Exception(message);

/// <summary>One drawn element of a layout band: TextElement, LineElement, RectElement, ImageElement or BarcodeElement.</summary>
public sealed class LayoutElement(XElement source)
{
    public XElement Source { get; } = source;
    public string Kind => Source.Name.LocalName;
    public string Value => (string?)Source.Attribute("Value") ?? "";
    public string? Attr(string name) => (string?)Source.Attribute(name);

    /// <summary>PositionRect "x,y,width,height" in page pixels; an unreadable one is an empty box at 0,0.</summary>
    public Rect Box
    {
        get
        {
            var parts = (Attr("PositionRect") ?? "").Split(',');
            if (parts.Length != 4) return new Rect(0, 0, 0, 0);
            var n = parts.Select(p => double.TryParse(p.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0).ToArray();
            return new Rect(n[0], n[1], Math.Max(0, n[2]), Math.Max(0, n[3]));
        }
    }

    public void SetBox(Rect r) => Source.SetAttributeValue("PositionRect",
        string.Create(CultureInfo.InvariantCulture, $"{Math.Round(r.X)},{Math.Round(r.Y)},{Math.Round(r.Width)},{Math.Round(r.Height)}"));
}

/// <summary>A band of the layout (Page Header, Composite Header, ItemTemplate, Composite Footer, Page Footer).</summary>
public sealed class LayoutBand(string title, XElement container)
{
    public string Title { get; } = title;
    public XElement Container { get; } = container;

    public IReadOnlyList<LayoutElement> Elements => Container.Elements()
        .Where(e => e.Name.LocalName is "TextElement" or "LineElement" or "RectElement" or "ImageElement" or "BarcodeElement")
        .Select(e => new LayoutElement(e)).ToList();

    /// <summary>The band is as tall as its lowest element.</summary>
    public double Height => Elements.Count == 0 ? 0 : Math.Max(0, Elements.Max(e => e.Box.Bottom));
}

/// <summary>A TotalField of the layout: a running sum, a row count or a formula over other fields.</summary>
public sealed record TotalFieldDef(string Name, string SumField, bool IsRowCount, bool IsCalculated, string Formula);

/// <summary>
/// A parsed layout XML (14_Reports/0108): the Report element's attributes, its page settings and its bands. Edits made
/// in the Report Layout Designer change the XML elements directly, so <see cref="ToXml"/> always gives the layout as
/// it now is.
/// </summary>
public sealed class LayoutDocument
{
    private LayoutDocument(XElement root) => Root = root;

    public XElement Root { get; }

    public static LayoutDocument Parse(string xml)
    {
        var text = (xml ?? "").Trim().TrimStart('﻿');
        if (text.Length == 0) throw new LayoutException("The layout XML is empty.");
        // A pasted UTF-16 file keeps its declaration; the text is already a .NET string, so the declaration goes.
        if (text.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase) && text.IndexOf("?>", StringComparison.Ordinal) is var end and > 0)
            text = text[(end + 2)..].TrimStart();
        XElement root;
        try
        {
            root = XElement.Parse(text, LoadOptions.None);
        }
        catch (XmlException ex)
        {
            throw new LayoutException($"The layout XML could not be read: {ex.Message}");
        }
        if (root.Name.LocalName != "Report")
            throw new LayoutException($"The layout XML must start with a Report element, not {root.Name.LocalName}.");
        return new LayoutDocument(root);
    }

    public LayoutDocument Copy() => new(new XElement(Root));

    public string Attr(string name, string fallback = "") => (string?)Root.Attribute(name) ?? fallback;

    public XElement PageSettings
    {
        get
        {
            var page = Root.Element("PageSettings");
            if (page is null)
            {
                page = new XElement("PageSettings", new XAttribute("PageWidth", "306"), new XAttribute("PageHeight", "1100"));
                Root.AddFirst(page);
            }
            return page;
        }
    }

    public double PageNumber(string name, double fallback) =>
        double.TryParse((string?)PageSettings.Attribute(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v > 0 ? v : fallback;

    public bool Landscape => string.Equals((string?)PageSettings.Attribute("Landscape"), "True", StringComparison.OrdinalIgnoreCase);
    public double PageWidth => Landscape ? PageNumber("PageHeight", 1100) : PageNumber("PageWidth", 306);
    public double PageHeight => Landscape ? PageNumber("PageWidth", 306) : PageNumber("PageHeight", 1100);

    private XElement? ItemRoot => Root.Element("ItemTemplate");
    private XElement? Composite => ItemRoot?.Element("CompositeElement");

    /// <summary>The CompositeElement's UniqueField ("[BillNumber]"): rows with the same value share a header and footer.</summary>
    public string UniqueField => (string?)Composite?.Attribute("UniqueField") ?? "";

    public bool HasComposite => Composite is not null;

    public LayoutBand? PageHeader => Band("Page Header", Root.Element("PageHeaderTemplate"));
    public LayoutBand? CompositeHeader => Band($"Composite Header", Composite?.Element("HeaderTemplate"));
    public LayoutBand? Item => Composite is { } c ? Band("Composite Body", c.Element("ItemTemplate")) : Band("ItemTemplate", ItemRoot);
    public LayoutBand? CompositeFooter => Band("Composite Footer", Composite?.Element("FooterTemplate"));
    public LayoutBand? PageFooter => Band("Page Footer", Root.Element("PageFooterTemplate"));

    private static LayoutBand? Band(string title, XElement? container) => container is null ? null : new LayoutBand(title, container);

    public IReadOnlyList<LayoutBand> Bands =>
        new[] { PageHeader, CompositeHeader, Item, CompositeFooter, PageFooter }.OfType<LayoutBand>().ToList();

    public IReadOnlyList<TotalFieldDef> TotalFields => (Root.Element("TotalFields")?.Elements("TotalField") ?? [])
        .Select(t => new TotalFieldDef(
            (string?)t.Attribute("Name") ?? "",
            (string?)t.Attribute("SumFieldMetaName") ?? "",
            string.Equals((string?)t.Attribute("IsRowCount"), "True", StringComparison.OrdinalIgnoreCase),
            string.Equals((string?)t.Attribute("IsCalculated"), "True", StringComparison.OrdinalIgnoreCase),
            (string?)t.Attribute("Formula") ?? ""))
        .Where(t => t.Name.Length > 0).ToList();

    /// <summary>Text of a TotalField as the designer lists it: "TotalItem(UF=[BillNumber];RC)" (14_Reports/0105).</summary>
    public IReadOnlyList<string> TotalFieldCaptions => TotalFields.Select(t =>
    {
        var parts = new List<string>();
        if (t.SumField.Length > 0 && !t.IsRowCount) parts.Add($"TF={t.SumField}");
        parts.Add($"UF={UniqueField}");
        if (t.IsRowCount) parts.Add("RC");
        if (t.IsCalculated) parts.Add($"F={t.Formula}");
        return $"{t.Name}({string.Join(";", parts)})";
    }).ToList();

    /// <summary>The XML as Show Layout XML shows it: one element per line, attributes in their saved order.</summary>
    public string ToXml()
    {
        var sb = new StringBuilder();
        Write(sb, Root, 0);
        return sb.ToString().TrimEnd();
    }

    private static void Write(StringBuilder sb, XElement e, int depth)
    {
        var indent = new string(' ', depth * 4);
        var attrs = string.Concat(e.Attributes().Select(a => $" {a.Name.LocalName}=\"{Escape(a.Value)}\""));
        var leaf = e.Name.LocalName is "TextElement" or "LineElement" or "RectElement" or "ImageElement" or "BarcodeElement"
            or "PageSettings" or "TotalField";
        if (leaf && !e.HasElements)
        {
            sb.Append(indent).Append('<').Append(e.Name.LocalName).Append(' ').Append(attrs).AppendLine("  />");
            return;
        }
        sb.Append(indent).Append('<').Append(e.Name.LocalName).Append(attrs).AppendLine(e.HasAttributes ? "  >" : ">");
        foreach (var child in e.Elements()) Write(sb, child, depth + 1);
        sb.Append(indent).Append("</").Append(e.Name.LocalName).AppendLine(">");
    }

    private static string Escape(string s) =>
        s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
}

/// <summary>Fields and running totals an element's value is worked out from.</summary>
public sealed class ReportScope(IReadOnlyDictionary<string, object?> row, IReadOnlyDictionary<string, object?> totals)
{
    public IReadOnlyDictionary<string, object?> Row { get; } = row;
    public IReadOnlyDictionary<string, object?> Totals { get; } = totals;
    public int PageNumber { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public string ReportName { get; init; } = "";

    public bool TryGet(string name, out object? value)
    {
        switch (name.ToUpperInvariant())
        {
            case "PAGENUMBER": value = PageNumber; return true;
            case "TOTALPAGES": value = TotalPages; return true;
            case "REPORTNAME": value = ReportName; return true;
        }
        if (Totals.TryGetValue(name, out value)) return true;
        return Row.TryGetValue(name, out value);
    }
}

/// <summary>
/// Works out a layout element's Value (14_Reports/0108): text with bracketed fields "[BillNumber]", options after a
/// colon "[InvoiceDate:FormatString=SYSDATE;]", "[ItemName:ValueType=String;MaxWidth=10;]", and the functions
/// If(..)(..)text, IfNot(..)(..)text, AmountInWords(..) and Concat(..,..). A field the report does not have prints as
/// written, brackets and all, as the reference does (15_XML4_Invoice_Format_Test/0130).
/// </summary>
public static class ReportExpression
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>The value's text. A MaxWidth field wraps at that many characters; its lines are split by '\n'.</summary>
    public static string Evaluate(string template, ReportScope scope)
    {
        var sb = new StringBuilder();
        var i = 0;
        while (i < template.Length)
        {
            var c = template[i];
            if (c != '[')
            {
                sb.Append(c);
                i++;
                continue;
            }
            var close = MatchBracket(template, i);
            if (close < 0)
            {
                sb.Append(template, i, template.Length - i);
                break;
            }
            sb.Append(Token(template.Substring(i + 1, close - i - 1), scope));
            i = close + 1;
        }
        return sb.ToString();
    }

    /// <summary>Index of the ']' that closes the '[' at <paramref name="open"/>, counting nested brackets.</summary>
    private static int MatchBracket(string s, int open)
    {
        var depth = 0;
        for (var i = open; i < s.Length; i++)
        {
            if (s[i] == '[') depth++;
            else if (s[i] == ']' && --depth == 0) return i;
        }
        return -1;
    }

    private static int MatchParen(string s, int open)
    {
        var depth = 0;
        for (var i = open; i < s.Length; i++)
        {
            if (s[i] == '(') depth++;
            else if (s[i] == ')' && --depth == 0) return i;
        }
        return -1;
    }

    private static string Token(string content, ReportScope scope)
    {
        var trimmed = content.TrimStart();
        if (StartsWithCall(trimmed, "IfNot") is { } a1) return Conditional(trimmed, a1, scope, negate: true);
        if (StartsWithCall(trimmed, "If") is { } a2) return Conditional(trimmed, a2, scope, negate: false);
        if (StartsWithCall(trimmed, "AmountInWords") is { } a3)
        {
            var close = MatchParen(trimmed, a3);
            if (close < 0) return $"[{content}]";
            var amount = ToNumber(Evaluate(trimmed[(a3 + 1)..close], scope));
            return AmountWords.Of(amount) + Evaluate(trimmed[(close + 1)..], scope);
        }
        if (StartsWithCall(trimmed, "Concat") is { } a4)
        {
            var close = MatchParen(trimmed, a4);
            if (close < 0) return $"[{content}]";
            return string.Concat(SplitArgs(trimmed[(a4 + 1)..close]).Select(arg => Evaluate(arg, scope)));
        }
        if (trimmed.StartsWith('['))
            return Evaluate(trimmed, scope);

        var colon = content.IndexOf(':');
        var name = (colon < 0 ? content : content[..colon]).Trim();
        var options = ParseOptions(colon < 0 ? "" : content[(colon + 1)..]);
        if (name.Length == 0 || !scope.TryGet(name, out var value)) return $"[{content}]";
        var text = Format(value, options);
        if (options.TryGetValue("MaxWidth", out var mw) && int.TryParse(mw, out var maxWidth) && maxWidth > 0)
            text = string.Join('\n', Wrap(text, maxWidth));
        return text;
    }

    /// <summary>Index of the '(' when <paramref name="s"/> starts with "name(" (any case), or null.</summary>
    private static int? StartsWithCall(string s, string name)
    {
        if (!s.StartsWith(name, StringComparison.OrdinalIgnoreCase)) return null;
        var rest = s.AsSpan(name.Length).TrimStart();
        if (rest.Length == 0 || rest[0] != '(') return null;
        return s.Length - rest.Length;
    }

    private static string Conditional(string s, int open, ReportScope scope, bool negate)
    {
        var close1 = MatchParen(s, open);
        if (close1 < 0) return $"[{s}]";
        var open2 = close1 + 1;
        while (open2 < s.Length && s[open2] == ' ') open2++;
        if (open2 >= s.Length || s[open2] != '(') return $"[{s}]";
        var close2 = MatchParen(s, open2);
        if (close2 < 0) return $"[{s}]";
        var left = Evaluate(s[(open + 1)..close1], scope).Trim();
        var right = Evaluate(s[(open2 + 1)..close2], scope).Trim();
        var equal = decimal.TryParse(left, NumberStyles.Number, Inv, out var l) && decimal.TryParse(right, NumberStyles.Number, Inv, out var r)
            ? l == r
            : string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        return equal != negate ? Evaluate(s[(close2 + 1)..], scope) : "";
    }

    private static IEnumerable<string> SplitArgs(string s)
    {
        int depth = 0, start = 0;
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] is '(' or '[') depth++;
            else if (s[i] is ')' or ']') depth--;
            else if (s[i] == ',' && depth == 0)
            {
                yield return s[start..i];
                start = i + 1;
            }
        }
        yield return s[start..];
    }

    private static Dictionary<string, string> ParseOptions(string text)
    {
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq > 0) options[part[..eq].Trim()] = part[(eq + 1)..].Trim();
        }
        return options;
    }

    /// <summary>
    /// SYSCURRENCY: two decimals with thousands separators; SYSDATE dd/MM/yyyy and SYSTIME hh:mm AM/PM, as the
    /// previews show them (14_Reports/0103, 15/0130). Any other FormatString is a .NET format.
    /// </summary>
    public static string Format(object? value, IReadOnlyDictionary<string, string> options)
    {
        options.TryGetValue("FormatString", out var format);
        format = format?.Trim() ?? "";
        var upper = format.ToUpperInvariant();
        if (options.TryGetValue("ValueType", out var type) && type.Equals("Float", StringComparison.OrdinalIgnoreCase) && value is string s)
            value = ToNumber(s);
        switch (value)
        {
            case null:
                return "";
            case DateTime d:
                return upper switch
                {
                    "SYSDATE" => d.ToString("dd/MM/yyyy", Inv),
                    "SYSTIME" => d.ToString("hh:mm tt", Inv),
                    "" => d.ToString(DateFormatting.Localise("dd/MM/yyyy HH:mm"), Inv),
                    _ => SafeFormat(() => d.ToString(DateFormatting.Localise(format), Inv), d.ToString(Inv)),
                };
            case decimal or double or float or int or long:
                var n = Convert.ToDecimal(value, Inv);
                return upper switch
                {
                    "SYSCURRENCY" => n.ToString("#,##0.00", Inv),
                    "" => n.ToString("0.##", Inv),
                    _ => SafeFormat(() => n.ToString(format, Inv), n.ToString("0.##", Inv)),
                };
            case bool b:
                return b ? "True" : "False";
            default:
                return value.ToString() ?? "";
        }
    }

    private static string SafeFormat(Func<string> format, string fallback)
    {
        try { return format(); }
        catch (FormatException) { return fallback; }
    }

    public static decimal ToNumber(string text) =>
        decimal.TryParse(text.Replace(",", "").Trim(), NumberStyles.Number, Inv, out var n) ? n : 0;

    /// <summary>Word wrap at <paramref name="width"/> characters; a longer word is cut.</summary>
    public static IReadOnlyList<string> Wrap(string text, int width)
    {
        var lines = new List<string>();
        var line = "";
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var w = word;
            while (w.Length > width)
            {
                if (line.Length > 0) { lines.Add(line); line = ""; }
                lines.Add(w[..width]);
                w = w[width..];
            }
            if (line.Length == 0) line = w;
            else if (line.Length + 1 + w.Length <= width) line += " " + w;
            else { lines.Add(line); line = w; }
        }
        if (line.Length > 0 || lines.Count == 0) lines.Add(line);
        return lines;
    }

    /// <summary>A TotalField formula such as "[DiscountTotal]+[TotalDifference]": + - * / and brackets.</summary>
    public static decimal Calculate(string formula, ReportScope scope)
    {
        var text = Evaluate(formula, scope).Replace(",", "");
        var pos = 0;
        try
        {
            return Sum(text, ref pos);
        }
        catch (Exception ex) when (ex is FormatException or DivideByZeroException or OverflowException)
        {
            return 0;
        }
    }

    private static decimal Sum(string s, ref int pos)
    {
        var value = Product(s, ref pos);
        while (Skip(s, ref pos) is '+' or '-')
        {
            var op = s[pos++];
            var right = Product(s, ref pos);
            value = op == '+' ? value + right : value - right;
        }
        return value;
    }

    private static decimal Product(string s, ref int pos)
    {
        var value = Unit(s, ref pos);
        while (Skip(s, ref pos) is '*' or '/')
        {
            var op = s[pos++];
            var right = Unit(s, ref pos);
            value = op == '*' ? value * right : right == 0 ? 0 : value / right;
        }
        return value;
    }

    private static decimal Unit(string s, ref int pos)
    {
        var c = Skip(s, ref pos);
        if (c == '(')
        {
            pos++;
            var v = Sum(s, ref pos);
            if (Skip(s, ref pos) == ')') pos++;
            return v;
        }
        if (c == '-')
        {
            pos++;
            return -Unit(s, ref pos);
        }
        var start = pos;
        while (pos < s.Length && (char.IsDigit(s[pos]) || s[pos] == '.')) pos++;
        if (start == pos) throw new FormatException();
        return decimal.Parse(s[start..pos], Inv);
    }

    private static char Skip(string s, ref int pos)
    {
        while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
        return pos < s.Length ? s[pos] : '\0';
    }
}

/// <summary>Amount in words for AmountInWords(..): "Rupees Two Hundred Nine and Fifty Four Cents Only."</summary>
public static class AmountWords
{
    private static readonly string[] Ones = ["Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
        "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"];
    private static readonly string[] Tens = ["", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"];

    public static string Of(decimal amount)
    {
        amount = Math.Round(Math.Abs(amount), 2, MidpointRounding.AwayFromZero);
        var whole = (long)Math.Floor(amount);
        var cents = (int)((amount - whole) * 100);
        var text = "Rupees " + Words(whole);
        if (cents > 0) text += " and " + Words(cents) + " Cents";
        return text + " Only.";
    }

    private static string Words(long n)
    {
        if (n < 20) return Ones[n];
        if (n < 100) return Tens[n / 10] + (n % 10 > 0 ? " " + Ones[n % 10] : "");
        if (n < 1000) return Ones[n / 100] + " Hundred" + (n % 100 > 0 ? " " + Words(n % 100) : "");
        foreach (var (size, name) in new (long, string)[] { (1_000_000_000, "Billion"), (1_000_000, "Million"), (1_000, "Thousand") })
            if (n >= size) return Words(n / size) + " " + name + (n % size > 0 ? " " + Words(n % size) : "");
        return n.ToString(CultureInfo.InvariantCulture);
    }
}

/// <summary>Code 128 (set B) bar pattern for the sticker barcodes (16_Barcode_Printing/0138).</summary>
public static class Code128
{
    private static readonly string[] Patterns =
    [
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
        "221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
        "221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
        "212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
        "231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
        "314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
        "112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
        "214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
        "114131", "311141", "411131", "211412", "211214", "211232",
    ];

    private const string Stop = "2331112";

    /// <summary>Widths of the bars and spaces in modules, starting with a bar. Characters outside ASCII 32..126 are left out.</summary>
    public static IReadOnlyList<int> Widths(string text)
    {
        var codes = new List<int> { 104 };
        codes.AddRange(text.Where(c => c is >= ' ' and <= '~').Select(c => c - 32));
        var check = 104;
        for (var i = 1; i < codes.Count; i++) check += codes[i] * i;
        codes.Add(check % 103);
        var widths = new List<int>();
        foreach (var code in codes) widths.AddRange(Patterns[code].Select(ch => ch - '0'));
        widths.AddRange(Stop.Select(ch => ch - '0'));
        return widths;
    }
}

/// <summary>
/// Draws a layout on pages (the Print preview of 14_Reports/0102 and the sticker sheet of 16_Barcode_Printing/0138).
/// Rows that share the CompositeElement's UniqueField get one composite header and footer; a MaxWidth field that
/// wraps adds lines under its row with only that field, as in the reference preview (0103). Totals run along the
/// rows, so a row count "S" numbers the rows and the footer shows the full sums.
/// </summary>
public static class ReportRenderer
{
    private const double PxPerMm = 96 / 25.4;

    private sealed record Placement(int Page, double Y, LayoutBand Band, Dictionary<XElement, string> Texts, double X = 0);

    public static IReadOnlyList<FrameworkElement> Render(LayoutDocument layout, IReadOnlyList<IReadOnlyDictionary<string, object?>> records,
        string reportName)
    {
        var pageW = layout.PageWidth;
        var pageH = layout.PageHeight;
        var pageHeader = layout.PageHeader;
        var pageFooter = layout.PageFooter;
        var top = pageHeader?.Height ?? 0;
        var bottom = pageH - (pageFooter?.Height ?? 0);
        var placements = new List<Placement>();
        var page = 0;
        var y = top;
        var empty = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        void Place(LayoutBand? band, ReportScope scope, Func<LayoutElement, string, string?>? pick = null)
        {
            if (band is null) return;
            var height = band.Height;
            if (y + height > bottom && y > top)
            {
                page++;
                y = top;
            }
            var texts = new Dictionary<XElement, string>();
            foreach (var element in band.Elements.Where(e => e.Kind is "TextElement" or "BarcodeElement" or "ImageElement"))
            {
                var text = ReportExpression.Evaluate(element.Value, scope);
                texts[element.Source] = pick is null ? text : pick(element, text) ?? "";
            }
            placements.Add(new Placement(page, y, band, texts));
            y += height;
        }

        var groups = Group(layout, records);
        if (groups.Count == 0 && !string.Equals(layout.Attr("RenderEmptyReport", "True"), "False", StringComparison.OrdinalIgnoreCase))
            groups.Add([]);
        foreach (var group in groups)
        {
            var totals = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            var first = group.Count > 0 ? group[0] : empty;
            // The header shows the group's full totals (row counts, sums); the rows see them grow.
            var all = Totals(layout, group, first, reportName);
            Place(layout.CompositeHeader, new ReportScope(first, all) { ReportName = reportName });
            var running = new List<IReadOnlyDictionary<string, object?>>();
            foreach (var row in group)
            {
                running.Add(row);
                var scope = new ReportScope(row, Totals(layout, running, row, reportName)) { ReportName = reportName };
                // Lines of a wrapped (MaxWidth) value: the first goes with the row, the rest under it.
                var lines = (layout.Item?.Elements ?? []).Where(e => e.Kind == "TextElement")
                    .ToDictionary(e => e.Source, e => ReportExpression.Evaluate(e.Value, scope).Split('\n'));
                var extra = lines.Count == 0 ? 0 : lines.Values.Max(l => l.Length) - 1;
                Place(layout.Item, scope, (e, text) => lines.TryGetValue(e.Source, out var l) ? l[0] : text);
                for (var k = 1; k <= extra; k++)
                {
                    var index = k;
                    Place(layout.Item, scope, (e, _) => lines.TryGetValue(e.Source, out var l) && l.Length > index ? l[index] : null);
                }
            }
            Place(layout.CompositeFooter, new ReportScope(first, all) { ReportName = reportName });
        }

        var pageCount = page + 1;
        var pages = new List<FrameworkElement>();
        var lastRow = records.Count > 0 ? records[^1] : empty;
        for (var p = 0; p < pageCount; p++)
        {
            var canvas = NewPage(pageW, pageH);
            var pageScope = new ReportScope(lastRow, new Dictionary<string, object?>()) { PageNumber = p + 1, TotalPages = pageCount, ReportName = reportName };
            if (pageHeader is not null) DrawBand(canvas, layout, pageHeader, 0, 0, Evaluate(pageHeader, pageScope));
            foreach (var placement in placements.Where(pl => pl.Page == p))
                DrawBand(canvas, layout, placement.Band, placement.X, placement.Y, placement.Texts);
            if (pageFooter is not null) DrawBand(canvas, layout, pageFooter, 0, bottom, Evaluate(pageFooter, pageScope));
            pages.Add(canvas);
        }
        return pages;
    }

    /// <summary>
    /// Sticker sheet: each record is printed as many times as its "Quantity" field, StickersInOneRow across the page,
    /// after the blank stickers, with the extra margins and gaps of the setting in millimetres (16/0135).
    /// </summary>
    public static IReadOnlyList<FrameworkElement> RenderStickers(LayoutDocument layout, StickerSheetSetting setting,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> records)
    {
        var pageW = layout.PageWidth;
        var pageH = layout.PageHeight;
        var band = layout.Item ?? throw new LayoutException("The sticker layout has no ItemTemplate.");
        var cellW = layout.PageNumber("StickerWidth", Math.Max(20, band.Elements.Count == 0 ? 180 : band.Elements.Max(e => e.Box.Right) + 2));
        var cellH = layout.PageNumber("StickerHeight", Math.Max(20, band.Height + 2));
        var perRow = Math.Max(1, setting.StickersInOneRow);
        var left = (double)setting.LeftMargin * PxPerMm;
        var top = (double)setting.TopMargin * PxPerMm;
        var colGap = (double)setting.ColumnGap * PxPerMm;
        var rowGap = (double)setting.RowGap * PxPerMm;
        var rowsPerPage = Math.Max(1, (int)((pageH - top + rowGap) / (cellH + rowGap)));

        var pages = new List<FrameworkElement>();
        Canvas? canvas = null;
        var cell = Math.Max(0, setting.BlankStickers);
        void Ensure(int pageIndex)
        {
            while (pages.Count <= pageIndex)
            {
                canvas = NewPage(pageW, pageH);
                pages.Add(canvas);
            }
            canvas = (Canvas)pages[pageIndex];
        }
        foreach (var record in records)
        {
            var copies = record.TryGetValue("Quantity", out var q) && q is not null ? Convert.ToInt32(q, CultureInfo.InvariantCulture) : 1;
            var scope = new ReportScope(record, new Dictionary<string, object?>());
            var texts = Evaluate(band, scope);
            for (var c = 0; c < copies; c++, cell++)
            {
                var pageIndex = cell / (perRow * rowsPerPage);
                var onPage = cell % (perRow * rowsPerPage);
                Ensure(pageIndex);
                var x = left + onPage % perRow * (cellW + colGap);
                var y = top + onPage / perRow * (cellH + rowGap);
                DrawBand(canvas!, layout, band, x, y, texts);
            }
        }
        if (pages.Count == 0) pages.Add(NewPage(pageW, pageH));
        return pages;
    }

    private static Dictionary<XElement, string> Evaluate(LayoutBand band, ReportScope scope) =>
        band.Elements.Where(e => e.Kind is "TextElement" or "BarcodeElement" or "ImageElement")
            .ToDictionary(e => e.Source, e => ReportExpression.Evaluate(e.Value, scope).Replace('\n', ' '));

    private static List<List<IReadOnlyDictionary<string, object?>>> Group(LayoutDocument layout,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> records)
    {
        var groups = new List<List<IReadOnlyDictionary<string, object?>>>();
        if (!layout.HasComposite || layout.UniqueField.Trim().Length == 0)
        {
            if (records.Count > 0) groups.Add(records.ToList());
            return groups;
        }
        var byKey = new Dictionary<string, List<IReadOnlyDictionary<string, object?>>>();
        foreach (var record in records)
        {
            var key = ReportExpression.Evaluate(layout.UniqueField, new ReportScope(record, new Dictionary<string, object?>()));
            if (!byKey.TryGetValue(key, out var list))
            {
                list = [];
                byKey[key] = list;
                groups.Add(list);
            }
            list.Add(record);
        }
        return groups;
    }

    private static Dictionary<string, object?> Totals(LayoutDocument layout, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows,
        IReadOnlyDictionary<string, object?> current, string reportName)
    {
        var totals = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var defs = layout.TotalFields;
        foreach (var def in defs.Where(d => !d.IsCalculated))
        {
            if (def.IsRowCount)
            {
                totals[def.Name] = rows.Count;
                continue;
            }
            decimal sum = 0;
            foreach (var row in rows)
                if (row.TryGetValue(def.SumField, out var v) && v is decimal or int or double or long)
                    sum += Convert.ToDecimal(v, CultureInfo.InvariantCulture);
            totals[def.Name] = sum;
        }
        foreach (var def in defs.Where(d => d.IsCalculated))
            totals[def.Name] = ReportExpression.Calculate(def.Formula, new ReportScope(current, totals) { ReportName = reportName });
        return totals;
    }

    private static Canvas NewPage(double width, double height) => new()
    {
        Width = width,
        Height = height,
        Background = Brushes.White,
        ClipToBounds = true,
        SnapsToDevicePixels = true,
    };

    private static void DrawBand(Canvas canvas, LayoutDocument layout, LayoutBand band, double dx, double dy, IReadOnlyDictionary<XElement, string> texts)
    {
        foreach (var element in band.Elements)
        {
            var box = element.Box;
            box.Offset(dx, dy);
            switch (element.Kind)
            {
                case "TextElement":
                    if (texts.TryGetValue(element.Source, out var text) && text.Length > 0)
                        Add(canvas, TextBox(layout, band, element, text, box), box.X, box.Y);
                    break;
                case "LineElement":
                    canvas.Children.Add(LineOf(layout, element, box));
                    break;
                case "RectElement":
                    var rect = new Rectangle { Width = box.Width, Height = box.Height, Stroke = Ink(layout, element, "LineColor"), StrokeThickness = Thickness(layout, element) };
                    rect.StrokeDashArray = Dash(layout, element);
                    Add(canvas, rect, box.X, box.Y);
                    break;
                case "BarcodeElement":
                    if (texts.TryGetValue(element.Source, out var code) && code.Length > 0)
                        Add(canvas, Barcode(layout, element, code, box), box.X, box.Y);
                    break;
                case "ImageElement":
                    var path = element.Attr("Source") ?? (texts.TryGetValue(element.Source, out var p) ? p : "");
                    if (File.Exists(path))
                    {
                        try
                        {
                            Add(canvas, new Image { Source = new BitmapImage(new Uri(System.IO.Path.GetFullPath(path))), Width = box.Width, Height = box.Height, Stretch = Stretch.Uniform }, box.X, box.Y);
                        }
                        catch (Exception ex) when (ex is IOException or NotSupportedException or UriFormatException) { }
                    }
                    break;
            }
        }
    }

    private static void Add(Canvas canvas, UIElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        canvas.Children.Add(element);
    }

    /// <summary>Element attribute, else the band's (ItemTemplate Align="Center"), else the Report's.</summary>
    private static string Inherited(LayoutDocument layout, LayoutBand? band, LayoutElement element, string name, string fallback) =>
        element.Attr(name) ?? (string?)band?.Container.Attribute(name) ?? layout.Attr(name, fallback);

    private static FrameworkElement TextBox(LayoutDocument layout, LayoutBand band, LayoutElement element, string text, Rect box)
    {
        var font = ParseFont(element.Attr("Font") ?? layout.Attr("Font", "Arial, 8.25pt"));
        var block = new TextBlock
        {
            Text = text,
            FontFamily = font.Family,
            FontSize = font.Size,
            FontWeight = font.Bold ? FontWeights.Bold : FontWeights.Normal,
            FontStyle = font.Italic ? FontStyles.Italic : FontStyles.Normal,
            Foreground = Ink(layout, element, "FontColor"),
            TextAlignment = Inherited(layout, band, element, "Align", "Center").ToLowerInvariant() switch
            {
                "left" => TextAlignment.Left,
                "right" => TextAlignment.Right,
                _ => TextAlignment.Center,
            },
            VerticalAlignment = Inherited(layout, band, element, "VAlign", "Middle").ToLowerInvariant() switch
            {
                "top" => VerticalAlignment.Top,
                "bottom" => VerticalAlignment.Bottom,
                _ => VerticalAlignment.Center,
            },
        };
        if (font.Underline) block.TextDecorations = TextDecorations.Underline;
        if (font.Strikeout) block.TextDecorations = TextDecorations.Strikethrough;
        // A box tall enough for two lines wraps its text (Amount In Words, 0103); a one-line box is cut at its edge.
        var lineHeight = font.Size * 1.15;
        block.TextWrapping = box.Height >= lineHeight * 2 ? TextWrapping.Wrap : TextWrapping.NoWrap;
        return new Border { Width = box.Width, Height = box.Height, ClipToBounds = true, Child = block };
    }

    private static Line LineOf(LayoutDocument layout, LayoutElement element, Rect box)
    {
        var horizontal = box.Width >= box.Height;
        var line = new Line
        {
            X1 = horizontal ? box.Left : box.Left + box.Width / 2,
            X2 = horizontal ? box.Right : box.Left + box.Width / 2,
            Y1 = horizontal ? box.Top + box.Height / 2 : box.Top,
            Y2 = horizontal ? box.Top + box.Height / 2 : box.Bottom,
            Stroke = Ink(layout, element, "LineColor"),
            StrokeThickness = Thickness(layout, element),
            SnapsToDevicePixels = true,
        };
        line.StrokeDashArray = Dash(layout, element);
        return line;
    }

    private static FrameworkElement Barcode(LayoutDocument layout, LayoutElement element, string code, Rect box)
    {
        var showText = !string.Equals(element.Attr("ShowText"), "False", StringComparison.OrdinalIgnoreCase);
        var font = ParseFont(element.Attr("Font") ?? "Arial, 6.75pt");
        var textH = showText ? font.Size * 1.2 : 0;
        var widths = Code128.Widths(code);
        var modules = widths.Sum();
        var module = box.Width / modules;
        var barH = Math.Max(4, box.Height - textH);
        var bars = new Canvas { Width = box.Width, Height = box.Height, ClipToBounds = true };
        double x = 0;
        for (var i = 0; i < widths.Count; i++)
        {
            var w = widths[i] * module;
            if (i % 2 == 0)
                Add(bars, new Rectangle { Width = w, Height = barH, Fill = Ink(layout, element, "FontColor") }, x, 0);
            x += w;
        }
        if (showText)
            Add(bars, new TextBlock { Text = code, Width = box.Width, TextAlignment = TextAlignment.Center, FontFamily = font.Family, FontSize = font.Size }, 0, barH);
        return bars;
    }

    private static Brush Ink(LayoutDocument layout, LayoutElement element, string attribute)
    {
        var name = element.Attr(attribute) ?? layout.Attr(attribute, "Black");
        try
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(name));
        }
        catch (FormatException)
        {
            return Brushes.Black;
        }
    }

    private static double Thickness(LayoutDocument layout, LayoutElement element) =>
        double.TryParse(element.Attr("LineThickness") ?? layout.Attr("LineThickness", "1"), NumberStyles.Float, CultureInfo.InvariantCulture, out var t) && t > 0 ? t : 1;

    private static DoubleCollection? Dash(LayoutDocument layout, LayoutElement element) =>
        (element.Attr("LineStyle") ?? layout.Attr("LineStyle", "Solid")).ToLowerInvariant() switch
        {
            "dash" => new DoubleCollection { 4, 2 },
            "dot" => new DoubleCollection { 1, 2 },
            "dashdot" => new DoubleCollection { 4, 2, 1, 2 },
            _ => null,
        };

    public sealed record FontSpec(FontFamily Family, double Size, bool Bold, bool Italic, bool Underline, bool Strikeout);

    /// <summary>"Arial Narrow, 8.25pt, style=Bold" (the .NET font text the reference's layouts use).</summary>
    public static FontSpec ParseFont(string text)
    {
        var parts = text.Split(',', StringSplitOptions.TrimEntries);
        var family = parts.Length > 0 && parts[0].Length > 0 ? parts[0] : "Arial";
        double points = 8.25;
        if (parts.Length > 1 && double.TryParse(parts[1].Replace("pt", "", StringComparison.OrdinalIgnoreCase), NumberStyles.Float, CultureInfo.InvariantCulture, out var p) && p > 0)
            points = p;
        var style = string.Join(",", parts.Skip(2)).ToLowerInvariant();
        return new FontSpec(new FontFamily(family), points * 96 / 72, style.Contains("bold"), style.Contains("italic"),
            style.Contains("underline"), style.Contains("strikeout"));
    }
}
