using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ExpanderTokenRule : IControlTokenRule<ArcToken, ExpanderToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ExpanderToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.HeaderBg                 = global.ColorBgLayout;
        token.HeaderColor              = global.ColorTextHeading;
        token.HeaderFontWeight         = FontWeight.Medium;
        token.HeaderPadding            = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.HeaderPaddingSM          = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.HeaderPaddingLG          = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.ContentBg                = global.ColorBgContainer;
        token.ContentPadding           = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.ContentPaddingSM         = global.PaddingXS;
        token.ContentPaddingLG         = global.Padding;
        token.ExpanderBorderRadius     = global.BorderRadius;
        token.LeftExpandButtonHMargin  = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.RightExpandButtonHMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
    }
}
