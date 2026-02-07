using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using RecycleSmartApp.Services;
using RecycleSmartApp.ViewModels;
using Microsoft.Maui.Media;
using RecycleSmartApp.Serialization;
using System.Text.Json;

namespace RecycleSmartApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitCamera()
            .UseMauiCommunityToolkit().ConfigureFonts(fonts =>{ 
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); 
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); 
            });


        // Register services
        //builder.Services.AddHttpClient<IApiService, ApiService>(client =>
        //{
        //    client.BaseAddress = new Uri("https://recyclesmart.csetanvir.com/");
        //});
        // Register services
        builder.Services.AddHttpClient<IApiService, ApiService>(client =>
        {
            client.BaseAddress = new Uri("https://recyclesmart.csetanvir.com/");
        });

        //ilder.Services.AddSingleton<IApiService, ApiService>();    

        // Add this line to register IMediaPicker
        builder.Services.AddSingleton<IMediaPicker>(MediaPicker.Default);
        builder.Services.AddSingleton<IImageService, ImageService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        // Register ViewModels as transient to avoid lifecycle issues
        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddSingleton<RegisterViewModel>();
        builder.Services.AddSingleton<PasswordResetViewModel>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<ClassificationViewModel>();
        builder.Services.AddSingleton<DropOffViewModel>();
        builder.Services.AddSingleton<HistoryViewModel>();

        return builder.Build();
    }


}