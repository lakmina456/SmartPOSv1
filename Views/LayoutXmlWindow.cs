using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// The layout XML of a report, from the Report Layout Designer's menu:
/// - Show Layout XML (14_Reports/0108, 0109): the XML read-only, with OK;
/// - Set Layout XML, "Layout Xml Input Form" (15_XML4_Invoice_Format_Test/0122, 0123, 0238): a small resizable box to
///   paste XML into, with OK / Cancel. OK checks the XML is a layout (a Report element) before it is taken.
/// F8 = OK. Built in code, so it has no XAML file.
/// </summary>
public sealed class LayoutXmlWindow : DialogBase
{
    private readonly TextBox _text;
    private readonly bool _editable;

    public LayoutXmlWindow(string xml, bool editable)
    {
        _editable = editable;
        Title = editable ? "Layout Xml Input Form" : "Layout Xml";
        SizeToContent = SizeToContent.Manual;
        ResizeMode = ResizeMode.CanResizeWithGrip;
        Width = editable ? 330 : 640;
        Height = editable ? 190 : 520;
        MinWidth = 260;
        MinHeight = 150;

        _text = new TextBox
        {
            Text = xml,
            IsReadOnly = !editable,
            AcceptsReturn = true,
            AcceptsTab = true,
            TextWrapping = editable ? TextWrapping.Wrap : TextWrapping.NoWrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            FontFamily = new FontFamily("Consolas, Courier New"),
            FontSize = 12,
            Margin = new Thickness(4, 4, 4, 0),
        };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(4, 6, 4, 6) };
        var ok = new Button { Content = "OK", MinWidth = 75, IsDefault = !editable };
        ok.SetResourceReference(StyleProperty, "PlainButton");
        ok.Click += Accept_Click;
        buttons.Children.Add(ok);
        if (editable)
        {
            var cancel = new Button { Content = "Cancel", MinWidth = 75, IsCancel = true };
            cancel.SetResourceReference(StyleProperty, "PlainButton");
            buttons.Children.Add(cancel);
        }
        else
        {
            ok.IsCancel = true;
        }

        var root = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Bottom);
        root.Children.Add(buttons);
        root.Children.Add(_text);
        Content = root;
        Loaded += (_, _) =>
        {
            _text.Focus();
            if (editable) _text.SelectAll();
        };
    }

    /// <summary>The XML typed or pasted (Set Layout XML), checked to be a layout.</summary>
    public LayoutDocument? Layout { get; private set; }

    protected override void Accept()
    {
        if (!_editable)
        {
            DialogResult = true;
            return;
        }
        try
        {
            Layout = LayoutDocument.Parse(_text.Text);
            DialogResult = true;
        }
        catch (LayoutException ex)
        {
            MessageWindow.ShowWarning(this, Title, ex.Message);
        }
    }
}
