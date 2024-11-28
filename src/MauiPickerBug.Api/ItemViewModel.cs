using Benday.Presentation;

namespace MauiPickerBug.Api;

public class ItemViewModel : ViewModelBase
{
    public string Text { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}