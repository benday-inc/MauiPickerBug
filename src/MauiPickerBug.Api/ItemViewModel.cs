using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class ItemViewModel : ViewModelBase
{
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

    private PickerViewModel _PickerViewModelInstance = new();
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
            RaisePropertyChanged(nameof(DisplayText));
        }
    }
}
