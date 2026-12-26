using System.Windows;
using System.Windows.Input;

namespace SmartPOSv1.Views;

/// <summary>
/// Express Pay (F5) Returnable Amount: enter cash received before the invoice is saved.
/// Reference: behaviour_map/24_Express_Pay (020_returnable_amount.png).
/// </summary>
public partial class ExpressReturnableWindow : DialogBase
{
    private readonly decimal _finalTotal;

    public ExpressReturnableWindow(string invoiceNumber, decimal total, decimal roundOff)
    {
        InitializeComponent();
        _finalTotal = total + roundOff;
        NumberText.Text = invoiceNumber;
        BeforeRoundOffText.Text = Format(total);
        RoundOffText.Text = Format(roundOff);
        FinalTotalText.Text = Format(_finalTotal);
        ReturnableText.Text = Format(0);
        PreviewKeyDown += OnPreviewKeyDown;
    }

    /// <summary>Cash received when OK succeeded.</summary>
    public decimal Received { get; private set; }

    /// <summary>Change due (Received − Final Total), zero when equal.</summary>
    public decimal Returnable { get; private set; }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.P && Keyboard.Modifiers == ModifierKeys.Control)
        {
            FillReceived();
            e.Handled = true;
        }
    }

    private void FillReceived_Click(object sender, RoutedEventArgs e) => FillReceived();

    private void FillReceived()
    {
        ReceivedBox.Text = Format(_finalTotal);
        ReceivedBox.SelectAll();
        ReceivedBox.Focus();
        UpdateReturnable();
    }

    private void Received_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) =>
        UpdateReturnable();

    private void UpdateReturnable()
    {
        if (!TryParseAmount(ReceivedBox.Text, out var received))
        {
            ReturnableText.Text = Format(0);
            return;
        }
        ReturnableText.Text = Format(Math.Max(0, received - _finalTotal));
    }

    protected override void Accept()
    {
        if (!TryParseAmount(ReceivedBox.Text.Trim().Length == 0 ? "0" : ReceivedBox.Text, out var received))
        {
            MessageWindow.ShowInfo(this, "Error", "Received amount cannot be less than final invoice total.");
            ReceivedBox.Focus();
            return;
        }
        if (received < _finalTotal)
        {
            MessageWindow.ShowInfo(this, "Error", "Received amount cannot be less than final invoice total.");
            ReceivedBox.Focus();
            return;
        }
        Received = received;
        Returnable = received - _finalTotal;
        DialogResult = true;
    }
}
