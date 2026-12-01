using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SelectTokenRule : IControlTokenRule<ArcToken, SelectToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SelectToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        ArcSelectTokens.Apply(arc, global, own);
        own.TransparentOutlineBorder = false;
        own.BottomOutlineBorder = false;
        own.MutedSelectIndicator = false;
        own.OptionSelectedFontWeight = FontWeight.Medium;
        own.OptionSelectedBg = arc.ControlOnSubtle;
        own.OptionSelectedColor = global.ColorText;
        own.OptionSelectedIndicatorColor = arc.ControlOn;
        own.OptionActiveBg = arc.SurfaceMuted;
        own.OptionHeight = global.ControlHeightSM;
        own.OptionPadding = ArcSelectTokens.OptionPadding(global);
        own.SelectAffixPadding = new Thickness(global.SizeXXS);
        own.FixedItemMargin = new Thickness(global.SizeXXS / 2);
        own.PopupContentPadding = new Thickness(global.SizeXXS);
        own.OptionBackgroundInset = new Thickness(0, global.LineWidth);
        own.OptionBorderRadius = global.BorderRadiusSM;
    }
}
