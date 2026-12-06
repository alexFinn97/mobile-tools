namespace PocketTools.Services;

public enum ThemeChoice
{
    System = 0,
    Light = 1,
    Dark = 2,
}

/// <summary>Stores the theme choice and applies it to the running app.</summary>
public sealed class ThemeService(ISettingsService settings)
{
    public ThemeChoice Current
    {
        get => (ThemeChoice)settings.GetInt(SettingKeys.Theme, (int)ThemeChoice.System);
        set
        {
            settings.SetInt(SettingKeys.Theme, (int)value);
            Apply();
        }
    }

    public void Apply(Application? application = null)
    {
        if ((application ?? Application.Current) is { } app)
        {
            app.UserAppTheme = Current switch
            {
                ThemeChoice.Light => AppTheme.Light,
                ThemeChoice.Dark => AppTheme.Dark,
                _ => AppTheme.Unspecified,
            };
        }
    }
}
