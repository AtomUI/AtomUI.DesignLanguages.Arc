using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class NumericUpDownTokenRule : IControlTokenRule<ArcToken, NumericUpDownToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<NumericUpDownToken> target)
    {
        ArcInputTokens.Apply(context.Language, target.Global);
        ArcSpinnerTokens.Apply(context.Language, target.Global, target.Own);
        target.Own.InputFontSizeSM = target.Global.FontSizeSM;
    }
}
