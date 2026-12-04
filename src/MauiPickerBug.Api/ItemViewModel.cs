using Benday.Presentation;
using System.ComponentModel;

namespace MauiPickerBug.Api;

public class ItemViewModel : ViewModelBase
{
    public ItemViewModel(string name)
    {
        Name = name;
        Picker = new PickerViewModel();
        Picker.PropertyChanged += Picker_PropertyChanged;
        Picker.SelectionWiped += Picker_SelectionWiped;
    }

    public string Name { get; }

    public PickerViewModel Picker { get; }

    /// <summary>Text shown in the item list, e.g. "Item 1 — Apple".</summary>
    public string DisplayText
    {
        get
        {
            if (Picker.SelectedItem != null)
            {
                return $"{Name} — {Picker.SelectedItem.Text}";
            }

            if (WipedValue != null)
            {
                return $"{Name} — ⚠ WIPED (was {WipedValue})";
            }

            return $"{Name} — (no selection)";
        }
    }

    private string? _wipedValue;
    /// <summary>The value that was lost when the Picker overwrote this item's selection with null.</summary>
    public string? WipedValue
    {
        get => _wipedValue;
        private set
        {
            _wipedValue = value;
            RaisePropertyChanged(nameof(WipedValue));
            RaisePropertyChanged(nameof(WasWiped));
            RaisePropertyChanged(nameof(DisplayText));
        }
    }

    public bool WasWiped => WipedValue != null;

    /// <summary>Raised when this item's picker selection is overwritten with null.</summary>
    public event EventHandler<string>? SelectionWiped;

    private void Picker_SelectionWiped(object? sender, PickerItemViewModel lostValue)
    {
        WipedValue = lostValue.Text;
        SelectionWiped?.Invoke(this, lostValue.Text);
    }

    private void Picker_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(PickerViewModel.SelectedItem))
        {
            return;
        }

        if (Picker.SelectedItem != null && WasWiped)
        {
            // User picked a new value; clear the per-item warning (the page log keeps the history).
            WipedValue = null;
        }

        RaisePropertyChanged(nameof(DisplayText));
    }
}
