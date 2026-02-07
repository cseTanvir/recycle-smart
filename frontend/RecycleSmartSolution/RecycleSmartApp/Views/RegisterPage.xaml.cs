using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}