using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class WindowTitleBarTokenRule : IControlTokenRule<ArcToken, WindowTitleBarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<WindowTitleBarToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;

        global.ColorBgContainer = global.ColorBgContainer;

        TitleBarActionTokenCalculator.Calculate(in context, global, token);
        token.LogoAndTitleSpacing     = global.SizeUnit * 2;
        token.LogoAndLeftAddOnSpacing = global.SpacingXXS;
        token.TitleBarPadding         = new Thickness(token.LogoAndTitleSpacing * 1.8, 0);
        token.CaptionButtonIconSize   = global.IconSize;
        token.WindowsCaptionIconSize  = 11;
        token.LogoSize                = global.SizeUnit * 4;
        token.CaptionButtonPadding    = new Thickness(global.SizeUnit * 2);
        token.CaptionGroupSpacing     = global.SizeUnit * 2;

        token.Height                  = 40;
        token.HeaderHorizontalSpacing = 8;

        token.WindowsCloseButtonHoverBgColor   = Color.FromRgb(0xE8, 0x11, 0x23);
        token.WindowsCloseButtonPressedBgColor = Color.FromArgb(0xCC, 0xE8, 0x11, 0x23);
        token.WindowsCloseButtonHoverColor     = Colors.White;

        token.TitleFontSize   = 13;
        token.TitleFontWeight = FontWeight.SemiBold;
    }
}
