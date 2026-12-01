using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ListBoxTokenRule : IControlTokenRule<ArcToken, ListBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ListBoxToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;

        token.ItemColor                  = global.ColorText;
        token.ItemHoverColor             = global.ColorText;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = context.Language.SurfaceMuted;
        token.ItemSelectedBgColor = context.Language.ControlOnSubtle;
        token.ItemSelectedColor = ColorContrast.OnSurface(global.ColorText,
            token.ItemSelectedBgColor, global.ColorBgContainer);
        token.ItemSelectedIndicatorColor = ColorContrast.OnSurface(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, ColorContrast.Indicator);

        token.ItemDisabledColor = global.ColorTextDisabled;

        token.ItemPaddingLG = new Thickness(global.UniformlyPaddingSM, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXXS, 0);

        token.ContentPadding = new Thickness(0);
        token.ItemMargin     = new Thickness(0);

        token.FilterHighlightColor    = global.ColorPrimary;
        token.SelectedIndicatorMargin = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
    }
}
