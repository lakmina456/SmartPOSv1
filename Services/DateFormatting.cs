using System.Globalization;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>
/// Applies Settings > Date Setting (`date.format`, `date.time`) to the app's culture, so every DatePicker and every
/// ToString("d") / ("t") shows dates as the original does (dd/MM/yyyy by default; live_parity/D2-004 showed the US
/// order before). WPF's DatePicker reads CultureInfo.CurrentCulture when no Language is set on the element.
/// </summary>
public static class DateFormatting
{
    public static void Apply(AppSettings settings)
    {
        var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
        try
        {
            culture.DateTimeFormat.DateSeparator = "/";
            culture.DateTimeFormat.ShortDatePattern = settings.DateFormat;
            culture.DateTimeFormat.ShortTimePattern = settings.TimeFormat;
        }
        catch (ArgumentException)
        {
            return; // a pattern the culture rejects: keep the current one rather than break every date on screen
        }
        CultureInfo.CurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
    }

    /// <summary>Applies the settings now and again after each settings dialog saves.</summary>
    public static void Track(AppSettings settings)
    {
        Apply(settings);
        settings.Changed += (_, _) => Apply(settings);
    }
}
