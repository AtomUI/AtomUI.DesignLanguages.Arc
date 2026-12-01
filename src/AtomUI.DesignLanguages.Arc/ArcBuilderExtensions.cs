using AtomUI.Generated.AtomUIDesignLanguagesArc;
using AtomUI.Theme.Languages;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>Registers Arc in an AtomUI application.</summary>
public static class ArcBuilderExtensions
{
    /// <summary>Enables the Arc language and optionally adds its control value packages.</summary>
    public static IAtomUIBuilder UseArc(this IAtomUIBuilder builder,
        Action<DesignLanguageBuilder<ArcLanguage>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        DesignLanguageRegistration.Register(builder.Theme);
        configure?.Invoke(new DesignLanguageBuilder<ArcLanguage>(builder));
        return builder;
    }
}
