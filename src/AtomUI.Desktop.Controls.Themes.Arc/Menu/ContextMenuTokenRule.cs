using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ContextMenuTokenRule : IControlTokenRule<ArcToken, ContextMenuToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ContextMenuToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        MenuPopupTokenCalculator.Calculate(in context, global, token);
        token.ContextMenuOffsetX = global.SpacingXXS;
        token.ContextMenuOffsetY = global.SpacingXXS;
    }
}
