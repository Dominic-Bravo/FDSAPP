using FDSApp.Services;
using FDSApp.ViewModels;
using FDSApp.Views;
using Microcharts.Maui;
using Microsoft.Extensions.Logging;

namespace FDSApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMicrocharts()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

//            builder.Services.AddSingleton<IPlatformHttpMessageHandler>(sp =>
//            {
//#if ANDROID

//                return new AndroidHttpMessageHandler();
//#else
//                return null!;
//#endif

//            });

			//builder.Services.AddHttpClient("custom-httpclient", httpClient =>
			//{
			//    var baseAddress = DeviceInfo.Platform == DevicePlatform.Android ? "https://10.0.2.2:7277" : "https://localhost:7277";
			//    httpClient.BaseAddress = new Uri(baseAddress);
			//}).ConfigureHttpMessageHandlerBuilder(configBuilder =>
			//{
			//    var platformMessageHandler = configBuilder.Services.GetRequiredService<IPlatformHttpMessageHandler>();
			//    configBuilder.PrimaryHandler = platformMessageHandler.GetHttpMessageHandler();
			//});

			builder.Services.AddHttpClient("custom-httpclient", httpClient =>
			{
				var baseAddress = DeviceInfo.Platform == DevicePlatform.Android ? "https://10.0.2.2:7277" : "https://localhost:7277";
				httpClient.BaseAddress = new Uri(baseAddress);
			}).ConfigurePrimaryHttpMessageHandler(() =>
			{
				var platformMessageHandler = builder.Services.BuildServiceProvider().GetRequiredService<IPlatformHttpMessageHandler>();
				return platformMessageHandler.GetHttpMessageHandler();
			});

			builder.Services.AddTransient<IPlatformHttpMessageHandler, PlatformHttpMessageHandler>();

			builder.Services.AddSingleton<ClientService>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<FloodDataPage>();
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddTransient<WeatherForecastPage>();
            builder.Services.AddTransient<WeatherForecastViewModel>();
            builder.Services.AddSingleton<FrontPage>();
            builder.Services.AddSingleton<FrontPageViewModel>();

            builder.Services.AddSingleton<NewPage1>();
            builder.Services.AddSingleton<ApiServices>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
