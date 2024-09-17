using FDSApp.ViewModels;

namespace FDSApp.Views;

public partial class WeatherForecastPage : ContentPage
{
	public WeatherForecastPage(WeatherForecastViewModel weatherForecastViewModel)
	{
		InitializeComponent();

        BindingContext = weatherForecastViewModel;
    }
}