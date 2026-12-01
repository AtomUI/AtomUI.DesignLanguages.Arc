using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CardTabControlTokenRule : IControlTokenRule<ArcToken, CardTabControlToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CardTabControlToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CardTabTokenCalculator.Calculate(in context, global, token);
        token.TabAndContentGutter = global.UniformlyMarginXS;
    }
}
