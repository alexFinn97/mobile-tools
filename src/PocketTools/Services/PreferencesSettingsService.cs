namespace PocketTools.Services;

/// <summary><see cref="ISettingsService"/> backed by MAUI Preferences (Android SharedPreferences).</summary>
public sealed class PreferencesSettingsService(IPreferences preferences) : ISettingsService
{
    // Tool and unit ids never contain this character.
    private const char ListSeparator = '|';

    public string GetString(string key, string defaultValue) => preferences.Get(key, defaultValue);

    public void SetString(string key, string value) => preferences.Set(key, value);

    public int GetInt(string key, int defaultValue) => preferences.Get(key, defaultValue);

    public void SetInt(string key, int value) => preferences.Set(key, value);

    public IReadOnlyList<string> GetList(string key)
        => preferences.Get(key, string.Empty).Split(ListSeparator, StringSplitOptions.RemoveEmptyEntries);

    public void SetList(string key, IEnumerable<string> values)
        => preferences.Set(key, string.Join(ListSeparator, values));
}
