using Avalonia.Controls;

namespace AtomUI.Controls.Themes.Arc;

// Lucide glyphs used in the ArcUI demo. See Licenses/Lucide.txt.
public static partial class ArcIcons
{
    public static PathIcon Reply() => Create("M20 18v-2a4 4 0 0 0-4-4H4 M9 17l-5-5 5-5", 1.75);

    public static PathIcon ForwardTurn() => Create("M15 17l5-5-5-5 M4 18v-2a4 4 0 0 1 4-4h12", 1.75);

    public static PathIcon ClockThree() => Create(
        "M2 12a10 10 0 1 0 20 0 10 10 0 1 0-20 0Z M12 6v6h4", 1.75);

    public static PathIcon Download() => Create(
        "M12 15V3 M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4 M7 10l5 5 5-5", 1.75);

    public static PathIcon PencilLine() => Create(
        "M13 21h8 M15 5l4 4 M21.174 6.812a1 1 0 0 0-3.986-3.987L3.842 16.174a2 2 0 0 0-.5.83l-1.321 4.352a.5.5 0 0 0 .623.622l4.353-1.32a2 2 0 0 0 .83-.497z", 1.75);

    public static PathIcon Globe() => Create(
        "M2 12a10 10 0 1 0 20 0 10 10 0 1 0-20 0Z M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20 M2 12h20", 1.75);
}
