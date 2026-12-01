using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TreeViewTokenRule : IControlTokenRule<ArcToken, TreeViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TreeViewToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;

        TreeViewTokenCalculator.Calculate(in context, global, token);
        token.DirectoryNodeSelectedBg    = context.Language.ControlOnSubtle;
        token.DirectoryNodeSelectedColor = global.ColorText;
    }
}
