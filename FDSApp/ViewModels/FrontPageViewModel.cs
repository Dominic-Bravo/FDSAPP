using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FDSApp.Views;


namespace FDSApp.ViewModels
{
    public partial class FrontPageViewModel : ObservableObject
    {
        [RelayCommand]
        async Task loginPage(string s)
        {
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        [RelayCommand]
        async Task signUpPage(string s)
        {
            await Shell.Current.GoToAsync(nameof(SignUpPage));
        }
    }
}
