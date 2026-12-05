using System.Diagnostics;
using AtomUI.Animations;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

internal sealed class ButtonGroupHighlight
{
    private static readonly AttachedProperty<Rect> HighlightBoundsProperty =
        AvaloniaProperty.RegisterAttached<Border, Rect>("HighlightBounds", typeof(ButtonGroupHighlight));

    private Border? _highlight;
    private IDisposable? _highlightSubscription;
    private CancellationTokenSource? _highlightPlayback;
    private Rect _destination;
    private Rect _presented;
    private Rect _previousFrame;
    private long _frameTime;
    private long _previousFrameTime;

    internal Rect Destination => _destination;
    internal bool IsMoving => _highlightPlayback is not null;
    internal bool IsAtDestination => _presented == _destination;

    internal void Attach(Border? highlight)
    {
        Stop();
        _highlight = highlight;
    }

    internal void Move(Rect target, TimeSpan duration, Easing? easing)
    {
        if (_highlight is not { } highlight)
        {
            return;
        }

        var sampled = _presented;
        var deltaSeconds = Stopwatch.GetElapsedTime(_previousFrameTime, _frameTime).TotalSeconds;
        if (duration <= TimeSpan.Zero)
        {
            Snap(target);
            return;
        }

        var playback = _highlightPlayback ??= new CancellationTokenSource();
        var motion = new SegmentMotion(sampled, target, _previousFrame, duration,
            _previousFrameTime != 0 && Stopwatch.GetElapsedTime(_frameTime) < TimeSpan.FromMilliseconds(80)
                ? deltaSeconds
                : 0, easing ?? new LinearEasing());
        _destination = target;
        _highlightSubscription ??= highlight.GetObservable(HighlightBoundsProperty).Subscribe(PresentHighlight);
        var task = motion.PlayAsync(highlight, playback.Token);
        if (task.IsCompletedSuccessfully && task.Result.Outcome == MotionOutcome.NotReady)
        {
            Snap(target);
            return;
        }

        highlight.SetValue(HighlightBoundsProperty, target);
        _ = ObserveHighlightAsync(task);
    }

    internal void Snap(Rect target)
    {
        Stop();
        _destination = target;
        _highlight?.SetCurrentValue(HighlightBoundsProperty, target);
        PresentHighlight(target);
    }

    private void PresentHighlight(Rect rectangle)
    {
        if (_highlight is not { } highlight)
        {
            return;
        }

        if (rectangle != _presented)
        {
            _previousFrame = _presented;
            _previousFrameTime = _frameTime;
            _frameTime = Stopwatch.GetTimestamp();
            _presented = rectangle;
        }
        Place(highlight, rectangle);
    }

    internal void Stop()
    {
        _highlightSubscription?.Dispose();
        _highlightSubscription = null;
        var playback = _highlightPlayback;
        _highlightPlayback = null;
        playback?.Cancel();
        playback?.Dispose();
        _previousFrameTime = _frameTime = 0;
    }

    internal static Rect? BoundsInCanvas(Control control, Visual canvas) =>
        control.TransformToVisual(canvas) is { } transform
            ? new Rect(control.Bounds.Size).TransformToAABB(transform)
            : null;

    internal static void Place(Control control, Rect rectangle)
    {
        Canvas.SetLeft(control, rectangle.X);
        Canvas.SetTop(control, rectangle.Y);
        control.Width = rectangle.Width;
        control.Height = rectangle.Height;
    }

    private static async Task ObserveHighlightAsync(Task<MotionResult> task)
    {
        try
        {
            await task;
        }
        catch (Exception error)
        {
            Avalonia.Logging.Logger.TryGet(Avalonia.Logging.LogEventLevel.Error, Avalonia.Logging.LogArea.Animations)?
                .Log(typeof(ButtonGroupHighlight), "Button group highlight playback failed: {Error}", error);
        }
    }

    private sealed class SegmentMotion(Rect start, Rect target, Rect previous, TimeSpan duration, double deltaSeconds, Easing easing)
        : AbstractMotion(duration, fillMode: FillMode.None)
    {
        protected override void Build(MotionBuilder builder, in MotionContext context) =>
            builder.Property(HighlightBoundsProperty, Interpolate).From(start).To(target);

        private Rect Interpolate(Rect from, Rect to, double progress)
        {
            if (deltaSeconds <= 0)
            {
                var eased = easing.Ease(progress);
                return new Rect(from.Position + (to.Position - from.Position) * eased,
                    from.Size + (to.Size - from.Size) * eased);
            }

            const double damping = 4;
            var remaining = 1 - progress;
            var decay = Math.Exp(-damping * progress) * remaining * remaining;
            double Settle(double first, double last, double preceding)
            {
                var speed = (first - preceding) / deltaSeconds;
                var offset = first - last;
                return last + (offset + (speed * duration.TotalSeconds + (damping + 2) * offset) * progress) * decay;
            }
            return new Rect(Settle(from.X, to.X, previous.X), Settle(from.Y, to.Y, previous.Y),
                Math.Max(0, Settle(from.Width, to.Width, previous.Width)),
                Math.Max(0, Settle(from.Height, to.Height, previous.Height)));
        }
    }
}
