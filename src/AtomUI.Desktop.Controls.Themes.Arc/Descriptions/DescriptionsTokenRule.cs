using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DescriptionsTokenRule : IControlTokenRule<ArcToken, DescriptionsToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DescriptionsToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.LabelBg       = context.Language.SurfaceMuted;
        token.LabelColor    = global.ColorTextSecondary;
        token.TitleColor    = global.ColorText;
        token.ContentColor  = global.ColorText;
        token.ExtraColor    = global.ColorTextSecondary;
        token.HeaderMargin  = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.ItemPaddingLG = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.ItemPadding   = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.ColonMargin   = new Thickness(global.UniformlyMarginXXS / 2, 0, global.UniformlyMarginXS, 0);
    }
}
