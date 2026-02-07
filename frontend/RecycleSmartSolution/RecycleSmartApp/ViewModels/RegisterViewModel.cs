using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models;
using RecycleSmartApp.Services;
using Microsoft.Maui.Controls;

namespace RecycleSmartApp.ViewModels;

public partial class RegisterViewModel(IApiService apiService, INavigationService navigationService) : ObservableObject
{
    private readonly IApiService _apiService = apiService;
    private readonly INavigationService _navigationService = navigationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty] 
    private string name = string.Empty; 

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (Password != ConfirmPassword)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Passwords do not match", "OK");
            return;
        }

        try
        {
            var user = new User(Email, Password, Name);
            await _apiService.RegisterAsync(user);
            await Application.Current.MainPage.DisplayAlert("Success", "Registration successful", "OK");
            await _navigationService.NavigateToAsync("LoginPage");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task NavigateToLoginAsync()
    {
        await _navigationService.NavigateToAsync("LoginPage");
    }
}