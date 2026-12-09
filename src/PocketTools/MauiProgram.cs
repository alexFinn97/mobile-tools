using Microsoft.Extensions.Logging;
using PocketTools.Features.Home;
using PocketTools.Features.Microwave;
using PocketTools.Features.Settings;
using PocketTools.Features.UnitConverter;
using PocketTools.Services;
using PocketTools.Tools;

namespace PocketTools;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var services = builder.Services;

        // App services
        services.AddSingleton(Preferences.Default);
        services.AddSingleton<ISettingsService, PreferencesSettingsService>();
        services.AddSingleton<FavouritesService>();
        services.AddSingleton<RecentsService>();
        services.AddSingleton<ThemeService>();
        services.AddSingleton<ToolRegistry>();
        services.AddSingleton<ToolPageServices>();

        // App pages
        services.AddSingleton<AppShell>();
        services.AddTransient<HomePage>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();
        Routing.RegisterRoute(Routes.Settings, typeof(SettingsPage));

        // Tools: one line per tool. Each appears on the home screen automatically.
        services.AddTool<MicrowaveTool, MicrowavePage, MicrowaveViewModel>();
        services.AddTool<UnitConverterTool, UnitConverterPage, UnitConverterViewModel>();

#if ANDROID
        // Scroll views pad their bottom edge by the navigation bar's height (SafeAreaEdges on each page) so the end
        // of the content can scroll clear of it. (Android scroll views ignore the keyboard region, so the pages
        // themselves make room for the keyboard.) Draw content in that padding too, so it shows through the
        // transparent navigation bar while scrolling instead of being cut off at its top edge.
        Microsoft.Maui.Handlers.ScrollViewHandler.Mapper.AppendToMapping("DrawUnderNavigationBar",
            (handler, _) => handler.PlatformView.SetClipToPadding(false));

        // SafeAreaEdges doesn't apply to collection views (the home grid), so they pad themselves the same way.
        Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("DrawUnderNavigationBar",
            (handler, _) => BottomInsetPadding.Attach(handler.PlatformView));

        // Colour the status bar strip to match the top bar (see PocketShellRenderer).
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Shell, PocketShellRenderer>());
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
