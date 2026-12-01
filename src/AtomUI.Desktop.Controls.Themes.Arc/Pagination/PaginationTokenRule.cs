using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class PaginationTokenRule : IControlTokenRule<ArcToken, PaginationToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<PaginationToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        PaginationTokenCalculator.Calculate(in context, global, token);

        token.PaginationItemPaddingInline = new Thickness(global.UniformlyMarginXXS * 1.5, 0);
        token.ItemBg                      = global.ColorBgContainer;
        token.ItemActiveBg                = global.ColorBgContainer;
        token.ItemLinkBg                  = global.ColorBgContainer;
        token.ItemActiveBgDisabled        = global.ControlItemBgActiveDisabled;
        token.ItemActiveColor = ColorContrast.OnSurface(global.ColorPrimaryText,
            token.ItemActiveBg, global.ColorBgContainer);
        token.ItemActiveBorderColor       = global.ColorPrimary;
        token.ItemActiveHoverColor = ColorContrast.OnSurface(global.ColorPrimaryTextHover,
            token.ItemActiveBg, global.ColorBgContainer);
        token.ItemActiveHoverBorderColor  = global.ColorPrimaryHover;
        token.ItemActiveFontWeight        = global.FontWeightStrong;
        token.InputOutlineOffset          = new Thickness(0);
    }
}
