using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Services;
using PocketTools.Tools;

namespace PocketTools.Features.Home;

public partial class HomeViewModel(ToolRegistry registry, FavouritesService favourites, RecentsService recents) : ObservableObject
{
    public ObservableCollection<ToolGroup> Groups { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    partial void OnSearchTextChanged(string value) => Refresh();

    /// <summary>Rebuilds the sections. Called on appearing, so favourites and recents changed in a tool show up.</summary>
    public void Refresh()
    {
        var favouriteIds = favourites.Ids;
        ToolTile Tile(ITool tool) => new(tool, favouriteIds.Contains(tool.Id));

        Groups.Clear();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var results = registry.Search(SearchText).Select(Tile).ToList();
            if (results.Count > 0)
            {
                Groups.Add(new ToolGroup("Results", results));
            }

            return;
        }

        var favouriteTiles = favouriteIds.Select(registry.Find).OfType<ITool>().Select(Tile).ToList();
        if (favouriteTiles.Count > 0)
        {
            Groups.Add(new ToolGroup("Favourites", favouriteTiles));
        }

        var recentTiles = recents.Ids
            .Where(id => !favouriteIds.Contains(id))
            .Select(registry.Find).OfType<ITool>().Select(Tile).ToList();
        if (recentTiles.Count > 0)
        {
            Groups.Add(new ToolGroup("Recent", recentTiles));
        }

        Groups.Add(new ToolGroup("All tools", registry.All.Select(Tile).ToList()));
    }

    [RelayCommand]
    private Task OpenTool(ToolTile tile) => Shell.Current.GoToAsync(tile.Id);

    [RelayCommand]
    private Task OpenSettings() => Shell.Current.GoToAsync(Routes.Settings);
}

public sealed record ToolTile(string Id, string Name, string Description, string Icon, bool IsFavourite)
{
    public ToolTile(ITool tool, bool isFavourite)
        : this(tool.Id, tool.Name, tool.Description, tool.Icon, isFavourite)
    {
    }
}

public sealed class ToolGroup(string name, IEnumerable<ToolTile> tiles) : List<ToolTile>(tiles)
{
    public string Name { get; } = name;
}
