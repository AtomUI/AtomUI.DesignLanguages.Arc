using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class AvatarTokenRule : IControlTokenRule<ArcToken, AvatarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AvatarToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.ContainerSizeSM = 28;
        own.ContainerSize = 36;
        own.ContainerSizeLG = 48;
        own.TextFontSizeSM = 10;
        own.TextFontSize = 12;
        own.TextFontSizeLG = global.FontSize;
        own.GroupBorderColor = global.ColorBorderBg;
        own.AvatarBg = context.Language.SurfaceMuted;
        own.AvatarColor = global.ColorText;
    }
}
