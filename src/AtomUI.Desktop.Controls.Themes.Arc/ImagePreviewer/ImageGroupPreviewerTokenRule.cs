using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ImageGroupPreviewerTokenRule : IControlTokenRule<ArcToken, ImageGroupPreviewerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ImageGroupPreviewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        ImagePreviewerTokenCalculator.Calculate(in context, global, token);
    }
}
