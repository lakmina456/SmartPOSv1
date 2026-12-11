using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SmartPOSv1.Views;

public enum MessageKind { Info, Question, Warning }

/// <summary>Small prompt with a bold message and one button per choice.</summary>
public partial class MessageWindow : Window
{
    public MessageWindow(string title, string message, MessageKind kind, IReadOnlyList<string> buttons, int defaultIndex)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
        (GlyphText.Text, GlyphText.Foreground) = kind switch
        {
            MessageKind.Warning => ("", new SolidColorBrush(Color.FromRgb(0xE0, 0x8A, 0x00))),
            MessageKind.Question => ("", new SolidColorBrush(Color.FromRgb(0x00, 0x5A, 0xB5))),
            _ => ("", new SolidColorBrush(Color.FromRgb(0x00, 0x5A, 0xB5))),
        };

        for (var i = 0; i < buttons.Count; i++)
        {
            var index = i;
            var button = new Button
            {
                Content = buttons[i],
                Style = (Style)FindResource("PlainButton"),
                IsDefault = i == defaultIndex,
                IsCancel = buttons.Count == 1,
            };
            button.Click += (_, _) => { Choice = index; DialogResult = true; };
            ButtonPanel.Children.Add(button);
            if (i == defaultIndex) Loaded += (_, _) => button.Focus();
        }

        if (kind == MessageKind.Warning) Loaded += (_, _) => SystemSounds.Exclamation.Play();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key != System.Windows.Input.Key.Escape) return;
            DialogResult = false;
            e.Handled = true;
        };
    }

    /// <summary>Index of the button pressed, or -1 when the window was closed another way.</summary>
    public int Choice { get; private set; } = -1;

    /// <summary>One-button information message owned by another dialog.</summary>
    public static void ShowInfo(Window owner, string title, string message) =>
        new MessageWindow(title, message, MessageKind.Info, ["OK"], 0) { Owner = owner }.ShowDialog();
}
