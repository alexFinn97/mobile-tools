using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Core.Numbers;
using PocketTools.Core.Units;
using PocketTools.Services;
using Converter = PocketTools.Core.Units.UnitConverter;

namespace PocketTools.Features.UnitConverter;

public partial class UnitConverterViewModel : ObservableObject
{
    private readonly ISettingsService _settings;

    // True while the unit lists are being swapped, so the pickers' transient null selections are ignored.
    private bool _changingCategory;

    public UnitConverterViewModel(ISettingsService settings)
    {
        _settings = settings;
        Categories = UnitCatalog.All;
        SelectedCategory = UnitCatalog.FindCategory(settings.GetString(SettingKeys.ConverterCategory, string.Empty))
            ?? UnitCatalog.Length;
    }

    public IReadOnlyList<UnitCategory> Categories { get; }

    public ObservableCollection<Unit> Units { get; } = [];

    [ObservableProperty]
    public partial UnitCategory? SelectedCategory { get; set; }

    [ObservableProperty]
    public partial Unit? FromUnit { get; set; }

    [ObservableProperty]
    public partial Unit? ToUnit { get; set; }

    [ObservableProperty]
    public partial string InputText { get; set; } = "1";

    [ObservableProperty]
    public partial string ResultText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SummaryText { get; set; } = string.Empty;

    partial void OnSelectedCategoryChanged(UnitCategory? value)
    {
        if (value is null)
        {
            return;
        }

        _settings.SetString(SettingKeys.ConverterCategory, value.Id);

        _changingCategory = true;
        try
        {
            Units.Clear();
            foreach (var unit in value.Units)
            {
                Units.Add(unit);
            }

            FromUnit = value.FindUnit(_settings.GetString(SettingKeys.ConverterFrom(value.Id), string.Empty)) ?? value.DefaultFrom;
            ToUnit = value.FindUnit(_settings.GetString(SettingKeys.ConverterTo(value.Id), string.Empty)) ?? value.DefaultTo;
        }
        finally
        {
            _changingCategory = false;
        }

        Recalculate();
    }

    partial void OnFromUnitChanged(Unit? value) => OnUnitChanged(value, SettingKeys.ConverterFrom);

    partial void OnToUnitChanged(Unit? value) => OnUnitChanged(value, SettingKeys.ConverterTo);

    partial void OnInputTextChanged(string value) => Recalculate();

    [RelayCommand]
    private void Swap()
    {
        (FromUnit, ToUnit) = (ToUnit, FromUnit);
    }

    private void OnUnitChanged(Unit? unit, Func<string, string> key)
    {
        if (_changingCategory || unit is null || SelectedCategory is null)
        {
            return;
        }

        _settings.SetString(key(SelectedCategory.Id), unit.Id);
        Recalculate();
    }

    private void Recalculate()
    {
        if (FromUnit is not { } from || ToUnit is not { } to)
        {
            ResultText = SummaryText = string.Empty;
            return;
        }

        if (!NumberText.TryParse(InputText, out var value))
        {
            ResultText = "—";
            SummaryText = string.IsNullOrWhiteSpace(InputText) ? "Enter a value" : "Not a number";
            return;
        }

        var result = Converter.Convert(value, from, to);
        if (double.IsNaN(result))
        {
            ResultText = "—";
            SummaryText = "Out of range for this unit";
            return;
        }

        ResultText = $"{NumberText.Format(result)} {to.Symbol}".Trim();
        SummaryText = $"{NumberText.Format(value)} {from.DisplayName} = {NumberText.Format(result)} {to.DisplayName}";
    }
}
