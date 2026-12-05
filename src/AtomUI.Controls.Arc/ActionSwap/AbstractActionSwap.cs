using System.Collections.Specialized;
using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Data;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Arc;

/// <summary>An action that cycles through an ordered list of states.</summary>
[PseudoClasses(":action-pending", ":action-failed", ":empty")]
public abstract class AbstractActionSwap : Button
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Value" /> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<AbstractActionSwap, string?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="DefaultValue" /> property.</summary>
    public static readonly StyledProperty<string?> DefaultValueProperty =
        AvaloniaProperty.Register<AbstractActionSwap, string?>(nameof(DefaultValue));

    /// <summary>Identifies the <see cref="Action" /> property.</summary>
    public static readonly StyledProperty<Func<ActionSwapState, ActionSwapState, CancellationToken, Task?>?> ActionProperty =
        AvaloniaProperty.Register<AbstractActionSwap, Func<ActionSwapState, ActionSwapState, CancellationToken, Task?>?>(nameof(Action));

    /// <summary>Identifies the <see cref="FailureLabel" /> property.</summary>
    public static readonly StyledProperty<string> FailureLabelProperty =
        AvaloniaProperty.Register<AbstractActionSwap, string>(nameof(FailureLabel), "Try again",
            coerce: static (_, text) => text ?? "Try again");

    /// <summary>Identifies the <see cref="ActiveState" /> property.</summary>
    public static readonly DirectProperty<AbstractActionSwap, ActionSwapState?> ActiveStateProperty =
        AvaloniaProperty.RegisterDirect<AbstractActionSwap, ActionSwapState?>(nameof(ActiveState), c => c.ActiveState);

    /// <summary>Identifies the <see cref="Phase" /> property.</summary>
    public static readonly DirectProperty<AbstractActionSwap, ActionButtonState> PhaseProperty =
        AvaloniaProperty.RegisterDirect<AbstractActionSwap, ActionButtonState>(nameof(Phase), c => c.Phase);

    /// <summary>Gets or sets the selected state identifier and supports two-way binding.</summary>
    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the preferred initial state when Value is unset.</summary>
    public string? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    /// <summary>Gets or sets the operation invoked with the next state, current state, and cancellation token.
    /// Return null to commit synchronously, or a task to display a working phase until it completes.</summary>
    public Func<ActionSwapState, ActionSwapState, CancellationToken, Task?>? Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    /// <summary>Gets or sets the retry label shown after an unsuccessful operation.</summary>
    public string FailureLabel
    {
        get => GetValue(FailureLabelProperty);
        set => SetValue(FailureLabelProperty, value);
    }

    private ActionSwapState? _activeState;

    /// <summary>Gets the currently committed state, including while an operation is pending.</summary>
    public ActionSwapState? ActiveState => _activeState;

    private ActionButtonState _phase;

    /// <summary>Gets the idle, pending or failure phase.</summary>
    public ActionButtonState Phase => _phase;

    /// <summary>Gets the states in cycling order. Use a unique, nonempty identifier for each state.</summary>
    public AvaloniaList<ActionSwapState> States { get; } = [];

    /// <summary>Gets the visible phase label, which may be empty while the pill shows only its spinner.</summary>
    protected string DisplayLabel => Phase switch
    {
        ActionButtonState.Pending => _pendingState?.PendingLabel ?? string.Empty,
        ActionButtonState.Failure => FailureLabel,
        _ => ActiveState?.Label ?? string.Empty
    };

    /// <inheritdoc />
    protected override bool IsEnabledCore => base.IsEnabledCore && States is { Count: >= 2 };

    #endregion

    #region 公共事件定义

    /// <summary>Raised after a successful activation or an automatic advancement commits a state.</summary>
    public event EventHandler<ActionSwapState>? ValueChanged;

    /// <summary>Raised after the operation fails and the retry presentation is applied.</summary>
    public event EventHandler<Exception>? ActionFailed;

    #endregion

    private static readonly TimeSpan MinimumWorkingTime = TimeSpan.FromMilliseconds(450);
    private static readonly TimeSpan FailureHoldTime = TimeSpan.FromMilliseconds(1800);
    private readonly ButtonActionRun _actionRun = new();
    private ActionSwapState? _pendingState;
    private IDisposable? _timer;
    private bool _committing;

    protected AbstractActionSwap()
    {
        States.CollectionChanged += OnStatesChanged;
        PseudoClasses.Set(":empty", true);
        UpdateIsEffectivelyEnabled();
    }

    protected override async void OnClick()
    {
        if (_actionRun.IsRunning || !IsEffectivelyEnabled ||
            ActiveState is not { } current || NextState() is not { } next)
        {
            return;
        }

        StopTimer();
        using var execution = _actionRun.Begin();
        var token = execution.Token;
        Exception? failure = null;
        try
        {
            base.OnClick();
            if (!token.IsCancellationRequested && Action?.Invoke(next, current, token) is { } pending)
            {
                var started = Stopwatch.GetTimestamp();
                if (!token.IsCancellationRequested)
                {
                    _pendingState = next;
                    SetPhase(ActionButtonState.Pending);
                }
                try
                {
                    await pending.WaitAsync(token);
                }
                catch (Exception error) when (!token.IsCancellationRequested)
                {
                    failure = error;
                }

                var remaining = MinimumWorkingTime - Stopwatch.GetElapsedTime(started);
                if (remaining > TimeSpan.Zero)
                {
                    await Task.Delay(remaining, token);
                }
            }
        }
        catch (Exception error)
        {
            failure = error;
        }

        if (!_actionRun.Complete(execution))
        {
            return;
        }

        _pendingState = null;
        if (failure is not null)
        {
            SetPhase(ActionButtonState.Failure);
            SetTimer(FailureHoldTime, () =>
            {
                SetPhase(ActionButtonState.Idle);
                ScheduleHold();
            });
            ActionFailed?.Invoke(this, failure);
            return;
        }

        Commit(next);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ScheduleHold();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopTimer();
        _pendingState = null;
        _actionRun.Cancel();
        SetPhase(ActionButtonState.Idle);
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == ValueProperty || change.Property == DefaultValueProperty) && !_committing)
        {
            RefreshSelection();
        }
        else if (change.Property == FailureLabelProperty && Phase == ActionButtonState.Failure)
        {
            RefreshPresentation();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SwapAutomationPeer(this);

    /// <summary>Updates the desktop presentation when the effective label, state or phase changes.</summary>
    protected virtual void OnPresentationChanged()
    {
    }

    private ActionSwapState? NextState()
    {
        if (States.Count < 2 || ActiveState is not { } current)
        {
            return null;
        }
        var index = States.IndexOf(current);
        return States[(index + 1) % States.Count];
    }

    private void OnStatesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        RefreshSelection(collectionChanged: true);

    private void RefreshSelection(bool collectionChanged = false)
    {
        if (States is null)
        {
            return;
        }

        var state = ResolveSelection();
        if (!collectionChanged && state == ActiveState)
        {
            return;
        }

        StopTimer();
        _pendingState = null;
        _actionRun.Cancel();
        SetAndRaise(ActiveStateProperty, ref _activeState, state);
        PseudoClasses.Set(":empty", state is null);
        UpdateIsEffectivelyEnabled();
        SetPhase(ActionButtonState.Idle);
        ScheduleHold();
    }

    private ActionSwapState? ResolveSelection()
    {
        var id = Value ?? DefaultValue;
        return (id is null ? null : States.FirstOrDefault(item => item.Id == id)) ?? States.FirstOrDefault();
    }

    private void Commit(ActionSwapState next)
    {
        _committing = true;
        try
        {
            SetCurrentValue(ValueProperty, next.Id);
            SetAndRaise(ActiveStateProperty, ref _activeState, ResolveSelection());
        }
        finally
        {
            _committing = false;
        }

        SetPhase(ActionButtonState.Idle);
        ScheduleHold();
        ValueChanged?.Invoke(this, next);
    }

    private void SetPhase(ActionButtonState phase)
    {
        SetAndRaise(PhaseProperty, ref _phase, phase);
        PseudoClasses.Set(":action-pending", Phase == ActionButtonState.Pending);
        PseudoClasses.Set(":action-failed", Phase == ActionButtonState.Failure);
        RefreshPresentation();
    }

    private void RefreshPresentation()
    {
        SetCurrentValue(AutomationProperties.NameProperty, DisplayLabel.Length == 0 ? ActiveState?.Label : DisplayLabel);
        SetCurrentValue(AutomationProperties.ItemStatusProperty, Phase == ActionButtonState.Pending
            ? _pendingState?.PendingLabel ?? "Working"
            : Phase == ActionButtonState.Failure ? FailureLabel : null);
        OnPresentationChanged();
    }

    private void ScheduleHold()
    {
        StopTimer();
        if (this.IsAttachedToVisualTree() && Phase == ActionButtonState.Idle && !_actionRun.IsRunning &&
            ActiveState is { HoldFor: var duration } && duration > TimeSpan.Zero && NextState() is not null)
        {
            SetTimer(duration, () =>
            {
                if (NextState() is { } next)
                {
                    Commit(next);
                }
            });
        }
    }

    private void SetTimer(TimeSpan duration, Action callback)
    {
        StopTimer();
        if (this.IsAttachedToVisualTree())
        {
            _timer = DispatcherTimer.RunOnce(() =>
            {
                _timer = null;
                callback();
            }, duration);
        }
    }

    private void StopTimer()
    {
        _timer?.Dispose();
        _timer = null;
    }
    private sealed class SwapAutomationPeer(AbstractActionSwap owner) : ButtonAutomationPeer(owner)
    {
        protected override bool IsEnabledCore() => owner.Phase != ActionButtonState.Pending && base.IsEnabledCore();
    }
}
