using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class AdornerLayerTokenRule : IControlTokenRule<ArcToken, AdornerLayerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AdornerLayerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.FocusOutlineOffset = global.LineWidth;
    }
}
