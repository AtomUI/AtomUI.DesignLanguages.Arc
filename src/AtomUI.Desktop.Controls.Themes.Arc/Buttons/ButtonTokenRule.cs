using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ButtonTokenRule : IControlTokenRule<ArcToken, ButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ButtonToken> target)
    {
        ArcButtonTokens.ApplyStandard(context.Language, target.Global, target.Own);
        target.Own.GroupBorderColor = target.Global.ColorBorderSecondary;
    }
}
