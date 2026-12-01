using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class BreadcrumbTokenRule : IControlTokenRule<ArcToken, BreadcrumbToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<BreadcrumbToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var lang   = context.Language;

        token.ItemColor                    = global.ColorTextSecondary;
        token.LastItemColor                = global.ColorText;
        token.LinkColor                    = global.ColorTextSecondary;
        token.LinkHoverColor               = global.ColorText;
        token.LinkHoverBgColor             = lang.SurfaceMuted;
        token.SeparatorColor               = global.ColorTextTertiary;
        token.SeparatorMargin              = new Thickness(global.UniformlyMarginXXS, 0);
        token.BreadcrumbItemContentPadding = new Thickness(global.UniformlyPaddingXXS, 2);
    }
}
