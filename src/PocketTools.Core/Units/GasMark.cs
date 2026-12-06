namespace PocketTools.Core.Units;

/// <summary>
/// UK gas marks. The standard table is defined in °F (mark 1 = 275°F, then +25°F per mark;
/// ½ = 250°F, ¼ = 225°F). Values between table points are interpolated linearly.
/// Outside ¼–10 there is no gas mark, so conversions return NaN.
/// </summary>
public static class GasMark
{
    private static readonly (double Mark, double Fahrenheit)[] Table =
    [
        (0.25, 225), (0.5, 250), (1, 275), (2, 300), (3, 325), (4, 350),
        (5, 375), (6, 400), (7, 425), (8, 450), (9, 475), (10, 500),
    ];

    public static double ToFahrenheit(double mark) => Interpolate(mark, t => t.Mark, t => t.Fahrenheit);

    public static double FromFahrenheit(double fahrenheit) => Interpolate(fahrenheit, t => t.Fahrenheit, t => t.Mark);

    public static double ToCelsius(double mark) => (ToFahrenheit(mark) - 32) * 5 / 9;

    public static double FromCelsius(double celsius) => FromFahrenheit(celsius * 9 / 5 + 32);

    private static double Interpolate(
        double x,
        Func<(double Mark, double Fahrenheit), double> getX,
        Func<(double Mark, double Fahrenheit), double> getY)
    {
        const double tolerance = 1e-9;
        if (double.IsNaN(x) || x < getX(Table[0]) - tolerance || x > getX(Table[^1]) + tolerance)
        {
            return double.NaN;
        }

        for (var i = 1; i < Table.Length; i++)
        {
            var (x0, x1) = (getX(Table[i - 1]), getX(Table[i]));
            if (x <= x1 + tolerance)
            {
                var (y0, y1) = (getY(Table[i - 1]), getY(Table[i]));
                return y0 + (Math.Clamp(x, x0, x1) - x0) * (y1 - y0) / (x1 - x0);
            }
        }

        return double.NaN;
    }
}
