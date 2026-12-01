using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TransferTreeViewTokenRule : IControlTokenRule<ArcToken, TransferTreeViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TransferTreeViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TreeViewTokenCalculator.Calculate(in context, global, token);
    }
}
