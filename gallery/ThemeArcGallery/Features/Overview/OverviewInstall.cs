using System.Reflection;

namespace ThemeArcGallery.Features.Overview;

internal enum InstallFormat
{
    DotNetCli,
    PackageReference,
    PackageManager,
    QuickStart
}

internal static class OverviewInstall
{
    private static readonly string ArcVersion = ReadVersion("ArcVersion");

    internal static string AtomUIVersion { get; } = ReadVersion("AtomUIVersion");

    internal static string GetText(InstallFormat format, bool colorPicker, bool dataGrid, bool inter)
    {
        if (format == InstallFormat.QuickStart)
        {
            return QuickStart(colorPicker, dataGrid, inter);
        }

        var packages = new List<(string Name, string Version)> { ("AtomUI.Desktop.Controls.Themes.Arc", ArcVersion) };
        if (colorPicker)
        {
            packages.Add(("AtomUI.Desktop.Controls.ColorPicker.Themes.Arc", ArcVersion));
        }
        if (dataGrid)
        {
            packages.Add(("AtomUI.Desktop.Controls.DataGrid.Themes.Arc", ArcVersion));
        }
        if (inter)
        {
            packages.Add(("AtomUI.Fonts.Inter", AtomUIVersion));
        }

        return string.Join(Environment.NewLine, packages.Select(package => format switch
        {
            InstallFormat.DotNetCli => $"dotnet add package {package.Name} --version {package.Version}",
            InstallFormat.PackageReference => $"<PackageReference Include=\"{package.Name}\" Version=\"{package.Version}\" />",
            InstallFormat.PackageManager => $"Install-Package {package.Name} -Version {package.Version}",
            _ => throw new ArgumentOutOfRangeException(nameof(format))
        }));
    }

    private static string QuickStart(bool colorPicker, bool dataGrid, bool inter)
    {
        var modules = new List<string>();
        var themeOptions = new List<string>();
        if (colorPicker)
        {
            modules.Add("builder.UseDesktopColorPicker();");
            themeOptions.Add(".AddDesktopColorPicker()");
        }
        if (dataGrid)
        {
            modules.Add("builder.UseDesktopDataGrid();");
            themeOptions.Add(".AddDesktopDataGrid()");
        }

        var lines = new List<string>
        {
            "using AtomUI;",
            "using AtomUI.DesignLanguages.Arc;",
            "using AtomUI.Desktop.Controls;",
            "using AtomUI.Desktop.Controls.Themes.Arc;"
        };
        if (inter)
        {
            lines.Add("using AtomUI.Fonts.Inter;");
        }
        lines.AddRange(["using Avalonia;", "", "AppBuilder.Configure<App>()", "    .UsePlatformDetect()", "    .WithAtomUIDefaultOptions()"]);
        if (inter)
        {
            lines.Add("    .WithAtomUIInterFont()");
        }
        lines.AddRange(["    .UseAtomUI(builder =>", "    {", "        builder.UseDesktopControls();"]);
        lines.AddRange(modules.Select(module => $"        {module}"));
        lines.Add(themeOptions.Count == 0
            ? "        builder.UseArc();"
            : $"        builder.UseArc(language => language{string.Concat(themeOptions)});");
        lines.AddRange(["        builder.WithInitialDesignLanguage<ArcLanguage>();", "    })", "    .StartWithClassicDesktopLifetime(args);"]);
        return string.Join(Environment.NewLine, lines);
    }

    private static string ReadVersion(string key) => typeof(OverviewInstall).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(metadata => metadata.Key == key).Value!;
}
