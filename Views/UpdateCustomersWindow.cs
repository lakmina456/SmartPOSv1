using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Updating Customer (tutorial D692): cuts the stored mobile numbers and lists what was changed and what was not.</summary>
public sealed class UpdateCustomersWindow : DialogBase
{
    public UpdateCustomersWindow(StoreData store, int length)
    {
        Title = "Updating Customer";
        SizeToContent = SizeToContent.Manual;
        Width = 820;
        Height = 480;

        var root = new Grid { Margin = new Thickness(10) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition());
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var head = new TextBlock { Margin = new Thickness(0, 0, 0, 8) };
        root.Children.Add(head);

        var panes = new Grid();
        panes.ColumnDefinitions.Add(new ColumnDefinition());
        panes.ColumnDefinitions.Add(new ColumnDefinition());
        var log = ChangeItemNameWindow.Pane("TemplateResultBrush");
        var errors = ChangeItemNameWindow.Pane(null);
        errors.Foreground = Brushes.Red;
        errors.Margin = new Thickness(4, 0, 0, 0);
        Grid.SetColumn(errors, 1);
        panes.Children.Add(log);
        panes.Children.Add(errors);
        Grid.SetRow(panes, 1);
        root.Children.Add(panes);

        var close = new Button { Content = "Close", MinWidth = 75, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        close.SetResourceReference(StyleProperty, "DialogButton");
        Grid.SetRow(close, 2);
        root.Children.Add(close);
        Content = root;

        Loaded += (_, _) =>
        {
            try
            {
                store.ShortenMobileNumbers(length, line => log.AppendText(line + "\n"), line => errors.AppendText(line + "\n"));
                head.Text = "Done the Update of Existing Customer Mobile Numbers.";
            }
            catch (InvalidOperationException ex) { errors.AppendText(ex.Message + "\n"); }
            close.Focus();
        };
    }

    protected override void Accept() => Close();
}
