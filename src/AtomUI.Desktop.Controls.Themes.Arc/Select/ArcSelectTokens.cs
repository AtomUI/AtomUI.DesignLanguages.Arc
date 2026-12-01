using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ArcSelectTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractSelectInputToken own)
    {
        ArcInputTokens.Apply(arc, global);
        own.OptionFontSize = global.FontSize;
        own.InputFontSizeSM = global.FontSizeSM;
        own.MultipleItemBg = arc.SurfaceMuted;
        own.MultipleItemHeight = Math.Max(0, global.ControlHeight - global.SizeSM);
        own.MultipleItemHeightSM = Math.Max(0, global.ControlHeightSM - global.SizeSM);
        own.MultipleItemHeightLG = Math.Max(0, global.ControlHeightLG - global.SizeSM);
        own.MultipleSelectorBgDisabled = global.ColorBgContainerDisabled;
        own.MultipleItemColorDisabled = global.ColorTextDisabled;
        own.SingleModePadding = global.InputPadding;
        own.SingleModePaddingSM = global.InputPaddingSM;
        own.SingleModePaddingLG = global.InputPaddingLG;
        own.MultiModePadding = ChipPadding(global, own.SingleModePadding);
        own.MultiModePaddingSM = ChipPadding(global, own.SingleModePaddingSM);
        own.MultiModePaddingLG = ChipPadding(global, own.SingleModePaddingLG);
        own.MultiModePrefixIndent = PrefixIndent(own.SingleModePadding, own.MultiModePadding);
        own.MultiModePrefixIndentSM = PrefixIndent(own.SingleModePaddingSM, own.MultiModePaddingSM);
        own.MultiModePrefixIndentLG = PrefixIndent(own.SingleModePaddingLG, own.MultiModePaddingLG);
    }

    internal static Thickness OptionPadding(DesignToken global) =>
        new(global.SizeSM, Math.Max(0, (global.ControlHeightSM - global.FontHeight) / 2));

    private static Thickness ChipPadding(DesignToken global, Thickness normal)
    {
        var inset = Math.Max(0, global.SizeXXS - global.LineWidth);
        return new Thickness(inset, inset, normal.Right, inset);
    }

    private static Thickness PrefixIndent(Thickness normal, Thickness chips) =>
        new(Math.Max(0, normal.Left - chips.Left), 0, 0, 0);
}
