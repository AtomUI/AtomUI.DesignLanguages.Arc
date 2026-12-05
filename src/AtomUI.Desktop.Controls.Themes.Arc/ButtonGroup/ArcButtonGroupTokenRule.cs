using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcButtonGroupTokenRule : IControlTokenRule<ArcToken, ButtonGroupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ButtonGroupToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        var inset = 2 * global.LineWidth + global.SizeStep;
        own.FrameBorderThickness = new Thickness(global.LineWidth);
        own.GroupDisabledOpacity = 0.52;
        own.ItemDisabledOpacity = 0.48;
        own.FeedbackFadeDuration = ArcMotionPresets.Instant;
        own.PressReleaseDuration = ArcMotionPresets.SnappyVisualDuration;
        own.SegmentMinHeight = Math.Max(0, global.ControlHeight - inset);
        own.SegmentMinHeightSM = Math.Max(0, global.ControlHeightSM - inset);
        own.SegmentPadding = new Thickness(14, 0);
        own.SegmentPaddingSM = new Thickness(12, 0);
        own.DividerInset = 11;
        own.DividerInsetSM = 9;
        own.VerticalDividerInset = 10;
        own.HighlightInset = 3;
        own.OutlineHoverColor = context.Language.SurfaceMuted;
        own.OutlinePressedColor = ArcThemeColor.MixOklabOpaque(context.Language.SurfaceMuted, context.Language.BorderStrong, 0.30);
        own.SolidHoverColor = ArcThemeColor.MixOklabOpaque(global.ColorBgSolid, global.ColorTextLightSolid, 0.13);
        own.SolidPressedColor = ArcThemeColor.MixOklabOpaque(global.ColorBgSolid, global.ColorTextLightSolid, 0.22);
        own.MenuTriggerMinWidth = Math.Max(0, own.SegmentMinHeight - global.SizeStep);
        own.MenuTriggerMinWidthSM = Math.Max(0, own.SegmentMinHeightSM - global.SizeStep);
        own.ContentPressScale = 0.97;
        own.IconPressScale = 0.9;
        own.HighlightMoveDuration = ArcMotionPresets.SnappyVisualDuration;
        own.LabelMorphDuration = ArcMotionPresets.MorphVisualDuration;
        own.HighlightMoveEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
        own.LabelMorphEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
    }
}
