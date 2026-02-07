using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class HistoryPage : ContentPage
{
    public HistoryPage(HistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    private async void ContentPage_Appearing(object sender, EventArgs e)
    {
        if (BindingContext is HistoryViewModel vm)
        {
            await vm.PageAppearingCommand.ExecuteAsync(null);
        }
    }
}