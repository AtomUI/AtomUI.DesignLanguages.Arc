using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Data;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Button = Avalonia.Controls.Button;

namespace AtomUI.Controls.Arc;

/// <summary>Shares asynchronous action state and activation semantics across Arc button platforms.</summary>
[PseudoClasses(":action-pending")]
public abstract class AbstractActionButton : Button
{
    #region 公共属性定义

    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<AbstractActionButton, string>(nameof(Label), string.Empty);

    public static readonly StyledProperty<string> PendingLabelProperty =
        AvaloniaProperty.Register<AbstractActionButton, string>(nameof(PendingLabel), "Saving");

    public static readonly StyledProperty<string> SuccessLabelProperty =
        AvaloniaProperty.Register<AbstractActionButton, string>(nameof(SuccessLabel), "Saved");

    public static readonly StyledProperty<int> ResetAfterMsProperty =
        AvaloniaProperty.Register<AbstractActionButton, int>(nameof(ResetAfterMs), 2400);

    public static readonly StyledProperty<Func<CancellationToken, Task>?> ActionProperty =
        AvaloniaProperty.Register<AbstractActionButton, Func<CancellationToken, Task>?>(nameof(Action));

    public static readonly DirectProperty<AbstractActionButton, ActionButtonState> StateProperty =
        AvaloniaProperty.RegisterDirect<AbstractActionButton, ActionButtonState>(nameof(State), button => button.State);

    /// <summary>Gets or sets the idle label and default accessible name.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the label shown while the action runs.</summary>
    public string PendingLabel
    {
        get => GetValue(PendingLabelProperty);
        set => SetValue(PendingLabelProperty, value);
    }

    /// <summary>Gets or sets the label shown after a successful run.</summary>
    public string SuccessLabel
    {
        get => GetValue(SuccessLabelProperty);
        set => SetValue(SuccessLabelProperty, value);
    }

    /// <summary>Gets or sets the outcome duration in milliseconds. A nonpositive value keeps the feedback until the next activation.</summary>
    public int ResetAfterMs
    {
        get => GetValue(ResetAfterMsProperty);
        set => SetValue(ResetAfterMsProperty, value);
    }

    /// <summary>Gets or sets the async action. The token cancels when the button leaves the visual tree.</summary>
    public Func<CancellationToken, Task>? Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    private ActionButtonState _state;

    /// <summary>Gets the current phase.</summary>
    public ActionButtonState State => _state;

    /// <summary>The label of the current phase.</summary>
    protected virtual string DisplayLabel => State switch
    {
        ActionButtonState.Pending => PendingLabel,
        ActionButtonState.Success => SuccessLabel,
        _ => Label
    };

    /// <summary>Gets whether the action shows a pending phase while it runs.</summary>
    protected virtual bool ShowsPendingState => true;

    /// <summary>Gets the phase presented after an unsuccessful action.</summary>
    protected virtual ActionButtonState FailureState => ActionButtonState.Idle;

    #endregion

    #region 公共事件定义

    /// <summary>Occurs after an action throws and the failure presentation has been applied.</summary>
    public event EventHandler<Exception>? ActionFailed;

    #endregion

    private readonly ButtonActionRun _actionRun = new();
    private IDisposable? _reset;

    protected AbstractActionButton()
    {
        this.Bind(AutomationProperties.NameProperty, this.GetObservable(LabelProperty), BindingPriority.Style);
    }

    protected override async void OnClick()
    {
        if (_actionRun.IsRunning || !IsEffectivelyEnabled)
        {
            return;
        }

        if (ResolveAction() is not { } action)
        {
            base.OnClick();
            return;
        }

        _reset?.Dispose();
        _reset = null;
        using var execution = _actionRun.Begin();
        if (ShowsPendingState)
        {
            SetState(ActionButtonState.Pending);
        }

        Exception? failure = null;
        try
        {
            base.OnClick();
            if (!execution.IsCancellationRequested)
            {
                await action(execution.Token);
            }
        }
        catch (Exception exception)
        {
            failure = exception;
        }

        if (!_actionRun.Complete(execution))
        {
            return;
        }

        if (failure is not null)
        {
            Complete(FailureState);
            ActionFailed?.Invoke(this, failure);
            return;
        }

        Complete(ActionButtonState.Success);
        OnActionSucceeded();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _reset?.Dispose();
        _reset = null;
        var execution = _actionRun.Abandon();
        SetState(ActionButtonState.Idle);
        // Signal after the control has relinquished ownership of the operation.
        execution?.Cancel();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelProperty || change.Property == PendingLabelProperty ||
            change.Property == SuccessLabelProperty)
        {
            UpdatePresentation();
        }
    }

    /// <summary>Resolves the operation for the current activation.</summary>
    protected virtual Func<CancellationToken, Task>? ResolveAction() => Action;

    /// <summary>Reports a successful operation after its feedback has been presented.</summary>
    protected virtual void OnActionSucceeded()
    {
    }

    /// <summary>Updates the platform presentation after the state or one of its labels changes.</summary>
    protected virtual void OnPresentationChanged()
    {
    }

    private void Complete(ActionButtonState state)
    {
        if (state != ActionButtonState.Idle && ResetAfterMs > 0)
        {
            _reset = DispatcherTimer.RunOnce(() =>
            {
                _reset = null;
                SetState(ActionButtonState.Idle);
            }, TimeSpan.FromMilliseconds(ResetAfterMs));
        }
        SetState(state, refresh: state != ActionButtonState.Idle);
    }

    private void SetState(ActionButtonState state, bool refresh = false)
    {
        if (SetAndRaise(StateProperty, ref _state, state) || refresh)
        {
            PseudoClasses.Set(":action-pending", State == ActionButtonState.Pending);
            UpdatePresentation();
        }
    }

    /// <summary>Updates the accessible item status and the visible feedback.</summary>
    protected void UpdatePresentation()
    {
        SetCurrentValue(AutomationProperties.ItemStatusProperty, State == ActionButtonState.Idle ? null : DisplayLabel);
        OnPresentationChanged();
    }
}
