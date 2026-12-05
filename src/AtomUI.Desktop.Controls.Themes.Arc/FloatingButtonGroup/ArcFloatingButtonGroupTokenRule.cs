using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcFloatingButtonGroupTokenRule : IControlTokenRule<ArcToken, FloatingButtonGroupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<FloatingButtonGroupToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        var arc = context.Language;
        var dark = context.Variant.IsDark;
        var foreground = global.ColorText;
        own.MutedTrayColor = Tint(foreground, dark ? 0.06 : 0.045);
        own.MutedTrayBorderColor = Tint(foreground, dark ? 0.05 : 0.03);
        own.FloatingTrayColor = arc.SurfaceRaised;
        own.FloatingTrayBorderColor = arc.Border;
        own.TileColor = Colors.Transparent;
        own.ModeActiveColor = Tint(arc.ControlOn, dark ? 0.16 : 0.12);
        own.HoverColor = Tint(foreground, dark ? 0.09 : 0.07);
        own.PressedColor = Tint(foreground, dark ? 0.15 : 0.12);
        own.DividerColor = Tint(foreground, 0.12);
        own.FocusColor = arc.FocusOutline;
        own.FloatingShadow = global.BoxShadowsTertiary;
        own.FrameThickness = new Thickness(global.LineWidth);
        own.ItemFontSize = 13;
        own.ItemFontSizeSM = 12;
        own.ItemLetterSpacing = own.ItemFontSize * -0.01;
        own.ItemLetterSpacingSM = own.ItemFontSizeSM * -0.01;
        own.ItemHeight = 36;
        own.ItemHeightSM = 30;
        own.ItemPadding = new Thickness(10, 0, 12, 0);
        own.ItemPaddingSM = new Thickness(8, 0, 10, 0);
        own.TrayPadding = new Thickness(4);
        own.TrayPaddingSM = new Thickness(3);
        own.TrayRadius = new CornerRadius(14);
        own.TrayRadiusSM = new CornerRadius(11);
        own.ItemRadius = new CornerRadius(9);
        own.ItemRadiusSM = new CornerRadius(7);
        own.ItemSpacing = 4;
        own.ItemSpacingSM = 3;
        own.DividerLength = 18;
        own.DividerLengthSM = 15;
        own.DividerMargin = new Thickness(2, 0);
        own.DividerMarginVertical = new Thickness(0, 2);
        own.ItemContentSpacing = 6;
        own.DividerThickness = global.LineWidth;
        own.DisabledOpacity = 0.5;
        own.EnterScale = 0.94;
        own.PressScale = 0.965;
        own.LabelRise = 2;
        own.LabelBlur = 1;
        own.HighlightMoveDuration = ArcMotionPresets.MorphVisualDuration;
        own.FeedbackFadeDuration = ArcMotionPresets.Instant;
        own.PressDuration = ArcMotionPresets.SnappyVisualDuration;
        own.MotionEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
    }

    private static Color Tint(Color color, double opacity) =>
        Color.FromArgb((byte)Math.Round(255 * opacity), color.R, color.G, color.B);
}
