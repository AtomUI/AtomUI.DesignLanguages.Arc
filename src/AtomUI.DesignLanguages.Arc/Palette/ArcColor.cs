using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

internal readonly record struct ArcColor(double Lightness, double A, double B)
{
    // The D65 Oklab matrices are from Björn Ottosson's Oklab definition.
    public static ArcColor FromSrgb(Color color)
    {
        var red = ToLinear(color.R);
        var green = ToLinear(color.G);
        var blue = ToLinear(color.B);
        var l = Math.Cbrt(0.4122214708 * red + 0.5363325363 * green + 0.0514459929 * blue);
        var m = Math.Cbrt(0.2119034982 * red + 0.6806995451 * green + 0.1073969566 * blue);
        var s = Math.Cbrt(0.0883024619 * red + 0.2817188376 * green + 0.6299787005 * blue);
        return new ArcColor(
            0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s,
            1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s,
            0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s);
    }

    public static Color FromOklch(double lightness, double chroma = 0, double degrees = 0, double opacity = 1)
    {
        var hue = degrees * Math.PI / 180;
        return new ArcColor(lightness, chroma * Math.Cos(hue), chroma * Math.Sin(hue)).ToSrgb(opacity);
    }

    public Color ToSrgb(double opacity = 1)
    {
        var l = Cube(Lightness + 0.3963377774 * A + 0.2158037573 * B);
        var m = Cube(Lightness - 0.1055613458 * A - 0.0638541728 * B);
        var s = Cube(Lightness - 0.0894841775 * A - 1.2914855480 * B);
        return Color.FromArgb(Byte(opacity),
            ToEncoded(4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s),
            ToEncoded(-1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s),
            ToEncoded(-0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s));
    }

    public static Color Fade(Color color, double fraction) =>
        Color.FromArgb(Byte(color.A / 255d * fraction), color.R, color.G, color.B);

    public static Color MixOpaque(Color start, Color end, double endWeight)
    {
        var from = FromSrgb(start);
        var to = FromSrgb(end);
        return new ArcColor(
            from.Lightness + (to.Lightness - from.Lightness) * endWeight,
            from.A + (to.A - from.A) * endWeight,
            from.B + (to.B - from.B) * endWeight).ToSrgb();
    }

    private static double Cube(double value) => value * value * value;

    private static double ToLinear(byte channel)
    {
        var value = channel / 255d;
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    private static byte ToEncoded(double value)
    {
        var linear = Math.Clamp(value, 0, 1);
        return Byte(linear <= 0.0031308 ? linear * 12.92 : 1.055 * Math.Pow(linear, 1d / 2.4) - 0.055);
    }

    private static byte Byte(double value) => (byte)Math.Round(Math.Clamp(value, 0, 1) * 255);
}
