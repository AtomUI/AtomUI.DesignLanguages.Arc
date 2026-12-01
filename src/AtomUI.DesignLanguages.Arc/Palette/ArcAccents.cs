using AtomUI.Media;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>The named accent palettes available in Arc Foundation.</summary>
public enum ArcAccent
{
    Neutral,
    Violet,
    Blue,
    Green,
    Amber,
    Orange,
    Coral,
    Rose
}

/// <summary>Provides seed colors that select the predefined Arc accent palettes in both appearances.</summary>
public static class ArcAccents
{
    private static readonly Color s_white = Colors.White;
    private static readonly Color s_darkBackground = ArcColor.FromOklch(0.19);

    // Arc Foundation 8302b52. Each preset carries its own foreground and selected-control values.
    private static readonly (AccentColors Light, AccentColors Dark)[] s_presets =
    [
        (new(ArcColor.FromOklch(0.33), ArcColor.FromOklch(0.24), ArcColor.FromOklch(0.33, opacity: 0.10),
             s_white, ArcColor.FromOklch(0.23), s_white, s_white, ArcColor.FromOklch(0.23)),
         new(ArcColor.FromOklch(0.80), ArcColor.FromOklch(0.91), ArcColor.FromOklch(0.80, opacity: 0.13),
             s_darkBackground, ArcColor.FromOklch(0.93), s_darkBackground, s_darkBackground, ArcColor.FromOklch(0.62))),
        Pair("#7747FF", "#5528CE", 0.13, "#7747FF", "#A78BFF", "#C7B7FF", 0.22, "#8A66FF"),
        Pair("#0562EF", "#074DB7", 0.12, "#0562EF", "#6BA3FF", "#A4C7FF", 0.22, "#3B82F6"),
        Pair("#0DB879", "#087C54", 0.13, "#10A870", "#53DCA6", "#93EFD0", 0.20, "#1FAE78", "#102016"),
        Pair("#F3AD20", "#9C6300", 0.16, "#EDA11A", "#FFCB62", "#FFE0A1", 0.20, "#E8A52A", "#20190D",
             lightGlyph: "#2A1C03", darkGlyph: "#241803"),
        Pair("#F48120", "#AA4700", 0.13, "#F07818", "#FFAD5E", "#FFD0A0", 0.20, "#EF873A", "#17130F", "#17130F"),
        Pair("#F15F55", "#B92C27", 0.14, "#EC564B", "#FF9386", "#FFC1BA", 0.20, "#EC6A60", "#21110F"),
        Pair("#ED4E9D", "#AE2570", 0.14, "#E64494", "#FF8BC5", "#FFC0DF", 0.20, "#E457A0", "#250F1B")
    ];

    /// <summary>Gets the seed value to pass as <c>ColorPrimary</c> for the given accent.</summary>
    public static Color GetSeed(ArcAccent accent)
    {
        if ((uint)accent >= s_presets.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(accent));
        }

        return s_presets[(int)accent].Light.Accent;
    }

    internal static AccentColors Resolve(Color seed, bool isDark)
    {
        foreach (var (light, dark) in s_presets)
        {
            if (light.Accent == seed)
            {
                return isDark ? dark : light;
            }
        }

        var lab = ArcColor.FromSrgb(seed);
        var background = isDark ? s_darkBackground : s_white;
        var opacity = seed.A / 255d;
        var accent = isDark ? (lab with { Lightness = Math.Max(0.73, lab.Lightness) }).ToSrgb(opacity) : seed;
        var emphasized = lab with { Lightness = isDark ? Math.Max(0.85, lab.Lightness) : Math.Max(0.13, lab.Lightness - 0.12) };
        var selected = lab with { Lightness = Math.Clamp(lab.Lightness, 0.34, 0.68) };
        var control = selected.ToSrgb(opacity);
        var glyph = ColorContrast.OnSolid(s_white, control, background);
        return new AccentColors(accent, emphasized.ToSrgb(opacity), ArcColor.Fade(seed, isDark ? 0.20 : 0.13),
            ColorContrast.OnSolid(background, accent, background), control, glyph, glyph, control);
    }

    private static (AccentColors Light, AccentColors Dark) Pair(
        string accent, string strong, double lightTint, string lightControl,
        string darkAccent, string darkStrong, double darkTint, string darkControl,
        string? lightForeground = null, string? darkForeground = null,
        string? lightGlyph = null, string? darkGlyph = null)
    {
        var seed = Color.Parse(accent);
        var lightFill = Color.Parse(lightControl);
        var darkFill = Color.Parse(darkControl);
        return (
            new(seed, Color.Parse(strong), ArcColor.Fade(seed, lightTint),
                lightForeground is null ? s_white : Color.Parse(lightForeground),
                lightFill, lightGlyph is null ? s_white : Color.Parse(lightGlyph), s_white, lightFill),
            new(Color.Parse(darkAccent), Color.Parse(darkStrong), ArcColor.Fade(seed, darkTint),
                darkForeground is null ? s_darkBackground : Color.Parse(darkForeground),
                darkFill, darkGlyph is null ? s_white : Color.Parse(darkGlyph), s_white, darkFill));
    }

    internal readonly record struct AccentColors(
        Color Accent, Color Strong, Color Subtle, Color Foreground, Color ControlOn, Color Glyph, Color ThumbOn, Color Fill);
}
