using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MenuItemGroupTokenRule : IControlTokenRule<ArcToken, MenuItemGroupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MenuItemGroupToken> target)
    {
        target.Own.TitleFontWeight = FontWeight.Medium;
    }
}
