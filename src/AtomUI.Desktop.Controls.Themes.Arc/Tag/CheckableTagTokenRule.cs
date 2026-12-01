using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CheckableTagTokenRule : IControlTokenRule<ArcToken, CheckableTagToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CheckableTagToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        TagTokenCalculator.Calculate(in context, global, token);
    }
}
