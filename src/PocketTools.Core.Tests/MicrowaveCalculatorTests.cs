using PocketTools.Core.Microwave;

namespace PocketTools.Core.Tests;

public class MicrowaveCalculatorTests
{
    [Theory]
    [InlineData(180, 800, 900, 160)]   // 3:00 at 800W -> 2:40 at 900W
    [InlineData(180, 900, 800, 203)]   // 3:00 at 900W -> 3:22.5 -> 3:23 (exact seconds, midpoint rounds up)
    [InlineData(120, 650, 1000, 78)]   // 2:00 at 650W -> 1:18
    [InlineData(90, 750, 850, 79)]     // 1:30 at 750W -> 79.41s -> 1:19
    [InlineData(300, 1000, 1000, 300)] // same wattage, unchanged
    [InlineData(0, 800, 900, 0)]
    public void Convert_ScalesTimeInverselyWithWattage(int seconds, int fromW, int toW, int expectedSeconds)
    {
        var result = MicrowaveCalculator.Convert(TimeSpan.FromSeconds(seconds), fromW, toW);

        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), result);
    }

    [Fact]
    public void ConvertStages_ConvertsEachStageIndependently()
    {
        TimeSpan[] stages = [TimeSpan.FromMinutes(2), TimeSpan.FromSeconds(90)];

        var result = MicrowaveCalculator.ConvertStages(stages, 800, 900);

        // 2:00 -> 106.67s -> 1:47; 1:30 -> 80s -> 1:20
        Assert.Equal(new[] { TimeSpan.FromSeconds(107), TimeSpan.FromSeconds(80) }, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    [InlineData(3001)]
    public void Convert_RejectsImplausibleWattage(int watts)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MicrowaveCalculator.Convert(TimeSpan.FromMinutes(1), watts, 800));
        Assert.Throws<ArgumentOutOfRangeException>(() => MicrowaveCalculator.Convert(TimeSpan.FromMinutes(1), 800, watts));
    }

    [Fact]
    public void Convert_RejectsNegativeTime()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MicrowaveCalculator.Convert(TimeSpan.FromSeconds(-1), 800, 900));
    }

    [Theory]
    [InlineData(160, "2:40")]
    [InlineData(5, "0:05")]
    [InlineData(600, "10:00")]
    [InlineData(3725, "1:02:05")]
    public void Format_ShowsMinutesAndSeconds(int seconds, string expected)
    {
        Assert.Equal(expected, MicrowaveCalculator.Format(TimeSpan.FromSeconds(seconds)));
    }
}
