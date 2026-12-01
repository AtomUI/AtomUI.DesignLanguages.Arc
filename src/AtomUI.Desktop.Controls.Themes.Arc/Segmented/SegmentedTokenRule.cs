using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SegmentedTokenRule : IControlTokenRule<ArcToken, SegmentedToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SegmentedToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;

        own.TrackPadding = new Thickness(3);
        own.TrackBg = arc.SurfaceMuted;
        own.TrackBorderColor = global.ColorBorder;
        own.TrackBorderThickness = global.BorderThickness;
        own.ItemSelectedBorderColor = global.ColorBorder;
        own.ItemSelectedBorderThickness = global.BorderThickness;
        own.ItemColor = global.ColorTextTertiary;
        own.ItemHoverColor = global.ColorText;
        own.ItemHoverBg = Colors.Transparent;
        own.ItemSelectedBg = global.ColorBgContainer;
        own.ItemActiveBg = Colors.Transparent;
        own.ItemSelectedColor = global.ColorText;
        own.SegmentedItemPadding = new Thickness(global.SizeSM, 0);
        own.SegmentedItemPaddingSM = new Thickness(10, 0);
        own.SegmentedItemContentMargin = new Thickness(6, 0, 0, 0);

        var verticalChrome = own.TrackPadding.Top + own.TrackPadding.Bottom
            + own.TrackBorderThickness.Top + own.TrackBorderThickness.Bottom;
        own.ItemMinHeightSM = Math.Max(0, global.ControlHeightSM - verticalChrome);
        own.ItemMinHeight = Math.Max(0, global.ControlHeight - verticalChrome);
        own.ItemMinHeightLG = Math.Max(0, global.ControlHeightLG - verticalChrome);

        // ArcUI .root uses --radius-control (18 DIP) and .button/.selection uses calc(--radius-control - 4px) (14 DIP),
        // keeping outer track and inner thumb concentric across every size tier by the 1 DIP border + 3 DIP padding inset.
        var radiusInset = own.TrackBorderThickness.Left + own.TrackPadding.Left;
        var middleOuter = global.BorderRadius.TopLeft;
        var middleInner = Math.Max(0, middleOuter - radiusInset);
        var smallInner = Math.Max(0, middleInner - radiusInset);
        var largeOuter = middleOuter > 0 ? middleOuter + radiusInset : 0;
        global.BorderRadiusLG = new CornerRadius(largeOuter);
        global.BorderRadiusMD = global.BorderRadius;
        global.BorderRadiusSM = new CornerRadius(middleInner);
        global.BorderRadiusXS = new CornerRadius(smallInner);

        // Segmented reads BoxShadowsTertiary for its selected thumb; ArcUI .selection uses --shadow-resting (BoxShadows).
        global.BoxShadowsTertiary = global.BoxShadows;

        // SegmentedTheme animates the gliding thumb with MotionDurationSlow + MotionEaseInOut;
        // match ArcUI motionTokens.spring.morph (visualDuration 420 ms, critically damped bounce 0, 1.5x settle window).
        global.MotionDurationSlow = TimeSpan.FromMilliseconds(ArcMotionPresets.MorphVisualDuration.TotalMilliseconds * 1.5);
        global.MotionEaseInOut = ArcMotionPresets.CreateActionButtonSettleEasing();
    }
}
