using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ArcButtonTokens
{
    internal static void ApplyStandard(ArcToken arc, DesignToken global, AbstractStandardButtonToken own)
    {
        Apply(arc, global, own);
        own.FontWeight = FontWeight.Medium;
        own.DefaultBorderColorDisabled = global.ColorBorder;
    }

    internal static void Apply(ArcToken arc, DesignToken global, AbstractButtonGeometryToken own)
    {
        own.DefaultBg = global.ColorBgContainer;
        own.DefaultHoverBg = arc.SurfaceMuted;
        own.DefaultActiveBg = arc.SurfaceMuted;
        own.DefaultColor = global.ColorText;
        own.DefaultHoverColor = global.ColorText;
        own.DefaultActiveColor = global.ColorText;
        own.DefaultBorderColor = global.ColorBorder;
        own.DefaultHoverBorderColor = global.ColorBorder;
        own.DefaultActiveBorderColor = global.ColorBorder;
        own.DefaultShadow = global.BoxShadows;
        own.PrimaryShadow = global.BoxShadows;
        own.DangerShadow = default;
        own.DangerColor = ColorContrast.OnSolid(global.ColorTextLightSolid, global.ColorError);
        own.DangerAccentColor = global.ColorError;
        own.PrimaryColor = ColorContrast.OnSolid(arc.AccentForeground, global.ColorPrimary);
        own.PrimaryHoverColor = ColorContrast.OnSolid(own.PrimaryColor, global.ColorPrimaryHover);
        own.PrimaryActiveColor = ColorContrast.OnSolid(own.PrimaryColor, global.ColorPrimaryActive);
        own.SolidTextColor = global.ColorTextLightSolid;
        own.TextHoverBg = arc.SurfaceMuted;
        own.TextTextColor = global.ColorTextSecondary;
        own.TextTextHoverColor = global.ColorText;
        own.TextTextActiveColor = global.ColorText;
        own.DefaultGhostColor = global.ColorBgContainer;
        own.DefaultGhostBorderColor = global.ColorBgContainer;
        own.GhostBg = Colors.Transparent;
        own.LinkColor = global.ColorLink ?? global.ColorPrimaryText;
        own.LinkHoverBg = Colors.Transparent;

        own.RecipeVariants = false;
        own.OutlineOnlyDefaultShadow = false;
        own.DisabledByOpacity = false;
        own.DisabledOpacity = 0.52;
        own.PressMoves = false;
        own.UnderlineLinkOnHover = true;
        own.UnderlineLinkAtRest = false;
        own.BorderColorDisabled = global.ColorBorder;
        own.OnlyIconSize = global.IconSize;
        own.OnlyIconSizeSM = global.IconSizeSM;
        own.OnlyIconSizeLG = global.IconSizeLG;
        own.IconMargin = new Thickness(0, 0, global.SizeXS, 0);
        own.IconEndMargin = new Thickness(global.SizeXS, 0, 0, 0);

        own.ContentFontSize = global.FontSize;
        own.ContentFontSizeSM = global.FontSize;
        own.ContentFontSizeLG = global.FontSize;
        own.ContentLineHeight = own.ContentFontSize * global.RelativeLineHeight;
        own.ContentLineHeightSM = own.ContentFontSizeSM * global.RelativeLineHeightSM;
        own.ContentLineHeightLG = own.ContentFontSizeLG * global.RelativeLineHeightLG;
        own.ContentPadding = Padding(global, global.ControlHeight, own.ContentLineHeight, global.Size);
        own.ContentPaddingSM = Padding(global, global.ControlHeightSM, own.ContentLineHeightSM, global.SizeSM);
        own.ContentPaddingLG = Padding(global, global.ControlHeightLG, own.ContentLineHeightLG, global.SizeMD);
        own.IconOnyPadding = IconPadding(global, global.ControlHeight, own.OnlyIconSize);
        own.IconOnyPaddingSM = IconPadding(global, global.ControlHeightSM, own.OnlyIconSizeSM);
        own.IconOnyPaddingLG = IconPadding(global, global.ControlHeightLG, own.OnlyIconSizeLG);
        own.CirclePadding = own.IconOnyPadding;
    }

    internal static Thickness Padding(DesignToken global, double height, double lineHeight, double horizontal) =>
        new(Math.Max(0, horizontal - global.LineWidth), VerticalPadding(global, height, lineHeight));

    internal static Thickness IconPadding(DesignToken global, double height, double iconSize) =>
        new(VerticalPadding(global, height, iconSize));

    private static double VerticalPadding(DesignToken global, double height, double contentHeight) =>
        Math.Max(0, (height - contentHeight) / 2 - global.LineWidth);
}
