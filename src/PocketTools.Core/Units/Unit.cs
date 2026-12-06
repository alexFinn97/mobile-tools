namespace PocketTools.Core.Units;

/// <summary>
/// A unit of measure. Every unit converts to and from its category's base unit
/// (metre, kilogram, litre, degree Celsius).
/// </summary>
public sealed class Unit
{
    private readonly Func<double, double> _toBase;
    private readonly Func<double, double> _fromBase;

    private Unit(string id, string name, string symbol, Func<double, double> toBase, Func<double, double> fromBase)
    {
        Id = id;
        Name = name;
        Symbol = symbol;
        _toBase = toBase;
        _fromBase = fromBase;
    }

    /// <summary>Stable identifier, used to remember the last selection. Never rename an existing one.</summary>
    public string Id { get; }

    public string Name { get; }

    public string Symbol { get; }

    /// <summary>"Name (symbol)", as shown in pickers.</summary>
    public string DisplayName =>
        Symbol.Length == 0 || string.Equals(Symbol, Name, StringComparison.OrdinalIgnoreCase) ? Name : $"{Name} ({Symbol})";

    /// <summary>A unit that is a fixed multiple of the base unit: base = value × factor.</summary>
    public static Unit Linear(string id, string name, string symbol, double factorToBase)
        => new(id, name, symbol, v => v * factorToBase, v => v / factorToBase);

    /// <summary>A unit with its own conversion, such as °F or gas marks. Return NaN when a value has no equivalent.</summary>
    public static Unit Custom(string id, string name, string symbol, Func<double, double> toBase, Func<double, double> fromBase)
        => new(id, name, symbol, toBase, fromBase);

    public double ToBase(double value) => _toBase(value);

    public double FromBase(double value) => _fromBase(value);

    public override string ToString() => DisplayName;
}
