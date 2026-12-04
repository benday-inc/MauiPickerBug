using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class ItemListViewModel : ViewModelBase
{
    public ObservableCollection<ItemViewModel> Items { get; } = new();

    private ItemViewModel? _SelectedItem;
    public ItemViewModel? SelectedItem
    {
        get
        {
            return _SelectedItem;
        }
        set
        {
            _SelectedItem = value;
            RaisePropertyChanged(nameof(SelectedItem));
        }
    }

    /// <summary>Raised when any item's picker selection is overwritten with null.</summary>
    public event EventHandler<string>? SelectionWiped;

    public void Add(string name, string? selectedOption = null)
    {
        var item = new ItemViewModel(name);
        item.Picker.Populate(selectedOption);
        item.SelectionWiped += (_, lostValue) => SelectionWiped?.Invoke(this, $"{item.Name}: \"{lostValue}\" → null");

        Items.Add(item);
    }
}
