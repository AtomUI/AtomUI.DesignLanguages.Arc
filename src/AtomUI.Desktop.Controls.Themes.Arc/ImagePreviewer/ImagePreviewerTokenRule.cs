using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ImagePreviewerTokenRule : IControlTokenRule<ArcToken, ImagePreviewerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ImagePreviewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        ImagePreviewerTokenCalculator.Calculate(in context, global, token);
        token.ImagePreviewSwitchSize = global.ControlHeightLG;
    }
}
