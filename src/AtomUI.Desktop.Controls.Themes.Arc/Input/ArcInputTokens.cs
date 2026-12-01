using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ArcInputTokens
{
    internal static void Apply(ArcToken arc, DesignToken global)
    {
        global.InputActiveBorderColor = arc.BorderStrong;
        global.InputPadding = ArcButtonTokens.Padding(global, global.ControlHeight, global.FontHeight, global.SizeSM);
        global.InputPaddingSM = ArcButtonTokens.Padding(global, global.ControlHeightSM, global.FontHeightSM, global.SizeSM);
        global.InputPaddingLG = ArcButtonTokens.Padding(global, global.ControlHeightLG, global.FontHeightLG, global.Size);
        global.InputContentMargin = new Thickness(global.LineWidth);
        global.InputActiveShadow = default;
        global.InputErrorActiveShadow = default;
        global.InputWarningActiveShadow = default;
    }
}
