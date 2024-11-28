using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

// All the code in this file is included in all platforms.
public class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        var temp = new PickerViewModel();

        Populate(temp);

        _PickerViewModelInstance = temp;
    }

    private PickerViewModel _PickerViewModelInstance;
    public PickerViewModel PickerViewModelInstance
    {
        get
        {
            return _PickerViewModelInstance;
        }
        set
        {
            _PickerViewModelInstance = value;
            RaisePropertyChanged(nameof(PickerViewModelInstance));
        }
    }

    private void Populate(PickerViewModel populateThis)
    {
        for (int i = 1; i < 10; i++)
        {
            populateThis.Items.Add(new ItemViewModel()
            {
                Text = $"Item {i} Text",
                Value = $"Item {i} Value"
            });
        }        
    }
}
