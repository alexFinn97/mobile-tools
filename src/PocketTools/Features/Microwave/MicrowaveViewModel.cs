using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Core.Microwave;
using PocketTools.Services;

namespace PocketTools.Features.Microwave;

public partial class MicrowaveViewModel : ObservableObject
{
    public const int DefaultYourWatts = 900;
    public const int DefaultPackageWatts = 800;

    private readonly ISettingsService _settings;

    public MicrowaveViewModel(ISettingsService settings)
    {
        _settings = settings;
        Presets = new(MicrowaveCalculator.CommonWattages.Select(w => new WattagePreset(w)));
        Stages = [];
        AddStage();

        // Setting these runs the change handlers, which select the matching preset and calculate.
        YourWattsText = settings.GetInt(SettingKeys.MicrowaveYourWatts, DefaultYourWatts).ToString(CultureInfo.CurrentCulture);
        PackageWattsText = settings.GetInt(SettingKeys.MicrowavePackageWatts, DefaultPackageWatts).ToString(CultureInfo.CurrentCulture);
    }

    public ObservableCollection<WattagePreset> Presets { get; }

    public ObservableCollection<CookStageViewModel> Stages { get; }

    [ObservableProperty]
    public partial string PackageWattsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string YourWattsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? WattsError { get; set; }

    [ObservableProperty]
    public partial string TotalText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool HasMultipleStages { get; set; }

    partial void OnPackageWattsTextChanged(string value)
    {
        var watts = ParseWatts(value);
        foreach (var preset in Presets)
        {
            preset.IsSelected = preset.Watts == watts;
        }

        if (watts is { } w)
        {
            _settings.SetInt(SettingKeys.MicrowavePackageWatts, w);
        }

        Recalculate();
    }

    partial void OnYourWattsTextChanged(string value)
    {
        if (ParseWatts(value) is { } w)
        {
            _settings.SetInt(SettingKeys.MicrowaveYourWatts, w);
        }

        Recalculate();
    }

    [RelayCommand]
    private void SelectPreset(WattagePreset preset) => PackageWattsText = preset.Watts.ToString(CultureInfo.CurrentCulture);

    [RelayCommand]
    private void AddStage()
    {
        Stages.Add(new CookStageViewModel(Recalculate));
        Renumber();
    }

    [RelayCommand]
    private void RemoveStage(CookStageViewModel stage)
    {
        if (Stages.Count > 1 && Stages.Remove(stage))
        {
            Renumber();
        }
    }

    private void Renumber()
    {
        for (var i = 0; i < Stages.Count; i++)
        {
            Stages[i].Number = i + 1;
            Stages[i].CanRemove = Stages.Count > 1;
        }

        HasMultipleStages = Stages.Count > 1;
        Recalculate();
    }

    private void Recalculate()
    {
        var packageWatts = ParseWatts(PackageWattsText);
        var yourWatts = ParseWatts(YourWattsText);

        WattsError = packageWatts is null || yourWatts is null
            ? $"Enter wattages between {MicrowaveCalculator.MinWatts} and {MicrowaveCalculator.MaxWatts} W."
            : null;

        var total = TimeSpan.Zero;
        var anyResult = false;
        foreach (var stage in Stages)
        {
            var time = stage.GetTime();
            if (time is { } t && t > TimeSpan.Zero && packageWatts is { } from && yourWatts is { } to)
            {
                var converted = MicrowaveCalculator.Convert(t, from, to);
                stage.ResultText = MicrowaveCalculator.Format(converted);
                total += converted;
                anyResult = true;
            }
            else
            {
                stage.ResultText = "–:––";
            }
        }

        TotalText = anyResult ? MicrowaveCalculator.Format(total) : "–:––";
    }

    private static int? ParseWatts(string? text)
        => int.TryParse(text, NumberStyles.None, CultureInfo.CurrentCulture, out var watts) && MicrowaveCalculator.IsValidWattage(watts)
            ? watts
            : null;
}

/// <summary>A quick-pick wattage chip.</summary>
public partial class WattagePreset(int watts) : ObservableObject
{
    public int Watts { get; } = watts;

    public string Label => $"{Watts} W";

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}

/// <summary>One stage of the package instructions, e.g. "cook for 2 min 30".</summary>
public partial class CookStageViewModel(Action onChanged) : ObservableObject
{
    [ObservableProperty]
    public partial int Number { get; set; }

    [ObservableProperty]
    public partial bool CanRemove { get; set; }

    [ObservableProperty]
    public partial string MinutesText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SecondsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ResultText { get; set; } = "–:––";

    partial void OnMinutesTextChanged(string value) => onChanged();

    partial void OnSecondsTextChanged(string value) => onChanged();

    /// <summary>The entered time, or null if either box holds something that isn't a whole number. Empty boxes count as 0.</summary>
    public TimeSpan? GetTime()
    {
        if (!TryParsePart(MinutesText, out var minutes) || !TryParsePart(SecondsText, out var seconds))
        {
            return null;
        }

        return TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);
    }

    private static bool TryParsePart(string? text, out int value)
    {
        value = 0;
        return string.IsNullOrWhiteSpace(text)
            || (int.TryParse(text, NumberStyles.None, CultureInfo.CurrentCulture, out value) && value <= 999);
    }
}
