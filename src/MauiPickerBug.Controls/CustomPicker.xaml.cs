using System.Collections;

namespace MauiPickerBug.Controls;

public partial class CustomPicker : ContentView
{
    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(CustomPicker),
            default(IEnumerable));

    public static readonly BindableProperty SelectedItemProperty =
        BindableProperty.Create(
            nameof(SelectedItem),
            typeof(object),
            typeof(CustomPicker),
            default(object),
            BindingMode.TwoWay);

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public CustomPicker()
    {
        InitializeComponent();
    }

    private void OnPickerButtonClicked(object? sender, EventArgs e)
    {
        Dropdown.IsVisible = !Dropdown.IsVisible;
    }

    private void OnItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        // Only react to a real user selection; ignore the CollectionView clearing its
        // own selection (e.g. when ItemsSource changes).
        if (e.CurrentSelection.FirstOrDefault() is { } selected)
        {
            SelectedItem = selected;
            Dropdown.IsVisible = false;
            Dropdown.SelectedItem = null;
        }
    }
}
