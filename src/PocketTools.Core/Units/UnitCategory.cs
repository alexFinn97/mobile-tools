namespace PocketTools.Core.Units;

/// <summary>A group of units that can be converted between each other.</summary>
/// <param name="Id">Stable identifier, used to remember the last selection.</param>
/// <param name="Name">Name shown in the category picker.</param>
/// <param name="Units">Units in display order.</param>
/// <param name="DefaultFromId">Unit selected in "From" the first time the category is opened.</param>
/// <param name="DefaultToId">Unit selected in "To" the first time the category is opened.</param>
public sealed record UnitCategory(string Id, string Name, IReadOnlyList<Unit> Units, string DefaultFromId, string DefaultToId)
{
    public Unit? FindUnit(string? id) => Units.FirstOrDefault(u => u.Id == id);

    public Unit DefaultFrom => FindUnit(DefaultFromId) ?? Units[0];

    public Unit DefaultTo => FindUnit(DefaultToId) ?? Units[^1];

    public override string ToString() => Name;
}
