//using Android.Media;
using Microsoft.Maui.Controls;
using RecycleSmartApp.Views;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Services;

public class NavigationService : INavigationService
{
    public async Task NavigateToAsync(string pageUrl)
    {
        //try
        //{
        //    if (Shell.Current == null)
        //        throw new InvalidOperationException("Shell navigation is not initialized");
        //    await Shell.Current.GoToAsync(pageUrl);
        //}
        //catch (Exception ex)
        //{
        //    await Application.Current.MainPage.DisplayAlert("Navigation Error", ex.Message, "OK");
        //}public async Task NavigateToAsync(string route)
        
            try
            {
                if (Shell.Current != null)
                {
                    // This is for Shell navigation when authenticated or in Shell context
                    await Shell.Current.GoToAsync(pageUrl);
                }
                else if (Application.Current?.MainPage is NavigationPage navigationPage)
                {
                    // This is for NavigationPage navigation when not authenticated
                    // You'll need to map your routes to actual page instances here
                    switch (pageUrl)
                    {
                        case "LoginPage":
                            // Assuming LoginPage is already the root of NavigationPage, no need to push again
                            // You might want to pop to root if already on a sub-page
                            await navigationPage.PopToRootAsync();
                            break;
                        case "RegisterPage":
                            await navigationPage.PushAsync(new RegisterPage(MauiProgram.CreateMauiApp().Services.GetService<RegisterViewModel>()));
                            break;
                        case "PasswordResetPage":
                            await navigationPage.PushAsync(new PasswordResetPage(MauiProgram.CreateMauiApp().Services.GetService<PasswordResetViewModel>()));
                            break;
                        default:
                            // Handle other non-shell routes if necessary or throw an error
                            await Application.Current.MainPage.DisplayAlert("Navigation Error", $"Unknown route for NavigationPage: {pageUrl}", "OK");
                            break;
                    }
                }
                else
                {
                    throw new InvalidOperationException("Navigation is not initialized correctly (neither Shell nor NavigationPage found as MainPage).");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Navigation Error", ex.Message, "OK");
            }
        }
}