using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Features.Appearance;

internal static class ThemeSwitchShowcase
{
    internal static Control Create(GalleryPreviewContext context, ArcThemeRevealKind kind)
    {
        var manager = Application.Current?.GetThemeManager();
        var glyph = new ArcIconMorph(ArcIconMorphKind.Theme, IsDark());
        var button = new Button { Content = "Switch theme", Icon = glyph.Icon, Variant = ButtonVariant.Outlined };
        Synchronize();
        if (manager is not null && context.Window is GalleryWindow gallery)
        {
            button.AttachedToVisualTree += (_, _) =>
            {
                Synchronize();
                manager.ThemeChanged += ThemeChanged;
            };
            button.DetachedFromVisualTree += (_, _) => manager.ThemeChanged -= ThemeChanged;
            button.Click += async (_, _) => await gallery.SwitchAppearanceAsync(kind, button, context.Cancellation);
        }
        return button;

        bool IsDark() => manager?.CurrentTheme?.Variant.Appearance == ThemeAppearance.Dark;

        void Synchronize()
        {
            var dark = IsDark();
            glyph.IsActive = dark;
            AutomationProperties.SetName(button, dark ? "Switch to light mode" : "Switch to dark mode");
        }

        void ThemeChanged(object? sender, ThemeChangedEventArgs args) => Synchronize();
    }
}
