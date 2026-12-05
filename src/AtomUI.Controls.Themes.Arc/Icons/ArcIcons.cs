using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using Path = Avalonia.Controls.Shapes.Path;

namespace AtomUI.Controls.Themes.Arc;

/// <summary>
/// Creates the vector icons used by Arc examples and allows standard AtomUI icon presenters to color them.
/// </summary>
public static partial class ArcIcons
{
    /// <summary>Creates the Lucide plus for add actions.</summary>
    public static PathIcon Add() => Create("M5 12h14 M12 5v14", 2);

    /// <summary>Creates the Lucide right arrow for forward actions.</summary>
    public static PathIcon Forward() => Create("M5 12h14 M12 5l7 7-7 7", 2);

    /// <summary>Creates the Lucide copy glyph used by Arc's copy button.</summary>
    public static PathIcon Copy() => Create(
        "M10 8h10a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H10a2 2 0 0 1-2-2V10a2 2 0 0 1 2-2Z " +
        "M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2", 1.75);

    /// <summary>Creates the final state of Arc's drawn success tick.</summary>
    public static PathIcon Success() => Create("M4 12l5 5L20 6", 1.75);

    /// <summary>Creates the Lucide down chevron used by Arc's menu trigger.</summary>
    public static PathIcon MenuChevron() => Create("M6 9l6 6 6-6", 1.75);

    private static PathIcon Create(string path, double thickness)
    {
        return new PathIcon
        {
            Data = StreamGeometry.Parse(path),
            Template = new FuncControlTemplate<PathIcon>((_, _) =>
            {
                var glyph = new Path
                {
                    Width = 24,
                    Height = 24,
                    Stretch = Stretch.None,
                    StrokeThickness = thickness,
                    StrokeLineCap = PenLineCap.Round,
                    StrokeJoin = PenLineJoin.Round,
                    IsHitTestVisible = false
                };
                glyph.Bind(Path.DataProperty, new TemplateBinding(PathIcon.DataProperty));
                glyph.Bind(Shape.StrokeProperty, new TemplateBinding(TemplatedControl.ForegroundProperty));
                return new Viewbox { Child = glyph };
            })
        };
    }
}
