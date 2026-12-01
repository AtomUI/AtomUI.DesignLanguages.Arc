using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SimplePaginationTokenRule : IControlTokenRule<ArcToken, SimplePaginationToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SimplePaginationToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var paginationPadding = global.InputPaddingSM;
        var paginationOutline = global.ControlOutlineWidth;
        global.InputPaddingSM = new Thickness(
            paginationPadding.Left,
            Math.Max(0, paginationPadding.Top - paginationOutline),
            paginationPadding.Right,
            Math.Max(0, paginationPadding.Bottom - paginationOutline));

        PaginationTokenCalculator.Calculate(in context, global, token);
        token.ItemInputBg = global.ColorBgContainer;
    }
}
