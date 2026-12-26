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
    private static bool _noTime;

    /// <summary>
    /// The date-and-time pattern a column or document asked for, or the date alone while Time Format is "No Time"
    /// (tutorial D448).
    /// </summary>
    public static string? Localise(string? format) =>
        _noTime && format is not null && format.StartsWith("dd/MM/yyyy ", StringComparison.Ordinal) ? "dd/MM/yyyy" : format;

    /// <summary>A date with its time as documents show it; the date alone under "No Time".</summary>
    public static string Stamp(DateTime at, string pattern = "dd/MM/yyyy HH:mm") => at.ToString(Localise(pattern)!, CultureInfo.CurrentCulture);

    public static void Apply(AppSettings settings)
    {
        _noTime = settings.TimeFormat == "No Time";
        var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
        try
        {
            culture.DateTimeFormat.DateSeparator = "/";
            culture.DateTimeFormat.ShortDatePattern = settings.DateFormat;
            if (!_noTime) culture.DateTimeFormat.ShortTimePattern = settings.TimeFormat;   // "No Time" is not a pattern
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
