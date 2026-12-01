using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Installs label motion on a slot in the Arc button template.</summary>
public sealed class ArcButtonLabelSlot
{
    public static readonly AttachedProperty<bool> AnimateLabelProperty =
        AvaloniaProperty.RegisterAttached<ArcButtonLabelSlot, Grid, bool>("AnimateLabel");

    private static readonly ConditionalWeakTable<Grid, ArcButtonContentMotion> Sessions = new();

    static ArcButtonLabelSlot()
    {
        AnimateLabelProperty.Changed.AddClassHandler<Grid>((slot, _) =>
        {
            if (GetAnimateLabel(slot))
            {
                slot.AttachedToVisualTree += Attach;
                if (slot.IsAttachedToVisualTree())
                {
                    EnsureMotion(slot);
                }
            }
            else
            {
                slot.AttachedToVisualTree -= Attach;
                if (Sessions.TryGetValue(slot, out var motion))
                {
                    motion.Dispose();
                    Sessions.Remove(slot);
                }
            }
        });
    }

    private ArcButtonLabelSlot()
    {
    }

    public static bool GetAnimateLabel(Grid target) => target.GetValue(AnimateLabelProperty);

    public static void SetAnimateLabel(Grid target, bool enabled) => target.SetValue(AnimateLabelProperty, enabled);

    private static void Attach(object? sender, VisualTreeAttachmentEventArgs e) => EnsureMotion((Grid)sender!);

    private static void EnsureMotion(Grid slot)
    {
        if (slot.TemplatedParent is not Button button)
        {
            return;
        }

        Sessions.GetValue(slot, grid =>
        {
            var children = grid.GetVisualDescendants().ToArray();
            var layer = children.OfType<Border>().Single(child => child.Name == "ArcButtonActiveLabelLayer");
            var active = children.OfType<ContentPresenter>().Single(child => child.Name == "PART_ContentPresenter");
            var exit = children.OfType<ContentPresenter>().Single(child => child.Name == "ArcButtonExitPresenter");
            return new ArcButtonContentMotion(button, grid, layer, active, exit);
        });
    }
}
