using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;
using T = SmartPOSv1.Services.StoreData.HiddenTables;

namespace SmartPOSv1.Views;

/// <summary>
/// Forms of the 20 Set-Up functions the reference hides by default (see <see cref="HiddenModuleSpecs"/>). None of these
/// has an HDPOS screenshot, so each layout is inferred: Issue / Recharge Gift Card and the two loyalty forms follow the
/// field lists of the vendor's own tutorials (ref_text), the rest follow the reference database's fields and the look
/// of the Set-Up forms already built (DetailFormWindow, New General PO 0153).
/// </summary>
internal static class HiddenModuleForms
{
    private static string Today => DetailField.DateText(DateTime.Today);

    // ================= Gift Cards =================

    /// <summary>
    /// Issue Gift Card (vendor tutorial "How to Issue a Gift Card"): Item Name, Gift Card Price (from the item, read-only),
    /// Gift Card Value, Gift Card Number with Get code, Has Expiry / Expiry Days, Print Gift Card, OK.
    /// View shows the same card read-only with its transactions button.
    /// </summary>
    public static SetUpRecord? GiftCard(TablePageView v, SetUpRecord card, bool readOnly)
    {
        if (readOnly)
        {
            var view = new DetailFormWindow("View Gift Card", [new DetailSection(null, 0,
                new DetailField("n", "Gift Card Number", card.Text("GiftCardNumber")),
                new DetailField("i", "Item Name", card.Text("ItemName")),
                new DetailField("a", "Gift Card Amount", card.Number("GiftCardAmount").ToString("N2")),
                new DetailField("b", "Gift Card Balance", card.Number("GiftCardBalance").ToString("N2")),
                new DetailField("d", "Issue Date", (card.Date("GiftCardIssueDate") ?? DateTime.Today).ToString("dd/MM/yyyy hh:mm tt")),
                new DetailField("e", "Expiry Date", card.Date("GiftCardExpiryDate")?.ToString("dd/MM/yyyy") ?? "No expiry"),
                new DetailField("s", "Status", card.Text("StatusText")),
                new DetailField("l", "Business Location", card.Text("BusinessLocation")),
                new DetailField("v", "Invoice Number", card.Text("InvoiceIdNumber")))], readOnly: true,
                extraButtons: [("Transactions", f => GiftCardTransactions(v, card))]) { Owner = v.Owner };
            view.ShowDialog();
            return null;
        }

        var store = v.Store;
        var giftItems = store.Catalog.All().Where(p => p.Flags.HasFlag(ItemFlags.IsGiftCard)).ToList();
        var names = giftItems.Select(p => p.Name).DefaultIfEmpty("Gift Card").ToList();
        decimal PriceOf(string name) => giftItems.FirstOrDefault(p => p.Name == name)?.Price ?? 0m;
        var form = new DetailFormWindow("Issue Gift Card", [new DetailSection(null, 0,
            new DetailField("ItemName", "Item Name", names[0], DetailKind.Combo) { Options = names, Required = true },
            new DetailField("Price", "Gift Card Price", PriceOf(names[0]).ToString("N2"), DetailKind.Number) { ReadOnly = true },
            new DetailField("Value", "Gift Card Value", "", DetailKind.Number) { Required = true },
            new DetailField("Number", "Gift Card Number", "") { Required = true, ButtonText = "Get code", ButtonAction = f => f.SetValue("Number", store.NewGiftCardCode()) },
            new DetailField("HasExpiry", "Has Expiry", bool.FalseString, DetailKind.Check),
            new DetailField("ExpiryDays", "Expiry Days", "365", DetailKind.Number) { EnabledBy = "HasExpiry" },
            new DetailField("Print", "Print Gift Card", bool.FalseString, DetailKind.Check))],
            validate: f =>
            {
                if (f["Value"].Number <= 0) return "Gift Card Value must be more than zero.";
                if (f.Text("Number").Length == 0) return "Enter a gift card number, or press Get code.";
                if (store.FindGiftCard(f.Text("Number")) is not null) return $"Gift card number {f.Text("Number")} is already used.";
                if (f.Checked("HasExpiry") && f["ExpiryDays"].Number <= 0) return "Expiry Days must be more than zero.";
                return null;
            }, acceptText: "OK") { Owner = v.Owner };
        if (form.ShowDialog() != true) return null;
        var days = form.Checked("HasExpiry") ? (int?)form["ExpiryDays"].Number : null;
        store.FillNewGiftCard(card, form.Text("Number"), form["Value"].Number, form.Text("ItemName"), v.Location.ShopName, DateTime.Now, days);
        if (form.Checked("Print"))
            MessageWindow.ShowInfo(v.Owner, "Issue Gift Card", $"Gift card {form.Text("Number")} is issued. Printing gift cards is not built yet.");
        return card;
    }

    /// <summary>
    /// Recharge Gift Card (vendor tutorial "How to Recharge a Gift Card"): Recharge Existing Gift Card, Gift Card Number,
    /// Gift Card Balance, Select Cash Register, Business Location, Select Payment Type (Cash, Card, Bank Transfer,
    /// Discount) with the card / bank details, Amount Received, Save; then a Yes question and a done message.
    /// </summary>
    public static void RechargeGiftCard(TablePageView v, SetUpRecord? selected)
    {
        var store = v.Store;
        var registers = store.Locations.SelectMany(l => l.Registers).Select(r => r.Name).ToList();
        var current = SetUpContextHolder.Context?.Register?.Name ?? registers.FirstOrDefault() ?? "";
        var form = new DetailFormWindow("Recharge Gift Card", [
            new DetailSection(null, 0,
                new DetailField("Existing", "Recharge Existing Gift Card", bool.TrueString, DetailKind.Check) { ReadOnly = true },
                new DetailField("Number", "Gift Card Number", selected?.Text("GiftCardNumber") ?? "") { Required = true, ButtonText = "Refresh",
                    ButtonAction = f => f.SetValue("Balance", store.FindGiftCard(f.Current("Number")) is { } c ? c.Number("GiftCardBalance").ToString("N2") : "") },
                new DetailField("Balance", "Gift Card Balance", selected?.Number("GiftCardBalance").ToString("N2") ?? "", DetailKind.Number) { ReadOnly = true },
                new DetailField("Register", "Select Cash Register", current, DetailKind.Combo) { Options = registers, Required = true },
                new DetailField("Location", "Business Location", v.Location.ShopName) { ReadOnly = true },
                new DetailField("PaymentType", "Select Payment Type", "Cash", DetailKind.Combo) { Options = ["Cash", "Card", "Bank Transfer", "Discount"] },
                new DetailField("CardApproval", "Card Approval Number", ""),
                new DetailField("BankName", "Bank Name", "", DetailKind.Combo) { Options = store.Table("banks").Select(b => b.Text("BankName")).ToList() },
                new DetailField("BankAccount", "Bank Account", "", DetailKind.Combo) { Options = store.Table("bank_accounts").Select(b => b.Text("BankAccountNumber")).Where(a => a.Length > 0).ToList() },
                new DetailField("BankApproval", "Approval Number", ""),
                new DetailField("Amount", "Amount Received", "", DetailKind.Number) { Required = true })],
            validate: f =>
            {
                var check = store.FindGiftCard(f.Text("Number"));
                if (check is null) return $"Gift card number {f.Text("Number")} is not found.";
                if (check.Flag("IsLocked")) return $"Gift card {check.Text("GiftCardNumber")} is locked. Unlock it first.";
                if (f["Amount"].Number <= 0) return "Amount Received must be more than zero.";
                if (store.FindRegister(f.Text("Register")) is null) return "Select a cash register.";
                if (f.Text("PaymentType") == "Card" && f.Text("CardApproval").Length == 0) return "Enter the card approval number.";
                if (f.Text("PaymentType") == "Bank Transfer" && f.Text("BankName").Length == 0) return "Enter the bank name for a bank transfer.";
                return null;
            }) { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        var card = store.FindGiftCard(form.Text("Number"))!;
        var amount = form["Amount"].Number;
        var type = form.Text("PaymentType");
        if (!MessageWindow.Confirm(v.Owner, "Recharge Gift Card", $"Recharge gift card {card.Text("GiftCardNumber")} with {amount:N2} by {type}?")) return;
        var reference = type == "Card" ? form.Text("CardApproval") : type == "Bank Transfer" ? form.Text("BankApproval") : "";
        store.RechargeGiftCard(card, amount, type, store.FindRegister(form.Text("Register")), DateTime.Now, reference);
        MessageWindow.ShowInfo(v.Owner, "Recharge Gift Card",
            $"Gift card {card.Text("GiftCardNumber")} is recharged. New balance: {card.Number("GiftCardBalance"):N2}.");
    }

    public static void GiftCardTransactions(TablePageView v, SetUpRecord card) =>
        v.ShowListPublic("Gift Card Transactions", $"Gift Card {card.Text("GiftCardNumber")}",
            [new ReportColumn("Date", "[TransactionDate]", 140, Format: "dd/MM/yyyy hh:mm tt"), new ReportColumn("Transaction", "[TransactionType]", 150),
             new ReportColumn("Amount", "[Amount]", 100, true, "N2"), new ReportColumn("Balance", "[Balance]", 100, true, "N2"),
             new ReportColumn("Document Number", "[DocumentNumber]", 130), new ReportColumn("Cash Register", "[CashRegister]", 140)],
            v.Store.GiftCardHistory(card).ToList());

    // ================= Coupons =================

    /// <summary>Generate Coupons: many coupons of one name and offer at once (numbers from the coupon number series).</summary>
    public static void GenerateCoupons(TablePageView v)
    {
        var store = v.Store;
        var offers = store.Table("offers").Select(o => o.Text("OfferName")).ToList();
        var form = new DetailFormWindow("Generate Coupons", [new DetailSection(null, 0,
            new DetailField("Name", "Coupon Name", "") { Required = true },
            new DetailField("Description", "Description", "", DetailKind.Multiline) { BoxWidth = 260 },
            new DetailField("Count", "Number Of Coupons", "10", DetailKind.Number) { Required = true },
            new DetailField("Allowed", "Allowed Use Count", "1", DetailKind.Number),
            new DetailField("Offer", "Offer", offers.FirstOrDefault() ?? "", DetailKind.Combo) { Options = offers })],
            validate: f => f["Count"].Number is < 1 or > 500 ? "Number Of Coupons must be from 1 to 500." : null,
            acceptText: "Generate (F8)") { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        var count = (int)form["Count"].Number;
        for (var i = 0; i < count; i++)
            store.AddRow(T.Coupons, ("CouponNumber", store.NextNumber(T.Coupons, "CPN")), ("CouponName", form.Text("Name")),
                ("Description", form.Text("Description")), ("CouponCreationDate", DateTime.Today), ("CouponStatus", "Active"),
                ("AllowedUseCount", form["Allowed"].Number), ("ActualUsedCount", 0m), ("OfferName", form.Text("Offer")), ("CustomerName", ""));
        store.LogEvent("COUPON_GENERATE", "Generate Coupons", $"{count} coupon(s) named {form.Text("Name")} generated.");
        MessageWindow.ShowInfo(v.Owner, "Generate Coupons", $"{count} coupon(s) generated.");
    }

    public static void CouponUsage(TablePageView v, SetUpRecord coupon) =>
        v.ShowListPublic("Coupon Usage History", $"Coupon {coupon.Text("CouponNumber")}",
            [new ReportColumn("Use Date", "[UseDate]", 140, Format: "dd/MM/yyyy hh:mm tt"), new ReportColumn("Sales Invoice", "[SalesInvoice]", 140),
             new ReportColumn("Discount Amount", "[DiscountAmount]", 120, true, "N2")],
            v.Store.CouponUsage(coupon).ToList());

    // ================= Loyalty Points =================

    /// <summary>
    /// Loyalty Redemption Setting (vendor tutorial "How to add Loyalty Points Settings"): Loyalty Points are equal to
    /// 1 Store Credit (100), Minimum Loyalty Points to Redeem (1000), Loyalty Points Have Expiration Date, Loyalty Points
    /// Expire After (days, only when ticked), Create.
    /// </summary>
    public static bool LoyaltyRedemption(TablePageView v)
    {
        var store = v.Store;
        var row = store.HiddenTable(T.LoyaltyRedemption).FirstOrDefault();
        var form = new DetailFormWindow("Loyalty Redemption Setting", [new DetailSection(null, 0,
            new DetailField("Points", "Loyalty Points are equal to 1 Store Credit", (row?.Number("LoyaltyPointsForStoreCredit") ?? 100m).ToString("0.##"), DetailKind.Number) { Required = true },
            new DetailField("Minimum", "Minimum Loyalty Points to Redeem", (row?.Number("MinimumLoyaltyPointsToRedeem") ?? 1000m).ToString("0.##"), DetailKind.Number) { Required = true },
            new DetailField("Expiring", "Loyalty Points Have Expiration Date", (row?.Flag("IsLoyaltyExpiring") ?? false).ToString(), DetailKind.Check),
            new DetailField("Days", "Loyalty Points Expire After", (row?.Number("ExpiryPeriod") ?? 0m).ToString("0"), DetailKind.Number) { EnabledBy = "Expiring", Suffix = "Days" })],
            validate: f =>
            {
                if (f["Points"].Number <= 0) return "Loyalty points for 1 store credit must be more than zero.";
                if (f["Minimum"].Number < 0) return "Minimum loyalty points to redeem cannot be less than zero.";
                if (f.Checked("Expiring") && f["Days"].Number <= 0) return "Enter after how many days loyalty points expire.";
                return null;
            }, acceptText: row is null ? "Create" : "Save (F8)") { Owner = v.Owner };
        if (form.ShowDialog() != true) return false;
        if (row is null)
        {
            row = new SetUpRecord(T.LoyaltyRedemption);
            store.HiddenTable(T.LoyaltyRedemption).Add(row);
        }
        row["LoyaltyPointsForStoreCredit"] = form["Points"].Number;
        row["MinimumLoyaltyPointsToRedeem"] = form["Minimum"].Number;
        row["IsLoyaltyExpiring"] = form.Checked("Expiring");
        row["ExpiryPeriod"] = form.Checked("Expiring") ? form["Days"].Number : 0m;
        store.LogEvent("LOYALTY_REDEMPTION", "Loyalty Redemption Setting", "Loyalty redemption setting saved.");
        MessageWindow.ShowInfo(v.Owner, "Loyalty Redemption Setting", "Loyalty redemption setting is saved.");
        return true;
    }

    /// <summary>Add / Edit / View Loyalty Settings; asks for the redemption setting first when none exists (as the tutorial).</summary>
    public static SetUpRecord? LoyaltySetting(TablePageView v, SetUpRecord record, bool readOnly)
    {
        if (!readOnly && v.Store.LoyaltyRedemption is null)
        {
            if (!MessageWindow.Confirm(v.Owner, "Loyalty Points", "Loyalty redemption setting is not done yet. Do you want to set it now?")) return null;
            if (!LoyaltyRedemption(v)) return null;
        }
        var w = new LoyaltySettingWindow(v.Store, record, readOnly) { Owner = v.Owner };
        return w.ShowDialog() == true ? record : null;
    }

    /// <summary>Check Loyalty Points: how many points an invoice amount earns today for a customer group.</summary>
    public static void CheckLoyaltyPoints(TablePageView v)
    {
        var store = v.Store;
        var groups = store.CustomerGroups.Select(g => g.Name).ToList();
        DetailFormWindow? form = null;
        form = new DetailFormWindow("Check Loyalty Points", [new DetailSection(null, 0,
            new DetailField("Amount", "Invoice Amount", "1000", DetailKind.Number),
            new DetailField("Group", "Customer Group", groups.FirstOrDefault() ?? "", DetailKind.Combo) { Options = groups },
            new DetailField("Points", "Loyalty Points", "", DetailKind.Number) { ReadOnly = true, ButtonText = "Check",
                ButtonAction = f => f.SetValue("Points", store.LoyaltyPointsFor(decimal.TryParse(f.Current("Amount"), NumberStyles.Number, CultureInfo.CurrentCulture, out var a) ? a : 0,
                    DateTime.Now, f.Current("Group")).ToString("0.##")) },
            new DetailField("Setting", "Loyalty Setting Used", store.ActiveLoyaltySetting(DateTime.Now, groups.FirstOrDefault() ?? "")?.Text("Name") ?? "None") { ReadOnly = true })],
            readOnly: false, acceptText: "Close") { Owner = v.Owner };
        form.ShowDialog();
    }

    // ================= Appointments, Dining Tables, CR Sessions =================

    /// <summary>Add / Edit / View Appointment: title, customer, employee, date, start and end time, note.</summary>
    public static SetUpRecord? Appointment(TablePageView v, SetUpRecord record, bool readOnly)
    {
        var store = v.Store;
        var start = record.Date("StartDateTime") ?? DateTime.Today.AddDays(1).AddHours(10);
        var end = record.Date("EndDateTime") ?? start.AddMinutes(30);
        var verb = readOnly ? "View" : record.Raw("AppointmentTitle") is null ? "Add" : "Edit";
        var form = new DetailFormWindow($"{verb} Appointment", [new DetailSection(null, 0,
            new DetailField("No", "Appointment Number", record.Text("AppointmentNumber")) { ReadOnly = true },
            new DetailField("Title", "Appointment Title", record.Text("AppointmentTitle")) { Required = true },
            new DetailField("Customer", "Customer", record.Text("CustomerName"), DetailKind.Combo) { Options = store.Customers.Select(c => c.Name).ToList(), Required = true },
            new DetailField("Employee", "Employee", record.Text("Employee"), DetailKind.Combo) { Options = store.EmployeeNames },
            new DetailField("Date", "Date", DetailField.DateText(start.Date), DetailKind.Date) { Required = true },
            new DetailField("Start", "Start Time", start.ToString("hh:mm tt", CultureInfo.InvariantCulture)) { Required = true, ToolTip = "For example 10:30 AM" },
            new DetailField("End", "End Time", end.ToString("hh:mm tt", CultureInfo.InvariantCulture)) { Required = true },
            new DetailField("Note", "Note", record.Text("Note"), DetailKind.Multiline) { BoxWidth = 260 })],
            readOnly, validate: f =>
            {
                if (!TryTime(f.Text("Start"), out var s) || !TryTime(f.Text("End"), out var e)) return "Enter the times like 10:30 AM.";
                if (e <= s) return "End Time must be after Start Time.";
                if (!store.Customers.Any(c => c.Name.Equals(f.Text("Customer"), StringComparison.OrdinalIgnoreCase))) return $"{f.Text("Customer")} is not a customer.";
                var day = f["Date"].Date ?? DateTime.Today;
                var clash = store.HiddenTable(T.Appointments).FirstOrDefault(a => !ReferenceEquals(a, record) && a.Text("AppointmentNumber") != record.Text("AppointmentNumber")
                    && a.Text("Status") == "Scheduled" && f.Text("Employee").Length > 0 && a.Text("Employee") == f.Text("Employee")
                    && a.Date("StartDateTime") < day.Add(e) && a.Date("EndDateTime") > day.Add(s));
                return clash is null ? null : $"{f.Text("Employee")} already has appointment {clash.Text("AppointmentNumber")} at that time.";
            }) { Owner = v.Owner };
        if (form.ShowDialog() != true || readOnly) return null;
        TryTime(form.Text("Start"), out var st);
        TryTime(form.Text("End"), out var et);
        var date = form["Date"].Date ?? DateTime.Today;
        record["AppointmentTitle"] = form.Text("Title");
        record["CustomerName"] = store.Customers.First(c => c.Name.Equals(form.Text("Customer"), StringComparison.OrdinalIgnoreCase)).Name;
        record["Employee"] = form.Text("Employee");
        record["StartDateTime"] = date.Add(st);
        record["EndDateTime"] = date.Add(et);
        record["Duration"] = (et - st).ToString(@"hh\:mm");
        record["Note"] = form.Text("Note");
        if (record.Raw("Status") is null) record["Status"] = "Scheduled";
        if (record.Raw("BusinessLocation") is null) record["BusinessLocation"] = v.Location.ShopName;
        return record;
    }

    private static bool TryTime(string text, out TimeSpan time)
    {
        time = default;
        if (!DateTime.TryParseExact(text.Trim().ToUpperInvariant(), ["h:mm tt", "hh:mm tt", "H:mm", "HH:mm", "h tt"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            return false;
        time = t.TimeOfDay;
        return true;
    }

    /// <summary>Asks for a reason (Cancel Appointment, Mark No Show); null = cancelled.</summary>
    public static string? AskReason(Window owner, string title, string label)
    {
        var form = new DetailFormWindow(title, [new DetailSection(null, 0, new DetailField("Reason", label, "", DetailKind.Multiline) { Required = true, BoxWidth = 280 })],
            acceptText: "OK") { Owner = owner };
        return form.ShowDialog() == true ? form.Text("Reason") : null;
    }

    /// <summary>Reserve Table: customer, date and time.</summary>
    public static void ReserveTable(TablePageView v, SetUpRecord table)
    {
        if (table.Flag("IsOccupied")) { MessageWindow.ShowWarning(v.Owner, "Reserve Table", $"Table {table.Text("TableNumber")} is occupied now."); return; }
        var form = new DetailFormWindow("Reserve Table", [new DetailSection(null, 0,
            new DetailField("Table", "Table Number", table.Text("TableNumber")) { ReadOnly = true },
            new DetailField("Customer", "Customer", table.Text("CustomerName"), DetailKind.Combo) { Options = v.Store.Customers.Select(c => c.Name).ToList(), Required = true },
            new DetailField("Date", "Reservation Date", Today, DetailKind.Date) { Required = true },
            new DetailField("Time", "Reservation Time", "07:00 PM") { Required = true })],
            validate: f => TryTime(f.Text("Time"), out _) ? null : "Enter the time like 07:00 PM.", acceptText: "OK") { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        TryTime(form.Text("Time"), out var time);
        table["IsReserved"] = true;
        table["CustomerName"] = form.Text("Customer");
        table["ReservationDate"] = (form["Date"].Date ?? DateTime.Today).Add(time);
        v.Store.LogEvent("TABLE_RESERVE", "Reserve Table", $"Table {table.Text("TableNumber")} reserved for {form.Text("Customer")}.");
    }

    /// <summary>Start Session: cash register, employee, opening amount, whether it goes into the drawer, note.</summary>
    public static void StartSession(TablePageView v)
    {
        var store = v.Store;
        var registers = store.Locations.SelectMany(l => l.Registers).Select(r => r.Name).ToList();
        var form = new DetailFormWindow("Start Cash Register Session", [new DetailSection(null, 0,
            new DetailField("Register", "Cash Register", SetUpContextHolder.Context?.Register?.Name ?? registers.FirstOrDefault() ?? "", DetailKind.Combo) { Options = registers, Required = true },
            new DetailField("Employee", "Employee", store.EmployeeNames.FirstOrDefault() ?? "", DetailKind.Combo) { Options = store.EmployeeNames, Required = true },
            new DetailField("Opening", "Session Opening Amount", "0", DetailKind.Number),
            new DetailField("Add", "Add Session Opening Amount To Cash Register", bool.FalseString, DetailKind.Check),
            new DetailField("Note", "Note", "", DetailKind.Multiline) { BoxWidth = 260 })],
            validate: f =>
            {
                if (store.FindRegister(f.Text("Register")) is not { } r) return "Select a cash register.";
                if (store.OpenCrSession(r.Name) is not null) return $"{r.Name} already has an open session. End it first.";
                return f["Opening"].Number < 0 ? "Opening amount cannot be less than zero." : null;
            }, acceptText: "Start (F8)") { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        store.StartCrSession(store.FindRegister(form.Text("Register"))!, form.Text("Employee"), form["Opening"].Number, form.Checked("Add"), form.Text("Note"), DateTime.Now);
    }

    // ================= Labels, Make & Break =================

    /// <summary>Add Labels: one label number per piece of an item (serial numbers), numbered from a start number.</summary>
    public static void AddLabels(TablePageView v)
    {
        var store = v.Store;
        var items = store.Catalog.All().Select(p => p.Name).ToList();
        var form = new DetailFormWindow("Add Labels", [new DetailSection(null, 0,
            new DetailField("Item", "Item Name", items.FirstOrDefault() ?? "", DetailKind.Combo) { Options = items, Required = true },
            new DetailField("Warehouse", "Warehouse", store.Catalog.DefaultWarehouse, DetailKind.Combo) { Options = store.Warehouses.Select(w => w.Name).ToList() },
            new DetailField("Prefix", "Label Prefix", $"SN{DateTime.Today:yyMM}"),
            new DetailField("Start", "Starting Number", "1", DetailKind.Number),
            new DetailField("Count", "Number Of Labels", "1", DetailKind.Number) { Required = true })],
            validate: f =>
            {
                if (!items.Contains(f.Text("Item"))) return $"{f.Text("Item")} is not an item.";
                if (f["Count"].Number is < 1 or > 1000) return "Number Of Labels must be from 1 to 1000.";
                var used = store.HiddenTable(T.Labels).Select(l => l.Text("LabelNumber")).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var start = (int)f["Start"].Number;
                for (var i = 0; i < (int)f["Count"].Number; i++)
                    if (used.Contains($"{f.Text("Prefix")}{start + i:000}")) return $"Label number {f.Text("Prefix")}{start + i:000} is already used.";
                return null;
            }, acceptText: "OK") { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        var first = (int)form["Start"].Number;
        for (var i = 0; i < (int)form["Count"].Number; i++)
            store.AddRow(T.Labels, ("LabelNumber", $"{form.Text("Prefix")}{first + i:000}"), ("ItemName", form.Text("Item")), ("Warehouse", form.Text("Warehouse")),
                ("LabelStatus", "In Stock"), ("LabelCreationDate", DateTime.Now), ("IsCreatedManually", true), ("IsCreatedAtTheTimeOfInvoice", false));
        store.LogEvent("LABEL_ADD", "Add Labels", $"{(int)form["Count"].Number} label(s) added for {form.Text("Item")}.");
    }

    /// <summary>Find Missing Label Numbers: gaps in each prefix's number series.</summary>
    public static void MissingLabels(TablePageView v)
    {
        var missing = new List<string>();
        foreach (var group in v.Store.HiddenTable(T.Labels).Select(l => l.Text("LabelNumber"))
                     .Select(n => (Prefix: n.TrimEnd("0123456789".ToCharArray()), Text: n))
                     .Where(x => x.Prefix.Length < x.Text.Length).GroupBy(x => x.Prefix))
        {
            var numbers = group.Select(x => int.TryParse(x.Text[x.Prefix.Length..], out var n) ? n : -1).Where(n => n >= 0).OrderBy(n => n).ToList();
            var width = group.Max(x => x.Text.Length - x.Prefix.Length);
            for (var n = numbers.First() + 1; n < numbers.Last(); n++)
                if (!numbers.Contains(n)) missing.Add(group.Key + n.ToString(new string('0', width)));
        }
        MessageWindow.ShowInfo(v.Owner, "Find Missing Label Numbers",
            missing.Count == 0 ? "No label number is missing." : $"Missing label numbers ({missing.Count}): {string.Join(", ", missing.Take(50))}{(missing.Count > 50 ? " ..." : "")}");
    }

    /// <summary>Manual Make: makes a quantity of an item and adds it to stock.</summary>
    public static void ManualMake(TablePageView v)
    {
        var store = v.Store;
        var products = store.Catalog.All().ToList();
        var bom = products.Where(p => p.Flags.HasFlag(ItemFlags.HasBom)).Select(p => p.Name).ToList();
        var names = bom.Count > 0 ? bom : products.Select(p => p.Name).ToList();
        var form = new DetailFormWindow("Manual Make", [new DetailSection(null, 0,
            new DetailField("Item", "Item To Make", names.FirstOrDefault() ?? "", DetailKind.Combo) { Options = names, Required = true },
            new DetailField("Quantity", "Quantity", "1", DetailKind.Number) { Required = true },
            new DetailField("Warehouse", "Warehouse", store.Catalog.DefaultWarehouse, DetailKind.Combo) { Options = store.Warehouses.Select(w => w.Name).ToList() },
            new DetailField("MadeBy", "Made By", store.EmployeeNames.FirstOrDefault() ?? "", DetailKind.Combo) { Options = store.EmployeeNames },
            new DetailField("Note", "Note", "", DetailKind.Multiline) { BoxWidth = 260 })],
            validate: f =>
            {
                if (products.All(p => p.Name != f.Text("Item"))) return $"{f.Text("Item")} is not an item.";
                return f["Quantity"].Number <= 0 ? "Quantity must be more than zero." : null;
            }, acceptText: "Make (F8)") { Owner = v.Owner };
        if (form.ShowDialog() != true) return;
        var item = products.First(p => p.Name == form.Text("Item"));
        store.RecordMakeBreak("Make", item, form["Quantity"].Number, form.Text("Warehouse"), form.Text("MadeBy"), form.Text("Note"), DateTime.Now);
    }
}

/// <summary>An item a document line can take (catalog item, customer item...).</summary>
public sealed record DocItem(string Code, string Name, string Barcode, decimal Price);

/// <summary>A header field of <see cref="DocumentWindow"/>.</summary>
public sealed record DocField(string Key, string Label, DetailKind Kind = DetailKind.Text, IReadOnlyList<string>? Options = null, bool Required = false, bool ReadOnly = false);

/// <summary>A line column of <see cref="DocumentWindow"/>: a <see cref="DocLine"/> property.</summary>
public sealed record DocColumn(string Header, string Property, double Width, bool Edit = false, string? Format = null);

/// <summary>Everything a <see cref="DocumentWindow"/> shows for one kind of document.</summary>
public sealed class DocSpec
{
    public required string Singular { get; init; }
    public List<DocField> Fields { get; } = [];
    public List<DocColumn> Columns { get; } = [];
    /// <summary>Items the entry boxes find; null = the catalog at sales price.</summary>
    public Func<StoreData, SetUpRecord, IEnumerable<DocItem>>? Items { get; init; }
    public bool ShowTotal { get; init; } = true;
    /// <summary>Why the document cannot be saved, or null.</summary>
    public Func<SetUpRecord, IReadOnlyList<DocLine>, string?>? Validate { get; init; }
    /// <summary>Totals and other values worked out on save.</summary>
    public Action<SetUpRecord, IReadOnlyList<DocLine>>? OnSave { get; init; }
}

/// <summary>
/// One header + item lines window shared by Packages, Exchange Items, Customer Receipts, Make Plans and Wish Lists
/// (layout inferred, no HDPOS screenshot; it follows New General PO 0153): header fields in two columns, the Barcode /
/// Item Name entry with "...", the item grid with a Remove Selected Item tile, the total and Save (F8) / Cancel.
/// Lines are kept on the record as "Lines" (a list of <see cref="DocLine"/>).
/// </summary>
public sealed class DocumentWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly SetUpRecord _record;
    private readonly DocSpec _spec;
    private readonly bool _readOnly;
    private readonly ObservableCollection<DocLine> _lines;
    private readonly Dictionary<string, FrameworkElement> _inputs = [];
    private readonly TextBox _barcode, _itemName;
    private readonly TextBlock _total = new() { VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 8, 0) };
    private readonly DataGrid _grid;

    public static SetUpRecord? Show(TablePageView page, SetUpRecord record, bool readOnly, DocSpec spec)
    {
        var w = new DocumentWindow(page.Store, record, readOnly, spec) { Owner = page.Owner };
        return w.ShowDialog() == true ? record : null;
    }

    private DocumentWindow(StoreData store, SetUpRecord record, bool readOnly, DocSpec spec)
    {
        _store = store; _record = record; _spec = spec; _readOnly = readOnly;
        var isNew = record.Raw("Lines") is null;
        Title = $"{(readOnly ? "View" : isNew ? "Add" : "Edit")} {spec.Singular}";
        Width = 860; Height = 600; SizeToContent = SizeToContent.Manual; ResizeMode = ResizeMode.CanResize; FontSize = 11;
        // Copies, so Cancel leaves the saved lines as they were (SetUpRecord.Clone is shallow).
        _lines = new ObservableCollection<DocLine>((record.Raw("Lines") as IEnumerable<DocLine> ?? []).Select(l => l.Copy()));

        var header = new Grid { Margin = new Thickness(8, 6, 8, 4) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var cols = new[] { new StackPanel(), new StackPanel() };
        for (var i = 0; i < spec.Fields.Count; i++)
        {
            var f = spec.Fields[i];
            var input = Input(f, record, readOnly);
            _inputs[f.Key] = input;
            cols[i % 2].Children.Add(FormBits.Line(FormBits.Label(f.Label + (f.Required ? " * :" : " :"), 140), input));
        }
        Grid.SetColumn(cols[1], 1);
        header.Children.Add(cols[0]);
        header.Children.Add(cols[1]);

        _barcode = FormBits.Box(200);
        _itemName = FormBits.Box(220);
        _barcode.IsEnabled = _itemName.IsEnabled = !readOnly;
        _barcode.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) AddItem(Items().FirstOrDefault(p => p.Barcode.Length > 0 && p.Barcode == _barcode.Text.Trim())); };
        _itemName.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) PickItem(); };
        var dots = FormBits.Dots((_, _) => PickItem());
        dots.IsEnabled = !readOnly;
        var remove = FormBits.Tile("gr_remove_item", "Remove Selected Item", (_, _) => { if (_grid?.SelectedItem is DocLine l) { _lines.Remove(l); Renumber(); } });
        remove.IsEnabled = !readOnly;
        var entry = FormBits.Line(FormBits.Label("Barcode :", 70), _barcode, FormBits.Label("Item Name :", 80), _itemName, dots, new Border { Width = 12 }, remove);
        entry.Margin = new Thickness(8, 2, 8, 4);

        _grid = new DataGrid
        {
            AutoGenerateColumns = false, ItemsSource = _lines, CanUserAddRows = false, IsReadOnly = readOnly, Margin = new Thickness(8, 0, 8, 0),
            HeadersVisibility = DataGridHeadersVisibility.Column, MinHeight = 160,
        };
        _grid.SetResourceReference(StyleProperty, "HdListGrid");
        _grid.Columns.Add(new DataGridTextColumn { Header = "S No.", Width = 45, IsReadOnly = true, Binding = new Binding(nameof(DocLine.SNo)) });
        foreach (var c in spec.Columns)
            _grid.Columns.Add(new DataGridTextColumn
            {
                Header = c.Header, Width = c.Width, IsReadOnly = !c.Edit,
                Binding = new Binding(c.Property) { StringFormat = c.Format, UpdateSourceTrigger = UpdateSourceTrigger.LostFocus, TargetNullValue = "" },
            });
        _grid.CellEditEnding += (_, _) => Dispatcher.BeginInvoke(new Action(() => { _grid.Items.Refresh(); UpdateTotal(); }));

        var buttons = FormBits.Line(
            FormBits.Green("Save (F8)", 70, Accept_Click),
            FormBits.Green(readOnly ? "Close" : "Cancel", 70, (_, _) => { }, cancel: true));
        ((Button)buttons.Children[0]).IsEnabled = !readOnly;
        var bottom = new DockPanel { Margin = new Thickness(8) };
        DockPanel.SetDock(buttons, Dock.Right);
        bottom.Children.Add(buttons);
        if (spec.ShowTotal) bottom.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { _total } });

        var top = new StackPanel();
        top.Children.Add(header);
        top.Children.Add(new Separator());
        top.Children.Add(entry);
        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        DockPanel.SetDock(bottom, Dock.Bottom);
        root.Children.Add(top);
        root.Children.Add(bottom);
        root.Children.Add(_grid);
        Content = root;
        Renumber();
        Loaded += (_, _) => { if (!readOnly) (_inputs.Values.FirstOrDefault(i => i.IsEnabled) ?? _barcode).Focus(); };
    }

    private static FrameworkElement Input(DocField f, SetUpRecord record, bool readOnly)
    {
        switch (f.Kind)
        {
            case DetailKind.Date:
                var date = new DatePicker { Width = 130, SelectedDate = record.Date(f.Key) ?? DateTime.Today, IsEnabled = !readOnly && !f.ReadOnly };
                date.SetResourceReference(StyleProperty, "HdDatePicker");
                return date;
            case DetailKind.Check:
                return new CheckBox { IsChecked = record.Flag(f.Key), IsEnabled = !readOnly && !f.ReadOnly, VerticalAlignment = VerticalAlignment.Center };
            case DetailKind.Combo:
                return new ComboBox { Width = 200, IsEditable = true, ItemsSource = f.Options ?? [], Text = record.Text(f.Key), IsEnabled = !readOnly && !f.ReadOnly };
            case DetailKind.Multiline:
                return new TextBox { Width = 220, Height = 34, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Text = record.Text(f.Key), IsReadOnly = readOnly || f.ReadOnly };
            case DetailKind.Number:
                return FormBits.Box(110, record.Raw(f.Key) is null ? "" : record.Number(f.Key).ToString("0.##"), readOnly || f.ReadOnly);
            default:
                return FormBits.Box(200, record.Text(f.Key), readOnly || f.ReadOnly);
        }
    }

    private object? ValueOf(DocField f) => _inputs[f.Key] switch
    {
        DatePicker d => (object?)(d.SelectedDate is { } day ? (_record.Date(f.Key) is { } old ? day.Add(old.TimeOfDay) : day.Add(DateTime.Now.TimeOfDay)) : null),
        CheckBox c => c.IsChecked == true,
        ComboBox c => c.Text.Trim(),
        TextBox t when f.Kind == DetailKind.Number => TryParseAmount(t.Text, out var n) ? n : 0m,
        TextBox t => t.Text.Trim(),
        _ => null,
    };

    private IEnumerable<DocItem> Items() =>
        _spec.Items?.Invoke(_store, CurrentRecord()) ?? _store.Catalog.All().Select(p => new DocItem(p.Code, p.Name, p.Barcode, p.Price));

    /// <summary>The record with the header as typed so far (Customer Receipts lists the chosen customer's items).</summary>
    private SetUpRecord CurrentRecord()
    {
        var draft = _record.Clone();
        foreach (var f in _spec.Fields.Where(f => !f.ReadOnly)) draft[f.Key] = ValueOf(f);
        return draft;
    }

    private void PickItem()
    {
        var text = _itemName.Text.Trim();
        var items = Items().Where(p => text.Length == 0 || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase) || p.Code.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        if (items.Count == 1) { AddItem(items[0]); return; }
        var picker = new PickerWindow("Select Item",
            [new ReportColumn("Code", "Code", 80), new ReportColumn("Item Name", "Name", 240), new ReportColumn("Barcode", "Barcode", 110), new ReportColumn("Price", "Price", 80, true, "N2")],
            items, o => ((DocItem)o).Name, null, emptySelectionMessage: "Please select an item.") { Owner = this };
        if (picker.ShowDialog() != true) return;
        AddItem(items.FirstOrDefault(p => p.Name == picker.SelectedName));
    }

    private void AddItem(DocItem? item)
    {
        if (item is null) { MessageWindow.ShowWarning(this, "Error", "No item matches what you entered."); return; }
        if (_lines.FirstOrDefault(l => l.ItemCode == item.Code && item.Code.Length > 0) is { } existing) existing.Quantity++;
        else _lines.Add(new DocLine { ItemCode = item.Code, ItemName = item.Name, Barcode = item.Barcode, UnitPrice = item.Price, AddedOn = DateTime.Today });
        Renumber();
        _barcode.Clear(); _itemName.Clear();
        _barcode.Focus();
    }

    private void Renumber()
    {
        for (var i = 0; i < _lines.Count; i++) _lines[i].SNo = i + 1;
        _grid.Items.Refresh();
        UpdateTotal();
    }

    private void UpdateTotal() => _total.Text = $"Total Items : {_lines.Count}     Total Quantity : {_lines.Sum(l => l.TotalQuantity):0.###}     Total Amount : {_lines.Sum(l => l.Total):N2}";

    protected override void Accept()
    {
        if (_readOnly) return;
        _grid.CommitEdit(DataGridEditingUnit.Row, true);
        foreach (var f in _spec.Fields.Where(f => f.Required && !f.ReadOnly))
            if (ValueOf(f) is string s && s.Length == 0) { MessageWindow.ShowWarning(this, "Error", $"Please enter {f.Label}."); return; }
        if (_lines.Count == 0) { MessageWindow.ShowWarning(this, "Error", "Please add at least one item."); return; }
        if (_lines.Any(l => l.Quantity <= 0)) { MessageWindow.ShowWarning(this, "Error", "Quantity must be more than zero on every line."); return; }
        var draft = CurrentRecord();
        if (_spec.Validate?.Invoke(draft, _lines) is { } error) { MessageWindow.ShowWarning(this, "Error", error); return; }
        foreach (var f in _spec.Fields.Where(f => !f.ReadOnly)) _record[f.Key] = ValueOf(f);
        _record["Lines"] = _lines.ToList();
        _spec.OnSave?.Invoke(_record, _lines.ToList());
        DialogResult = true;
    }
}

/// <summary>
/// Add New Loyalty Settings (vendor tutorial "How to add Loyalty Points Settings"; layout inferred, no HDPOS screenshot):
/// Loyalty Setting Name, Is Default, Is Active, Start Date, End Date, Referral Points, the Loyalty Points Invoice Range
/// grid (Invoice Amount Exceeding, Conversion Factor) and the Loyalty Point Flat Range grid (Invoice Amount, Flat Points),
/// plus the customer groups and preference weightage of the reference table; Save.
/// </summary>
public sealed class LoyaltySettingWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly SetUpRecord _record;
    private readonly bool _readOnly;
    private readonly TextBox _name, _referral, _weightage, _groups;
    private readonly CheckBox _default, _active, _useGroups, _addition;
    private readonly DatePicker _start, _end;
    private readonly ObservableCollection<RangeRow> _invoice, _flat;
    private readonly DataGrid _invoiceGrid, _flatGrid;

    public sealed class RangeRow
    {
        public decimal Amount { get; set; }
        public decimal Value { get; set; }
    }

    public LoyaltySettingWindow(StoreData store, SetUpRecord record, bool readOnly)
    {
        _store = store; _record = record; _readOnly = readOnly;
        Title = readOnly ? "View Loyalty Settings" : record.Raw("Name") is null ? "Add New Loyalty Settings" : "Edit Loyalty Settings";
        Width = 620; Height = 560; SizeToContent = SizeToContent.Manual; FontSize = 11;
        _name = FormBits.Box(220, record.Text("Name"), readOnly);
        _default = new CheckBox { Content = "Is Default", IsChecked = record.Flag("IsDefault"), IsEnabled = !readOnly, Margin = new Thickness(0, 0, 12, 0) };
        _active = new CheckBox { Content = "Is Active", IsChecked = record.Raw("IsActive") is null || record.Flag("IsActive"), IsEnabled = !readOnly };
        _start = new DatePicker { Width = 130, SelectedDate = record.Date("StartDate") ?? DateTime.Today, IsEnabled = !readOnly };
        _end = new DatePicker { Width = 130, SelectedDate = record.Date("EndDate") ?? DateTime.Today.AddYears(1), IsEnabled = !readOnly };
        _start.SetResourceReference(StyleProperty, "HdDatePicker");
        _end.SetResourceReference(StyleProperty, "HdDatePicker");
        _referral = FormBits.Box(80, record.Number("ReferalPoints").ToString("0.##"), readOnly);
        _weightage = FormBits.Box(80, record.Number("PreferenceWeightage").ToString("0.##"), readOnly);
        _useGroups = new CheckBox { Content = "Only For Customer Groups :", IsChecked = record.Flag("IsUseCustomerGroup"), IsEnabled = !readOnly, VerticalAlignment = VerticalAlignment.Center };
        _groups = FormBits.Box(220, string.Join(", ", StoreData.GroupsOf(record)), readOnly);
        _groups.ToolTip = "Customer group names, separated by commas: " + string.Join(", ", store.CustomerGroups.Select(g => g.Name));
        _addition = new CheckBox { Content = "Applied In Addition To Other Loyalty", IsChecked = record.Flag("IsAppliedInAdditionToOtherLoyalty"), IsEnabled = !readOnly };

        _invoice = new(StoreData.InvoiceRangesOf(record).Select(r => new RangeRow { Amount = r.Minimum, Value = r.Factor }));
        _flat = new(StoreData.FlatRangesOf(record).Select(r => new RangeRow { Amount = r.Minimum, Value = r.Points }));
        _invoiceGrid = RangeGrid(_invoice, "Invoice Amount Exceeding", "Conversion Factor", "0.####");
        _flatGrid = RangeGrid(_flat, "Invoice Amount", "Flat Points", "0.##");

        var form = new StackPanel { Margin = new Thickness(10, 8, 10, 4) };
        form.Children.Add(FormBits.Line(FormBits.Label("Loyalty Setting Name * :", 150), _name));
        form.Children.Add(FormBits.Line(FormBits.Label("", 150), _default, _active));
        form.Children.Add(FormBits.Line(FormBits.Label("Start Date :", 150), _start, FormBits.Label("End Date :", 80), _end));
        form.Children.Add(FormBits.Line(FormBits.Label("Referral Points :", 150), _referral, FormBits.Label("Preference Weightage :", 140), _weightage));
        form.Children.Add(FormBits.Line(FormBits.Label("", 150), _useGroups, _groups));
        form.Children.Add(FormBits.Line(FormBits.Label("", 150), _addition));
        form.Children.Add(RangeBlock("Loyalty Points Invoice Range", _invoiceGrid, _invoice));
        form.Children.Add(RangeBlock("Loyalty Point Flat Range", _flatGrid, _flat));

        var buttons = FormBits.Line(FormBits.Green("Save (F8)", 70, Accept_Click), FormBits.Green(readOnly ? "Close" : "Cancel", 70, (_, _) => { }, cancel: true));
        ((Button)buttons.Children[0]).IsEnabled = !readOnly;
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.Margin = new Thickness(8);
        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(new ScrollViewer { Content = form, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = root;
        Loaded += (_, _) => _name.Focus();
    }

    private DataGrid RangeGrid(ObservableCollection<RangeRow> rows, string amountHeader, string valueHeader, string valueFormat)
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false, ItemsSource = rows, CanUserAddRows = false, IsReadOnly = _readOnly, Height = 110,
            HeadersVisibility = DataGridHeadersVisibility.Column, Width = 420, HorizontalAlignment = HorizontalAlignment.Left,
        };
        grid.SetResourceReference(StyleProperty, "HdListGrid");
        grid.Columns.Add(new DataGridTextColumn { Header = amountHeader, Width = 200, Binding = new Binding(nameof(RangeRow.Amount)) { StringFormat = "N2" } });
        grid.Columns.Add(new DataGridTextColumn { Header = valueHeader, Width = 200, Binding = new Binding(nameof(RangeRow.Value)) { StringFormat = valueFormat } });
        return grid;
    }

    private UIElement RangeBlock(string title, DataGrid grid, ObservableCollection<RangeRow> rows)
    {
        var add = FormBits.Green("Add Row", 60, (_, _) => { rows.Add(new RangeRow()); grid.SelectedIndex = rows.Count - 1; });
        var remove = FormBits.Green("Remove Row", 70, (_, _) => { if (grid.SelectedItem is RangeRow r) rows.Remove(r); });
        add.IsEnabled = remove.IsEnabled = !_readOnly;
        var block = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
        block.Children.Add(FormBits.Line(new TextBlock { Text = title, FontWeight = FontWeights.Bold, Width = 220, VerticalAlignment = VerticalAlignment.Center }, add, remove));
        block.Children.Add(grid);
        return block;
    }

    protected override void Accept()
    {
        if (_readOnly) return;
        _invoiceGrid.CommitEdit(DataGridEditingUnit.Row, true);
        _flatGrid.CommitEdit(DataGridEditingUnit.Row, true);
        var name = _name.Text.Trim();
        if (name.Length == 0) { MessageWindow.ShowWarning(this, "Error", "Please enter the loyalty setting name."); return; }
        var table = _store.HiddenTable(StoreData.HiddenTables.LoyaltySettings);
        if (table.Any(s => s.Text("Name").Equals(name, StringComparison.OrdinalIgnoreCase) && s.Text("Name") != _record.Text("Name")))
        { MessageWindow.ShowWarning(this, "Error", $"A loyalty setting named {name} already exists."); return; }
        if (_end.SelectedDate < _start.SelectedDate) { MessageWindow.ShowWarning(this, "Error", "End Date cannot be before Start Date."); return; }
        if (_invoice.Count == 0 && _flat.Count == 0) { MessageWindow.ShowWarning(this, "Error", "Add at least one invoice range or flat range."); return; }
        if (_invoice.Any(r => r.Amount < 0 || r.Value <= 0) || _flat.Any(r => r.Amount < 0 || r.Value <= 0))
        { MessageWindow.ShowWarning(this, "Error", "Each range needs an amount of zero or more and a conversion factor or points above zero."); return; }
        if (_invoice.GroupBy(r => r.Amount).Any(g => g.Count() > 1) || _flat.GroupBy(r => r.Amount).Any(g => g.Count() > 1))
        { MessageWindow.ShowWarning(this, "Error", "Two ranges have the same invoice amount."); return; }
        var groups = _groups.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        if (_useGroups.IsChecked == true)
        {
            if (groups.Count == 0) { MessageWindow.ShowWarning(this, "Error", "Enter at least one customer group."); return; }
            var unknown = groups.FirstOrDefault(g => !_store.CustomerGroups.Any(c => c.Name.Equals(g, StringComparison.OrdinalIgnoreCase)));
            if (unknown is not null) { MessageWindow.ShowWarning(this, "Error", $"{unknown} is not a customer group."); return; }
        }
        if (!TryParseAmount(_referral.Text.Length == 0 ? "0" : _referral.Text, out var referral) || !TryParseAmount(_weightage.Text.Length == 0 ? "0" : _weightage.Text, out var weightage))
        { MessageWindow.ShowWarning(this, "Error", "Referral Points and Preference Weightage must be numbers."); return; }

        // Only one default setting: making this one the default takes it off the others.
        if (_default.IsChecked == true)
            foreach (var other in table.Where(s => s.Text("Name") != _record.Text("Name"))) other["IsDefault"] = false;
        _record["Name"] = name;
        _record["IsDefault"] = _default.IsChecked == true;
        _record["IsActive"] = _active.IsChecked == true;
        _record["StartDate"] = _start.SelectedDate ?? DateTime.Today;
        _record["EndDate"] = (_end.SelectedDate ?? DateTime.Today.AddYears(1)).AddDays(1).AddSeconds(-1);
        _record["ReferalPoints"] = referral;
        _record["PreferenceWeightage"] = weightage;
        _record["IsUseCustomerGroup"] = _useGroups.IsChecked == true;
        _record["CustomerGroups"] = string.Join(", ", groups);
        _record["IsAppliedInAdditionToOtherLoyalty"] = _addition.IsChecked == true;
        _record["InvoiceRanges"] = _invoice.OrderBy(r => r.Amount).Select(r => (r.Amount, r.Value)).ToList();
        _record["FlatRanges"] = _flat.OrderBy(r => r.Amount).Select(r => (r.Amount, r.Value)).ToList();
        DialogResult = true;
    }
}
