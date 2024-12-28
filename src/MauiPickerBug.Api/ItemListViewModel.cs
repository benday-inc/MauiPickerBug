using Benday.Presentation;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiPickerBug.Api;

public class ItemListViewModel : ViewModelBase
{
    private readonly string _Id = Guid.NewGuid().ToString();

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
            /*
            if (value == null)
            {
                Debug.WriteLine($"ItemListViewModel {_Id}: SelectedItem set to null");
            }
            else if (value == _SelectedItem)
            {
                Debug.WriteLine($"ItemListViewModel {_Id}: SelectedItem set to same value");
            }
            else
            {
                Debug.WriteLine($"ItemListViewModel {_Id}: SelectedItem set to different value " + value);
            }
            */

            _SelectedItem = value;
            RaisePropertyChanged(nameof(SelectedItem));

            Debug.WriteLine($"ItemListViewModel {_Id}: SelectedItem change done");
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