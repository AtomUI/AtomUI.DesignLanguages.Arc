using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Generated.AtomUIDesktopControlsThemesArc;
using AtomUI.Theme;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Registers Arc values for AtomUI desktop controls.</summary>
public static class ArcDesktopControlsExtensions
{
    private static readonly ConditionalWeakTable<IThemeManagerBuilder, object> s_behaviorsRegistered = new();

    /// <summary>Adds the common and desktop value packages to the Arc language.</summary>
    public static DesignLanguageBuilder<ArcLanguage> AddDesktopControls(this DesignLanguageBuilder<ArcLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddCommonControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        if (s_behaviorsRegistered.TryAdd(language.Theme, new object()))
        {
            language.Theme.AddControlBehavior(
                ControlBehaviorDescriptor.Create<MenuFlyoutPresenter, ArcToken, ArcMenuFlyoutPopupCornerBehavior>());
            language.Theme.AddControlBehavior(
                ControlBehaviorDescriptor.Create<Segmented, ArcToken, ArcSegmentedBehavior>());
        }
        ArcMenuFlyoutPopupCorner.EnsureRegistered();
        ArcSegmentedPresentation.EnsureRegistered();
        ArcButtonMotionPreference.EnsureRegistered();
        PackageMetadata.Definition.Ensure(language.Root);
        return language;
    }
}
