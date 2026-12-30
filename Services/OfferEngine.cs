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
    public const string BuyGetFree = "Buy X get Y Free", FreeOnInvoice = "Free Item On Invoice";

    public static bool Applies(string type) => type is OnItem or OnCategory or OnInvoice or BuyGetFree or FreeOnInvoice;

    /// <summary>
    /// Sets every line's offer discount; a line with no offer gets 0. Returns the free items the bill has earned that are
    /// not on it yet: a free item is given when it is scanned, never added by itself.
    /// </summary>
    public static IReadOnlyList<(string Code, decimal Quantity)> Apply(IReadOnlyList<InvoiceLine> lines, IEnumerable<SetUpRecord> offers, DateTime at, string location, string? customerGroup)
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

        var due = new List<(string, decimal)>();
        // Up to this many pieces of an item go free, taken from its lines that no other offer has.
        void GiveFree(SetUpRecord offer, string code, decimal pieces)
        {
            foreach (var i in Enumerable.Range(0, lines.Count).Where(i => names[i].Length == 0 && Is(i, code)))
            {
                var part = Math.Min(pieces, lines[i].Quantity);
                if (part <= 0) break;
                Give(offer, [i], part * lines[i].UnitPrice);
                pieces -= part;
            }
            if (pieces > 0) due.Add((code, pieces));
        }
        bool Is(int i, string code) => lines[i].Product.Code.Equals(code, StringComparison.OrdinalIgnoreCase);
        decimal Pieces(string code) => Enumerable.Range(0, lines.Count).Where(i => names[i].Length == 0 && Is(i, code)).Sum(i => lines[i].Quantity);

        foreach (var offer in live.Where(o => o.Text("OfferType") == BuyGetFree))
        {
            var (buy, free) = (offer.Text("BuyItem"), offer.Text("FreeItem"));
            var (buyQuantity, freeQuantity) = (offer.Number("BuyQuantity"), offer.Number("FreeQuantity"));
            if (buyQuantity <= 0 || freeQuantity <= 0) continue;
            var bought = Pieces(buy);
            // The same item: every (buy + free) pieces give the free ones.
            if (buy.Equals(free, StringComparison.OrdinalIgnoreCase))
            {
                var sets = Math.Floor(bought / (buyQuantity + freeQuantity));
                if (sets > 0) GiveFree(offer, free, sets * freeQuantity);
                else if (bought >= buyQuantity) due.Add((free, buyQuantity + freeQuantity - bought));
            }
            else if (Math.Floor(bought / buyQuantity) is var times and > 0) GiveFree(offer, free, times * freeQuantity);
        }

        foreach (var offer in live.Where(o => o.Text("OfferType") is OnItem or OnCategory))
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

        foreach (var offer in live.Where(o => o.Text("OfferType") == FreeOnInvoice))
        {
            var (code, threshold, quantity) = (offer.Text("FreeItem"), offer.Number("InvoiceTotal"), offer.Number("FreeQuantity"));
            // The free item does not count towards the amount that earns it.
            var total = Enumerable.Range(0, lines.Count).Where(i => !Is(i, code)).Sum(Open);
            if (threshold <= 0 || quantity <= 0 || total < threshold) continue;
            var times = offer.Flag("IsRepeatDiscountOnQuantity") ? Math.Floor(total / threshold) : 1;
            GiveFree(offer, code, times * quantity);
            break;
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
        return due;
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
