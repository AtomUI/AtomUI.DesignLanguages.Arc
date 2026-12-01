using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Files;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Workspace;

internal static partial class WorkspaceShowcases
{
    internal static Control UploadQueue(GalleryPreviewContext context)
    {
        var files = new ObservableCollection<UploadFileItem>();
        var transport = new LocalReviewTransport();
        var upload = new Upload
        {
            Width = 470, ListType = UploadListType.Text, ListMaxHeight = 230, ListScrollBarVisibility = ScrollBarVisibility.Auto,
            Files = files, IsMultipleEnabled = true, MaxCount = 5, MaxConcurrentTasks = 2, AutoUpload = true,
            UploadTransport = transport, AllowedFileTypes = FileDropShowcase.ReviewFileTypes(), AdmissionPolicy = new FileDropShowcase.SizePolicy(),
            TriggerContent = new UploadDropZone
            {
                Content = new UploadDefaultDropArea
                {
                    Header = "Click or drop review files",
                    SubHeader = "Local review queue · up to two uploads at a time"
                }
            }
        };
        var seed = Button("Queue sample files");
        var retry = Button("Retry failed file");
        var cancel = Button("Cancel handoff");
        var output = Status();
        retry.IsEnabled = cancel.IsEnabled = false;
        (Guid Id, UploadFileInfo Info)? failed = null;

        upload.InputBatchCompleted += (_, args) =>
        {
            if (!context.Cancellation.IsCancellationRequested && args.RejectedItems.Count > 0)
            {
                output.Text = $"{args.AcceptedFiles.Count} queued · {args.RejectedItems.Count} rejected";
            }
        };
        upload.UploadTaskFailed += (_, args) =>
        {
            if (!context.Cancellation.IsCancellationRequested)
            {
                failed = (args.TaskId, args.UploadFileInfo);
                retry.IsEnabled = true;
                output.Text = $"Paused · {args.UploadFileInfo.Name}";
            }
        };
        upload.UploadTaskCompleted += (_, args) =>
        {
            if (!context.Cancellation.IsCancellationRequested && output.Text?.StartsWith("Paused", StringComparison.Ordinal) != true)
            {
                output.Text = $"Stored locally · {args.UploadFileInfo.Name}";
            }
        };
        upload.UploadTaskCancelled += (_, args) =>
        {
            if (!context.Cancellation.IsCancellationRequested)
            {
                output.Text = $"Cancelled · {args.UploadFileInfo.Name}";
            }
        };
        files.CollectionChanged += (_, _) => cancel.IsEnabled = files.Any(item => item.Name == "handoff.txt");
        seed.Click += async (_, _) =>
        {
            seed.IsEnabled = false;
            try
            {
                await upload.EnqueueFilesAsync(
                [
                    Sample("brief.md", "Review the title."),
                    Sample("proof.txt", "Proof the final draft."),
                    Sample("handoff.txt", "Archive the handoff notes."),
                    Sample("archive.zip", "Incompatible type")
                ], context.Cancellation);
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        };
        retry.Click += async (_, _) =>
        {
            if (failed is not { } previous)
            {
                return;
            }
            retry.IsEnabled = false;
            try
            {
                using var content = await previous.Info.Source.OpenReadAsync(context.Cancellation);
                using var copy = new MemoryStream();
                await content.CopyToAsync(copy, context.Cancellation);
                await upload.RemoveFileAsync(previous.Id, context.Cancellation);
                failed = null;
                output.Text = $"Retrying · {previous.Info.Name}";
                await upload.EnqueueFilesAsync(
                [
                    new UploadFileInfo(previous.Info.Name, new MemoryFile(copy.ToArray()), previous.Info.Path,
                        previous.Info.Size, previous.Info.ContentType, previous.Info.DateCreated, previous.Info.DateModified)
                ], context.Cancellation);
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception error)
            {
                Debug.WriteLine(error);
                if (!context.Cancellation.IsCancellationRequested)
                {
                    output.Text = "Could not retry the file";
                    retry.IsEnabled = failed.HasValue;
                }
            }
        };
        cancel.Click += async (_, _) =>
        {
            if (files.FirstOrDefault(item => item.Name == "handoff.txt") is not { } item)
            {
                return;
            }
            try
            {
                await upload.RemoveFileAsync(item.Id, context.Cancellation);
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        };
        upload.DetachedFromVisualTree += async (_, _) =>
        {
            try
            {
                await upload.ResetAsync();
            }
            catch (Exception error)
            {
                Debug.WriteLine(error);
            }
        };
        return Column(upload, Row(seed, cancel, retry), output);

        static UploadFileInfo Sample(string name, string line)
        {
            var bytes = Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat(line + "\n", 650)));
            return new UploadFileInfo(name, new MemoryFile(bytes), size: bytes.Length);
        }
    }

    internal const string DemoCode = "682419";

    internal static OtpLineEdit CreateOtp(GalleryPreviewContext context)
    {
        var editor = new OtpLineEdit
        {
            Length = 6, InputMode = OtpLineEditInputMode.Numeric, CellWidth = 44, IsAllowClear = true
        };
        AutomationProperties.SetName(editor, "Six digit verification code");
        editor.AddHandler(InputElement.KeyDownEvent, async (_, args) =>
        {
            if (args.Key != Key.V || args.KeyModifiers is not (KeyModifiers.Control or KeyModifiers.Meta) ||
                editor.IsReadOnly || context.Window.Clipboard is not { } clipboard)
            {
                return;
            }
            args.Handled = true;
            var pending = editor.Text;
            try
            {
                var value = await clipboard.TryGetTextAsync();
                if (value is not null && !context.Cancellation.IsCancellationRequested &&
                    editor.IsAttachedToVisualTree() && editor.IsKeyboardFocusWithin && editor.Text == pending)
                {
                    editor.SetCurrentValue(OtpLineEdit.TextProperty, value);
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine(error);
            }
        }, RoutingStrategies.Tunnel);
        return editor;
    }

    internal static Control Otp(GalleryPreviewContext context)
    {
        var editor = CreateOtp(context);
        var submit = Button("Verify code");
        var report = Status();
        editor.GetObservable(OtpLineEdit.TextProperty).Subscribe(value =>
        {
            submit.IsEnabled = value?.Length == editor.Length;
            editor.ClearValue(OtpLineEdit.StatusProperty);
            report.Text = null;
        });
        submit.Click += (_, _) => Verify();
        editor.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key == Key.Enter && submit.IsEnabled)
            {
                Verify();
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        return Column(new TextBlock { Text = $"Demo code {DemoCode}" }, editor, submit, report);

        void Verify()
        {
            if (editor.Text == DemoCode)
            {
                report.Text = "Code verified";
            }
            else
            {
                editor.Status = InputControlStatus.Error;
                report.Text = "Enter the six-digit demo code";
                editor.Focus();
            }
        }
    }

    private sealed class MemoryFile(byte[] bytes) : IUploadFileSource
    {
        public ValueTask<Stream> OpenReadAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<Stream>(new MemoryStream(bytes, writable: false));
        }
    }

    internal sealed class LocalReviewTransport : IFileUploadTransport
    {
        private readonly ConcurrentDictionary<string, int> _attempts = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, byte[]> _stored = new(StringComparer.Ordinal);

        internal ReadOnlyMemory<byte> ReadStored(string id) => _stored[id];

        public async Task<FileUploadResult> UploadAsync(UploadFileInfo fileInfo, object? context = null,
            IProgress<FileUploadProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            var started = Stopwatch.GetTimestamp();
            var attempt = _attempts.AddOrUpdate(fileInfo.Name, 1, (_, count) => count + 1);
            using var input = await fileInfo.Source.OpenReadAsync(cancellationToken);
            using var destination = new MemoryStream();
            var total = fileInfo.Size ?? (input.CanSeek ? input.Length : 0);
            var buffer = new byte[(int)Math.Clamp((total + 5) / 6, 1024, 512 * 1024)];
            long sent = 0;
            int received;
            while ((received = await input.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await Task.Delay(fileInfo.Name == "handoff.txt" ? 230 : 145, cancellationToken);
                await destination.WriteAsync(buffer.AsMemory(0, received), cancellationToken);
                sent += received;
                progress?.Report(new FileUploadProgress { BytesSent = sent, TotalBytes = total });
                if (fileInfo.Name == "proof.txt" && attempt == 1 && sent >= buffer.Length * 2)
                {
                    return FileUploadResult.FailureResult(FileUploadErrorCode.FileError, "Local review was interrupted");
                }
            }
            cancellationToken.ThrowIfCancellationRequested();
            var id = Guid.NewGuid().ToString("N");
            _stored.TryAdd(id, destination.ToArray());
            return new FileUploadResult
            {
                Status = FileUploadStatus.Success, FileSize = sent, BytesUploaded = sent,
                ElapsedTime = Stopwatch.GetElapsedTime(started), FileId = id
            };
        }
    }
}
