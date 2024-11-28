using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class PickerViewModel : ViewModelBase
{
    public ObservableCollection<ItemViewModel> Items { get; set; } = new();

    private ItemViewModel? _selectedItem;
    public ItemViewModel? SelectedItem
    {
        get
        {
            return _selectedItem;
        }
        set
        {
            _selectedItem = value;
            RaisePropertyChanged(nameof(SelectedItem));
        }
    }
}
