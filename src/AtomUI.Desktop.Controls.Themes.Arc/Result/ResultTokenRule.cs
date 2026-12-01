using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ResultTokenRule : IControlTokenRule<ArcToken, ResultToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ResultToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.HeaderFontSize    = global.FontSizeHeading2;
        token.SubHeaderFontSize = global.FontSize;
        token.StatusIconSize    = global.FontSizeHeading2 * 3;
        token.ExtraMargin       = new Thickness(0, global.UniformlyMargin, 0, 0);

        token.ImageWidth  = 250;
        token.ImageHeight = 295;

        token.ResultInfoIconColor    = global.ColorInfo;
        token.ResultSuccessIconColor = global.ColorSuccess;
        token.ResultWarningIconColor = global.ColorWarning;
        token.ResultErrorIconColor   = global.ColorError;

        token.ContentPadding    = new Thickness(global.UniformlyPadding * 2, global.UniformlyPaddingLG);
        token.ContentMargin     = new Thickness(0, global.UniformlyPaddingLG, 0, 0);
        token.StatusImageMargin = new Thickness(0, 0, 0, global.UniformlyMargin);
        token.HeaderMargin      = new Thickness(0, global.UniformlyMarginXS);
        token.FramePadding      = new Thickness(global.UniformlyPaddingLG * 2, global.UniformlyMarginXL);
    }
}
