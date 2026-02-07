using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class DropOffPage : ContentPage
{
    public DropOffPage(DropOffViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    private async void ContentPage_Appearing(object sender, EventArgs e)
    {
        if (BindingContext is DropOffViewModel vm)
        {
            await vm.PageAppearingCommand.ExecuteAsync(null);
        }
    }
}