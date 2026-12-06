using PocketTools.Tools;

namespace PocketTools.Features.UnitConverter;

public sealed class UnitConverterTool : ITool
{
    public const string ToolId = "unit-converter";

    public string Id => ToolId;

    public string Name => "Unit converter";

    public string Description => "Metric ↔ imperial: length, weight, volume, temperature, cooking";

    public string Icon => "tool_units.png";

    public IReadOnlyList<string> Keywords { get; } =
    [
        "convert", "metric", "imperial", "length", "weight", "mass", "volume", "temperature",
        "cooking", "cups", "oven", "gas mark", "pint", "ounce", "pound", "inch", "mile",
    ];
}
