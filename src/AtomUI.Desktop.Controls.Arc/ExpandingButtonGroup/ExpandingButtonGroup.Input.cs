using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ExpandingButtonGroup
{
    private ExpandingButtonGroupItem? _hoveredItem;
    private ExpandingButtonGroupItem? _keyboardItem;
    private ExpandingButtonGroupItem? _lastFocusedItem;
    private ExpandingButtonGroupItem? _touchItem;
    private TopLevel? _touchRoot;
    private Point? _lastPointerPosition;

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (e.Pointer.Type == PointerType.Mouse)
        {
            _lastPointerPosition = null;
            _hoveredItem = null;
            RefreshExpansion();
        }
    }

    internal void OpenFromTouch(ExpandingButtonGroupItem item)
    {
        ClearTouchItem();
        _hoveredItem = _keyboardItem = null;
        _touchItem = item;
        _touchRoot = TopLevel.GetTopLevel(this);
        _touchRoot?.AddHandler(PointerPressedEvent, OnRootPointerPressed, RoutingStrategies.Tunnel);
        RefreshExpansion();
    }

    internal void RefreshExpansion()
    {
        if (ItemsPanelRoot is not { } panel)
        {
            return;
        }

        var resting = GetRestingItem(panel);
        var target = IsUsableItem(_hoveredItem) ? _hoveredItem :
            IsUsableItem(_touchItem) ? _touchItem :
            IsUsableItem(_keyboardItem) ? _keyboardItem :
            IsUsableItem(_confirmedItem) ? _confirmedItem : resting;
        if (target != ExpandedItem)
        {
            ExpandedItem?.SetExpanded(false);
            target?.SetExpanded(true);
            SetAndRaise(ExpandedItemProperty, ref _expandedItem, target);
        }

        var tabStop = IsNavigableItem(_lastFocusedItem) ? _lastFocusedItem :
            IsNavigableItem(resting) ? resting : panel.Children.OfType<ExpandingButtonGroupItem>().FirstOrDefault(IsNavigableItem);
        if (KeyboardNavigation.GetTabOnceActiveElement(panel) != tabStop)
        {
            KeyboardNavigation.SetTabOnceActiveElement(panel, tabStop);
        }
    }

    private void OnGroupLayoutUpdated(object? sender, EventArgs e)
    {
        if (this.IsAttachedToVisualTree())
        {
            RefreshExpansion();
        }
    }

    private void OnGroupPointerMoved(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Mouse)
        {
            return;
        }

        var point = e.GetPosition(this);
        if (_lastPointerPosition is { } previous && Math.Abs(point.X - previous.X) < 1 && Math.Abs(point.Y - previous.Y) < 1)
        {
            return;
        }
        _lastPointerPosition = point;

        if (FindItem(e.Source) is not { } item || item == _hoveredItem)
        {
            return;
        }

        var inset = GetToken<double>(ExpandingButtonGroupTokenKind.HoverHysteresis);
        var local = e.GetPosition(item);
        if (_hoveredItem is not null && (local.X < inset || local.X > item.Bounds.Width - inset))
        {
            return;
        }

        ClearTouchItem();
        _hoveredItem = item;
        RefreshExpansion();
    }

    private void OnGroupGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (FindItem(e.Source) is not { } item)
        {
            return;
        }

        _lastFocusedItem = item;
        if (e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)
        {
            ClearTouchItem();
            _hoveredItem = null;
            _keyboardItem = item;
        }
        RefreshExpansion();
    }

    private void OnGroupLostFocus(object? sender, RoutedEventArgs e)
    {
        if (_keyboardItem is not null && FindItem(e.Source) == _keyboardItem)
        {
            _keyboardItem = null;
            RefreshExpansion();
        }
    }

    private void OnGroupKeyDown(object? sender, KeyEventArgs e)
    {
        if (!e.Handled && e.Source is ExpandingButtonGroupItem current && current.Group == this &&
            ItemsPanelRoot is { } panel &&
            ButtonGroupNavigation.FindNext(panel.Children.OfType<ExpandingButtonGroupItem>().Where(IsNavigableItem),
                current, e.Key, Orientation.Horizontal, FlowDirection) is { } next &&
            next.Focus(NavigationMethod.Directional))
        {
            ClearTouchItem();
            _hoveredItem = null;
            _keyboardItem = (ExpandingButtonGroupItem)next;
            RefreshExpansion();
            e.Handled = true;
        }
    }

    private void OnRootPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is not Visual visual || visual != this && !this.IsVisualAncestorOf(visual))
        {
            ClearTouchItem();
            RefreshExpansion();
        }
    }

    private ExpandingButtonGroupItem? GetRestingItem(Panel panel)
    {
        if (DefaultExpandedItem is { } value &&
            (value as ExpandingButtonGroupItem ?? ContainerFromItem(value) as ExpandingButtonGroupItem) is { } item &&
            IsUsableItem(item))
        {
            return item;
        }

        ExpandingButtonGroupItem? first = null;
        foreach (var candidate in panel.Children.OfType<ExpandingButtonGroupItem>())
        {
            if (IsUsableItem(candidate))
            {
                first ??= candidate;
                if (candidate.IsActionEnabled && candidate.IsEffectivelyEnabled)
                {
                    return candidate;
                }
            }
        }
        return first;
    }

    private bool IsUsableItem(ExpandingButtonGroupItem? item) =>
        item is { IsVisible: true } && _containers.ContainsKey(item);

    private bool IsNavigableItem(ExpandingButtonGroupItem? item) =>
        item is { IsEffectivelyEnabled: true, Focusable: true } && IsUsableItem(item);

    private ExpandingButtonGroupItem? FindItem(object? source)
    {
        for (var visual = source as Visual; visual is not null && visual != this; visual = visual.GetVisualParent())
        {
            if (visual is ExpandingButtonGroupItem item && item.Group == this)
            {
                return item;
            }
        }
        return null;
    }

    private void ClearTouchItem()
    {
        _touchRoot?.RemoveHandler(PointerPressedEvent, OnRootPointerPressed);
        _touchRoot = null;
        _touchItem = null;
    }

    private void ReleaseItemInput(ExpandingButtonGroupItem item)
    {
        if (_hoveredItem == item)
        {
            _hoveredItem = null;
        }
        if (_keyboardItem == item)
        {
            _keyboardItem = null;
        }
        if (_lastFocusedItem == item)
        {
            _lastFocusedItem = null;
        }
        if (_touchItem == item)
        {
            ClearTouchItem();
        }
    }

    private void ResetInput()
    {
        ClearTouchItem();
        _hoveredItem = _keyboardItem = _lastFocusedItem = null;
        _lastPointerPosition = null;
    }
}
