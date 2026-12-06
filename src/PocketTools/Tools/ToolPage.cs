using PocketTools.Services;

namespace PocketTools.Tools;

/// <summary>
/// Base page for tools: records the tool in Recents when opened and adds a star
/// toolbar button that adds or removes it from Favourites.
/// </summary>
public abstract class ToolPage : ContentPage
{
    private readonly string _toolId;
    private readonly FavouritesService _favourites;
    private readonly RecentsService _recents;
    private readonly ToolbarItem _favouriteButton;

    protected ToolPage(string toolId, ToolPageServices services)
    {
        _toolId = toolId;
        _favourites = services.Favourites;
        _recents = services.Recents;
        Title = services.Registry.Find(toolId)?.Name ?? toolId;

        _favouriteButton = new ToolbarItem { Order = ToolbarItemOrder.Primary };
        _favouriteButton.Clicked += (_, _) =>
        {
            _favourites.Toggle(_toolId);
            UpdateFavouriteButton();
        };
        ToolbarItems.Add(_favouriteButton);
        UpdateFavouriteButton();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _recents.Record(_toolId);
        UpdateFavouriteButton();
    }

    private void UpdateFavouriteButton()
    {
        var isFavourite = _favourites.IsFavourite(_toolId);
        _favouriteButton.Text = isFavourite ? "Unfavourite" : "Favourite";
        _favouriteButton.IconImageSource = new FontImageSource
        {
            Glyph = isFavourite ? "★" : "☆",
            Size = 24,
            Color = Colors.White,
        };
    }
}

/// <summary>Services every <see cref="ToolPage"/> needs, bundled so tool pages take one extra constructor parameter.</summary>
public sealed record ToolPageServices(ToolRegistry Registry, FavouritesService Favourites, RecentsService Recents);
