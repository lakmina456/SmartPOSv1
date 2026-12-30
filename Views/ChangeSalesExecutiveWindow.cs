using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Change Sales Executive (tutorial D168): the invoice number, an executive picked from the employees, OK / Cancel.</summary>
public sealed class ChangeSalesExecutiveWindow : DialogBase
{
    private readonly TextBox _executive = new() { Width = 190, Height = 22, IsReadOnly = true, VerticalContentAlignment = VerticalAlignment.Center };

    public ChangeSalesExecutiveWindow(StoreData store, SavedInvoice invoice, string? current = null)
    {
        Title = "Change Sales Executive";
        _executive.Text = current ?? invoice.SalesExecutive;

        var pick = new Button { Content = "...", Width = 26, Margin = new Thickness(4, 0, 0, 0) };
        pick.SetResourceReference(StyleProperty, "WinButton");
        pick.Click += (_, _) =>
        {
            var picker = new EmployeeManagerWindow(store) { Owner = this };
            if (picker.ShowDialog() == true && picker.Picked is { } employee) _executive.Text = employee.Name;
        };

        var ok = new Button { Content = "OK (F8)", MinWidth = 64 };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 64, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");

        StackPanel Row(params UIElement[] parts)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            foreach (var part in parts) row.Children.Add(part);
            return row;
        }
        TextBlock Label(string text) => new() { Text = text, Width = 110, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };

        var root = new StackPanel { Margin = new Thickness(12) };
        root.Children.Add(Row(Label("Invoice No. :"), new TextBlock { Text = invoice.Number, VerticalAlignment = VerticalAlignment.Center }));
        root.Children.Add(Row(Label("Sales Executive :"), _executive, pick));
        var buttons = Row(ok, cancel);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => pick.Focus();
    }

    /// <summary>The executive picked, after OK.</summary>
    public string Executive => _executive.Text;

    protected override void Accept() => DialogResult = true;
}
