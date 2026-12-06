namespace PocketTools.Tools;

public static class ToolServiceCollectionExtensions
{
    /// <summary>
    /// Registers a tool: its <see cref="ITool"/> descriptor (so it appears on the home screen),
    /// its page and view model (resolved through DI), and a Shell route named after the tool's Id.
    /// </summary>
    public static IServiceCollection AddTool<TTool, TPage, TViewModel>(this IServiceCollection services)
        where TTool : class, ITool, new()
        where TPage : Page
        where TViewModel : class
    {
        var tool = new TTool();
        services.AddSingleton<ITool>(tool);
        services.AddTransient<TPage>();
        services.AddTransient<TViewModel>();
        Routing.RegisterRoute(tool.Id, typeof(TPage));
        return services;
    }
}
