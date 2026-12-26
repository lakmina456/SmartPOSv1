using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Advance Booking Delivery Details (tutorial D265 step 7), asked by Save Booking.</summary>
public sealed class BookingDeliveryWindow : DialogBase
{
    private readonly DateTimeBox _date = new() { Width = 200, ShowTime = true, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly CheckBox _exact = new() { Content = "On Exact Date", Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBox _mode = new() { Width = 260, Height = 21, VerticalContentAlignment = VerticalAlignment.Center };

    public BookingDeliveryWindow(StoreData store, BookingDelivery? current)
    {
        SetResourceReference(StyleProperty, "DialogWindow");
        Title = "Advance Booking Delivery Details";
        Width = 440;
        SizeToContent = SizeToContent.Height;

        _date.SetResourceReference(StyleProperty, "HdDatePicker");
        var by = current?.By ?? DateTime.Now;
        _date.SelectedDate = by.Date;
        _date.Time = by.TimeOfDay;
        _exact.IsChecked = current?.ExactDate == true;
        _mode.Text = current?.Mode ?? "";

        var lookup = new Button { Content = "...", Width = 24, Height = 21, Margin = new Thickness(4, 0, 0, 0) };
        lookup.SetResourceReference(StyleProperty, "LookupButton");
        lookup.Click += (_, _) =>
        {
            var used = store.AdvanceBookings.Select(r => r.Text("DeliveryMode")).Where(m => m.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).Order().ToList();
            var picker = new PickerWindow("Delivery Mode", [new ReportColumn("Delivery Mode", nameof(Mode.Name), 260)],
                used.Select(m => new Mode(m)).ToList(), o => ((Mode)o).Name, _mode.Text) { Owner = this };
            if (picker.ShowDialog() == true && picker.SelectedName is { } picked) _mode.Text = picked;
        };

        var ok = new Button { Content = "OK", Width = 84, Height = 24, Margin = new Thickness(0, 0, 8, 0) };
        ok.SetResourceReference(StyleProperty, "GreenOkButton");
        ok.Click += (_, _) => Accept();
        var cancel = new Button { Content = "Cancel", Width = 84, Height = 24, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "GreenOkButton");

        StackPanel Line(string caption, params UIElement[] parts)
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) };
            line.Children.Add(new TextBlock { Text = caption, Width = 104, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center });
            foreach (var part in parts) line.Children.Add(part);
            return line;
        }
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        var panel = new StackPanel { Margin = new Thickness(8, 14, 12, 8) };
        panel.Children.Add(Line("Deliver By Date :", _date, _exact));
        panel.Children.Add(Line("Delivery Mode :", _mode, lookup));
        panel.Children.Add(buttons);
        Content = panel;
    }

    public BookingDelivery? Result { get; private set; }

    protected override void Accept()
    {
        if (_date.SelectedDate is null)
        {
            MessageWindow.ShowWarning(this, Title, "Enter the Deliver By Date.");
            return;
        }
        Result = new BookingDelivery(_date.Value, _exact.IsChecked == true, _mode.Text.Trim());
        DialogResult = true;
    }

    private sealed record Mode(string Name);
}
