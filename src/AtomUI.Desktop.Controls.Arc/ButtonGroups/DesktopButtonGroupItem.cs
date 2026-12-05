using System.Collections.Specialized;
using System.Diagnostics;
using AtomUI.Controls.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Shared desktop presentation for an Arc button or link in a group.</summary>
[PseudoClasses(":icon-only", ":action-disabled")]
[TemplatePart("PART_LabelSlot", typeof(Panel), IsRequired = true)]
[TemplatePart("PART_Content", typeof(ContentPresenter), IsRequired = true)]
[TemplatePart("PART_PressContent", typeof(Control))]
[TemplatePart("PART_Icon", typeof(ContentPresenter))]
[TemplatePart("PART_PreviousLabel", typeof(ContentPresenter))]
public abstract partial class DesktopButtonGroupItem : AbstractButtonGroupItem
{
    #region 内部属性定义

    internal static readonly DirectProperty<DesktopButtonGroupItem, object?> DisplayContentProperty =
        AvaloniaProperty.RegisterDirect<DesktopButtonGroupItem, object?>(nameof(DisplayContent), item => item.DisplayContent);
    internal static readonly DirectProperty<DesktopButtonGroupItem, bool> ShowContentProperty =
        AvaloniaProperty.RegisterDirect<DesktopButtonGroupItem, bool>(nameof(ShowContent), item => item.ShowContent);
    internal static readonly DirectProperty<DesktopButtonGroupItem, bool> ShowIconProperty =
        AvaloniaProperty.RegisterDirect<DesktopButtonGroupItem, bool>(nameof(ShowIcon), item => item.ShowIcon);
    internal static readonly DirectProperty<DesktopButtonGroupItem, Thickness> ContentPaddingProperty =
        AvaloniaProperty.RegisterDirect<DesktopButtonGroupItem, Thickness>(nameof(ContentPadding), item => item.ContentPadding);
    internal static readonly StyledProperty<double> DisabledOpacityProperty =
        AvaloniaProperty.Register<DesktopButtonGroupItem, double>(nameof(DisabledOpacity), 0.48);

    private object? _displayContent;
    internal object? DisplayContent => _displayContent;

    private bool _showContent;
    internal bool ShowContent => _showContent;

    private bool _showIcon;
    internal bool ShowIcon => _showIcon;

    private Thickness _contentPadding;
    internal Thickness ContentPadding => _contentPadding;

    internal double DisabledOpacity { get => GetValue(DisabledOpacityProperty); set => SetValue(DisabledOpacityProperty, value); }

    #endregion

    internal virtual (bool Enabled, bool Spatial) MotionMode => default;
    internal virtual (TimeSpan Fade, TimeSpan Width, Avalonia.Animation.Easings.Easing? WidthEasing, double Rise, double Blur) LabelMotion => default;
    internal virtual (TimeSpan Duration, Avalonia.Animation.Easings.Easing? Easing, double Scale) PressMotion => (default, null, 1);
    internal bool ShowsOnlyIcon => CanShowOnlyIcon && (IsIconOnly || _compact && CanCollapse);
    internal bool CanCollapse => CanShowOnlyIcon && !IsIconOnly && !string.IsNullOrEmpty(Label);

    private bool _compact;
    private long _activation;
    private INotifyCollectionChanged? _labelsCollection;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleasePresentation();
        base.OnApplyTemplate(e);
        AttachPresentation(e.NameScope);
        RefreshContent();
        UpdateLabelWidth(false);
        UpdatePress();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveLabels();
        UpdateLabelWidth(false);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopObservingLabels();
        StopLabelMotion();
        _activation = 0;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (IsActionEnabled && IsEffectivelyEnabled)
        {
            _activation = Stopwatch.GetTimestamp();
        }
        base.OnClick();
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        OnGroupPressCancelled();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelProperty || change.Property == IconProperty || change.Property == IsIconOnlyProperty ||
            change.Property == ContentProperty || change.Property == PaddingProperty)
        {
            RefreshContent();
            if (change.Property != IconProperty || change.OldValue is null || change.NewValue is null)
            {
                UpdateLabelWidth(change.Property == LabelProperty, change.OldValue as string);
            }
            if (change.Property == LabelProperty)
            {
                AnnounceLabel(change.OldValue as string);
            }
        }
        else if (change.Property == ReservedLabelsProperty || change.Property == FontSizeProperty ||
                 change.Property == FontFamilyProperty || change.Property == FontWeightProperty ||
                 change.Property == FontStretchProperty || change.Property == FontStyleProperty || change.Property == LetterSpacingProperty ||
                 change.Property == FlowDirectionProperty)
        {
            if (change.Property == ReservedLabelsProperty && this.IsAttachedToVisualTree())
            {
                ObserveLabels();
            }
            UpdateLabelWidth(false);
        }
        else if (change.Property == IsPressedProperty || change.Property == IsEffectivelyEnabledProperty ||
                 change.Property == IsActionEnabledProperty)
        {
            PseudoClasses.Set(":action-disabled", !IsActionEnabled);
            UpdatePress();
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        return new Size(Math.Max(size.Width, MinHeight), size.Height);
    }

    internal void SetCompact(bool compact)
    {
        if (compact == _compact)
        {
            return;
        }
        _compact = compact;
        StopLabelMotion();
        RefreshContent();
        UpdateLabelWidth(false);
    }

    internal double GetExpandedWidth()
    {
        if (!CanCollapse || !_compact)
        {
            return DesiredSize.Width;
        }
        var width = double.IsNaN(Width)
            ? _expandedLabelWidth + GetIconExtent() + Padding.Left + Padding.Right +
              Margin.Left + Margin.Right
            : Width + Margin.Left + Margin.Right;
        return Math.Clamp(width, Math.Min(Math.Max(MinHeight, MinWidth), MaxWidth), MaxWidth);
    }

    internal virtual void OnGroupPressCancelled() { }

    internal virtual object ResolveDisplayContent() => Content ?? Label;

    internal void AnimateDisplayContent(string? previous)
    {
        RefreshContent();
        UpdateLabelWidth(true, previous);
    }

    private void RefreshContent()
    {
        var iconOnly = ShowsOnlyIcon;
        SetAndRaise(DisplayContentProperty, ref _displayContent, ResolveDisplayContent());
        SetAndRaise(ShowContentProperty, ref _showContent, !iconOnly && (Content is not null || Label.Length > 0));
        SetAndRaise(ShowIconProperty, ref _showIcon, Icon is not null);
        SetAndRaise(ContentPaddingProperty, ref _contentPadding, iconOnly ? default : Padding);
        PseudoClasses.Set(":icon-only", iconOnly);
        InvalidateMeasure();
    }

    private void ObserveLabels()
    {
        StopObservingLabels();
        if (ReservedLabels is INotifyCollectionChanged labels)
        {
            _labelsCollection = labels;
            labels.CollectionChanged += OnLabelsChanged;
        }
    }

    private void StopObservingLabels()
    {
        if (_labelsCollection is { } labels)
        {
            labels.CollectionChanged -= OnLabelsChanged;
            _labelsCollection = null;
        }
    }

    private void OnLabelsChanged(object? sender, NotifyCollectionChangedEventArgs e) => UpdateLabelWidth(false);

    private void AnnounceLabel(string? previousLabel)
    {
        if (_activation != 0 && Stopwatch.GetElapsedTime(_activation) < TimeSpan.FromSeconds(1) && Label.Length > 0)
        {
            _activation = 0;
            AutomationProperties.SetLiveSetting(this, AutomationLiveSetting.Polite);
            ControlAutomationPeer.CreatePeerForElement(this)?
                .RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, previousLabel, Label);
        }
    }
}
