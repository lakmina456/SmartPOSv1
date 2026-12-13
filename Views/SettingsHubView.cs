using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Set-Up &gt; Settings hub (p3_07_Settings): 3-column tile grid of settings children.
/// Each tile opens an Information shell until Wave D builds the child screens.
/// </summary>
public sealed class SettingsHubView : UserControl, ISetUpPage
{
    private static readonly (string Id, string Caption)[] Tiles =
    [
        ("invoice", "Invoice"), ("printer", "Printer"), ("currency", "Currency"),
        ("technical", "Technical"), ("general", "General"), ("date_settings", "Date Settings"),
        ("backup", "Backup"), ("email", "Email"), ("weighing_scale", "Weighing Scale"),
        ("code_format", "Code Format"), ("fa_fields", "FA Fields"), ("item_fields", "Item Fields"),
        ("customer_fields", "Customer Fields"), ("supplier_fields", "Supplier Fields"),
        ("customer_item_fields", "Customer Item Fields"),
        ("rearrange", "Rearrange"), ("cloud_settings", "Cloud Settings"), ("pole_display", "Pole Display"),
        ("user_interface", "User Interface"), ("online_shop", "Online Shop"), ("fa_setting", "FA Setting"),
        ("category_tree", "Category Tree"), ("sms_settings", "SMS Settings"),
        ("appointment_fields", "Appointment Fields"),
        ("additional_licenses", "Additional Licenses"), ("employee_fields", "Employee Fields"),
        ("time_token", "Time Token"),
    ];

    private readonly SetUpContext _context;

    public SettingsHubView(SetUpContext context)
    {
        _context = context;
        FontFamily = (FontFamily)FindResource("UiFont");
        FontSize = 11;
        Background = Brushes.White;
        Focusable = true;

        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(12, 10, 12, 10) };
        var grid = new UniformGrid { Columns = 3, Rows = 9 };
        foreach (var (id, caption) in Tiles)
        {
            var button = new Button
            {
                Content = BuildTileContent(caption),
                Margin = new Thickness(6),
                Height = 48,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Tag = caption,
                ToolTip = caption,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xA0, 0xA0, 0xA0)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4, 8, 4),
            };
            button.Click += Setting_Click;
            grid.Children.Add(button);
        }
        scroll.Content = grid;
        Content = scroll;
    }

    private Window Owner => Window.GetWindow(this)!;

    public void Refresh() { }

    private static FrameworkElement BuildTileContent(string caption)
    {
        var row = new DockPanel();
        var icon = new Border
        {
            Width = 28,
            Height = 28,
            Background = new SolidColorBrush(Color.FromRgb(0x2F, 0x6F, 0xB8)),
            Margin = new Thickness(0, 0, 10, 0),
            Child = new TextBlock
            {
                Text = caption.Length > 0 ? caption[..1].ToUpperInvariant() : "?",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };
        DockPanel.SetDock(icon, Dock.Left);
        row.Children.Add(icon);
        row.Children.Add(new TextBlock
        {
            Text = caption,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 13,
        });
        return row;
    }

    private void Setting_Click(object sender, RoutedEventArgs e)
    {
        var caption = (sender as FrameworkElement)?.Tag as string ?? "Settings";
        MessageWindow.ShowInfo(Owner, caption,
            $"{caption} settings open when that Settings child screen is built.");
        _ = _context; // keep context for future child pages that need Store/Register
    }
}
