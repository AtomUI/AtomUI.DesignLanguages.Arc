using Avalonia.Controls;

namespace AtomUI.Controls.Themes.Arc;

// Lucide glyphs used in the ArcUI Action swap demo. See Licenses/Lucide.txt.
public static partial class ArcIcons
{
    public static PathIcon UserPlus() => Create(
        "M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2 M5 7a4 4 0 1 0 8 0 4 4 0 1 0-8 0Z M19 8v6 M22 11h-6", 2);

    public static PathIcon Send() => Create(
        "M14.536 21.686a.5.5 0 0 0 .937-.024l6.5-19a.496.496 0 0 0-.635-.635l-19 6.5a.5.5 0 0 0-.024.937l7.93 3.18a2 2 0 0 1 1.112 1.11z M21.854 2.147l-10.94 10.939", 2);
}
