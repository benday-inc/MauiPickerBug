using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class ItemViewModel : ViewModelBase
{
    public ItemViewModel()
    {
        _PickerViewModelInstance = new PickerViewModel();
        _PickerViewModelInstance.PropertyChanged += PickerViewModel_PropertyChanged;
    }

    public string DisplayText
    {
        get
        {
            if (PickerViewModelInstance.SelectedItem == null)
            {
                return $"{EditableText} - (no selection)";
            }
            else
            {
                return $"{EditableText} - {PickerViewModelInstance.SelectedItem.Text}";
            }
        }
    }

    private string _editableText = string.Empty;
    public string EditableText
    {
        get
        {
            return _editableText;
        }
        set
        {
            _editableText = value;
            RaisePropertyChanged(nameof(EditableText));
            RaisePropertyChanged(nameof(DisplayText));
        }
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
            _PickerViewModelInstance.PropertyChanged -= PickerViewModel_PropertyChanged;
            _PickerViewModelInstance = value;
            _PickerViewModelInstance.PropertyChanged += PickerViewModel_PropertyChanged;
            RaisePropertyChanged(nameof(PickerViewModelInstance));
            RaisePropertyChanged(nameof(DisplayText));
        }
    }

    // Keep DisplayText in sync when the picker selection changes so the list shows
    // the current value (and makes a wiped selection visible immediately).
    private void PickerViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PickerViewModel.SelectedItem))
        {
            RaisePropertyChanged(nameof(DisplayText));
        }
    }
}
