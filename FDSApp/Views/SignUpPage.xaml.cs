using FDSApp.ViewModels;

namespace FDSApp.Views;

public partial class SignUpPage : ContentPage
{
	public SignUpPage(MainPageViewModel mainPageViewModel)
	{
		InitializeComponent();

        BindingContext = mainPageViewModel;
    }
}