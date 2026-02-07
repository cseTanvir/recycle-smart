using CommunityToolkit.Maui.Core;
// If you need other specific features from CommunityToolkit.Maui.Media, keep this using,
// but MediaFile is not from here for IMediaPicker results.
// using CommunityToolkit.Maui.Media;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media; // This is crucial for IMediaPicker
using Microsoft.Maui.Storage; // This is crucial for FileResult

namespace RecycleSmartApp.Services;

public class ImageService(IMediaPicker mediaPicker) : IImageService
{
    private readonly IMediaPicker _mediaPicker = mediaPicker;

    public async Task<(Stream Stream, string FileName)?> PickImageAsync()
    {
        // Request necessary permissions once
        await Permissions.RequestAsync<Permissions.Camera>();
        await Permissions.RequestAsync<Permissions.Photos>(); // Use Photos permission for gallery access on Android/iOS

        // Change MediaFile to FileResult
        FileResult? photo = null;

        // Give the user a choice
        string action = await Application.Current.MainPage.DisplayActionSheet(
            "Select Image Source",
            "Cancel",
            null, // This is for destructive button, not needed here
            "Take Photo",
            "Pick from Gallery"
        );

        switch (action)
        {
            case "Take Photo":
                // Check if camera is available
                if (_mediaPicker.IsCaptureSupported)
                {
                    photo = await _mediaPicker.CapturePhotoAsync();
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Camera is not available on this device.", "OK");
                }
                break;
            case "Pick from Gallery":
                photo = await _mediaPicker.PickPhotoAsync();
                break;
            default:
                // User cancelled or selected "Cancel"
                return null;
        }

        if (photo == null)
        {
            return null; // No photo was selected or captured
        }

        var stream = await photo.OpenReadAsync();
        return (stream, photo.FileName);
    }
}