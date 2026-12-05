namespace AtomUI.Controls.Arc;

internal sealed class ButtonActionRun
{
    private CancellationTokenSource? _current;

    internal bool IsRunning => _current is not null;

    internal CancellationTokenSource Begin() => _current = new CancellationTokenSource();

    internal bool Complete(CancellationTokenSource execution)
    {
        if (_current != execution)
        {
            return false;
        }

        _current = null;
        return true;
    }

    internal CancellationTokenSource? Abandon()
    {
        var execution = _current;
        _current = null;
        return execution;
    }

    internal void Cancel() => Abandon()?.Cancel();
}
