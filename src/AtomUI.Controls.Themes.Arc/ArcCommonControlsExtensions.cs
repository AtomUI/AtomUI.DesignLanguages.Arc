using AtomUI.DesignLanguages.Arc;
using AtomUI.Generated.AtomUIControlsThemesArc;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]

namespace AtomUI.Controls.Themes.Arc;

/// <summary>Registers Arc values for the shared AtomUI control package.</summary>
public static class ArcCommonControlsExtensions
{
    /// <summary>Adds the Avatar and Icon value rules for Arc.</summary>
    public static DesignLanguageBuilder<ArcLanguage> AddCommonControls(this DesignLanguageBuilder<ArcLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
