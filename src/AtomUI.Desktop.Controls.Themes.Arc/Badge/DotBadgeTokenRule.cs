using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DotBadgeTokenRule : IControlTokenRule<ArcToken, DotBadgeToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DotBadgeToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.DotSize     = Math.Max(6, global.FontSizeSM / 2);
        token.DotColor    = global.ColorError;
        token.ShadowSize  = global.LineWidth;
        token.ShadowColor = global.ColorBorderBg;
        token.LabelMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
    }
}
