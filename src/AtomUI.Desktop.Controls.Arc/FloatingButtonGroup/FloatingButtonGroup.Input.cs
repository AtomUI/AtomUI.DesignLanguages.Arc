using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class FloatingButtonGroup
{
    private FloatingButtonGroupItem? _hoveredItem;
    private FloatingButtonGroupItem? _pressedItem;
    private FloatingButtonGroupItem? _keyboardItem;
    private Key? _pressedKey;

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _hoveredItem = null;
        UpdateHighlight();
    }

    internal void CancelPointerPress(FloatingButtonGroupItem item)
    {
        if (_pressedItem == item)
        {
            _pressedItem = null;
            UpdateHighlight();
        }
    }

    private void OnGroupPointerMoved(object? sender, PointerEventArgs e)
    {
        var hit = FindItem(this.GetVisualAt(e.GetPosition(this)));
        if (e.Pointer.Type == PointerType.Touch)
        {
            if (_pressedItem is { } pressed && hit != pressed)
            {
                CancelPointerPress(pressed);
            }
            return;
        }

        if (hit is not null)
        {
            _hoveredItem = IsAvailable(hit) ? hit : null;
        }
        UpdateHighlight();
    }

    private void OnGroupPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.Pointer.Type != PointerType.Touch)
        {
            return;
        }

        var hit = FindItem(e.Source);
        _pressedItem = IsAvailable(hit) ? hit : null;
        _hoveredItem = e.Pointer.Type == PointerType.Touch ? null : _pressedItem;
        _keyboardItem = null;
        _pressedKey = null;
        UpdateHighlight();
    }

    private void OnGroupPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _pressedItem = null;
        UpdateHighlight();
    }

    private void OnGroupGotFocus(object? sender, FocusChangedEventArgs e)
    {
        var item = FindItem(e.Source);
        if (item is null)
        {
            return;
        }

        _keyboardItem = e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional ? item : null;
        if (_keyboardItem is not null)
        {
            _hoveredItem = null;
            item.BringIntoView();
        }
        UpdateTabStop(item);
        UpdateHighlight();
    }

    private void OnGroupLostFocus(object? sender, RoutedEventArgs e)
    {
        if (_keyboardItem is not null && FindItem(e.Source) == _keyboardItem)
        {
            _keyboardItem = null;
            _pressedKey = null;
            UpdateHighlight();
        }
    }

    private void OnGroupKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || FindItem(e.Source) is not { } current || current != e.Source)
        {
            return;
        }

        if (ButtonGroupNavigation.FindNext(GetNavigableItems(), current, e.Key, Orientation, FlowDirection) is { } next &&
            next.Focus(NavigationMethod.Directional))
        {
            _hoveredItem = null;
            _keyboardItem = (FloatingButtonGroupItem)next;
            _pressedKey = null;
            UpdateHighlight();
            e.Handled = true;
        }
        else if (IsAvailable(current) && (e.Key == Key.Enter || e.Key == Key.Space && !current.IsNavigationAction))
        {
            _hoveredItem = null;
            _keyboardItem = current;
            _pressedKey = e.Key;
            UpdateHighlight();
        }
    }

    private void OnGroupKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Key == _pressedKey)
        {
            _pressedKey = null;
            UpdateHighlight();
        }
    }

    private void OnGroupLayoutUpdated(object? sender, EventArgs e)
    {
        if (this.IsAttachedToVisualTree())
        {
            UpdateTabStop();
            UpdateHighlight();
        }
    }

    private void UpdateTabStop(FloatingButtonGroupItem? preferred = null)
    {
        if (ItemsPanelRoot is not { } panel)
        {
            return;
        }

        var active = KeyboardNavigation.GetTabOnceActiveElement(panel);
        var item = IsNavigable(preferred) ? preferred : active as FloatingButtonGroupItem;
        if (!IsNavigable(item) || !panel.Children.Contains(item!))
        {
            item = GetNavigableItems().FirstOrDefault();
        }
        if (active != item)
        {
            KeyboardNavigation.SetTabOnceActiveElement(panel, item);
        }
    }

    private IEnumerable<FloatingButtonGroupItem> GetNavigableItems() =>
        ItemsPanelRoot is { } panel
            ? panel.Children.OfType<FloatingButtonGroupItem>().Where(IsNavigable)
            : [];

    private FloatingButtonGroupItem? FindItem(object? source)
    {
        for (var visual = source as Visual; visual is not null && visual != this; visual = visual.GetVisualParent())
        {
            if (visual is FloatingButtonGroupItem item && item.Group == this)
            {
                return item;
            }
        }
        return null;
    }

    private static bool IsNavigable(FloatingButtonGroupItem? item) => IsAvailable(item) && item!.Focusable;

    private static bool IsAvailable(FloatingButtonGroupItem? item) =>
        item is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true, IsActionEnabled: true };

    private void ReleaseItemInput(FloatingButtonGroupItem item)
    {
        if (_hoveredItem == item)
        {
            _hoveredItem = null;
        }
        if (_pressedItem == item)
        {
            _pressedItem = null;
        }
        if (_keyboardItem == item)
        {
            _keyboardItem = null;
            _pressedKey = null;
        }
        if (ItemsPanelRoot is { } panel && KeyboardNavigation.GetTabOnceActiveElement(panel) == item)
        {
            KeyboardNavigation.SetTabOnceActiveElement(panel, null);
        }
        UpdateHighlight();
    }

    internal void RefreshItemAvailability()
    {
        UpdateTabStop();
        UpdateHighlight();
    }

    private void ClearInput()
    {
        _hoveredItem = _pressedItem = _keyboardItem = null;
        _pressedKey = null;
    }
}
