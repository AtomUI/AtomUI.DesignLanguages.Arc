using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TagTokenRule : IControlTokenRule<ArcToken, TagToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TagToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        TagTokenCalculator.Calculate(in context, global, token);

        token.TagCloseIconSize  = global.IconSizeXS;
        token.DefaultBg         = context.Language.SurfaceMuted;
        token.DefaultColor      = global.ColorText;
        token.FilledStatusSolid = false;
        token.SuccessColor      = global.ColorSuccess;
        token.InfoColor         = global.ColorInfo;
        token.WarningColor      = global.ColorWarning;
        token.ErrorColor        = global.ColorError;
        var solidText = ColorUtils.IsBright(global.ColorBgSolid, Colors.White)
            ? global.ColorBgLayout
            : Colors.White;
        token.SolidTextColor = ColorContrast.OnSolid(solidText, global.ColorBgSolid, global.ColorBgContainer);
    }
}
