using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Fonts.Inter;
using Avalonia;
using Avalonia.Headless;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(ThemeArcGallery.Tests.AvaloniaTestApp))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ThemeArcGallery.Tests;

public static class AvaloniaTestApp
{
    public static AppBuilder BuildAvaloniaApp() => CreateHeadlessApp(GalleryTheme.Configure);

    internal static AppBuilder CreateHeadlessApp(Action<IAtomUIBuilder> configure)
    {
        return AppBuilder.Configure<TestApplication>()
                         .UseGalleryRouting()
                         .UseSkia()
                         .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                         .WithFontInter()
                         .UseAtomUI(configure);
    }
}

internal sealed partial class TestApplication : Application;

public static class FrameworkLanguageTestApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AvaloniaTestApp.CreateHeadlessApp(builder =>
        {
            // The test assembly carries translation bundles for all three framework packages.
            builder.UseDesktopControls();
            builder.UseDesktopColorPicker();
            builder.UseDesktopDataGrid();
            builder.UseArc(language => language.AddDesktopColorPicker().AddDesktopDataGrid());
            builder.UseAntDesign(language => language.AddDesktopColorPicker()
                                                     .AddDesktopDataGrid()
                                                     .WithDefaultTheme(AntDesignThemes.DaybreakBlue));
            builder.WithInitialDesignLanguage<ArcLanguage>();
        });
}

public static class ArcLanguageTestApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AvaloniaTestApp.CreateHeadlessApp(builder =>
        {
            // The test assembly carries the Gallery translation bundles for these packages.
            builder.UseDesktopControls();
            builder.UseDesktopColorPicker();
            builder.UseDesktopDataGrid();
            builder.UseArc();
            builder.WithInitialDesignLanguage<ArcLanguage>();
        });
}
