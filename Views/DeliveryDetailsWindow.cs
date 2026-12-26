using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Invoice Delivery Details (tutorial D410), asked by Mark As Delivered.</summary>
public sealed class DeliveryDetailsWindow : DialogBase
{
    private readonly TextBox _employee = new() { Width = 176, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly DateTimeBox _date = new() { Width = 202, ShowTime = true, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBox _receiver = new() { Width = 202, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly TextBox _note = new() { Width = 244, Height = 62, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

    private DeliveryDetailsWindow(StoreData store, SavedInvoice invoice)
    {
        SetResourceReference(StyleProperty, "DialogWindow");
        Title = "Invoice Delivery Details";
        Width = 500;
        SizeToContent = SizeToContent.Height;

        var row = store.DeliveryOf(invoice);
        _employee.Text = row?.Text("Employee") is { Length: > 0 } employee ? employee : invoice.SalesExecutive;
        _date.SetResourceReference(StyleProperty, "HdDatePicker");
        var now = DateTime.Now;
        _date.SelectedDate = now.Date;
        _date.Time = now.TimeOfDay;
        _receiver.Text = row?.Text("ReceiverName") ?? "";
        _note.Text = row?.Text("Note") ?? "";

        var lookup = new Button { Content = "...", Width = 24, Height = 21, Margin = new Thickness(2, 0, 0, 0) };
        lookup.SetResourceReference(StyleProperty, "LookupButton");
        lookup.Click += (_, _) =>
        {
            var picker = new EmployeeManagerWindow(store) { Owner = this };
            if (picker.ShowDialog() == true && picker.Picked is { } picked) _employee.Text = picked.Name;
        };
        var message = new Button { Content = "Pick\nMessage", Width = 70, Height = 62, Margin = new Thickness(4, 0, 0, 0) };
        message.SetResourceReference(StyleProperty, "PlainButton");
        message.Click += (_, _) =>
        {
            var picker = new DocumentNoteManagerWindow(store) { Owner = this };
            if (picker.ShowDialog() == true && picker.PickedNote is { } text) _note.Text = text;
        };

        var grid = new Grid { Margin = new Thickness(8, 14, 8, 4) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        void Row(string caption, params UIElement[] parts)
        {
            var index = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var label = new TextBlock { Text = caption, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 3, 10, 0), VerticalAlignment = VerticalAlignment.Top };
            var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) };
            foreach (var part in parts) line.Children.Add(part);
            Grid.SetRow(label, index);
            Grid.SetRow(line, index);
            Grid.SetColumn(line, 1);
            grid.Children.Add(label);
            grid.Children.Add(line);
        }
        Row("Employee :", _employee, lookup);
        Row("Invoice Delivery Date :", _date);
        Row("Receiver's Name :", _receiver);
        Row("Note :", _note, message);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 8, 8) };
        var create = new Button { Content = "Create (F8)", MinWidth = 86 };
        create.SetResourceReference(StyleProperty, "DialogButton");
        create.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 86, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(create);
        buttons.Children.Add(cancel);

        var root = new StackPanel();
        root.Children.Add(grid);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => _receiver.Focus();

        Save = () => store.DeliverInvoice(invoice, _employee.Text.Trim(), _date.Value, _receiver.Text.Trim(), _note.Text.Trim());
    }

    private Action Save { get; }

    protected override void Accept()
    {
        try
        {
            Save();
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
            return;
        }
        DialogResult = true;
    }

    /// <summary>Asks for the details and marks the invoice delivered. False when cancelled.</summary>
    public static bool Deliver(Window owner, StoreData store, SavedInvoice invoice) =>
        new DeliveryDetailsWindow(store, invoice) { Owner = owner }.ShowDialog() == true;
}
