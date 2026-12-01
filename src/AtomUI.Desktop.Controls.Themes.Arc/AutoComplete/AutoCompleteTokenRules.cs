using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class AutoCompleteTokenRule : IControlTokenRule<ArcToken, AutoCompleteToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AutoCompleteToken> target) =>
        ArcAutoCompleteTokens.Apply(context.Language, target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class AutoCompleteSearchEditTokenRule : IControlTokenRule<ArcToken, AutoCompleteSearchEditToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AutoCompleteSearchEditToken> target) =>
        ArcAutoCompleteTokens.Apply(context.Language, target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class AutoCompleteTextAreaTokenRule : IControlTokenRule<ArcToken, AutoCompleteTextAreaToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AutoCompleteTextAreaToken> target) =>
        ArcAutoCompleteTokens.Apply(context.Language, target.Global, target.Own);
}

internal static class ArcAutoCompleteTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractAutoCompleteToken own)
    {
        ArcInputTokens.Apply(arc, global);
        own.OptionHeight = global.ControlHeightSM;
        own.OptionMargin = new Thickness(0, global.LineWidth);
        own.OptionBorderRadius = global.BorderRadiusSM;
        own.PopupContentPadding = new Thickness(global.SizeXXS);
        own.MinPopupWidth = 140;
        own.MaxPopupWidth = 320;
        own.OptionColor = global.ColorText;
        own.OptionSelectedColor = global.ColorText;
    }
}
