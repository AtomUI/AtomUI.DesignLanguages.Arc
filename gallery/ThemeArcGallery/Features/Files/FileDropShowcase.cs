using System.Collections.ObjectModel;
using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Files;

internal static class FileDropShowcase
{
    internal static Control Create(GalleryPreviewContext context)
    {
        var dropZone = new UploadDropZone
        {
            Content = new UploadDefaultDropArea
            {
                Header = "Click or drop review files",
                SubHeader = "PNG, Markdown or plain text · up to 2 MiB each"
            },
            IsOpenFileDialogOnClick = true, IsFileDropEnabled = true, DirectoryDropMode = UploadDirectoryDropMode.Reject
        };
        AutomationProperties.SetName(dropZone, "Review file drop zone");
        var files = new ObservableCollection<UploadFileItem>();
        var upload = new Upload
        {
            TriggerContent = dropZone,
            Width = 465, Files = files, ListMaxHeight = 170, ListScrollBarVisibility = ScrollBarVisibility.Auto,
            ListType = UploadListType.Text, IsMultipleEnabled = true, AutoUpload = false, MaxCount = 4,
            AllowedFileTypes = ReviewFileTypes(),
            AdmissionPolicy = new SizePolicy()
        };
        var choose = new Button { Content = "Choose files", HorizontalAlignment = HorizontalAlignment.Left };
        var hover = Status();
        var result = Status();
        var details = new TextBlock { MaxWidth = 465, TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var completed = 0;
        var disposed = false;
        dropZone.GetObservable(UploadDropZone.DragStateProperty).Subscribe(state => hover.Text = state switch
        {
            UploadDragState.Accepting => "Release to check these files",
            UploadDragState.Rejecting => "This data cannot be dropped here",
            _ => null
        });
        upload.InputBatchCompleted += ReportBatch;
        choose.Click += async (_, _) =>
        {
            if (!context.Window.StorageProvider.CanOpen)
            {
                result.Text = "File picker unavailable";
                return;
            }

            choose.IsEnabled = false;
            var before = completed;
            try
            {
                await upload.SelectFilesAsync(context.Cancellation);
                if (!disposed && !context.Cancellation.IsCancellationRequested && before == completed)
                {
                    result.Text = "File selection cancelled";
                    details.Text = null;
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception error)
            {
                Debug.WriteLine(error);
                if (!disposed && !context.Cancellation.IsCancellationRequested)
                {
                    result.Text = "File picker unavailable";
                }
            }
            finally
            {
                choose.IsEnabled = !disposed;
            }
        };
        upload.DetachedFromVisualTree += async (_, _) =>
        {
            disposed = true;
            upload.InputBatchCompleted -= ReportBatch;
            try
            {
                await upload.ResetAsync();
            }
            catch (Exception error)
            {
                Debug.WriteLine(error);
            }
        };
        return new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Left, Spacing = 9, Children = { upload, choose, hover, result, details }
        };

        void ReportBatch(object? sender, UploadInputBatchCompletedEventArgs batch)
        {
            if (disposed || context.Cancellation.IsCancellationRequested)
            {
                return;
            }
            completed++;
            result.Text = batch.Status switch
            {
                UploadInputBatchStatus.Cancelled => "File selection cancelled",
                UploadInputBatchStatus.Failed => "Could not read the selected files",
                _ when batch.AcceptedFiles.Count == 0 && batch.RejectedItems.Count == 0 => "File selection cancelled",
                _ => $"{batch.AcceptedFiles.Count} accepted · {batch.RejectedItems.Count} rejected"
            };
            details.Text = batch.RejectedItems.Count == 0 ? null : string.Join(Environment.NewLine,
                batch.RejectedItems.Select(item => $"{item.Name} · {item.Message ?? Reason(item.Reason)}"));
        }
    }

    private static string Reason(UploadRejectionReason reason) => reason switch
    {
        UploadRejectionReason.DirectoryNotAllowed => "Folders are unavailable here",
        _ => "The file does not meet the review restrictions"
    };

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    internal static IReadOnlyList<FilePickerFileType> ReviewFileTypes() =>
        [new FilePickerFileType("Review files") { Patterns = ["*.png", "*.md", "*.txt"] }];

    internal sealed class SizePolicy : IUploadAdmissionPolicy
    {
        public ValueTask<UploadAdmissionDecision> EvaluateAsync(UploadAdmissionContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(context.File.Size switch
            {
                null => UploadAdmissionDecision.Reject("size-unavailable", "File size could not be verified"),
                > 2 * 1024 * 1024 => UploadAdmissionDecision.Reject("too-large", "Larger than 2 MiB"),
                _ => UploadAdmissionDecision.Accept()
            });
        }
    }
}
