using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcExpandingButtonGroupTokenRule : IControlTokenRule<ArcToken, ExpandingButtonGroupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ExpandingButtonGroupToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        var arc = context.Language;
        var tint = context.Variant.IsDark ? 0.14 : 0.10;
        own.ExpandedColor = arc.SurfaceMuted;
        own.DangerExpandedColor = ArcThemeColor.MixOklabOpaque(arc.Surface, global.ColorError, tint);
        own.ConfirmedColor = ArcThemeColor.MixOklabOpaque(arc.Surface, global.ColorSuccess, tint);
        own.ConfirmationGlyphColor = global.ColorSuccess;
        own.FocusColor = arc.FocusOutline;
        own.TrayBorderThickness = new Thickness(global.LineWidth);
        own.TrayPadding = new Thickness(3);
        own.Radius = new CornerRadius(arc.PillRadius);
        own.ItemSpacing = 2;
        own.ItemHeight = 36;
        own.ItemHeightSM = 28;
        own.ItemIconSize = 16;
        own.ItemIconSizeSM = 14;
        own.IconInset = 10;
        own.IconInsetSM = 7;
        own.LabelGap = 7;
        own.LabelGapSM = 5;
        own.EndInset = 14;
        own.EndInsetSM = 11;
        own.ItemFontSize = 13;
        own.ItemFontSizeSM = 12;
        own.ItemLetterSpacing = own.ItemFontSize * -0.01;
        own.ItemLetterSpacingSM = own.ItemFontSizeSM * -0.01;
        own.BusyOpacity = 0.6;
        own.BusyPulseOpacity = 0.45;
        own.DisabledOpacity = 0.5;
        own.HoverHysteresis = 4;
        own.IconPressScale = 0.86;
        own.LabelHiddenOffset = 6;
        own.LabelBlur = 2;
        own.ConfirmationLabelRise = 5;
        own.WidthDuration = ArcMotionPresets.MorphVisualDuration;
        own.LabelDuration = ArcMotionPresets.Standard;
        own.LabelExitDuration = ArcMotionPresets.Instant;
        own.PressReleaseDuration = ArcMotionPresets.SnappyVisualDuration;
        own.WidthEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
    }
}
