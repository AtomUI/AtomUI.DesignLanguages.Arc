using AtomUI.DesignLanguages.Arc;
using AtomUI.Generated.AtomUIDesktopControlsDataGridThemesArc;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Registers Arc rules for the optional desktop DataGrid.</summary>
public static class ArcDesktopDataGridExtensions
{
    /// <summary>Adds the DataGrid rule and its desktop prerequisites.</summary>
    public static DesignLanguageBuilder<ArcLanguage> AddDesktopDataGrid(this DesignLanguageBuilder<ArcLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddDesktopControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
