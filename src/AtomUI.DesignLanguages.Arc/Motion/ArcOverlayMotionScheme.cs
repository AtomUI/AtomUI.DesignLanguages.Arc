using AtomUI.Animations;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.DesignLanguages.Arc;

internal sealed class ArcOverlayMotionScheme : MotionScheme
{
    private static readonly TimeSpan MenuExit = TimeSpan.FromMilliseconds(130);
    private static readonly MotionSlot[] EnterSlots =
    [
        MotionSlot.DialogOpen, MotionSlot.PopoverOpen, MotionSlot.SelectOpen, MotionSlot.DropdownOpen,
        MotionSlot.SubMenuOpen, MotionSlot.HorizontalMenuOpen, MotionSlot.NavigationMenuOpen,
        MotionSlot.TooltipOpen, MotionSlot.OverlayMaskOpen
    ];
    private static readonly MotionSlot[] ExitSlots =
    [
        MotionSlot.DialogClose, MotionSlot.PopoverClose, MotionSlot.SelectClose, MotionSlot.DropdownClose,
        MotionSlot.SubMenuClose, MotionSlot.HorizontalMenuClose, MotionSlot.NavigationMenuClose,
        MotionSlot.TooltipClose, MotionSlot.OverlayMaskClose
    ];

    internal static ResourceDictionary CreateOverrides(ArcMotionMode mode)
    {
        var values = new ResourceDictionary();
        if (mode == ArcMotionMode.Standard)
        {
            return values;
        }

        foreach (var slot in EnterSlots)
        {
            values[slot] = mode == ArcMotionMode.Off ? null : new FadeInMotion
            {
                Duration = ArcMotionPresets.Instant, Easing = ArcMotionPresets.CreateEnterEasing()
            };
        }
        foreach (var slot in ExitSlots)
        {
            values[slot] = mode == ArcMotionMode.Off ? null : new FadeOutMotion
            {
                Duration = ArcMotionPresets.Instant, Easing = ArcMotionPresets.CreateStandardEasing()
            };
        }
        return values;
    }

    internal static (AbstractMotion Open, AbstractMotion Close) CreateSelectMorph() =>
        (new AnchoredSurfaceMotion(true, .86, 7, ArcMotionPresets.Fast, ArcMotionPresets.MorphVisualDuration),
         new AnchoredSurfaceMotion(false, .90, 3, ArcMotionPresets.Fast));

    public override bool TryGetMotion(MotionSlot slot, in DesignVariant variant, out AbstractMotion? motion)
    {
        motion = slot switch
        {
            MotionSlot.DialogOpen => new SurfaceMotion(true, 0.96, new Vector(0, 8), ArcMotionPresets.Fast),
            MotionSlot.DialogClose => new SurfaceMotion(false, 0.98, new Vector(0, 4), ArcMotionPresets.Fast),
            MotionSlot.PopoverOpen or MotionSlot.SelectOpen or MotionSlot.DropdownOpen or
                MotionSlot.SubMenuOpen or MotionSlot.HorizontalMenuOpen or MotionSlot.NavigationMenuOpen =>
                new AnchoredSurfaceMotion(true, 0.97, 5, ArcMotionPresets.Fast),
            MotionSlot.PopoverClose or MotionSlot.SelectClose =>
                new AnchoredSurfaceMotion(false, 0.98, 2.5, ArcMotionPresets.Fast),
            MotionSlot.DropdownClose or MotionSlot.SubMenuClose or MotionSlot.HorizontalMenuClose or
                MotionSlot.NavigationMenuClose => new AnchoredSurfaceMotion(false, 0.985, 2.5, MenuExit),
            MotionSlot.TooltipOpen => new AnchoredSurfaceMotion(true, 0.97, 3, ArcMotionPresets.Fast, ArcMotionPresets.Fast),
            MotionSlot.TooltipClose => new AnchoredSurfaceMotion(false, 0.98, 0, ArcMotionPresets.Instant),
            MotionSlot.OverlayMaskOpen => new FadeInMotion
            {
                Duration = ArcMotionPresets.Standard, Easing = ArcMotionPresets.CreateEnterEasing()
            },
            MotionSlot.OverlayMaskClose => new FadeOutMotion
            {
                Duration = ArcMotionPresets.Fast, Easing = ArcMotionPresets.CreateStandardEasing()
            },
            _ => null
        };
        return motion is not null;
    }

    private sealed class AnchoredSurfaceMotion(bool entering, double scale, double distance, TimeSpan fade, TimeSpan? movement = null)
        : SurfaceMotion(entering, scale, new Vector(0, -distance), fade, movement), IPlacementAwareMotion
    {
        public bool RequiresPositionedAnchorForEntry => true;

        public AbstractMotion Resolve(PlacementMotionContext geometry, RelativePoint? retainedOrigin)
        {
            var direction = geometry.Placement switch
            {
                PlacementMode.Top or PlacementMode.TopEdgeAlignedLeft or PlacementMode.TopEdgeAlignedRight => new Vector(0, 1),
                PlacementMode.Left or PlacementMode.LeftEdgeAlignedBottom or PlacementMode.LeftEdgeAlignedTop => new Vector(1, 0),
                PlacementMode.Right or PlacementMode.RightEdgeAlignedBottom or PlacementMode.RightEdgeAlignedTop => new Vector(-1, 0),
                _ => new Vector(0, -1)
            };
            direction = new Vector(geometry.HorizontalFlipped ? -direction.X : direction.X,
                geometry.VerticalFlipped ? -direction.Y : direction.Y);
            var resolved = (AnchoredSurfaceMotion)MemberwiseClone();
            resolved.Offset = direction * distance;
            resolved.Origin ??= retainedOrigin ?? new RelativePoint((1 + direction.X) / 2, (1 + direction.Y) / 2,
                RelativeUnit.Relative);
            return resolved;
        }
    }

    private class SurfaceMotion(bool entering, double scale, Vector offset, TimeSpan fadeDuration, TimeSpan? movement = null)
        : AbstractMotion
    {
        protected Vector Offset { get; set; } = offset;

        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            AbstractMotion fade = entering ? new FadeInMotion() : new FadeOutMotion();
            fade.Duration = fadeDuration;
            fade.Easing = entering ? ArcMotionPresets.CreateEnterEasing() : ArcMotionPresets.CreateStandardEasing();
            var move = new SurfaceTransform(entering, scale, Offset)
            {
                Duration = entering ? movement ?? ArcMotionPresets.CssSpringDuration : fadeDuration,
                Easing = entering && movement is null ? ArcMotionPresets.CssSpring : ArcMotionPresets.CreateStandardEasing()
            };
            builder.Parallel([fade, move]);
        }
    }

    private sealed class SurfaceTransform(bool entering, double scale, Vector offset) : AbstractMotion
    {
        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            if (entering)
            {
                builder.Scale.From(scale).To(1);
                builder.TranslateX.From(offset.X).To(0);
                builder.TranslateY.From(offset.Y).To(0);
            }
            else
            {
                builder.Scale.FromCurrent().To(scale);
                builder.TranslateX.FromCurrent().To(offset.X);
                builder.TranslateY.FromCurrent().To(offset.Y);
            }
        }
    }
}
