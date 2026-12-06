namespace PocketTools.Services;

/// <summary>The most recently opened tools, newest first.</summary>
public sealed class RecentsService(ISettingsService settings)
{
    public const int MaxRecents = 5;

    public IReadOnlyList<string> Ids => settings.GetList(SettingKeys.Recents);

    public void Record(string toolId)
    {
        var ids = Ids.Where(id => id != toolId).Prepend(toolId).Take(MaxRecents);
        settings.SetList(SettingKeys.Recents, ids);
    }
}
