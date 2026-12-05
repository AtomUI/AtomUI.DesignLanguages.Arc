using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using AtomUI.Generated.AtomUIDesktopControlsArc;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Joins independently actionable buttons on one desktop surface.</summary>
[PseudoClasses(":vertical", ":solid", ":compact", ":menu-open", ":highlight-visible")]
[TemplatePart("PART_Viewport", typeof(Avalonia.Controls.ScrollViewer), IsRequired = true)]
[TemplatePart("PART_Adornments", typeof(Canvas))]
[TemplatePart("PART_Highlight", typeof(Border))]
[TemplatePart("PART_MenuTrigger", typeof(DropdownButton))]
public sealed partial class ButtonGroup : AbstractButtonGroup, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="SizeType" /> property.</summary>
    public static readonly StyledProperty<ButtonGroupSizeType> SizeTypeProperty =
        AvaloniaProperty.Register<ButtonGroup, ButtonGroupSizeType>(nameof(SizeType), ButtonGroupSizeType.Middle);

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ButtonGroup>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        AvaloniaProperty.Register<ButtonGroup, bool>(nameof(IsReducedMotion));

    /// <summary>Gets or sets the desktop size of the action segments.</summary>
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

    /// <summary>Gets or sets whether presentation uses only opacity transitions.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> SegmentHeightProperty =
        AvaloniaProperty.Register<ButtonGroup, double>(nameof(SegmentHeight));
    internal static readonly StyledProperty<Thickness> SegmentPaddingProperty =
        AvaloniaProperty.Register<ButtonGroup, Thickness>(nameof(SegmentPadding));
    internal static readonly StyledProperty<double> DividerInsetProperty =
        AvaloniaProperty.Register<ButtonGroup, double>(nameof(DividerInset));
    internal static readonly StyledProperty<double> HighlightInsetProperty =
        AvaloniaProperty.Register<ButtonGroup, double>(nameof(HighlightInset));
    internal static readonly StyledProperty<double> MenuTriggerWidthProperty =
        AvaloniaProperty.Register<ButtonGroup, double>(nameof(MenuTriggerWidth));
    internal static readonly StyledProperty<IBrush?> DividerBrushProperty =
        AvaloniaProperty.Register<ButtonGroup, IBrush?>(nameof(DividerBrush));
    internal static readonly StyledProperty<IBrush?> HighlightBrushProperty =
        AvaloniaProperty.Register<ButtonGroup, IBrush?>(nameof(HighlightBrush));
    internal static readonly StyledProperty<IBrush?> PressedHighlightBrushProperty =
        AvaloniaProperty.Register<ButtonGroup, IBrush?>(nameof(PressedHighlightBrush));
    internal static readonly StyledProperty<double> ItemDisabledOpacityProperty =
        AvaloniaProperty.Register<ButtonGroup, double>(nameof(ItemDisabledOpacity), 1);

    internal double SegmentHeight { get => GetValue(SegmentHeightProperty); set => SetValue(SegmentHeightProperty, value); }
    internal Thickness SegmentPadding { get => GetValue(SegmentPaddingProperty); set => SetValue(SegmentPaddingProperty, value); }
    internal double DividerInset { get => GetValue(DividerInsetProperty); set => SetValue(DividerInsetProperty, value); }
    internal double HighlightInset { get => GetValue(HighlightInsetProperty); set => SetValue(HighlightInsetProperty, value); }
    internal double MenuTriggerWidth { get => GetValue(MenuTriggerWidthProperty); set => SetValue(MenuTriggerWidthProperty, value); }
    internal IBrush? DividerBrush { get => GetValue(DividerBrushProperty); set => SetValue(DividerBrushProperty, value); }
    internal IBrush? HighlightBrush { get => GetValue(HighlightBrushProperty); set => SetValue(HighlightBrushProperty, value); }
    internal IBrush? PressedHighlightBrush { get => GetValue(PressedHighlightBrushProperty); set => SetValue(PressedHighlightBrushProperty, value); }
    internal double ItemDisabledOpacity { get => GetValue(ItemDisabledOpacityProperty); set => SetValue(ItemDisabledOpacityProperty, value); }

    #endregion

    private readonly Dictionary<ButtonGroupItem, CompositeDisposable> _containers = [];
    private Avalonia.Controls.ScrollViewer? _viewport;
    private bool _isCompact;

    static ButtonGroup()
    {
        AffectsMeasure<ButtonGroup>(OrientationProperty, CollapseLabelsProperty, SizeTypeProperty,
            SegmentHeightProperty, SegmentPaddingProperty, MenuTriggerWidthProperty, BorderThicknessProperty);
    }

    /// <summary>Initializes an empty horizontal button group.</summary>
    public ButtonGroup()
    {
        LayoutUpdated += OnGroupLayoutUpdated;
        AddHandler(KeyDownEvent, OnGroupKeyDown, RoutingStrategies.Tunnel);
        AddHandler(PointerMovedEvent, OnGroupPointerMoved, RoutingStrategies.Tunnel);
        AddHandler(PointerPressedEvent, OnGroupPointerPressed, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnGroupPointerReleased, RoutingStrategies.Tunnel);
        AddHandler(GotFocusEvent, OnGroupGotFocus, RoutingStrategies.Bubble);
        AddHandler(LostFocusEvent, OnGroupLostFocus, RoutingStrategies.Bubble);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_menuTrigger is { } previous)
        {
            previous.TemplateApplied -= OnMenuTriggerTemplateApplied;
            previous.LostFocus -= OnMenuTriggerLostFocus;
        }
        ReleaseMenu();
        ReleaseAdornments();
        base.OnApplyTemplate(e);
        _viewport = e.NameScope.Find<Avalonia.Controls.ScrollViewer>("PART_Viewport");
        _adornments = e.NameScope.Find<Canvas>("PART_Adornments");
        _highlight = e.NameScope.Find<Border>("PART_Highlight");
        _highlightMotion.Attach(_highlight);
        _menuTrigger = e.NameScope.Find<DropdownButton>("PART_MenuTrigger");
        _menuChevron = null;
        if (_menuTrigger is { } trigger)
        {
            trigger.TemplateApplied += OnMenuTriggerTemplateApplied;
            trigger.LostFocus += OnMenuTriggerLostFocus;
        }
        RefreshMenu();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RefreshMenu();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseMenu();
        ClearInputState();
        ResetHighlight();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<ButtonGroupItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new ButtonGroupItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is ButtonGroupItem segment)
        {
            PrepareSegment(segment);
        }
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (container is ButtonGroupItem segment)
        {
            PrepareSegment(segment);
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is ButtonGroupItem segment)
        {
            ReleaseSegment(segment);
        }

        base.ClearContainerForItemOverride(container);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OrientationProperty || change.Property == FlowDirectionProperty)
        {
            PseudoClasses.Set(":vertical", Orientation == Orientation.Vertical);
            UpdateMenuPlacement();
        }
        else if (change.Property == VariantProperty)
        {
            PseudoClasses.Set(":solid", Variant == ButtonGroupVariant.Solid);
        }
        else if (change.Property == MoreActionsProperty)
        {
            RefreshMenu();
        }
        else if (change.Property == MoreActionsLabelProperty)
        {
            UpdateMenuName();
        }
        else if (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
        {
            _menu?.Hide();
            ClearInputState();
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == IsReducedMotionProperty ||
                 change.Property == Motion.IsEnabledProperty)
        {
            UpdateAdornments();
            UpdateMenuChevron();
            foreach (var item in _containers.Keys)
            {
                item.SettleMotion();
            }
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new GroupAutomationPeer(this);

    private void PrepareSegment(ButtonGroupItem item)
    {
        if (_containers.ContainsKey(item))
        {
            return;
        }

        item.Classes.Add(ButtonGroupSemanticParts.ItemClass);
        item.Group = this;
        item.SetCompact(_isCompact);
        _containers.Add(item, new CompositeDisposable(
            item.Bind(MinHeightProperty, this.GetObservable(SegmentHeightProperty), Avalonia.Data.BindingPriority.Template),
            item.Bind(PaddingProperty, this.GetObservable(SegmentPaddingProperty), Avalonia.Data.BindingPriority.Template),
            item.Bind(ButtonGroupItem.DisabledOpacityProperty, this.GetObservable(ItemDisabledOpacityProperty),
                Avalonia.Data.BindingPriority.Template)));
        item.PropertyChanged += OnSegmentPropertyChanged;
    }

    private void OnSegmentPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // Avalonia clears generated containers through the override and only detaches authored controls.
        if (change.Property == ParentProperty && sender is ButtonGroupItem item && item.Parent != this)
        {
            ReleaseSegment(item);
        }
    }

    private void ReleaseSegment(ButtonGroupItem item)
    {
        if (!_containers.Remove(item, out var bindings))
        {
            return;
        }

        item.PropertyChanged -= OnSegmentPropertyChanged;
        bindings.Dispose();
        item.Group = null;
        item.Classes.Remove(ButtonGroupSemanticParts.ItemClass);
        item.SetCompact(false);
        ReleaseSegmentInput(item);
    }

    private sealed class GroupAutomationPeer(ButtonGroup group) : ControlAutomationPeer(group)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;
    }
}
