using System.Collections.Concurrent;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcFileDropShowcaseTests
{
    [AvaloniaFact]
    public async Task ZoneDistinguishesDragDataAndClearsOnlyOnActualLeave()
    {
        using var fixture = new FilesFixture();
        using var scene = new GalleryScenario("file-dropzone");
        var zone = Assert.Single(scene.Controls<UploadDropZone>());
        using var file = await fixture.OpenAsync(scene.Window, "draft.md", 120);
        var data = Transfer(file);
        Assert.Equal(DragDropEffects.Copy, Raise(zone, DragDrop.DragEnterEvent, data, zone.Bounds.Center));
        Assert.Equal(UploadDragState.Accepting, zone.DragState);
        scene.Flush();
        Assert.True(scene.Shows("Release to check these files"));

        Raise(zone, DragDrop.DragLeaveEvent, data, new Point(zone.Bounds.Width - 1, zone.Bounds.Height / 2));
        Assert.Equal(UploadDragState.Accepting, zone.DragState);
        Raise(zone, DragDrop.DragLeaveEvent, data, new Point(zone.Bounds.Width + 1, zone.Bounds.Height / 2));
        Assert.Equal(UploadDragState.None, zone.DragState);
        Assert.False(scene.Shows("Release to check these files"));

        var text = new DataTransfer();
        text.Add(DataTransferItem.CreateText("Review bullet"));
        Assert.Equal(DragDropEffects.None, Raise(zone, DragDrop.DragEnterEvent, text, zone.Bounds.Center));
        Assert.Equal(UploadDragState.Rejecting, zone.DragState);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.Equal(UploadDragState.None, zone.DragState);
    }

    [AvaloniaFact]
    public async Task MixedDropKeepsOnlyAcceptedFilesAndReleasesAllHandles()
    {
        using var fixture = new FilesFixture();
        using var scene = new GalleryScenario("file-dropzone");
        var upload = Assert.Single(scene.Controls<Upload>());
        var zone = Assert.Single(scene.Controls<UploadDropZone>());
        var accepted = await fixture.OpenAsync(scene.Window, "draft.md", 120);
        var large = await fixture.OpenAsync(scene.Window, "large.png", 3 * 1024 * 1024);
        var extension = await fixture.OpenAsync(scene.Window, "archive.exe", 2);
        var policy = new RecordingPolicy(upload.AdmissionPolicy!);
        upload.AdmissionPolicy = policy;
        UploadInputBatchCompletedEventArgs? result = null;
        upload.InputBatchCompleted += (_, info) => result = info;
        var data = Transfer(accepted, large, extension);
        Raise(zone, DragDrop.DragEnterEvent, data, zone.Bounds.Center);
        Raise(zone, DragDrop.DropEvent, data, zone.Bounds.Center);
        Assert.Equal(UploadDragState.None, zone.DragState);
        await scene.Until(() => result is not null);
        Assert.Equal(UploadInputSource.DragDrop, result!.Source);
        Assert.Equal("draft.md", Assert.Single(result.AcceptedFiles).Name);
        Assert.Equal(2, result.RejectedItems.Count);
        Assert.Contains(result.RejectedItems, item => item.Name == "large.png" && item.RejectionCode == "too-large");
        Assert.Contains(result.RejectedItems, item => item.Name == "archive.exe");
        Assert.True(scene.Shows("1 accepted · 2 rejected"));
        Assert.Single(upload.Files!);
        var kept = result.AcceptedFiles[0].Source;
        using (var stream = await kept.OpenReadAsync(TestContext.Current.CancellationToken))
        {
            Assert.Equal(120, stream.Length);
        }
        await Assert.ThrowsAsync<ObjectDisposedException>(() => policy.Sources["large.png"].OpenReadAsync().AsTask());

        scene.Window.NavigateToPage("start");
        scene.Flush();
        await scene.Until(() => upload.Files!.Count == 0);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => kept.OpenReadAsync().AsTask());
    }

    [AvaloniaFact]
    public async Task RouteExitCancelsAnInFlightDropBeforeItAddsAFile()
    {
        using var fixture = new FilesFixture();
        using var scene = new GalleryScenario("file-dropzone");
        var upload = Assert.Single(scene.Controls<Upload>());
        var zone = Assert.Single(scene.Controls<UploadDropZone>());
        var pass = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var policy = new RecordingPolicy(upload.AdmissionPolicy!, pass.Task);
        upload.AdmissionPolicy = policy;
        var file = await fixture.OpenAsync(scene.Window, "slow.txt", 5);
        var data = Transfer(file);
        var tasks = 0;
        upload.UploadTaskCreated += (_, _) => tasks++;
        Raise(zone, DragDrop.DragEnterEvent, data, zone.Bounds.Center);
        Raise(zone, DragDrop.DropEvent, data, zone.Bounds.Center);
        await scene.Until(() => policy.Sources.ContainsKey("slow.txt"));
        var source = policy.Sources["slow.txt"];
        scene.Window.NavigateToPage("start");
        scene.Flush();
        pass.SetResult();
        await scene.Until(() => !zone.IsDropProcessing);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => source.OpenReadAsync().AsTask());
        Assert.Equal(0, tasks);
        Assert.Empty(upload.Files!);
        Assert.Equal(UploadDragState.None, zone.DragState);
    }

    private static DataTransfer Transfer(params IStorageItem[] files)
    {
        var data = new DataTransfer();
        foreach (var file in files)
        {
            data.Add(DataTransferItem.CreateFile(file));
        }
        return data;
    }

    private static DragDropEffects Raise(UploadDropZone zone, RoutedEvent<DragEventArgs> type, IDataTransfer data, Point point)
    {
        var args = new DragEventArgs(type, data, zone, point, KeyModifiers.None) { DragEffects = DragDropEffects.Copy };
        zone.RaiseEvent(args);
        return args.DragEffects;
    }

    private sealed class FilesFixture : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("arc-upload-");

        internal async Task<IStorageFile> OpenAsync(TopLevel window, string name, int byteCount)
        {
            var path = Path.Combine(_directory.FullName, name);
            using (var stream = File.Create(path))
            {
                stream.SetLength(byteCount);
            }
            return Assert.IsAssignableFrom<IStorageFile>(await window.StorageProvider.TryGetFileFromPathAsync(new Uri(path)));
        }

        public void Dispose() => _directory.Delete(recursive: true);
    }

    private sealed class RecordingPolicy(IUploadAdmissionPolicy policy, Task? wait = null) : IUploadAdmissionPolicy
    {
        internal ConcurrentDictionary<string, IUploadFileSource> Sources { get; } = new(StringComparer.Ordinal);

        public async ValueTask<UploadAdmissionDecision> EvaluateAsync(
            UploadAdmissionContext context, CancellationToken cancellationToken = default)
        {
            Sources[context.File.Name] = context.File.Source;
            if (wait is not null)
            {
                await wait.WaitAsync(cancellationToken);
            }
            return await policy.EvaluateAsync(context, cancellationToken);
        }
    }
}
