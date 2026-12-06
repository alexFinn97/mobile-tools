using PocketTools.Tools;

namespace PocketTools.Features.Microwave;

public sealed class MicrowaveTool : ITool
{
    public const string ToolId = "microwave";

    public string Id => ToolId;

    public string Name => "Microwave timer";

    public string Description => "Convert cooking times between microwave wattages";

    public string Icon => "tool_microwave.png";

    public IReadOnlyList<string> Keywords { get; } = ["watt", "wattage", "cooking", "time", "kitchen", "food"];
}
