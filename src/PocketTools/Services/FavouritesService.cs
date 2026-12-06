namespace PocketTools.Services;

/// <summary>Tool ids pinned to the top of the home screen, in the order they were added.</summary>
public sealed class FavouritesService(ISettingsService settings)
{
    public IReadOnlyList<string> Ids => settings.GetList(SettingKeys.Favourites);

    public bool IsFavourite(string toolId) => Ids.Contains(toolId);

    public void Toggle(string toolId)
    {
        var ids = Ids.ToList();
        if (!ids.Remove(toolId))
        {
            ids.Add(toolId);
        }

        settings.SetList(SettingKeys.Favourites, ids);
    }
}
