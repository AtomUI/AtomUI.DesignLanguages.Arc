using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TabStripTokenRule : IControlTokenRule<ArcToken, TabStripToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TabStripToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineTabTokenCalculator.Calculate(in context, global, token);
    }
}
