using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class PickerViewModel : ViewModelBase
{
    public static readonly string[] Options = ["Apple", "Banana", "Cherry", "Grape", "Lemon", "Mango", "Peach"];

    public ObservableCollection<PickerItemViewModel> Items { get; } = new();

    private PickerItemViewModel? _selectedItem;
    public PickerItemViewModel? SelectedItem
    {
        get
        {
            return _selectedItem;
        }
        set
        {
            var previous = _selectedItem;

            _selectedItem = value;
            RaisePropertyChanged(nameof(SelectedItem));

            // Observe only: report when a selection is overwritten with null.
            // The MAUI Picker on Mac Catalyst has no way for the user to clear a
            // selection, so in this app a non-null -> null change is the bug.
            if (previous != null && value == null)
            {
                SelectionWiped?.Invoke(this, previous);
            }
        }
    }

    /// <summary>Raised when a non-null SelectedItem is overwritten with null. The argument is the lost value.</summary>
    public event EventHandler<PickerItemViewModel>? SelectionWiped;

    public void Populate(string? selectedText = null)
    {
        foreach (var option in Options)
        {
            var item = new PickerItemViewModel()
            {
                Text = option,
                Value = option.ToLowerInvariant()
            };

            Items.Add(item);

            if (option == selectedText)
            {
                SelectedItem = item;
            }
        }
    }
}
