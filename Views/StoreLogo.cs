using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SmartPOSv1.Views;

/// <summary>
/// The store's own logo (Settings > General > Change Logo, tutorial D180). It is kept in the settings as a small PNG, so every
/// computer of the store and every backup has it.
/// </summary>
public static class StoreLogo
{
    public const string SettingKey = "gen.logo";
    private const int MaxSide = 256;

    /// <summary>Reads a picture file and returns it for the setting. Throws when the file is not a picture.</summary>
    public static string Encode(string path)
    {
        var bytes = File.ReadAllBytes(path);
        BitmapImage Load(int width)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(bytes);
            image.DecodePixelWidth = width;
            image.EndInit();
            return image;
        }

        var full = Load(0);
        var (w, h) = (full.PixelWidth, full.PixelHeight);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(Math.Max(w, h) <= MaxSide ? full : Load(Math.Max(1, w * MaxSide / Math.Max(w, h)))));
        using var stream = new MemoryStream();
        png.Save(stream);
        return Convert.ToBase64String(stream.ToArray());
    }

    /// <summary>The logo of a setting value, or null when there is none or it cannot be read.</summary>
    public static ImageSource? Decode(string value)
    {
        if (value.Length == 0) return null;
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(Convert.FromBase64String(value));
            image.EndInit();
            return image;
        }
        catch (Exception ex) when (ex is FormatException or NotSupportedException or IOException or ArgumentException)
        {
            return null;
        }
    }
}
