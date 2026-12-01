using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class FormTokenRule : IControlTokenRule<ArcToken, FormToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<FormToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.LabelRequiredMarkColor = global.ColorError;
        own.LabelColor = global.ColorTextLabel;
        own.LabelFontSize = global.FontSize;
        own.LabelColonMargin = new Thickness(global.SizeXXS / 2, 0, global.SizeXS, 0);
        own.FormItemSpacing = global.Size;
        own.InlineItemSpacing = global.SizeSM;
        own.VerticalLabelPadding = new Thickness(0, 0, 0, global.SizeXS);
        own.VerticalLabelMargin = default;
    }
}

[ControlTokenRule]
internal sealed class ResetButtonTokenRule : IControlTokenRule<ArcToken, ResetButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ResetButtonToken> target) =>
        ArcButtonTokens.ApplyStandard(context.Language, target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class SubmitButtonTokenRule : IControlTokenRule<ArcToken, SubmitButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SubmitButtonToken> target) =>
        ArcButtonTokens.ApplyStandard(context.Language, target.Global, target.Own);
}
