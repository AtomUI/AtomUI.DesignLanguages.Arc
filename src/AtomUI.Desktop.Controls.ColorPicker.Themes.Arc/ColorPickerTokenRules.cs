using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ColorPickerTokenRule : IControlTokenRule<ArcToken, ColorPickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ColorPickerToken> target) =>
        ArcColorPickerTokens.ApplyTrigger(target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class GradientColorPickerTokenRule : IControlTokenRule<ArcToken, GradientColorPickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<GradientColorPickerToken> target) =>
        ArcColorPickerTokens.ApplyTrigger(target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class ColorPickerViewTokenRule : IControlTokenRule<ArcToken, ColorPickerViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ColorPickerViewToken> target) =>
        ArcColorPickerTokens.ApplyPanel(context.Language, target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class GradientColorPickerViewTokenRule : IControlTokenRule<ArcToken, GradientColorPickerViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<GradientColorPickerViewToken> target) =>
        ArcColorPickerTokens.ApplyPanel(context.Language, target.Global, target.Own);
}

internal static class ArcColorPickerTokens
{
    internal static void ApplyTrigger(DesignToken global, AbstractColorPickerToken own)
    {
        var verticalInset = Math.Max(0, 6 - global.LineWidth);
        global.BorderRadiusMD = new CornerRadius(global.ControlHeight / 2);
        own.ColorBlockDisabledOpacity = 0.5;
        own.ColorBlockInnerShadows = InsetBorder(global);
        own.TransparentBgSize = 10;
        own.TriggerPadding = new Thickness(6, verticalInset, 16, verticalInset);
        own.TriggerTextMargin = new Thickness(10, 0, 0, 0);
    }

    internal static void ApplyPanel(ArcToken arc, DesignToken global, AbstractColorPickerViewToken own)
    {
        global.BorderRadiusLG = new CornerRadius(arc.PanelRadius);
        global.BoxShadows = global.BoxShadowsTertiary;
        own.ColorPickerWidth = 304;
        own.ColorSpectrumHeight = 164;
        own.ColorPickerInsetShadow = InsetBorder(global);
        own.ColorPickerHandlerSizeLG = 30;
        own.ColorPickerHandlerSize = 18;
        own.ColorPickerHandlerSizeSM = 12;
        own.ColorPickerHandlerLightColor = global.ColorWhite;
        own.ColorPickerHandlerDarkColor = global.ColorBlack;
        own.ColorPickerSliderSize = own.ColorPickerHandlerSizeSM;
        own.ColorPickerSliderTrackSize = 8;
        own.ColorPickerSliderThumbSize = own.ColorPickerSliderSize + global.LineWidth * 2;
        own.ColorPickerPreviewSize = own.ColorPickerSliderTrackSize * 2 + global.SizeSM;
        own.ColorPickerAlphaInputWidth = 56;
        own.ColorPickerInputNumberHandleWidth = 16;
        own.ColorPickerPresetColorSize = 22;
        own.ColorPickerPresetPanelWidth = Math.Max(0, own.ColorPickerWidth - 2 * global.Size);
        own.CheckedMarkSize = own.ColorPickerPresetColorSize * 0.6;
        own.ColorPickerPresetColorGroupPadding = new Thickness(0, global.SizeXXS);
        own.SliderContainerMargin = new Thickness(0, 0, global.SizeSM, 0);
        own.ColorBlockInnerShadows = InsetBorder(global);
        own.TransparentBgSize = 10;
        own.EditorFontSize = global.FontSize;
    }

    private static BoxShadows InsetBorder(DesignToken global) => new(new BoxShadow
    {
        IsInset = true,
        Spread = global.LineWidth,
        Color = global.ColorBorder
    });
}
