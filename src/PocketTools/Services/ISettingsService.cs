namespace PocketTools.Services;

/// <summary>Small key-value store for settings and remembered selections.</summary>
public interface ISettingsService
{
    string GetString(string key, string defaultValue);

    void SetString(string key, string value);

    int GetInt(string key, int defaultValue);

    void SetInt(string key, int value);

    IReadOnlyList<string> GetList(string key);

    void SetList(string key, IEnumerable<string> values);
}

/// <summary>Setting keys in one place so they are never mistyped or reused.</summary>
public static class SettingKeys
{
    public const string Theme = "app.theme";
    public const string Favourites = "home.favourites";
    public const string Recents = "home.recents";
    public const string MicrowaveYourWatts = "microwave.yourWatts";
    public const string MicrowavePackageWatts = "microwave.packageWatts";
    public const string ConverterCategory = "converter.category";

    public static string ConverterFrom(string categoryId) => $"converter.{categoryId}.from";

    public static string ConverterTo(string categoryId) => $"converter.{categoryId}.to";
}
