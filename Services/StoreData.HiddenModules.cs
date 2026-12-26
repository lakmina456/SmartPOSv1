using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>Result of checking a gift card number before it pays for something (Add Gift Card For Payment).</summary>
public sealed record GiftCardCheck(bool Ok, string Message, decimal Balance, SetUpRecord? Card);

/// <summary>Result of checking a coupon number before it is applied to an invoice (Apply Coupon To Invoice).</summary>
public sealed record CouponCheck(bool Ok, string Message, string OfferName, SetUpRecord? Coupon);

/// <summary>Loyalty Redemption Setting (tbl_DYN_LoyaltyExpirationAndRedemptionSettings).</summary>
public sealed record LoyaltyRedemptionSetting(decimal PointsForOneStoreCredit, decimal MinimumPointsToRedeem, bool PointsExpire, int ExpireAfterDays);

/// <summary>
/// Data of the 20 Set-Up functions that the reference hides by default (06_SetUp_Hub/0052): Gift Cards, Coupons,
/// Loyalty Points, Round Offs, Packages, Exchange Items, Finance Agencies, Penalties, Appointments, Dining Tables,
/// Customer Receipts, Make Plans, Customer Items, Data Movement, Make &amp; Break, Notes, Labels, CR Sessions, Wish Lists
/// and Transfer Data. Rows are <see cref="SetUpRecord"/>s in <see cref="Table"/>, keyed by the field names of the
/// reference database (database_schema.xlsx, tbl_DYN_*), so the list pages and billing read the same rows. The sample
/// rows are made the first time any of these tables is asked for, so StoreData's own seed does not change.
/// <para>Billing uses the methods under "Billing API" (gift card payment, coupons, loyalty, round off, exchange,
/// CR sessions, penalties). Gift card payments and coupon uses are saved with their document; the rest is in memory only.</para>
/// </summary>
public sealed partial class StoreData
{
    private bool _hiddenSeeded;
    private bool _hiddenSeeding;

    /// <summary>Table names of the hidden functions.</summary>
    public static class HiddenTables
    {
        public const string GiftCards = "gift_cards";
        public const string GiftCardHistory = "gift_card_history";
        public const string Coupons = "coupons";
        public const string CouponUsage = "coupon_usage";
        public const string LoyaltySettings = "loyalty_settings";
        public const string LoyaltyRedemption = "loyalty_redemption";
        public const string RoundOffs = "round_offs";
        public const string Packages = "package_definitions";
        public const string SoldPackages = "sold_packages";
        public const string ExchangeItems = "exchange_purchases";
        public const string FinanceAgencies = "finance_agencies";
        public const string Penalties = "penalty_definitions";
        public const string Appointments = "appointments";
        public const string DiningTables = "dining_tables";
        public const string CustomerReceipts = "customer_receipts";
        public const string MakePlans = "make_plans";
        public const string CustomerItems = "customer_items";
        public const string DataMovement = "data_movements";
        public const string MakeBreak = "make_breaks";
        public const string Notes = "notes";
        public const string Labels = "labels";
        public const string CrSessions = "cr_sessions";
        public const string WishLists = "wish_lists";
        public const string TransferData = "transfer_data";
    }

    /// <summary>A hidden function's table, with the sample rows made on first use.</summary>
    public List<SetUpRecord> HiddenTable(string name)
    {
        EnsureHiddenModuleData();
        return Table(name);
    }

    /// <summary>Ensures hidden-module sample rows exist before a database push (Phase 3 slice 13).</summary>
    public void PrepareHiddenModulesForSync() => EnsureHiddenModuleData();

    // ================= Billing API: gift cards =================

    /// <summary>A gift card by number (case is ignored), or null.</summary>
    public SetUpRecord? FindGiftCard(string number)
    {
        var key = number.Trim();
        return key.Length == 0 ? null
            : HiddenTable(HiddenTables.GiftCards).FirstOrDefault(c => string.Equals(c.Text("GiftCardNumber"), key, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Whether a gift card can pay today: it must exist, be active, not locked and not expired, and have a balance.
    /// The message is the one Add Gift Card For Payment shows (wording inferred, no reference screenshot).
    /// </summary>
    public GiftCardCheck CheckGiftCard(string number, DateTime? on = null)
    {
        var card = FindGiftCard(number);
        var date = (on ?? DateTime.Now).Date;
        if (card is null) return new(false, $"Gift card number {number.Trim()} is not found.", 0, null);
        var balance = card.Number("GiftCardBalance");
        if (card.Flag("IsLocked")) return new(false, $"Gift card {card.Text("GiftCardNumber")} is locked.", balance, card);
        if (card.Text("Status") == "Inactive") return new(false, $"Gift card {card.Text("GiftCardNumber")} is not active.", balance, card);
        if (card.Flag("HasGiftCardExpiry") && card.Date("GiftCardExpiryDate") is { } expiry && expiry.Date < date)
            return new(false, $"Gift card {card.Text("GiftCardNumber")} expired on {expiry:dd/MM/yyyy}.", balance, card);
        if (balance <= 0) return new(false, $"Gift card {card.Text("GiftCardNumber")} has no balance.", 0, card);
        return new(true, "", balance, card);
    }

    /// <summary>Takes a payment off a gift card (Pay Now, Receive Payment). Throws when the card cannot pay that much.</summary>
    public void UseGiftCard(string number, decimal amount, string documentNumber, DateTime at)
    {
        var check = CheckGiftCard(number, at);
        if (!check.Ok) throw new InvalidOperationException(check.Message);
        if (amount > check.Balance) throw new InvalidOperationException($"Gift card {number.Trim()} has only {check.Balance:N2} left.");
        var card = check.Card!;
        card["GiftCardBalance"] = check.Balance - amount;
        card["IsDeletable"] = false;
        AddGiftCardHistory(card, at, "Used", -amount, documentNumber, "");
        PersistTables(HiddenTables.GiftCards, HiddenTables.GiftCardHistory);
    }

    /// <summary>Puts money back on a gift card (a cancelled invoice, a sales return refunded as Issue GiftCard).</summary>
    public void RefundToGiftCard(string number, decimal amount, string documentNumber, DateTime at)
    {
        var card = FindGiftCard(number) ?? throw new InvalidOperationException($"Gift card number {number.Trim()} is not found.");
        card["GiftCardBalance"] = card.Number("GiftCardBalance") + amount;
        AddGiftCardHistory(card, at, "Refunded", amount, documentNumber, "");
        PersistTables(HiddenTables.GiftCards, HiddenTables.GiftCardHistory);
    }

    /// <summary>A new gift card code that is not used yet (the Get Code button of Issue Gift Card).</summary>
    public string NewGiftCardCode()
    {
        var used = HiddenTable(HiddenTables.GiftCards).Select(c => c.Text("GiftCardNumber")).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var n = used.Count + 1; ; n++)
        {
            var code = $"GC{DateTime.Today:yyMM}{n:0000}";
            if (!used.Contains(code)) return code;
        }
    }

    /// <summary>Issues a gift card (Issue Gift Card, or a gift card item sold on an invoice).</summary>
    public SetUpRecord IssueGiftCard(string number, decimal value, string itemName, string businessLocation, DateTime at,
        int? expiryDays = null, string invoiceNumber = "")
    {
        if (FindGiftCard(number) is not null) throw new InvalidOperationException($"Gift card number {number.Trim()} is already used.");
        var card = new SetUpRecord(HiddenTables.GiftCards);
        FillNewGiftCard(card, number, value, itemName, businessLocation, at, expiryDays, invoiceNumber);
        HiddenTable(HiddenTables.GiftCards).Add(card);
        HiddenLog("GIFT_CARD_ISSUE", "Issue Gift Card", $"Gift card {number.Trim()} issued for {value:N2}.");
        return card;
    }

    /// <summary>
    /// Fills a new gift card row and keeps its "Issued" history line, without adding the row to the table (the Set-Up
    /// list page adds it when its form is saved).
    /// </summary>
    public void FillNewGiftCard(SetUpRecord card, string number, decimal value, string itemName, string businessLocation, DateTime at,
        int? expiryDays = null, string invoiceNumber = "")
    {
        card["GiftCardNumber"] = number.Trim(); card["ItemName"] = itemName; card["GiftCardAmount"] = value; card["GiftCardBalance"] = value;
        card["GiftCardIssueDate"] = at; card["Status"] = "Active"; card["HasGiftCardExpiry"] = expiryDays is > 0;
        card["GiftCardExpiryDate"] = expiryDays is > 0 ? at.Date.AddDays(expiryDays.Value) : null;
        card["IsLocked"] = false; card["LockDate"] = null; card["InvoiceIdNumber"] = invoiceNumber; card["IsDeletable"] = true;
        card["BusinessLocation"] = businessLocation;
        AddGiftCardHistory(card, at, "Issued", value, invoiceNumber, "");
    }

    /// <summary>Gift cards for the list, each with "StatusText": Locked, Expired, Used Up or Active (Inactive when set so).</summary>
    public IEnumerable<SetUpRecord> GiftCardRows()
    {
        var today = DateTime.Today;
        foreach (var card in HiddenTable(HiddenTables.GiftCards))
        {
            card["StatusText"] = card.Flag("IsLocked") ? "Locked"
                : card.Flag("HasGiftCardExpiry") && card.Date("GiftCardExpiryDate") is { } e && e.Date < today ? "Expired"
                : card.Text("Status") == "Inactive" ? "Inactive"
                : card.Number("GiftCardBalance") <= 0 ? "Used Up" : "Active";
        }
        return HiddenTable(HiddenTables.GiftCards).OrderByDescending(c => c.Date("GiftCardIssueDate"));
    }

    /// <summary>Locks or unlocks a gift card (a locked card cannot pay).</summary>
    public void SetGiftCardLocked(SetUpRecord card, bool locked, DateTime at)
    {
        card["IsLocked"] = locked;
        card["LockDate"] = locked ? at : null;
        AddGiftCardHistory(card, at, locked ? "Locked" : "Unlocked", 0, "", "");
        HiddenLog(locked ? "GIFT_CARD_LOCK" : "GIFT_CARD_UNLOCK", locked ? "Lock Gift Card" : "Unlock Gift Card",
            $"Gift card {card.Text("GiftCardNumber")} {(locked ? "locked" : "unlocked")}.");
    }

    /// <summary>
    /// Recharge Gift Card: adds to the balance and takes the money into the cash register (Cash, Card) or not
    /// (Bank Transfer, Discount), as the vendor tutorial "How to Recharge a Gift Card" describes.
    /// </summary>
    public void RechargeGiftCard(SetUpRecord card, decimal amount, string paymentType, CashRegisterInfo? register, DateTime at,
        string reference = "")
    {
        if (amount <= 0) throw new InvalidOperationException("Amount Received must be more than zero.");
        card["GiftCardBalance"] = card.Number("GiftCardBalance") + amount;
        card["GiftCardAmount"] = card.Number("GiftCardAmount") + amount;
        card["IsDeletable"] = false;
        switch (paymentType)
        {
            case "Cash" when register is not null:
                register.Cash += amount;
                break;
            case "Card" when register is not null:
                register.CardSlips.Add(new CardSlip(reference.Length > 0 ? reference : $"GC-{card.Text("GiftCardNumber")}", at, amount));
                break;
        }
        AddGiftCardHistory(card, at, $"Recharged ({paymentType})", amount, "", register?.Name ?? "");
        HiddenLog("GIFT_CARD_RECHARGE", "Recharge Gift Card", $"Gift card {card.Text("GiftCardNumber")} recharged with {amount:N2} by {paymentType}.");
    }

    public IReadOnlyList<SetUpRecord> GiftCardHistory(SetUpRecord card) =>
        HiddenTable(HiddenTables.GiftCardHistory).Where(h => h.Text("GiftCardNumber") == card.Text("GiftCardNumber")).ToList();

    private void AddGiftCardHistory(SetUpRecord card, DateTime at, string type, decimal amount, string document, string register) =>
        AddRow(HiddenTables.GiftCardHistory, ("GiftCardNumber", card.Text("GiftCardNumber")), ("TransactionDate", at), ("TransactionType", type),
            ("Amount", amount), ("Balance", card.Number("GiftCardBalance")), ("DocumentNumber", document), ("CashRegister", register));

    // ================= Billing API: coupons =================

    public SetUpRecord? FindCoupon(string number)
    {
        var key = number.Trim();
        return key.Length == 0 ? null
            : HiddenTable(HiddenTables.Coupons).FirstOrDefault(c => string.Equals(c.Text("CouponNumber"), key, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Whether a coupon can be applied to an invoice for this customer. A coupon is tied to an offer (Coupons_Offers);
    /// billing works out the discount from that offer, then calls <see cref="RecordCouponUse"/>.
    /// </summary>
    public CouponCheck CheckCoupon(string number, string customer)
    {
        var coupon = FindCoupon(number);
        if (coupon is null) return new(false, $"Coupon number {number.Trim()} is not found.", "", null);
        var offer = coupon.Text("OfferName");
        if (coupon.Text("CouponStatus") != "Active") return new(false, $"Coupon {coupon.Text("CouponNumber")} is {coupon.Text("CouponStatus").ToLowerInvariant()}.", offer, coupon);
        if (coupon.Number("ActualUsedCount") >= coupon.Number("AllowedUseCount") && coupon.Number("AllowedUseCount") > 0)
            return new(false, $"Coupon {coupon.Text("CouponNumber")} has been used {coupon.Number("ActualUsedCount"):0} time(s), which is all it allows.", offer, coupon);
        var forCustomer = coupon.Text("CustomerName");
        if (forCustomer.Length > 0 && !string.Equals(forCustomer, customer.Trim(), StringComparison.OrdinalIgnoreCase))
            return new(false, $"Coupon {coupon.Text("CouponNumber")} is for {forCustomer} only.", offer, coupon);
        return new(true, "", offer, coupon);
    }

    /// <summary>Counts one use of a coupon and keeps its usage history (CouponUsageHistories: use date, discount, invoice).</summary>
    public void RecordCouponUse(string number, string invoiceNumber, decimal discountAmount, DateTime at)
    {
        var coupon = FindCoupon(number) ?? throw new InvalidOperationException($"Coupon number {number.Trim()} is not found.");
        coupon["ActualUsedCount"] = coupon.Number("ActualUsedCount") + 1;
        if (coupon.Number("AllowedUseCount") > 0 && coupon.Number("ActualUsedCount") >= coupon.Number("AllowedUseCount")) coupon["CouponStatus"] = "Used";
        AddRow(HiddenTables.CouponUsage, ("CouponNumber", coupon.Text("CouponNumber")), ("UseDate", at), ("DiscountAmount", discountAmount),
            ("SalesInvoice", invoiceNumber));
        PersistTables(HiddenTables.Coupons, HiddenTables.CouponUsage);
    }

    public IReadOnlyList<SetUpRecord> CouponUsage(SetUpRecord coupon) =>
        HiddenTable(HiddenTables.CouponUsage).Where(u => u.Text("CouponNumber") == coupon.Text("CouponNumber")).ToList();

    // ================= Billing API: loyalty =================

    /// <summary>The redemption setting, or null when Loyalty Points has never been set up.</summary>
    public LoyaltyRedemptionSetting? LoyaltyRedemption
    {
        get
        {
            var row = HiddenTable(HiddenTables.LoyaltyRedemption).FirstOrDefault();
            return row is null ? null
                : new(row.Number("LoyaltyPointsForStoreCredit"), row.Number("MinimumLoyaltyPointsToRedeem"), row.Flag("IsLoyaltyExpiring"), (int)row.Number("ExpiryPeriod"));
        }
    }

    /// <summary>
    /// The loyalty setting that applies on a date for a customer group: active, inside its start and end dates, and
    /// (when it is limited to groups) for that group. The highest preference weightage wins; the default setting is used
    /// only when nothing else runs ("Is Default", vendor tutorial "How to add Loyalty Points Settings").
    /// </summary>
    public SetUpRecord? ActiveLoyaltySetting(DateTime at, string customerGroup)
    {
        var running = HiddenTable(HiddenTables.LoyaltySettings)
            .Where(s => s.Flag("IsActive") && (s.Date("StartDate") ?? DateTime.MinValue) <= at && at <= (s.Date("EndDate") ?? DateTime.MaxValue))
            .Where(s => !s.Flag("IsUseCustomerGroup") || GroupsOf(s).Contains(customerGroup, StringComparer.OrdinalIgnoreCase))
            .ToList();
        return running.Where(s => !s.Flag("IsDefault")).OrderByDescending(s => s.Number("PreferenceWeightage")).FirstOrDefault()
            ?? running.FirstOrDefault(s => s.Flag("IsDefault"));
    }

    /// <summary>
    /// Points an invoice earns: amount × the conversion factor of the highest invoice range the amount exceeds, plus the
    /// flat points of the highest flat range it reaches. At exactly a range's amount the lower invoice range is used and
    /// the flat points are given, as the tutorial's 1,000 example works out.
    /// </summary>
    public decimal LoyaltyPointsFor(decimal invoiceAmount, DateTime at, string customerGroup)
    {
        if (ActiveLoyaltySetting(at, customerGroup) is not { } setting) return 0;
        var ranges = InvoiceRangesOf(setting).Where(r => invoiceAmount > r.Minimum).OrderByDescending(r => r.Minimum).ToList();
        var flat = FlatRangesOf(setting).Where(r => invoiceAmount >= r.Minimum).OrderByDescending(r => r.Minimum).ToList();
        var points = ranges.Count > 0 ? invoiceAmount * ranges[0].Factor : 0;
        if (flat.Count > 0) points += flat[0].Points;
        return Math.Round(points, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Why a customer cannot convert these points to store credit, or null (Redeem Loyalty Points).</summary>
    public string? CannotRedeemLoyalty(Customer customer, decimal points)
    {
        if (!customer.IsLoyaltyEnrolled) return $"{customer.Name} is not enrolled for loyalty points.";
        if (LoyaltyRedemption is not { } setting) return "Loyalty Redemption Setting is not done yet. Set it in Set-Up > Loyalty Points.";
        if (customer.LoyaltyPoints < setting.MinimumPointsToRedeem)
            return $"Current loyalty points ({customer.LoyaltyPoints:0.##}) are less than the minimum loyalty points to redeem ({setting.MinimumPointsToRedeem:0.##}).";
        if (points <= 0 || points > customer.LoyaltyPoints) return $"Enter points between 1 and {customer.LoyaltyPoints:0.##}.";
        return null;
    }

    /// <summary>Store credit that a number of points converts to (100 points = 1 store credit by default).</summary>
    public decimal StoreCreditForPoints(decimal points) =>
        LoyaltyRedemption is { PointsForOneStoreCredit: > 0 } s ? Math.Round(points / s.PointsForOneStoreCredit, 2, MidpointRounding.AwayFromZero) : 0;

    public static IReadOnlyList<(decimal Minimum, decimal Factor)> InvoiceRangesOf(SetUpRecord setting) =>
        setting.Raw("InvoiceRanges") as List<(decimal, decimal)> ?? [];

    public static IReadOnlyList<(decimal Minimum, decimal Points)> FlatRangesOf(SetUpRecord setting) =>
        setting.Raw("FlatRanges") as List<(decimal, decimal)> ?? [];

    /// <summary>Customer groups of a loyalty setting or penalty: a list, or one or more names typed with commas.</summary>
    public static IReadOnlyList<string> GroupsOf(SetUpRecord setting) => setting.List("CustomerGroups");

    // ================= Billing API: round off =================

    /// <summary>
    /// The round off to add to a total: the total is rounded to the nearest multiple of Settings > Invoice "Round Off"
    /// (inv.round_off, 0.01 in the sample, which leaves totals as they are). Returns rounded total − total.
    /// </summary>
    public decimal RoundOffFor(decimal total, string settingKey = "inv.round_off")
    {
        var step = Settings.Number(settingKey);
        if (step <= 0) return 0;
        var rounded = Math.Round(total / step, 0, MidpointRounding.AwayFromZero) * step;
        return Math.Round(rounded - total, 2);
    }

    /// <summary>
    /// Round offs of invoices, GRNs and sales returns, which keep their own amounts, plus the rows of the table itself
    /// (tbl_DYN_RoundOffs; earlier versions also wrote a row there for each invoice).
    /// </summary>
    public IEnumerable<SetUpRecord> RoundOffRows()
    {
        var rows = new List<SetUpRecord>(HiddenTable(HiddenTables.RoundOffs));
        var recorded = rows.Select(r => r.Text("DocumentNumber")).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var invoice in Invoices.Where(i => i.RoundOff != 0 && !recorded.Contains(i.Number)))
            rows.Add(Derived(invoice.SavedAt, invoice.RoundOff, $"Round off on Sales Invoice {invoice.Number}", "Customer", invoice.Customer, invoice.Number, "Sales Invoice"));
        foreach (var grn in Grns.Where(g => g.RoundOff != 0 && g.Status == GrnStatus.Saved))
            rows.Add(Derived(grn.Date, grn.RoundOff, $"Round off on GRN {grn.Number}", "Supplier", grn.Supplier?.Name ?? "", grn.Number, "GRN"));
        foreach (var entry in PurchaseReturns.Where(r => r.RoundOff != 0 && r.Status == PurchaseReturnStatus.Saved))
            rows.Add(Derived(entry.Date, entry.RoundOff, $"Round off on Purchase Return {entry.Number}", "Supplier", entry.SupplierName, entry.Number, "Purchase Return"));
        foreach (var ret in Returns.Where(r => r.RoundOff != 0))
            rows.Add(Derived(ret.Date, ret.RoundOff, $"Round off on Sales Return {ret.Number}", "Customer", ret.Customer, ret.Number, "Sales Return"));
        return rows.OrderByDescending(r => r.Date("Date"));

        static SetUpRecord Derived(DateTime at, decimal amount, string narration, string type, string party, string doc, string source)
        {
            var row = new SetUpRecord(HiddenTables.RoundOffs);
            row["Date"] = at; row["Amount"] = amount; row["NarrationText"] = narration; row["PartyType"] = type;
            row["PartyName"] = party; row["DocumentNumber"] = doc; row["Source"] = source;
            return row;
        }
    }

    // ================= Billing API: exchange, CR sessions, penalties =================

    /// <summary>Exchange purchases of a customer with money still to use (the Exchange tab of Pay Now).</summary>
    public IReadOnlyList<SetUpRecord> PendingExchanges(string customer) =>
        HiddenTable(HiddenTables.ExchangeItems)
            .Where(e => e.Number("PendingAmount") > 0 && (customer.Length == 0 || string.Equals(e.Text("CustomerName"), customer, StringComparison.OrdinalIgnoreCase)))
            .ToList();

    /// <summary>Uses part of an exchange purchase's pending amount on a sale.</summary>
    public void UseExchange(string exchangeNumber, decimal amount)
    {
        var row = HiddenTable(HiddenTables.ExchangeItems).FirstOrDefault(e => e.Text("ExchangePurchaseNumber") == exchangeNumber)
            ?? throw new InvalidOperationException($"Exchange {exchangeNumber} is not found.");
        if (amount > row.Number("PendingAmount")) throw new InvalidOperationException($"Exchange {exchangeNumber} has only {row.Number("PendingAmount"):N2} pending.");
        row["PendingAmount"] = row.Number("PendingAmount") - amount;
        row["PaymentStatus"] = row.Number("PendingAmount") == 0 ? "Used" : "Partly Used";
    }

    /// <summary>
    /// Make &amp; Break: makes (or breaks) an item, moving stock and keeping the record. Make adds the item's stock and takes
    /// its bill of material's components; Break takes the item and puts the components back. An automatic one carries the
    /// number of its invoice or GRN.
    /// </summary>
    public SetUpRecord RecordMakeBreak(string type, Product item, decimal quantity, string warehouse, string madeBy, string note,
        DateTime at, string invoiceNumber = "", bool manual = true) =>
        Post("Could not save the make / break.", () =>
        {
            var number = _numbers.GetValueOrDefault(HiddenTables.MakeBreak, 1);
            if (_posting) _undoSteps.Add(() => _numbers[HiddenTables.MakeBreak] = number);
            var docId = NextNumber(HiddenTables.MakeBreak, $"{Locations[0].DocumentPrefix}-MB");
            var back = type == "Break";
            var parts = ActiveBom(item.Code).Lines.Select(l => new BomLine(l.ComponentCode, l.Quantity * quantity)).ToList();
            Catalog.MoveStock(item.Code, back ? -quantity : quantity, warehouse, at, $"{type} {docId}", type, docId);
            foreach (var part in parts)
                Catalog.MoveStock(part.ComponentCode, back ? part.Quantity : -part.Quantity, warehouse, at, $"{type} {docId}", type, docId);
            var row = AddRow(HiddenTables.MakeBreak, ("DocID", docId), ("Type", type), ("Date", at), ("ItemCode", item.Code), ("ItemName", item.Name),
                ("Quantity", quantity), ("Warehouse", warehouse), ("MadeBy", madeBy), ("InvoiceIdNumber", invoiceNumber), ("IsManualMake", manual),
                ("IsCancelled", false), ("Note", note), ("BusinessLocation", Locations[0].ShopName), ("Components", ComponentsText(parts)));
            if (_posting) _undoSteps.Add(() => Table(HiddenTables.MakeBreak).Remove(row));
            HiddenLog("MAKE_BREAK", back ? "Break Item" : "Make Item", $"{type} {docId}: {quantity:0.###} x {item.Name}.");
            return row;
        });

    /// <summary>Cancels a make or break: puts the stock back the other way.</summary>
    public void CancelMakeBreak(SetUpRecord row, DateTime at) => Post("Could not cancel the make / break.", () =>
    {
        if (row.Flag("IsCancelled")) throw new InvalidOperationException($"{row.Text("DocID")} is already cancelled.");
        var back = row.Text("Type") == "Break";
        var parts = ComponentsOf(row).Select(p => (p.ComponentCode, Quantity: back ? -p.Quantity : p.Quantity))
            .Prepend((ComponentCode: row.Text("ItemCode"), Quantity: back ? row.Number("Quantity") : -row.Number("Quantity")));
        foreach (var (code, quantity) in parts)
            if (code.Length > 0 && Catalog.FindByCode(code) is not null)
                Catalog.MoveStock(code, quantity, row.Text("Warehouse"), at, $"Cancel {row.Text("DocID")}", "Cancel " + row.Text("Type"), row.Text("DocID"));
        ChangeRow(row, "IsCancelled", true);
        HiddenLog("MAKE_BREAK_CANCEL", "Cancel Make & Break", $"{row.Text("DocID")} cancelled.");
    });

    /// <summary>The open cash register session of a register, or null.</summary>
    public SetUpRecord? OpenCrSession(string register) =>
        HiddenTable(HiddenTables.CrSessions).FirstOrDefault(s => s.Text("CashRegister") == register && s.Text("Status") == "Open");

    /// <summary>Starts a session (Start Cash Register). The opening amount goes into the drawer when asked to.</summary>
    public SetUpRecord StartCrSession(CashRegisterInfo register, string employee, decimal openingAmount, bool addOpeningAmount, string note, DateTime at)
    {
        if (OpenCrSession(register.Name) is { } open)
            throw new InvalidOperationException($"{register.Name} already has a session open since {open.Date("SessionStartDate"):dd/MM/yyyy hh:mm tt}.");
        if (addOpeningAmount) register.Cash += openingAmount;
        var row = AddRow(HiddenTables.CrSessions, ("SessionNumber", NextNumber(HiddenTables.CrSessions, "CRS")), ("CashRegister", register.Name),
            ("BusinessLocation", register.LocationName), ("Employee", employee), ("SessionOpeningAmount", openingAmount),
            ("IsAddSessionOpeningAmount", addOpeningAmount), ("SessionStartDate", at), ("SessionEndDate", null), ("Status", "Open"),
            ("ClosingAmount", null), ("Creator", "Admin"), ("Note", note));
        HiddenLog("CR_SESSION_START", "Start Cash Register Session", $"Session {row.Text("SessionNumber")} started on {register.Name} for {employee}.");
        return row;
    }

    /// <summary>Ends a session (End Cash Register): keeps the drawer total at closing.</summary>
    public void EndCrSession(SetUpRecord session, CashRegisterInfo? register, string note, DateTime at)
    {
        if (session.Text("Status") != "Open") throw new InvalidOperationException($"Session {session.Text("SessionNumber")} is already closed.");
        session["SessionEndDate"] = at;
        session["Status"] = "Closed";
        session["ClosingAmount"] = register?.Total ?? 0m;
        if (note.Length > 0) session["Note"] = (session.Text("Note") + " " + note).Trim();
        HiddenLog("CR_SESSION_END", "End Cash Register Session", $"Session {session.Text("SessionNumber")} ended on {session.Text("CashRegister")}.");
    }

    /// <summary>
    /// Penalty on a pending amount (Receive Payment's penalty column): the definition for the customer's group, interest
    /// per period after the payment term, simple or compound (tbl_DYN_PenaltyDefinations).
    /// </summary>
    public decimal PenaltyFor(string customerGroup, int daysDue, decimal pending)
    {
        var def = HiddenTable(HiddenTables.Penalties).FirstOrDefault(p => GroupsOf(p).Contains(customerGroup, StringComparer.OrdinalIgnoreCase))
            ?? HiddenTable(HiddenTables.Penalties).FirstOrDefault(p => GroupsOf(p).Count == 0);
        if (def is null || pending <= 0) return 0;
        var late = daysDue - (int)def.Number("PaymentTermDays");
        if (late <= 0) return 0;
        var periodDays = def.Text("InterestPeriodSegment") switch { "Months" => 30m, "Years" => 365m, _ => 1m } * Math.Max(1, def.Number("InterestPeriod"));
        var periods = Math.Floor(late / periodDays);
        var rate = def.Number("PenaltyInterest") / 100m;
        var penalty = def.Flag("IsCompoundInterest")
            ? pending * ((decimal)Math.Pow((double)(1 + rate), (double)periods) - 1)
            : pending * rate * periods;
        return Math.Round(penalty, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Event log entry, left out while the sample rows are made.</summary>
    private void HiddenLog(string code, string name, string narration)
    {
        if (!_hiddenSeeding) LogEvent(code, name, narration);
    }

    // ================= Sample rows =================

    /// <summary>Makes the sample rows of the hidden functions once. Safe to call any number of times.</summary>
    public void EnsureHiddenModuleData()
    {
        if (_hiddenSeeded) return;
        _hiddenSeeded = true;
        _hiddenSeeding = true;
        try { SeedHiddenModules(); }
        finally { _hiddenSeeding = false; }
    }

    private void SeedHiddenModules()
    {
        var today = DateTime.Today;
        var main = Locations[0].ShopName;
        string Cust(int i) => Customers.Count > i ? Customers[i].Name : "";
        string Emp(int i) => Employees.Count > i ? Employees[i].Name : "Admin";
        var warehouse = Catalog.DefaultWarehouse;
        var items = Catalog.All().Where(p => p.IsSellable).Take(6).ToList();
        string Item(int i) => items.Count > i ? items[i].Name : "";
        string Barcode(int i) => items.Count > i ? items[i].Barcode : "";
        string Code(int i) => items.Count > i ? items[i].Code : "";
        decimal Price(int i) => items.Count > i ? items[i].Price : 0m;

        // Gift Cards: two issued cards, one partly used, one with an expiry.
        var gc1 = IssueGiftCard("GC24110001", 5000m, "Gift Card", main, today.AddDays(-35).AddHours(11));
        UseGiftCard("GC24110001", 1250m, Invoices.FirstOrDefault()?.Number ?? "", today.AddDays(-20).AddHours(16));
        gc1["IsDeletable"] = false;
        IssueGiftCard("GC24120002", 2000m, "Gift Card", main, today.AddDays(-5).AddHours(10), expiryDays: 180);

        // Coupons: tied to the sample offer.
        var offer = Table("offers").FirstOrDefault()?.Text("OfferName") ?? "";
        AddRow(HiddenTables.Coupons, ("CouponNumber", NextNumber(HiddenTables.Coupons, "CPN")), ("CouponName", "Weekend Snacks"),
            ("Description", "One use per customer, any weekend"), ("CouponCreationDate", today.AddDays(-3)), ("CouponStatus", "Active"),
            ("AllowedUseCount", 1m), ("ActualUsedCount", 0m), ("OfferName", offer), ("CustomerName", ""));
        AddRow(HiddenTables.Coupons, ("CouponNumber", NextNumber(HiddenTables.Coupons, "CPN")), ("CouponName", "Loyal Customer"),
            ("Description", "For a regular customer, five uses"), ("CouponCreationDate", today.AddDays(-3)), ("CouponStatus", "Active"),
            ("AllowedUseCount", 5m), ("ActualUsedCount", 0m), ("OfferName", offer), ("CustomerName", Cust(0)));

        // Loyalty Points: the redemption setting (tutorial defaults) and a default setting of 1 point per 100.
        AddRow(HiddenTables.LoyaltyRedemption, ("LoyaltyPointsForStoreCredit", 100m), ("MinimumLoyaltyPointsToRedeem", 1000m),
            ("IsLoyaltyExpiring", false), ("ExpiryPeriod", 0m));
        AddRow(HiddenTables.LoyaltySettings, ("Name", "Default Loyalty"), ("IsActive", true), ("IsDefault", true),
            ("StartDate", today.AddYears(-2)), ("EndDate", today.AddYears(3)), ("ReferalPoints", 0m), ("PreferenceWeightage", 0m),
            ("IsUseCustomerGroup", false), ("CustomerGroups", ""), ("IsAppliedInAdditionToOtherLoyalty", false),
            ("InvoiceRanges", new List<(decimal, decimal)> { (0m, 0.01m) }), ("FlatRanges", new List<(decimal, decimal)>()));

        // Packages.
        AddRow(HiddenTables.Packages, ("PackageSearchCode", "PK001"), ("Name", "Monthly Tea Pack"), ("SalesPrice", 1500m), ("ExpireInDays", 30m),
            ("IsActive", true), ("Lines", new List<DocLine>
            {
                new() { ItemCode = Code(0), ItemName = Item(0), Barcode = Barcode(0), Quantity = 4, FreeQuantity = 1, UnitPrice = Price(0) },
            }));

        // Exchange Items.
        AddRow(HiddenTables.ExchangeItems, ("ExchangePurchaseNumber", NextNumber(HiddenTables.ExchangeItems, $"{Locations[0].DocumentPrefix}-EX")),
            ("Date", today.AddDays(-2).AddHours(12)), ("CustomerName", Cust(1)), ("Warehouse", warehouse), ("BusinessLocation", main),
            ("TotalAmount", 750m), ("PendingAmount", 750m), ("PaymentStatus", "Pending"),
            ("Lines", new List<DocLine> { new() { ItemCode = Code(1), ItemName = Item(1), Barcode = Barcode(1), Quantity = 1, UnitPrice = 750m } }));

        // Finance Agencies.
        AddRow(HiddenTables.FinanceAgencies, ("Name", "Lanka Easy Finance"), ("AgencyCreationDate", today.AddMonths(-6)), ("Description", "Consumer finance for large purchases"),
            ("CreditLimit", 500000m), ("ProcessingFeePercent", 2m), ("IsConsiderCreditLimit", true), ("GSTNumber", ""), ("IsECommereceVendor", false),
            ("Address", "No. 45, Galle Road, Colombo 03"));

        // Penalties.
        AddRow(HiddenTables.Penalties, ("PenaltyName", "Wholesale late payment"), ("PaymentTermDays", 30m), ("PenaltyInterest", 2m),
            ("InterestPeriod", 1m), ("InterestPeriodSegment", "Months"), ("IsCompoundInterest", false), ("CustomerGroups", "Wholesale"));

        // Appointments.
        AddRow(HiddenTables.Appointments, ("AppointmentNumber", NextNumber(HiddenTables.Appointments, "AP")), ("AppointmentTitle", "Product demo"),
            ("CustomerName", Cust(0)), ("Employee", Emp(0)), ("StartDateTime", today.AddDays(1).AddHours(10)), ("EndDateTime", today.AddDays(1).AddHours(10.5)),
            ("Duration", "00:30"), ("Status", "Scheduled"), ("BusinessLocation", main), ("Note", ""));

        // Dining Tables.
        for (var t = 1; t <= 6; t++)
            AddRow(HiddenTables.DiningTables, ("TableNumber", $"T{t:00}"), ("NoOfChairs", t <= 4 ? 4m : 6m), ("IsReserved", t == 5), ("IsOccupied", t == 2),
                ("CustomerName", t == 5 ? Cust(2) : ""), ("ReservationDate", t == 5 ? today.AddHours(19) : null), ("BusinessLocation", main), ("Note", ""));

        // Customer Items, then a Customer Receipt that takes one in.
        AddRow(HiddenTables.CustomerItems, ("ItemCode", NextNumber(HiddenTables.CustomerItems, "CI")), ("Name", "Wall clock (repair)"), ("CustomerName", Cust(0)),
            ("Description", "Stopped after battery change"), ("Instruction", "Check movement, replace if needed"), ("AppliedItem", ""));
        AddRow(HiddenTables.CustomerReceipts, ("DocumentNumber", NextNumber(HiddenTables.CustomerReceipts, $"{Locations[0].DocumentPrefix}-CR")),
            ("Date", today.AddDays(-1).AddHours(15)), ("CustomerName", Cust(0)), ("BusinessLocation", main), ("Creator", "Admin"), ("Note", ""),
            ("Lines", new List<DocLine> { new() { ItemName = "Wall clock (repair)", Barcode = "CI00001", Quantity = 1 } }));

        // Make Plans, Make & Break.
        AddRow(HiddenTables.MakePlans, ("MakePlanNumber", NextNumber(HiddenTables.MakePlans, $"{Locations[0].DocumentPrefix}-MP")), ("Date", today.AddHours(9)),
            ("CustomerName", ""), ("Warehouse", warehouse), ("Status", "Planned"), ("MadeBy", Emp(0)), ("IsCombineAllWarehouse", false), ("Note", ""),
            ("Lines", new List<DocLine> { new() { ItemCode = Code(2), ItemName = Item(2), Barcode = Barcode(2), Quantity = 10 } }));
        AddRow(HiddenTables.MakeBreak, ("DocID", NextNumber(HiddenTables.MakeBreak, $"{Locations[0].DocumentPrefix}-MB")), ("Type", "Make"), ("Date", today.AddDays(-3).AddHours(10)),
            ("ItemCode", ""), ("ItemName", Item(2)), ("Quantity", 5m), ("Warehouse", warehouse), ("MadeBy", Emp(0)), ("InvoiceIdNumber", ""), ("IsManualMake", true),
            ("IsCancelled", false), ("Note", "Sample manual make (no stock moved)"), ("BusinessLocation", main));

        // Notes, Labels.
        AddRow(HiddenTables.Notes, ("NoteCreationDate", today.AddHours(8).AddMinutes(45)), ("NoteText", "Count the drawer before the evening shift."), ("Login", "Admin"));
        for (var l = 1; l <= 3; l++)
            AddRow(HiddenTables.Labels, ("LabelNumber", $"SN{today:yyMM}{l:000}"), ("ItemName", Item(3)), ("Warehouse", warehouse), ("LabelStatus", "In Stock"),
                ("LabelCreationDate", today.AddDays(-10)), ("IsCreatedManually", true), ("IsCreatedAtTheTimeOfInvoice", false));

        // CR Sessions: yesterday's closed session on the main register.
        var register = Locations[0].Registers.FirstOrDefault();
        if (register is not null)
            AddRow(HiddenTables.CrSessions, ("SessionNumber", NextNumber(HiddenTables.CrSessions, "CRS")), ("CashRegister", register.Name),
                ("BusinessLocation", main), ("Employee", Emp(1)), ("SessionOpeningAmount", 2500m), ("IsAddSessionOpeningAmount", false),
                ("SessionStartDate", today.AddDays(-1).AddHours(8)), ("SessionEndDate", today.AddDays(-1).AddHours(20)), ("Status", "Closed"),
                ("ClosingAmount", register.Total), ("Creator", "Admin"), ("Note", ""));

        // Wish Lists.
        AddRow(HiddenTables.WishLists, ("Name", "Birthday list"), ("CustomerName", Cust(2)),
            ("Lines", new List<DocLine> { new() { ItemCode = Code(4), ItemName = Item(4), Barcode = Barcode(4), Quantity = 1, UnitPrice = Price(4), Note = "Blue if possible", AddedOn = today.AddDays(-7) } }));

        // Data Movement, Transfer Data: empty until the user records one.
    }
}

/// <summary>One item line of a hidden function's document (package items, exchange items, make plan, wish list...).</summary>
public sealed class DocLine
{
    public int SNo { get; set; }
    public string ItemCode { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Barcode { get; set; } = "";
    public decimal Quantity { get; set; } = 1;
    public decimal FreeQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public string BatchNumber { get; set; } = "";
    public DateTime? ExpiryDate { get; set; }
    public string Note { get; set; } = "";
    public DateTime? AddedOn { get; set; }
    public bool Selected { get; set; } = true;

    public decimal TotalQuantity => Quantity + FreeQuantity;
    public decimal Total => Math.Round(Quantity * UnitPrice * (1 - DiscountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    public decimal EffectiveUnitPrice => TotalQuantity == 0 ? 0 : Math.Round(Total / TotalQuantity, 2, MidpointRounding.AwayFromZero);

    public DocLine Copy() => (DocLine)MemberwiseClone();
}
