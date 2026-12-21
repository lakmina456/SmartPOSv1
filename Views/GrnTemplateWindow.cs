using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Item Template for Received Item Entry (tutorial D651 p2, New GRN > Create Excel Template for GRN): a bold prompt, the
/// two template radios each with its column list under it, and OK. Built in code, so it has no XAML file.
/// </summary>
public sealed class GrnTemplateWindow : DialogBase
{
    private readonly RadioButton _batch;

    public GrnTemplateWindow()
    {
        Title = "Item Template for Received Item Entry";
        SetResourceReference(FontFamilyProperty, "UiFont");
        var panel = new StackPanel { Margin = new Thickness(14, 12, 14, 12), Width = 520 };
        panel.Children.Add(new TextBlock
        {
            Text = "Please Select the Item Template, which you want to Create.", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10),
        });
        var simple = Option("Simple Item Template", ItemImport.GrnSimpleColumns);
        simple.IsChecked = true;
        _batch = Option("ItemTemplate with Batch", ItemImport.GrnBatchColumns);
        panel.Children.Add(simple);
        panel.Children.Add(_batch);

        var ok = new Button { Content = "OK (F8)", MinWidth = 80, IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 64, IsCancel = true, Margin = new Thickness(6, 12, 0, 0) };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;
    }

    protected override void Accept() => DialogResult = true;

    /// <summary>True when "ItemTemplate with Batch" is picked.</summary>
    public bool WithBatch => _batch.IsChecked == true;

    private static RadioButton Option(string caption, IReadOnlyList<string> columns)
    {
        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = caption, FontWeight = FontWeights.Bold });
        text.Children.Add(new TextBlock { Text = "[" + string.Join(", ", columns) + "]", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
        return new RadioButton { Content = text, GroupName = "GrnTemplate", Margin = new Thickness(0, 0, 0, 10), VerticalContentAlignment = VerticalAlignment.Top };
    }
}
