using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ButtonGroup
{
    private Control? _hoveredSegment;
    private Control? _pressedSegment;
    private Control? _keyboardSegment;

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _hoveredSegment = null;
        UpdateAdornments();
    }

    private void OnGroupPointerMoved(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Touch)
        {
            _hoveredSegment = FindSegment(e.Source);
            UpdateAdornments();
        }
        else if (_pressedSegment is not null && !ReferenceEquals(_pressedSegment, FindSegment(e.Source)))
        {
            _pressedSegment = null;
            UpdateAdornments();
        }
    }

    private void OnGroupPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _pressedSegment = FindSegment(e.Source);
            _keyboardSegment = null;
            _menuTrigger?.Classes.Remove("keyboard-menu-focus");
            UpdateAdornments();
        }
    }

    private void OnGroupPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _pressedSegment = null;
        UpdateAdornments();
    }

    private void OnGroupGotFocus(object? sender, FocusChangedEventArgs e)
    {
        _keyboardSegment = e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional
            ? FindSegment(e.Source)
            : null;
        if (_keyboardSegment is { } segment)
        {
            _hoveredSegment = null;
            segment.BringIntoView();
        }
        UpdateAdornments();
    }

    private void OnGroupLostFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ReferenceEquals(_keyboardSegment, FindSegment(e.Source)))
        {
            _keyboardSegment = null;
            UpdateAdornments();
        }
    }

    private void OnGroupKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || !IsEffectivelyEnabled || FindSegment(e.Source) is not { } current ||
            !ReferenceEquals(current, e.Source))
        {
            return;
        }

        if (ReferenceEquals(current, _menuTrigger) && e.Key == Key.Down && _menu is { IsOpen: false } menu)
        {
            menu.ShowAt(current);
            e.Handled = true;
            return;
        }

        if (ButtonGroupNavigation.FindNext(GetSegments().Where(segment => segment.IsEffectivelyEnabled && segment.Focusable),
                current, e.Key, Orientation, FlowDirection) is { } next &&
            next.Focus(NavigationMethod.Directional))
        {
            _hoveredSegment = null;
            _keyboardSegment = next;
            next.BringIntoView();
            UpdateAdornments();
            e.Handled = true;
        }
    }

    private Control? FindSegment(object? source)
    {
        for (var visual = source as Visual; visual is not null && visual != this; visual = visual.GetVisualParent())
        {
            if (visual is ButtonGroupItem item && _containers.ContainsKey(item))
            {
                return item;
            }
            if (_menuTrigger is not null && ReferenceEquals(visual, _menuTrigger))
            {
                return _menuTrigger;
            }
        }
        return null;
    }

    private Control? GetFeedbackTarget()
    {
        if (!IsEffectivelyEnabled)
        {
            return null;
        }

        return Available(_hoveredSegment) ?? Available(_pressedSegment) ??
               (_menu?.IsOpen == true ? _menuTrigger : null) ??
               (_keyboardSegment?.IsKeyboardFocusWithin == true ? _keyboardSegment : null);

        static Control? Available(Control? segment) =>
            segment is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } &&
            segment is not ButtonGroupItem { IsActionEnabled: false } ? segment : null;
    }

    private void ReleaseSegmentInput(ButtonGroupItem item)
    {
        if (ReferenceEquals(_hoveredSegment, item))
        {
            _hoveredSegment = null;
        }
        if (ReferenceEquals(_pressedSegment, item))
        {
            _pressedSegment = null;
        }
        if (ReferenceEquals(_keyboardSegment, item))
        {
            _keyboardSegment = null;
        }
    }

    private void ClearInputState()
    {
        _hoveredSegment = _pressedSegment = _keyboardSegment = null;
    }

    internal void CancelSegmentPress(ButtonGroupItem item)
    {
        if (ReferenceEquals(_pressedSegment, item))
        {
            _pressedSegment = null;
            UpdateAdornments();
        }
    }
}
