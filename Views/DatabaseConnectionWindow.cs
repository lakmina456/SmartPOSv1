using System.Windows;
using System.Windows.Controls;
using SmartPOSv1.Infrastructure.Data;

namespace SmartPOSv1.Views;

/// <summary>
/// Configure SQL Server for SmartPOS. Theme keys only (DialogWindow / DialogButton / EntryTextBox).
/// F8 saves and tests; Esc / Cancel continues without enabling the database.
/// </summary>
public sealed class DatabaseConnectionWindow : DialogBase
{
    private readonly TextBox _server;
    private readonly TextBox _database;
    private readonly CheckBox _integrated;
    private readonly TextBox _userId;
    private readonly PasswordBox _password;
    private readonly CheckBox _encrypt;
    private readonly CheckBox _trustCert;
    private readonly TextBlock _status;
    private bool _skip;

    public DatabaseConnectionWindow(DbOptions? initial = null)
    {
        Title = "Database Connection";
        Width = 460;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;

        var options = initial ?? new DbOptions();
        var root = new StackPanel { Margin = new Thickness(14) };

        root.Children.Add(Label("Server / instance"));
        _server = Entry(options.Server);
        root.Children.Add(_server);

        root.Children.Add(Label("Database name"));
        _database = Entry(options.Database);
        root.Children.Add(_database);

        _integrated = new CheckBox
        {
            Content = "Windows Integrated authentication",
            IsChecked = options.IntegratedSecurity,
            Margin = new Thickness(0, 10, 0, 4),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11.5,
        };
        _integrated.Checked += (_, _) => SyncAuthEnabled();
        _integrated.Unchecked += (_, _) => SyncAuthEnabled();
        root.Children.Add(_integrated);

        root.Children.Add(Label("SQL login"));
        _userId = Entry(options.UserId ?? "");
        root.Children.Add(_userId);

        root.Children.Add(Label("Password"));
        _password = new PasswordBox
        {
            Height = 22,
            Margin = new Thickness(0, 0, 0, 6),
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        if (!string.IsNullOrEmpty(options.Password))
            _password.Password = options.Password;
        root.Children.Add(_password);

        _encrypt = new CheckBox
        {
            Content = "Encrypt connection",
            IsChecked = options.Encrypt,
            Margin = new Thickness(0, 6, 0, 2),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11.5,
        };
        root.Children.Add(_encrypt);

        _trustCert = new CheckBox
        {
            Content = "Trust server certificate (typical for local SQL Server 2012)",
            IsChecked = options.TrustServerCertificate,
            Margin = new Thickness(0, 2, 0, 8),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11.5,
        };
        root.Children.Add(_trustCert);

        _status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 8),
            FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
            FontSize = 11,
            Foreground = System.Windows.Media.Brushes.DimGray,
            Text = "Creates the database if it does not exist, then runs migrations. The original HDPOS database is never used.",
        };
        root.Children.Add(_status);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 6, 0, 0),
        };

        var test = new Button { Content = "Test Connection", MinWidth = 110, Margin = new Thickness(0, 0, 6, 0) };
        test.SetResourceReference(StyleProperty, "DialogButton");
        test.Click += (_, _) => RunTest();

        var ok = new Button { Content = "OK (F8)", MinWidth = 80, Margin = new Thickness(0, 0, 6, 0), IsDefault = true };
        ok.SetResourceReference(StyleProperty, "DialogButton");
        ok.Click += Accept_Click;

        var skip = new Button { Content = "Continue without database", MinWidth = 160, Margin = new Thickness(0, 0, 6, 0) };
        skip.SetResourceReference(StyleProperty, "DialogButton");
        skip.Click += (_, _) =>
        {
            _skip = true;
            // Remember the choice so startup does not ask again every launch.
            var remembered = new DbOptions
            {
                Server = _server.Text.Trim().Length > 0 ? _server.Text.Trim() : @".\SQLEXPRESS",
                Database = _database.Text.Trim().Length > 0 ? _database.Text.Trim() : "SmartPOS",
                IntegratedSecurity = _integrated.IsChecked == true,
                Encrypt = _encrypt.IsChecked == true,
                TrustServerCertificate = _trustCert.IsChecked == true,
                Enabled = false,
            };
            try { ConnectionConfigStore.Save(remembered); } catch { /* never block skip */ }
            DialogResult = false;
        };

        var cancel = new Button { Content = "Cancel", MinWidth = 70, IsCancel = true };
        cancel.SetResourceReference(StyleProperty, "DialogButton");

        buttons.Children.Add(test);
        buttons.Children.Add(ok);
        buttons.Children.Add(skip);
        buttons.Children.Add(cancel);
        root.Children.Add(buttons);

        Content = root;
        SyncAuthEnabled();
        Loaded += (_, _) => _server.Focus();
    }

    /// <summary>True when the user chose to stay in-memory only.</summary>
    public bool ContinueWithoutDatabase => _skip;

    public DbOptions ResultOptions { get; private set; } = new();

    protected override void Accept()
    {
        if (!TryBuildOptions(out var options, out var error))
        {
            _status.Text = error;
            _status.Foreground = System.Windows.Media.Brushes.DarkRed;
            return;
        }

        try
        {
            options.Enabled = true;
            var factory = new SqlConnectionFactory(options);
            var migrator = new DbMigrator(factory);
            migrator.Migrate();
            ConnectionConfigStore.Save(options);
            ResultOptions = options;
            DialogResult = true;
        }
        catch (Exception ex)
        {
            _status.Text = "Save failed: " + ex.Message;
            _status.Foreground = System.Windows.Media.Brushes.DarkRed;
        }
    }

    private void RunTest()
    {
        if (!TryBuildOptions(out var options, out var error))
        {
            _status.Text = error;
            _status.Foreground = System.Windows.Media.Brushes.DarkRed;
            return;
        }

        try
        {
            options.Enabled = true;
            var factory = new SqlConnectionFactory(options);
            var migrator = new DbMigrator(factory);
            var version = migrator.TestConnection();
            var firstLine = version.Split('\n', '\r')[0];
            _status.Text = "Connected. " + firstLine;
            _status.Foreground = System.Windows.Media.Brushes.DarkGreen;
        }
        catch (Exception ex)
        {
            _status.Text = "Test failed: " + ex.Message;
            _status.Foreground = System.Windows.Media.Brushes.DarkRed;
        }
    }

    private bool TryBuildOptions(out DbOptions options, out string error)
    {
        options = new DbOptions();
        error = "";
        var server = _server.Text.Trim();
        var database = _database.Text.Trim();
        if (server.Length == 0)
        {
            error = "Enter the server / instance name.";
            return false;
        }
        if (database.Length == 0)
        {
            error = "Enter the database name.";
            return false;
        }
        if (string.Equals(database, "HDPOSsmartV2.2026.11.12", StringComparison.OrdinalIgnoreCase)
            || database.StartsWith("HDPOSsmart", StringComparison.OrdinalIgnoreCase))
        {
            error = "Do not use the original HDPOS database. Use SmartPOS (or another new name).";
            return false;
        }

        var integrated = _integrated.IsChecked == true;
        if (!integrated && _userId.Text.Trim().Length == 0)
        {
            error = "Enter a SQL login, or choose Windows Integrated authentication.";
            return false;
        }

        options.Server = server;
        options.Database = database;
        options.IntegratedSecurity = integrated;
        options.UserId = integrated ? null : _userId.Text.Trim();
        options.Password = integrated ? null : _password.Password;
        options.Encrypt = _encrypt.IsChecked == true;
        options.TrustServerCertificate = _trustCert.IsChecked == true;
        options.Enabled = true;
        return true;
    }

    private void SyncAuthEnabled()
    {
        var sqlAuth = _integrated.IsChecked != true;
        _userId.IsEnabled = sqlAuth;
        _password.IsEnabled = sqlAuth;
    }

    private static TextBlock Label(string text) => new()
    {
        Text = text,
        Margin = new Thickness(0, 4, 0, 2),
        FontFamily = new System.Windows.Media.FontFamily("Microsoft Sans Serif"),
        FontSize = 11.5,
    };

    private static TextBox Entry(string text)
    {
        var box = new TextBox
        {
            Text = text,
            Height = 22,
            Margin = new Thickness(0, 0, 0, 2),
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        box.SetResourceReference(StyleProperty, "EntryTextBox");
        return box;
    }
}
