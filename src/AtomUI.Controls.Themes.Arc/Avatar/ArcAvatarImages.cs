using AtomUI.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Controls.Themes.Arc;

/// <summary>Creates image sources for Arc avatars.</summary>
public static class ArcAvatarImages
{
    /// <summary>
    /// Borrows a drawing for an avatar. Call this on the drawing's thread, after setting its geometry and viewbox.
    /// The returned source uses those intrinsic dimensions for its lifetime and paints the original vector drawing.
    /// </summary>
    public static BorrowedImageSource BorrowDrawing(DrawingImage drawing, string? displayName = null)
    {
        ArgumentNullException.ThrowIfNull(drawing);
        return new BorrowedImageSource(new SizedDrawing(drawing), displayName);
    }

    private sealed class SizedDrawing(DrawingImage drawing) : IImage
    {
        // AtomUI 6.3.1 queries the source size on its loader thread. Vector painting still occurs on the UI thread.
        public Size Size { get; } = drawing.Size;

        public void Draw(DrawingContext context, Rect sourceRect, Rect destRect) =>
            context.DrawImage(drawing, sourceRect, destRect);
    }
}
