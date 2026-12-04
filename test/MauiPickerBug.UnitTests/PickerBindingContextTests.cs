using MauiPickerBug.Api;
using MauiPickerBug.Controls;

namespace MauiPickerBug.UnitTests;

/// <summary>
/// Reproduces dotnet/maui#26532: when a Picker's BindingContext is switched between view models,
/// the Picker writes null back into SelectedItem (TwoWay) and wipes a selection the user made.
///
/// This mirrors ItemDetailContentView in the demo apps, where the Picker's BindingContext is the
/// selected list item's PickerViewModel. Selecting an item that has no picker selection and then
/// selecting items that do wipes their selections.
///
/// The MauiPicker_* tests are EXPECTED TO FAIL until MAUI fixes the bug.
/// The CustomPicker_* tests use the same bindings with the workaround control and pass.
/// </summary>
public class PickerBindingContextTests
{
    public PickerBindingContextTests()
    {
        TestDispatcherProvider.Install();
    }

    private static (PickerViewModel apple, PickerViewModel banana, PickerViewModel none) CreateViewModels()
    {
        var apple = new PickerViewModel();
        apple.Populate("Apple");

        var banana = new PickerViewModel();
        banana.Populate("Banana");

        var none = new PickerViewModel();
        none.Populate();

        return (apple, banana, none);
    }

    private static Picker CreateMauiPicker()
    {
        // Same bindings as ItemDetailContentView.xaml
        var picker = new Picker { ItemDisplayBinding = new Binding(nameof(PickerItemViewModel.Text)) };
        picker.SetBinding(Picker.ItemsSourceProperty, nameof(PickerViewModel.Items));
        picker.SetBinding(Picker.SelectedItemProperty, nameof(PickerViewModel.SelectedItem), BindingMode.TwoWay);
        return picker;
    }

    private static CustomPicker CreateCustomPicker()
    {
        var picker = new CustomPicker();
        picker.SetBinding(CustomPicker.ItemsSourceProperty, nameof(PickerViewModel.Items));
        picker.SetBinding(CustomPicker.SelectedItemProperty, nameof(PickerViewModel.SelectedItem), BindingMode.TwoWay);
        return picker;
    }

    private static void SwitchThrough(BindableObject picker, params PickerViewModel[] contexts)
    {
        foreach (var context in contexts)
        {
            picker.BindingContext = context;
        }
    }

    private static void AssertSelectionsPreserved(PickerViewModel apple, PickerViewModel banana, PickerViewModel none)
    {
        Assert.Multiple(
            () => Assert.Equal("Apple", apple.SelectedItem?.Text),
            () => Assert.Equal("Banana", banana.SelectedItem?.Text),
            () => Assert.Null(none.SelectedItem));
    }

    [Fact]
    public void MauiPicker_SwitchingBindingContext_PreservesSelections()
    {
        var (apple, banana, none) = CreateViewModels();
        var picker = CreateMauiPicker();

        // Same as clicking: Item 1 -> Item 2 -> Item 3 (no selection) -> Item 1 -> Item 2
        SwitchThrough(picker, apple, banana, none, apple, banana);

        AssertSelectionsPreserved(apple, banana, none);
    }

    [Fact]
    public void MauiPicker_DemoAppViewModels_NoSelectionsWiped()
    {
        // Uses the demo app's MainViewModel; the wipe log is what the app's apple banner shows.
        var main = new MainViewModel();
        var picker = CreateMauiPicker();
        var items = main.ItemList.Items.ToDictionary(i => i.Name);

        foreach (var name in new[] { "Item 1", "Item 2", "Item 3", "Item 1", "Item 2" })
        {
            main.ItemList.SelectedItem = items[name];
            picker.BindingContext = items[name].Picker;
        }

        Assert.True(main.WipeCount == 0,
            $"{main.StatusText}{Environment.NewLine}{string.Join(Environment.NewLine, main.WipeLog)}");
    }

    [Fact]
    public void CustomPicker_SwitchingBindingContext_PreservesSelections()
    {
        var (apple, banana, none) = CreateViewModels();
        var picker = CreateCustomPicker();

        SwitchThrough(picker, apple, banana, none, apple, banana);

        AssertSelectionsPreserved(apple, banana, none);
        Assert.Same(banana.SelectedItem, picker.SelectedItem);
    }

    [Fact]
    public void CustomPicker_UserSelection_UpdatesOnlyCurrentViewModel()
    {
        var (apple, banana, none) = CreateViewModels();
        var picker = CreateCustomPicker();

        picker.BindingContext = none;
        picker.SelectedItem = none.Items.Single(i => i.Text == "Cherry");
        SwitchThrough(picker, apple, banana, none);

        Assert.Equal("Cherry", none.SelectedItem?.Text);
        Assert.Equal("Apple", apple.SelectedItem?.Text);
        Assert.Equal("Banana", banana.SelectedItem?.Text);
    }

    [Fact]
    public void WipeDetector_ReportsNonNullToNull_Only()
    {
        var main = new MainViewModel();
        var item1 = main.ItemList.Items.Single(i => i.Name == "Item 1");
        var item3 = main.ItemList.Items.Single(i => i.Name == "Item 3");

        item3.Picker.SelectedItem = null;                      // null -> null: not a wipe
        item1.Picker.SelectedItem = item1.Picker.Items[3];     // Apple -> Grape: not a wipe
        Assert.Equal(0, main.WipeCount);

        item1.Picker.SelectedItem = null;                      // Grape -> null: wipe
        Assert.Equal(1, main.WipeCount);
        Assert.True(item1.WasWiped);
        Assert.Equal("Item 1 — ⚠ WIPED (was Grape)", item1.DisplayText);
        Assert.Equal("Item 1: \"Grape\" → null", main.WipeLog.Single());

        item1.Picker.SelectedItem = item1.Picker.Items[0];     // user re-picks: per-item warning clears
        Assert.False(item1.WasWiped);
        Assert.Equal(1, main.WipeCount);                       // log keeps history
    }
}
