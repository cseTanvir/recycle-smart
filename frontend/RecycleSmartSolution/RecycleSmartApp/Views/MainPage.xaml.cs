using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void ContentPage_Appearing(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            await vm.PageAppearingCommand.ExecuteAsync(null);
        }
    }
}