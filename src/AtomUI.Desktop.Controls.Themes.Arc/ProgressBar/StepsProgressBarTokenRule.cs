using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class StepsProgressBarTokenRule : IControlTokenRule<ArcToken, StepsProgressBarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<StepsProgressBarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineProgressTokenCalculator.Calculate(in context, global, token);
        token.ProgressStepMarginInlineEnd = global.UniformlyMarginXXS / 2;
        token.ProgressStepMinWidth        = token.ProgressStepMarginInlineEnd;
    }
}
