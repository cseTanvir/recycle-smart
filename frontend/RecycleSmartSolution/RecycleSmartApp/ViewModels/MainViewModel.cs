using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models; // Ensure Impact model is accessible
using RecycleSmartApp.Services;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel; // For ObservableCollection

namespace RecycleSmartApp.ViewModels;

public partial class MainViewModel(IAuthService authService, INavigationService navigationService, IApiService apiService) : ObservableObject
{
    private readonly IAuthService _authService = authService;
    private readonly INavigationService _navigationService = navigationService;
    private readonly IApiService _apiService = apiService; // Inject IApiService

    [ObservableProperty]
    private double totalRecycledWeight;

    [ObservableProperty]
    private ObservableCollection<WasteTypeImpact> wasteTypeBreakdown = new();

    [ObservableProperty]
    private bool isLoadingImpact;

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.ClearToken();
        if (Application.Current is App app)
        {
            app.Logout();
        }
    }

    [RelayCommand]
    private async Task OnPageAppearingAsync()
    {
        if (IsLoadingImpact) return;

        try
        {
            IsLoadingImpact = true;
            var impact = await _apiService.GetImpactAsync();
            TotalRecycledWeight = impact.TotalWeight;

            WasteTypeBreakdown.Clear();
            foreach (var item in impact.ByType)
            {
                WasteTypeBreakdown.Add(item);
            }
        }
        catch (Exception ex)
        {
            // Handle error, e.g., display an alert
            await Application.Current.MainPage.DisplayAlert("Error", $"Failed to load impact data: {ex.Message}", "OK");
        }
        finally
        {
            IsLoadingImpact = false;
        }
    }
}

//using CommunityToolkit.Mvvm.ComponentModel;
 //using CommunityToolkit.Mvvm.Input;
 //using RecycleSmartApp.Services;
 //using Microsoft.Maui.Controls;

//namespace RecycleSmartApp.ViewModels;

//public partial class MainViewModel(IAuthService authService, INavigationService navigationService) : ObservableObject
//{
//    private readonly IAuthService _authService = authService;
//    private readonly INavigationService _navigationService = navigationService;

//    [RelayCommand]
//    private async Task LogoutAsync()
//    {
//        _authService.ClearToken();
//        if (Application.Current is App app)
//    {
//        app.Logout();
//    }
//    }
//}