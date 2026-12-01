using System.Diagnostics;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Logging;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Moves one decorative highlight between the current items of an Arc command group.</summary>
public sealed class ArcButtonGroupHighlight : IDisposable
{
    private static readonly AttachedProperty<Rect> BoundsProperty =
        AvaloniaProperty.RegisterAttached<ArcButtonGroupHighlight, Border, Rect>("Bounds");

    private readonly Canvas _overlay;
    private readonly Border _highlight;
    private readonly IDisposable _boundsBinding;
    private readonly IDisposable _modeBinding;
    private CancellationTokenSource? _playback;
    private Rect _destination;
    private Rect _presented;
    private Rect _previousFrame;
    private long _frameTime;
    private long _previousFrameTime;
    private bool _disposed;

    /// <summary>Creates a highlight using the caller's border and the coordinate space of the group overlay.</summary>
    public ArcButtonGroupHighlight(Canvas overlay, Border highlight)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(highlight);
        _overlay = overlay;
        _highlight = highlight;
        _overlay.IsHitTestVisible = false;
        _highlight.IsVisible = false;
        _highlight.IsHitTestVisible = false;
        _highlight.Focusable = false;
        _overlay.Children.Add(_highlight);
        _boundsBinding = _highlight.GetObservable(BoundsProperty).Subscribe(bounds =>
        {
            if (_playback is not null)
            {
                ShowBounds(bounds);
            }
        });
        _modeBinding = _overlay.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => UpdatePosition());
        _overlay.LayoutUpdated += HandleLayoutUpdated;
        _overlay.DetachedFromVisualTree += HandleDetached;
    }

    /// <summary>The current item, or null after the pointer or focus leaves the group.</summary>
    public Control? ActiveItem { get; private set; }

    /// <summary>The current presentation rectangle in overlay coordinates.</summary>
    public Rect PresentedBounds => _presented;

    /// <summary>Moves to the supplied item, or clears the highlight when the group is inactive.</summary>
    public void SetTarget(Control? target)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ActiveItem = target;
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (ActiveItem is not { } item ||
            item.TransformToVisual(_overlay) is not { } transform ||
            item.Bounds.Width <= 0 || item.Bounds.Height <= 0)
        {
            StopPlayback();
            _highlight.IsVisible = false;
            return;
        }

        var next = new Rect(item.Bounds.Size).TransformToAABB(transform);
        if (!_highlight.IsVisible || !AllowsMovement())
        {
            if (!_highlight.IsVisible || _playback is not null || next != _destination)
            {
                Snap(next);
            }
        }
        else if (next != _destination)
        {
            MoveTo(next);
        }
        _highlight.IsVisible = true;
    }

    private void MoveTo(Rect bounds)
    {
        var velocity = _presented != _destination &&
                       _previousFrameTime != 0 &&
                       Stopwatch.GetElapsedTime(_frameTime) < TimeSpan.FromMilliseconds(80)
            ? RectVelocity.Measure(_previousFrame, _presented,
                Stopwatch.GetElapsedTime(_previousFrameTime, _frameTime).TotalSeconds)
            : default;
        _destination = bounds;
        _playback ??= new CancellationTokenSource();

        // Start with the presented value before writing the new unanimated destination.
        var task = new HighlightMotion(_presented, bounds, velocity).PlayAsync(_highlight, _playback.Token);
        if (task.IsCompletedSuccessfully && task.Result.Outcome == MotionOutcome.NotReady)
        {
            Snap(bounds);
            return;
        }

        _highlight.SetValue(BoundsProperty, bounds);
        _ = ObservePlaybackAsync(task);
    }

    private void Snap(Rect bounds)
    {
        StopPlayback();
        _frameTime = 0;
        _destination = bounds;
        _highlight.SetValue(BoundsProperty, bounds);
        ShowBounds(bounds);
    }

    private void StopPlayback()
    {
        var playback = _playback;
        _playback = null;
        playback?.Cancel();
        playback?.Dispose();
        _previousFrameTime = 0;
    }

    private async Task ObservePlaybackAsync(Task<MotionResult> task)
    {
        try
        {
            await task;
        }
        catch (Exception error)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Animations)?
                .Log(this, "Arc command highlight playback failed: {Error}", error);
        }
    }

    private bool AllowsMovement()
    {
        var enabled = !_overlay.TryFindResource(SharedTokenKind.EnableMotion, _overlay.ActualThemeVariant, out var value) ||
                      value is not false;
        return ArcMotion.ResolveMode(_overlay, enabled) == ArcMotionMode.Standard;
    }

    private void ShowBounds(Rect bounds)
    {
        if (bounds != _presented)
        {
            _previousFrame = _presented;
            _previousFrameTime = _frameTime;
            _frameTime = Stopwatch.GetTimestamp();
            _presented = bounds;
        }
        Canvas.SetLeft(_highlight, bounds.X);
        Canvas.SetTop(_highlight, bounds.Y);
        _highlight.Width = bounds.Width;
        _highlight.Height = bounds.Height;
    }

    private void HandleLayoutUpdated(object? sender, EventArgs e) => UpdatePosition();

    private void HandleDetached(object? sender, VisualTreeAttachmentEventArgs e) => Dispose();

    /// <summary>Stops the transition and releases the overlay's group and visual subscriptions.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        ActiveItem = null;
        _overlay.LayoutUpdated -= HandleLayoutUpdated;
        _overlay.DetachedFromVisualTree -= HandleDetached;
        _modeBinding.Dispose();
        _boundsBinding.Dispose();
        StopPlayback();
        _overlay.Children.Remove(_highlight);
    }

    private readonly record struct RectVelocity(double X, double Y, double Width, double Height)
    {
        internal static RectVelocity Measure(Rect previous, Rect current, double seconds) =>
            seconds <= 0 ? default : new RectVelocity(
                (current.X - previous.X) / seconds, (current.Y - previous.Y) / seconds,
                (current.Width - previous.Width) / seconds, (current.Height - previous.Height) / seconds);
    }

    private sealed class HighlightMotion(Rect start, Rect end, RectVelocity velocity)
        : AbstractMotion(ArcMotionPresets.MorphVisualDuration, fillMode: FillMode.None)
    {
        protected override void Build(MotionBuilder builder, in MotionContext context) =>
            builder.Property(BoundsProperty, Interpolate).From(start).To(end);

        private Rect Interpolate(Rect from, Rect to, double progress)
        {
            if (velocity == default)
            {
                var eased = ArcMotionPresets.CssSpring.Ease(progress);
                return new Rect(from.Position + (to.Position - from.Position) * eased,
                    from.Size + (to.Size - from.Size) * eased);
            }

            // A damped segment keeps the incoming derivative and lands exactly at rest at the finite end.
            const double damping = 4;
            var remaining = 1 - progress;
            var decay = Math.Exp(-damping * progress) * remaining * remaining;
            var seconds = ArcMotionPresets.MorphVisualDuration.TotalSeconds;
            double Settle(double first, double last, double speed)
            {
                var offset = first - last;
                return last + (offset + (speed * seconds + (damping + 2) * offset) * progress) * decay;
            }

            return new Rect(Settle(from.X, to.X, velocity.X), Settle(from.Y, to.Y, velocity.Y),
                Math.Max(0, Settle(from.Width, to.Width, velocity.Width)),
                Math.Max(0, Settle(from.Height, to.Height, velocity.Height)));
        }
    }
}
