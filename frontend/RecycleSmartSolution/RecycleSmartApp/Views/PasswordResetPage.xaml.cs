using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class PasswordResetPage : ContentPage
{
    public PasswordResetPage(PasswordResetViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}