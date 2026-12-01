using System.Diagnostics;
using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Confirms a standard button after a continuous pointer or keyboard hold.</summary>
public sealed class ArcButtonHold : IDisposable
{
    private readonly Button _button;
    private readonly TimeSpan _duration;
    private readonly Action _confirm;
    private readonly Action<double> _progress;
    private readonly Func<bool>? _canBegin;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private IPointer? _pointer;
    private Key _key;
    private long _started;

    public ArcButtonHold(Button button, TimeSpan duration, Action<double> progress, Action confirm, Func<bool>? canBegin = null)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(progress);
        ArgumentNullException.ThrowIfNull(confirm);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
        _button = button;
        _duration = duration;
        _progress = progress;
        _confirm = confirm;
        _canBegin = canBegin;
        _timer.Tick += Advance;
        _button.AddHandler(InputElement.PointerPressedEvent, PressPointer, RoutingStrategies.Tunnel);
        _button.AddHandler(InputElement.PointerMovedEvent, MovePointer, RoutingStrategies.Tunnel, handledEventsToo: true);
        _button.AddHandler(InputElement.PointerReleasedEvent, ReleasePointer, RoutingStrategies.Tunnel, handledEventsToo: true);
        _button.AddHandler(InputElement.KeyDownEvent, PressKey, RoutingStrategies.Tunnel);
        _button.AddHandler(InputElement.KeyUpEvent, ReleaseKey, RoutingStrategies.Tunnel, handledEventsToo: true);
        _button.PointerCaptureLost += LoseCapture;
        _button.LostFocus += LoseFocus;
        _button.DetachedFromVisualTree += Detach;
    }

    /// <summary>Stays true after a completed hold until the caller resets the gesture.</summary>
    public bool IsConfirmed { get; private set; }

    /// <summary>Clears the confirmation and rewinds the progress.</summary>
    public void Reset()
    {
        IsConfirmed = false;
        Stop();
        _progress(0);
    }

    /// <summary>Cancels an incomplete hold and restores its unconfirmed progress.</summary>
    public void Cancel()
    {
        if (!IsHolding)
        {
            return;
        }
        Stop();
        _progress(0);
    }

    private bool IsHolding => _pointer is not null || _key != Key.None;

    private bool HandlesInput() => _canBegin?.Invoke() != false;

    private bool CanStart() => !IsConfirmed && !IsHolding && _button.IsEffectivelyEnabled;

    private void PressPointer(object? sender, PointerPressedEventArgs args)
    {
        if (!HandlesInput() || !args.GetCurrentPoint(_button).Properties.IsLeftButtonPressed)
        {
            return;
        }
        args.Handled = true;
        if (CanStart())
        {
            _button.Focus();
            _pointer = args.Pointer;
            _pointer.Capture(_button);
            Begin();
        }
    }

    private void MovePointer(object? sender, PointerEventArgs args)
    {
        if (ReferenceEquals(args.Pointer, _pointer) &&
            !new Rect(_button.Bounds.Size).Inflate(24).Contains(args.GetPosition(_button)))
        {
            Cancel();
        }
    }

    private void ReleasePointer(object? sender, PointerReleasedEventArgs args)
    {
        if (ReferenceEquals(args.Pointer, _pointer))
        {
            args.Handled = true;
            Cancel();
        }
    }

    private void PressKey(object? sender, KeyEventArgs args)
    {
        if (!HandlesInput() || args.Key is not (Key.Enter or Key.Space))
        {
            return;
        }
        args.Handled = true;
        if (CanStart())
        {
            _key = args.Key;
            Begin();
        }
    }

    private void ReleaseKey(object? sender, KeyEventArgs args)
    {
        if (args.Key == _key)
        {
            args.Handled = true;
            Cancel();
        }
    }

    private void Begin()
    {
        _started = Stopwatch.GetTimestamp();
        _timer.Start();
        _progress(0);
    }

    private void Advance(object? sender, EventArgs args)
    {
        if (!_button.IsEffectivelyEnabled || !_button.IsEffectivelyVisible)
        {
            Cancel();
            return;
        }

        var next = Stopwatch.GetElapsedTime(_started) / _duration;
        if (next >= 1)
        {
            Stop();
            IsConfirmed = true;
            _progress(1);
            _confirm();
        }
        else
        {
            _progress(next);
        }
    }

    private void Stop()
    {
        _timer.Stop();
        _key = Key.None;
        var pointer = _pointer;
        _pointer = null;
        if (pointer is not null && pointer.Captured == _button)
        {
            pointer.Capture(null);
        }
    }

    private void LoseCapture(object? sender, PointerCaptureLostEventArgs args)
    {
        if (ReferenceEquals(args.Pointer, _pointer))
        {
            Cancel();
        }
    }

    private void LoseFocus(object? sender, RoutedEventArgs args) => Cancel();

    private void Detach(object? sender, VisualTreeAttachmentEventArgs args) => Cancel();

    public void Dispose()
    {
        Cancel();
        _timer.Tick -= Advance;
        _button.RemoveHandler(InputElement.PointerPressedEvent, PressPointer);
        _button.RemoveHandler(InputElement.PointerMovedEvent, MovePointer);
        _button.RemoveHandler(InputElement.PointerReleasedEvent, ReleasePointer);
        _button.RemoveHandler(InputElement.KeyDownEvent, PressKey);
        _button.RemoveHandler(InputElement.KeyUpEvent, ReleaseKey);
        _button.PointerCaptureLost -= LoseCapture;
        _button.LostFocus -= LoseFocus;
        _button.DetachedFromVisualTree -= Detach;
    }
}
