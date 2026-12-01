using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TransferListViewTokenRule : IControlTokenRule<ArcToken, TransferListViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TransferListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ListViewTokenCalculator.Calculate(in context, global, token);
        token.PaginationMargin = new Thickness(0, global.UniformlyMarginXXS);
    }
}
