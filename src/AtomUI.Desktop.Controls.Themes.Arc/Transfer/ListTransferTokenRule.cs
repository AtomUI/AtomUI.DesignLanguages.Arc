using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ListTransferTokenRule : IControlTokenRule<ArcToken, ListTransferToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ListTransferToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TransferTokenCalculator.Calculate(in context, global, token);
        token.ListWidthLG = 250;
    }
}
