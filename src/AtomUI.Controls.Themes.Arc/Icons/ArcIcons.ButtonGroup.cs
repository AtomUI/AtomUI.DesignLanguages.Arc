using Avalonia.Controls;

namespace AtomUI.Controls.Themes.Arc;

public static partial class ArcIcons
{
    /// <summary>Creates the Lucide link used by the Share action.</summary>
    public static PathIcon Link() => Create(
        "M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71 " +
        "M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71", 1.75);

    /// <summary>Creates the Lucide copy-plus for the Duplicate action.</summary>
    public static PathIcon Duplicate() => Create(
        "M15 12v6 M12 15h6 M10 8h10a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H10a2 2 0 0 1-2-2V10a2 2 0 0 1 2-2Z " +
        "M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2", 1.75);

    /// <summary>Creates the Lucide archive for the Archive action.</summary>
    public static PathIcon Archive() => Create(
        "M3 3h18a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1Z " +
        "M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8 M10 12h4", 1.75);

    /// <summary>Creates the Lucide archive-restore for the Restore action.</summary>
    public static PathIcon RestoreArchive() => Create(
        "M3 3h18a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1Z " +
        "M4 8v11a2 2 0 0 0 2 2h2 M20 8v11a2 2 0 0 1-2 2h-2 M9 15l3-3 3 3 M12 12v9", 1.75);

    /// <summary>Creates the Lucide minus for decrement actions.</summary>
    public static PathIcon Minus() => Create("M5 12h14", 1.75);

    /// <summary>Creates the Lucide save for the Save action.</summary>
    public static PathIcon Save() => Create(
        "M15.2 3a2 2 0 0 1 1.4.6l3.8 3.8a2 2 0 0 1 .6 1.4V19a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2Z " +
        "M17 21v-7a1 1 0 0 0-1-1H8a1 1 0 0 0-1 1v7 M7 3v4a1 1 0 0 0 1 1h7", 1.75);

    /// <summary>Creates the Lucide eye for the Preview action.</summary>
    public static PathIcon Preview() => Create(
        "M2.062 12.348a1 1 0 0 1 0-.696 10.75 10.75 0 0 1 19.876 0 1 1 0 0 1 0 .696 10.75 10.75 0 0 1-19.876 0 " +
        "M15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0", 1.75);

    /// <summary>Creates the Lucide pencil for the Edit action.</summary>
    public static PathIcon Edit() => Create(
        "M21.174 6.812a1 1 0 0 0-3.986-3.987L3.842 16.174a2 2 0 0 0-.5.83l-1.321 4.352a.5.5 0 0 0 .623.622l4.353-1.32a2 2 0 0 0 .83-.497Z " +
        "M15 5l4 4", 1.75);
}
