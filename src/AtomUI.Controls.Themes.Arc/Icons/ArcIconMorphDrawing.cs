using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Controls.Themes.Arc;

internal static class ArcIconMorphDrawing
{
    private static readonly Point Center = new(12, 12);
    private static readonly Rect ClipArea = new(-6, -6, 36, 36);
    private static readonly Geometry CopyBack = StreamGeometry.Parse("M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2");
    private static readonly Geometry Chevron = StreamGeometry.Parse("M6 9 L12 15 L18 9");
    private static readonly Geometry Bell = StreamGeometry.Parse("M6 8a6 6 0 0 1 12 0c0 7 3 9 3 9H3s3-2 3-9");
    private static readonly Geometry Clapper = StreamGeometry.Parse("M10.3 21a1.94 1.94 0 0 0 3.4 0");
    private static readonly Geometry Heart = StreamGeometry.Parse(
        "M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z");
    private static readonly Point[] PlayLeft = [new(7, 4.5), new(12, 7.42), new(12, 16.58), new(7, 19.5)];
    private static readonly Point[] PlayRight = [new(12, 7.42), new(19.5, 11.8), new(19.5, 12.2), new(12, 16.58)];
    private static readonly Point[] PauseLeft = [new(6.5, 5), new(10, 5), new(10, 19), new(6.5, 19)];
    private static readonly Point[] PauseRight = [new(14, 5), new(17.5, 5), new(17.5, 19), new(14, 19)];
    private static readonly double[] BellAngles = [0, 16, -13, 9, -6, 3, 0];
    private static readonly double[] ClapperOffsets = [0, -2.2, 2, -1.4, .9, -.4, 0];
    private static readonly double[] HeartScales = [.72, 1.14, 1];

    internal static void Draw(DrawingContext context, ArcIconMorphKind kind, IBrush brush, double progress, double accent)
    {
        var pen = new Pen(brush, 1.75, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
        switch (kind)
        {
            case ArcIconMorphKind.Menu:
                DrawMenu(context, pen, progress);
                break;
            case ArcIconMorphKind.Play:
                var edge = new Pen(brush, 1.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
                DrawQuad(context, brush, edge, PlayLeft, PauseLeft, progress);
                DrawQuad(context, brush, edge, PlayRight, PauseRight, progress);
                break;
            case ArcIconMorphKind.Plus:
                context.DrawLine(pen, Lerp(new Point(12, 5), new Point(20, 6.5), progress),
                    Lerp(new Point(12, 19), new Point(9.5, 17), progress));
                context.DrawLine(pen, Lerp(new Point(5, 12), new Point(4.5, 12), progress),
                    Lerp(new Point(19, 12), new Point(9.5, 17), progress));
                break;
            case ArcIconMorphKind.Copy:
                DrawCopy(context, pen, progress);
                break;
            case ArcIconMorphKind.Theme:
                DrawTheme(context, pen, progress);
                break;
            case ArcIconMorphKind.Chevron:
                using (context.PushTransform(Matrix.CreateRotation(Math.PI * progress, new Point(12, 12))))
                {
                    context.DrawGeometry(null, pen, Chevron);
                }
                break;
            case ArcIconMorphKind.Bell:
                DrawBell(context, pen, progress, accent);
                break;
            case ArcIconMorphKind.Heart:
                DrawHeart(context, brush, pen, progress, accent);
                break;
        }
    }

    private static void DrawMenu(DrawingContext context, Pen pen, double progress)
    {
        var angle = Math.PI / 4 * progress;
        var x = Math.Cos(angle) * 8;
        var y = Math.Sin(angle) * 8;
        var top = 6 + 6 * progress;
        var bottom = 18 - 6 * progress;
        context.DrawLine(pen, new Point(12 - x, top - y), new Point(12 + x, top + y));
        context.DrawLine(pen, new Point(12 - x, bottom + y), new Point(12 + x, bottom - y));
        using (context.PushOpacity(Math.Max(0, 1 - 2 * progress)))
        {
            var half = 8 * (1 - .8 * progress);
            context.DrawLine(pen, new Point(12 - half, 12), new Point(12 + half, 12));
        }
    }

    private static void DrawQuad(DrawingContext context, IBrush brush, Pen pen,
        Point[] from, Point[] to, double progress)
    {
        var shape = new StreamGeometry();
        using (var path = shape.Open())
        {
            path.BeginFigure(Lerp(from[0], to[0], progress), true);
            for (var index = 1; index < from.Length; index++)
            {
                path.LineTo(Lerp(from[index], to[index], progress));
            }
            path.EndFigure(true);
        }
        context.DrawGeometry(brush, pen, shape);
    }

    private static void DrawCopy(DrawingContext context, Pen pen, double progress)
    {
        using (context.PushOpacity(1 - progress))
        {
            using (context.PushTransform(Matrix.CreateTranslation(4 * progress, 4 * progress)))
            {
                context.DrawGeometry(null, pen, CopyBack);
            }
            var size = 14 * (1 - .3 * progress);
            context.DrawRectangle(null, pen, new Rect(15 - size / 2, 15 - size / 2, size, size), 2, 2);
        }
        var check = Math.Max(0, (progress - .15) / .85);
        if (check > 0)
        {
            using var fade = context.PushOpacity(Math.Min(1, check * 5));
            var start = new Point(5, 12.5);
            var corner = new Point(9.5, 17);
            var end = new Point(19, 7.5);
            var first = 4.5 / (4.5 + 9.5);
            var path = new StreamGeometry();
            using (var lines = path.Open())
            {
                lines.BeginFigure(start, false);
                lines.LineTo(Lerp(start, corner, Math.Min(1, check / first)));
                if (check > first)
                {
                    lines.LineTo(Lerp(corner, end, (check - first) / (1 - first)));
                }
                lines.EndFigure(false);
            }
            context.DrawGeometry(null, pen, path);
        }
    }

    private static void DrawTheme(DrawingContext context, Pen pen, double progress)
    {
        var radius = 4.5 + 4 * progress;
        var shade = Lerp(new Point(30, -6), new Point(18, 6), progress);
        const double shadeRadius = 6.5;
        if (new Vector(shade.X - Center.X, shade.Y - Center.Y).Length < radius + shadeRadius)
        {
            var disc = new EllipseGeometry(new Rect(Center.X - radius, Center.Y - radius, 2 * radius, 2 * radius));
            var shadow = new EllipseGeometry(new Rect(shade.X - shadeRadius, shade.Y - shadeRadius,
                2 * shadeRadius, 2 * shadeRadius));
            using (context.PushGeometryClip(new CombinedGeometry(GeometryCombineMode.Exclude,
                       new RectangleGeometry(ClipArea), shadow)))
            {
                context.DrawGeometry(null, pen, disc);
            }
            using (context.PushGeometryClip(disc))
            {
                context.DrawGeometry(null, pen, shadow);
            }
        }
        else
        {
            context.DrawEllipse(null, pen, Center, radius, radius);
        }
        using (context.PushOpacity(Math.Max(0, 1 - 1.5 * progress)))
        {
            var scale = 1 - .6 * progress;
            for (var index = 0; index < 8; index++)
            {
                var direction = Direction(index * Math.PI / 4 + Math.PI * progress / 2);
                context.DrawLine(pen, Center + direction * (7.5 * scale), Center + direction * (10 * scale));
            }
        }
    }

    private static void DrawBell(DrawingContext context, Pen pen, double progress, double accent)
    {
        var opacity = 1 - progress;
        var start = new Point(3, 3);
        var end = Lerp(start, new Point(21, 21), opacity);
        if (opacity > 0)
        {
            var slash = new LineGeometry(start, end);
            var gap = new Pen(Brushes.Black, 5, lineCap: PenLineCap.Round);
            using (context.PushGeometryClip(new CombinedGeometry(GeometryCombineMode.Exclude,
                       new RectangleGeometry(ClipArea), slash.GetWidenedGeometry(gap))))
            {
                DrawBody();
            }
            using (context.PushOpacity(Math.Min(1, 2 * opacity)))
            {
                context.DrawLine(pen, start, end);
            }
        }
        else
        {
            DrawBody();
        }

        void DrawBody()
        {
            var angle = Sample(BellAngles, accent) * Math.PI / 180;
            using (context.PushTransform(Matrix.CreateRotation(angle, new Point(12, 2))))
            {
                context.DrawGeometry(null, pen, Bell);
            }
            using (context.PushTransform(Matrix.CreateTranslation(Sample(ClapperOffsets, accent), 0)))
            {
                context.DrawGeometry(null, pen, Clapper);
            }
        }
    }

    private static void DrawHeart(DrawingContext context, IBrush brush, Pen pen, double progress, double accent)
    {
        if (accent < 1)
        {
            var burst = ArcMotionPresets.CreateEnterEasing().Ease(accent);
            using var fade = context.PushOpacity(1 - burst);
            var ripple = new Pen(brush, Math.Max(.1, 1.5 * (1 - burst)));
            context.DrawEllipse(null, ripple, Center, 4 + 9 * burst, 4 + 9 * burst);
            for (var index = 0; index < 7; index++)
            {
                var direction = Direction(-Math.PI / 2 + index * 2 * Math.PI / 7);
                var spark = Center + direction * (7 + 7 * burst);
                var radius = (index % 2 == 0 ? 1.4 : 1) * (1 - .7 * burst);
                context.DrawEllipse(brush, null, spark, radius, radius);
            }
        }

        var scale = Sample(HeartScales, Math.Min(1, accent * 550 / 450));
        using var transform = context.PushTransform(Matrix.CreateTranslation(-12, -12) *
            Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(12, 12));
        using (context.PushOpacity(progress))
        {
            context.DrawGeometry(brush, null, Heart);
        }
        context.DrawGeometry(null, pen, Heart);
    }

    private static double Sample(double[] values, double progress)
    {
        var position = Math.Clamp(progress, 0, 1) * (values.Length - 1);
        var index = Math.Min((int)position, values.Length - 2);
        return values[index] + (values[index + 1] - values[index]) * (position - index);
    }

    private static Vector Direction(double radians) => new(Math.Cos(radians), Math.Sin(radians));

    private static Point Lerp(Point from, Point to, double progress) => from + (to - from) * progress;
}
