using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DrawerTokenRule : IControlTokenRule<ArcToken, DrawerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DrawerToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);
        var isDark  = context.Variant.IsDark;

        var primaryAlpha   = isDark ? 0.36 : 0.14;
        var secondaryAlpha = isDark ? 0.22 : 0.08;

        token.BoxShadowDrawerLeft  = CreateDirectionalShadow(6, 0, primaryAlpha, secondaryAlpha);
        token.BoxShadowDrawerRight = CreateDirectionalShadow(-6, 0, primaryAlpha, secondaryAlpha);
        token.BoxShadowDrawerUp    = CreateDirectionalShadow(0, 6, primaryAlpha, secondaryAlpha);
        token.BoxShadowDrawerDown  = CreateDirectionalShadow(0, -6, primaryAlpha, secondaryAlpha);

        token.SmallSize           = new Dimension(378);
        token.MiddleSize          = new Dimension(520);
        token.LargeSize           = new Dimension(736);
        token.HeaderMargin        = new Thickness(global.UniformlyMarginLG, global.UniformlyMargin);
        token.FooterPadding       = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.CloseIconPadding    = global.PaddingXXS;
        token.CloseIconMargin     = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.ContentPadding      = global.PaddingLG;
        token.PushOffsetPercent   = 0.4;
        token.EdgeBorderColor     = overlay.BorderColor;
        token.EdgeBorderThickness = global.LineWidth;
    }

    private static BoxShadows CreateDirectionalShadow(double offsetX, double offsetY, double primaryAlpha, double secondaryAlpha) =>
        new(
            new BoxShadow
            {
                OffsetX = offsetX,
                OffsetY = offsetY,
                Blur    = 18,
                Spread  = 0,
                Color   = ColorUtils.FromRgbF(primaryAlpha, 0, 0, 0)
            },
            [
                new BoxShadow
                {
                    OffsetX = offsetX * 0.5,
                    OffsetY = offsetY * 0.5,
                    Blur    = 6,
                    Spread  = -2,
                    Color   = ColorUtils.FromRgbF(secondaryAlpha, 0, 0, 0)
                }
            ]);
}
