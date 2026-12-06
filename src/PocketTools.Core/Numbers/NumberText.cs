using System.Globalization;

namespace PocketTools.Core.Numbers;

/// <summary>Lenient number parsing and readable formatting for user-entered values.</summary>
public static class NumberText
{
    /// <summary>
    /// Parses a number typed with either a comma or a period as the decimal separator.
    /// When both appear, the last one is the decimal separator and the other is a thousands separator
    /// ("1,234.5" and "1.234,5" both give 1234.5). Spaces are ignored.
    /// </summary>
    public static bool TryParse(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var s = text.Replace(" ", string.Empty).Replace(" ", string.Empty).Replace('−', '-');
        var lastComma = s.LastIndexOf(',');
        var lastDot = s.LastIndexOf('.');

        if (lastComma >= 0 && lastDot >= 0)
        {
            var thousands = lastComma > lastDot ? "." : ",";
            s = s.Replace(thousands, string.Empty);
        }

        s = s.Replace(',', '.');
        return double.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value);
    }

    /// <summary>
    /// Formats to about <paramref name="significantDigits"/> significant figures without trailing zeros
    /// or exponent notation, using the given culture's separators (default: current culture).
    /// </summary>
    public static string Format(double value, int significantDigits = 6, CultureInfo? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return "—";
        }

        if (value == 0)
        {
            return "0";
        }

        var magnitude = (int)Math.Floor(Math.Log10(Math.Abs(value)));
        var decimals = Math.Clamp(significantDigits - 1 - magnitude, 0, 12);
        var rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        var format = decimals == 0 ? "#,##0" : "#,##0." + new string('#', decimals);
        var text = rounded.ToString(format, culture);
        return text == "-0" ? "0" : text;
    }
}
