using System.Diagnostics;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcGestureAndLifetimeTests
{
    [AvaloniaFact]
    public void CapturedDragClampsOutsideTheTrackAndRollsBackIfCaptureIsLost()
    {
        var track = new Border
        {
            Width = 120, Height = 28, Margin = new Thickness(40, 8, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left, Background = Brushes.Gray
        };
        using var host = new ArcTestWindow(track, 1, new AtomUI.Desktop.Controls.Window());
        using var drag = new DragPrototype(track);
        var bounds = host.Sample(track).Bounds;

        host.Window.MouseDown(bounds.Center, MouseButton.Left);
        Assert.Same(track, drag.ActivePointer?.Captured);
        host.Window.MouseMove(new Point(bounds.Right + 65, bounds.Center.Y));
        Assert.Equal(1d, drag.Value);
        drag.ActivePointer!.Capture(null);
        Assert.Null(drag.ActivePointer);
        Assert.Equal(0.5d, drag.Value);
        host.Window.MouseUp(bounds.Center, MouseButton.Left);

        host.Window.MouseDown(bounds.Center, MouseButton.Left);
        host.Window.MouseMove(new Point(bounds.Left - 24, bounds.Center.Y));
        Assert.Equal(0d, drag.Value);
        host.Window.MouseUp(new Point(bounds.Left - 24, bounds.Center.Y), MouseButton.Left);
        Assert.Null(drag.ActivePointer);
        Assert.Equal(0d, drag.Value);
    }

    [AvaloniaFact]
    public async Task ContinuousIndicatorStopsSubmittingFramesWhenReducedOrDetached()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var mark = new Border { Width = 24, Height = 10, Background = Brushes.Violet };
        var panel = new StackPanel { Children = { mark } };
        using var host = new ArcTestWindow(panel, 1, new AtomUI.Desktop.Controls.Window());
        using var indicator = new IndicatorPrototype(mark);
        await WaitForFrames(3);
        panel.IsVisible = false;
        var hidden = indicator.Frames;
        await Task.Delay(90, cancellation);
        Assert.Equal(hidden, indicator.Frames);
        panel.IsVisible = true;
        await WaitForFrames(hidden + 3);
        ArcMotion.SetMode(mark, ArcMotionMode.Reduced);
        var steady = indicator.Frames;
        await Task.Delay(90, cancellation);
        Assert.Equal(steady, indicator.Frames);
        Assert.Equal(0d, Assert.IsType<RotateTransform>(mark.RenderTransform).Angle);

        ArcMotion.SetMode(mark, ArcMotionMode.Standard);
        await WaitForFrames(steady + 3);
        panel.Children.Remove(mark);
        host.FlushLayout();
        var detached = indicator.Frames;
        await Task.Delay(90, cancellation);
        Assert.Equal(detached, indicator.Frames);

        async Task WaitForFrames(int minimum)
        {
            var timer = Stopwatch.StartNew();
            while (indicator.Frames < minimum && timer.Elapsed < TimeSpan.FromSeconds(2))
            {
                await Task.Delay(16, cancellation);
                host.FlushLayout();
            }
            Assert.True(indicator.Frames >= minimum);
        }
    }

    private sealed class DragPrototype : IDisposable
    {
        private readonly Border _track;
        private double _beforeDrag;

        public DragPrototype(Border track)
        {
            _track = track;
            _track.PointerPressed += Start;
            _track.PointerMoved += Move;
            _track.PointerReleased += Finish;
            _track.PointerCaptureLost += LoseCapture;
        }

        public double Value { get; private set; } = 0.5;

        public IPointer? ActivePointer { get; private set; }

        private void Start(object? sender, PointerPressedEventArgs e)
        {
            if (ActivePointer is null && e.GetCurrentPoint(_track).Properties.IsLeftButtonPressed)
            {
                _beforeDrag = Value;
                ActivePointer = e.Pointer;
                e.Pointer.Capture(_track);
                Move(sender, e);
            }
        }

        private void Move(object? sender, PointerEventArgs e)
        {
            if (ReferenceEquals(ActivePointer, e.Pointer) && _track.Bounds.Width > 0)
            {
                Value = Math.Clamp(e.GetPosition(_track).X / _track.Bounds.Width, 0, 1);
            }
        }

        private void Finish(object? sender, PointerReleasedEventArgs e)
        {
            if (ReferenceEquals(ActivePointer, e.Pointer))
            {
                Move(sender, e);
                ActivePointer = null;
                e.Pointer.Capture(null);
            }
        }

        private void LoseCapture(object? sender, PointerCaptureLostEventArgs e)
        {
            if (ReferenceEquals(ActivePointer, e.Pointer))
            {
                ActivePointer = null;
                Value = _beforeDrag;
            }
        }

        public void Dispose()
        {
            ActivePointer?.Capture(null);
            _track.PointerPressed -= Start;
            _track.PointerMoved -= Move;
            _track.PointerReleased -= Finish;
            _track.PointerCaptureLost -= LoseCapture;
        }
    }

    private sealed class IndicatorPrototype : IDisposable
    {
        private readonly Border _mark;
        private readonly DispatcherTimer _frames = new() { Interval = TimeSpan.FromMilliseconds(16) };
        private readonly Stopwatch _cycle = Stopwatch.StartNew();
        private readonly RotateTransform _rotation = new();
        private readonly IDisposable _preference;
        private readonly IDisposable[] _visibility;

        public IndicatorPrototype(Border mark)
        {
            _mark = mark;
            _mark.RenderTransform = _rotation;
            _frames.Tick += SubmitFrame;
            _mark.DetachedFromVisualTree += Release;
            _preference = _mark.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => UpdateState());
            _visibility = _mark.GetVisualAncestors().Prepend(_mark)
                .Select(visual => visual.GetObservable(Visual.IsVisibleProperty).Subscribe(_ => UpdateState()))
                .ToArray();
        }

        public int Frames { get; private set; }

        private void UpdateState()
        {
            if (_mark.IsAttachedToVisualTree() && _mark.IsEffectivelyVisible &&
                ArcMotion.GetMode(_mark) == ArcMotionMode.Standard)
            {
                if (!_frames.IsEnabled)
                {
                    _cycle.Restart();
                    _frames.Start();
                }
            }
            else
            {
                _frames.Stop();
                _rotation.Angle = 0;
            }
        }

        private void SubmitFrame(object? sender, EventArgs e)
        {
            Frames++;
            _rotation.Angle = _cycle.Elapsed.TotalMilliseconds % 700 / 700 * 360;
        }

        private void Release(object? sender, VisualTreeAttachmentEventArgs e) => _frames.Stop();

        public void Dispose()
        {
            _preference.Dispose();
            foreach (var subscription in _visibility)
            {
                subscription.Dispose();
            }
            _frames.Stop();
            _frames.Tick -= SubmitFrame;
            _mark.DetachedFromVisualTree -= Release;
        }
    }
}
