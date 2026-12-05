using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Animation.Easings;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>An icon action that reveals its label and can confirm a completed operation in place.</summary>
[PseudoClasses(":expanded", ":confirmed", ":busy", ":spatial", ":motion")]
[TemplatePart("PART_WidthHost", typeof(Avalonia.Controls.Border), IsRequired = true)]
[TemplatePart("PART_LabelReveal", typeof(Avalonia.Controls.Panel))]
public sealed partial class ExpandingButtonGroupItem : DesktopButtonGroupItem
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="DoneLabel" /> property.</summary>
    public static readonly StyledProperty<string?> DoneLabelProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, string?>(nameof(DoneLabel));

    /// <summary>Identifies the <see cref="Action" /> property.</summary>
    public static readonly StyledProperty<Func<CancellationToken, Task<bool>>?> ActionProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, Func<CancellationToken, Task<bool>>?>(nameof(Action));

    /// <summary>Identifies the <see cref="IsExpanded" /> property.</summary>
    public static readonly DirectProperty<ExpandingButtonGroupItem, bool> IsExpandedProperty =
        AvaloniaProperty.RegisterDirect<ExpandingButtonGroupItem, bool>(nameof(IsExpanded), item => item.IsExpanded);

    /// <summary>Identifies the <see cref="IsBusy" /> property.</summary>
    public static readonly DirectProperty<ExpandingButtonGroupItem, bool> IsBusyProperty =
        AvaloniaProperty.RegisterDirect<ExpandingButtonGroupItem, bool>(nameof(IsBusy), item => item.IsBusy);

    /// <summary>Gets or sets the confirmation text shown after a successful action.</summary>
    public string? DoneLabel
    {
        get => GetValue(DoneLabelProperty);
        set => SetValue(DoneLabelProperty, value);
    }

    /// <summary>Gets or sets an asynchronous action. A false result or an exception suppresses confirmation.</summary>
    public Func<CancellationToken, Task<bool>>? Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    private bool _isExpanded;

    /// <summary>Gets whether the label is currently revealed.</summary>
    public bool IsExpanded => _isExpanded;

    private bool _isBusy;

    /// <summary>Gets whether the asynchronous action is still running.</summary>
    public bool IsBusy => _isBusy;

    #endregion

    #region 公共事件定义

    /// <summary>Raised when an asynchronous action rejects before completing.</summary>
    public event EventHandler<Exception>? ActionFailed;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, double>(nameof(IconSize));
    internal static readonly StyledProperty<double> IconInsetProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, double>(nameof(IconInset));
    internal static readonly StyledProperty<double> LabelGapProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, double>(nameof(LabelGap));
    internal static readonly StyledProperty<double> LabelInsetProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, double>(nameof(LabelInset));
    internal static readonly StyledProperty<double> EndInsetProperty =
        AvaloniaProperty.Register<ExpandingButtonGroupItem, double>(nameof(EndInset));

    internal double IconSize { get => GetValue(IconSizeProperty); set => SetValue(IconSizeProperty, value); }
    internal double IconInset { get => GetValue(IconInsetProperty); set => SetValue(IconInsetProperty, value); }
    internal double LabelGap { get => GetValue(LabelGapProperty); set => SetValue(LabelGapProperty, value); }
    internal double LabelInset { get => GetValue(LabelInsetProperty); private set => SetValue(LabelInsetProperty, value); }
    internal double EndInset { get => GetValue(EndInsetProperty); set => SetValue(EndInsetProperty, value); }

    #endregion

    internal ExpandingButtonGroup? Group { get; set; }
    internal bool CanRun => IsActionEnabled && IsEffectivelyEnabled && !_confirmed && _execution is null;

    internal override string? AdditionalMeasuredLabel => DoneLabel;
    internal override (bool Enabled, bool Spatial) MotionMode =>
        Group is { } group ? (group.AllowsMotion, group.AllowsSpatialMotion) : default;

    internal override (TimeSpan Fade, TimeSpan Width, Easing? WidthEasing, double Rise, double Blur) LabelMotion =>
        Group is { } group ? (group.GetToken<TimeSpan>(ExpandingButtonGroupTokenKind.LabelDuration), default, null,
            group.GetToken<double>(ExpandingButtonGroupTokenKind.ConfirmationLabelRise),
            group.GetToken<double>(ExpandingButtonGroupTokenKind.LabelBlur)) : default;

    internal override (TimeSpan Duration, Easing? Easing, double Scale) PressMotion =>
        Group is { } group ? (group.GetToken<TimeSpan>(ExpandingButtonGroupTokenKind.PressReleaseDuration),
            group.GetToken<Easing?>(ExpandingButtonGroupTokenKind.WidthEasing),
            group.GetToken<double>(ExpandingButtonGroupTokenKind.IconPressScale)) : (default, null, 1);

    private CancellationTokenSource? _execution;
    private bool _confirmed;
    private bool _tapToReveal;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseExpansionPresentation();
        base.OnApplyTemplate(e);
        AttachExpansionPresentation(e.NameScope);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelAction();
        _tapToReveal = false;
        StopExpansionMotion();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        _tapToReveal = e.Pointer.Type == PointerType.Touch && !IsExpanded;
        base.OnPointerPressed(e);
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        _tapToReveal = false;
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _tapToReveal = false;
        base.OnPointerCaptureLost(e);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        var reveal = _tapToReveal;
        _tapToReveal = false;
        if (reveal && Group is { } group)
        {
            group.OpenFromTouch(this);
        }
        else if (CanRun)
        {
            _ = ExecuteAsync();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ExpandingItemAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DoneLabelProperty)
        {
            if (_confirmed && string.IsNullOrEmpty(DoneLabel))
            {
                Group?.ClearConfirmation(this);
            }
            AnimateDisplayContent(_confirmed ? change.OldValue as string : null);
        }
        else if (change.Property == MinHeightProperty || change.Property == IconSizeProperty ||
                 change.Property == IconInsetProperty || change.Property == LabelGapProperty ||
                 change.Property == EndInsetProperty)
        {
            LabelInset = IconInset + IconSize + LabelGap;
            UpdateExpansionWidth(false);
        }
        else if (change.Property == IsActionEnabledProperty || change.Property == IsEffectivelyEnabledProperty ||
                 change.Property == IsVisibleProperty || change.Property == FocusableProperty)
        {
            if (!IsActionEnabled || !IsEffectivelyEnabled)
            {
                CancelAction();
                Group?.ClearConfirmation(this);
            }
            Group?.RefreshExpansion();
        }
    }

    internal void SetExpanded(bool expanded)
    {
        if (SetAndRaise(IsExpandedProperty, ref _isExpanded, expanded))
        {
            UpdateExpansionWidth(true);
            UpdateLabelReveal(true);
            PseudoClasses.Set(":expanded", expanded);
        }
    }

    internal void SetConfirmed(bool confirmed)
    {
        var previous = _confirmed ? DoneLabel : Label;
        _confirmed = confirmed;
        PseudoClasses.Set(":confirmed", confirmed);
        AnimateDisplayContent(previous);
    }

    internal override object ResolveDisplayContent() => Content ?? (_confirmed ? DoneLabel ?? Label : Label);

    internal override void OnLabelMetricsChanged() => UpdateExpansionWidth(false);

    internal void CancelAction()
    {
        var execution = _execution;
        _execution = null;
        execution?.Cancel();
        SetBusy(false);
    }

    private async Task ExecuteAsync()
    {
        using var execution = new CancellationTokenSource();
        var token = execution.Token;
        _execution = execution;
        var group = Group;
        try
        {
            group?.NotifyActionInvoking(this);
            if (token.IsCancellationRequested)
            {
                return;
            }
            base.OnClick();
            if (token.IsCancellationRequested)
            {
                return;
            }

            if (Action is { } action)
            {
                var pending = action(token);
                if (!pending.IsCompleted && !token.IsCancellationRequested)
                {
                    SetBusy(true);
                }
                if (!await pending)
                {
                    return;
                }
            }

            if (!token.IsCancellationRequested && !string.IsNullOrEmpty(DoneLabel))
            {
                group?.ShowConfirmation(this);
            }
        }
        catch (Exception error)
        {
            if (!token.IsCancellationRequested)
            {
                ActionFailed?.Invoke(this, error);
            }
        }
        finally
        {
            if (_execution == execution)
            {
                _execution = null;
                SetBusy(false);
            }
        }
    }

    private void SetBusy(bool busy)
    {
        SetAndRaise(IsBusyProperty, ref _isBusy, busy);
        PseudoClasses.Set(":busy", busy);
    }

    private sealed class ExpandingItemAutomationPeer(ExpandingButtonGroupItem item) : GroupItemAutomationPeer(item)
    {
        protected override string? GetItemStatusCore() => item.IsBusy ? "Busy" : base.GetItemStatusCore();
    }
}
