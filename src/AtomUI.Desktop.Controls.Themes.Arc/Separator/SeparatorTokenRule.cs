using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SeparatorTokenRule : IControlTokenRule<ArcToken, SeparatorToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SeparatorToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        global.ColorSplit = global.ColorBorderSecondary;

        token.TextPaddingInline              = 0.75;
        token.OrientationMarginPercent       = 0.05;
        token.VerticalMarginInline           = global.UniformlyMarginXS;
        token.VerticalMarginBlock            = new Thickness(0, 3);
        token.HorizontalMarginBlockSM        = new Thickness(0, global.UniformlyMarginXXS);
        token.HorizontalMarginBlock          = new Thickness(0, global.UniformlyMarginXS);
        token.HorizontalMarginBlockLG        = new Thickness(0, global.UniformlyMarginSM);
        token.HorizontalWithTextGutterMargin = new Thickness(0, global.UniformlyMarginSM);
        token.TitleFontWeight                = FontWeight.SemiBold;
    }
}
