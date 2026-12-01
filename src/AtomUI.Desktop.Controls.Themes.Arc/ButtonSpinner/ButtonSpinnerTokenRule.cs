using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ButtonSpinnerTokenRule : IControlTokenRule<ArcToken, ButtonSpinnerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ButtonSpinnerToken> target)
    {
        ArcSpinnerTokens.Apply(context.Language, target.Global, target.Own);
        target.Own.ControlWidth = target.Global.SizeXL * 2;
    }
}

internal static class ArcSpinnerTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractButtonSpinnerToken own)
    {
        own.HandleWidth = global.SizeLG;
        own.HandleIconSize = global.SizeSM;
        own.HandleBg = global.ColorBgContainer;
        own.FilledHandleBg = ColorUtils.OnBackground(global.ColorFillSecondary, own.HandleBg);
        own.HandleHoverBg = arc.SurfaceMuted;
        own.HandleActiveBg = global.ColorFill;
        own.HandleIconColor = global.ColorIcon;
        own.HandleHoverColor = global.ColorText;
        own.HandlePressedColor = global.ColorPrimaryText;
        own.HandleBorderColor = global.ColorBorder;
    }
}
