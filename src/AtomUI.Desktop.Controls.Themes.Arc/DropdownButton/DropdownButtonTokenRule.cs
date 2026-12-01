using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DropdownButtonTokenRule : IControlTokenRule<ArcToken, DropdownButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DropdownButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        ArcButtonTokens.Apply(context.Language, global, own);
        var margin = new Thickness(global.SizeXS, 0, 0, 0);
        own.ExtraContentMargin = margin;
        own.ExtraContentMarginSM = margin;
        own.ExtraContentMarginLG = margin;
        own.MarginToAnchor = global.SizeXXS;
    }
}
