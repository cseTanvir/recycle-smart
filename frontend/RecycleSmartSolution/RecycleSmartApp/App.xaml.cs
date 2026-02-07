using Microsoft.Maui.Controls;
using RecycleSmartApp.Services;
using RecycleSmartApp.ViewModels;
using RecycleSmartApp.Views;
using System.Threading.Tasks;

namespace RecycleSmartApp;

public partial class App : Application
{
    private readonly IAuthService _authService;
    private readonly LoginViewModel _loginViewModel;

    public App(IAuthService authService, LoginViewModel loginViewModel)
    {
        InitializeComponent();
        _authService = authService;
        _loginViewModel = loginViewModel;

        // Set an initial, temporary MainPage (e.g., a blank page or a splash screen)
        // This prevents the UI from appearing broken while authentication loads.
        MainPage = new ContentPage { }; // Or a dedicated SplashScreenPage

        // Start the asynchronous initialization, but don't await directly in the constructor.
        // The underscore (_) is used to explicitly discard the Task, indicating "fire and forget"
        // for top-level async operations that don't need to be awaited by the caller.
        _ = InitializeAuthenticationStatus();
    }

    private async Task InitializeAuthenticationStatus()
    {
        // Attempt to load token from secure storage.
        // This will internally call SecureStorage.GetAsync() and set _token.
        await _authService.GetTokenAsync();

        // Now that the token has been loaded (or attempted to load),
        // determine the correct MainPage based on the authentication status.
        MainPage = _authService.IsAuthenticated ? new AppShell() : new NavigationPage(new LoginPage(_loginViewModel));
    }

    // This method is called from LoginViewModel upon successful login
    public void OnLoginSuccess()
    {
        MainPage = new AppShell();
    }

    // This method is called from a ViewModel upon logout
    public void Logout()
    {
        // The ClearToken() call is handled in the ViewModel, which is good.
        // This method in App.xaml.cs only handles the UI navigation after logout.
        // It retrieves the LoginViewModel again to ensure proper dependency injection.
        var loginViewModel = IPlatformApplication.Current.Services.GetService<LoginViewModel>()!;
        MainPage = new NavigationPage(new LoginPage(loginViewModel));
    }
}