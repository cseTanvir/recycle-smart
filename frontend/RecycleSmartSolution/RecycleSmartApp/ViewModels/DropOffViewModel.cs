using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using RecycleSmartApp.Services;

namespace RecycleSmartApp.ViewModels;

public partial class DropOffViewModel(IApiService apiService)  : ObservableObject
{
    private readonly IApiService _apiService = apiService;

    [ObservableProperty]
    private ObservableCollection<DropOffPoint> dropOffPoints = new();

    // Use constructor initializer instead

    [RelayCommand]
    private async Task OnPageAppearingAsync()
    {
        try
        {
            await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            var results = await _apiService.GetDropOffPointsAsync();
            DropOffPoints.Clear();
            foreach (var result in results)
            {
                DropOffPoints.Add(result);
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

        [RelayCommand]
    private async Task NavigateToPointAsync(DropOffPoint point)
    {
        try
        {
            await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            var uri = new Uri($"geo:{point.Latitude},{point.Longitude}?q={point.Name}");
            await Launcher.OpenAsync(uri);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}