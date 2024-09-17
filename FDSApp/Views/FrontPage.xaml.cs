using FDSApp.ViewModels;

namespace FDSApp.Views;

public partial class FrontPage : ContentPage
{
	public FrontPage(FrontPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}