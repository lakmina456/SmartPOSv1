using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// Login window in the original layout (PDF 016): logo, product name, User Name, Password, OK, Cancel.
/// Brand is SmartPOS v1 with our cart logo. Cancel closes the app at startup, or returns to billing on Switch User.
/// </summary>
public sealed class LoginWindow : Window
{
    private readonly LoginService _login;
    private readonly TextBox _user;
    private readonly PasswordBox _password;

    public string? LoginName { get; private set; }

    public LoginWindow(LoginService login, bool switchUser, string? currentLogin = null)
    {
        _login = login;
        SetResourceReference(StyleProperty, "LoginWindow");
        WindowStartupLocation = switchUser ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
        ShowInTaskbar = !switchUser;
        ResizeMode = ResizeMode.NoResize;

        var root = new Grid { Margin = new Thickness(18, 16, 18, 16) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(8) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(16) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var header = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        header.Children.Add(new Image
        {
            Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Toolbar/logo_round.png")),
            Width = 56,
            Height = 56,
            Margin = new Thickness(0, 0, 10, 0),
        });
        var title = new TextBlock { Text = "SmartPOS v1" };
        title.SetResourceReference(StyleProperty, "LoginProductName");
        header.Children.Add(title);
        root.Children.Add(header);

        var userRow = FieldRow("User Name:", out _user, password: false);
        Grid.SetRow(userRow, 2);
        root.Children.Add(userRow);
        if (!string.IsNullOrWhiteSpace(currentLogin)) _user.Text = currentLogin;

        PasswordBox passwordBox;
        var passRow = FieldRow("Password:", out passwordBox);
        _password = passwordBox;
        Grid.SetRow(passRow, 4);
        root.Children.Add(passRow);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        var ok = new Button { Content = "OK", IsDefault = true };
        ok.SetResourceReference(StyleProperty, "LoginButton");
        ok.Click += (_, _) => Submit();
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "LoginButton");
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        Grid.SetRow(buttons, 6);
        root.Children.Add(buttons);

        Content = root;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F8 && Keyboard.Modifiers == ModifierKeys.None)
            {
                Submit();
                e.Handled = true;
            }
        };
        Loaded += (_, _) =>
        {
            _user.Focus();
            _user.SelectAll();
        };
    }

    private void Submit()
    {
        var attempt = _login.TryLogin(_user.Text, _password.Password);
        if (attempt.Success)
        {
            LoginName = attempt.LoginName;
            DialogResult = true;
            return;
        }

        var invalidPassword = attempt.Error == LoginService.InvalidPassword;
        var box = new MessageWindow("Error", attempt.Error ?? LoginService.InvalidPassword, MessageKind.Error,
            [invalidPassword ? "Close" : "OK"], 0) { Owner = this };
        box.ShowDialog();
        _password.Clear();
        _password.Focus();

        if (attempt.OfferRecovery &&
            MessageWindow.Confirm(this, "Confirm", "Did you forget your password ?"))
        {
            new ResetAdminPasswordWindow(_login) { Owner = this }.ShowDialog();
        }
    }

    private static Grid FieldRow(string caption, out TextBox box, bool password)
    {
        box = new TextBox();
        box.SetResourceReference(StyleProperty, "LoginField");
        return Place(caption, box);
    }

    private static Grid FieldRow(string caption, out PasswordBox box)
    {
        box = new PasswordBox();
        box.SetResourceReference(StyleProperty, "LoginPasswordField");
        return Place(caption, box);
    }

    private static Grid Place(string caption, UIElement field)
    {
        var row = new Grid { HorizontalAlignment = HorizontalAlignment.Center };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var label = new TextBlock { Text = caption };
        label.SetResourceReference(StyleProperty, "LoginLabel");
        row.Children.Add(label);
        Grid.SetColumn(field, 1);
        row.Children.Add(field);
        return row;
    }
}
