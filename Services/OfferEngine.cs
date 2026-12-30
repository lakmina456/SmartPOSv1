using System.Globalization;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>One "Set Discount Level" row: from this quantity (item offer) or amount (category, invoice), this much off.</summary>
public sealed record OfferTier(decimal Level, decimal Discount, bool IsPercent)
{
    public static string Write(IEnumerable<OfferTier> tiers) => string.Join(";", tiers.Select(t =>
        string.Create(CultureInfo.InvariantCulture, $"{t.Level}|{t.Discount}|{(t.IsPercent ? 1 : 0)}")));

    public static IReadOnlyList<OfferTier> Read(string text) => text.Split(';', StringSplitOptions.RemoveEmptyEntries)
        .Select(row => row.Split('|'))
        .Select(f => new OfferTier(decimal.Parse(f[0], CultureInfo.InvariantCulture), decimal.Parse(f[1], CultureInfo.InvariantCulture), f[2] == "1"))
        .ToList();
}

/// <summary>
/// Set-Up > Offers applied to a bill (guides D313, D318, D319, D337, D347). Discounts are on the price with tax.
/// A line takes one item or category offer (the smallest Preference Weightage that fits), and the bill takes one
/// invoice amount offer on top, shared over the lines by their amounts, as the original stores it.
/// </summary>
public static class OfferEngine
{
    public const string OnItem = "Discount On Item", OnCategory = "Discount On Category", OnInvoice = "Discount On Invoice Amount";

    public static bool Applies(string type) => type is OnItem or OnCategory or OnInvoice;

    /// <summary>Sets every line's offer discount; a line with no offer gets 0.</summary>
    public static void Apply(IReadOnlyList<InvoiceLine> lines, IEnumerable<SetUpRecord> offers, DateTime at, string location, string? customerGroup)
    {
        var off = lines.Select(_ => 0m).ToArray();
        var names = lines.Select(_ => "").ToArray();
        decimal Open(int i) => Math.Max(0, lines[i].GrossAmount - lines[i].ManualDiscount - off[i]);
        var live = offers.Where(o => Applies(o.Text("OfferType")) && IsLive(o, at, location, customerGroup))
            .OrderBy(o => o.Number("PreferenceWeightage")).ThenBy(o => o.Text("OfferName"), StringComparer.OrdinalIgnoreCase).ToList();

        void Give(SetUpRecord offer, IReadOnlyList<int> on, decimal amount)
        {
            var open = on.Sum(Open);
            amount = Math.Min(Money(amount), open);
            if (amount <= 0) return;
            var left = amount;
            for (var k = 0; k < on.Count; k++)
            {
                var i = on[k];
                var part = k == on.Count - 1 ? left : Math.Min(left, Money(amount * Open(i) / open));
                open -= Open(i);
                amount -= part;
                off[i] += part;
                left -= part;
                names[i] = names[i].Length == 0 ? offer.Text("OfferName") : $"{names[i]}, {offer.Text("OfferName")}";
            }
        }

        foreach (var offer in live.Where(o => o.Text("OfferType") != OnInvoice))
        {
            var tiers = OfferTier.Read(offer.Text("Tiers"));
            var free = Enumerable.Range(0, lines.Count).Where(i => names[i].Length == 0).ToList();
            if (offer.Text("OfferType") == OnCategory)
            {
                var categories = offer.List("OfferCategories");
                var on = free.Where(i => categories.Contains(lines[i].Product.Category, StringComparer.OrdinalIgnoreCase)).ToList();
                var total = on.Sum(Open);
                if (Best(tiers, total) is { } tier) Give(offer, on, tier.IsPercent ? total * tier.Discount / 100m : tier.Discount);
                continue;
            }
            var codes = offer.List("OfferItems");
            foreach (var item in free.Where(i => codes.Contains(lines[i].Product.Code, StringComparer.OrdinalIgnoreCase))
                         .GroupBy(i => lines[i].Product.Code))
            {
                var on = item.ToList();
                var quantity = on.Sum(i => lines[i].Quantity);
                if (Best(tiers, quantity) is not { } tier) continue;
                var times = offer.Flag("IsRepeatDiscountOnQuantity") && tier.Level > 0 ? Math.Floor(quantity / tier.Level) : 1;
                // A repeated percent covers only the pieces in complete sets.
                var covered = offer.Flag("IsRepeatDiscountOnQuantity") && tier.Level > 0 ? times * tier.Level / quantity : 1;
                Give(offer, on, tier.IsPercent ? on.Sum(Open) * covered * tier.Discount / 100m : tier.Discount * times);
            }
        }

        var all = Enumerable.Range(0, lines.Count).ToList();
        var bill = all.Sum(Open);
        foreach (var offer in live.Where(o => o.Text("OfferType") == OnInvoice))
        {
            if (Best(OfferTier.Read(offer.Text("Tiers")), bill) is not { } tier) continue;
            Give(offer, all.Where(i => Open(i) > 0).ToList(), tier.IsPercent ? bill * tier.Discount / 100m : tier.Discount);
            break;
        }

        for (var i = 0; i < lines.Count; i++)
        {
            lines[i].OfferName = names[i];
            lines[i].OfferDiscount = off[i];
        }
    }

    private static OfferTier? Best(IReadOnlyList<OfferTier> tiers, decimal reached) =>
        tiers.Where(t => t.Discount > 0 && reached > 0 && reached >= t.Level).MaxBy(t => t.Level);

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Active, in date and time, for this location and customer. Coupon offers only come through a coupon.</summary>
    private static bool IsLive(SetUpRecord offer, DateTime at, string location, string? customerGroup)
    {
        if (!offer.Flag("IsActive") || offer.Flag("IsAppliedForCoupon") || offer.Flag("ForCollections")) return false;
        if (offer.Date("OfferStartDate") is { } from && at.Date < from.Date) return false;
        if (offer.Date("OfferEndDate") is { } to && at > to) return false;
        var places = offer.List("Locations");
        if (places.Count > 0 && !places.Contains(location)) return false;
        var groups = offer.List("CustomerGroups");
        if (groups.Count > 0 && (customerGroup is null || !groups.Contains(customerGroup))) return false;
        if (!offer.Flag("IsRepeated")) return true;
        if (!offer.Text("WeekDays").Contains(at.DayOfWeek.ToString(), StringComparison.OrdinalIgnoreCase)) return false;
        if (!Time(offer.Text("RepeatedStartTime"), out var start) || !Time(offer.Text("RepeatedEndTime"), out var end)) return true;
        var now = new TimeSpan(at.Hour, at.Minute, 0);
        return start <= end ? now >= start && now <= end : now >= start || now <= end;
    }

    private static bool Time(string text, out TimeSpan time)
    {
        var ok = DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d);
        time = d.TimeOfDay;
        return ok;
    }
}
