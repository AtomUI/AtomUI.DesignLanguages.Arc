using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<ArcToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        global.BorderRadiusSM = new CornerRadius(12);
        global.BorderRadiusMD = new CornerRadius(14);
        global.BorderRadiusLG = new CornerRadius(16);

        own.GutterToFlyout = global.SizeXXS;
        own.SolidSeparatorColor = MixOklabOpaque(global.ColorBgSolid, global.ColorTextLightSolid, 0.18);
        own.DangerSeparatorColor = MixOklabOpaque(
            global.ColorError,
            ColorContrast.OnSolid(global.ColorTextLightSolid, global.ColorError),
            0.18);
        own.InsetSeparator = true;
    }

    // Matches ArcUI's CSS `color-mix(in oklab, var(--background) 18%, var(--foreground))` so the divider stays constant on hover/press.
    private static Color MixOklabOpaque(Color start, Color end, double endWeight)
    {
        var (l1, a1, b1) = ToOklab(start);
        var (l2, a2, b2) = ToOklab(end);
        return FromOklab(
            l1 + (l2 - l1) * endWeight,
            a1 + (a2 - a1) * endWeight,
            b1 + (b2 - b1) * endWeight);
    }

    private static (double L, double A, double B) ToOklab(Color color)
    {
        var r = ToLinear(color.R);
        var g = ToLinear(color.G);
        var b = ToLinear(color.B);
        var l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        var m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        var s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
        return (
            0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s,
            1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s,
            0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s);
    }

    private static Color FromOklab(double lVal, double aVal, double bVal)
    {
        var l = Cube(lVal + 0.3963377774 * aVal + 0.2158037573 * bVal);
        var m = Cube(lVal - 0.1055613458 * aVal - 0.0638541728 * bVal);
        var s = Cube(lVal - 0.0894841775 * aVal - 1.2914855480 * bVal);
        return Color.FromArgb(255,
            ToEncoded(4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s),
            ToEncoded(-1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s),
            ToEncoded(-0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s));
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
        var encoded = linear <= 0.0031308 ? linear * 12.92 : 1.055 * Math.Pow(linear, 1d / 2.4) - 0.055;
        return (byte)Math.Round(Math.Clamp(encoded, 0, 1) * 255);
    }
}
