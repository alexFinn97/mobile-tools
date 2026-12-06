namespace PocketTools.Core.Units;

public static class UnitConverter
{
    /// <summary>Converts via the category's base unit. Returns NaN when the value has no equivalent (e.g. 50°C as a gas mark).</summary>
    public static double Convert(double value, Unit from, Unit to)
        => ReferenceEquals(from, to) ? value : to.FromBase(from.ToBase(value));
}
