using AtomUI.Animations;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Styles for keeping a SplitButton's menu anchor stable during interaction.</summary>
public static class ArcSplitButtonStyles
{
    /// <summary>Creates a style for the secondary part. Add it to the SplitButton's styles.</summary>
    public static Style CreateAnchorStyle()
    {
        var secondary = new SplitButtonSecondaryStyle
        {
            Setters = { new Setter(InteractionEffect.EffectProperty, InteractionEffect.None) }
        };
        return new Style(selector => selector.OfType<SplitButton>())
        {
            Children = { secondary }
        };
    }
}

internal static class ArcSplitButtonGeometry
{
    public static FuncValueConverter<Thickness, Thickness> SeparatorOverlap { get; } = new(border =>
        new Thickness(-border.Left, 0, -border.Left, 0));

    public static FuncValueConverter<Thickness, Thickness> SeparatorInset { get; } = new(border =>
        new Thickness(0, border.Top, 0, border.Bottom));
}
