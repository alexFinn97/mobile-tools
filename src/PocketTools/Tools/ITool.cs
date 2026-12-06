namespace PocketTools.Tools;

/// <summary>
/// Describes one tool shown on the home screen. Implement this once per tool and register it with
/// <see cref="ToolServiceCollectionExtensions.AddTool{TTool, TPage, TViewModel}"/> in MauiProgram.
/// </summary>
public interface ITool
{
    /// <summary>Stable identifier. Also the Shell route, and the key used for favourites and recents, so never change it.</summary>
    string Id { get; }

    string Name { get; }

    string Description { get; }

    /// <summary>Image file name from Resources/Images, as a .png (MAUI converts the .svg at build time).</summary>
    string Icon { get; }

    /// <summary>Extra words the home search should match, e.g. "oven" for the microwave tool.</summary>
    IReadOnlyList<string> Keywords { get; }
}
