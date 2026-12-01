using AtomUI;
using AtomUI.Fonts.Inter;
using Avalonia;
using Avalonia.Controls;

namespace ThemeArcGallery.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<GalleryApplication>()
                  .UseGalleryRouting()
                  .UsePlatformDetect()
                  .WithAtomUIDefaultOptions()
                  .WithAtomUIInterFont()
                  .UseAtomUI(builder =>
                  {
                      GalleryTheme.Configure(builder);
                      builder.UseMainWindow(_ => Task.FromResult<Window>(new GalleryWindow(new GalleryDesktopServices(
                          OperatingSystem.IsMacOSVersionAtLeast(10, 15) ? new MacScreenColorSampler() : null))));
                  })
                  .StartWithClassicDesktopLifetime(args);
}

internal sealed partial class GalleryApplication : Application;
