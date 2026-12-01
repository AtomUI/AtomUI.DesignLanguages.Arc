using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Owns the content and finite layout transitions of an Arc button's label slot.</summary>
public sealed class ArcButtonContentMotion : IDisposable
{
    private static readonly TimeSpan ExitDuration = TimeSpan.FromMilliseconds(100);
    private static readonly Size Unbounded = new(double.PositiveInfinity, double.PositiveInfinity);

    private readonly Button _button;
    private readonly Control _slot;
    private readonly Control _activeLayer;
    private readonly ContentPresenter _current;
    private readonly ContentPresenter _exiting;
    private readonly TranslateTransform _entranceOffset = new();
    private IDisposable? _modeChanges;
    private TopLevel? _host;
    private IDisposable? _finishWidth;
    private IDisposable? _finishExit;
    private bool _disposed;

    /// <summary>Connects the button's public Content to an active presenter and an exit presenter outside layout flow.</summary>
    public ArcButtonContentMotion(Button button, Control slot, Control activeLayer, ContentPresenter current,
        ContentPresenter exiting)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(slot);
        ArgumentNullException.ThrowIfNull(activeLayer);
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(exiting);
        _button = button;
        _slot = slot;
        _activeLayer = activeLayer;
        _current = current;
        _exiting = exiting;
        _exiting.IsHitTestVisible = false;
        _exiting.Focusable = false;
        AutomationProperties.SetAccessibilityView(_exiting, AccessibilityView.Raw);
        _activeLayer.RenderTransform = _entranceOffset;
        _current.Content = _button.Content;
        _slot.AttachedToVisualTree += HandleAttached;
        _slot.DetachedFromVisualTree += HandleDetached;
        if (_slot.IsAttachedToVisualTree())
        {
            Resume();
        }
    }

    private void HandleButtonChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Button.ContentProperty || e.Property == Button.IsLoadingProperty)
        {
            Refresh();
        }
        else if (e.Property == Button.WidthProperty || e.Property == Button.IsMotionEnabledProperty)
        {
            Settle();
        }
    }

    private void Refresh()
    {
        if (!_slot.IsAttachedToVisualTree())
        {
            _current.Content = _button.Content;
            return;
        }

        var oldContent = _current.Content;
        var newContent = _button.Content;
        var oldWidth = double.IsFinite(_slot.Width) ? _slot.Width : _current.DesiredSize.Width;
        var wasVisible = _activeLayer.Opacity > 0;
        CancelTimelines();
        _current.Content = newContent;
        _current.UpdateChild();
        _current.Measure(Unbounded);

        if (_button.IsLoading)
        {
            if (!double.IsFinite(_button.Width) && oldWidth > 0)
            {
                _slot.Width = oldWidth;
            }
            _activeLayer.Opacity = 0;
            return;
        }

        var mode = ArcMotion.ResolveMode(_button, _button.IsMotionEnabled);
        if (mode == ArcMotionMode.Off || oldContent is Control || newContent is Control)
        {
            ShowCurrent();
            return;
        }

        var newWidth = _current.DesiredSize.Width;
        _slot.ClearValue(Layoutable.WidthProperty);
        if (mode == ArcMotionMode.Standard && !double.IsFinite(_button.Width) &&
            Math.Abs(newWidth - oldWidth) > 0.1)
        {
            _slot.Width = oldWidth;
            _slot.Transitions =
            [
                new DoubleTransition
                {
                    Property = Layoutable.WidthProperty,
                    Duration = ArcMotionPresets.MorphVisualDuration,
                    Easing = ArcMotionPresets.CssSpring
                }
            ];
            _slot.Width = newWidth;
            _finishWidth = DispatcherTimer.RunOnce(() =>
            {
                _slot.Transitions = null;
                _slot.ClearValue(Layoutable.WidthProperty);
            }, ArcMotionPresets.MorphVisualDuration);
        }

        if (wasVisible && !Equals(oldContent, newContent) && oldContent is string)
        {
            _exiting.Content = oldContent;
            _exiting.Opacity = 1;
            _exiting.IsVisible = true;
            _exiting.Transitions = Fade(ExitDuration);
            _exiting.Opacity = 0;
            _finishExit = DispatcherTimer.RunOnce(ClearExit, ExitDuration);
        }

        var enter = mode == ArcMotionMode.Standard ? ArcMotionPresets.Standard : ArcMotionPresets.Instant;
        _activeLayer.Opacity = 0;
        _activeLayer.Transitions = Fade(enter);
        _activeLayer.Opacity = 1;
        if (mode == ArcMotionMode.Standard)
        {
            _entranceOffset.Y = 2;
            _entranceOffset.Transitions =
            [
                new DoubleTransition
                {
                    Property = TranslateTransform.YProperty,
                    Duration = enter,
                    Easing = ArcMotionPresets.CreateEnterEasing()
                }
            ];
            _entranceOffset.Y = 0;
        }
    }

    private static Transitions Fade(TimeSpan duration) =>
    [
        new DoubleTransition
        {
            Property = Visual.OpacityProperty,
            Duration = duration,
            Easing = ArcMotionPresets.CreateEnterEasing()
        }
    ];

    private void Settle()
    {
        CancelTimelines();
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        _slot.ClearValue(Layoutable.WidthProperty);
        _activeLayer.Opacity = _button.IsLoading ? 0 : 1;
    }

    private void CancelTimelines()
    {
        _finishWidth?.Dispose();
        _finishWidth = null;
        _finishExit?.Dispose();
        _finishExit = null;
        _slot.Transitions = null;
        _activeLayer.Transitions = null;
        _entranceOffset.Transitions = null;
        _entranceOffset.Y = 0;
        ClearExit();
    }

    private void ClearExit()
    {
        _exiting.Transitions = null;
        _exiting.IsVisible = false;
        _exiting.Content = null;
    }

    private void HandleAttached(object? sender, VisualTreeAttachmentEventArgs e) => Resume();

    private void HandleDetached(object? sender, VisualTreeAttachmentEventArgs e) => Suspend();

    private void Resume()
    {
        _current.Content = _button.Content;
        _button.PropertyChanged += HandleButtonChanged;
        _modeChanges = _button.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => Settle());
        SetHost(TopLevel.GetTopLevel(_slot));
    }

    private void Suspend()
    {
        _modeChanges?.Dispose();
        _modeChanges = null;
        _button.PropertyChanged -= HandleButtonChanged;
        SetHost(null);
        Settle();
        _current.Content = null;
    }

    private void HandleHostSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (!_button.IsLoading)
        {
            Settle();
        }
    }

    private void SetHost(TopLevel? host)
    {
        if (_host is not null)
        {
            _host.SizeChanged -= HandleHostSizeChanged;
        }
        _host = host;
        if (_host is not null)
        {
            _host.SizeChanged += HandleHostSizeChanged;
        }
    }

    /// <summary>Releases the old template and cancels its content transitions.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _slot.AttachedToVisualTree -= HandleAttached;
        _slot.DetachedFromVisualTree -= HandleDetached;
        Suspend();
    }
}
