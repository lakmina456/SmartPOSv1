using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.ViewModels;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>Opens modal dialogs on behalf of view models so they stay free of window code.</summary>
public sealed class DialogService
{
    /// <summary>The active window (main screen, Pictorial Billing or another dialog), so dialogs stack on top of it.</summary>
    private static Window? Owner =>
        Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current?.MainWindow;

    private static bool? ShowModal(Window dialog)
    {
        dialog.Owner = Owner;
        return dialog.ShowDialog();
    }

    /// <summary>Shows a prompt with one button per choice. Returns the button index, or -1 if closed.</summary>
    public int Ask(string title, string message, MessageKind kind, int defaultIndex, params string[] buttons)
    {
        var dialog = new MessageWindow(title, message, kind, buttons, defaultIndex);
        ShowModal(dialog);
        return dialog.Choice;
    }

    public void Info(string title, string message) => Ask(title, message, MessageKind.Info, 0, "OK");

    /// <summary>Yes / No; No is the default (Enter never confirms by accident). Matches MessageWindow.Confirm.</summary>
    public bool Confirm(string title, string message) =>
        Ask(title, message, MessageKind.Question, 1, "Yes", "No") == 0;

    public decimal? EnterQuantity(InvoiceLine line)
    {
        var dialog = new QuantityWindow(line);
        return ShowModal(dialog) == true ? dialog.Quantity : null;
    }

    public PriceChange? ChangePrice(InvoiceLine line, decimal? maxPrice = null)
    {
        var dialog = new ChangePriceWindow(line, maxPrice);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    /// <summary>
    /// Change Item Quantity (CSR F2 on an item without batches, live 13/12/2026): Code, Name, Quantity + unit, Change (F8) / Cancel.
    /// Above <paramref name="max"/> an Information box says so and the dialog stays open. Null when cancelled.
    /// </summary>
    public decimal? ChangeItemQuantity(InvoiceLine line, decimal max)
    {
        var form = new DetailFormWindow("Change Item Quantity",
        [
            new DetailSection(null, 0,
                new DetailField("code", "Code", line.Product.Code, DetailKind.Label),
                new DetailField("name", "Name", line.Product.Name, DetailKind.Label),
                new DetailField("qty", "Quantity", line.Quantity.ToString("0.###", System.Globalization.CultureInfo.CurrentCulture), DetailKind.Number)
                { Suffix = line.Product.Unit, BoxWidth = 60 }),
        ], validate: f => f["qty"].Number <= 0 ? "Enter a quantity more than zero."
                         : f["qty"].Number > max ? $"Cannot Return more than \"{max:0.###}\" quantity." : null,
            acceptText: "Change (F8)") { InfoTitle = "Information" };
        return ShowModal(form) == true ? form["qty"].Number : null;
    }

    public HeldInvoice? PickHeldInvoice(IReadOnlyList<HeldInvoice> heldInvoices)
    {
        var dialog = new HeldInvoicesWindow(heldInvoices);
        return ShowModal(dialog) == true ? dialog.SelectedInvoice : null;
    }

    public void ShowStock(Product product, string warehouse, Func<string, string, Product?> lookup) =>
        ShowModal(new StockDetailsWindow(product, warehouse, lookup));

    public void ShowItemPrice(InvoiceLine line, IEnumerable<InvoiceLine> lines, decimal invoiceSales) =>
        ShowModal(new ItemPriceWindow(line, lines, invoiceSales));

    public SpotDiscountResult? SpotDiscount(decimal linesTotal, decimal linesBeforeTax, InvoiceLine? selectedLine, SpotDiscount? current)
    {
        var dialog = new SpotDiscountWindow(linesTotal, linesBeforeTax, selectedLine, current);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    public void ShowCashRegisterAmount(CashRegisterInfo register) =>
        ShowModal(new CashRegisterAmountWindow(register));

    public CashTransfer? CashTransfer(string number, CashRegisterInfo from, IReadOnlyList<BusinessLocation> locations)
    {
        var dialog = new CashTransferWindow(number, from, locations);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    public CashRegisterInfo? ChangeRegister(bool locationMode, CashRegisterInfo current, StoreData store)
    {
        var dialog = new ChangeRegisterWindow(locationMode, current, store);
        return ShowModal(dialog) == true ? dialog.SelectedRegister : null;
    }

    public void ShowSalesInvoiceManager(SalesInvoiceManagerContext context) =>
        ShowModal(new SalesInvoiceManagerWindow(context, isPicker: false));

    /// <summary>Sales Invoice Manager as a picker (Composite Sales Return). Lists saved invoices only.</summary>
    public SavedInvoice? PickSalesInvoice(StoreData store, CashRegisterInfo register)
    {
        var dialog = new SalesInvoiceManagerWindow(new SalesInvoiceManagerContext(store, [], register), isPicker: true);
        return ShowModal(dialog) == true ? dialog.SelectedInvoice : null;
    }

    /// <summary>Select Item By Name (CSR By Item Name): the saved invoice an item was sold on. Null when cancelled.</summary>
    public (SavedInvoice Invoice, Product Item)? PickInvoiceByItem(StoreData store, ProductCatalog catalog)
    {
        var dialog = new SelectItemByNameWindow(store, catalog, this);
        return ShowModal(dialog) == true && dialog.SelectedInvoice is { } invoice && dialog.SelectedItem is { } item ? (invoice, item) : null;
    }

    /// <summary>Select Item (CSR Item Name / Search Code "..."): item list with a Search box. Null when cancelled.</summary>
    public Product? PickItem(IReadOnlyList<Product> items)
    {
        var picker = new PickerWindow("Select Item",
        [
            new ReportColumn("Name", "Name", 230), new ReportColumn("Barcode", "Barcode", 100),
            new ReportColumn("Search Code", "SearchCode", 100),
        ], items.ToList(), o => ((Product)o).Code, null, o => $"{((Product)o).Name} {((Product)o).Barcode} {((Product)o).SearchCode}");
        return ShowModal(picker) == true && picker.SelectedName is { } code ? items.FirstOrDefault(p => p.Code == code) : null;
    }

    public void ShowInvoiceDetails(SavedInvoice invoice, StoreData store, CashRegisterInfo register) =>
        ShowModal(new InvoiceDetailsWindow(invoice, store, register));

    /// <summary>Returns true when the return was accepted.</summary>
    public bool ShowCompositeSalesReturn(SalesReturnViewModel vm) =>
        ShowModal(new CompositeSalesReturnWindow(vm)) == true;

    /// <summary>Edit Document Number And Date (CSR / cash transfer number+date links).</summary>
    public bool EditDocumentNumberAndDate(string prefix, string number, DateTime date,
        out (string FullNumber, DateTime Date) result)
    {
        var dialog = new EditDocumentNumberDateWindow(prefix, number, date);
        if (ShowModal(dialog) == true)
        {
            result = (dialog.FullNumber, dialog.Date);
            return true;
        }
        result = default;
        return false;
    }

    public IReadOnlyList<string>? ManageToolStrip(IReadOnlyList<ToolStripButton> strip, IReadOnlyList<ToolStripButton> all,
        IReadOnlyList<string> defaults)
    {
        var dialog = new ManageToolStripWindow(strip, all, defaults);
        return ShowModal(dialog) == true ? dialog.Layout : null;
    }

    public void ShowPictorialBilling(BillingViewModel vm) => ShowModal(new PictorialBillingWindow(vm));

    /// <summary>Switch User login after Confirm. Null when cancelled. Matches an employee login; password checked when set.</summary>
    public string? SwitchUserLogin(StoreData store, string currentLogin)
    {
        var form = new DetailFormWindow("Login",
        [
            new DetailSection(null, 0,
                new DetailField("user", "User Name", currentLogin) { BoxWidth = 180 },
                new DetailField("password", "Password", "", DetailKind.Password) { BoxWidth = 180 }),
        ], validate: f =>
        {
            var user = f["user"].Value.Trim();
            if (user.Length == 0) return "Enter a user name.";
            if (store.Logins.All(l => !l.Name.Equals(user, StringComparison.OrdinalIgnoreCase)))
                return $"There is no login named {user}.";
            var employee = store.Employees.FirstOrDefault(e =>
                e.UserName.Equals(user, StringComparison.OrdinalIgnoreCase));
            if (employee is { HasPassword: true })
            {
                var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(f["password"].Value)));
                if (!hash.Equals(employee.PasswordHash, StringComparison.OrdinalIgnoreCase))
                    return "The password is not correct.";
            }
            return null;
        }, acceptText: "Login (F8)") { InfoTitle = "Login" };
        return ShowModal(form) == true ? form["user"].Value.Trim() : null;
    }

    public void PrintEstimate(SavedEstimate estimate) =>
        InvoicePrint.ShowEstimateDialog(Owner!, "Print Estimate", estimate);

    /// <summary>Customer Manager as a picker (05_Test_Sale_Workflow/0032). Null when cancelled.</summary>
    public Customer? PickCustomer(StoreData store)
    {
        var dialog = new CustomerManagerWindow(store);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    public void ShowTaxDefinition(InvoiceLine line) => ShowModal(new TaxDefinitionWindow(line));

    /// <summary>Tax Manager (CSR Change Sales Return Tax / Set-Up). Null when cancelled in picker mode.</summary>
    public TaxDefinition? ShowTaxManager(ProductCatalog catalog, bool isPicker, string? current = null)
    {
        var dialog = new TaxManagerWindow(catalog, isPicker, current);
        return ShowModal(dialog) == true ? dialog.SelectedTax : null;
    }

    /// <summary>Simple name list picker (warehouse, sales executive, document notes).</summary>
    /// <param name="emptySelectionMessage">When set, OK with no row shows Information (Manage Document Note).</param>
    public string? PickName(string title, string columnHeader, IReadOnlyList<string> names, string? current,
        string? emptySelectionMessage = null)
    {
        var rows = names.Select(n => new NameRow(n)).ToList();
        var dialog = new PickerWindow(title, [new ReportColumn(columnHeader, "Name", 280)], rows, o => ((NameRow)o).Name, current,
            emptySelectionMessage: emptySelectionMessage);
        return ShowModal(dialog) == true ? dialog.SelectedName : null;
    }

    /// <summary>Sales Return Manager (03_Sales_Return/0011). Returns the last save/delete message for the status line.</summary>
    public string? ShowSalesReturnManager(ProductCatalog catalog, StoreData store, CashRegisterInfo register)
    {
        var dialog = new SalesReturnManagerWindow(catalog, this, store, register);
        ShowModal(dialog);
        return dialog.LastMessage;
    }

    /// <summary>Select Item With Batch (05_Test_Sale_Workflow/0026). Null when cancelled.</summary>
    public ProductBatch? PickBatch(Product product, IReadOnlyList<ProductBatch> batches)
    {
        var dialog = new BatchPickerWindow(product, batches);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    /// <summary>Pay Now (F8). True when the cashier saved; the choices are in <see cref="PayNowViewModel.Result"/>.</summary>
    public bool PayNow(PayNowViewModel vm) => ShowModal(new PayNowWindow(vm)) == true;

    /// <summary>Returnable Amount (05_Test_Sale_Workflow/0045) after an invoice with change due is saved.</summary>
    public void ShowReturnableAmount(string number, decimal finalTotal, decimal received, decimal returnable) =>
        ShowModal(new ReturnableAmountWindow(number, finalTotal, received, returnable));

    /// <summary>
    /// Express Pay (F5) Returnable Amount before save. True when OK with Received ≥ Final Total.
    /// Cancel / Esc returns false and does not save. (behaviour_map/24)
    /// </summary>
    public bool ExpressReturnable(string invoiceNumber, decimal finalTotal, out decimal received, out decimal returnable)
    {
        var dialog = new ExpressReturnableWindow(invoiceNumber, finalTotal);
        if (ShowModal(dialog) == true)
        {
            received = dialog.Received;
            returnable = dialog.Returnable;
            return true;
        }
        received = 0;
        returnable = 0;
        return false;
    }

    /// <summary>Receive Payment (04_Receive_Payment/0014). True when a receipt was saved.</summary>
    public bool ReceivePayment(ReceivePaymentViewModel vm) => ShowModal(new ReceivePaymentWindow(vm)) == true;

    /// <summary>Set-Up (06_SetUp_Hub/0047). Maximized unless it was left restored earlier in the session.</summary>
    /// <summary>Set-Up hub: flashes the HDPOS-style access-check loader, then opens the maximized Set-Up window.</summary>
    public void ShowSetUp(SetUpContext context)
    {
        InitializingWindow.FlashAccess(Owner, "Set-Up");
        ShowModal(new SetUpWindow(context));
    }

    /// <summary>
    /// Pay Now's Print: prints the saved invoice with the default sales invoice report (Set-Up > Reports) on the default
    /// printer. Gives false when it could not print; the reason has been shown.
    /// </summary>
    public bool PrintInvoice(StoreData store, SavedInvoice invoice)
    {
        if (Owner is not { } owner) return false;
        if (ReportRunner.InvoiceReport(store) is not { } report)
        {
            MessageWindow.ShowWarning(owner, "Print", "There is no active sales invoice report with a layout. Activate one in Set-Up > Reports.");
            return false;
        }
        return ReportRunner.Print(owner, store, report, invoice.Number, ReportPrinting.DefaultPrinter());
    }
}
