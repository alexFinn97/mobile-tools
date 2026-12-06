using PocketTools.Core.Units;

namespace PocketTools.Core.Tests;

public class UnitConverterTests
{
    private static Unit U(UnitCategory category, string id) => category.FindUnit(id) ?? throw new KeyNotFoundException(id);

    [Theory]
    [InlineData("len.in", "len.cm", 1, 2.54)]
    [InlineData("len.mi", "len.km", 1, 1.609344)]
    [InlineData("len.ft", "len.m", 10, 3.048)]
    public void Length(string from, string to, double value, double expected)
        => Assert.Equal(expected, UnitConverter.Convert(value, U(UnitCatalog.Length, from), U(UnitCatalog.Length, to)), 9);

    [Theory]
    [InlineData("mass.lb", "mass.kg", 1, 0.45359237)]
    [InlineData("mass.st", "mass.lb", 1, 14)]
    [InlineData("mass.lb", "mass.oz", 1, 16)]
    [InlineData("mass.g", "mass.oz", 100, 3.5273962)]
    public void Mass(string from, string to, double value, double expected)
        => Assert.Equal(expected, UnitConverter.Convert(value, U(UnitCatalog.Mass, from), U(UnitCatalog.Mass, to)), 7);

    [Theory]
    [InlineData("vol.pint.uk", "vol.ml", 1, 568.26125)]
    [InlineData("vol.pint.us", "vol.ml", 1, 473.176473)]
    [InlineData("vol.pint.uk", "vol.floz.uk", 1, 20)]
    [InlineData("vol.pint.us", "vol.floz.us", 1, 16)]
    [InlineData("vol.gal.uk", "vol.l", 1, 4.54609)]
    [InlineData("vol.gal.us", "vol.pint.us", 1, 8)]
    [InlineData("vol.cup.us", "vol.tbsp.us", 1, 16)]
    [InlineData("vol.tbsp.us", "vol.tsp.us", 1, 3)]
    [InlineData("vol.tbsp.metric", "vol.tsp.metric", 1, 3)]
    [InlineData("vol.cup.uk", "vol.floz.uk", 1, 10)]
    public void Volume_DistinguishesUkAndUs(string from, string to, double value, double expected)
        => Assert.Equal(expected, UnitConverter.Convert(value, U(UnitCatalog.Volume, from), U(UnitCatalog.Volume, to)), 6);

    [Theory]
    [InlineData("temp.c", "temp.f", 100, 212)]
    [InlineData("temp.c", "temp.f", -40, -40)]
    [InlineData("temp.f", "temp.c", 32, 0)]
    [InlineData("temp.c", "temp.k", 0, 273.15)]
    [InlineData("temp.k", "temp.f", 0, -459.67)]
    public void Temperature(string from, string to, double value, double expected)
        => Assert.Equal(expected, UnitConverter.Convert(value, U(UnitCatalog.Temperature, from), U(UnitCatalog.Temperature, to)), 9);

    [Theory]
    [InlineData(4, "temp.f", 350)]
    [InlineData(1, "temp.f", 275)]
    [InlineData(0.5, "temp.f", 250)]
    [InlineData(0.25, "temp.f", 225)]
    [InlineData(10, "temp.f", 500)]
    [InlineData(6, "temp.c", 204.444444444)]
    public void GasMark_ToTemperature(double mark, string to, double expected)
    {
        var oven = UnitCatalog.OvenTemperature;
        Assert.Equal(expected, UnitConverter.Convert(mark, U(oven, "oven.gas"), U(oven, to)), 6);
    }

    [Theory]
    [InlineData(350, 4)]
    [InlineData(362.5, 4.5)]
    [InlineData(237.5, 0.375)]
    public void GasMark_FromFahrenheit(double fahrenheit, double expectedMark)
    {
        var oven = UnitCatalog.OvenTemperature;
        Assert.Equal(expectedMark, UnitConverter.Convert(fahrenheit, U(oven, "temp.f"), U(oven, "oven.gas")), 9);
    }

    [Theory]
    [InlineData(100)]   // too cool for a gas mark
    [InlineData(300)]   // hotter than gas mark 10
    public void GasMark_OutOfRangeIsNaN(double celsius)
    {
        var oven = UnitCatalog.OvenTemperature;
        Assert.True(double.IsNaN(UnitConverter.Convert(celsius, U(oven, "temp.c"), U(oven, "oven.gas"))));
    }

    [Fact]
    public void FanOven_IsTwentyDegreesLower()
    {
        var oven = UnitCatalog.OvenTemperature;
        Assert.Equal(160, UnitConverter.Convert(180, U(oven, "temp.c"), U(oven, "oven.c.fan")), 9);
    }

    [Fact]
    public void EveryUnit_RoundTripsThroughBase()
    {
        foreach (var category in UnitCatalog.All)
        {
            foreach (var unit in category.Units)
            {
                var value = category == UnitCatalog.OvenTemperature ? 5.0 : 123.456; // 5 is a valid gas mark
                var roundTrip = unit.FromBase(unit.ToBase(value));
                Assert.True(Math.Abs(roundTrip - value) < 1e-9, $"{category.Id}/{unit.Id}: {value} -> {roundTrip}");
            }
        }
    }

    [Fact]
    public void Catalog_IdsAreUniqueAndDefaultsExist()
    {
        Assert.Equal(UnitCatalog.All.Count, UnitCatalog.All.Select(c => c.Id).Distinct().Count());

        foreach (var category in UnitCatalog.All)
        {
            Assert.Equal(category.Units.Count, category.Units.Select(u => u.Id).Distinct().Count());
            Assert.NotNull(category.FindUnit(category.DefaultFromId));
            Assert.NotNull(category.FindUnit(category.DefaultToId));
        }
    }
}
