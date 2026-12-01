using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ListViewTokenRule : IControlTokenRule<ArcToken, ListViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ListViewTokenCalculator.Calculate(in context, global, token);
        token.GroupHeaderPadding         = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.SelectedIndicatorMargin    = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        token.ItemSelectedIndicatorColor = ColorContrast.OnSurface(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, ColorContrast.Indicator);
        token.PaginationMargin           = new Thickness(0, global.UniformlyMarginXS);
    }
}
