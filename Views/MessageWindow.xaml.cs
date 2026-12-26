using System.Media;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace SmartPOSv1.Views;

/// <summary>
/// Info: the classic "i" icon (Information boxes). Question: the "?" icon (Confirm). Warning: the "!" icon.
/// Error: no icon, as the reference's Error box (button_audit 01/004). Plain: bold text and no icon, as the
/// "Change Business Location Warning Message" box (button_audit 02/014).
/// </summary>
public enum MessageKind { Info, Question, Warning, Error, Plain }

/// <summary>
/// Message box in the reference's style: regular text beside the classic Windows icon, sized to the text, one
/// button per choice centred below. "Yes" / "No" get access keys (Y / N), as the reference's underlined &amp;Yes / &amp;No.
/// </summary>
public partial class MessageWindow : Window
{
    public MessageWindow(string title, string message, MessageKind kind, IReadOnlyList<string> buttons, int defaultIndex)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
        // Callers that only pass a title of "Error" get the reference's Error box (no icon).
        if (kind == MessageKind.Info && title == "Error") kind = MessageKind.Error;
        // The Plain box (Change Business Location Warning Message, button_audit 02/014) is a form of its own in the original:
        // app icon and close button, bold Microsoft Sans Serif 8.25pt text, buttons 73 wide or 100 for a long caption
        // (73 / 100 / 73 for Hold Invoice / Cancel Invoice / Do Nothing), all measured on the capture.
        var plain = kind == MessageKind.Plain;
        if (plain)
        {
            MessageText.FontWeight = FontWeights.Bold;
            WindowStyle = WindowStyle.SingleBorderWindow;
            SetResourceReference(FontFamilyProperty, "UiFont");
            FontSize = 11;
            ((FrameworkElement)Content).Margin = new Thickness(22, 14, 22, 8);
            ButtonPanel.Margin = new Thickness(0, 25, 0, 0);
        }
        IconImage.Source = SystemIcon(kind);
        if (IconImage.Source is null)
        {
            IconImage.Visibility = Visibility.Collapsed;
            // Without an icon the original's text starts 8 px in (button_audit 01/004, measured).
            if (!plain) MessageText.Margin = new Thickness(3, 0, 1, 0);
        }

        var accessKeys = new Dictionary<Key, Button>();
        for (var i = 0; i < buttons.Count; i++)
        {
            var index = i;
            var caption = buttons[i];
            var button = new Button
            {
                // "_Yes" shows Y underlined when Alt is held, like the reference's &Yes.
                Content = caption is "Yes" or "No" ? "_" + caption : caption,
                Style = (Style)FindResource("PlainButton"),
                IsDefault = i == defaultIndex,
                IsCancel = buttons.Count == 1,
            };
            button.Height = 21;
            if (plain)
            {
                button.MinWidth = 0;
                button.Width = caption.Length > 12 ? 100 : 73;
                button.Margin = new Thickness(4, 0, 4, 0);
                button.Padding = new Thickness(0);
            }
            else
            {
                button.MinWidth = 0;
                button.Width = 62;
                button.Margin = new Thickness(3.5, 0, 3.5, 0);
                button.Padding = new Thickness(0);
            }
            button.Click += (_, _) => { Choice = index; DialogResult = true; };
            ButtonPanel.Children.Add(button);
            if (caption == "Yes") accessKeys[Key.Y] = button;
            if (caption == "No") accessKeys[Key.N] = button;
            if (i == defaultIndex) Loaded += (_, _) => button.Focus();
        }

        // The original's boxes have no system menu: no icon and no close button in the caption (Esc still answers).
        if (!plain) SourceInitialized += (_, _) =>
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GwlStyle, GetWindowLong(hwnd, GwlStyle) & ~WsSysMenu);
        };

        Loaded += (_, _) =>
        {
            switch (kind)
            {
                case MessageKind.Warning: SystemSounds.Exclamation.Play(); break;
                case MessageKind.Error: SystemSounds.Hand.Play(); break;
                case MessageKind.Question: SystemSounds.Question.Play(); break;
            }
        };
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                // Esc answers No on a Yes / No question (as a Windows message box), and closes any other box.
                if (accessKeys.TryGetValue(Key.N, out var no)) Choice = ButtonPanel.Children.IndexOf(no);
                DialogResult = false;
                e.Handled = true;
                return;
            }
            // Y / N press Yes / No without Alt, as in a Windows message box.
            if ((Keyboard.Modifiers & ~ModifierKeys.Alt) == ModifierKeys.None && accessKeys.TryGetValue(e.Key, out var target))
            {
                Choice = ButtonPanel.Children.IndexOf(target);
                DialogResult = true;
                e.Handled = true;
            }
        };
    }

    /// <summary>Index of the button pressed, or -1 when the window was closed another way.</summary>
    public int Choice { get; private set; } = -1;

    /// <summary>One-button information message owned by another dialog.</summary>
    public static void ShowInfo(Window owner, string title, string message) =>
        new MessageWindow(title, message, MessageKind.Info, ["OK"], 0) { Owner = owner }.ShowDialog();

    /// <summary>Warning message owned by another dialog (an action that cannot be done).</summary>
    public static void ShowWarning(Window owner, string title, string message) =>
        new MessageWindow(title, message, MessageKind.Warning, ["OK"], 0) { Owner = owner }.ShowDialog();

    /// <summary>Yes / No question owned by another dialog. Yes is the default button, as in the reference (02/007).</summary>
    public static bool Confirm(Window owner, string title, string message)
    {
        var window = new MessageWindow(title, message, MessageKind.Question, ["Yes", "No"], 0) { Owner = owner };
        window.ShowDialog();
        return window.Choice == 0;
    }

    /// <summary>
    /// The original's question before an import (Upload Items, Import Custom Field Definitions): back up first? True when the
    /// user goes on with Yes or No.
    /// </summary>
    public static bool ConfirmBulkChange(Window owner)
    {
        var warn = new MessageWindow("Warning",
            "This functionality makes bulk changes to your data.\n\nWe suggest that you backup your database before making bulk changes to your data. Do you want to backup your database now?",
            MessageKind.Plain, ["Yes", "No", "Cancel"], 0) { Owner = owner };
        warn.ShowDialog();
        if (warn.Choice is not (0 or 1)) return false;
        if (warn.Choice == 0) ShowInfo(owner, "Backup Database", "Backing up the database is not built yet.");
        return true;
    }

    // ---- The classic Windows icons (not Segoe MDL2, which older Windows lacks; ui-review 5.7) ----

    private const int GwlStyle = -16, WsSysMenu = 0x00080000;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int index, int value);

    private const int IdiQuestion = 32514, IdiExclamation = 32515, IdiAsterisk = 32516;

    [DllImport("user32.dll")]
    private static extern IntPtr LoadIcon(IntPtr instance, IntPtr iconName);

    private static BitmapSource? SystemIcon(MessageKind kind)
    {
        var id = kind switch
        {
            MessageKind.Info => IdiAsterisk,
            MessageKind.Question => IdiQuestion,
            MessageKind.Warning => IdiExclamation,
            _ => 0,
        };
        if (id == 0) return null;
        try
        {
            var handle = LoadIcon(IntPtr.Zero, (IntPtr)id);
            return handle == IntPtr.Zero ? null
                : Imaging.CreateBitmapSourceFromHIcon(handle, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(32, 32));
        }
        catch (Exception)
        {
            return null;   // no icon rather than no message
        }
    }
}
