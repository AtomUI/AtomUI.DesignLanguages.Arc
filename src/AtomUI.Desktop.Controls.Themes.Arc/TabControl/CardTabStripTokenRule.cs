using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CardTabStripTokenRule : IControlTokenRule<ArcToken, CardTabStripToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CardTabStripToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CardTabTokenCalculator.Calculate(in context, global, token);
    }
}
