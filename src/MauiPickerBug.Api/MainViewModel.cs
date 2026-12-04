using Benday.Presentation;
using System.Collections.ObjectModel;

namespace MauiPickerBug.Api;

public class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        ItemList = new ItemListViewModel();
        ItemList.Add("Item 1", "Apple");
        ItemList.Add("Item 2", "Banana");
        ItemList.Add("Item 3"); // no picker selection: selecting this item is the trigger

        ItemList.SelectionWiped += (_, entry) =>
        {
            WipeLog.Add(entry);
            RaisePropertyChanged(nameof(WipeCount));
            RaisePropertyChanged(nameof(HasWipes));
            RaisePropertyChanged(nameof(StatusText));
        };
    }

    public ItemListViewModel ItemList { get; }

    /// <summary>Every selection that was overwritten with null, in order.</summary>
    public ObservableCollection<string> WipeLog { get; } = new();

    public int WipeCount => WipeLog.Count;

    public bool HasWipes => WipeCount > 0;

    public string StatusText => HasWipes
        ? $"❌ Bug reproduced: the Picker overwrote {WipeCount} selection{(WipeCount == 1 ? "" : "s")} with null."
        : "✅ No picker selections have been lost.";
}
