using System.Diagnostics;
using System.Globalization;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ArcDesktopExamples;

/// <summary>Presentation used by a motion text sample.</summary>
public enum ArcMotionTextEffect
{
    Reveal,
    Morph,
    Shimmer
}

/// <summary>Texts shaped by Avalonia with a shared viewport-aware motion lifecycle.</summary>
public sealed class ArcMotionText : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<IBrush?> HighlightBrushProperty =
        AvaloniaProperty.Register<ArcMotionText, IBrush?>(nameof(HighlightBrush));

    /// <summary>Motion to play for the current text.</summary>
    public ArcMotionTextEffect MotionEffect { get; init; }

    /// <summary>Reveals the target after its first visible entry on each attachment.</summary>
    public bool RevealOnEntry { get; init; }

    /// <summary>Current target text, including while previous pixels are still leaving.</summary>
    public string DisplayText { get; private set; } = string.Empty;

    /// <summary>Alternate paint used by the centre of the shimmer band.</summary>
    public IBrush? HighlightBrush
    {
        get => GetValue(HighlightBrushProperty);
        set => SetValue(HighlightBrushProperty, value);
    }

    /// <summary>Whether the visual is currently advancing its effect.</summary>
    public bool IsPlaying => _timer.IsEnabled;

    #endregion

    internal int RevealStarts { get; private set; }

    internal int FrameCount { get; private set; }

    internal int Segments => _segments.Length;

    internal int Lines => _layout?.TextLines.Count ?? 0;

    private const double VerticalInset = 5;
    private static readonly TimeSpan s_segmentDuration = ArcMotionPresets.Standard;
    private static readonly TimeSpan s_morphDuration = ArcMotionPresets.MorphVisualDuration;
    private static readonly Avalonia.Animation.Easings.Easing s_enter = ArcMotionPresets.CreateEnterEasing();
    private static readonly Avalonia.Animation.Easings.Easing s_morph = ArcMotionPresets.CreateStandardEasing();

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private readonly LinearGradientBrush _gradient = new();
    private readonly GradientStop _low = new();
    private readonly GradientStop _highlight = new() { Offset = .5 };
    private readonly GradientStop _high = new() { Offset = 1 };
    private Rect[][] _segments = [];
    private LayoutKey? _lastLayout;
    private TextLayout? _layout;
    private TextLayout? _outgoing;
    private TextLayout? _shimmer;
    private string? _outgoingText;
    private double _outgoingWidth;
    private long _startedAt;
    private bool _insideViewport;
    private bool _entered;
    private bool _shimmering;

    static ArcMotionText()
    {
        AffectsRender<ArcMotionText>(HighlightBrushProperty, ForegroundProperty, FontFamilyProperty, FontWeightProperty,
            FontSizeProperty, FontStyleProperty);
        AffectsMeasure<ArcMotionText>(FontFamilyProperty, FontWeightProperty, FontSizeProperty, FontStyleProperty);
    }

    public ArcMotionText()
    {
        ClipToBounds = true;
        _gradient.GradientStops.Add(_low);
        _gradient.GradientStops.Add(_highlight);
        _gradient.GradientStops.Add(_high);
        EffectiveViewportChanged += ObserveViewport;
        _timer.Tick += (_, _) => Tick();
        this.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            if (mode != ArcMotionMode.Standard)
            {
                Finish();
            }
            else
            {
                ObserveVisibility();
            }
        });
    }

    /// <summary>Commits the supplied text and updates the effect for a live surface.</summary>
    public void Show(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (DisplayText == text)
        {
            return;
        }
        if (MotionEffect == ArcMotionTextEffect.Morph && CanAnimate && DisplayText.Length > 0)
        {
            _outgoingText = IsPlaying && Elapsed() < s_morphDuration / 2 && _outgoingText is not null
                ? _outgoingText : DisplayText;
            _outgoingWidth = Bounds.Width;
            Start();
        }
        DisplayText = text;
        AutomationProperties.SetName(this, text);
        InvalidateMeasure();
        InvalidateVisual();
        if (MotionEffect == ArcMotionTextEffect.Reveal && _entered)
        {
            Replay();
        }
    }

    /// <summary>Restarts the segmented reveal when the surface is visible.</summary>
    public void Replay()
    {
        if (MotionEffect != ArcMotionTextEffect.Reveal)
        {
            return;
        }
        if (CanAnimate)
        {
            _entered = true;
            RevealStarts++;
            Start();
        }
        else
        {
            Finish();
        }
        InvalidateVisual();
    }

    /// <summary>Enables or stops shimmer without changing the text.</summary>
    public void SetShimmering(bool enabled)
    {
        if (_shimmering == enabled)
        {
            return;
        }

        _shimmering = enabled;
        if (MotionEffect == ArcMotionTextEffect.Shimmer)
        {
            ObserveVisibility();
        }
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new MotionTextPeer(this);

    protected override Size MeasureOverride(Size availableSize)
    {
        var target = EnsureLayout(double.IsFinite(availableSize.Width) ? Math.Max(0, availableSize.Width) : double.PositiveInfinity);
        var width = target.Width;
        var height = target.Height;
        if (MotionEffect == ArcMotionTextEffect.Morph && IsPlaying && _outgoing is { } outgoing)
        {
            var progress = MorphProgress();
            width = _outgoingWidth + (width - _outgoingWidth) * progress;
            height = Math.Max(height, outgoing.Height);
        }
        return new Size(Math.Ceiling(width), Math.Ceiling(height + VerticalInset * 2));
    }

    public override void Render(DrawingContext context)
    {
        var target = EnsureLayout(_lastLayout?.Width ?? Bounds.Width);
        if (MotionEffect == ArcMotionTextEffect.Reveal && RevealOnEntry && !_entered && ArcMotion.GetMode(this) == ArcMotionMode.Standard)
        {
            return;
        }

        if (!IsPlaying)
        {
            target.Draw(context, new Point(0, VerticalInset));
            return;
        }

        switch (MotionEffect)
        {
            case ArcMotionTextEffect.Reveal:
                RenderReveal(context, target);
                break;
            case ArcMotionTextEffect.Morph:
                var progress = MorphProgress();
                if (_outgoing is { } outgoing)
                {
                    DrawLayer(context, outgoing, 1 - progress, -VerticalInset * progress);
                }
                DrawLayer(context, target, progress, VerticalInset * (1 - progress));
                break;
            case ArcMotionTextEffect.Shimmer:
                var phase = -.26 + 1.52 * (Elapsed().TotalSeconds % 1.8 / 1.8);
                _gradient.StartPoint = new RelativePoint(phase - .25, .5, RelativeUnit.Relative);
                _gradient.EndPoint = new RelativePoint(phase + .25, .5, RelativeUnit.Relative);
                (_shimmer ?? target).Draw(context, new Point(0, VerticalInset));
                break;
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _insideViewport = false;
        _entered = false;
        Finish();
        ClearLayouts();
        base.OnDetachedFromVisualTree(e);
    }

    private bool CanAnimate => _insideViewport && IsEffectivelyVisible && this.IsAttachedToVisualTree() &&
                               ArcMotion.GetMode(this) == ArcMotionMode.Standard;

    private void ObserveViewport(object? sender, EffectiveViewportChangedEventArgs args)
    {
        var effective = args.EffectiveViewport.Intersect(new Rect(Bounds.Size));
        _insideViewport = Bounds.Width > 0 && effective.Width > 0 && Bounds.Height > 0 &&
                          effective.Height >= Bounds.Height * .55;
        ObserveVisibility();
    }

    private void ObserveVisibility()
    {
        if (!CanAnimate)
        {
            Finish();
            return;
        }
        if (RevealOnEntry && !_entered && MotionEffect == ArcMotionTextEffect.Reveal)
        {
            Replay();
        }
        if (MotionEffect == ArcMotionTextEffect.Shimmer)
        {
            if (_shimmering && !IsPlaying)
            {
                Start();
            }
            else if (!_shimmering)
            {
                Finish();
            }
        }
    }

    private void Start()
    {
        _startedAt = Stopwatch.GetTimestamp();
        _timer.Start();
        InvalidateVisual();
    }

    private void Tick()
    {
        if (!CanAnimate ||
            (MotionEffect == ArcMotionTextEffect.Morph && Elapsed() >= s_morphDuration) ||
            (MotionEffect == ArcMotionTextEffect.Reveal && Elapsed() >= s_segmentDuration + SegmentDelay(_segments.Length - 1)))
        {
            Finish();
            return;
        }
        FrameCount++;
        if (MotionEffect == ArcMotionTextEffect.Morph)
        {
            InvalidateMeasure();
        }
        InvalidateVisual();
    }

    private void Finish()
    {
        var wasPlaying = IsPlaying;
        _timer.Stop();
        if (_outgoingText is not null)
        {
            _outgoingText = null;
            _outgoing?.Dispose();
            _outgoing = null;
        }
        if (wasPlaying)
        {
            InvalidateMeasure();
            InvalidateVisual();
        }
    }

    private TimeSpan Elapsed() => Stopwatch.GetElapsedTime(_startedAt);

    private double MorphProgress() => s_morph.Ease(Math.Clamp(Elapsed().TotalMilliseconds / s_morphDuration.TotalMilliseconds, 0, 1));

    private TextLayout EnsureLayout(double width)
    {
        var foreground = Foreground ?? Brushes.Black;
        var key = new LayoutKey(DisplayText, _outgoingText, width, new Typeface(FontFamily, FontStyle, FontWeight), FontSize,
            foreground, HighlightBrush);
        if (key == _lastLayout)
        {
            return _layout!;
        }

        ClearLayouts();
        _lastLayout = key;
        _layout = Shape(DisplayText, foreground);
        if (_outgoingText is { } prior)
        {
            _outgoing = Shape(prior, foreground);
        }
        if (MotionEffect == ArcMotionTextEffect.Shimmer)
        {
            var current = (foreground as ISolidColorBrush)?.Color ?? Colors.Black;
            _low.Color = current;
            _high.Color = current;
            _highlight.Color = (HighlightBrush as ISolidColorBrush)?.Color ?? current;
            _shimmer = Shape(DisplayText, _gradient);
        }
        if (MotionEffect == ArcMotionTextEffect.Reveal)
        {
            _segments = WordRanges(DisplayText).Select(range => _layout.HitTestTextRange(range.Start, range.Length).ToArray())
                .Where(rectangles => rectangles.Length > 0).ToArray();
        }
        return _layout;

        TextLayout Shape(string text, IBrush paint) => new(text, key.Typeface, key.Size, paint,
            textWrapping: TextWrapping.Wrap, maxWidth: width);
    }

    private void ClearLayouts()
    {
        _layout?.Dispose();
        _outgoing?.Dispose();
        _shimmer?.Dispose();
        _layout = null;
        _outgoing = null;
        _shimmer = null;
        _lastLayout = null;
    }

    private void RenderReveal(DrawingContext context, TextLayout layout)
    {
        var elapsed = Elapsed();
        for (var index = 0; index < _segments.Length; index++)
        {
            var progress = s_enter.Ease(Math.Clamp((elapsed - SegmentDelay(index)).TotalMilliseconds / s_segmentDuration.TotalMilliseconds, 0, 1));
            if (progress <= 0)
            {
                continue;
            }
            foreach (var segment in _segments[index])
            {
                using var clip = context.PushClip(new Rect(segment.X, segment.Y, segment.Width, segment.Height + VerticalInset));
                DrawLayer(context, layout, progress, VerticalInset * (1 - progress));
            }
        }
    }

    private static TimeSpan SegmentDelay(int index) => TimeSpan.FromMilliseconds(Math.Clamp(index * 42, 0, 295));

    private static void DrawLayer(DrawingContext context, TextLayout text, double opacity, double shift)
    {
        using var alpha = context.PushOpacity(opacity);
        text.Draw(context, new Point(0, VerticalInset + shift));
    }

    private static IEnumerable<(int Start, int Length)> WordRanges(string text)
    {
        var iterator = StringInfo.GetTextElementEnumerator(text);
        var word = -1;
        while (iterator.MoveNext())
        {
            var index = iterator.ElementIndex;
            var item = iterator.GetTextElement();
            var whitespace = char.IsWhiteSpace(item[0]);
            var isCjk = item[0] is >= '\u2e80' and <= '\u9fff' or >= '\uf900' and <= '\ufaff';
            if (!whitespace && !isCjk)
            {
                if (word < 0)
                {
                    word = index;
                }
                continue;
            }
            if (word >= 0)
            {
                yield return (word, index - word);
                word = -1;
            }
            if (isCjk)
            {
                yield return (index, item.Length);
            }
        }
        if (word >= 0)
        {
            yield return (word, text.Length - word);
        }
    }

    private sealed record LayoutKey(string Text, string? Outgoing, double Width, Typeface Typeface, double Size,
        IBrush Foreground, IBrush? Highlight);

    private sealed class MotionTextPeer(ArcMotionText owner) : ControlAutomationPeer(owner)
    {
        protected override string GetNameCore() => owner.DisplayText;

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;
    }
}
