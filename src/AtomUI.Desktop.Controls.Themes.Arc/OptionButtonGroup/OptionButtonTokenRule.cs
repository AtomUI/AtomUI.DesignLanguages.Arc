using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class OptionButtonTokenRule : IControlTokenRule<ArcToken, OptionButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<OptionButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        var arc = context.Language;
        own.ButtonBackground = global.ColorBgContainer;
        own.ButtonCheckedBackground = arc.ControlOnSubtle;
        own.ButtonColor = global.ColorText;
        own.ButtonCheckedBgDisabled = arc.SurfaceMuted;
        own.ButtonCheckedColorDisabled = global.ColorTextDisabled;
        own.ButtonOutlineCheckedBackground = arc.ControlOnSubtle;
        own.ButtonOutlineCheckedColor = global.ColorPrimaryText;
        own.ButtonOutlineCheckedHoverColor = global.ColorPrimaryTextHover;
        own.ButtonOutlineCheckedActiveColor = global.ColorPrimaryTextActive;
        own.ButtonSolidCheckedBackground = arc.ControlOn;
        own.ButtonSolidCheckedHoverBackground = arc.ControlOn;
        own.ButtonSolidCheckedActiveBackground = arc.ControlOn;
        own.ButtonSolidCheckedColor = ColorContrast.OnSolid(arc.ControlGlyph, own.ButtonSolidCheckedBackground);
        own.ContentFontSize = global.FontSize;
        own.ContentFontSizeSM = global.FontSize;
        own.ContentFontSizeLG = global.FontSize;
        own.ContentLineHeight = global.RelativeLineHeight;
        own.ContentLineHeightSM = global.RelativeLineHeightSM;
        own.ContentLineHeightLG = global.RelativeLineHeightLG;
        own.ContentPadding = ArcButtonTokens.Padding(global, global.ControlHeight, own.ContentFontSize * own.ContentLineHeight, global.Size);
        own.ContentPaddingSM = ArcButtonTokens.Padding(global, global.ControlHeightSM, own.ContentFontSizeSM * own.ContentLineHeightSM, global.SizeSM);
        own.ContentPaddingLG = ArcButtonTokens.Padding(global, global.ControlHeightLG, own.ContentFontSizeLG * own.ContentLineHeightLG, global.SizeMD);
        own.ButtonPadding = new Thickness(own.ContentPadding.Left, 0);
    }
}
