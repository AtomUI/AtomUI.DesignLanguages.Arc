using Avalonia;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>The visible phases of an asynchronous Arc button action.</summary>
public enum ArcButtonActionState
{
    Ready,
    Working,
    Succeeded,
    Failed,
    Cancelled
}

/// <summary>Connects a standard button's activation to one cancellable operation and its feedback.</summary>
public sealed class ArcButtonAction : IDisposable
{
    private readonly Button _button;
    private readonly Func<CancellationToken, Task<bool>> _execute;
    private readonly Action<ArcButtonActionState> _present;
    private readonly TimeSpan _feedbackDuration;
    private CancellationTokenSource? _request;
    private bool _disposed;

    /// <summary>Uses a zero feedback duration to leave the result visible until another activation.</summary>
    public ArcButtonAction(Button button, Func<CancellationToken, Task<bool>> execute,
        Action<ArcButtonActionState> present, TimeSpan feedbackDuration = default, bool activateOnClick = true)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(execute);
        ArgumentNullException.ThrowIfNull(present);
        ArgumentOutOfRangeException.ThrowIfLessThan(feedbackDuration, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(feedbackDuration.TotalMilliseconds, uint.MaxValue - 1);
        _button = button;
        _execute = execute;
        _present = present;
        _feedbackDuration = feedbackDuration;
        Show(ArcButtonActionState.Ready);
        if (activateOnClick)
        {
            button.Click += HandleClick;
        }
        button.DetachedFromVisualTree += HandleDetached;
    }

    /// <summary>Cancels the pending operation or its feedback timer.</summary>
    public void Cancel()
    {
        if (StopRequest())
        {
            Show(ArcButtonActionState.Cancelled);
        }
    }

    private async void HandleClick(object? sender, RoutedEventArgs args) => await ActivateAsync();

    /// <summary>Activates the operation on the UI thread, including when a gesture supplies the activation.</summary>
    public async Task ActivateAsync()
    {
        if (_disposed || _button.IsLoading || !_button.IsEffectivelyEnabled)
        {
            return;
        }

        StopRequest();
        using var request = new CancellationTokenSource();
        _request = request;
        Show(ArcButtonActionState.Working);
        try
        {
            var result = await ExecuteAsync(request.Token);
            if (!ReferenceEquals(_request, request))
            {
                return;
            }

            Show(result);
            if (_feedbackDuration > TimeSpan.Zero && result != ArcButtonActionState.Cancelled)
            {
                await Task.Delay(_feedbackDuration, request.Token);
                if (ReferenceEquals(_request, request))
                {
                    Show(ArcButtonActionState.Ready);
                }
            }
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(_request, request))
            {
                _request = null;
            }
        }
    }

    private async Task<ArcButtonActionState> ExecuteAsync(CancellationToken cancellation)
    {
        try
        {
            return await _execute(cancellation) ? ArcButtonActionState.Succeeded : ArcButtonActionState.Failed;
        }
        catch (OperationCanceledException)
        {
            return ArcButtonActionState.Cancelled;
        }
        catch (Exception)
        {
            return ArcButtonActionState.Failed;
        }
    }

    private void Show(ArcButtonActionState state)
    {
        if (state == ArcButtonActionState.Working)
        {
            _button.IsLoading = true;
        }

        _present(state);
        if (state != ArcButtonActionState.Working)
        {
            _button.IsLoading = false;
        }
    }

    private bool StopRequest()
    {
        var request = _request;
        _request = null;
        request?.Cancel();
        return request is not null;
    }

    private void HandleDetached(object? sender, VisualTreeAttachmentEventArgs args)
    {
        StopRequest();
        Show(ArcButtonActionState.Ready);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _button.Click -= HandleClick;
        _button.DetachedFromVisualTree -= HandleDetached;
        StopRequest();
        _button.IsLoading = false;
    }
}
