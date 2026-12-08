using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using Microsoft.Maui.Platform;
using MauiApplication = Microsoft.Maui.Controls.Application;
using MauiColor = Microsoft.Maui.Graphics.Color;

namespace PocketTools;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        if (MauiApplication.Current is { } app)
        {
            app.RequestedThemeChanged += OnRequestedThemeChanged;
        }

        ApplyNavigationBarColours();
    }

    protected override void OnDestroy()
    {
        if (MauiApplication.Current is { } app)
        {
            app.RequestedThemeChanged -= OnRequestedThemeChanged;
        }

        base.OnDestroy();
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e) => ApplyNavigationBarColours();

    /// <summary>
    /// Makes the system navigation bar (the 3-button bar) blend in with the page background instead of showing
    /// Android's own light/dark contrast strip, and picks button icons that are readable on it.
    /// </summary>
    private void ApplyNavigationBarColours()
    {
        if (Window is not { } window || MauiApplication.Current is not { } app)
        {
            return;
        }

        var dark = app.RequestedTheme == AppTheme.Dark;

        // Android 8.0 (API 26) can't draw dark navigation bar icons, so keep its default bar in light theme.
        if (!dark && !OperatingSystem.IsAndroidVersionAtLeast(27))
        {
            return;
        }

        // Same colours as the page background in Styles.xaml.
        var background = app.Resources.TryGetValue(dark ? "OffBlack" : "White", out var value) && value is MauiColor colour
            ? colour.ToPlatform()
            : (dark ? Android.Graphics.Color.Black : Android.Graphics.Color.White);

        // Android 15+ draws the app edge-to-edge, so the window background shows through the transparent bar.
        window.DecorView.SetBackgroundColor(background);

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            window.NavigationBarContrastEnforced = false;
        }

        // Before Android 15 this colours the bar. From Android 15 the bar isn't drawn with it any more, but Android
        // still forces dark button icons if it's left at a light colour, so set it on every version.
#pragma warning disable CA1422 // Obsolete on Android 35+, still needed as above.
        window.SetNavigationBarColor(background);
#pragma warning restore CA1422

        new WindowInsetsControllerCompat(window, window.DecorView).AppearanceLightNavigationBars = !dark;
    }
}
