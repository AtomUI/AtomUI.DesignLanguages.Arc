using System.Diagnostics;
using System.Xml;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace ArcDesktopExamples;

/// <summary>One sample in a pressure-independent signature stroke, in device-independent units.</summary>
public readonly record struct ArcInkPoint(Point Position, double Width);

/// <summary>A signature surface with pointer capture, undo, and matching PNG and SVG export.</summary>
public sealed class ArcSignaturePad : Control
{
    #region 公共属性定义

    public static readonly StyledProperty<ISolidColorBrush> InkProperty =
        AvaloniaProperty.Register<ArcSignaturePad, ISolidColorBrush>(nameof(Ink), Brushes.Black);

    /// <summary>Brush used by the surface and both export formats.</summary>
    public ISolidColorBrush Ink
    {
        get => GetValue(InkProperty);
        set => SetValue(InkProperty, value);
    }

    /// <summary>Committed strokes in drawing order.</summary>
    public IReadOnlyList<IReadOnlyList<ArcInkPoint>> Strokes { get; }

    #endregion

    #region 公共事件定义

    /// <summary>Occurs when a completed stroke is added or removed.</summary>
    public event EventHandler? StrokesChanged;

    #endregion

    private readonly List<IReadOnlyList<ArcInkPoint>> _strokes = [];
    private readonly List<ArcInkPoint> _pending = [];
    private IPointer? _pointer;
    private long _lastTimestamp;

    static ArcSignaturePad()
    {
        AffectsRender<ArcSignaturePad>(InkProperty);
    }

    public ArcSignaturePad()
    {
        Strokes = _strokes.AsReadOnly();
        ClipToBounds = true;
        Focusable = true;
    }

    /// <summary>Removes the most recent committed stroke.</summary>
    public void Undo()
    {
        if (_strokes.Count > 0)
        {
            _strokes.RemoveAt(_strokes.Count - 1);
            NotifyChanged();
        }
    }

    /// <summary>Discards the active gesture and removes committed strokes.</summary>
    public void Clear()
    {
        CancelGesture();
        if (_strokes.Count > 0)
        {
            _strokes.Clear();
            NotifyChanged();
        }
    }

    /// <summary>Writes the committed strokes as a transparent PNG. The caller owns the destination.</summary>
    public void WritePng(Stream destination)
    {
        var size = SurfaceSize();
        using var bitmap = new RenderTargetBitmap(new PixelSize((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height)));
        using (var drawing = bitmap.CreateDrawingContext())
        {
            Draw(drawing, _strokes);
        }
        bitmap.Save(destination, PngBitmapEncoderOptions.Default);
    }

    /// <summary>Writes the committed strokes as vector geometry. The caller owns the destination.</summary>
    public void WriteSvg(Stream destination)
    {
        var size = SurfaceSize();
        var color = Ink.Color;
        var fill = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        using var writer = XmlWriter.Create(destination, new XmlWriterSettings { Indent = true });
        const string ns = "http://www.w3.org/2000/svg";
        writer.WriteStartElement("svg", ns);
        writer.WriteAttributeString("viewBox", FormattableString.Invariant($"0 0 {size.Width} {size.Height}"));
        writer.WriteStartElement("g", ns);
        foreach (var stroke in _strokes)
        {
            foreach (var mark in Marks(stroke))
            {
                if (mark.From == mark.To)
                {
                    writer.WriteStartElement("circle", ns);
                    WriteNumber("cx", mark.From.X);
                    WriteNumber("cy", mark.From.Y);
                    WriteNumber("r", mark.Width / 2);
                    writer.WriteAttributeString("fill", fill);
                }
                else
                {
                    writer.WriteStartElement("line", ns);
                    WriteNumber("x1", mark.From.X);
                    WriteNumber("y1", mark.From.Y);
                    WriteNumber("x2", mark.To.X);
                    WriteNumber("y2", mark.To.Y);
                    WriteNumber("stroke-width", mark.Width);
                    writer.WriteAttributeString("stroke", fill);
                    writer.WriteAttributeString("stroke-linecap", "round");
                }
                writer.WriteAttributeString("opacity", XmlConvert.ToString(color.A / 255d * Ink.Opacity));
                writer.WriteEndElement();
            }
        }
        writer.WriteEndElement();
        writer.WriteEndElement();

        void WriteNumber(string attribute, double value) => writer.WriteAttributeString(attribute, XmlConvert.ToString(value));
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        Draw(context, _strokes);
        DrawStroke(context, _pending);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_pointer is not null || (e.Pointer.Type != PointerType.Touch && !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed))
        {
            return;
        }
        Focus();
        _pointer = e.Pointer;
        _pointer.Capture(this);
        _lastTimestamp = Stopwatch.GetTimestamp();
        _pending.Add(new ArcInkPoint(Clamp(e.GetPosition(this)), 3.6));
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (ReferenceEquals(_pointer, e.Pointer))
        {
            Append(e.GetPosition(this));
            e.Handled = true;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!ReferenceEquals(_pointer, e.Pointer) || (e.Pointer.Type != PointerType.Touch && e.InitialPressMouseButton != MouseButton.Left))
        {
            return;
        }
        Append(e.GetPosition(this));
        _strokes.Add(Array.AsReadOnly(_pending.ToArray()));
        CancelGesture();
        NotifyChanged();
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (ReferenceEquals(_pointer, e.Pointer))
        {
            CancelGesture(releaseCapture: false);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelGesture();
        base.OnDetachedFromVisualTree(e);
    }

    private void Append(Point position)
    {
        var point = Clamp(position);
        var previous = _pending[^1];
        var distance = new Vector(point.X - previous.Position.X, point.Y - previous.Position.Y).Length;
        if (distance < .5)
        {
            return;
        }
        var timestamp = Stopwatch.GetTimestamp();
        var milliseconds = Math.Max(1, Stopwatch.GetElapsedTime(_lastTimestamp, timestamp).TotalMilliseconds);
        var target = Math.Clamp(4 / (1 + 1.8 * distance / milliseconds), .85, 4);
        _pending.Add(new ArcInkPoint(point, .35 * previous.Width + .65 * target));
        _lastTimestamp = timestamp;
        InvalidateVisual();
    }

    private Point Clamp(Point point) =>
        new(Math.Clamp(point.X, 0, Bounds.Width), Math.Clamp(point.Y, 0, Bounds.Height));

    private void CancelGesture(bool releaseCapture = true)
    {
        var pointer = _pointer;
        _pointer = null;
        _pending.Clear();
        if (releaseCapture)
        {
            pointer?.Capture(null);
        }
        InvalidateVisual();
    }

    private void NotifyChanged()
    {
        InvalidateVisual();
        StrokesChanged?.Invoke(this, EventArgs.Empty);
    }

    private Size SurfaceSize() => new(Math.Max(1, Bounds.Width), Math.Max(1, Bounds.Height));

    private void Draw(DrawingContext context, IEnumerable<IReadOnlyList<ArcInkPoint>> strokes)
    {
        foreach (var stroke in strokes)
        {
            DrawStroke(context, stroke);
        }
    }

    private void DrawStroke(DrawingContext context, IReadOnlyList<ArcInkPoint> stroke)
    {
        foreach (var mark in Marks(stroke))
        {
            if (mark.From == mark.To)
            {
                context.DrawEllipse(Ink, null, mark.From, mark.Width / 2, mark.Width / 2);
            }
            else
            {
                var pen = new Pen(Ink, mark.Width, lineCap: PenLineCap.Round);
                context.DrawLine(pen, mark.From, mark.To);
            }
        }
    }

    private static IEnumerable<(Point From, Point To, double Width)> Marks(IReadOnlyList<ArcInkPoint> stroke)
    {
        if (stroke.Count == 1)
        {
            yield return (stroke[0].Position, stroke[0].Position, stroke[0].Width);
        }
        for (var index = 1; index < stroke.Count; index++)
        {
            yield return (stroke[index - 1].Position, stroke[index].Position, (stroke[index - 1].Width + stroke[index].Width) / 2);
        }
    }
}
