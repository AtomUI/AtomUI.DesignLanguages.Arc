using System.Diagnostics;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>Selects the Arc reveal shown over a committed appearance change.</summary>
public enum ArcThemeRevealKind
{
    Reveal,
    Eclipse,
    Split,
    Rise
}

/// <summary>Reveals a newly applied theme below a single snapshot of the previous surface.</summary>
public sealed class ArcThemeReveal : IDisposable
{
    private static readonly Avalonia.Animation.Easings.Easing RevealEasing = ArcMotionPresets.CreateInOutEasing();
    private readonly Control _surface;
    private readonly Image _overlay;
    private readonly DispatcherTimer _timer;
    private readonly IDisposable _modeChanges;
    private readonly IDisposable _boundsChanges;
    private CancellationTokenSource? _request;
    private TaskCompletionSource? _finished;
    private RenderTargetBitmap? _snapshot;
    private ArcThemeRevealKind _kind;
    private ThemeAppearance _appearance;
    private Size _size;
    private Point _origin;
    private long _started;
    private bool _disposed;

    /// <summary>Uses an empty image layered above the surface in the same layout slot.</summary>
    public ArcThemeReveal(Control surface, Image overlay)
    {
        ArgumentNullException.ThrowIfNull(surface);
        ArgumentNullException.ThrowIfNull(overlay);
        _surface = surface;
        _overlay = overlay;
        overlay.IsHitTestVisible = false;
        overlay.Focusable = false;
        overlay.Stretch = Stretch.Fill;
        AutomationProperties.SetAccessibilityView(overlay, AccessibilityView.Raw);
        overlay.IsVisible = false;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += Advance;
        _modeChanges = surface.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => UpdateMotionPolicy());
        _boundsChanges = surface.GetObservable(Visual.BoundsProperty).Subscribe(bounds =>
        {
            if (_snapshot is not null && bounds.Size != _size)
            {
                ClearSnapshot();
            }
        });
        surface.ResourcesChanged += SurfaceResourcesChanged;
        surface.DetachedFromVisualTree += SurfaceDetached;
    }

    /// <summary>Applies the supplied theme request once and reveals it if the theme manager commits it.</summary>
    public async Task<ThemeTransitionResult> PlayAsync(ArcThemeRevealKind kind, ThemeAppearance appearance,
        Control trigger, Func<CancellationToken, Task<ThemeTransitionResult>> commit, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(trigger);
        ArgumentNullException.ThrowIfNull(commit);
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }
        cancellationToken.ThrowIfCancellationRequested();
        Cancel();

        using var request = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _request = request;
        try
        {
            if (AllowsMotion() && TopLevel.GetTopLevel(_surface) is { } top &&
                _surface.Bounds.Width > 0 && _surface.Bounds.Height > 0)
            {
                _kind = kind;
                _appearance = appearance;
                _size = _surface.Bounds.Size;
                var center = new Point(trigger.Bounds.Width / 2, trigger.Bounds.Height / 2);
                _origin = trigger.TranslatePoint(center, _surface) ?? new Point(_size.Width / 2, _size.Height / 2);
                Capture(top.RenderScaling);
            }
            var result = await commit(request.Token);
            if (ReferenceEquals(_request, request) && result.Status == ThemeTransitionStatus.Committed &&
                _snapshot is not null)
            {
                var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                _finished = finished;
                _started = Stopwatch.GetTimestamp();
                _timer.Start();
                await finished.Task.WaitAsync(request.Token);
            }
            return result;
        }
        finally
        {
            if (ReferenceEquals(_request, request))
            {
                _request = null;
                ClearSnapshot();
            }
        }
    }

    /// <summary>Removes the current snapshot and cancels the outstanding request, if any.</summary>
    public void Cancel()
    {
        var request = _request;
        _request = null;
        try
        {
            request?.Cancel();
        }
        finally
        {
            ClearSnapshot();
        }
    }

    private void Capture(double scale)
    {
        RenderTargetBitmap? bitmap = null;
        try
        {
            var pixels = new PixelSize((int)Math.Ceiling(_size.Width * scale), (int)Math.Ceiling(_size.Height * scale));
            bitmap = new RenderTargetBitmap(pixels, new Vector(96 * scale, 96 * scale));
            bitmap.Render(_surface);
        }
        catch (Exception exception) when (exception is InvalidOperationException or NotSupportedException)
        {
            bitmap?.Dispose();
            Logger.TryGet(LogEventLevel.Warning, LogArea.Animations)?
                .Log(this, "Arc theme snapshot unavailable: {Error}", exception);
            return;
        }
        _snapshot = bitmap;
        _overlay.Clip = null;
        _overlay.Source = _snapshot;
        _overlay.IsVisible = true;
    }

    private void Advance(object? sender, EventArgs args)
    {
        var fraction = Stopwatch.GetElapsedTime(_started) / ArcMotionPresets.Considered;
        if (fraction >= 1)
        {
            ClearSnapshot();
            return;
        }
        var progress = RevealEasing.Ease(fraction);
        var viewport = new RectangleGeometry(new Rect(_size));
        var reveal = _kind switch
        {
            ArcThemeRevealKind.Split => new RectangleGeometry(
                new Rect(_size.Width * (1 - progress) / 2, 0, _size.Width * progress, _size.Height)),
            ArcThemeRevealKind.Rise => new RectangleGeometry(
                new Rect(0, _size.Height * (1 - progress), _size.Width, _size.Height * progress)),
            ArcThemeRevealKind.Eclipse => Eclipse(progress),
            _ => Circle(_origin, RadiusFrom(_origin) * progress)
        };
        _overlay.Clip = new CombinedGeometry(GeometryCombineMode.Exclude, viewport, reveal);
    }

    private Geometry Eclipse(double progress)
    {
        var center = new Point(_size.Width / 2, _size.Height / 2);
        var extent = RadiusFrom(center);
        var disc = Circle(center, extent * progress);
        var direction = _appearance == ThemeAppearance.Dark ? 1 : -1;
        var shadowCenter = new Point(center.X + direction * extent * (progress - .15), center.Y + extent * .1);
        var shadow = Circle(shadowCenter, extent * .5 * Math.Sin(Math.PI * progress));
        return new CombinedGeometry(GeometryCombineMode.Exclude, disc, shadow);
    }

    private double RadiusFrom(Point position)
    {
        var x = Math.Max(Math.Abs(position.X), Math.Abs(_size.Width - position.X));
        var y = Math.Max(Math.Abs(position.Y), Math.Abs(_size.Height - position.Y));
        return Math.Sqrt(x * x + y * y);
    }

    private static Geometry Circle(Point center, double radius) =>
        new EllipseGeometry(new Rect(center.X - radius, center.Y - radius, 2 * radius, 2 * radius));

    private bool AllowsMotion()
    {
        var enabled = !_surface.TryFindResource(SharedTokenKind.EnableMotion, _surface.ActualThemeVariant, out var value)
                      || value is not false;
        return _surface.IsAttachedToVisualTree() && ArcMotion.ResolveMode(_surface, enabled) == ArcMotionMode.Standard;
    }

    private void UpdateMotionPolicy()
    {
        if (!AllowsMotion())
        {
            ClearSnapshot();
        }
    }

    private void SurfaceResourcesChanged(object? sender, ResourcesChangedEventArgs args) => UpdateMotionPolicy();

    private void SurfaceDetached(object? sender, VisualTreeAttachmentEventArgs args) => Cancel();

    private void ClearSnapshot()
    {
        _timer.Stop();
        _overlay.IsVisible = false;
        _overlay.Source = null;
        _overlay.Clip = null;
        _snapshot?.Dispose();
        _snapshot = null;
        _finished?.TrySetResult();
        _finished = null;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        Cancel();
        _modeChanges.Dispose();
        _boundsChanges.Dispose();
        _surface.ResourcesChanged -= SurfaceResourcesChanged;
        _surface.DetachedFromVisualTree -= SurfaceDetached;
        _timer.Tick -= Advance;
    }
}
