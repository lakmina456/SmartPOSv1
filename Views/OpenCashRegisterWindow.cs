using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// "Open Cash Register" (tool strip; tutorial D628, live original Q22_08): Transaction Number, Date, Paying To, Cash Amount,
/// Note with Pick Message, Save / Cancel. Saving pays the amount out of this register and prints nothing, as the original.
/// </summary>
public sealed class OpenCashRegisterWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly CashRegisterInfo _register;
    private readonly TextBox _account, _amount, _note;

    public OpenCashRegisterWindow(StoreData store, CashRegisterInfo register, Func<string?> pickNote)
    {
        _store = store;
        _register = register;
        Title = "Open Cash Register";
        _account = FormBits.Box(230, readOnly: true);
        _amount = FormBits.Box(230);
        _amount.TextAlignment = TextAlignment.Right;
        Infrastructure.AmountEntry.Attach(_amount, decimals: true);
        _note = FormBits.Box(230);
        _note.Height = 60;
        _note.AcceptsReturn = true;
        _note.TextWrapping = TextWrapping.Wrap;
        _note.VerticalContentAlignment = VerticalAlignment.Top;

        var panel = new StackPanel { Margin = new Thickness(14, 12, 14, 12) };
        panel.Children.Add(Row("Transaction Number :", new TextBlock { Text = store.PeekCashPaymentNumber(register.Location), VerticalAlignment = VerticalAlignment.Center }));
        panel.Children.Add(Row("Date :", new TextBlock { Text = DateFormatting.Stamp(DateTime.Now, "dd/MM/yyyy"), VerticalAlignment = VerticalAlignment.Center }));
        panel.Children.Add(Row("Paying To :", _account, FormBits.Dots((_, _) => PickAccount())));
        panel.Children.Add(Row("Cash Amount :", _amount));
        var message = new Button { Content = "Pick Message", Margin = new Thickness(6, 0, 0, 0), Padding = new Thickness(6, 2, 6, 2) };
        message.SetResourceReference(StyleProperty, "WinButton");
        message.Click += (_, _) => { if (pickNote() is { } note) _note.Text = note; };
        panel.Children.Add(Row("Note :", _note, message));

        var save = FormBits.Green("Save", 70, Accept_Click);
        var cancel = FormBits.Green("Cancel", 70, (_, _) => { }, cancel: true);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;
        SizeToContent = SizeToContent.WidthAndHeight;
        Loaded += (_, _) => _amount.Focus();
    }

    /// <summary>Number of the saved cash payment.</summary>
    public string? SavedNumber { get; private set; }

    private void PickAccount()
    {
        var accounts = _store.BillingPayoutAccounts().Select(a => new NameRow(a)).ToList();
        var picker = new PickerWindow("Financial Account Manager", [new ReportColumn("Account Name", "Name", 300)], accounts,
            o => ((NameRow)o).Name, _account.Text) { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedName is { } name) _account.Text = name;
    }

    protected override void Accept()
    {
        if (_account.Text.Length == 0) { Refuse("Select the account you are paying to."); return; }
        if (!decimal.TryParse(_amount.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
        {
            Refuse("Cash Amount must be more than zero.");
            return;
        }
        try { SavedNumber = _store.SaveCashPayment(_register, _account.Text, amount, _note.Text, DateTime.Now); }
        catch (InvalidOperationException ex) { Refuse(ex.Message); return; }
        DialogResult = true;
    }

    private void Refuse(string why) => MessageWindow.ShowWarning(this, Title, why);

    private static StackPanel Row(string label, params UIElement[] items)
    {
        var row = FormBits.Line([FormBits.Label(label, 130), .. items]);
        row.Margin = new Thickness(0, 3, 0, 3);
        return row;
    }
}
