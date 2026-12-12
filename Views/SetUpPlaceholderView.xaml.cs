using System.Windows.Controls;
using System.Windows.Media.Imaging;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>Content of a Set-Up function that is not built yet (see reports/setup-hub-gap-list.md).</summary>
public partial class SetUpPlaceholderView : UserControl
{
    public SetUpPlaceholderView(SetUpModule module)
    {
        InitializeComponent();
        CaptionText.Text = module.Caption;
        Picture.Source = new BitmapImage(new Uri($"pack://application:,,,{module.Icon}"));
    }
}
