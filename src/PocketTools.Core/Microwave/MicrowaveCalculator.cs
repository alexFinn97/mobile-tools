namespace PocketTools.Core.Microwave;

/// <summary>
/// Converts microwave cooking times between oven wattages.
/// The energy delivered is power × time, so the time scales inversely with wattage:
/// newTime = packageTime × packageWatts ÷ yourWatts.
/// </summary>
public static class MicrowaveCalculator
{
    /// <summary>Package wattages offered as quick-pick presets.</summary>
    public static IReadOnlyList<int> CommonWattages { get; } = [650, 750, 800, 850, 900, 1000];

    /// <summary>Smallest and largest wattage accepted, to catch typos such as 9000.</summary>
    public const int MinWatts = 100;
    public const int MaxWatts = 3000;

    /// <summary>
    /// Converts one cooking time from <paramref name="fromWatts"/> to <paramref name="toWatts"/>,
    /// rounded to the nearest whole second (no coarser rounding).
    /// </summary>
    public static TimeSpan Convert(TimeSpan time, int fromWatts, int toWatts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(time, TimeSpan.Zero);
        ValidateWatts(fromWatts, nameof(fromWatts));
        ValidateWatts(toWatts, nameof(toWatts));

        var seconds = time.TotalSeconds * fromWatts / toWatts;
        return TimeSpan.FromSeconds(Math.Round(seconds, MidpointRounding.AwayFromZero));
    }

    /// <summary>Converts each stage of a multi-stage instruction (e.g. "2 min, stir, 1 min 30").</summary>
    public static IReadOnlyList<TimeSpan> ConvertStages(IEnumerable<TimeSpan> stages, int fromWatts, int toWatts)
        => stages.Select(stage => Convert(stage, fromWatts, toWatts)).ToList();

    public static bool IsValidWattage(int watts) => watts is >= MinWatts and <= MaxWatts;

    /// <summary>Formats a time as m:ss (or h:mm:ss for an hour or more).</summary>
    public static string Format(TimeSpan time)
        => time.TotalHours >= 1
            ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
            : $"{(int)time.TotalMinutes}:{time.Seconds:00}";

    private static void ValidateWatts(int watts, string paramName)
    {
        if (!IsValidWattage(watts))
        {
            throw new ArgumentOutOfRangeException(paramName, watts, $"Wattage must be between {MinWatts} and {MaxWatts}.");
        }
    }
}
