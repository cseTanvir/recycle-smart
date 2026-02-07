using Microsoft.Maui.Controls;
using RecycleSmartApp.ViewModels;

namespace RecycleSmartApp.Views;

public partial class ClassificationPage : ContentPage
{
    public ClassificationPage(ClassificationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}