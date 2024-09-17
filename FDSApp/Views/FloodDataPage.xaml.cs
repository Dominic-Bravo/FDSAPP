using FDSApp.ViewModels;

namespace FDSApp.Views;

public partial class FloodDataPage : ContentPage
{
    
    public FloodDataPage(MainPageViewModel mainPageViewModel)
	{

		InitializeComponent();

        BindingContext = mainPageViewModel;

    }


}