using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TimerStatisticTokenRule : IControlTokenRule<ArcToken, TimerStatisticToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TimerStatisticToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticTokenCalculator.Calculate(in context, global, token);
    }
}
