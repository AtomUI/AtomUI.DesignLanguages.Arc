using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>
/// Provides Arc's font roles. Applications can register the embedded Inter collection
/// from the AtomUI.Fonts.Inter package, or use the system fallbacks.
/// </summary>
public static class ArcTypography
{
    private const string BodyFamilies = "fonts:AtomUIInter#Inter, PingFang SC, Microsoft YaHei UI, Noto Sans CJK SC, $Default";

    /// <summary>
    /// Gets the font stack for UI labels and body text.
    /// </summary>
    public static FontFamily Body { get; } = new(BodyFamilies);

    /// <summary>
    /// Gets the font stack for display headings, using system-installed Geist when available.
    /// </summary>
    public static FontFamily Display { get; } = new($"Geist, Geist Variable, {BodyFamilies}");

    /// <summary>
    /// Gets the platform monospace stack for source code and data examples.
    /// </summary>
    public static FontFamily Code { get; } = new("Menlo, Consolas, Liberation Mono, DejaVu Sans Mono, monospace");
}
