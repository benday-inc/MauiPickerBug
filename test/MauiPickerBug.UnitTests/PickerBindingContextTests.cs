using MauiPickerBug.Api;
using MauiPickerBug.Controls;

namespace MauiPickerBug.UnitTests;

/// <summary>
/// Reproduces dotnet/maui#26532: when a Picker's BindingContext is switched between view models,
/// the Picker writes null back into SelectedItem (TwoWay) and wipes a selection the user made.
///
/// This mirrors ItemDetailContentView in MauiPickerBug.Ui, where the Picker's BindingContext is
/// bound to the currently selected list item's PickerViewModel. Selecting a list item that has
/// no picker selection and then selecting one that does wipes the latter's selection.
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

    private static (PickerViewModel withSelection1, PickerViewModel withSelection2, PickerViewModel noSelection) CreateViewModels()
    {
        var withSelection1 = new PickerViewModel();
        withSelection1.Populate(1);

        var withSelection2 = new PickerViewModel();
        withSelection2.Populate(2);

        var noSelection = new PickerViewModel();
        noSelection.Populate();

        return (withSelection1, withSelection2, noSelection);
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

    private static void AssertSelectionsPreserved(PickerViewModel withSelection1, PickerViewModel withSelection2, PickerViewModel noSelection)
    {
        Assert.Multiple(
            () => Assert.Equal("Picker Item 1 Text", withSelection1.SelectedItem?.Text),
            () => Assert.Equal("Picker Item 2 Text", withSelection2.SelectedItem?.Text),
            () => Assert.Null(noSelection.SelectedItem));
    }

    [Fact]
    public void MauiPicker_SwitchingBindingContext_PreservesSelections()
    {
        var (vm1, vm2, none) = CreateViewModels();
        var picker = CreateMauiPicker();

        // Equivalent to clicking: Item 1 -> Item 2 -> Item -1 (no selection) -> Item 1 -> Item 2 -> Item 1
        SwitchThrough(picker, vm1, vm2, none, vm1, vm2, vm1);

        AssertSelectionsPreserved(vm1, vm2, none);
    }

    [Fact]
    public void CustomPicker_SwitchingBindingContext_PreservesSelections()
    {
        var (vm1, vm2, none) = CreateViewModels();
        var picker = CreateCustomPicker();

        SwitchThrough(picker, vm1, vm2, none, vm1, vm2, vm1);

        AssertSelectionsPreserved(vm1, vm2, none);
        Assert.Same(vm1.SelectedItem, picker.SelectedItem);
    }

    [Fact]
    public void CustomPicker_UserSelection_UpdatesOnlyCurrentViewModel()
    {
        var (vm1, vm2, none) = CreateViewModels();
        var picker = CreateCustomPicker();

        picker.BindingContext = none;
        picker.SelectedItem = none.Items[4];
        SwitchThrough(picker, vm1, vm2, none);

        Assert.Equal("Picker Item 5 Text", none.SelectedItem?.Text);
        AssertSelectionsPreserved(vm1, vm2, noSelection: new PickerViewModel());
    }
}
