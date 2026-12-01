using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CascaderTokenRule : IControlTokenRule<ArcToken, CascaderToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CascaderToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        ArcSelectTokens.Apply(arc, global, own);
        own.ControlWidth = 220;
        own.ControlItemWidth = 140;
        own.DropdownHeight = Math.Max(global.ControlHeightSM, 6 * global.ControlHeightSM);
        own.OptionHoverBg = arc.SurfaceMuted;
        own.OptionSelectedBg = arc.ControlOnSubtle;
        own.OptionSelectedFontWeight = FontWeight.Medium;
        own.OptionPadding = ArcSelectTokens.OptionPadding(global);
        own.MenuPadding = new Thickness(global.SizeXXS);
        own.OptionMargin = new Thickness(0, global.LineWidth);
        own.OptionBorderRadius = global.BorderRadiusSM;
        own.OptionSelectedColor = global.ColorText;
        own.HeaderHeight = global.ControlHeightSM;
        own.FilterHighlightColor = global.ColorPrimaryText;
        own.ItemHeaderSpacing = global.SizeXXS;
    }
}
