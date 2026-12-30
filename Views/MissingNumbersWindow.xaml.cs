using System.Windows;
using SmartPOSv1.Infrastructure.Data;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Missing Sales Invoice Numbers (tutorial D045): the gaps in one prefix's series within a date range.</summary>
public partial class MissingNumbersWindow : DialogBase
{
    public sealed record Gap(string Prefix, int Number, string Document);

    private readonly StoreData _store;

    public MissingNumbersWindow(StoreData store, string prefix)
    {
        InitializeComponent();
        _store = store;
        // "SP-I00012" belongs to the prefix "SP-I".
        var current = $"{prefix}-{store.Settings.InvoiceLetters}";
        var prefixes = store.Invoices.Select(i => i.Number.TrimEnd("0123456789".ToCharArray()))
            .Where(p => p.Length > 0).Append(current)
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
        PrefixBox.ItemsSource = prefixes;
        PrefixBox.SelectedItem = prefixes.First(p => p.Equals(current, StringComparison.OrdinalIgnoreCase));
        ToDate.SelectedDate = DateTime.Today;
        FromDate.SelectedDate = DateTime.Today.AddYears(-1);
    }

    protected override void Accept() => Load();

    private void Load_Click(object sender, RoutedEventArgs e) => Load();

    private void Load()
    {
        if (PrefixBox.SelectedItem is not string prefix) return;
        var missing = _store.MissingInvoiceNumbers(prefix, FromDate.SelectedDate, ToDate.SelectedDate);
        NumberGrid.ItemsSource = missing.Select(n => new Gap(prefix, int.Parse(n[prefix.Length..]), n)).ToList();
        NumberGrid.SelectedIndex = missing.Count > 0 ? 0 : -1;
    }

    private Gap? Selected()
    {
        if (NumberGrid.SelectedItem is Gap gap) return gap;
        MessageWindow.ShowInfo(this, "Information", "Load the missing numbers and select one first.");
        return null;
    }

    private void PreviousNext_Click(object sender, RoutedEventArgs e)
    {
        if (Selected() is not { } gap) return;
        var numbered = _store.Invoices.Where(i => i.Number.StartsWith(gap.Prefix, StringComparison.OrdinalIgnoreCase))
            .Select(i => (Number: int.TryParse(i.Number[gap.Prefix.Length..], out var n) ? n : 0, Invoice: i))
            .Where(i => i.Number > 0).OrderBy(i => i.Number).ToList();
        string Line(SavedInvoice? i) => i is null ? "none" : $"{i.Number}, {i.SavedAt:dd/MM/yyyy}, {i.Total:N2}, {i.Customer}";
        MessageWindow.ShowInfo(this, gap.Document,
            $"Previous : {Line(numbered.LastOrDefault(i => i.Number < gap.Number).Invoice)}\n" +
            $"Next : {Line(numbered.FirstOrDefault(i => i.Number > gap.Number).Invoice)}");
    }

    private void ShiftOne_Click(object sender, RoutedEventArgs e)
    {
        if (Selected() is { } gap) Shift(gap.Prefix, gap.Number);
    }

    private void ShiftAll_Click(object sender, RoutedEventArgs e)
    {
        if (Selected() is { } gap) Shift(gap.Prefix, null);
    }

    private void MakeInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (Selected() is { } gap)
            MessageWindow.ShowInfo(this, "Make Invoice",
                $"Making {gap.Document} from here is not built yet. On the billing screen, double-click Invoice # and type this number.");
    }

    /// <summary>The original's steps (D520): confirm, offer a backup, ask Reduce or Increment, then start the app again.</summary>
    private void Shift(string prefix, int? number)
    {
        if (!Access.Allows(this, _store, "Sales Invoice - Delete")) return;
        if (!MessageWindow.Confirm(this, "Confirmation", "This action will shift invoice in the selected date range. Do you want to continue ?")) return;
        var backup = Ask("Warning", "This functionality makes bulk changes to your data. We suggest that you backup your database before making bulk " +
                                    "changes to your data. Do you want to backup your database now?", "Yes", "No", "Cancel");
        if (backup is not (0 or 1) || (backup == 0 && !DatabaseActions.Backup(this, _store))) return;
        var way = Ask("Shift Invoice Numbers", "Move Invoice Number Down, or Move Invoice Number Up?",
            "Reduce Invoice Numbers", "Increment Invoice Numbers", "Cancel");
        if (way is not (0 or 1)) return;
        try
        {
            var moves = _store.PlanInvoiceShift(prefix, number, up: way == 1,
                FromDate.SelectedDate ?? DateTime.MinValue, ToDate.SelectedDate ?? DateTime.MaxValue);
            if (moves.Count == 0)
            {
                MessageWindow.ShowInfo(this, "Shift Invoice Numbers", "There is no invoice to move.");
                return;
            }
            _store.ShiftInvoiceNumbers(moves, up: way == 1);
        }
        catch (InvalidOperationException ex)
        {
            MessageWindow.ShowWarning(this, "Shift Invoice Numbers", ex.Message);
            return;
        }
        DatabaseSession.Clear(); // what is in memory still has the old numbers: nothing may be saved any more
        MessageWindow.ShowInfo(this, "Shift Invoice Numbers",
            "The invoice numbers are shifted. You will need to now restart the application. Click OK button to close \"SmartPOS\" now.");
        App.AllowNextCopy();
        if (Environment.ProcessPath is { } app) System.Diagnostics.Process.Start(app);
        Application.Current.Shutdown();
    }

    private int Ask(string title, string message, params string[] buttons)
    {
        var box = new MessageWindow(title, message, MessageKind.Warning, buttons, buttons.Length - 1) { Owner = this };
        box.ShowDialog();
        return box.Choice;
    }
}
