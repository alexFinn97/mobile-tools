using System.Globalization;
using PocketTools.Core.Numbers;

namespace PocketTools.Core.Tests;

public class NumberTextTests
{
    [Theory]
    [InlineData("12.5", 12.5)]
    [InlineData("12,5", 12.5)]
    [InlineData("1,234.5", 1234.5)]
    [InlineData("1.234,5", 1234.5)]
    [InlineData(" 7 ", 7)]
    [InlineData("-3.2", -3.2)]
    [InlineData(".5", 0.5)]
    public void TryParse_AcceptsCommaOrPeriod(string text, double expected)
    {
        Assert.True(NumberText.TryParse(text, out var value));
        Assert.Equal(expected, value, 9);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1e400")]
    public void TryParse_RejectsInvalid(string? text)
    {
        Assert.False(NumberText.TryParse(text, out _));
    }

    [Theory]
    [InlineData(2.54, "2.54")]
    [InlineData(1234567.891, "1,234,568")]
    [InlineData(0.000123456789, "0.000123457")]
    [InlineData(176.666666667, "176.667")]
    [InlineData(-0.0000001, "-0.0000001")]
    [InlineData(0, "0")]
    [InlineData(double.NaN, "—")]
    public void Format_UsesSignificantFigures(double value, string expected)
    {
        Assert.Equal(expected, NumberText.Format(value, culture: CultureInfo.InvariantCulture));
    }
}
