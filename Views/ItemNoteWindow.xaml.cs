using System.Windows;
using SmartPOSv1.Models;
using SmartPOSv1.Services;

namespace SmartPOSv1.Views;

/// <summary>Add Invoice Item Note (tutorial D074). Delete Note clears the line's note.</summary>
public partial class ItemNoteWindow : DialogBase
{
    private readonly StoreData _store;

    public ItemNoteWindow(StoreData store, InvoiceLine line)
    {
        InitializeComponent();
        _store = store;
        BarcodeText.Text = line.Product.Barcode;
        NameText.Text = line.Product.Name;
        NoteBox.Text = line.Note;
        Loaded += (_, _) => { NoteBox.Focus(); NoteBox.SelectAll(); };
    }

    public string Note { get; private set; } = "";

    protected override void Accept()
    {
        Note = NoteBox.Text.Trim();
        DialogResult = true;
    }

    private void Delete_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    private void PickMessage_Click(object sender, RoutedEventArgs e)
    {
        if (DocumentNoteManagerWindow.Pick(this, _store, "Sales Invoice") is { } picked) NoteBox.Text = picked;
    }
}
