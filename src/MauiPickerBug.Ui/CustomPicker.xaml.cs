using MauiPickerBug.Api;

namespace MauiPickerBug.Ui;

public partial class CustomPicker : ContentView
{
    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(
            nameof(ItemsSource),
            typeof(IEnumerable<PickerItemViewModel>),
            typeof(CustomPicker),
            default(IEnumerable<PickerItemViewModel>));

    public static readonly BindableProperty SelectedItemProperty =
        BindableProperty.Create(
            nameof(SelectedItem),
            typeof(PickerItemViewModel),
            typeof(CustomPicker),
            default(PickerItemViewModel),
            BindingMode.TwoWay);

    public IEnumerable<PickerItemViewModel> ItemsSource
    {
        get => (IEnumerable<PickerItemViewModel>)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public PickerItemViewModel SelectedItem
    {
        get => (PickerItemViewModel)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public CustomPicker()
    {
        InitializeComponent();
    }

    private void OnPickerButtonClicked(object sender, EventArgs e)
    {
        // Toggle dropdown visibility
        Dropdown.IsVisible = !Dropdown.IsVisible;
    }

    private void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is PickerItemViewModel selected)
        {
            SelectedItem = selected;
            Dropdown.IsVisible = false; // Hide dropdown after selection
        }
    }
}