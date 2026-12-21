using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>
/// First-run onboard: company and shop name, address, and the Admin password. Not a product activation screen.
/// GST No and the rest of Edit Business Location stay on that later screen.
/// </summary>
public sealed class OnboardWindow : DialogBase
{
    private readonly StoreData _store;
    private readonly TextBox _company;
    private readonly TextBox _shop;
    private readonly TextBox _address1;
    private readonly TextBox _address2;
    private readonly TextBox _city;
    private readonly TextBox _phone;
    private readonly PasswordBox _password;
    private readonly PasswordBox _confirm;
    private readonly TextBlock _status;

    public string? RecoveryCode { get; private set; }

    public OnboardWindow(StoreData store)
    {
        _store = store;
        Title = "Onboard";
        Width = 460;
        SizeToContent = SizeToContent.Height;
        var location = store.Locations[0];

        var root = new StackPanel { Margin = new Thickness(14) };
        root.Children.Add(Hint("Enter the business name and address. This is shown on the billing screen."));
        _company = AddField(root, "Company Name", location.CompanyName);
        _shop = AddField(root, "Shop Name (Business Location)", location.ShopName);
        _address1 = AddField(root, "Address Line 1", location.Address1);
        _address2 = AddField(root, "Address Line 2", location.Address2);
        _city = AddField(root, "City", location.City);
        _phone = AddField(root, "Phone No", location.Phone);
        root.Children.Add(Hint("Set the Admin password. There is no published default password."));
        _password = AddPassword(root, "Admin Password");
        _confirm = AddPassword(root, "Confirm Password");
        _status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 8),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11,
            Foreground = System.Windows.Media.Brushes.DarkRed,
        };
        root.Children.Add(_status);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var ok = new Button { Content = "Update (F8)", MinWidth = 100, Margin = new Thickness(0, 0, 6, 0), IsDefault = true };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 70, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => _company.Focus();
    }

    protected override void Accept()
    {
        if (_password.Password != _confirm.Password)
        {
            _status.Text = "The two passwords are not the same.";
            return;
        }
        try
        {
            RecoveryCode = OnboardService.Apply(_store, _company.Text, _shop.Text, _address1.Text, _address2.Text,
                _city.Text, _phone.Text, _password.Password);
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
            return;
        }

        var shown = new RecoveryCodeWindow(RecoveryCode) { Owner = this };
        shown.ShowDialog();
        DialogResult = true;
    }

    private static TextBlock Hint(string text) => new()
    {
        Text = text,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 0, 0, 8),
        FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
        FontSize = 11.5,
    };

    private static TextBox AddField(StackPanel root, string caption, string value)
    {
        root.Children.Add(new TextBlock
        {
            Text = caption,
            Margin = new Thickness(0, 4, 0, 2),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11.5,
        });
        var box = new TextBox { Text = value, Height = 22, Margin = new Thickness(0, 0, 0, 2), VerticalContentAlignment = VerticalAlignment.Center };
        box.SetResourceReference(StyleProperty, "EntryTextBox");
        root.Children.Add(box);
        return box;
    }

    private static PasswordBox AddPassword(StackPanel root, string caption)
    {
        root.Children.Add(new TextBlock
        {
            Text = caption,
            Margin = new Thickness(0, 4, 0, 2),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11.5,
        });
        var box = new PasswordBox { Height = 22, Margin = new Thickness(0, 0, 0, 2), VerticalContentAlignment = VerticalAlignment.Center };
        root.Children.Add(box);
        return box;
    }
}

/// <summary>Shows the one-time Admin recovery code after onboard.</summary>
public sealed class RecoveryCodeWindow : DialogBase
{
    public RecoveryCodeWindow(string code)
    {
        Title = "Admin Recovery Code";
        Width = 440;
        SizeToContent = SizeToContent.Height;
        var root = new StackPanel { Margin = new Thickness(14) };
        root.Children.Add(new TextBlock
        {
            Text = "Keep this recovery code in a safe place. It is shown only once. Use it to reset the Admin password. It is not a license key.",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 10),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 12,
        });
        root.Children.Add(new TextBox
        {
            Text = code,
            IsReadOnly = true,
            Height = 28,
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 12),
        });
        var ok = new Button { Content = "OK (F8)", MinWidth = 90, HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        root.Children.Add(ok);
        Content = root;
    }

    protected override void Accept() => DialogResult = true;
}

/// <summary>Reset Admin Password with the onboard recovery code. No license field.</summary>
public sealed class ResetAdminPasswordWindow : DialogBase
{
    private readonly LoginService _login;
    private readonly TextBox _code;
    private readonly PasswordBox _password;
    private readonly PasswordBox _confirm;

    public ResetAdminPasswordWindow(LoginService login)
    {
        _login = login;
        Title = "Reset Admin Password";
        Width = 400;
        SizeToContent = SizeToContent.Height;
        var root = new StackPanel { Margin = new Thickness(14) };
        root.Children.Add(Label("Recovery Code"));
        _code = new TextBox { Height = 22, Margin = new Thickness(0, 0, 0, 6) };
        _code.SetResourceReference(StyleProperty, "EntryTextBox");
        root.Children.Add(_code);
        root.Children.Add(Label("New Password"));
        _password = new PasswordBox { Height = 22, Margin = new Thickness(0, 0, 0, 6) };
        root.Children.Add(_password);
        root.Children.Add(Label("Confirm Password"));
        _confirm = new PasswordBox { Height = 22, Margin = new Thickness(0, 0, 0, 10) };
        root.Children.Add(_confirm);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var ok = new Button { Content = "OK (F8)", MinWidth = 90, Margin = new Thickness(0, 0, 6, 0), IsDefault = true };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 70, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => _code.Focus();
    }

    protected override void Accept()
    {
        if (_login.ResetAdminPassword(this, _code.Text, _password.Password, _confirm.Password))
            DialogResult = true;
    }

    private static TextBlock Label(string text) => new()
    {
        Text = text,
        Margin = new Thickness(0, 2, 0, 2),
        FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
        FontSize = 11.5,
    };
}

/// <summary>
/// Password Change, opened by Yes on the start-up "Password change" question (setting "Warn To Change Admin Password", D698 p3):
/// Login Id (read-only), Password, Re-Type Password, Show Password, Save, Cancel.
/// </summary>
public sealed class ChangeAdminPasswordWindow : DialogBase
{
    private readonly LoginService _login;
    private readonly PasswordBox _password = new() { Height = 22, Margin = new Thickness(0, 0, 0, 6) };
    private readonly PasswordBox _confirm = new() { Height = 22, Margin = new Thickness(0, 0, 0, 6) };
    private readonly TextBox _passwordText = new() { Height = 22, Margin = new Thickness(0, 0, 0, 6), Visibility = Visibility.Collapsed };
    private readonly TextBox _confirmText = new() { Height = 22, Margin = new Thickness(0, 0, 0, 6), Visibility = Visibility.Collapsed };

    public ChangeAdminPasswordWindow(LoginService login, string loginName)
    {
        _login = login;
        Title = "Password Change";
        Width = 360;
        SizeToContent = SizeToContent.Height;
        var root = new StackPanel { Margin = new Thickness(14) };
        root.Children.Add(Label("Login Id"));
        var id = new TextBox { Text = loginName, IsReadOnly = true, Height = 22, Margin = new Thickness(0, 0, 0, 6) };
        id.SetResourceReference(StyleProperty, "EntryTextBox");
        root.Children.Add(id);
        root.Children.Add(Label("Password"));
        root.Children.Add(_password);
        root.Children.Add(_passwordText);
        root.Children.Add(Label("Re-Type Password"));
        root.Children.Add(_confirm);
        root.Children.Add(_confirmText);
        _passwordText.SetResourceReference(StyleProperty, "EntryTextBox");
        _confirmText.SetResourceReference(StyleProperty, "EntryTextBox");
        var show = new CheckBox { Content = "Show Password", Margin = new Thickness(0, 2, 0, 10) };
        show.Click += (_, _) => ShowPasswords(show.IsChecked == true);
        root.Children.Add(show);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var save = new Button { Content = "Save (F8)", MinWidth = 90, Margin = new Thickness(0, 0, 6, 0), IsDefault = true };
        save.SetResourceReference(StyleProperty, "DialogButton");
        save.Click += Accept_Click;
        var cancel = new Button { Content = "Cancel", MinWidth = 70, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);
        root.Children.Add(buttons);
        Content = root;
        Loaded += (_, _) => _password.Focus();
    }

    /// <summary>Swaps each password box for a plain text box holding the same text, and back.</summary>
    private void ShowPasswords(bool show)
    {
        if (show) { _passwordText.Text = _password.Password; _confirmText.Text = _confirm.Password; }
        else { _password.Password = _passwordText.Text; _confirm.Password = _confirmText.Text; }
        _password.Visibility = _confirm.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        _passwordText.Visibility = _confirmText.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
    }

    protected override void Accept()
    {
        var shown = _passwordText.Visibility == Visibility.Visible;
        if (_login.SetAdminPassword(this, shown ? _passwordText.Text : _password.Password, shown ? _confirmText.Text : _confirm.Password))
            DialogResult = true;
    }

    private static TextBlock Label(string text) => new()
    {
        Text = text,
        Margin = new Thickness(0, 2, 0, 2),
        FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
        FontSize = 11.5,
    };
}
