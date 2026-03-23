using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace Practica7_Contactos;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
        {
            Window.SetStatusBarColor(Android.Graphics.Color.White);
            // LightStatusBar = iconos negros sobre fondo blanco
            var flags = (int)Window.DecorView.SystemUiVisibility;
            flags |= (int)SystemUiFlags.LightStatusBar;
            Window.DecorView.SystemUiVisibility = (StatusBarVisibility)flags;
        }

        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            Window.SetNavigationBarColor(Android.Graphics.Color.White);
            var flags = (int)Window.DecorView.SystemUiVisibility;
            flags |= (int)SystemUiFlags.LightNavigationBar;
            Window.DecorView.SystemUiVisibility = (StatusBarVisibility)flags;
        }
    }
}
