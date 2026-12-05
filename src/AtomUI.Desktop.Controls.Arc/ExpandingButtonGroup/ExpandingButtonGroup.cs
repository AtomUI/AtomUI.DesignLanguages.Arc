using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using AtomUI.Generated.AtomUIDesktopControlsArc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AnnouncementText = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>A desktop action toolbar that expands the hovered or keyboard-focused item.</summary>
[TemplatePart("PART_Announcement", typeof(AnnouncementText))]
public sealed partial class ExpandingButtonGroup : AbstractExpandingButtonGroup, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="SizeType" /> property.</summary>
    public static readonly StyledProperty<ButtonGroupSizeType> SizeTypeProperty =
        ButtonGroup.SizeTypeProperty.AddOwner<ExpandingButtonGroup>();

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ExpandingButtonGroup>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        ButtonGroup.IsReducedMotionProperty.AddOwner<ExpandingButtonGroup>();

    /// <summary>Identifies the <see cref="ExpandedItem" /> property.</summary>
    public static readonly DirectProperty<ExpandingButtonGroup, ExpandingButtonGroupItem?> ExpandedItemProperty =
        AvaloniaProperty.RegisterDirect<ExpandingButtonGroup, ExpandingButtonGroupItem?>(
            nameof(ExpandedItem), group => group.ExpandedItem);

    /// <summary>Gets or sets the size of the action buttons.</summary>
    public ButtonGroupSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <inheritdoc />
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Gets or sets whether feedback omits spatial and continuous motion.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    private ExpandingButtonGroupItem? _expandedItem;

    /// <summary>Gets the currently expanded item.</summary>
    public ExpandingButtonGroupItem? ExpandedItem => _expandedItem;

    #endregion

    #region 公共事件定义

    /// <summary>Raised with the action item before its click, command and asynchronous action run.</summary>
    public event EventHandler<ExpandingButtonGroupItem>? ActionInvoking;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<ExpandingButtonGroup, double>(nameof(ItemHeight));

    internal static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<ExpandingButtonGroup, double>(nameof(ItemSpacing));

    internal static readonly StyledProperty<double> IconSizeProperty =
        ExpandingButtonGroupItem.IconSizeProperty.AddOwner<ExpandingButtonGroup>();
    internal static readonly StyledProperty<double> IconInsetProperty =
        ExpandingButtonGroupItem.IconInsetProperty.AddOwner<ExpandingButtonGroup>();
    internal static readonly StyledProperty<double> LabelGapProperty =
        ExpandingButtonGroupItem.LabelGapProperty.AddOwner<ExpandingButtonGroup>();
    internal static readonly StyledProperty<double> EndInsetProperty =
        ExpandingButtonGroupItem.EndInsetProperty.AddOwner<ExpandingButtonGroup>();

    internal double ItemHeight { get => GetValue(ItemHeightProperty); set => SetValue(ItemHeightProperty, value); }
    internal double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    internal double IconSize { get => GetValue(IconSizeProperty); set => SetValue(IconSizeProperty, value); }
    internal double IconInset { get => GetValue(IconInsetProperty); set => SetValue(IconInsetProperty, value); }
    internal double LabelGap { get => GetValue(LabelGapProperty); set => SetValue(LabelGapProperty, value); }
    internal double EndInset { get => GetValue(EndInsetProperty); set => SetValue(EndInsetProperty, value); }

    #endregion

    internal bool AllowsMotion => IsMotionEnabled && Motion.GetIsEnabled(this);
    internal bool AllowsSpatialMotion => AllowsMotion && !IsReducedMotion;

    private readonly Dictionary<ExpandingButtonGroupItem, CompositeDisposable> _containers = [];
    private AnnouncementText? _announcement;
    private IDisposable? _confirmationTimer;
    private ExpandingButtonGroupItem? _confirmedItem;

    /// <summary>Initializes an empty action toolbar.</summary>
    public ExpandingButtonGroup()
    {
        LayoutUpdated += OnGroupLayoutUpdated;
        AddHandler(PointerMovedEvent, OnGroupPointerMoved, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, OnGroupKeyDown, RoutingStrategies.Tunnel);
        AddHandler(GotFocusEvent, OnGroupGotFocus, RoutingStrategies.Bubble);
        AddHandler(LostFocusEvent, OnGroupLostFocus, RoutingStrategies.Bubble);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _announcement = e.NameScope.Find<AnnouncementText>("PART_Announcement");
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ResetInput();
        ClearConfirmation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<ExpandingButtonGroupItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new ExpandingButtonGroupItem();

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (container is ExpandingButtonGroupItem action && !_containers.ContainsKey(action))
        {
            action.Classes.Add(ExpandingButtonGroupSemanticParts.ItemClass);
            action.Group = this;
            _containers.Add(action, new CompositeDisposable(
                action.Bind(MinHeightProperty, this.GetObservable(ItemHeightProperty), BindingPriority.Template),
                action.Bind(IconSizeProperty, this.GetObservable(IconSizeProperty), BindingPriority.Template),
                action.Bind(IconInsetProperty, this.GetObservable(IconInsetProperty), BindingPriority.Template),
                action.Bind(LabelGapProperty, this.GetObservable(LabelGapProperty), BindingPriority.Template),
                action.Bind(EndInsetProperty, this.GetObservable(EndInsetProperty), BindingPriority.Template)));
            action.PropertyChanged += OnItemPropertyChanged;
            action.SettleExpansionMotion();
            RefreshExpansion();
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is ExpandingButtonGroupItem item)
        {
            ReleaseItem(item);
        }
        base.ClearContainerForItemOverride(container);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DefaultExpandedItemProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            if (!IsEffectivelyEnabled)
            {
                ResetInput();
                ClearConfirmation();
            }
            RefreshExpansion();
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == IsReducedMotionProperty ||
                 change.Property == Motion.IsEnabledProperty)
        {
            foreach (var item in _containers.Keys)
            {
                item.SettleExpansionMotion();
            }
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ToolbarAutomationPeer(this);

    internal T GetToken<T>(ExpandingButtonGroupTokenKind token) =>
        ControlTokenAccessor.Capture<ExpandingButtonGroup>(this).GetOwn<T, ExpandingButtonGroupTokenKind>(token);

    internal void NotifyActionInvoking(ExpandingButtonGroupItem item) => ActionInvoking?.Invoke(this, item);

    internal void ShowConfirmation(ExpandingButtonGroupItem item)
    {
        if (!this.IsAttachedToVisualTree() || !IsEffectivelyEnabled || !_containers.ContainsKey(item) ||
            !item.IsActionEnabled || !item.IsEffectivelyEnabled)
        {
            return;
        }

        ClearConfirmation();
        _confirmedItem = item;
        item.SetConfirmed(true);
        if (_announcement is { } announcement)
        {
            ControlAutomationPeer.CreatePeerForElement(announcement);
            var message = item.DoneLabel!;
            announcement.SetCurrentValue(AnnouncementText.TextProperty,
                announcement.Text == message ? message + "\u200B" : message);
        }
        _confirmationTimer = DispatcherTimer.RunOnce(() =>
        {
            if (_touchItem == item && _keyboardItem != item && _hoveredItem != item)
            {
                ClearTouchItem();
            }
            ClearConfirmation(item);
        }, ConfirmDuration);
        RefreshExpansion();
    }

    internal void ClearConfirmation(ExpandingButtonGroupItem item)
    {
        if (_confirmedItem == item)
        {
            ClearConfirmation();
            RefreshExpansion();
        }
    }

    private void ClearConfirmation()
    {
        _confirmationTimer?.Dispose();
        _confirmationTimer = null;
        var item = _confirmedItem;
        _confirmedItem = null;
        item?.SetConfirmed(false);
    }

    private void OnItemPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // Authored containers are removed from the logical tree without a call to the clearing override.
        if (e.Property == ParentProperty && sender is ExpandingButtonGroupItem item && item.Parent != this)
        {
            ReleaseItem(item);
        }
    }

    private void ReleaseItem(ExpandingButtonGroupItem item)
    {
        if (!_containers.Remove(item, out var bindings))
        {
            return;
        }

        item.PropertyChanged -= OnItemPropertyChanged;
        item.CancelAction();
        item.Group = null;
        ReleaseItemInput(item);
        item.Classes.Remove(ExpandingButtonGroupSemanticParts.ItemClass);
        bindings.Dispose();
        ClearConfirmation(item);
        RefreshExpansion();
    }

    private sealed class ToolbarAutomationPeer(ExpandingButtonGroup group) : ControlAutomationPeer(group)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ToolBar;
    }
}
