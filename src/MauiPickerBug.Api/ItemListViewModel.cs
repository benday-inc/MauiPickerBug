using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class ItemListViewModel : ViewModelBase
{
    public ItemListViewModel()
    {
        Items = new();
    }

    public ObservableCollection<ItemViewModel> Items { get; set; }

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
    public void Add(string editableText, int selectedPickerItem = -1)
    {
        var item = new ItemViewModel()
        {
            EditableText = editableText
        };

        item.PickerViewModelInstance.Populate(selectedPickerItem);

        Items.Add(item);
    }
}