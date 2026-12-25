using Microsoft.Data.SqlClient;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;

namespace SmartPOSv1.Services;

/// <summary>First-run onboard: business name and address, Admin password, one-time recovery code.</summary>
public static class OnboardService
{
    public const string OnboardedKey = "app.onboarded";
    public const string RecoveryHashKey = "app.admin_recovery_hash";

    public static bool IsOnboarded(StoreData store) =>
        store.Settings.Get(OnboardedKey).Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Writes the first business location, hashes the Admin password, marks the app onboarded, and returns the
    /// recovery code that must be shown once. Sample catalogue, customers and login names stay.
    /// </summary>
    public static string Apply(StoreData store, string companyName, string shopName, string address1, string address2,
        string city, string phone, string adminPassword)
    {
        ArgumentNullException.ThrowIfNull(store);
        companyName = companyName.Trim();
        shopName = shopName.Trim();
        address1 = address1.Trim();
        address2 = address2.Trim();
        city = city.Trim();
        phone = phone.Trim();
        if (companyName.Length == 0) throw new InvalidOperationException("Enter the Company Name.");
        if (shopName.Length == 0) throw new InvalidOperationException("Enter the Shop Name (Business Location).");
        if (address1.Length == 0) throw new InvalidOperationException("Enter Address Line 1.");
        if (city.Length == 0) throw new InvalidOperationException("Enter the City.");
        if (phone.Length == 0) throw new InvalidOperationException("Enter the Phone No.");
        if (adminPassword.Length < 4) throw new InvalidOperationException("The Admin password must have at least 4 characters.");
        if (store.Locations.Count == 0) throw new InvalidOperationException("There is no business location to update.");

        var location = store.Locations[0];
        var oldShop = location.ShopName;
        if (!oldShop.Equals(shopName, StringComparison.OrdinalIgnoreCase)
            && store.Locations.Skip(1).Any(l => l.ShopName.Equals(shopName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A business location named {shopName} already exists.");

        location.CompanyName = companyName;
        location.Address1 = address1;
        location.Address2 = address2;
        location.City = city;
        location.Phone = phone;
        if (!oldShop.Equals(shopName, StringComparison.Ordinal))
            RenameShop(store, location, oldShop, shopName);
        else
            location.ShopName = shopName;

        store.PersistLocations();

        var admin = store.Employees.FirstOrDefault(e => e.UserName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidOperationException("The Admin login is missing.");
        admin.SetPassword(adminPassword);
        store.PersistEmployee(admin);

        var recovery = PasswordHasher.NewRecoveryCode();
        store.Settings.Set(RecoveryHashKey, PasswordHasher.Hash(recovery));
        store.Settings.Set(OnboardedKey, bool.TrueString);
        store.PersistSettings();
        store.PersistSetupMisc();
        return recovery;
    }

    public static bool VerifyRecovery(StoreData store, string code) =>
        PasswordHasher.Verify(code.Trim(), store.Settings.Get(RecoveryHashKey));

    private static void RenameShop(StoreData store, BusinessLocation location, string oldShop, string newShop)
    {
        location.ShopName = newShop;
        if (location.DefaultWarehouse.Equals(oldShop, StringComparison.OrdinalIgnoreCase))
            location.DefaultWarehouse = newShop;
        foreach (var warehouse in store.Warehouses.Where(w => w.Location == location))
        {
            if (warehouse.Name.Equals(oldShop, StringComparison.OrdinalIgnoreCase)) warehouse.Name = newShop;
            else if (warehouse.Name.Equals(oldShop + "-Stock Correction", StringComparison.OrdinalIgnoreCase))
                warehouse.Name = newShop + "-Stock Correction";
        }
        if (store.Catalog.DefaultWarehouse.Equals(oldShop, StringComparison.OrdinalIgnoreCase))
            store.Catalog.DefaultWarehouse = newShop;

        foreach (var invoice in store.Invoices.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            invoice.BusinessLocation = newShop;
        foreach (var estimate in store.Estimates.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            estimate.BusinessLocation = newShop;
        foreach (var ret in store.Returns.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            ret.BusinessLocation = newShop;
        foreach (var grn in store.Grns.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            grn.BusinessLocation = newShop;
        foreach (var entry in store.PurchaseReturns.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            entry.BusinessLocation = newShop;
        foreach (var pay in store.SupplierPayments.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            pay.BusinessLocation = newShop;
        foreach (var doc in store.StockDocuments.Where(i => i.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            doc.BusinessLocation = newShop;
        foreach (var customer in store.Customers.Where(c => c.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            customer.BusinessLocation = newShop;
        foreach (var employee in store.Employees.Where(e => e.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            employee.BusinessLocation = newShop;
        foreach (var cheque in store.Cheques.Where(c => c.BusinessLocation.Equals(oldShop, StringComparison.OrdinalIgnoreCase)))
            cheque.BusinessLocation = newShop;

        foreach (var table in HiddenTableNames)
        {
            foreach (var row in store.HiddenTable(table))
            {
                if (row.Text("BusinessLocation").Equals(oldShop, StringComparison.OrdinalIgnoreCase))
                    row["BusinessLocation"] = newShop;
                if (row.Text("BusinessLocationName").Equals(oldShop, StringComparison.OrdinalIgnoreCase))
                    row["BusinessLocationName"] = newShop;
            }
        }

        RenameInDatabase(oldShop, newShop);
        store.RenameShopAccounts(oldShop, newShop);
        foreach (var customer in store.Customers.Where(c => c.BusinessLocation.Equals(newShop, StringComparison.OrdinalIgnoreCase)))
            store.SaveCustomer(customer, isNew: false);
        foreach (var employee in store.Employees)
            store.PersistEmployee(employee);
    }

    private static readonly string[] HiddenTableNames =
    [
        StoreData.HiddenTables.Appointments, StoreData.HiddenTables.CustomerReceipts, StoreData.HiddenTables.MakePlans,
        StoreData.HiddenTables.CustomerItems, StoreData.HiddenTables.MakeBreak, StoreData.HiddenTables.CrSessions,
        StoreData.HiddenTables.WishLists,
    ];

    private static void RenameInDatabase(string oldShop, string newShop)
    {
        var session = DatabaseSession.Current;
        if (session is null) return;
        using var connection = session.Factory.CreateOpenConnection();
        string[] sql =
        [
            "UPDATE dbo.SalesInvoices SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.SalesReturns SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.Grns SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.SupplierReturns SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.SupplierPayments SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.StockDocuments SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.ReceivedPayments SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.Customers SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.Employees SET BusinessLocationName = @n WHERE BusinessLocationName = @o",
            "UPDATE dbo.Cheques SET BusinessLocation = @n WHERE BusinessLocation = @o",
        ];
        foreach (var text in sql)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = text;
            cmd.CommandTimeout = session.Options.CommandTimeoutSeconds;
            cmd.Parameters.AddWithValue("@n", newShop);
            cmd.Parameters.AddWithValue("@o", oldShop);
            try { cmd.ExecuteNonQuery(); }
            catch (SqlException)
            {
                // A table from a later slice may be missing on a partial database; locations still persist.
            }
        }
    }
}
