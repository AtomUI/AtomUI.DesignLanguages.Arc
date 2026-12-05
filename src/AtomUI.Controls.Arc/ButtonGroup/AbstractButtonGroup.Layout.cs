namespace AtomUI.Controls.Arc;

public abstract partial class AbstractButtonGroup
{
    /// <summary>Resolves label folding from the natural width and the content viewport in device-independent units.</summary>
    protected bool ShouldCollapseLabels(double viewportWidth, double expandedWidth) =>
        CollapseLabels && Orientation == Avalonia.Layout.Orientation.Horizontal &&
        expandedWidth - viewportWidth > 0.01;
}
