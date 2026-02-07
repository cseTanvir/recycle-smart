// ClassificationViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models;
using System.Collections.ObjectModel;
using RecycleSmartApp.Services;
using Microsoft.Maui.Controls;

namespace RecycleSmartApp.ViewModels;

public partial class ClassificationViewModel(IImageService imageService, IApiService apiService) : ObservableObject
{
    private readonly IImageService _imageService = imageService;
    private readonly IApiService _apiService = apiService;

    [ObservableProperty]
    private ClassificationResult? result;

    [RelayCommand]
    private async Task PickAndClassifyImageAsync()
    {
        try
        {
            var image = await _imageService.PickImageAsync();
            if (image == null) return;

            // Ensure the image stream is at the beginning if needed
            if (image.Value.Stream.CanSeek)
            {
                image.Value.Stream.Seek(0, SeekOrigin.Begin);
            }

            Result = await _apiService.ClassifyImageAsync(image.Value.Stream, image.Value.FileName);

            // MODIFIED: Remove reference to Result.Confidence as it's not returned by the backend
            await Application.Current.MainPage.DisplayAlert("Result", $"Classified as {Result.Classification}", "OK");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
