namespace AtomUI.Controls.Arc;

/// <summary>The presentation phase of an <see cref="AbstractActionButton" />.</summary>
public enum ActionButtonState
{
    /// <summary>The action is ready.</summary>
    Idle,

    /// <summary>The action is running.</summary>
    Pending,

    /// <summary>The action finished successfully.</summary>
    Success,

    /// <summary>The action failed and is ready to be retried.</summary>
    Failure
}
