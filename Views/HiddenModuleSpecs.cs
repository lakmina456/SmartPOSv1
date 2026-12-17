using SmartPOSv1.Models;
using SmartPOSv1.Services;
using T = SmartPOSv1.Services.StoreData.HiddenTables;

namespace SmartPOSv1.Views;

/// <summary>
/// The 20 Set-Up functions the reference hides by default (06_SetUp_Hub/0052, report line 71): Packages, Exchange Items,
/// Finance Agencies, Penalties, Coupons, Appointments, Dining Tables, Customer Receipts, Make Plans, Customer Items,
/// Data Movement, Gift Cards, Make &amp; Break, Loyalty Points, Notes, Labels, CR Sessions, Wish Lists, Transfer Data and
/// Round Offs. The HDPOS reference has no screenshot of any of them, so every page is a list page on the shared
/// <see cref="TablePageView"/> frame (same tool strip, fonts, colours and sizes as the other Set-Up managers) with the
/// fields of the reference database (database_schema.xlsx) and, for gift cards and loyalty, the vendor tutorials:
/// layout inferred, no HDPOS screenshot. Icons are the app's own drawings already in Assets/Toolbar.
/// </summary>
public static class HiddenModuleSpecs
{
    private const string D = "dd/MM/yyyy";
    private const string DT = "dd/MM/yyyy hh:mm tt";

    public static TablePageSpec? Get(string id, StoreData store) => id switch
    {
        "gift_cards" => GiftCards(),
        "coupons" => Coupons(store),
        "loyalty_points" => LoyaltyPoints(),
        "round_offs" => RoundOffs(store),
        "packages" => Packages(),
        "exchange_items" => ExchangeItems(store),
        "finance_agencies" => FinanceAgencies(),
        "penalties" => Penalties(store),
        "appointments" => Appointments(store),
        "dining_tables" => DiningTables(store),
        "customer_receipts" => CustomerReceipts(store),
        "make_plans" => MakePlans(store),
        "customer_items" => CustomerItems(store),
        "data_movement" => DataMovement(),
        "make_break" => MakeBreak(),
        "notes" => Notes(),
        "labels" => Labels(store),
        "cr_sessions" => CrSessions(),
        "wish_lists" => WishLists(store),
        "transfer_data" => TransferData(),
        _ => null,
    };

    private static List<string> CustomerNames(StoreData s) => s.Customers.Select(c => c.Name).ToList();
    private static List<string> WarehouseNames(StoreData s) => s.Warehouses.Select(w => w.Name).ToList();
    private static List<string> LocationNames(StoreData s) => s.Locations.Select(l => l.ShopName).ToList();
    private static bool IsCustomer(StoreData s, string name) => s.Customers.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    private static StoreData Store => SetUpContextHolder.Store!;

    private static TablePageSpec Sourced(string table, string title, string singular) =>
        new(table, title, singular) { Source = st => WithIds(st.HiddenTable(table)) };

    /// <summary>
    /// A row's hidden id. Validate only sees a copy of the row being edited, so a "name already used" check needs the id
    /// to leave the row itself out (copies keep the id; a new row gets one on its first check and keeps it when saved).
    /// </summary>
    private static string Id(SetUpRecord r)
    {
        if (r.Raw("RowId") is string id) return id;
        id = Guid.NewGuid().ToString("N");
        r["RowId"] = id;
        return id;
    }

    private static List<SetUpRecord> WithIds(List<SetUpRecord> rows)
    {
        foreach (var r in rows) Id(r);
        return rows;
    }

    /// <summary>Whether another row of the table matches the draft (same name, same table number...).</summary>
    private static bool Duplicate(string table, SetUpRecord draft, Func<SetUpRecord, bool> same) =>
        Store.HiddenTable(table).Any(o => Id(o) != Id(draft) && same(o));

    private static void SetStatus(TablePageView v, SetUpRecord r, string key, string value, string what)
    {
        r[key] = value;
        v.Store.LogEvent("RECORD_EDIT", $"{what} {v.Spec.Singular}", $"{v.Spec.Singular} {r.Text(v.Spec.Columns.First(c => c.InList).Key)} {what.ToLowerInvariant()} in Set-Up > {v.Spec.Title}.");
    }

    // ================= Gift Cards =================

    private static TablePageSpec GiftCards()
    {
        var s = new TablePageSpec(T.GiftCards, "Gift Cards", "Gift Card") { Source = st => st.GiftCardRows() };
        s.Tile("im_add", "Issue Gift Card (Insert)", TileAction.Add).Tile("sim_view", "View Gift Card (Enter)", TileAction.View, true)
            .Tile("sim_delete", "Delete Gift Card (Delete)", TileAction.Delete, true)
            .Gap()
            .Tile("ts_gift_card", "Recharge Gift Card", run: HiddenModuleForms.RechargeGiftCard)
            .Tile("pk_disable", "Lock / Unlock Gift Card", needsRow: true, run: (v, r) =>
            {
                var locked = r!.Flag("IsLocked");
                if (!MessageWindow.Confirm(v.Owner, "Gift Cards", $"{(locked ? "Unlock" : "Lock")} gift card {r.Text("GiftCardNumber")}?")) return;
                v.Store.SetGiftCardLocked(r, !locked, DateTime.Now);
            })
            .Tile("cu_ledger", "Gift Card Transactions", needsRow: true, run: (v, r) => HiddenModuleForms.GiftCardTransactions(v, r!))
            .Tile("sim_print", "Print Gift Card", needsRow: true);
        s.Col("Gift Card Number", "GiftCardNumber", 130).Col("Item Name", "ItemName", 150)
            .Col("Gift Card Amount", "GiftCardAmount", 110, CellKind.Number, "N2").Col("Gift Card Balance", "GiftCardBalance", 110, CellKind.Number, "N2")
            .Col("Issue Date", "GiftCardIssueDate", 130, format: DT).Col("Expiry Date", "GiftCardExpiryDate", 90, format: D)
            .Col("Status", "StatusText", 80).Col("Is Locked", "IsLocked", 70, CellKind.Center)
            .Col("Business Location", "BusinessLocation", 150).Col("Invoice Number", "InvoiceIdNumber", 110);
        s.Radio("All", null, on: true).Radio("Active", r => r.Text("StatusText") == "Active").Radio("Expired", r => r.Text("StatusText") == "Expired")
            .Radio("Locked", r => r.Flag("IsLocked")).Radio("Used Up", r => r.Text("StatusText") == "Used Up");
        s.DateRange = ("GiftCardIssueDate", "Show In Date Range");
        s.CustomForm = HiddenModuleForms.GiftCard;
        s.CannotDelete = r => r.Flag("IsDeletable") ? null
            : $"Gift card {r.Text("GiftCardNumber")} has been used or recharged, so it cannot be deleted. Lock it instead.";
        s.Caption = rows => $"Total Records : {rows.Count}     Total Balance : {rows.Sum(r => r.Number("GiftCardBalance")):N2}";
        s.Help = "Insert : Issue Gift Card\nEnter : View\nDelete : Delete\nCtrl+F : Search\nF3 : Next match";
        return s;
    }

    // ================= Coupons =================

    private static TablePageSpec Coupons(StoreData store)
    {
        var s = Sourced(T.Coupons, "Coupons", "Coupon");
        s.Std().Gap()
            .Tile("ts_apply_coupon", "Generate Coupons", run: (v, _) => HiddenModuleForms.GenerateCoupons(v))
            .Tile("im_sales_history", "Coupon Usage History", needsRow: true, run: (v, r) => HiddenModuleForms.CouponUsage(v, r!))
            .Tile("rp_activate", "Activate Coupon", needsRow: true, run: (v, r) => SetStatus(v, r!, "CouponStatus", "Active", "Activated"))
            .Tile("rp_deactivate", "Deactivate Coupon", needsRow: true, run: (v, r) => SetStatus(v, r!, "CouponStatus", "Inactive", "Deactivated"))
            .Tile("sim_print", "Print Coupon", needsRow: true);
        var offers = store.Table("offers").Select(o => o.Text("OfferName")).ToList();
        s.Col("Coupon Number", "CouponNumber", 110).Col("Coupon Name", "CouponName", 160, required: true).Col("Description", "Description", 200)
            .Col("Created On", "CouponCreationDate", 90, format: D, edit: DetailKind.Date)
            .Col("Status", "CouponStatus", 80, options: ["Active", "Inactive", "Used"], def: "Active")
            .Col("Allowed Use Count", "AllowedUseCount", 100, CellKind.Number, def: 1m)
            .Col("Used Count", "ActualUsedCount", 80, CellKind.Number, edit: null, def: 0m)
            .Col("Offer", "OfferName", 170, options: offers)
            .Col("For Customer", "CustomerName", 150, options: CustomerNames(store));
        s.AutoNumber = ("CouponNumber", _ => "CPN");
        s.OnNew = (_, r) => r["CouponCreationDate"] = DateTime.Today;
        s.Radio("All", null, on: true).Radio("Active", r => r.Text("CouponStatus") == "Active").Radio("Inactive", r => r.Text("CouponStatus") == "Inactive")
            .Radio("Used", r => r.Text("CouponStatus") == "Used");
        s.DateRange = ("CouponCreationDate", "Show In Date Range");
        s.Validate = r =>
        {
            if (r.Number("AllowedUseCount") < 0) return "Allowed Use Count cannot be less than zero (0 = no limit).";
            if (r.Text("CustomerName").Length > 0 && !IsCustomer(Store, r.Text("CustomerName"))) return $"{r.Text("CustomerName")} is not a customer.";
            return null;
        };
        s.CannotDelete = r => r.Number("ActualUsedCount") > 0 ? $"Coupon {r.Text("CouponNumber")} has been used, so it cannot be deleted. Deactivate it instead." : null;
        return s;
    }

    // ================= Loyalty Points =================

    private static TablePageSpec LoyaltyPoints()
    {
        var s = new TablePageSpec(T.LoyaltySettings, "Loyalty Points", "Loyalty Setting")
        {
            Source = st =>
            {
                foreach (var r in st.HiddenTable(T.LoyaltySettings))
                    r["RangeText"] = string.Join("; ", StoreData.InvoiceRangesOf(r).Select(x => $"over {x.Minimum:N0} x {x.Factor:0.####}")
                        .Concat(StoreData.FlatRangesOf(r).Select(x => $"from {x.Minimum:N0} +{x.Points:0.##}")));
                return st.HiddenTable(T.LoyaltySettings);
            },
        };
        s.Std().Gap()
            .Tile("cu_loyalty", "Set Loyalty Redemption Setting", run: (v, _) => HiddenModuleForms.LoyaltyRedemption(v))
            .Tile("cu_loyalty_check", "Check Loyalty Points", run: (v, _) => HiddenModuleForms.CheckLoyaltyPoints(v))
            .Tile("rp_activate", "Activate Loyalty Setting", needsRow: true, run: (v, r) => { r!["IsActive"] = true; })
            .Tile("rp_deactivate", "Deactivate Loyalty Setting", needsRow: true, run: (v, r) => { r!["IsActive"] = false; });
        s.Col("Loyalty Setting Name", "Name", 170).Col("Is Default", "IsDefault", 70, CellKind.Center).Col("Is Active", "IsActive", 70, CellKind.Center)
            .Col("Start Date", "StartDate", 90, format: D).Col("End Date", "EndDate", 90, format: D)
            .Col("Referral Points", "ReferalPoints", 90, CellKind.Number).Col("Preference Weightage", "PreferenceWeightage", 110, CellKind.Number)
            .Col("Customer Groups", "CustomerGroups", 130).Col("Ranges", "RangeText", 260);
        s.Radio("All", null, on: true).Radio("Active", r => r.Flag("IsActive")).Radio("Inactive", r => !r.Flag("IsActive"));
        s.CustomForm = HiddenModuleForms.LoyaltySetting;
        s.CannotDelete = r => r.Flag("IsDefault") ? $"{r.Text("Name")} is the default loyalty setting. Make another one the default first." : null;
        s.Caption = rows => Store.LoyaltyRedemption is { } red
            ? $"Total Records : {rows.Count}     {red.PointsForOneStoreCredit:0.##} points = 1 store credit, minimum {red.MinimumPointsToRedeem:0.##} points to redeem"
              + (red.PointsExpire ? $", points expire after {red.ExpireAfterDays} days" : "")
            : $"Total Records : {rows.Count}     Loyalty redemption setting is not done yet";
        return s;
    }

    // ================= Round Offs =================

    private static TablePageSpec RoundOffs(StoreData store)
    {
        var s = new TablePageSpec(T.RoundOffs, "Round Offs", "Round Off") { Source = st => st.RoundOffRows() };
        s.Std().Gap().Tile("gear", "Round Off Settings", run: (v, _) =>
            MessageWindow.ShowInfo(v.Owner, "Round Offs", $"Invoice round off is {v.Store.Settings.Get("inv.round_off", "0.01")} and document round off is "
                + $"{v.Store.Settings.Get("gen.doc_round_off", "0.01")}. Change them in Settings > Invoice and Settings > General."));
        var parties = CustomerNames(store).Concat(store.Suppliers.Select(x => x.Name)).Concat(store.EmployeeNames).Distinct().ToList();
        s.Col("Date", "Date", 130, format: DT, edit: DetailKind.Date, required: true)
            .Col("Amount", "Amount", 90, CellKind.Number, "N2", required: true)
            .Col("Narration", "NarrationText", 260, edit: DetailKind.Multiline)
            .Col("Party Type", "PartyType", 90, options: ["Customer", "Supplier", "Employee"])
            .Col("Party Name", "PartyName", 170, options: parties)
            .Col("Document Number", "DocumentNumber", 120)
            .Col("Source", "Source", 100, edit: null, def: "Manual");
        s.OnNew = (_, r) => r["Date"] = DateTime.Now;
        s.Radio("All", null, on: true).Radio("Manual", r => r.Text("Source") == "Manual").Radio("GRN", r => r.Text("Source") == "GRN")
            .Radio("Sales Return", r => r.Text("Source") == "Sales Return");
        s.DateRange = ("Date", "Show In Date Range");
        s.Validate = r => r.Text("Source") is { Length: > 0 } src && src != "Manual" ? $"This round off belongs to {src} {r.Text("DocumentNumber")}. Change it there."
            : r.Number("Amount") == 0 ? "Amount cannot be zero." : null;
        s.CannotDelete = r => r.Text("Source") == "Manual" ? null : $"This round off belongs to {r.Text("Source")} {r.Text("DocumentNumber")}. Change it there.";
        s.Caption = rows => $"Total Records : {rows.Count}     Total Round Off : {rows.Sum(r => r.Number("Amount")):N2}";
        return s;
    }

    // ================= Packages =================

    private static TablePageSpec Packages()
    {
        var s = Sourced(T.Packages, "Packages", "Package");
        s.Std().Gap()
            .Tile("rp_activate", "Activate Package", needsRow: true, run: (v, r) => { r!["IsActive"] = true; })
            .Tile("rp_deactivate", "Deactivate Package", needsRow: true, run: (v, r) => { r!["IsActive"] = false; })
            .Tile("ts_sell_package", "Sell Package")
            .Tile("ts_package_history", "Sold Packages", run: (v, _) => v.ShowListPublic("Sold Packages", "Sold Packages",
                [new ReportColumn("Package Number", "[PackageNumber]", 120), new ReportColumn("Package", "[PackageName]", 160), new ReportColumn("Customer", "[CustomerName]", 150),
                 new ReportColumn("Issued On", "[IssuedOn]", 120, Format: DT), new ReportColumn("Expiry Date", "[ExpiryDate]", 90, Format: D),
                 new ReportColumn("Grand Total", "[GrandTotal]", 90, true, "N2"), new ReportColumn("Status", "[Status]", 80)],
                v.Store.HiddenTable(T.SoldPackages).ToList()));
        s.Col("Package Search Code", "PackageSearchCode", 120).Col("Package Name", "Name", 200).Col("Sales Price", "SalesPrice", 100, CellKind.Number, "N2")
            .Col("Expire In Days", "ExpireInDays", 90, CellKind.Number).Col("Is Active", "IsActive", 70, CellKind.Center).Col("Items", "ItemCount", 60, CellKind.Number);
        s.Radio("All", null, on: true).Radio("Active", r => r.Flag("IsActive")).Radio("Inactive", r => !r.Flag("IsActive"));
        var doc = new DocSpec
        {
            Singular = "Package",
            Validate = (r, _) => Duplicate(T.Packages, r, p => p.Text("PackageSearchCode").Equals(r.Text("PackageSearchCode"), StringComparison.OrdinalIgnoreCase))
                ? $"Package search code {r.Text("PackageSearchCode")} is already used." : null,
            OnSave = (r, lines) => { r["ItemCount"] = (decimal)lines.Count; if (r.Number("SalesPrice") == 0) r["SalesPrice"] = lines.Sum(l => l.Total); },
        };
        doc.Fields.AddRange([new("PackageSearchCode", "Package Search Code", Required: true), new("Name", "Package Name", Required: true),
            new("SalesPrice", "Sales Price", DetailKind.Number), new("ExpireInDays", "Expire In Days", DetailKind.Number), new("IsActive", "Is Active", DetailKind.Check)]);
        doc.Columns.AddRange([new("Item Name", nameof(DocLine.ItemName), 200), new("Barcode", nameof(DocLine.Barcode), 100),
            new("Paid Qty", nameof(DocLine.Quantity), 70, true, "0.###"), new("Free Qty", nameof(DocLine.FreeQuantity), 70, true, "0.###"),
            new("Total Qty", nameof(DocLine.TotalQuantity), 70, Format: "0.###"), new("Sales Price", nameof(DocLine.UnitPrice), 80, true, "N2"),
            new("Discount %", nameof(DocLine.DiscountPercent), 70, true, "0.##"), new("Total Price", nameof(DocLine.Total), 90, Format: "N2"),
            new("Effective Unit Price", nameof(DocLine.EffectiveUnitPrice), 100, Format: "N2")]);
        s.OnNew = (_, r) => r["IsActive"] = true;
        s.CustomForm = (v, r, ro) => DocumentWindow.Show(v, r, ro, doc);
        return s;
    }

    // ================= Exchange Items =================

    private static TablePageSpec ExchangeItems(StoreData store)
    {
        var s = Sourced(T.ExchangeItems, "Exchange Items", "Exchange Item");
        s.Tile("im_add", "Add Exchange Item (Insert)", TileAction.Add).Tile("sim_view", "View Exchange Item (Enter)", TileAction.View, true)
            .Tile("sim_delete", "Delete Exchange Item (Delete)", TileAction.Delete, true).Gap().Tile("sim_print", "Print Exchange Item", needsRow: true);
        s.Col("Exchange Number", "ExchangePurchaseNumber", 120).Col("Date", "Date", 130, format: DT).Col("Customer", "CustomerName", 160)
            .Col("Total Amount", "TotalAmount", 100, CellKind.Number, "N2").Col("Pending Amount", "PendingAmount", 100, CellKind.Number, "N2")
            .Col("Payment Status", "PaymentStatus", 100).Col("Warehouse", "Warehouse", 130).Col("Business Location", "BusinessLocation", 150);
        s.AutoNumber = ("ExchangePurchaseNumber", st => $"{st.Locations[0].DocumentPrefix}-EX");
        s.OnNew = (v, r) => { r["Date"] = DateTime.Now; r["Warehouse"] = v.Store.Catalog.DefaultWarehouse; r["BusinessLocation"] = v.Location.ShopName; };
        s.Radio("All", null, on: true).Radio("Pending", r => r.Number("PendingAmount") > 0).Radio("Used", r => r.Number("PendingAmount") == 0);
        s.DateRange = ("Date", "Show In Date Range");
        s.CannotDelete = r => r.Number("PendingAmount") < r.Number("TotalAmount") ? $"Exchange {r.Text("ExchangePurchaseNumber")} has been used on a sale, so it cannot be deleted." : null;
        var doc = new DocSpec
        {
            Singular = "Exchange Item",
            Items = (st, _) => st.Catalog.All().Select(p => new DocItem(p.Code, p.Name, p.Barcode, p.Cost)),
            Validate = (r, lines) => !IsCustomer(Store, r.Text("CustomerName")) ? $"{r.Text("CustomerName")} is not a customer."
                : lines.Sum(l => l.Total) < r.Number("TotalAmount") - r.Number("PendingAmount")
                    ? $"The total cannot be less than the {r.Number("TotalAmount") - r.Number("PendingAmount"):N2} already used on sales." : null,
            OnSave = (r, lines) =>
            {
                var total = lines.Sum(l => l.Total);
                var used = r.Number("TotalAmount") - r.Number("PendingAmount");
                r["TotalAmount"] = total;
                r["PendingAmount"] = total - used;
                r["PaymentStatus"] = used == 0 ? "Pending" : total - used == 0 ? "Used" : "Partly Used";
            },
        };
        doc.Fields.AddRange([new("ExchangePurchaseNumber", "Exchange Number", ReadOnly: true), new("Date", "Date", DetailKind.Date),
            new("CustomerName", "Customer", DetailKind.Combo, CustomerNames(store), Required: true), new("Warehouse", "Warehouse", DetailKind.Combo, WarehouseNames(store)),
            new("BusinessLocation", "Business Location", DetailKind.Combo, LocationNames(store))]);
        doc.Columns.AddRange([new("Item Name", nameof(DocLine.ItemName), 220), new("Barcode", nameof(DocLine.Barcode), 110),
            new("Quantity", nameof(DocLine.Quantity), 70, true, "0.###"), new("Purchase Price", nameof(DocLine.UnitPrice), 90, true, "N2"),
            new("Batch Number", nameof(DocLine.BatchNumber), 100, true), new("Total", nameof(DocLine.Total), 90, Format: "N2")]);
        s.CustomForm = (v, r, ro) => DocumentWindow.Show(v, r, ro, doc);
        return s;
    }

    // ================= Finance Agencies, Penalties =================

    private static TablePageSpec FinanceAgencies()
    {
        var s = Sourced(T.FinanceAgencies, "Finance Agencies", "Finance Agency");
        s.Std();
        s.Col("Name", "Name", 180, required: true).Col("Created On", "AgencyCreationDate", 90, format: D, edit: DetailKind.Date)
            .Col("Credit Limit", "CreditLimit", 100, CellKind.Number, "N2").Col("Processing Fee %", "ProcessingFeePercent", 100, CellKind.Number)
            .Col("Consider Credit Limit", "IsConsiderCreditLimit", 110, CellKind.Center, edit: DetailKind.Check)
            .Col("Tax Number", "GSTNumber", 110).Col("E-Commerce Vendor", "IsECommereceVendor", 100, CellKind.Center, edit: DetailKind.Check)
            .Col("Address", "Address", 200, edit: DetailKind.Multiline).Col("Description", "Description", 200, edit: DetailKind.Multiline);
        s.OnNew = (_, r) => r["AgencyCreationDate"] = DateTime.Today;
        s.Validate = r =>
        {
            if (Duplicate(T.FinanceAgencies, r, a => a.Text("Name").Equals(r.Text("Name"), StringComparison.OrdinalIgnoreCase)))
                return $"A finance agency named {r.Text("Name")} already exists.";
            return r.Number("ProcessingFeePercent") is < 0 or > 100 ? "Processing Fee % must be from 0 to 100." : null;
        };
        return s;
    }

    private static TablePageSpec Penalties(StoreData store)
    {
        var s = Sourced(T.Penalties, "Penalties", "Penalty");
        s.Std().Gap().Tile("gr_calculator", "Check Penalty", needsRow: true, run: (v, r) =>
        {
            var groups = StoreData.GroupsOf(r!);
            var group = groups.FirstOrDefault() ?? "";
            var form = new DetailFormWindow("Check Penalty", [new DetailSection(null, 0,
                new DetailField("Pending", "Pending Amount", "10000", DetailKind.Number),
                new DetailField("Days", "Days Since Invoice", "75", DetailKind.Number),
                new DetailField("Penalty", "Penalty", "", DetailKind.Number) { ReadOnly = true, ButtonText = "Check",
                    ButtonAction = f => f.SetValue("Penalty", v.Store.PenaltyFor(group,
                        int.TryParse(f.Current("Days"), out var d) ? d : 0,
                        decimal.TryParse(f.Current("Pending"), out var p) ? p : 0).ToString("N2")) })], acceptText: "Close") { Owner = v.Owner };
            form.ShowDialog();
        });
        s.Col("Penalty Name", "PenaltyName", 180, required: true).Col("Payment Term Days", "PaymentTermDays", 110, CellKind.Number)
            .Col("Penalty Interest %", "PenaltyInterest", 110, CellKind.Number).Col("Interest Period", "InterestPeriod", 90, CellKind.Number, def: 1m)
            .Col("Period Segment", "InterestPeriodSegment", 100, options: ["Days", "Months", "Years"], def: "Months")
            .Col("Compound Interest", "IsCompoundInterest", 100, CellKind.Center, edit: DetailKind.Check)
            .Col("Customer Groups", "CustomerGroups", 160, options: store.CustomerGroups.Select(g => g.Name).ToList());
        s.Validate = r =>
        {
            if (r.Number("PenaltyInterest") is < 0 or > 100) return "Penalty Interest % must be from 0 to 100.";
            if (r.Number("InterestPeriod") < 1) return "Interest Period must be 1 or more.";
            var unknown = StoreData.GroupsOf(r).FirstOrDefault(g => !Store.CustomerGroups.Any(c => c.Name.Equals(g, StringComparison.OrdinalIgnoreCase)));
            return unknown is null ? null : $"{unknown} is not a customer group.";
        };
        return s;
    }

    // ================= Appointments, Dining Tables =================

    private static TablePageSpec Appointments(StoreData store)
    {
        var s = Sourced(T.Appointments, "Appointments", "Appointment");
        s.Std().Gap()
            .Tile("sim_delivered", "Mark Appointment Completed", needsRow: true, run: (v, r) =>
            {
                if (r!.Text("Status") != "Scheduled") { MessageWindow.ShowWarning(v.Owner, "Appointments", $"Appointment {r.Text("AppointmentNumber")} is {r.Text("Status").ToLowerInvariant()}."); return; }
                SetStatus(v, r, "Status", "Completed", "Completed");
            })
            .Tile("sim_not_delivered", "Mark No Show", needsRow: true, run: (v, r) =>
            {
                if (r!.Text("Status") != "Scheduled") { MessageWindow.ShowWarning(v.Owner, "Appointments", $"Appointment {r.Text("AppointmentNumber")} is {r.Text("Status").ToLowerInvariant()}."); return; }
                if (HiddenModuleForms.AskReason(v.Owner, "Mark No Show", "No Show Reason") is not { } reason) return;
                r["NoShowReason"] = reason;
                SetStatus(v, r, "Status", "No Show", "Marked No Show");
            })
            .Tile("sim_cancel", "Cancel Appointment", needsRow: true, run: (v, r) =>
            {
                if (r!.Text("Status") != "Scheduled") { MessageWindow.ShowWarning(v.Owner, "Appointments", $"Appointment {r.Text("AppointmentNumber")} is {r.Text("Status").ToLowerInvariant()}."); return; }
                if (HiddenModuleForms.AskReason(v.Owner, "Cancel Appointment", "Cancellation Reason") is not { } reason) return;
                r["CancellationReason"] = reason;
                SetStatus(v, r, "Status", "Cancelled", "Cancelled");
            });
        s.Col("Appointment Number", "AppointmentNumber", 120).Col("Title", "AppointmentTitle", 170).Col("Customer", "CustomerName", 150)
            .Col("Employee", "Employee", 130).Col("Start", "StartDateTime", 130, format: DT).Col("End", "EndDateTime", 130, format: DT)
            .Col("Duration", "Duration", 60, CellKind.Center).Col("Status", "Status", 80).Col("Note", "Note", 160);
        s.AutoNumber = ("AppointmentNumber", _ => "AP");
        s.Radio("All", null).Radio("Scheduled", r => r.Text("Status") == "Scheduled", on: true).Radio("Completed", r => r.Text("Status") == "Completed")
            .Radio("Cancelled", r => r.Text("Status") == "Cancelled").Radio("No Show", r => r.Text("Status") == "No Show");
        s.Check("Today Only", r => r.Date("StartDateTime")?.Date == DateTime.Today, row: 1);
        s.DateRange = ("StartDateTime", "Show In Date Range");
        s.CustomForm = HiddenModuleForms.Appointment;
        return s;
    }

    private static TablePageSpec DiningTables(StoreData store)
    {
        var s = Sourced(T.DiningTables, "Dining Tables", "Dining Table");
        s.Std().Gap()
            .Tile("sim_mark_held", "Reserve Table", needsRow: true, run: (v, r) => HiddenModuleForms.ReserveTable(v, r!))
            .Tile("sim_receive", "Mark Table Occupied / Free", needsRow: true, run: (v, r) =>
            {
                r!["IsOccupied"] = !r.Flag("IsOccupied");
                if (r.Flag("IsOccupied")) r["IsReserved"] = false;
            })
            .Tile("sim_clear_cart", "Release Table", needsRow: true, run: (v, r) =>
            {
                r!["IsReserved"] = false; r["IsOccupied"] = false; r["CustomerName"] = ""; r["ReservationDate"] = null;
            });
        s.Col("Table Number", "TableNumber", 100, required: true).Col("No Of Chairs", "NoOfChairs", 90, CellKind.Number, def: 4m)
            .Col("Is Occupied", "IsOccupied", 80, CellKind.Center, edit: null).Col("Is Reserved", "IsReserved", 80, CellKind.Center, edit: null)
            .Col("Customer", "CustomerName", 150, edit: null).Col("Reservation Date", "ReservationDate", 130, format: DT, edit: null)
            .Col("Business Location", "BusinessLocation", 160, options: LocationNames(store)).Col("Note", "Note", 160);
        s.OnNew = (v, r) => { r["BusinessLocation"] = v.Location.ShopName; r["IsOccupied"] = false; r["IsReserved"] = false; };
        s.Radio("All", null, on: true).Radio("Free", r => !r.Flag("IsOccupied") && !r.Flag("IsReserved")).Radio("Occupied", r => r.Flag("IsOccupied"))
            .Radio("Reserved", r => r.Flag("IsReserved"));
        s.Validate = r =>
        {
            if (r.Number("NoOfChairs") < 1) return "No Of Chairs must be 1 or more.";
            return Duplicate(T.DiningTables, r, t => t.Text("TableNumber").Equals(r.Text("TableNumber"), StringComparison.OrdinalIgnoreCase)
                && t.Text("BusinessLocation") == r.Text("BusinessLocation"))
                ? $"Table {r.Text("TableNumber")} already exists at {r.Text("BusinessLocation")}." : null;
        };
        s.CannotDelete = r => r.Flag("IsOccupied") || r.Flag("IsReserved") ? $"Table {r.Text("TableNumber")} is occupied or reserved. Release it first." : null;
        return s;
    }

    // ================= Customer Receipts, Make Plans, Customer Items, Wish Lists =================

    private static TablePageSpec CustomerReceipts(StoreData store)
    {
        var s = Sourced(T.CustomerReceipts, "Customer Receipts", "Customer Receipt");
        s.Std().Gap().Tile("sim_print", "Print Customer Receipt", needsRow: true);
        s.Col("Document Number", "DocumentNumber", 120).Col("Date", "Date", 130, format: DT).Col("Customer", "CustomerName", 170)
            .Col("Items", "ItemCount", 60, CellKind.Number).Col("Business Location", "BusinessLocation", 160).Col("Creator", "Creator", 90).Col("Note", "Note", 200);
        s.AutoNumber = ("DocumentNumber", st => $"{st.Locations[0].DocumentPrefix}-CR");
        s.OnNew = (v, r) => { r["Date"] = DateTime.Now; r["BusinessLocation"] = v.Location.ShopName; r["Creator"] = "Admin"; };
        s.DateRange = ("Date", "Show In Date Range");
        var doc = new DocSpec
        {
            Singular = "Customer Receipt",
            ShowTotal = false,
            // The items a customer has handed in (Customer Items), for the customer chosen in the header.
            Items = (st, r) => st.HiddenTable(T.CustomerItems).Where(i => r.Text("CustomerName").Length == 0 || i.Text("CustomerName").Equals(r.Text("CustomerName"), StringComparison.OrdinalIgnoreCase))
                .Select(i => new DocItem(i.Text("ItemCode"), i.Text("Name"), i.Text("ItemCode"), 0m)),
            Validate = (r, _) => IsCustomer(Store, r.Text("CustomerName")) ? null : $"{r.Text("CustomerName")} is not a customer.",
            OnSave = (r, lines) => r["ItemCount"] = (decimal)lines.Count,
        };
        doc.Fields.AddRange([new("DocumentNumber", "Document Number", ReadOnly: true), new("Date", "Date", DetailKind.Date),
            new("CustomerName", "Customer", DetailKind.Combo, CustomerNames(store), Required: true), new("BusinessLocation", "Business Location", DetailKind.Combo, LocationNames(store)),
            new("Note", "Note", DetailKind.Multiline)]);
        doc.Columns.AddRange([new("Customer Item", nameof(DocLine.ItemName), 260), new("Item Code", nameof(DocLine.Barcode), 110),
            new("Quantity", nameof(DocLine.Quantity), 80, true, "0.###"), new("Date Added", nameof(DocLine.AddedOn), 100, Format: D), new("Note", nameof(DocLine.Note), 180, true)]);
        s.CustomForm = (v, r, ro) => DocumentWindow.Show(v, r, ro, doc);
        return s;
    }

    private static TablePageSpec MakePlans(StoreData store)
    {
        var s = Sourced(T.MakePlans, "Make Plans", "Make Plan");
        s.Std().Gap()
            .Tile("sim_delivered", "Mark Make Plan Done", needsRow: true, run: (v, r) => SetStatus(v, r!, "Status", "Done", "Marked Done"))
            .Tile("sim_print", "Print Make Plan", needsRow: true);
        s.Col("Make Plan Number", "MakePlanNumber", 120).Col("Date", "Date", 130, format: DT).Col("Customer", "CustomerName", 150)
            .Col("Warehouse", "Warehouse", 130).Col("Made By", "MadeBy", 120).Col("Status", "Status", 80)
            .Col("Total Item Qty", "TotalItemQty", 90, CellKind.Number).Col("Note", "Note", 160);
        s.AutoNumber = ("MakePlanNumber", st => $"{st.Locations[0].DocumentPrefix}-MP");
        s.OnNew = (v, r) => { r["Date"] = DateTime.Now; r["Warehouse"] = v.Store.Catalog.DefaultWarehouse; r["Status"] = "Planned"; };
        s.Radio("All", null, on: true).Radio("Planned", r => r.Text("Status") == "Planned").Radio("In Progress", r => r.Text("Status") == "In Progress")
            .Radio("Done", r => r.Text("Status") == "Done");
        s.DateRange = ("Date", "Show In Date Range");
        var doc = new DocSpec
        {
            Singular = "Make Plan",
            ShowTotal = false,
            Validate = (r, _) => r.Text("CustomerName").Length > 0 && !IsCustomer(Store, r.Text("CustomerName")) ? $"{r.Text("CustomerName")} is not a customer." : null,
            OnSave = (r, lines) => r["TotalItemQty"] = lines.Sum(l => l.Quantity),
        };
        doc.Fields.AddRange([new("MakePlanNumber", "Make Plan Number", ReadOnly: true), new("Date", "Date", DetailKind.Date),
            new("CustomerName", "Customer", DetailKind.Combo, CustomerNames(store)), new("Warehouse", "Warehouse", DetailKind.Combo, WarehouseNames(store)),
            new("MadeBy", "Made By", DetailKind.Combo, store.EmployeeNames), new("Status", "Status", DetailKind.Combo, ["Planned", "In Progress", "Done"]),
            new("IsCombineAllWarehouse", "Combine All Warehouses", DetailKind.Check), new("Note", "Note", DetailKind.Multiline)]);
        doc.Columns.AddRange([new("Item Name", nameof(DocLine.ItemName), 300), new("Barcode", nameof(DocLine.Barcode), 130),
            new("Quantity", nameof(DocLine.Quantity), 90, true, "0.###"), new("Note", nameof(DocLine.Note), 200, true)]);
        s.CustomForm = (v, r, ro) => DocumentWindow.Show(v, r, ro, doc);
        return s;
    }

    private static TablePageSpec CustomerItems(StoreData store)
    {
        var s = Sourced(T.CustomerItems, "Customer Items", "Customer Item");
        s.Std();
        s.Col("Item Code", "ItemCode", 100).Col("Name", "Name", 180, required: true).Col("Customer", "CustomerName", 160, required: true, options: CustomerNames(store))
            .Col("Description", "Description", 200, edit: DetailKind.Multiline).Col("Instruction", "Instruction", 200, edit: DetailKind.Multiline)
            .Col("Applied Item", "AppliedItem", 160, options: store.Catalog.All().Select(p => p.Name).ToList());
        s.AutoNumber = ("ItemCode", _ => "CI");
        s.Validate = r => IsCustomer(Store, r.Text("CustomerName")) ? null : $"{r.Text("CustomerName")} is not a customer.";
        s.CannotDelete = r => Store.HiddenTable(T.CustomerReceipts).Any(c => (c.Raw("Lines") as List<DocLine> ?? []).Any(l => l.ItemCode == r.Text("ItemCode")))
            ? $"Customer item {r.Text("ItemCode")} is on a customer receipt, so it cannot be deleted." : null;
        return s;
    }

    private static TablePageSpec WishLists(StoreData store)
    {
        var s = Sourced(T.WishLists, "Wish Lists", "Wish List");
        s.Std();
        s.Col("Name", "Name", 200).Col("Customer", "CustomerName", 180).Col("Items", "ItemCount", 60, CellKind.Number).Col("Total Value", "TotalValue", 100, CellKind.Number, "N2");
        s.Source = st =>
        {
            foreach (var r in st.HiddenTable(T.WishLists))
            {
                var lines = r.Raw("Lines") as List<DocLine> ?? [];
                r["ItemCount"] = (decimal)lines.Count;
                r["TotalValue"] = lines.Sum(l => l.Total);
            }
            return st.HiddenTable(T.WishLists);
        };
        var doc = new DocSpec
        {
            Singular = "Wish List",
            Validate = (r, _) => IsCustomer(Store, r.Text("CustomerName")) ? null : $"{r.Text("CustomerName")} is not a customer.",
        };
        doc.Fields.AddRange([new("Name", "Name", Required: true), new("CustomerName", "Customer", DetailKind.Combo, CustomerNames(store), Required: true)]);
        doc.Columns.AddRange([new("Item Name", nameof(DocLine.ItemName), 240), new("Barcode", nameof(DocLine.Barcode), 110),
            new("Item Price", nameof(DocLine.UnitPrice), 90, true, "N2"), new("Quantity", nameof(DocLine.Quantity), 70, true, "0.###"),
            new("Added On", nameof(DocLine.AddedOn), 90, Format: D), new("Note", nameof(DocLine.Note), 160, true)]);
        s.CustomForm = (v, r, ro) => DocumentWindow.Show(v, r, ro, doc);
        return s;
    }

    // ================= Make & Break, Notes, Labels =================

    private static TablePageSpec MakeBreak()
    {
        var s = Sourced(T.MakeBreak, "Make & Break", "Make & Break");
        s.Tile("im_bom", "Manual Make", run: (v, _) => HiddenModuleForms.ManualMake(v))
            .Tile("sim_view", "View Make & Break (Enter)", TileAction.View, true)
            .Tile("sim_cancel", "Cancel Make & Break", needsRow: true, run: (v, r) =>
            {
                if (r!.Flag("IsCancelled")) { MessageWindow.ShowWarning(v.Owner, "Make & Break", $"{r.Text("DocID")} is already cancelled."); return; }
                if (!MessageWindow.Confirm(v.Owner, "Make & Break", $"Cancel {r.Text("DocID")}? The stock it moved is put back.")) return;
                v.Store.CancelMakeBreak(r, DateTime.Now);
            });
        s.Col("Doc ID", "DocID", 110, readOnly: true).Col("Type", "Type", 60, readOnly: true).Col("Date", "Date", 130, format: DT, readOnly: true)
            .Col("Item Name", "ItemName", 200, readOnly: true).Col("Quantity", "Quantity", 70, CellKind.Number, readOnly: true)
            .Col("Warehouse", "Warehouse", 130, readOnly: true).Col("Made By", "MadeBy", 120, readOnly: true).Col("Invoice Number", "InvoiceIdNumber", 110, readOnly: true)
            .Col("Is Cancelled", "IsCancelled", 80, CellKind.Center, edit: DetailKind.Check, readOnly: true).Col("Note", "Note", 160, readOnly: true);
        s.Radio("All", null, on: true).Radio("Make", r => r.Text("Type") == "Make").Radio("Break", r => r.Text("Type") == "Break").Radio("Cancelled", r => r.Flag("IsCancelled"));
        s.DateRange = ("Date", "Show In Date Range");
        return s;
    }

    private static TablePageSpec Notes()
    {
        var s = Sourced(T.Notes, "Notes", "Note");
        s.Std();
        s.Col("Date", "NoteCreationDate", 140, format: DT, edit: null).Col("Note", "NoteText", 480, edit: DetailKind.Multiline, required: true).Col("Login", "Login", 90, edit: null);
        s.OnNew = (_, r) => { r["NoteCreationDate"] = DateTime.Now; r["Login"] = "Admin"; };
        s.DateRange = ("NoteCreationDate", "Show In Date Range");
        s.Lines = 3;
        return s;
    }

    private static TablePageSpec Labels(StoreData store)
    {
        var s = Sourced(T.Labels, "Labels", "Label");
        s.Tile("sid_add_label", "Add Labels", run: (v, _) => HiddenModuleForms.AddLabels(v))
            .Tile("sim_edit", "Edit Label", TileAction.Edit, true).Tile("sim_view", "View Label (Enter)", TileAction.View, true)
            .Tile("sim_delete", "Delete Label (Delete)", TileAction.Delete, true).Gap()
            .Tile("sim_missing", "Find Missing Label Numbers", run: (v, _) => HiddenModuleForms.MissingLabels(v))
            .Tile("im_label", "Print Label", needsRow: true);
        s.Col("Label Number", "LabelNumber", 120, readOnly: true).Col("Item Name", "ItemName", 220, readOnly: true)
            .Col("Warehouse", "Warehouse", 130, options: WarehouseNames(store)).Col("Status", "LabelStatus", 90, options: ["In Stock", "Sold", "Returned", "Damaged"])
            .Col("Created On", "LabelCreationDate", 130, format: DT, edit: null).Col("Created Manually", "IsCreatedManually", 100, CellKind.Center, edit: null)
            .Col("Created At Invoice", "IsCreatedAtTheTimeOfInvoice", 110, CellKind.Center, edit: null);
        s.Radio("All", null, on: true).Radio("In Stock", r => r.Text("LabelStatus") == "In Stock").Radio("Sold", r => r.Text("LabelStatus") == "Sold");
        s.CannotDelete = r => r.Text("LabelStatus") == "Sold" ? $"Label {r.Text("LabelNumber")} is sold, so it cannot be deleted." : null;
        s.Help = "Enter : View\nDelete : Delete\nCtrl+F : Search\nF3 : Next match";
        return s;
    }

    // ================= CR Sessions, Data Movement, Transfer Data =================

    private static TablePageSpec CrSessions()
    {
        var s = Sourced(T.CrSessions, "CR Sessions", "CR Session");
        s.Tile("ts_start_register", "Start Session", run: (v, _) => HiddenModuleForms.StartSession(v))
            .Tile("pk_register", "End Session", needsRow: true, run: (v, r) =>
            {
                if (r!.Text("Status") != "Open") { MessageWindow.ShowWarning(v.Owner, "CR Sessions", $"Session {r.Text("SessionNumber")} is already closed."); return; }
                var register = v.Store.FindRegister(r.Text("CashRegister"));
                if (!MessageWindow.Confirm(v.Owner, "CR Sessions", $"End session {r.Text("SessionNumber")} on {r.Text("CashRegister")}? The drawer now holds {register?.Total ?? 0m:N2}.")) return;
                v.Store.EndCrSession(r, register, "", DateTime.Now);
            })
            .Tile("sim_view", "View Session (Enter)", TileAction.View, true);
        s.Col("Session Number", "SessionNumber", 110, readOnly: true).Col("Cash Register", "CashRegister", 160, readOnly: true)
            .Col("Employee", "Employee", 130, readOnly: true).Col("Opening Amount", "SessionOpeningAmount", 100, CellKind.Number, "N2", readOnly: true)
            .Col("Start", "SessionStartDate", 130, format: DT, readOnly: true).Col("End", "SessionEndDate", 130, format: DT, readOnly: true)
            .Col("Closing Amount", "ClosingAmount", 100, CellKind.Number, "N2", readOnly: true).Col("Status", "Status", 70, readOnly: true)
            .Col("Business Location", "BusinessLocation", 150, readOnly: true).Col("Note", "Note", 160, readOnly: true);
        s.Radio("All", null, on: true).Radio("Open", r => r.Text("Status") == "Open").Radio("Closed", r => r.Text("Status") == "Closed");
        s.DateRange = ("SessionStartDate", "Show In Date Range");
        return s;
    }

    private static TablePageSpec DataMovement()
    {
        var s = Sourced(T.DataMovement, "Data Movement", "Data Movement");
        s.Tile("st_export", "Export Data To Another Computer").Tile("st_import", "Import Data From Another Computer")
            .Tile("sim_view", "View Data Movement (Enter)", TileAction.View, true);
        s.Col("Movement Date", "MovementDate", 130, format: DT, readOnly: true).Col("Export / Import", "Direction", 90, readOnly: true)
            .Col("From Computer", "FromComputer", 130, readOnly: true).Col("To Computer", "ToComputer", 130, readOnly: true)
            .Col("From Date", "FromDate", 90, format: D, readOnly: true).Col("To Date", "ToDate", 90, format: D, readOnly: true)
            .Col("File Name", "FileName", 180, readOnly: true).Col("Login", "ActingLogin", 80, readOnly: true).Col("Note", "Note", 160, readOnly: true);
        s.Radio("All", null, on: true).Radio("Export", r => r.Text("Direction") == "Export").Radio("Import", r => r.Text("Direction") == "Import");
        s.DateRange = ("MovementDate", "Show In Date Range");
        return s;
    }

    private static TablePageSpec TransferData()
    {
        var s = Sourced(T.TransferData, "Transfer Data", "Transfer");
        s.Tile("bp_transfer_import", "Send Data To Another Business Location").Tile("ts_receive", "Receive Data From Another Business Location")
            .Tile("sim_view", "View Transfer (Enter)", TileAction.View, true);
        s.Col("Transfer Number", "TransferNumber", 110, readOnly: true).Col("Date", "Date", 130, format: DT, readOnly: true)
            .Col("From Location", "FromLocation", 150, readOnly: true).Col("To Location", "ToLocation", 150, readOnly: true)
            .Col("Data", "DataType", 120, readOnly: true).Col("Records", "RecordCount", 70, CellKind.Number, readOnly: true)
            .Col("Status", "Status", 80, readOnly: true).Col("Note", "Note", 160, readOnly: true);
        s.Radio("All", null, on: true).Radio("Sent", r => r.Text("Status") == "Sent").Radio("Received", r => r.Text("Status") == "Received");
        s.DateRange = ("Date", "Show In Date Range");
        return s;
    }
}
