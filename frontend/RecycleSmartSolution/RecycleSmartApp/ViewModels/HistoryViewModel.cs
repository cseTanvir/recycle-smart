//// HistoryViewModel.cs
//using CommunityToolkit.Mvvm.ComponentModel;
//using CommunityToolkit.Mvvm.Input;
//using CommunityToolkit.Mvvm.Messaging; // Add this
//using RecycleSmartApp.Models;
//using RecycleSmartApp.Services;
//using System.Collections.ObjectModel;
//using System.Linq; // For checking if history is empty

//namespace RecycleSmartApp.ViewModels;

//// Implement IRecipient for your message type and inject IMessenger
//public partial class HistoryViewModel(IApiService apiService, IMessenger messenger) : ObservableObject, IRecipient<NewClassificationMessage>
//{
//    private readonly IApiService _apiService = apiService;
//    private readonly IMessenger _messenger = messenger; // Store the messenger

//    [ObservableProperty]
//    private ObservableCollection<ClassificationResult> history = new();

//    [ObservableProperty]
//    private bool isRefreshing; // For the pull-to-refresh indicator

//    public HistoryViewModel() : this(
//        App.Current.Handler.MauiContext.Services.GetService<IApiService>(),
//        App.Current.Handler.MauiContext.Services.GetService<IMessenger>()
//    )
//    {
//        // Parameterless constructor for XAML design time (if needed),
//        // but typically DI handles this. Ensure your App.MauiProgram.cs
//        // registers ViewModels correctly.
//        // For runtime, the parameterized constructor will be used by DI.
//    }

//    // Constructor with injected services
//    public HistoryViewModel(IApiService apiService, IMessenger messenger)
//    {
//        _apiService = apiService;
//        _messenger = messenger;

//        // Register for messages when the ViewModel is created
//        _messenger.Register<NewClassificationMessage>(this, (r, m) => r.Receive(m));
//    }

//    // Method to handle the message
//    public void Receive(NewClassificationMessage message)
//    {
//        // Prepend the new item to the history list
//        // Ensure you don't add duplicates if a full refresh is also triggered shortly after
//        // A simple check could be to see if the item already exists by ID
//        if (!History.Any(h => h.Id == message.NewClassification.Id))
//        {
//            History.Insert(0, message.NewClassification);
//        }
//    }

//    // This command will be called when the page appears
//    [RelayCommand]
//    private async Task OnPageAppearingAsync()
//    {
//        // Only load if history is empty. This prevents unnecessary calls on navigation back.
//        if (History.Count == 0)
//        {
//            await LoadHistoryAsync();
//        }
//    }

//    // This command will be called for pull-to-refresh
//    [RelayCommand]
//    private async Task RefreshHistoryAsync()
//    {
//        await LoadHistoryAsync();
//    }

//    private async Task LoadHistoryAsync()
//    {
//        if (IsRefreshing) return; // Prevent multiple simultaneous refreshes

//        IsRefreshing = true;
//        try
//        {
//            var results = await _apiService.GetHistoryAsync();
//            History.Clear(); // Clear existing data before adding fresh data
//            foreach (var result in results)
//            {
//                History.Add(result);
//            }
//        }
//        catch (Exception ex)
//        {
//            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
//        }
//        finally
//        {
//            IsRefreshing = false;
//        }
//    }
//}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecycleSmartApp.Models;
using RecycleSmartApp.Services;
using System.Collections.ObjectModel;

namespace RecycleSmartApp.ViewModels;

public partial class HistoryViewModel(IApiService apiService) : ObservableObject
{
    private readonly IApiService _apiService = apiService;

    [ObservableProperty]
    private ObservableCollection<ClassificationResult> history = new();

    [RelayCommand]
    private async Task OnPageAppearingAsync()
    {
       if (History.Count == 0)
        {
            await LoadHistoryAsync();
        }
    }
         
    private async Task LoadHistoryAsync()
    {

        try
        {
            var results = await _apiService.GetHistoryAsync();
            History.Clear();
            foreach (var result in results)
            {
                History.Add(result);
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }

}