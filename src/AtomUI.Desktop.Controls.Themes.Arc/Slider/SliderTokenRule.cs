using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SliderTokenRule : IControlTokenRule<ArcToken, SliderToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SliderToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        own.SliderTrackSize = 22;
        own.RailSize = 6;
        own.MarkSize = 4;
        own.ThumbCircleSize = 22;
        own.ThumbCircleSizeHover = 22;
        own.ThumbCircleBorderThickness = new Thickness(1);
        own.ThumbCircleBorderThicknessHover = new Thickness(1);
        own.ThumbCornerRadius = new CornerRadius(arc.PillRadius);
        own.RailBg = arc.ControlTrack;
        own.RailHoverBg = arc.ControlTrackHover;
        own.TrackBg = arc.ControlFill;
        own.TrackHoverBg = arc.ControlFill;
        own.TrackBgDisabled = arc.SurfaceMuted;
        own.MarkBorderColor = global.ColorText.SetAlphaF(0.30);
        own.MarkBorderColorHover = arc.ControlOn;
        own.MarkBorderColorActive = arc.ControlOn;
        own.ThumbBg = arc.ControlThumb;
        own.ThumbCircleBorderColor = global.ColorText.SetAlphaF(0.48);
        own.ThumbCircleBorderHoverColor = global.ColorText.SetAlphaF(0.64);
        own.ThumbCircleBorderActiveColor = global.ColorText.SetAlphaF(0.64);
        own.ThumbCircleBorderColorDisabled = global.ColorTextDisabled;
        own.ThumbOutlineColor = arc.FocusOutline;
        own.ThumbOutlineThickness = global.FocusVisualBorderThickness;
        own.ThumbHoverOutlineThickness = own.ThumbOutlineThickness;
        own.ThumbSize = own.ThumbCircleSizeHover + own.ThumbOutlineThickness.Left * 2;
        var part = own.SliderTrackSize / 2;
        var cross = Math.Max(0, (global.ControlHeight - own.SliderTrackSize) / 2);
        own.SliderPaddingHorizontal = new Thickness(part, cross);
        own.SliderPaddingVertical = new Thickness(cross, part);
        own.MarginPartWithMark = new Thickness(0, 0, 0, global.SizeMD);
    }
}
