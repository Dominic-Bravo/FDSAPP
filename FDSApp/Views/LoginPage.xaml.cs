using FDSApp.ViewModels;

namespace FDSApp.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(MainPageViewModel mainPageViewModel)
	{
		InitializeComponent();

        BindingContext = mainPageViewModel;
    }
}