//using Android.App;
//using Android.Content.PM;
//using Microsoft.Maui;
//using Microsoft.Maui.Controls;

//namespace RecycleSmartApp
//{
//    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
//    public class MainActivity : MauiAppCompatActivity
//    {
//    }
//}

using Android.App;
using Android.Content.PM;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace RecycleSmartApp.Platforms.Android
{
    [Activity(Theme = "@style/Maui.SplashTheme",
              ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
    }
}