using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ScrollViewerTokenRule : IControlTokenRule<ArcToken, ScrollViewerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ScrollViewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.LiteModeThumbThickness   = 5;
        token.NormalModeThumbThickness = 7;
        token.ThumbBg       = global.ColorText.SetAlphaF(0.30);
        token.ThumbHoverBg  = global.ColorText.SetAlphaF(0.46);
        token.ThumbActiveBg = token.ThumbHoverBg;

        token.ThumbCornerRadius          = new CornerRadius(token.NormalModeThumbThickness / 2);
        token.IndicatorThumbCornerRadius = new CornerRadius(token.LiteModeThumbThickness / 2);
        token.ScrollBarContentHPadding   = new Thickness(global.UniformlyPaddingXXS / 2, 0d);
        token.ScrollBarContentVPadding   = new Thickness(0d, global.UniformlyPaddingXXS / 2);
    }
}
