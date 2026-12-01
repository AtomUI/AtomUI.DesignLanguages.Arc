using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Reveals the action surfaces beneath one row after a horizontal pointer gesture.</summary>
public sealed class ArcSwipeRow : IDisposable
{
    private const double Slop = 8;

    private readonly Control _row;
    private readonly TranslateTransform _translation = new();
    private readonly Transitions _settle = [new DoubleTransition
    {
        Property = TranslateTransform.XProperty,
        Duration = ArcMotionPresets.SmoothVisualDuration,
        Easing = ArcMotionPresets.CssSpring
    }];
    private readonly double _leadingWidth;
    private readonly double _trailingWidth;
    private readonly Action<bool>? _opening;
    private readonly IDisposable _motionChanges;
    private IPointer? _pressed;
    private Point _start;
    private double _offsetAtLock;
    private double _resting;
    private bool _captured;

    /// <summary>Moves the supplied content over the leading and trailing actions in the same clipped row.</summary>
    public ArcSwipeRow(Control row, Control content, double leadingWidth, double trailingWidth, Action<bool>? opening = null)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(content);
        if (!double.IsFinite(leadingWidth) || leadingWidth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(leadingWidth));
        }
        if (!double.IsFinite(trailingWidth) || trailingWidth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(trailingWidth));
        }
        _row = row;
        _leadingWidth = leadingWidth;
        _trailingWidth = trailingWidth;
        _opening = opening;
        content.RenderTransform = _translation;
        row.AddHandler(InputElement.PointerPressedEvent, Press, RoutingStrategies.Tunnel);
        row.AddHandler(InputElement.PointerMovedEvent, Move, RoutingStrategies.Tunnel, handledEventsToo: true);
        row.AddHandler(InputElement.PointerReleasedEvent, Release, RoutingStrategies.Tunnel, handledEventsToo: true);
        row.AddHandler(InputElement.KeyDownEvent, KeyDown, RoutingStrategies.Tunnel);
        row.PointerCaptureLost += LoseCapture;
        row.DetachedFromVisualTree += Detach;
        _motionChanges = row.GetObservable(ArcMotion.ModeProperty).Subscribe(_ =>
        {
            if (ArcMotion.GetMode(row) != ArcMotionMode.Standard)
            {
                _translation.Transitions = null;
            }
        });
    }

    /// <summary>The content's horizontal presentation offset in device independent pixels.</summary>
    public double Offset => _translation.X;

    /// <summary>Closes the actions and releases any captured pointer.</summary>
    public void Close()
    {
        StopTracking();
        Settle(0);
    }

    private void Press(object? sender, PointerPressedEventArgs args)
    {
        if (_pressed is not null || !args.GetCurrentPoint(_row).Properties.IsLeftButtonPressed ||
            args.Source is Visual visual && visual.GetVisualAncestors().Prepend(visual).Any(item => item is Button))
        {
            return;
        }

        _pressed = args.Pointer;
        _start = args.GetPosition(_row);
    }

    private void Move(object? sender, PointerEventArgs args)
    {
        if (!ReferenceEquals(_pressed, args.Pointer))
        {
            return;
        }
        var point = args.GetPosition(_row);
        var movement = point - _start;
        if (!_captured)
        {
            if (Math.Max(Math.Abs(movement.X), Math.Abs(movement.Y)) < Slop)
            {
                return;
            }
            if (Math.Abs(movement.Y) >= Math.Abs(movement.X))
            {
                StopTracking();
                return;
            }

            _offsetAtLock = Offset;
            _translation.Transitions = null;
            _captured = true;
            args.Pointer.Capture(_row);
            _start = point;
            _opening?.Invoke(movement.X > 0);
            movement = default;
        }
        _translation.X = Math.Clamp(_offsetAtLock + movement.X, -_trailingWidth, _leadingWidth);
        args.Handled = true;
    }

    private void Release(object? sender, PointerReleasedEventArgs args)
    {
        if (!ReferenceEquals(_pressed, args.Pointer))
        {
            return;
        }
        var captured = _captured;
        StopTracking();
        if (captured)
        {
            args.Handled = true;
            var offset = Offset;
            Settle(offset > _leadingWidth / 2 ? _leadingWidth :
                offset < -_trailingWidth / 2 ? -_trailingWidth : 0);
        }
        else if (_resting != 0)
        {
            Settle(0);
        }
    }

    private void KeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Key == Key.Escape && (_captured || _resting != 0))
        {
            args.Handled = true;
            Close();
        }
    }

    private void LoseCapture(object? sender, PointerCaptureLostEventArgs args)
    {
        if (_captured && ReferenceEquals(args.Pointer, _pressed))
        {
            StopTracking();
            Settle(_resting);
        }
    }

    private void StopTracking()
    {
        var pointer = _pressed;
        _pressed = null;
        _captured = false;
        if (pointer is not null && pointer.Captured == _row)
        {
            pointer.Capture(null);
        }
    }

    private void Settle(double target)
    {
        _resting = target;
        var enabled = !_row.TryFindResource(SharedTokenKind.EnableMotion, _row.ActualThemeVariant, out var value)
                      || value is not false;
        _translation.Transitions = _row.IsAttachedToVisualTree() &&
                                   ArcMotion.ResolveMode(_row, enabled) == ArcMotionMode.Standard ? _settle : null;
        _translation.X = target;
    }

    private void Detach(object? sender, VisualTreeAttachmentEventArgs args) => Close();

    public void Dispose()
    {
        StopTracking();
        _translation.Transitions = null;
        _translation.X = 0;
        _motionChanges.Dispose();
        _row.RemoveHandler(InputElement.PointerPressedEvent, Press);
        _row.RemoveHandler(InputElement.PointerMovedEvent, Move);
        _row.RemoveHandler(InputElement.PointerReleasedEvent, Release);
        _row.RemoveHandler(InputElement.KeyDownEvent, KeyDown);
        _row.PointerCaptureLost -= LoseCapture;
        _row.DetachedFromVisualTree -= Detach;
    }
}
