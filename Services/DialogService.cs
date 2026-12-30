using System.Globalization;
using System.Windows;
using SmartPOSv1.Infrastructure.Data;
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

    /// <summary>Yes / No with Yes as the default button, as in the reference (button_audit 02/007). Matches MessageWindow.Confirm.</summary>
    public bool Confirm(string title, string message) =>
        Ask(title, message, MessageKind.Question, 0, "Yes", "No") == 0;

    /// <summary>Opens the SQL Server connection dialog (Phase 2). Returns true when a live session was attached.</summary>
    public bool ConfigureDatabase()
    {
        var dialog = new DatabaseConnectionWindow(ConnectionConfigStore.Load());
        if (ShowModal(dialog) != true) return false;
        DatabaseSession.Clear();
        try
        {
            return DatabaseSession.TryAttach(dialog.ResultOptions) is not null;
        }
        catch (Exception ex)
        {
            Info("Error", "Database setup failed.\n\n" + ex.Message);
            return false;
        }
    }

    /// <summary>Add New Item opened from billing after an unknown barcode (the Yes of "Do you want to add this item ?"). The item created, or null.</summary>
    public Product? AddItemForBarcode(SetUpContext context, string barcode)
    {
        var form = new ItemFormWindow(context, null, ItemFormMode.Add, barcode);
        ShowModal(form);
        return form.Saved.Count > 0 ? form.Saved[^1] : null;
    }

    /// <summary>Start Cash Register: the opening balance entered, or null when cancelled.</summary>
    public decimal? StartCashRegister(string registerName)
    {
        var dialog = new StartCashRegisterWindow(registerName);
        return ShowModal(dialog) == true ? dialog.Amount : null;
    }

    /// <summary>End Cash Register: the counted cash and the note, or null when cancelled.</summary>
    public (decimal Cash, string Note)? EndCashRegister(StoreData store)
    {
        var dialog = new EndCashRegisterWindow(store);
        return ShowModal(dialog) == true ? (dialog.Amount, dialog.Note) : null;
    }

    public void ShowQuantityDrillDown(StoreData store, IReadOnlyList<InvoiceLine> lines) => ShowModal(new QuantityDrillDownWindow(store, lines));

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

    public HeldInvoice? PickHeldInvoice(StoreData store)
    {
        var dialog = new HeldInvoicesWindow(store);
        return ShowModal(dialog) == true ? dialog.SelectedInvoice : null;
    }

    public void ShowStock(Product? product, string warehouse, StoreData store) =>
        ShowModal(new StockDetailsWindow(product, warehouse, store, includeNotForSale: false));

    public void ShowItemPrice(InvoiceLine line, IEnumerable<InvoiceLine> lines, decimal invoiceSales, decimal addPercent) =>
        ShowModal(new ItemPriceWindow(line, lines, invoiceSales, addPercent));

    public SpotDiscountResult? SpotDiscount(decimal linesTotal, decimal linesBeforeTax, InvoiceLine? selectedLine, SpotDiscount? current, decimal? maxPercent = null)
    {
        var dialog = new SpotDiscountWindow(linesTotal, linesBeforeTax, selectedLine, current, maxPercent);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    /// <summary>Add Manual Discount for one line. A zero amount takes the discount off; null on Cancel.</summary>
    public ManualDiscountResult? ManualDiscount(InvoiceLine line, decimal? maxPercent)
    {
        var dialog = new ManualDiscountWindow(line, maxPercent);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    /// <summary>Manage Document Note picker (Pick Message); the picked note's text, or null.</summary>
    public string? PickDocumentNote(StoreData store, string noteType)
    {
        var dialog = new DocumentNoteManagerWindow(store, noteType);
        return ShowModal(dialog) == true ? dialog.PickedNote : null;
    }

    /// <summary>Invoice Settings > "Ask For Hold Note": the note for the bill that is held; null on Cancel.</summary>
    public string? AskHoldNote()
    {
        var prompt = new TextPromptWindow("Hold Invoice", "Hold Note :", "");
        return ShowModal(prompt) == true ? prompt.Value : null;
    }

    /// <summary>Currency Denominations as Pay Now's Denomination Calculator; the counted total, or null on Cancel.</summary>
    public decimal? CountDenominations()
    {
        var dialog = new CurrencyDenominationsWindow();
        return ShowModal(dialog) == true ? dialog.Total : null;
    }

    public void ShowCashRegisterAmount(CashRegisterInfo register) =>
        ShowModal(new CashRegisterAmountWindow(register));

    public CashTransfer? CashTransfer(string number, CashRegisterInfo from, IReadOnlyList<BusinessLocation> locations, StoreData? store = null)
    {
        var dialog = new CashTransferWindow(number, from, locations, store);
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

    /// <summary>Break Invoice Item: the components to keep on the bill, or null when cancelled.</summary>
    public IReadOnlyList<(Product Item, decimal Quantity)>? BreakItem(string itemName, decimal quantity,
        IReadOnlyList<(Product Item, decimal Quantity)> components)
    {
        var dialog = new BreakItemWindow(itemName, quantity, components);
        return ShowModal(dialog) == true ? dialog.Kept : null;
    }

    /// <summary>The line's new note, or null when cancelled.</summary>
    public string? ItemNote(StoreData store, InvoiceLine line)
    {
        var dialog = new ItemNoteWindow(store, line);
        return ShowModal(dialog) == true ? dialog.Note : null;
    }

    /// <summary>The bank account (and cheque) a sales return is refunded with, or null when cancelled (D485, D509).</summary>
    public (string Account, string ChequeNumber, DateTime? ChequeDate)? RefundBank(StoreData store, bool cheque)
    {
        var accounts = store.Table("bank_accounts").Where(a => a.Text("BankAccountNumber").Length > 0)
            .ToDictionary(a => $"{a.Text("BankName")} - {a.Text("BankAccountNumber")}", a => a.Text("BankAccountNumber"));
        if (accounts.Count == 0)
        {
            Info("Information", "Add the shop's bank account in Set-Up > Bank Accounts first.");
            return null;
        }
        var bank = new FormField("Bank Account", accounts.Keys.First(), required: true) { Options = accounts.Keys.ToList() };
        var number = new FormField("Cheque Number", required: true);
        var date = new FormField("Cheque Date", DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), required: true);
        var dialog = new FieldFormWindow(cheque ? "Issue Cheque" : "Bank Transfer", cheque ? [bank, number, date] : [bank],
            validate: _ => cheque && !TryDate(date.Value, out var _) ? "Cheque Date must be a date (dd/MM/yyyy)." : null);
        if (ShowModal(dialog) != true) return null;
        TryDate(date.Value, out var on);
        return (accounts[bank.Value], cheque ? number.Value : "", cheque ? on : null);

        static bool TryDate(string text, out DateTime day) =>
            DateTime.TryParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);
    }

    /// <summary>The file for Create Invoice From Excel, or null when cancelled.</summary>
    public string? PickInvoiceFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Title = "Open", Filter = "Excel or text files (*.xlsx;*.xlsm;*.csv;*.txt)|*.xlsx;*.xlsm;*.csv;*.txt" };
        return dialog.ShowDialog(Application.Current.MainWindow) == true ? dialog.FileName : null;
    }

    public void ShowAdditionalLicenses(StoreData store)
    {
        if (Application.Current.MainWindow is { } owner) Views.SettingsDialogs.Open(owner, store, "licenses");
    }

    /// <summary>The line's label numbers, or null when cancelled.</summary>
    public string? Labels(StoreData store, InvoiceLine line, IReadOnlyList<InvoiceLine> bill, string warehouse)
    {
        var dialog = new LabelsWindow(store, line, bill, warehouse);
        return ShowModal(dialog) == true ? dialog.Labels : null;
    }

    /// <summary>Deliver By Date and Delivery Mode of an advance booking, or null when cancelled.</summary>
    public BookingDelivery? BookingDelivery(StoreData store, BookingDelivery? current)
    {
        var dialog = new BookingDeliveryWindow(store, current);
        return ShowModal(dialog) == true ? dialog.Result : null;
    }

    public void ShowInvoiceDetails(SavedInvoice invoice, StoreData store, CashRegisterInfo register)
    {
        if (store.May("Sales Invoice - View")) ShowModal(new InvoiceDetailsWindow(invoice, store, register));
        else Info("Error", StoreData.NoAccess("Sales Invoice - View"));
    }

    /// <summary>Returns true when the return was accepted.</summary>
    public bool ShowCompositeSalesReturn(SalesReturnViewModel vm) =>
        ShowModal(new CompositeSalesReturnWindow(vm)) == true;

    /// <summary>Edit Document Number And Date (CSR / cash transfer number+date links).</summary>
    public bool EditDocumentNumberAndDate(StoreData store, string prefix, string number, DateTime date,
        out (string FullNumber, DateTime Date) result)
    {
        var dialog = new EditDocumentNumberDateWindow(store, prefix, number, date);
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
    public string? SwitchUserLogin(LoginService login, string currentLogin)
    {
        var window = new LoginWindow(login, switchUser: true, currentLogin);
        return ShowModal(window) == true ? window.LoginName : null;
    }

    /// <summary>Prints a document slip on the default printer (Save &amp; Print of documents without a report layout).</summary>
    public bool PrintSlip(string title, string number, DateTime at, IReadOnlyList<(string Label, string Value)> fields,
        DocumentPrint.SlipTable? table = null, IReadOnlyList<(string Label, string Value)>? totals = null, string? footer = null,
        double titleSize = 15) =>
        DocumentPrint.Print(Owner, title, number, at, fields, table, totals, footer, titleSize);

    /// <summary>Shows any dialog over the active window.</summary>
    public bool? ShowDialog(Window dialog) => ShowModal(dialog);

    /// <summary>A Set-Up page in a window of its own (Invoice Estimate Manager from Pictorial Billing).</summary>
    public void ShowPage(System.Windows.FrameworkElement page, string title) => ShowModal(new PageHostWindow(page, title));

    public void PrintEstimate(SavedEstimate estimate) =>
        InvoicePrint.ShowEstimateDialog(Owner!, "Print Estimate", estimate);

    /// <summary>Item Manager in picker mode (Item Name / Search Code "...", Pictorial Item "..."). Null when cancelled.</summary>
    public Product? PickItem(StoreData store, ProductCatalog catalog, string search = "")
    {
        var dialog = new ItemPickerWindow(store, catalog, search);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    /// <summary>Employee Manager in picker mode (Sales Executive "..."). Null when cancelled.</summary>
    public Employee? PickEmployee(StoreData store)
    {
        var dialog = new EmployeeManagerWindow(store);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    /// <summary>Customer Manager as a picker (05_Test_Sale_Workflow/0032). Null when cancelled.</summary>
    public Customer? PickCustomer(StoreData store)
    {
        var dialog = new CustomerManagerWindow(store);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    /// <summary>Add New Customer with the mobile number filled in. Null when cancelled.</summary>
    public Customer? AddCustomer(StoreData store, string mobile) =>
        Owner is { } owner ? CustomerManagerView.AddWithMobile(store, mobile, owner) : null;

    public void ShowTaxDefinition(InvoiceLine line) => ShowModal(new TaxDefinitionWindow(line));

    /// <summary>Tax Manager (CSR Change Sales Return Tax / Set-Up). Null when cancelled in picker mode.</summary>
    public TaxDefinition? ShowTaxManager(StoreData store, bool isPicker, string? current = null)
    {
        var dialog = new TaxManagerWindow(store, isPicker, current);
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

    /// <summary>Invoice Tax Manager (tutorial D171). Null when cancelled.</summary>
    public (TaxDefinition Tax, bool WholeInvoice)? PickInvoiceTax(StoreData store)
    {
        var dialog = new TaxManagerWindow(store, isPicker: true, applyTo: "Sales Invoice");
        return ShowModal(dialog) == true ? dialog.InvoiceChoice : null;
    }

    /// <summary>Edit Tax Definition for one bill line (tutorial D406): the new tax percent, or null when cancelled.</summary>
    public decimal? EditLineTax(InvoiceLine line)
    {
        var dialog = new EditTaxWindow(line);
        return ShowModal(dialog) == true ? dialog.Rate : null;
    }

    /// <summary>Item Additional Price Manager: which price the item is billed at. Null when cancelled.</summary>
    public ItemPrice? PickPrice(Product product, IReadOnlyList<ItemPrice> prices)
    {
        var dialog = new PriceChoiceWindow(product, prices);
        return ShowModal(dialog) == true ? dialog.Picked : null;
    }

    /// <summary>Get Weight for an item measured at the time of sale; null when it is closed.</summary>
    public decimal? GetWeight(Product product, decimal unitPrice)
    {
        var dialog = new GetWeightWindow(product, unitPrice);
        return ShowModal(dialog) == true ? dialog.Weight : null;
    }

    /// <summary>Open Cash Register; gives the saved cash payment's number, or null when cancelled.</summary>
    public string? ShowOpenCashRegister(StoreData store, CashRegisterInfo register)
    {
        var dialog = new OpenCashRegisterWindow(store, register, () => PickDocumentNote(store, "Sales Invoice"));
        return ShowModal(dialog) == true ? dialog.SavedNumber : null;
    }

    /// <summary>Card tab "..." of Payment Gateway: a card terminal, or null when cancelled.</summary>
    public SetUpRecord? PickCardTerminal(StoreData store, Window? owner = null) => PaymentSpecs.Pick(store, PaymentSpecs.Terminals, owner ?? Owner);

    /// <summary>"Add Card For Payment" (tutorial D481); null when cancelled.</summary>
    public CardEntry? AddCardPayment(StoreData store, decimal pending, string percent, bool terminals)
    {
        var dialog = new AddPaymentWindow(card: true, pending, percent,
            owner => PickCardTerminal(store, owner) is { } t ? (t.Text("Name"), "") : null, canPick: terminals);
        return ShowModal(dialog) == true ? dialog.Card : null;
    }

    /// <summary>"Add Food Coupon For Payment" (tutorial D483); null when cancelled.</summary>
    public CouponEntry? AddCouponPayment(StoreData store, decimal pending)
    {
        var dialog = new AddPaymentWindow(card: false, pending, "0",
            owner => PaymentSpecs.Pick(store, PaymentSpecs.FoodCoupons, owner) is { } c ? (c.Text("Name"), c.Number("CommissionPercent").ToString("0.##")) : null, canPick: true);
        return ShowModal(dialog) == true ? dialog.Coupon : null;
    }

    /// <summary>Pay Now > Approved Pending > Agency Name "...": one of the finance agencies; null when cancelled.</summary>
    public string? PickFinanceAgency(StoreData store, string current)
    {
        var rows = store.Table(StoreData.HiddenTables.FinanceAgencies).Select(a => new NameRow(a.Text("Name"))).OrderBy(r => r.Name).ToList();
        var picker = new PickerWindow("Finance Agency Manager", [new ReportColumn("Agency Name", "Name", 300)], rows, o => ((NameRow)o).Name, current);
        return ShowModal(picker) == true ? picker.SelectedName : null;
    }

    /// <summary>Measuring Denomination for a measured item; null when it is closed.</summary>
    public MeasuringDenomination? Measure(string itemName, MeasuringDenomination current)
    {
        var dialog = new MeasuringDenominationWindow(itemName, current);
        return ShowModal(dialog) == true ? dialog.Result : null;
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
    public bool ExpressReturnable(string invoiceNumber, decimal total, decimal roundOff, out decimal received, out decimal returnable)
    {
        var dialog = new ExpressReturnableWindow(invoiceNumber, total, roundOff);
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

    public void ShowDashboard(StoreData store) => ShowModal(new DashboardWindow(store));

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
    public bool PrintInvoice(StoreData store, SavedInvoice invoice, (string Format, string Printer)? chosen = null)
    {
        if (Owner is not { } owner) return false;
        var report = chosen is { } pick ? store.Reports.Find(pick.Format) : null;
        if ((report is { HasLayout: true } ? report : ReportRunner.InvoiceReport(store, invoice.BusinessLocation)) is not { } layout)
        {
            MessageWindow.ShowWarning(owner, "Print", "There is no active sales invoice report with a layout. Activate one in Set-Up > Reports.");
            return false;
        }
        return ReportRunner.Print(owner, store, layout, invoice.Number,
            chosen is { Printer.Length: > 0 } to ? to.Printer : ReportPrinting.DefaultPrinter());
    }

    /// <summary>"Format And Printer Setting" of Pay Now > Save &amp; Print. Null when nothing is to be printed.</summary>
    public (string Format, string Printer)? AskFormatAndPrinter(StoreData store, string location)
    {
        var dialog = new FormatPrinterWindow(store, ReportRunner.InvoiceReport(store, location)?.Name ?? "", ReportPrinting.DefaultPrinter());
        return ShowModal(dialog) == true ? dialog.Choice : null;
    }

    /// <summary>
    /// Business Location > Additional Receipt Settings (tutorial D680): after a sale is printed, the second receipt goes to
    /// its own printer, as many times as set, asking first when "Ask to print every time" is on.
    /// </summary>
    public void PrintSecondReceipt(StoreData store, SavedInvoice invoice)
    {
        var location = store.LocationNamed(invoice.BusinessLocation);
        if (!location.PrintSecondReceipt) return;
        if (location.AskToPrintSecondReceipt && !Confirm("Confirm", "Do you want to print the second receipt?")) return;
        var printer = location.SecondReceiptPrinter == BusinessLocation.DefaultPrinterChoice ? "" : location.SecondReceiptPrinter;
        for (var copy = 0; copy < Math.Max(1, location.SecondReceiptCount); copy++)
            if (!PrintInvoice(store, invoice, (location.SecondReceiptFormat, printer))) break;
        PrintAdditionalReceipts(store, invoice);
    }

    /// <summary>
    /// Additional Receipt Printers (tutorial D377): every active one set to print with the invoice prints its copies on its own
    /// printer and format. A token printer is for Print Invoice As Token, not for the invoice.
    /// </summary>
    private void PrintAdditionalReceipts(StoreData store, SavedInvoice invoice)
    {
        foreach (var receipt in store.AdditionalReceiptPrinters.Where(r => r is { IsActive: true, IsPrintedWithInvoice: true, IsPrintAsToken: false }))
            for (var copy = 0; copy < Math.Max(1, receipt.PrintCount); copy++)
                if (!PrintInvoice(store, invoice, (receipt.PrintFormat, receipt.PrinterName))) break;
    }
}
