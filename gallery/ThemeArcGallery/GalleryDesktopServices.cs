using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace ThemeArcGallery;

/// <summary>Desktop operations available to examples and the Gallery shell.</summary>
public interface IGalleryDesktopServices
{
    IGalleryScreenColorSampler? ScreenColorSampler => null;

    Task<bool> CopyTextAsync(TopLevel owner, string text, CancellationToken cancellationToken);

    Task<IReadOnlyList<IStorageFile>> PickFilesAsync(TopLevel owner, bool allowMultiple, CancellationToken cancellationToken);

    Task<bool> OpenReferenceAsync(TopLevel owner, Uri reference, CancellationToken cancellationToken);
}

/// <summary>Backend that presents its color sampler and returns the user's selection.</summary>
public interface IGalleryScreenColorSampler
{
    Task<Color?> PickAsync(CancellationToken cancellationToken);
}

/// <summary>Resolves desktop services from the Window associated with the active example.</summary>
public sealed class GalleryDesktopServices(IGalleryScreenColorSampler? screenColorSampler = null) : IGalleryDesktopServices
{
    public IGalleryScreenColorSampler? ScreenColorSampler { get; } = screenColorSampler;

    public async Task<bool> CopyTextAsync(TopLevel owner, string text, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (owner.Clipboard is not { } clipboard)
        {
            return false;
        }

        await clipboard.SetTextAsync(text);
        cancellationToken.ThrowIfCancellationRequested();
        return true;
    }

    public async Task<IReadOnlyList<IStorageFile>> PickFilesAsync(
        TopLevel owner, bool allowMultiple, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var picker = owner.StorageProvider;
        if (!picker.CanOpen)
        {
            return [];
        }

        var files = await picker.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Choose files",
            AllowMultiple = allowMultiple
        });
        if (cancellationToken.IsCancellationRequested)
        {
            foreach (var file in files)
            {
                file.Dispose();
            }
            cancellationToken.ThrowIfCancellationRequested();
        }
        return files;
    }

    public async Task<bool> OpenReferenceAsync(TopLevel owner, Uri reference, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var opened = await owner.Launcher.LaunchUriAsync(reference);
        cancellationToken.ThrowIfCancellationRequested();
        return opened;
    }
}
