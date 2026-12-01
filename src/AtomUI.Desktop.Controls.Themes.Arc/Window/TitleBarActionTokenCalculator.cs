using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TitleBarActionTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<ArcToken> context,
        DesignToken global,
        AbstractTitleBarActionToken token)
    {
        var language = context.Language;

        token.ActiveBgColor                = global.ColorBgContainer;
        token.ActiveColor                  = global.ColorText;
        token.ActiveHoverBgColor           = language.SurfaceMuted;
        token.ActivePressedBgColor         = global.ColorFill;
        token.CaptionButtonBackgroundInset = new Thickness(global.SizeUnit / 2);
        token.InactiveBgColor              = global.ColorBgLayout;
        token.InactiveColor                = global.ColorTextTertiary;
        token.InactiveHoverBgColor         = language.SurfaceMuted;
    }

    public static CornerRadius CalculateCaptionCornerRadius(double iconSize, Thickness padding) =>
        new((iconSize + padding.Top + padding.Bottom) / 2);
}
