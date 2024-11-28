using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class PickerViewModel : ViewModelBase
{
    public ObservableCollection<PickerItemViewModel> Items { get; set; } = new();

    private PickerItemViewModel? _selectedItem;
    public PickerItemViewModel? SelectedItem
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

    public void Populate(int selectedItem = -1)
    {
        for (int i = 1; i < 10; i++)
        {
            var item = new PickerItemViewModel()
            {
                Text = $"Picker Item {i} Text",
                Value = $"Picker Item {i} Value"
            };

            Items.Add(item);

            if (selectedItem != -1 && selectedItem == i)
            {
                SelectedItem = item;
            }
        }
    }
}


