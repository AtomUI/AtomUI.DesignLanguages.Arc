using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class FloatButtonTokenRule : IControlTokenRule<ArcToken, FloatButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<FloatButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.FloatButtonSize = global.ControlHeight;
        own.FloatButtonIconSize = global.IconSize;
        own.PrimaryColor = global.ColorTextLightSolid;
        own.DescriptionLineHeight = global.FontHeightSM;
        own.FloatOffsetX = global.Size;
        own.FloatOffsetY = global.Size;
        own.FloatButtonShadows = global.BoxShadowsTertiary;
        own.DefaultBg = global.ColorBgElevated;
        own.DefaultHoverBg = context.Language.SurfaceMuted;
        own.DefaultActiveBg = global.ColorFill;
        own.DefaultIconColor = global.ColorText;
        own.HasOutline = true;
        own.OutlineOnlyShadow = false;
        own.CapsuleDescription = false;
        own.UppercaseDescription = false;
        own.DescriptionWeight = FontWeight.Medium;
        own.OutlineDescriptionLineHeight = own.DescriptionLineHeight;
    }
}
