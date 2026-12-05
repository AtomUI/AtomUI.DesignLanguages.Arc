using Avalonia.Controls;

namespace AtomUI.Controls.Themes.Arc;

// Lucide glyphs used in the ArcUI demo. See Licenses/Lucide.txt.
public static partial class ArcIcons
{
    public static PathIcon UndoTurn() => Create(
        "M9 14 4 9l5-5 M4 9h10.5a5.5 5.5 0 0 1 5.5 5.5a5.5 5.5 0 0 1-5.5 5.5H11", 1.75);

    public static PathIcon RedoTurn() => Create(
        "M15 14l5-5-5-5 M20 9H9.5A5.5 5.5 0 0 0 4 14.5A5.5 5.5 0 0 0 9.5 20H13", 1.75);

    public static PathIcon CommentBubble() => Create(
        "M2.992 16.342a2 2 0 0 1 .094 1.167l-1.065 3.29a1 1 0 0 0 1.236 1.168l3.413-.998a2 2 0 0 1 1.099.092 10 10 0 1 0-4.777-4.719", 1.75);

    public static PathIcon HorizontalLink() => Create(
        "M9 17H7A5 5 0 0 1 7 7h2 M15 7h2a5 5 0 1 1 0 10h-2 M8 12h8", 1.75);

    public static PathIcon Play() => Create(
        "M5 5a2 2 0 0 1 3.008-1.728l11.997 6.998a2 2 0 0 1 .003 3.458l-12 7A2 2 0 0 1 5 19z", 1.75);

    public static PathIcon Stop() => Create(
        "M5 3h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2Z", 1.75);

    public static PathIcon ZoomIn() => Create(
        "M3 11a8 8 0 1 0 16 0 8 8 0 1 0-16 0Z M21 21l-4.35-4.35 M11 8v6 M8 11h6", 1.75);

    public static PathIcon ZoomOut() => Create(
        "M3 11a8 8 0 1 0 16 0 8 8 0 1 0-16 0Z M21 21l-4.35-4.35 M8 11h6", 1.75);

    public static PathIcon Scan() => Create(
        "M3 7V5a2 2 0 0 1 2-2h2 M17 3h2a2 2 0 0 1 2 2v2 M21 17v2a2 2 0 0 1-2 2h-2 M7 21H5a2 2 0 0 1-2-2v-2", 1.75);

    public static PathIcon Lock() => Create(
        "M5 11h14a2 2 0 0 1 2 2v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-7a2 2 0 0 1 2-2Z M7 11V7a5 5 0 0 1 10 0v4", 1.75);

    public static PathIcon EyeOff() => Create(
        "M10.733 5.076a10.744 10.744 0 0 1 11.205 6.575 1 1 0 0 1 0 .696 10.747 10.747 0 0 1-1.444 2.49 " +
        "M14.084 14.158a3 3 0 0 1-4.242-4.242 M17.479 17.499a10.75 10.75 0 0 1-15.417-5.151 1 1 0 0 1 0-.696 10.75 10.75 0 0 1 4.446-5.143 M2 2l20 20", 1.75);

    public static PathIcon Pin() => Create(
        "M12 17v5 M9 10.76a2 2 0 0 1-1.11 1.79l-1.78.9A2 2 0 0 0 5 15.24V16a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1v-.76a2 2 0 0 0-1.11-1.79l-1.78-.9A2 2 0 0 1 15 10.76V7a1 1 0 0 1 1-1 2 2 0 0 0 0-4H8a2 2 0 0 0 0 4 1 1 0 0 1 1 1z", 1.75);

    public static PathIcon ArchiveBox() => Create(
        "M3 3h18a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1Z M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8 M10 12h4", 1.75);

    public static PathIcon Trash() => Create(
        "M10 11v6 M14 11v6 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M3 6h18 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2", 1.75);
}
