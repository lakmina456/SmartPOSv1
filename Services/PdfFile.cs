using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartPOSv1.Services;

/// <summary>
/// Writes report pages to a PDF without a printer: each page is a picture of the page (192 dpi JPEG), so the file looks like
/// the printout but its text cannot be selected. "Microsoft Print to PDF" cannot be used, it always asks for a file name.
/// </summary>
public static class PdfFile
{
    private const double Dpi = 192;

    public static void Write(string path, IReadOnlyList<FrameworkElement> pages)
    {
        using var file = new MemoryStream();
        var offsets = new List<long>();
        void Text(string s) => file.Write(Encoding.ASCII.GetBytes(s));
        void Begin() { offsets.Add(file.Position); Text($"{offsets.Count} 0 obj\n"); }

        Text("%PDF-1.4\n");
        // 1 is the catalog, 2 the page list, then three objects for each page: page, content, picture.
        Begin();
        Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
        Begin();
        Text($"<< /Type /Pages /Count {pages.Count} /Kids [{string.Join(" ", pages.Select((_, i) => $"{3 + i * 3} 0 R"))}] >>\nendobj\n");
        for (var i = 0; i < pages.Count; i++)
        {
            var (jpeg, pixelWidth, pixelHeight, size) = Picture(pages[i]);
            var (width, height) = (Number(size.Width * 72 / 96), Number(size.Height * 72 / 96));
            var content = $"q {width} 0 0 {height} 0 0 cm /Page Do Q";
            Begin();
            Text($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {width} {height}] /Contents {4 + i * 3} 0 R " +
                 $"/Resources << /XObject << /Page {5 + i * 3} 0 R >> >> >>\nendobj\n");
            Begin();
            Text($"<< /Length {content.Length} >>\nstream\n{content}\nendstream\nendobj\n");
            Begin();
            Text($"<< /Type /XObject /Subtype /Image /Width {pixelWidth} /Height {pixelHeight} /ColorSpace /DeviceRGB " +
                 $"/BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n");
            file.Write(jpeg);
            Text("\nendstream\nendobj\n");
        }
        var table = file.Position;
        Text($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets) Text($"{offset:0000000000} 00000 n \n");
        Text($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{table}\n%%EOF\n");
        File.WriteAllBytes(path, file.ToArray());
    }

    private static string Number(double value) => value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    private static (byte[] Jpeg, int Width, int Height, Size Size) Picture(FrameworkElement page)
    {
        page.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var size = new Size(double.IsNaN(page.Width) ? page.DesiredSize.Width : page.Width,
            double.IsNaN(page.Height) ? page.DesiredSize.Height : page.Height);
        page.Arrange(new Rect(size));
        page.UpdateLayout();
        var (width, height) = ((int)Math.Ceiling(size.Width * Dpi / 96), (int)Math.Ceiling(size.Height * Dpi / 96));
        var bitmap = new RenderTargetBitmap(width, height, Dpi, Dpi, PixelFormats.Pbgra32);
        var paper = new DrawingVisual();
        using (var draw = paper.RenderOpen()) draw.DrawRectangle(Brushes.White, null, new Rect(size));
        bitmap.Render(paper);
        bitmap.Render(page);
        var encoder = new JpegBitmapEncoder { QualityLevel = 92 };
        encoder.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bitmap, PixelFormats.Bgr24, null, 0)));
        using var jpeg = new MemoryStream();
        encoder.Save(jpeg);
        return (jpeg.ToArray(), width, height, size);
    }
}
