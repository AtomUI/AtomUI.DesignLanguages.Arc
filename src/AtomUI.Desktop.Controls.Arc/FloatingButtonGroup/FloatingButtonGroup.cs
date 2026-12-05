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
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Arranges independent desktop actions on a muted or raised tray.</summary>
[PseudoClasses(":floating", ":highlight-visible", ":highlight-pressed")]
[TemplatePart("PART_HighlightLayer", typeof(Canvas), IsRequired = true)]
[TemplatePart("PART_Highlight", typeof(Border), IsRequired = true)]
public sealed partial class FloatingButtonGroup : AbstractFloatingButtonGroup, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="SizeType" /> property.</summary>
    public static readonly StyledProperty<ButtonGroupSizeType> SizeTypeProperty =
        ButtonGroup.SizeTypeProperty.AddOwner<FloatingButtonGroup>();

    /// <summary>Identifies the <see cref="ToolTipPlacement" /> property.</summary>
    public static readonly StyledProperty<PlacementMode?> ToolTipPlacementProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, PlacementMode?>(nameof(ToolTipPlacement));

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<FloatingButtonGroup>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        ButtonGroup.IsReducedMotionProperty.AddOwner<FloatingButtonGroup>();

    /// <summary>Gets or sets the size of the action tiles.</summary>
    public ButtonGroupSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>Gets or sets the tooltip side. The default is above a row or to the right of a column.</summary>
    public PlacementMode? ToolTipPlacement
    {
        get => GetValue(ToolTipPlacementProperty);
        set => SetValue(ToolTipPlacementProperty, value);
    }

    /// <inheritdoc />
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Gets or sets whether feedback skips spatial motion.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>Raised with the action item after its click and command have run.</summary>
    public event EventHandler<FloatingButtonGroupItem>? ActionInvoked;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, double>(nameof(ItemHeight));
    internal static readonly StyledProperty<Thickness> ItemPaddingProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, Thickness>(nameof(ItemPadding));
    internal static readonly StyledProperty<CornerRadius> ItemRadiusProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, CornerRadius>(nameof(ItemRadius));
    internal static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, double>(nameof(ItemSpacing));
    internal static readonly StyledProperty<double> DividerLengthProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, double>(nameof(DividerLength));
    internal static readonly StyledProperty<BoxShadows> TrayShadowProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, BoxShadows>(nameof(TrayShadow));
    internal static readonly StyledProperty<IBrush?> HighlightBrushProperty =
        AvaloniaProperty.Register<FloatingButtonGroup, IBrush?>(nameof(HighlightBrush));

    internal double ItemHeight { get => GetValue(ItemHeightProperty); set => SetValue(ItemHeightProperty, value); }
    internal Thickness ItemPadding { get => GetValue(ItemPaddingProperty); set => SetValue(ItemPaddingProperty, value); }
    internal CornerRadius ItemRadius { get => GetValue(ItemRadiusProperty); set => SetValue(ItemRadiusProperty, value); }
    internal double ItemSpacing { get => GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    internal double DividerLength { get => GetValue(DividerLengthProperty); set => SetValue(DividerLengthProperty, value); }
    internal BoxShadows TrayShadow { get => GetValue(TrayShadowProperty); set => SetValue(TrayShadowProperty, value); }
    internal IBrush? HighlightBrush { get => GetValue(HighlightBrushProperty); set => SetValue(HighlightBrushProperty, value); }

    #endregion

    internal bool AllowsMotion => IsMotionEnabled && Motion.GetIsEnabled(this);
    internal bool AllowsSpatialMotion => AllowsMotion && !IsReducedMotion;

    private readonly Dictionary<Control, CompositeDisposable> _containers = [];

    /// <summary>Initializes an empty horizontal toolbar.</summary>
    public FloatingButtonGroup()
    {
        LayoutUpdated += OnGroupLayoutUpdated;
        AddHandler(PointerMovedEvent, OnGroupPointerMoved, RoutingStrategies.Tunnel);
        AddHandler(PointerPressedEvent, OnGroupPointerPressed, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnGroupPointerReleased, RoutingStrategies.Tunnel);
        AddHandler(GotFocusEvent, OnGroupGotFocus, RoutingStrategies.Bubble);
        AddHandler(LostFocusEvent, OnGroupLostFocus, RoutingStrategies.Bubble);
        AddHandler(KeyDownEvent, OnGroupKeyDown, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, OnGroupKeyUp, RoutingStrategies.Tunnel);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ResetHighlight();
        if (ItemsPanelRoot is { } panel)
        {
            KeyboardNavigation.SetTabOnceActiveElement(panel, null);
        }
        base.OnApplyTemplate(e);
        _highlightLayer = e.NameScope.Find<Canvas>("PART_HighlightLayer");
        _highlight = e.NameScope.Find<Border>("PART_Highlight");
        _highlightMotion.Attach(_highlight);
        ConfigureHighlightMotion();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureHighlightMotion();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearInput();
        ResetHighlight();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        if (item is FloatingButtonGroupSeparator)
        {
            recycleKey = null;
            return false;
        }
        return NeedsContainer<FloatingButtonGroupItem>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new FloatingButtonGroupItem();

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        var bindings = new CompositeDisposable();
        if (container is FloatingButtonGroupItem action)
        {
            action.Classes.Add(FloatingButtonGroupSemanticParts.ItemClass);
            action.Group = this;
            bindings.Add(action.Bind(MinHeightProperty, this.GetObservable(ItemHeightProperty), BindingPriority.Template));
            bindings.Add(action.Bind(PaddingProperty, this.GetObservable(ItemPaddingProperty), BindingPriority.Template));
            bindings.Add(action.Bind(CornerRadiusProperty, this.GetObservable(ItemRadiusProperty), BindingPriority.Template));
            bindings.Add(action.Bind(FloatingButtonGroupItem.IsIconOnlyProperty, this.GetObservable(IsIconOnlyProperty),
                BindingPriority.Template));
            ApplyToolTipPlacement(action);
        }
        else if (container is FloatingButtonGroupSeparator separator)
        {
            separator.Classes.Add(FloatingButtonGroupSemanticParts.SeparatorClass);
            bindings.Add(separator.Bind(FloatingButtonGroupSeparator.LineLengthProperty,
                this.GetObservable(DividerLengthProperty), BindingPriority.Template));
            bindings.Add(separator.Bind(FloatingButtonGroupSeparator.TrayOrientationProperty,
                this.GetObservable(OrientationProperty), BindingPriority.Template));
        }
        _containers.Add(container, bindings);
        container.PropertyChanged += OnContainerPropertyChanged;
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        ReleaseContainer(container);
        base.ClearContainerForItemOverride(container);
    }

    private void OnContainerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // A non-virtualizing panel skips ClearContainerForItemOverride for authored items.
        if (e.Property == ParentProperty && sender is Control container && container.Parent != this)
        {
            ReleaseContainer(container);
        }
    }

    private void ReleaseContainer(Control container)
    {
        if (_containers.Remove(container, out var bindings))
        {
            container.PropertyChanged -= OnContainerPropertyChanged;
            bindings.Dispose();
            if (container is FloatingButtonGroupItem action)
            {
                action.Group = null;
                action.Classes.Remove(FloatingButtonGroupSemanticParts.ItemClass);
                action.ClearValue(FloatingButtonGroupItem.EffectiveToolTipPlacementProperty);
                ReleaseItemInput(action);
            }
            else if (container is FloatingButtonGroupSeparator separator)
            {
                separator.Classes.Remove(FloatingButtonGroupSemanticParts.SeparatorClass);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty)
        {
            PseudoClasses.Set(":floating", Variant == FloatingButtonGroupVariant.Floating);
        }
        else if (change.Property == OrientationProperty || change.Property == ToolTipPlacementProperty)
        {
            foreach (var item in _containers.Keys.OfType<FloatingButtonGroupItem>())
            {
                ApplyToolTipPlacement(item);
            }
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == IsReducedMotionProperty ||
                 change.Property == Motion.IsEnabledProperty)
        {
            ConfigureHighlightMotion();
            UpdateHighlight();
            foreach (var item in _containers.Keys.OfType<FloatingButtonGroupItem>())
            {
                item.SettleMotion();
            }
        }
        else if (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
        {
            ClearInput();
            UpdateHighlight();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ToolbarAutomationPeer(this);

    internal void NotifyActionInvoked(FloatingButtonGroupItem item) => ActionInvoked?.Invoke(this, item);

    internal T GetGroupToken<T>(FloatingButtonGroupTokenKind token) =>
        ControlTokenAccessor.Capture<FloatingButtonGroup>(this).GetOwn<T, FloatingButtonGroupTokenKind>(token);

    private void ApplyToolTipPlacement(FloatingButtonGroupItem item) =>
        item.EffectiveToolTipPlacement = ToolTipPlacement ??
            (Orientation == Orientation.Horizontal ? PlacementMode.Top : PlacementMode.Right);

    private sealed class ToolbarAutomationPeer(FloatingButtonGroup group) : ControlAutomationPeer(group)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ToolBar;
    }
}
