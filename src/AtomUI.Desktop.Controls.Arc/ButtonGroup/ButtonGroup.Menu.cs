using System.Collections.Specialized;
using System.Globalization;
using System.Reactive.Disposables;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ButtonGroup
{
    private DropdownButton? _menuTrigger;
    private MenuFlyout? _menu;
    private INotifyCollectionChanged? _menuSource;
    private CompositeDisposable? _menuBindings;
    private Control? _menuContent;
    private RotateTransform? _menuChevron;
    private bool _restoreMenuFocus;
    private NavigationDirection? _menuTabDirection;

    private void RefreshMenu()
    {
        ReleaseMenu();
        if (_menuTrigger is not { } trigger)
        {
            return;
        }

        UpdateMenuName();
        UpdateMenuPlacement();
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }
        if (MoreActions is INotifyCollectionChanged source)
        {
            _menuSource = source;
            source.CollectionChanged += OnMoreActionsChanged;
        }

        var menu = new MenuFlyout();
        var bindings = new CompositeDisposable();
        foreach (var action in MoreActions ?? [])
        {
            var item = new MenuItem();
            bindings.Add(item.Bind(MenuItem.HeaderProperty, action.GetObservable(ButtonGroupAction.LabelProperty)));
            bindings.Add(item.Bind(MenuItem.IconProperty, action.GetObservable(ButtonGroupAction.IconProperty)));
            bindings.Add(item.Bind(MenuItem.CommandProperty, action.GetObservable(ButtonGroupAction.CommandProperty)));
            bindings.Add(item.Bind(MenuItem.CommandParameterProperty, action.GetObservable(ButtonGroupAction.CommandParameterProperty)));
            bindings.Add(item.Bind(MenuItem.IsEnabledProperty, action.GetObservable(ButtonGroupAction.IsEnabledProperty)));
            bindings.Add(item.Bind(MenuItem.IsDangerProperty, action.GetObservable(ButtonGroupAction.IsDangerProperty)));
            item.Click += OnMenuActionClick;
            bindings.Add(Disposable.Create(() => item.Click -= OnMenuActionClick));
            menu.Items.Add(item);

            async void OnMenuActionClick(object? sender, RoutedEventArgs args)
            {
                if (action is { IsEnabled: true, Command: null, NavigateUri: { IsAbsoluteUri: true } uri } &&
                    TopLevel.GetTopLevel(this)?.Launcher is { } launcher)
                {
                    await launcher.LaunchUriAsync(uri);
                }
            }
        }

        if (menu.Items.Count == 0)
        {
            bindings.Dispose();
            return;
        }

        _menu = menu;
        _menuBindings = bindings;
        menu.Opened += OnMenuOpened;
        menu.Closed += OnMenuClosed;
        menu.MenuItemClicked += OnMenuItemClicked;
        trigger.DropdownFlyout = menu;
        trigger.IsVisible = true;
    }

    private void ReleaseMenu()
    {
        _restoreMenuFocus = false;
        _menuTabDirection = null;
        if (_menuSource is { } source)
        {
            source.CollectionChanged -= OnMoreActionsChanged;
            _menuSource = null;
        }

        DisconnectMenuContent();
        if (_menu is { } menu)
        {
            menu.Opened -= OnMenuOpened;
            menu.Closed -= OnMenuClosed;
            menu.MenuItemClicked -= OnMenuItemClicked;
            menu.Hide();
            _menu = null;
        }
        if (_menuTrigger is { } trigger)
        {
            trigger.DropdownFlyout = null;
            trigger.IsVisible = false;
            trigger.Classes.Remove("keyboard-menu-focus");
        }
        _menuBindings?.Dispose();
        _menuBindings = null;
        PseudoClasses.Set(":menu-open", false);
        UpdateMenuChevron();
    }

    private void OnMoreActionsChanged(object? sender, NotifyCollectionChangedEventArgs e) => RefreshMenu();

    private void UpdateMenuPlacement()
    {
        if (_menuTrigger is { } trigger)
        {
            var alignRight = (Orientation == Orientation.Horizontal) !=
                             (FlowDirection == Avalonia.Media.FlowDirection.RightToLeft);
            trigger.Placement = alignRight ? PlacementMode.BottomEdgeAlignedRight : PlacementMode.BottomEdgeAlignedLeft;
        }
    }

    private void UpdateMenuName()
    {
        if (_menuTrigger is { } trigger)
        {
            var name = string.IsNullOrWhiteSpace(MoreActionsLabel) ? DefaultMenuName() : MoreActionsLabel;
            AutomationProperties.SetName(trigger, name);
            ToolTip.SetTip(trigger, name);
        }
    }

    private static string DefaultMenuName() => CultureInfo.CurrentUICulture.Name switch
    {
        "zh-CN" or "zh-Hans" => "更多操作",
        "zh-TW" or "zh-Hant" => "更多操作",
        "pt-BR" => "Mais ações",
        _ => "More actions"
    };

    private void OnMenuOpened(object? sender, EventArgs e)
    {
        if (sender is not MenuFlyout menu || !ReferenceEquals(menu, _menu))
        {
            return;
        }

        PseudoClasses.Set(":menu-open", true);
        UpdateMenuChevron();
        UpdateAdornments();
        DisconnectMenuContent();
        if (menu.Popup?.Child is Control content)
        {
            _menuContent = content;
            content.AddHandler(KeyDownEvent, OnMenuKeyDown, RoutingStrategies.Tunnel);
            Dispatcher.UIThread.Post(() =>
            {
                if (ReferenceEquals(menu, _menu) && menu.IsOpen && ReferenceEquals(content, _menuContent))
                {
                    content.GetVisualDescendants().OfType<MenuItem>()
                        .FirstOrDefault(item => item.IsEffectivelyEnabled && item.IsEffectivelyVisible)
                        ?.Focus(NavigationMethod.Directional);
                }
            }, DispatcherPriority.Input);
        }
    }

    private void OnMenuKeyDown(object? sender, KeyEventArgs e)
    {
        if (_menu is not { IsOpen: true } menu || e.Key is not (Key.Escape or Key.Tab))
        {
            return;
        }
        _restoreMenuFocus = true;
        if (e.Key == Key.Tab)
        {
            _menuTabDirection = e.KeyModifiers.HasFlag(KeyModifiers.Shift)
                ? NavigationDirection.Previous
                : NavigationDirection.Next;
        }
        e.Handled = true;
        menu.Hide();
    }

    private void OnMenuItemClicked(object? sender, FlyoutMenuItemClickedEventArgs e)
    {
        _restoreMenuFocus = e.Item.IsKeyboardFocusWithin;
    }

    private void OnMenuClosed(object? sender, EventArgs e)
    {
        DisconnectMenuContent();
        PseudoClasses.Set(":menu-open", false);
        UpdateMenuChevron();
        UpdateAdornments();
        var move = _menuTabDirection;
        var restore = _restoreMenuFocus;
        _restoreMenuFocus = false;
        _menuTabDirection = null;
        if (restore && _menuTrigger is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } trigger)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (_menu?.IsOpen == false && ReferenceEquals(trigger, _menuTrigger) && trigger.IsAttachedToVisualTree())
                {
                    trigger.Focus(NavigationMethod.Directional);
                    if (trigger.IsFocused)
                    {
                        trigger.Classes.Add("keyboard-menu-focus");
                        _keyboardSegment = trigger;
                        _hoveredSegment = null;
                        UpdateAdornments();
                    }
                    if (move is { } direction)
                    {
                        TopLevel.GetTopLevel(trigger)?.FocusManager?.TryMoveFocus(direction);
                    }
                }
            }, DispatcherPriority.Input);
        }
    }

    private void DisconnectMenuContent()
    {
        if (_menuContent is { } content)
        {
            content.RemoveHandler(KeyDownEvent, OnMenuKeyDown);
            _menuContent = null;
        }
    }

    private void OnMenuTriggerTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        _menuChevron = e.NameScope.Find<Control>("PART_GroupMenuIndicator")?.RenderTransform as RotateTransform;
        UpdateMenuChevron();
    }

    private static void OnMenuTriggerLostFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is DropdownButton trigger)
        {
            trigger.Classes.Remove("keyboard-menu-focus");
        }
    }

    private void UpdateMenuChevron()
    {
        if (_menuChevron is not { } rotation)
        {
            return;
        }

        rotation.Transitions = AllowsSpatialMotion && this.IsAttachedToVisualTree()
            ?
            [
                new DoubleTransition
                {
                    Property = RotateTransform.AngleProperty,
                    Duration = GetGroupToken<TimeSpan>(ButtonGroupTokenKind.PressReleaseDuration),
                    Easing = GetGroupToken<Easing?>(ButtonGroupTokenKind.HighlightMoveEasing) ?? new LinearEasing()
                }
            ]
            : null;
        rotation.Angle = AllowsSpatialMotion && _menu?.IsOpen == true ? 180 : 0;
    }
}
