using Avalonia.Controls;

namespace AtomUI.Controls.Arc;

/// <summary>A state in the ordered cycle of an ActionSwap button.</summary>
public sealed class ActionSwapState
{
    /// <summary>Gets the unique identifier used by the button's Value.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the state label and accessible name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the optional leading glyph. The button owns the glyph while it presents it.</summary>
    public PathIcon? Icon { get; init; }

    /// <summary>Gets the state's visual tone.</summary>
    public ActionSwapTone Tone { get; init; }

    /// <summary>Gets the label shown while entering this state. An empty value folds the pill down to its spinner.</summary>
    public string? PendingLabel { get; init; }

    /// <summary>Gets the optional delay before automatically advancing from this state.</summary>
    public TimeSpan HoldFor { get; init; }
}
