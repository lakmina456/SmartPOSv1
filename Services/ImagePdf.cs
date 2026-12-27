using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartPOSv1.Services;

/// <summary>
/// Rendered report pages as a PDF file in memory, one picture per page, so a file can be attached to a mail without
/// the save box of "Microsoft Print to PDF". Call on the UI thread.
/// </summary>
public static class ImagePdf
{
    private const double Dpi = 150; // enough to read and print a receipt; a page stays well under 200 KB

    public static byte[] From(IReadOnlyList<FrameworkElement> pages)
    {
        var file = new MemoryStream();
        var offsets = new List<long>();
        void Text(string s) => file.Write(Encoding.ASCII.GetBytes(s));
        void Begin() { offsets.Add(file.Position); Text($"{offsets.Count} 0 obj\n"); }
        void Stream(string dictionary, byte[] data)
        {
            Text($"<< {dictionary} /Length {data.Length} >>\nstream\n");
            file.Write(data);
            Text("\nendstream\nendobj\n");
        }

        Text("%PDF-1.4\n");
        // 1 = catalog, 2 = page tree, then three objects a page: page, its picture, the command that draws it.
        Begin(); Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
        Begin(); Text($"<< /Type /Pages /Count {pages.Count} /Kids [{string.Join(" ", pages.Select((_, i) => $"{3 + i * 3} 0 R"))}] >>\nendobj\n");
        for (var i = 0; i < pages.Count; i++)
        {
            var (jpeg, width, height, pixelWidth, pixelHeight) = Picture(pages[i]);
            var w = (width * 72 / 96).ToString("0.##", CultureInfo.InvariantCulture); // WPF units to PDF points
            var h = (height * 72 / 96).ToString("0.##", CultureInfo.InvariantCulture);
            var page = 3 + i * 3;
            Begin(); Text($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {w} {h}] /Resources << /XObject << /P {page + 1} 0 R >> >> /Contents {page + 2} 0 R >>\nendobj\n");
            Begin(); Stream($"/Type /XObject /Subtype /Image /Width {pixelWidth} /Height {pixelHeight} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode", jpeg);
            Begin(); Stream("", Encoding.ASCII.GetBytes($"q {w} 0 0 {h} 0 0 cm /P Do Q"));
        }

        var xref = file.Position;
        Text($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets) Text($"{offset:0000000000} 00000 n \n");
        Text($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return file.ToArray();
    }

    private static (byte[] Jpeg, double Width, double Height, int PixelWidth, int PixelHeight) Picture(FrameworkElement page)
    {
        var size = new Size(double.IsNaN(page.Width) ? 794 : page.Width, double.IsNaN(page.Height) ? 1123 : page.Height);
        page.Measure(size);
        page.Arrange(new Rect(size));
        page.UpdateLayout();

        // JPEG has no transparency: paint the page on white first.
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRectangle(Brushes.White, null, new Rect(size));
            context.DrawRectangle(new VisualBrush(page), null, new Rect(size));
        }
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(size.Width * Dpi / 96), (int)Math.Ceiling(size.Height * Dpi / 96),
            Dpi, Dpi, PixelFormats.Pbgra32);
        bitmap.Render(visual);

        // Bgr24 so the JPEG has three colour channels, as /DeviceRGB says.
        var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
        encoder.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bitmap, PixelFormats.Bgr24, null, 0)));
        var jpeg = new MemoryStream();
        encoder.Save(jpeg);
        return (jpeg.ToArray(), size.Width, size.Height, bitmap.PixelWidth, bitmap.PixelHeight);
    }
}
