using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

// All the code in this file is included in all platforms.
public class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        var viewModelWithoutSelection = new PickerViewModel();
        viewModelWithoutSelection.Populate();
        _PickerWithoutPreAssignedSelection = viewModelWithoutSelection;

        var viewModelWithSelection = new PickerViewModel();
        viewModelWithSelection.Populate(2);
        _PickerWithPreAssignedSelection = viewModelWithSelection;

        var tempItemList = new ItemListViewModel();
        tempItemList.Add("Item -1");
        tempItemList.Add("Item 0");
        tempItemList.Add("Item 1", 1);
        tempItemList.Add("Item 2", 2);
        tempItemList.Add("Item 3", 3);
        ItemList = tempItemList;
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

    private ItemListViewModel _ItemListViewModel;
    public ItemListViewModel ItemList
    {
        get
        {
            return _ItemListViewModel;
        }
        set
        {
            _ItemListViewModel = value;
            RaisePropertyChanged(nameof(ItemListViewModel));
        }
    }


}
