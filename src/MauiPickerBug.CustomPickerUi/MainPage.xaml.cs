using MauiPickerBug.Api;

namespace MauiPickerBug.CustomPickerUi;

public partial class MainPage : ContentPage
{
	private MainViewModel _ViewModel = new MainViewModel();
	
	public MainPage()
	{
		InitializeComponent();

		BindingContext = _ViewModel;
	}

}

