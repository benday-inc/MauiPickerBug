using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

// All the code in this file is included in all platforms.
public class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        var viewModelWithoutSelection = new PickerViewModel();
        Populate(viewModelWithoutSelection);
        _PickerWithoutPreAssignedSelection = viewModelWithoutSelection;

        var viewModelWithSelection = new PickerViewModel();
        Populate(viewModelWithSelection, 2);
        _PickerWithPreAssignedSelection = viewModelWithSelection;
    }

    private PickerViewModel _PickerWithoutPreAssignedSelection;
    public PickerViewModel PickerWithoutPreAssignedSelection
    {
        get
        {
            return _PickerWithoutPreAssignedSelection;
        }
        set
        {
            _PickerWithoutPreAssignedSelection = value;
            RaisePropertyChanged(nameof(PickerWithoutPreAssignedSelection));
        }
    }

    private PickerViewModel _PickerWithPreAssignedSelection;
    public PickerViewModel PickerWithPreAssignedSelection
    {
        get
        {
            return _PickerWithPreAssignedSelection;
        }
        set
        {
            _PickerWithPreAssignedSelection = value;
            RaisePropertyChanged(nameof(PickerWithPreAssignedSelection));
        }
    }

    private void Populate(PickerViewModel populateThis, int selectedItem = -1)
    {
        for (int i = 1; i < 10; i++)
        {
            var item = new ItemViewModel()
            {
                Text = $"Item {i} Text",
                Value = $"Item {i} Value"
            };

            populateThis.Items.Add(item);

            if (selectedItem != -1 && selectedItem == i)
            {
                populateThis.SelectedItem = item;
            }
        }        
    }
}
