using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

internal static class ArcFoundation
{
    internal static void DefineSeeds(in DesignVariant variant, DesignToken seed)
    {
        var dark = variant.IsDark;
        seed.ColorPrimary = ArcAccents.GetSeed(ArcAccent.Neutral);
        seed.ColorBgBase = ArcColor.FromOklch(dark ? 0.19 : 1);
        seed.ColorTextBase = ArcColor.FromOklch(dark ? 0.96 : 0.15);
        seed.ColorSuccess = dark ? ArcColor.FromOklch(0.79, 0.14, 162) : ArcColor.FromOklch(0.50, 0.12, 162);
        seed.ColorWarning = dark ? ArcColor.FromOklch(0.83, 0.12, 78) : ArcColor.FromOklch(0.55, 0.12, 68);
        seed.ColorError = dark ? ArcColor.FromOklch(0.71, 0.155, 8) : ArcColor.FromOklch(0.53, 0.18, 10);
        seed.ColorInfo = dark ? ArcColor.FromOklch(0.79, 0.095, 236) : ArcColor.FromOklch(0.51, 0.11, 240);
        seed.FontFamily = ArcTypography.Body;
        seed.FontSize = 14;
        seed.LineWidth = 1;
        seed.BorderRadius = new CornerRadius(18);
        seed.ControlHeight = 44;
        seed.SizeStep = 4;
        seed.SizeUnit = 4;
        seed.EnableInteractionEffect = true;
        seed.EnableMotion = true;
    }

    internal static void DeriveLanguage(in DesignVariant variant, DesignToken seed, ArcToken language)
    {
        var dark = variant.IsDark;
        var accent = ArcAccents.Resolve(seed.ColorPrimary, dark);
        language.Surface = ArcColor.FromOklch(dark ? 0.215 : 1);
        language.SurfaceRaised = ArcColor.FromOklch(dark ? 0.24 : 1);
        language.SurfaceMuted = ArcColor.FromOklch(dark ? 0.26 : 0.978);
        language.Border = ArcColor.FromOklch(dark ? 0.29 : 0.935);
        language.BorderSubtle = ArcColor.FromOklch(dark ? 0.25 : 0.965);
        language.BorderStrong = ArcColor.FromOklch(dark ? 0.40 : 0.82);
        language.SkeletonFill = ArcColor.MixOpaque(language.Surface, language.BorderStrong, 0.38);
        language.Accent = accent.Accent;
        language.AccentStrong = accent.Strong;
        language.AccentSubtle = accent.Subtle;
        language.AccentForeground = accent.Foreground;
        language.ControlOn = accent.ControlOn;
        language.ControlGlyph = accent.Glyph;
        language.ControlTrack = ArcColor.FromOklch(dark ? 0.33 : 0.895);
        language.ControlTrackHover = ArcColor.FromOklch(dark ? 0.37 : 0.86);
        language.ControlThumb = ArcColor.FromOklch(dark ? 0.97 : 1);
        language.ControlThumbOn = accent.ThumbOn;
        language.ControlFill = accent.Fill;
        language.ControlOnSubtle = ArcColor.Fade(language.ControlOn, 0.1);
        language.FocusOutline = ArcColor.Fade(language.AccentStrong, 0.72);
        language.GradientFrom = dark ? ArcColor.FromOklch(0.38, 0.05, 300) : ArcColor.FromOklch(0.90, 0.045, 300);
        language.GradientTo = dark ? ArcColor.FromOklch(0.40, 0.045, 60) : ArcColor.FromOklch(0.92, 0.045, 65);
        language.GradientForeground = dark ? ArcColor.FromOklch(0.96, 0.005, 300) : ArcColor.FromOklch(0.22, 0.01, 300);
        language.PanelRadius = 26;
        language.SurfaceRadius = 34;
        language.PillRadius = 9999;
        language.DisplayFontFamily = ArcTypography.Display;
        language.CodeFontFamily = ArcTypography.Code;
    }
}
