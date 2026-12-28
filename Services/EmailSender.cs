using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using SmartPOSv1.Models;
using SmartPOSv1.Views;

namespace SmartPOSv1.Services;

/// <summary>
/// Mail through the shop's own SMTP server, set up in Settings > Email (table email_settings). A sales invoice goes to
/// the customer and to the Cc / Bcc of "Sales Invoice Email" (tutorials D537, D593).
/// </summary>
public static class EmailSender
{
    public const string SalesInvoice = "Sales Invoice Email";

    /// <summary>The Sales Invoice Email row; stores set up before it existed get it on first use.</summary>
    public static SetUpRecord InvoiceSetting(StoreData store) =>
        store.Table("email_settings").FirstOrDefault(r => r.Text("MailType") == SalesInvoice)
        ?? store.AddRow("email_settings", ("MailType", SalesInvoice), ("FromEmail", ""), ("FromName", "SmartPOS"),
            ("SmtpServer", ""), ("Port", 587m), ("UseSsl", true), ("Subject", "Your invoice {0}"));

    // The password is kept encrypted for this Windows user, so each computer keeps its own: the others cannot read it.
    private static string PasswordKey => "Password." + Environment.MachineName;

    public static void SetPassword(SetUpRecord setting, string password)
    {
        setting["Password"] = null; // the plain text the form saved before mail was built
        setting[PasswordKey] = password.Length == 0 ? ""
            : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(password), null, DataProtectionScope.CurrentUser));
    }

    private static string Password(SetUpRecord setting)
    {
        try
        {
            var kept = setting.Text(PasswordKey);
            return kept.Length == 0 ? ""
                : Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(kept), null, DataProtectionScope.CurrentUser));
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            return "";
        }
    }

    /// <summary>
    /// Mails a saved invoice with its PDF when Invoice Settings ask for it: to <paramref name="customerEmail"/> (empty:
    /// not to the customer) and to Cc / Bcc; without a customer address only if Always Send Email is ticked. The invoice
    /// is already saved, so a failure is only reported. Runs on the UI thread; the sending itself does not block it.
    /// </summary>
    public static async Task<string?> SendInvoiceAsync(StoreData store, SavedInvoice invoice, string customerEmail)
    {
        if (!store.Settings.EmailInvoice) return null;
        try
        {
            var setting = InvoiceSetting(store);
            var to = customerEmail.Trim();
            if (to.Length == 0 && !(store.Settings.AlwaysSendEmail && (setting.Text("Cc") + setting.Text("Bcc")).Trim().Length > 0))
                return null;
            if (ReportRunner.InvoiceReport(store, invoice.BusinessLocation) is not { } report)
                return "There is no active sales invoice report with a layout. Activate one in Set-Up > Reports.";
            var pdf = ImagePdf.From(ReportRunner.Render(store, report, ReportQueries.InvoiceRecords(store, invoice), null));

            var shop = store.Locations[0].ShopName;
            var subject = setting.Text("Subject").Replace("{0}", invoice.Number);
            using var message = Message(setting, to, subject.Length > 0 ? subject : $"Your invoice {invoice.Number}",
                $"Invoice {invoice.Number} of {invoice.SavedAt:dd-MM-yyyy} for {invoice.Total:N2} is attached.\r\n\r\n{shop}");
            message.CC.AddAddresses(setting.Text("Cc"));
            message.Bcc.AddAddresses(setting.Text("Bcc"));
            message.Attachments.Add(new Attachment(new MemoryStream(pdf), $"{invoice.Number}.pdf", "application/pdf"));
            await SendAsync(setting, message);
            return null;
        }
        catch (Exception ex) when (ex is SmtpException or FormatException or InvalidOperationException or ArgumentException or OperationCanceledException or IOException)
        {
            return ex.InnerException?.Message is { } inner ? $"{ex.Message} {inner}" : ex.Message;
        }
    }

    /// <summary>A test mail to the From address. Null when it was sent, otherwise why not.</summary>
    public static async Task<string?> SendTestAsync(SetUpRecord setting)
    {
        try
        {
            using var message = Message(setting, setting.Text("FromEmail"), "SmartPOS test email", "The email settings work.");
            await SendAsync(setting, message);
            return null;
        }
        catch (Exception ex) when (ex is SmtpException or FormatException or InvalidOperationException or ArgumentException or OperationCanceledException or IOException)
        {
            return ex.InnerException?.Message is { } inner ? $"{ex.Message} {inner}" : ex.Message;
        }
    }

    private static MailMessage Message(SetUpRecord setting, string to, string subject, string body)
    {
        if (setting.Text("FromEmail").Length == 0)
            throw new InvalidOperationException($"Enter the email settings of \"{setting.Text("MailType")}\" in Settings > Email.");
        var message = new MailMessage
        {
            From = new MailAddress(setting.Text("FromEmail"), setting.Text("FromName")),
            Subject = subject,
            Body = body,
        };
        message.To.AddAddresses(to);
        return message;
    }

    /// <summary>Adds a list typed with commas or semicolons; a bad address throws FormatException.</summary>
    private static void AddAddresses(this MailAddressCollection list, string addresses)
    {
        foreach (var address in addresses.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            list.Add(address);
    }

    private static async Task SendAsync(SetUpRecord setting, MailMessage message)
    {
        var gmail = setting.Flag("UseGmail");
        var server = gmail ? "smtp.gmail.com" : setting.Text("SmtpServer");
        if (server.Length == 0)
            throw new InvalidOperationException($"Enter the SMTP Server of \"{setting.Text("MailType")}\" in Settings > Email.");
        var user = setting.Text("UserName").Length > 0 ? setting.Text("UserName") : setting.Text("FromEmail");
        var password = Password(setting);
        // SmtpClient speaks STARTTLS (port 587), not the older implicit SSL of port 465.
        using var client = new SmtpClient(server, gmail ? 587 : (int)setting.Number("Port"))
        {
            EnableSsl = gmail || setting.Flag("UseSsl"),
            Credentials = password.Length > 0 ? new NetworkCredential(user, password) : null,
        };
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await client.SendMailAsync(message, timeout.Token);
    }
}
