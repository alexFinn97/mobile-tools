using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using PocketTools.Core.Microwave;
using PocketTools.Features.Microwave;
using PocketTools.Services;

namespace PocketTools.Features.Settings;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ThemeService _theme;
    private readonly ISettingsService _settings;

    public SettingsViewModel(ThemeService theme, ISettingsService settings)
    {
        _theme = theme;
        _settings = settings;
        SelectedThemeIndex = (int)theme.Current;
        YourWattsText = settings.GetInt(SettingKeys.MicrowaveYourWatts, MicrowaveViewModel.DefaultYourWatts)
            .ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>In <see cref="ThemeChoice"/> order.</summary>
    public IReadOnlyList<string> ThemeOptions { get; } = ["Follow system", "Light", "Dark"];

    public string Version => $"{AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";

    [ObservableProperty]
    public partial int SelectedThemeIndex { get; set; }

    [ObservableProperty]
    public partial string YourWattsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsWattsInvalid { get; set; }

    partial void OnSelectedThemeIndexChanged(int value)
    {
        if (Enum.IsDefined(typeof(ThemeChoice), value))
        {
            _theme.Current = (ThemeChoice)value;
        }
    }

    partial void OnYourWattsTextChanged(string value)
    {
        var valid = int.TryParse(value, NumberStyles.None, CultureInfo.CurrentCulture, out var watts)
            && MicrowaveCalculator.IsValidWattage(watts);
        IsWattsInvalid = !valid;
        if (valid)
        {
            _settings.SetInt(SettingKeys.MicrowaveYourWatts, watts);
        }
    }
}
