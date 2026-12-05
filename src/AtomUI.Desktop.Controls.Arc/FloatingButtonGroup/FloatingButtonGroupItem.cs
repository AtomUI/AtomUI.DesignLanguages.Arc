using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>An action tile in a floating button group.</summary>
[PseudoClasses(":mode-active", ":feedback-active")]
public sealed partial class FloatingButtonGroupItem : DesktopButtonGroupItem
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Shortcut" /> property.</summary>
    public static readonly StyledProperty<string?> ShortcutProperty =
        AvaloniaProperty.Register<FloatingButtonGroupItem, string?>(nameof(Shortcut));

    /// <summary>Identifies the <see cref="IsModeActive" /> property.</summary>
    public static readonly StyledProperty<bool?> IsModeActiveProperty =
        AvaloniaProperty.Register<FloatingButtonGroupItem, bool?>(nameof(IsModeActive));

    /// <summary>Gets or sets the shortcut displayed in the tooltip.</summary>
    public string? Shortcut
    {
        get => GetValue(ShortcutProperty);
        set => SetValue(ShortcutProperty, value);
    }

    /// <summary>Gets or sets the state of a mode action. Use null for an ordinary command.</summary>
    public bool? IsModeActive
    {
        get => GetValue(IsModeActiveProperty);
        set => SetValue(IsModeActiveProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<PlacementMode> EffectiveToolTipPlacementProperty =
        AvaloniaProperty.Register<FloatingButtonGroupItem, PlacementMode>(nameof(EffectiveToolTipPlacement), PlacementMode.Top);

    internal static readonly DirectProperty<FloatingButtonGroupItem, string?> ToolTipTextProperty =
        AvaloniaProperty.RegisterDirect<FloatingButtonGroupItem, string?>(nameof(ToolTipText), item => item.ToolTipText);

    internal PlacementMode EffectiveToolTipPlacement
    {
        get => GetValue(EffectiveToolTipPlacementProperty);
        set => SetValue(EffectiveToolTipPlacementProperty, value);
    }

    private string? _toolTipText;
    internal string? ToolTipText => _toolTipText;

    #endregion

    internal FloatingButtonGroup? Group { get; set; }
    internal bool IsNavigationAction => IsLink;

    internal override (bool Enabled, bool Spatial) MotionMode =>
        Group is { } group ? (group.AllowsMotion, group.AllowsSpatialMotion) : default;

    internal override (TimeSpan Fade, TimeSpan Width, Easing? WidthEasing, double Rise, double Blur) LabelMotion =>
        Group is { } group
            ? (group.GetGroupToken<TimeSpan>(FloatingButtonGroupTokenKind.FeedbackFadeDuration), TimeSpan.Zero, null,
                group.GetGroupToken<double>(FloatingButtonGroupTokenKind.LabelRise),
                group.GetGroupToken<double>(FloatingButtonGroupTokenKind.LabelBlur))
            : default;

    /// <inheritdoc />
    protected override void OnClick()
    {
        var group = IsActionEnabled && IsEffectivelyEnabled ? Group : null;
        base.OnClick();
        group?.NotifyActionInvoked(this);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsModeActiveProperty)
        {
            PseudoClasses.Set(":mode-active", IsModeActive == true);
        }
        else if (change.Property == ShortcutProperty || change.Property == LabelProperty ||
                 change.Property == IconProperty || change.Property == IsIconOnlyProperty ||
                 change.Property == ContentProperty || change.Property == IsActionEnabledProperty ||
                 change.Property == IsEffectivelyEnabledProperty)
        {
            var text = !string.IsNullOrWhiteSpace(Shortcut)
                ? string.IsNullOrWhiteSpace(Label) ? Shortcut : $"{Label} · {Shortcut}"
                : ShowsOnlyIcon || !IsActionEnabled || !IsEffectivelyEnabled ? Label : null;
            SetAndRaise(ToolTipTextProperty, ref _toolTipText, string.IsNullOrWhiteSpace(text) ? null : text);
        }

        if (change.Property == IsActionEnabledProperty || change.Property == IsEffectivelyEnabledProperty ||
            change.Property == IsVisibleProperty || change.Property == FocusableProperty)
        {
            Group?.RefreshItemAvailability();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ModeActionAutomationPeer(this);

    internal void SetFeedbackActive(bool active) => PseudoClasses.Set(":feedback-active", active);

    internal override void OnGroupPressCancelled() => Group?.CancelPointerPress(this);

    private sealed class ModeActionAutomationPeer : GroupItemAutomationPeer, IToggleProvider
    {
        private readonly FloatingButtonGroupItem _item;

        internal ModeActionAutomationPeer(FloatingButtonGroupItem item) : base(item)
        {
            _item = item;
            item.PropertyChanged += (_, change) =>
            {
                if (change.Property == IsModeActiveProperty)
                {
                    RaisePropertyChangedEvent(TogglePatternIdentifiers.ToggleStateProperty,
                        ToToggleState((bool?)change.OldValue), ToToggleState((bool?)change.NewValue));
                }
            };
        }

        ToggleState IToggleProvider.ToggleState => ToToggleState(_item.IsModeActive);

        void IToggleProvider.Toggle() => Invoke();

        protected override object? GetProviderCore(Type providerType) =>
            providerType == typeof(IToggleProvider) && _item.IsModeActive is null
                ? null
                : base.GetProviderCore(providerType);

        protected override string? GetHelpTextCore() =>
            string.IsNullOrWhiteSpace(_item.Shortcut) ? base.GetHelpTextCore() : _item.Shortcut;

        private static ToggleState ToToggleState(bool? value) => value switch
        {
            true => ToggleState.On,
            false => ToggleState.Off,
            null => ToggleState.Indeterminate
        };
    }
}
