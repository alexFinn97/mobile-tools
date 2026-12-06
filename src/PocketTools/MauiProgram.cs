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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
