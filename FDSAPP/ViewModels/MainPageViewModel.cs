using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FDSApp.Models;
using FDSApp.Services;
using FDSApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FDSApp.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {

        [ObservableProperty]
        private RegisterModel registerModel;
        [ObservableProperty]
        private LoginModel loginModel;

        [ObservableProperty]
        private string? userName;
        [ObservableProperty]
        private bool isAuthenticated;

        // FloodDataViewModel

        [ObservableProperty]
        private FloodData floodData;

        [ObservableProperty]
        private string? id;

        [ObservableProperty]
        private string? sensor1;

        [ObservableProperty]
        private string? sensor2;

        [ObservableProperty]
        private string? sensor3;

        // end

        private readonly ClientService clientService;
        public MainPageViewModel(ClientService clientService)
        {
            this.clientService = clientService;
            RegisterModel = new();
            LoginModel = new();
            IsAuthenticated = false;
            GetUserNameFromSecuredStorage();
            GetFloodDataFromSecuredStorage();
        }

        [RelayCommand]
        private async Task Register()
        {
            await clientService.Register(RegisterModel);
        }

        [RelayCommand]
        private async Task Login()
        {
            await clientService.Login(LoginModel);
            GetUserNameFromSecuredStorage();
            GetFloodDataFromSecuredStorage();
        }

        [RelayCommand]
        private async Task Logout()
        {
            SecureStorage.Default.Remove("Authentication");
            IsAuthenticated = false;
            UserName = "Guest";
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task GoToWeatherForecast()
        {
            await Shell.Current.GoToAsync(nameof(WeatherForecastPage));
        }


        private async void GetUserNameFromSecuredStorage()
        {
            if (!string.IsNullOrEmpty(UserName) && userName! != "Guest")
            {
                IsAuthenticated = true;
                return;
            }
            var serializedLoginResponseInStorage = await SecureStorage.Default.GetAsync("Authentication");
            if (serializedLoginResponseInStorage != null)
            {
                UserName = JsonSerializer.Deserialize<LoginResponse>(serializedLoginResponseInStorage)!.UserName!;
                IsAuthenticated = true;
                return;
            }
            UserName = "Guest";
            IsAuthenticated = false;
        }

        private async void GetFloodDataFromSecuredStorage()
        {
            if (!string.IsNullOrEmpty(Id) && id! != "notavailable")
            {
                IsAuthenticated = true;
                return;
            }
            var serializedLoginResponseInStorage = await SecureStorage.Default.GetAsync("Authentication");
            if (serializedLoginResponseInStorage != null)
            {
                Sensor1 = JsonSerializer.Deserialize<FloodData>(serializedLoginResponseInStorage)!.Sensor1!;
                Sensor2 = JsonSerializer.Deserialize<FloodData>(serializedLoginResponseInStorage)!.Sensor1!;
                Sensor3 = JsonSerializer.Deserialize<FloodData>(serializedLoginResponseInStorage)!.Sensor1!;
                IsAuthenticated = true;
                return;
            }
            Sensor1 = "notavailable";
            Sensor2 = "notavailable";
            Sensor3 = "notavailable";
            IsAuthenticated = false;
        }
    }
}
