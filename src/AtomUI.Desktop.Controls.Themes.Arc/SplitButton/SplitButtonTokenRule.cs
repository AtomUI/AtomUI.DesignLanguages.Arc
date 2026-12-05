using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<ArcToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        global.BorderRadiusSM = new CornerRadius(12);
        global.BorderRadiusMD = new CornerRadius(14);
        global.BorderRadiusLG = new CornerRadius(16);

        own.GutterToFlyout = global.SizeXXS;
        own.SolidSeparatorColor = ArcThemeColor.MixOklabOpaque(global.ColorBgSolid, global.ColorTextLightSolid, 0.18);
        own.DangerSeparatorColor = ArcThemeColor.MixOklabOpaque(
            global.ColorError,
            ColorContrast.OnSolid(global.ColorTextLightSolid, global.ColorError),
            0.18);
        own.InsetSeparator = true;
    }
}
