using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class GroupBoxTokenRule : IControlTokenRule<ArcToken, GroupBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<GroupBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        global.ColorBorder = global.ColorBorderSecondary;

        token.ContentPadding = global.PaddingXS;
        token.HeaderContainerMargin = new Thickness(
            global.UniformlyMarginSM,
            global.UniformlyMarginXS,
            global.UniformlyMarginSM,
            0);
        token.HeaderContentPadding = new Thickness(global.UniformlyPaddingXXS, 0);
        token.HeaderIconMargin     = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.HeaderFontWeight     = FontWeight.SemiBold;
    }
}
