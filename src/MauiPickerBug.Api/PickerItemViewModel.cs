using Benday.Presentation;

namespace MauiPickerBug.Api;

public class PickerItemViewModel : ViewModelBase
{
    public string Text { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public override string ToString()
    {
        return Text;
    }
}