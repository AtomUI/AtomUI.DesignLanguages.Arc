using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace ArcDesktopExamples;

/// <summary>Paint roles shared by chart shapes, labels, and selection affordances.</summary>
public enum ArcPlotTone
{
    Axis,
    Text,
    Primary,
    Alternate,
    Positive,
    Warning,
    Muted,
    Surface
}

/// <summary>A shape painted in plot coordinates. A positive stroke width draws its outline.</summary>
public sealed record ArcPlotMark(Geometry Shape, ArcPlotTone Tone, double StrokeWidth = 0, double Opacity = 1);

/// <summary>A text label anchored in plot coordinates.</summary>
public sealed record ArcPlotLabel(string Text, Point Position, ArcPlotTone Tone = ArcPlotTone.Text, double FontSize = 12,
                                  bool Centered = false);

/// <summary>An accessible probe with the exact shape or interval it represents.</summary>
public sealed record ArcPlotTarget(string Key, string Description, Geometry Region, Point Anchor, Geometry? Highlight = null);

/// <summary>Rendered shapes, text, and probes produced from one data and coordinate calculation.</summary>
public sealed record ArcPlotLayout(IReadOnlyList<ArcPlotMark> Marks, IReadOnlyList<ArcPlotLabel> Labels,
                                   IReadOnlyList<ArcPlotTarget> Targets)
{
    public static ArcPlotLayout Empty { get; } = new([], [], []);
}

/// <summary>Draws a plot and probes its rendered geometry with pointer and keyboard input.</summary>
public sealed class ArcPlot : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush> PrimaryBrushProperty =
        AvaloniaProperty.Register<ArcPlot, IBrush>(nameof(PrimaryBrush), Brushes.RoyalBlue);

    public static readonly StyledProperty<IBrush> AlternateBrushProperty =
        AvaloniaProperty.Register<ArcPlot, IBrush>(nameof(AlternateBrush), Brushes.MediumPurple);

    public static readonly StyledProperty<IBrush> PositiveBrushProperty =
        AvaloniaProperty.Register<ArcPlot, IBrush>(nameof(PositiveBrush), Brushes.SeaGreen);

    public static readonly StyledProperty<IBrush> WarningBrushProperty =
        AvaloniaProperty.Register<ArcPlot, IBrush>(nameof(WarningBrush), Brushes.DarkGoldenrod);

    public static readonly StyledProperty<IBrush> MutedBrushProperty =
        AvaloniaProperty.Register<ArcPlot, IBrush>(nameof(MutedBrush), Brushes.LightGray);

    public IBrush PrimaryBrush
    {
        get => GetValue(PrimaryBrushProperty);
        set => SetValue(PrimaryBrushProperty, value);
    }

    public IBrush AlternateBrush
    {
        get => GetValue(AlternateBrushProperty);
        set => SetValue(AlternateBrushProperty, value);
    }

    public IBrush PositiveBrush
    {
        get => GetValue(PositiveBrushProperty);
        set => SetValue(PositiveBrushProperty, value);
    }

    public IBrush WarningBrush
    {
        get => GetValue(WarningBrushProperty);
        set => SetValue(WarningBrushProperty, value);
    }

    public IBrush MutedBrush
    {
        get => GetValue(MutedBrushProperty);
        set => SetValue(MutedBrushProperty, value);
    }

    /// <summary>Keeps the last probe when the pointer leaves.</summary>
    public bool KeepProbe { get; init; }

    /// <summary>Desired plot width when the available space permits it.</summary>
    public double PreferredWidth { get; init; } = 470;

    /// <summary>Latest geometry in this control's coordinates.</summary>
    public ArcPlotLayout Layout { get; private set; } = ArcPlotLayout.Empty;

    /// <summary>Currently probed target, or null between targets.</summary>
    public ArcPlotTarget? ActiveTarget => _activeIndex >= 0 && _activeIndex < Layout.Targets.Count
        ? Layout.Targets[_activeIndex] : null;

    #endregion

    #region 公共事件定义

    /// <summary>Occurs after the probe's identity or displayed detail changes.</summary>
    public event EventHandler? ProbeChanged;

    /// <summary>Occurs when the current target is clicked or confirmed with the keyboard.</summary>
    public event EventHandler? TargetActivated;

    #endregion

    private Func<Size, ArcPlotLayout>? _layoutSource;
    private Size _layoutSize;
    private int _activeIndex = -1;

    static ArcPlot()
    {
        AffectsRender<ArcPlot>(PrimaryBrushProperty, AlternateBrushProperty, PositiveBrushProperty,
            WarningBrushProperty, MutedBrushProperty, BackgroundProperty, ForegroundProperty, BorderBrushProperty,
            FontFamilyProperty);
    }

    public ArcPlot()
    {
        Focusable = true;
        ClipToBounds = true;
    }

    /// <summary>Sets the data projection to use at the actual arranged size.</summary>
    public void Show(Func<Size, ArcPlotLayout> buildLayout)
    {
        ArgumentNullException.ThrowIfNull(buildLayout);
        _layoutSource = buildLayout;
        Build(Bounds.Size);
    }

    /// <summary>Sets the active probe by its stable data key.</summary>
    public bool Select(string key)
    {
        for (var index = 0; index < Layout.Targets.Count; index++)
        {
            if (Layout.Targets[index].Key == key)
            {
                SetProbe(index);
                return true;
            }
        }
        return false;
    }

    /// <summary>Gets the current brush for a chart role.</summary>
    public IBrush BrushFor(ArcPlotTone tone) => tone switch
    {
        ArcPlotTone.Axis => BorderBrush ?? Brushes.LightGray,
        ArcPlotTone.Text => Foreground ?? Brushes.Black,
        ArcPlotTone.Primary => PrimaryBrush,
        ArcPlotTone.Alternate => AlternateBrush,
        ArcPlotTone.Positive => PositiveBrush,
        ArcPlotTone.Warning => WarningBrush,
        ArcPlotTone.Surface => Background ?? Brushes.White,
        _ => MutedBrush
    };

    protected override Size MeasureOverride(Size availableSize) =>
        new(Math.Min(PreferredWidth, availableSize.Width), 0);

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (finalSize != _layoutSize)
        {
            Build(finalSize);
        }
        return base.ArrangeOverride(finalSize);
    }

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Background ?? Brushes.Transparent, new Rect(Bounds.Size));
        foreach (var mark in Layout.Marks)
        {
            var paint = BrushFor(mark.Tone);
            using var mask = context.PushOpacity(mark.Opacity);
            if (mark.StrokeWidth > 0)
            {
                context.DrawGeometry(null, new Pen(paint, mark.StrokeWidth, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round),
                    mark.Shape);
            }
            else
            {
                context.DrawGeometry(paint, null, mark.Shape);
            }
        }

        foreach (var label in Layout.Labels)
        {
            var text = new FormattedText(label.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(FontFamily), label.FontSize, BrushFor(label.Tone));
            var x = label.Centered ? label.Position.X - text.Width / 2 : label.Position.X;
            context.DrawText(text, new Point(x, label.Position.Y));
        }

        if (ActiveTarget is { } selected)
        {
            var stroke = new Pen(BrushFor(ArcPlotTone.Text), 1.2);
            if (selected.Highlight is { } highlight)
            {
                context.DrawGeometry(null, stroke, highlight);
            }
            context.DrawEllipse(Background ?? Brushes.White, stroke, selected.Anchor, 3.5, 3.5);
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        HitAt(e.GetPosition(this));
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (!KeepProbe)
        {
            SetProbe(-1);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && HitAt(e.GetPosition(this)))
        {
            Focus();
            TargetActivated?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (Layout.Targets.Count == 0)
        {
            return;
        }
        var last = Layout.Targets.Count - 1;
        switch (e.Key)
        {
            case Key.Left or Key.Up:
                SetProbe(Math.Max(0, _activeIndex - 1));
                break;
            case Key.Right or Key.Down:
                SetProbe(Math.Min(last, _activeIndex + 1));
                break;
            case Key.Home:
                SetProbe(0);
                break;
            case Key.End:
                SetProbe(last);
                break;
            case Key.Enter or Key.Space when ActiveTarget is not null:
                TargetActivated?.Invoke(this, EventArgs.Empty);
                break;
            default:
                return;
        }
        e.Handled = true;
    }

    private void Build(Size size)
    {
        _layoutSize = size;
        var previous = ActiveTarget;
        Layout = size.Width > 0 && size.Height > 0 ? _layoutSource?.Invoke(size) ?? ArcPlotLayout.Empty : ArcPlotLayout.Empty;
        _activeIndex = -1;
        if (previous is not null)
        {
            for (var index = 0; index < Layout.Targets.Count; index++)
            {
                if (Layout.Targets[index].Key == previous.Key)
                {
                    _activeIndex = index;
                    break;
                }
            }
        }
        PublishProbe(previous);
    }

    private bool HitAt(Point point)
    {
        for (var index = Layout.Targets.Count - 1; index >= 0; index--)
        {
            if (Layout.Targets[index].Region.FillContains(point))
            {
                SetProbe(index);
                return true;
            }
        }
        if (!KeepProbe)
        {
            SetProbe(-1);
        }
        return false;
    }

    private void SetProbe(int index)
    {
        if (_activeIndex != index)
        {
            var previous = ActiveTarget;
            _activeIndex = index;
            PublishProbe(previous);
        }
    }

    private void PublishProbe(ArcPlotTarget? previous)
    {
        var current = ActiveTarget;
        AutomationProperties.SetHelpText(this, current?.Description);
        if (current?.Key != previous?.Key || current?.Description != previous?.Description)
        {
            ProbeChanged?.Invoke(this, EventArgs.Empty);
        }
        InvalidateVisual();
    }
}
