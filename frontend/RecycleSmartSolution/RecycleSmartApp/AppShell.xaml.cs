using Microsoft.Maui.Controls;

namespace RecycleSmartApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        //Routing.RegisterRoute("LoginPage", typeof(Views.LoginPage));
        //Routing.RegisterRoute("RegisterPage", typeof(Views.RegisterPage));
        //Routing.RegisterRoute("PasswordResetPage", typeof(Views.PasswordResetPage));
        Routing.RegisterRoute("MainPage", typeof(Views.MainPage));
        Routing.RegisterRoute("LoginPage", typeof(Views.LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(Views.RegisterPage));
        Routing.RegisterRoute("PasswordResetPage", typeof(Views.PasswordResetPage));
        Routing.RegisterRoute("ClassificationPage", typeof(Views.ClassificationPage));
        Routing.RegisterRoute("DropOffPage", typeof(Views.DropOffPage));
        Routing.RegisterRoute("HistoryPage", typeof(Views.HistoryPage));
    }
}