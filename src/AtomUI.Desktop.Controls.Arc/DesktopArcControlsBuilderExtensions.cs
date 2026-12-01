using AtomUI.Generated.AtomUIDesktopControlsArc;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Registers the desktop Arc controls and their default themes.</summary>
public static class DesktopArcControlsBuilderExtensions
{
    /// <summary>Enables the desktop Arc control package.</summary>
    public static IAtomUIBuilder UseDesktopArcControls(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return PackageMetadata.Definition.Register(builder, static package =>
            package.DependsOn(static dependency => dependency.UseDesktopControls()));
    }
}
