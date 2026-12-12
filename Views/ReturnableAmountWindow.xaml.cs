namespace SmartPOSv1.Views;

/// <summary>Returnable Amount (05_Test_Sale_Workflow/0045): the change to hand back after a Pay Now save.</summary>
public partial class ReturnableAmountWindow : DialogBase
{
    public ReturnableAmountWindow(string number, decimal finalTotal, decimal received, decimal returnable)
    {
        InitializeComponent();
        NumberText.Text = number;
        TotalText.Text = Format(finalTotal);
        ReceivedText.Text = Format(received);
        ReturnableText.Text = Format(returnable);
    }

    protected override void Accept() => DialogResult = true;
}
