using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>A tile of the Setup Button Reorder Manager.</summary>
public sealed record ReorderCell(SetUpModule Module, bool IsHidden, bool IsPicked)
{
    public string ToolTip => IsHidden ? $"{Module.Caption} (hidden)" : Module.Caption;
    public string RingToolTip => IsHidden ? "Show this button" : "Hide this button";
}

/// <summary>
/// Setup Button Reorder Manager (06_SetUp_Hub/0051, 0052). Works on a copy of the Set-Up layout; Save hands it back.
/// A tile dropped (or picked, then the target picked) moves by the Move Action: Interchange swaps the two tiles,
/// Insert puts it in the target's place and shifts the rest, Grouping puts it right after the target.
/// Holding Alt, Shift or Ctrl while dropping picks the action for that move. The ring hides or shows a function.
/// </summary>
public partial class SetupReorderWindow : DialogBase
{
    private readonly Services.StoreData _store;
    private readonly SetUpLayout _original;
    private readonly SetUpLayout _work;
    private string? _pickedId;
    private Point _dragStart;
    private string? _dragId;

    public SetupReorderWindow(SetUpLayout layout, Services.StoreData store)
    {
        InitializeComponent();
        _store = store;
        _original = layout;
        _work = layout.Clone();
        Loaded += (_, _) => Rebuild();
    }

    /// <summary>The layout to keep (read after Save).</summary>
    public SetUpLayout Result => _work;

    protected override void Accept()
    {
        if (_work.Order.Count == 0)
        {
            MessageWindow.ShowWarning(this, Title, "At least one Set-Up button must stay shown.");
            return;
        }
        DialogResult = true;
    }

    private void Rebuild(string? focusId = null)
    {
        var cells = _work.Order.Select(id => new ReorderCell(SetUpModules.Get(id), false, id == _pickedId)).ToList();
        if (ShowHiddenCheck.IsChecked == true)
            cells.AddRange(_work.Hidden.Select(id => new ReorderCell(SetUpModules.Get(id), true, id == _pickedId)));
        PagesList.ItemsSource = cells.Chunk(SetUpModules.PageSize).Select(c => c.ToList()).ToList();
        if (focusId is not null) Dispatcher.BeginInvoke(() => FocusCell(focusId), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void FocusCell(string id)
    {
        foreach (var button in FindButtons(PagesList))
            if (button.DataContext is ReorderCell cell && cell.Module.Id == id && button.Style == (Style)Resources["CellButton"])
            {
                button.Focus();
                return;
            }
    }

    private static IEnumerable<Button> FindButtons(DependencyObject parent)
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is Button b) yield return b;
            foreach (var deeper in FindButtons(child)) yield return deeper;
        }
    }

    private enum MoveAction { Interchange, Insert, Grouping }

    private MoveAction ActionFor(ModifierKeys keys) =>
        keys.HasFlag(ModifierKeys.Alt) ? MoveAction.Interchange
        : keys.HasFlag(ModifierKeys.Shift) ? MoveAction.Insert
        : keys.HasFlag(ModifierKeys.Control) ? MoveAction.Grouping
        : InsertRadio.IsChecked == true ? MoveAction.Insert
        : GroupingRadio.IsChecked == true ? MoveAction.Grouping
        : MoveAction.Interchange;

    /// <summary>Moves one function onto another. A hidden function dropped on a shown one is shown again in that place.</summary>
    private void Move(string moved, string target, MoveAction action)
    {
        if (moved == target) return;
        if (_work.Hidden.Contains(target))
        {
            MessageWindow.ShowInfo(this, Title, "Drop the button on a shown button. Hidden buttons have no place on the Set-Up pages.");
            return;
        }
        if (_work.Hidden.Contains(moved))
        {
            _work.Unhide(moved);
            action = action == MoveAction.Grouping ? MoveAction.Grouping : MoveAction.Insert;
        }
        switch (action)
        {
            case MoveAction.Interchange: _work.Interchange(moved, target); break;
            case MoveAction.Insert: _work.Insert(moved, target); break;
            default: _work.Group(moved, target); break;
        }
        _pickedId = null;
        Rebuild(moved);
    }

    // ---- Pick, then target (mouse or Space/Enter) ----

    private void Cell_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ReorderCell cell }) PickOrDrop(cell, Keyboard.Modifiers);
    }

    private void PickOrDrop(ReorderCell cell, ModifierKeys keys)
    {
        if (_pickedId is null || _pickedId == cell.Module.Id)
        {
            _pickedId = _pickedId == cell.Module.Id ? null : cell.Module.Id;
            Rebuild(cell.Module.Id);
            return;
        }
        Move(_pickedId, cell.Module.Id, ActionFor(keys));
    }

    private void Cell_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not Button { DataContext: ReorderCell cell }) return;
        switch (e.Key)
        {
            case Key.Delete:
                ToggleHidden(cell);
                e.Handled = true;
                break;
            case Key.Escape when _pickedId is not null:
                _pickedId = null;
                Rebuild(cell.Module.Id);
                e.Handled = true;
                break;
        }
    }

    // ---- Drag and drop ----

    private void Cell_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(this);
        _dragId = (sender as FrameworkElement)?.DataContext is ReorderCell cell ? cell.Module.Id : null;
    }

    private void Cell_MouseMove(object sender, MouseEventArgs e)
    {
        if (_dragId is null || e.LeftButton != MouseButtonState.Pressed) return;
        var delta = e.GetPosition(this) - _dragStart;
        if (Math.Abs(delta.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(delta.Y) < SystemParameters.MinimumVerticalDragDistance) return;
        var id = _dragId;
        _dragId = null;
        DragDrop.DoDragDrop((DependencyObject)sender, new DataObject(typeof(string), id), DragDropEffects.Move);
    }

    private void Cell_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(typeof(string)) ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void Cell_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(typeof(string)) is not string moved || (sender as FrameworkElement)?.DataContext is not ReorderCell target) return;
        var keys = ModifierKeys.None;
        if (e.KeyStates.HasFlag(DragDropKeyStates.AltKey)) keys |= ModifierKeys.Alt;
        if (e.KeyStates.HasFlag(DragDropKeyStates.ShiftKey)) keys |= ModifierKeys.Shift;
        if (e.KeyStates.HasFlag(DragDropKeyStates.ControlKey)) keys |= ModifierKeys.Control;
        Move(moved, target.Module.Id, ActionFor(keys));
        e.Handled = true;
    }

    // ---- Hide / show ----

    private void Ring_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ReorderCell cell }) ToggleHidden(cell);
    }

    private void ToggleHidden(ReorderCell cell)
    {
        if (cell.IsHidden) _work.Unhide(cell.Module.Id);
        else if (_work.Order.Count > 1) _work.Hide(cell.Module.Id);
        else
        {
            MessageWindow.ShowWarning(this, Title, "At least one Set-Up button must stay shown.");
            return;
        }
        if (_pickedId == cell.Module.Id) _pickedId = null;
        Rebuild(cell.Module.Id);
    }

    private void ShowHidden_Click(object sender, RoutedEventArgs e) => Rebuild();

    // ---- Copy / reset ----

    private void Copy_Click(object sender, RoutedEventArgs e) => CopyFromLogin();

    private void CopyLogin_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        CopyFromLogin();
        e.Handled = true;
    }

    /// <summary>Takes the layout another login saved (tutorial D468).</summary>
    private void CopyFromLogin()
    {
        var login = CopyLoginBox.Text.Trim();
        if (login.Length == 0)
        {
            MessageWindow.ShowInfo(this, Title, "Type the login whose Set-Up layout you want to copy.");
            return;
        }
        var stored = _store.Settings.Get(SetUpLayout.SettingKey(login));
        if (login.Equals(_store.CurrentLogin, StringComparison.OrdinalIgnoreCase)) _work.CopyFrom(_original);
        else if (stored.Length > 0)
        {
            var other = new SetUpLayout();
            other.Load(stored);
            _work.CopyFrom(other);
        }
        else
        {
            MessageWindow.ShowWarning(this, Title, $"The login \"{login}\" has no saved Set-Up layout.");
            return;
        }
        _pickedId = null;
        Rebuild();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        if (!MessageWindow.Confirm(this, Title, "Put every Set-Up button back in its factory place and show only the default buttons?")) return;
        _work.Reset();
        _pickedId = null;
        Rebuild();
    }
}
