using AtomUI.DesignLanguages.Arc;
using AtomUI.Generated.AtomUIDesktopControlsColorPickerThemesArc;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Registers the Arc rules for the optional desktop ColorPicker controls.</summary>
public static class ArcDesktopColorPickerExtensions
{
    /// <summary>Adds the solid and gradient picker rules and their desktop prerequisites.</summary>
    public static DesignLanguageBuilder<ArcLanguage> AddDesktopColorPicker(this DesignLanguageBuilder<ArcLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddDesktopControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
