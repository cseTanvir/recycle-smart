using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models;
using RecycleSmartApp.Services;
using Microsoft.Maui.Controls;

namespace RecycleSmartApp.ViewModels;

public partial class LoginViewModel(IApiService apiService, INavigationService navigationService) : ObservableObject
{
    private readonly IApiService _apiService = apiService;
    private readonly INavigationService _navigationService = navigationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [RelayCommand]
    private async Task LoginAsync()
    {
        try
        {
            var user = new User(Email, Password);
            await _apiService.LoginAsync(user);
            // Switch to AppShell after successful login
            (Application.Current as App)?.OnLoginSuccess();
            await _navigationService.NavigateToAsync("///MainPage");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task NavigateToRegisterAsync()
    {
        await _navigationService.NavigateToAsync("RegisterPage");
    }

    [RelayCommand]
    private async Task NavigateToPasswordResetAsync()
    {
        await _navigationService.NavigateToAsync("PasswordResetPage");
    }
}
//using CommunityToolkit.Mvvm.ComponentModel;
 //using CommunityToolkit.Mvvm.Input;
 //using RecycleSmartApp.Models;
 //using RecycleSmartApp.Services;
 //using Microsoft.Maui.Controls;

//namespace RecycleSmartApp.ViewModels;

//public partial class LoginViewModel(IApiService apiService, INavigationService navigationService) : ObservableObject
//{
//    private readonly IApiService _apiService = apiService;
//    private readonly INavigationService _navigationService = navigationService;

//    [ObservableProperty]
//    private string email = string.Empty;

//    [ObservableProperty]
//    private string password = string.Empty;

//    [RelayCommand]
//    private async Task LoginAsync()
//    {
//        try
//        {
//            var user = new User(Email, Password);
//            await _apiService.LoginAsync(user);
//            await _navigationService.NavigateToAsync("MainPage");
//        }
//        catch (Exception ex)
//        {
//            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
//        }
//    }

//    [RelayCommand]
//    private async Task NavigateToRegisterAsync()
//    {
//        await _navigationService.NavigateToAsync("RegisterPage");
//    }

//    [RelayCommand]
//    private async Task NavigateToPasswordResetAsync()
//    {
//        await _navigationService.NavigateToAsync("PasswordResetPage");
//    }
//}