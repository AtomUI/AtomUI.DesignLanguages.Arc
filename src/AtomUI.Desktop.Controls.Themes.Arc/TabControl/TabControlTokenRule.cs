using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TabControlTokenRule : IControlTokenRule<ArcToken, TabControlToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TabControlToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineTabTokenCalculator.Calculate(in context, global, token);
        token.MenuEdgeThickness   = global.ControlHeight;
        token.TabAndContentGutter = global.UniformlyMarginXS;
        token.HorizontalMargin    = new Thickness(0, 0, global.UniformlyMarginSM, 0);
    }
}
