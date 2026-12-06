namespace PocketTools.Core.Units;

/// <summary>
/// Every unit category the converter offers. Factors are exact legal definitions
/// (e.g. 1 in = 0.0254 m, 1 lb = 0.45359237 kg, 1 UK gal = 4.54609 L, 1 US gal = 231 in³).
/// To add a category, add a property here and include it in <see cref="All"/>.
/// </summary>
public static class UnitCatalog
{
    // Volumes in litres, shared between the Volume and Cooking volume categories.
    private static readonly Unit Millilitre = Unit.Linear("vol.ml", "Millilitre", "ml", 0.001);
    private static readonly Unit Litre = Unit.Linear("vol.l", "Litre", "L", 1);
    private static readonly Unit TeaspoonMetric = Unit.Linear("vol.tsp.metric", "Teaspoon (metric/UK)", "tsp", 0.005);
    private static readonly Unit TablespoonMetric = Unit.Linear("vol.tbsp.metric", "Tablespoon (metric/UK)", "tbsp", 0.015);
    private static readonly Unit TeaspoonUs = Unit.Linear("vol.tsp.us", "Teaspoon (US)", "tsp", 0.00492892159375);
    private static readonly Unit TablespoonUs = Unit.Linear("vol.tbsp.us", "Tablespoon (US)", "tbsp", 0.01478676478125);
    private static readonly Unit FluidOunceUk = Unit.Linear("vol.floz.uk", "Fluid ounce (UK)", "fl oz", 0.0284130625);
    private static readonly Unit FluidOunceUs = Unit.Linear("vol.floz.us", "Fluid ounce (US)", "fl oz", 0.0295735295625);
    private static readonly Unit CupMetric = Unit.Linear("vol.cup.metric", "Cup (metric, 250 ml)", "cup", 0.25);
    private static readonly Unit CupUs = Unit.Linear("vol.cup.us", "Cup (US)", "cup", 0.2365882365);
    private static readonly Unit CupUk = Unit.Linear("vol.cup.uk", "Cup (UK imperial, 10 fl oz)", "cup", 0.284130625);
    private static readonly Unit PintUk = Unit.Linear("vol.pint.uk", "Pint (UK)", "pt", 0.56826125);
    private static readonly Unit PintUs = Unit.Linear("vol.pint.us", "Pint (US)", "pt", 0.473176473);
    private static readonly Unit QuartUk = Unit.Linear("vol.quart.uk", "Quart (UK)", "qt", 1.1365225);
    private static readonly Unit QuartUs = Unit.Linear("vol.quart.us", "Quart (US)", "qt", 0.946352946);
    private static readonly Unit GallonUk = Unit.Linear("vol.gal.uk", "Gallon (UK)", "gal", 4.54609);
    private static readonly Unit GallonUs = Unit.Linear("vol.gal.us", "Gallon (US)", "gal", 3.785411784);

    // Temperatures in degrees Celsius.
    private static readonly Unit Celsius = Unit.Linear("temp.c", "Celsius", "°C", 1);
    private static readonly Unit Fahrenheit = Unit.Custom("temp.f", "Fahrenheit", "°F",
        f => (f - 32) * 5 / 9,
        c => c * 9 / 5 + 32);
    private static readonly Unit Kelvin = Unit.Custom("temp.k", "Kelvin", "K",
        k => k - 273.15,
        c => c + 273.15);

    public static UnitCategory Length { get; } = new("length", "Length",
    [
        Unit.Linear("len.mm", "Millimetre", "mm", 0.001),
        Unit.Linear("len.cm", "Centimetre", "cm", 0.01),
        Unit.Linear("len.m", "Metre", "m", 1),
        Unit.Linear("len.km", "Kilometre", "km", 1000),
        Unit.Linear("len.in", "Inch", "in", 0.0254),
        Unit.Linear("len.ft", "Foot", "ft", 0.3048),
        Unit.Linear("len.yd", "Yard", "yd", 0.9144),
        Unit.Linear("len.mi", "Mile", "mi", 1609.344),
    ], "len.cm", "len.in");

    public static UnitCategory Mass { get; } = new("mass", "Weight",
    [
        Unit.Linear("mass.mg", "Milligram", "mg", 0.000001),
        Unit.Linear("mass.g", "Gram", "g", 0.001),
        Unit.Linear("mass.kg", "Kilogram", "kg", 1),
        Unit.Linear("mass.t", "Tonne", "t", 1000),
        Unit.Linear("mass.oz", "Ounce", "oz", 0.028349523125),
        Unit.Linear("mass.lb", "Pound", "lb", 0.45359237),
        Unit.Linear("mass.st", "Stone", "st", 6.35029318),
        Unit.Linear("mass.ton.uk", "Ton (UK long)", "ton", 1016.0469088),
        Unit.Linear("mass.ton.us", "Ton (US short)", "ton", 907.18474),
    ], "mass.g", "mass.oz");

    public static UnitCategory Volume { get; } = new("volume", "Volume",
    [
        Millilitre, Litre,
        TeaspoonMetric, TablespoonMetric, TeaspoonUs, TablespoonUs,
        FluidOunceUk, FluidOunceUs,
        CupMetric, CupUk, CupUs,
        PintUk, PintUs, QuartUk, QuartUs, GallonUk, GallonUs,
    ], "vol.l", "vol.pint.uk");

    public static UnitCategory Temperature { get; } = new("temperature", "Temperature",
        [Celsius, Fahrenheit, Kelvin], "temp.c", "temp.f");

    public static UnitCategory CookingVolume { get; } = new("cooking-volume", "Cooking volume",
    [
        Millilitre,
        TeaspoonMetric, TablespoonMetric, TeaspoonUs, TablespoonUs,
        FluidOunceUk, FluidOunceUs,
        CupMetric, CupUk, CupUs,
        PintUk, PintUs, Litre,
    ], "vol.cup.us", "vol.ml");

    public static UnitCategory OvenTemperature { get; } = new("oven", "Oven temperature",
    [
        Celsius,
        Unit.Custom("oven.c.fan", "Celsius, fan oven (−20°)", "°C fan", fan => fan + 20, c => c - 20),
        Fahrenheit,
        Unit.Custom("oven.gas", "Gas mark", "gas mark", GasMark.ToCelsius, GasMark.FromCelsius),
    ], "oven.gas", "temp.c");

    /// <summary>All categories, in the order shown in the picker.</summary>
    public static IReadOnlyList<UnitCategory> All { get; } =
        [Length, Mass, Volume, Temperature, CookingVolume, OvenTemperature];

    public static UnitCategory? FindCategory(string? id) => All.FirstOrDefault(c => c.Id == id);
}
