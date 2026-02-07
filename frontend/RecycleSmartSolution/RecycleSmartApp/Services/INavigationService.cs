namespace RecycleSmartApp.Services;

public interface INavigationService
{
    Task NavigateToAsync(string route);
}