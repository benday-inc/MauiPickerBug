using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class PickerViewModel : ViewModelBase
{
    public ObservableCollection<PickerItemViewModel> Items { get; set; } = new();

    private readonly string _Id = Guid.NewGuid().ToString();

    private PickerItemViewModel? _selectedItem;
    public PickerItemViewModel? SelectedItem
    {
        get
        {
            return _selectedItem;
        }
        set
        {
            if (value == null)
            {
                System.Diagnostics.Debug.WriteLine($"PickerViewModel - {_Id}: SelectedItem set to null");
            }
            else if (value == _selectedItem)
            {
                System.Diagnostics.Debug.WriteLine($"PickerViewModel - {_Id}: SelectedItem set to same value");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"PickerViewModel - {_Id}: SelectedItem set to different " + value);
            }

            _selectedItem = value;
            RaisePropertyChanged(nameof(PickerViewModel.SelectedItem));

            System.Diagnostics.Debug.WriteLine($"PickerViewModel - {_Id}: SelectedItem change done");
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


