using AtomUI.Animations;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>The Arc design language for light and dark desktop applications.</summary>
[DesignLanguage]
public sealed class ArcLanguage : DesignLanguage<ArcToken>
{
    /// <summary>The stable language id used by theme configuration and assets.</summary>
    public const string LanguageId = "Arc";

    private static readonly DesignStyle s_default = new("Default");

    /// <inheritdoc />
    public override string Id => LanguageId;

    /// <inheritdoc />
    public override MotionScheme MotionScheme { get; } = new ArcOverlayMotionScheme();

    /// <inheritdoc />
    public override DesignLanguageAxes Axes { get; } =
        new([s_default], s_default, [DesignDensity.Default], [DesignIdiom.Desktop],
            [GlobalTokenSchema.Get(nameof(DesignToken.ColorPrimary))]);

    /// <inheritdoc />
    public override IReadOnlyDictionary<string, string> DefaultThemeSeeds { get; } =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            [nameof(DesignToken.ColorPrimary)] = ArcAccents.GetSeed(ArcAccent.Neutral).ToString()
        });

    /// <inheritdoc />
    public override void DefineSeeds(in DesignVariant variant, DesignToken seed, ArcToken languageSeed) =>
        ArcFoundation.DefineSeeds(in variant, seed);

    /// <inheritdoc />
    public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, ArcToken language) =>
        ArcFoundation.DeriveLanguage(in variant, seed, language);

    /// <inheritdoc />
    public override void DeriveGlobal(in TokenEvaluationContext<ArcToken> context, DesignToken token) =>
        ArcGlobalTokens.Apply(in context, token);

    /// <inheritdoc />
    public override InteractionEffect GetInteractionEffect(ControlTokenIdentity? owner, in DesignVariant variant) =>
        owner?.Id is "Button" or "SubmitButton" or "ResetButton" or "SplitButton"
            ? ArcButtonPressEffect.Instance
            : InteractionEffect.None;
}
