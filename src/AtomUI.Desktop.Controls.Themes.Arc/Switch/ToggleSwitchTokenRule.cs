using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ToggleSwitchTokenRule : IControlTokenRule<ArcToken, ToggleSwitchToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ToggleSwitchToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        own.TrackHeight = 24;
        own.TrackMinWidth = 42;
        own.TrackHeightSM = 20;
        own.TrackMinWidthSM = 34;
        own.TrackPadding = 3;
        own.TrackCornerRadius = new CornerRadius(own.TrackHeight / 2);
        own.HandleCornerRadius = own.TrackCornerRadius;
        own.HandleSize = new Size(18, 18);
        own.HandleSizeSM = new Size(14, 14);
        own.EnableHandlePressStretch = true;
        own.HandleBg = arc.ControlThumb;
        own.HandleHoverBg = own.HandleBg;
        own.HandleCheckedBg = arc.ControlThumbOn;
        own.HandleCheckedHoverBg = own.HandleCheckedBg;
        own.TrackBg = arc.ControlTrack;
        own.TrackHoverBg = arc.ControlTrackHover;
        own.TrackBorderColor = Colors.Transparent;
        own.TrackCheckedBorderColor = Colors.Transparent;
        own.TrackBorderThickness = 0;
        own.SwitchColor = arc.ControlOn;
        target.SetCheckedTrack(new SurfaceStateInputs(arc.ControlGlyph,
            target.FromOwn(nameof(own.SwitchColor), own.SwitchColor), own.SwitchColor), ColorContrast.FitTextOnFixedFills);
        own.HandleShadow = new BoxShadow
        {
            OffsetY = 1,
            Blur = 2,
            Color = Color.FromArgb(context.Variant.IsDark ? (byte)89 : (byte)36, 0, 0, 0)
        };
        own.InnerMinMargin = own.HandleSize.Width / 2;
        own.InnerMaxMargin = own.HandleSize.Width + own.TrackPadding * 3;
        own.InnerMinMarginSM = own.HandleSizeSM.Width / 2;
        own.InnerMaxMarginSM = own.HandleSizeSM.Width + own.TrackPadding * 3;
        own.UncheckedContentColor = global.ColorText;
        own.SwitchDisabledOpacity = 0.5;
        own.ExtraInfoFontSize = global.FontSizeSM;
        own.ExtraInfoFontSizeSM = 10;
        own.ContentIconSize = global.IconSizeSM;
        own.ContentIconSizeSM = global.IconSizeXS;
        own.LoadingAnimationDuration = TimeSpan.FromMilliseconds(700);
        own.OffStateLoadIndicatorColor = global.ColorTextSecondary;
    }
}
