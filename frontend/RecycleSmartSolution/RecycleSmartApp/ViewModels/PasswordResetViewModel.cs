// PasswordResetViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Services;
using Microsoft.Maui.Controls;

namespace RecycleSmartApp.ViewModels;

public partial class PasswordResetViewModel(IApiService apiService, INavigationService navigationService) : ObservableObject
{
    private readonly IApiService _apiService = apiService;
    private readonly INavigationService _navigationService = navigationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string resetToken = string.Empty;

    [ObservableProperty]
    private string newPassword = string.Empty;

    [ObservableProperty]
    private string confirmNewPassword = string.Empty;

    [ObservableProperty]
    private bool isRequestSectionVisible = true; // Controls visibility of the "Request Reset Link" section

    [ObservableProperty]
    private bool isResetSectionVisible = false; // Controls visibility of the "Complete Reset" section

    [RelayCommand]
    private async Task RequestResetAsync()
    {
        try
        {
            await _apiService.RequestPasswordResetAsync(Email);
            await Application.Current.MainPage.DisplayAlert("Success", "Password reset link sent to your email. Please check your inbox and enter the token and new password.", "OK");

            // On success, hide the request section and show the reset section
            IsRequestSectionVisible = false;
            IsResetSectionVisible = true;
        }
        catch (Exception ex)
        {
            // On error, remain on the request section
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            IsRequestSectionVisible = true; // Ensure it's visible
            IsResetSectionVisible = false; // Ensure it's hidden
        }
    }

    [RelayCommand]
    private async Task CompleteResetAsync()
    {
        if (string.IsNullOrWhiteSpace(ResetToken) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmNewPassword))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Please fill in all fields (Token, New Password, Confirm New Password).", "OK");
            return;
        }

        if (NewPassword != ConfirmNewPassword)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "New passwords do not match.", "OK");
            return;
        }

        try
        {
            await _apiService.CompletePasswordResetAsync(ResetToken, NewPassword);
            await Application.Current.MainPage.DisplayAlert("Success", "Password reset successfully. You can now log in with your new password.", "OK");
            await _navigationService.NavigateToAsync("LoginPage"); // Navigate back to login
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            // If there's an error in completing reset, keep the reset section visible
            IsRequestSectionVisible = false;
            IsResetSectionVisible = true;
        }
    }

    [RelayCommand]
    private async Task NavigateToLoginAsync()
    {
        // When navigating back to login, ensure the reset page reverts to its initial state
        IsRequestSectionVisible = true;
        IsResetSectionVisible = false;
        await _navigationService.NavigateToAsync("LoginPage");
    }
}