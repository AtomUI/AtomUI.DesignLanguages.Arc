using System.Text;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.Raw;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Workspace;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ListBoxItem = AtomUI.Desktop.Controls.ListBoxItem;
using TextBox = Avalonia.Controls.TextBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcWorkspaceShowcaseTests
{
    [AvaloniaFact]
    public async Task PaletteClearsThenClosesOnEscapeAndExecutesTheKeyboardSelection()
    {
        using var scene = new GalleryScenario("command-palette");
        var trigger = Command(scene, "Open command palette");
        var dialog = Assert.Single(scene.Controls<Dialog>());
        var editor = await Open();
        var results = Assert.Single(scene.Window.GetVisualDescendants().OfType<ListBox>(), item => item.IsEffectivelyVisible);
        Assert.Equal(4, results.Items.Count);
        scene.Type("review");
        Assert.Equal("review", editor.Text);
        Assert.Single(results.Items);
        scene.Press(PhysicalKey.Escape);
        Assert.True(dialog.IsOpen);
        Assert.Equal(string.Empty, editor.Text);
        Assert.Equal(4, results.Items.Count);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !dialog.IsOpen && trigger.IsFocused);

        editor = await Open();
        scene.Type("editorial");
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => trigger.IsFocused && scene.Shows("Editorial draft opened"));

        editor = await Open();
        scene.Type("editorial");
        Assert.Equal(2, results.Items.Count);
        await scene.Until(() => results.ContainerFromIndex(0) is ListBoxItem { IsSelected: true, Background: not null } &&
                                results.ContainerFromIndex(1) is ListBoxItem);
        var firstRow = (ListBoxItem)results.ContainerFromIndex(0)!;
        var secondRow = (ListBoxItem)results.ContainerFromIndex(1)!;
        var highlighted = firstRow.Background;
        await scene.Until(() => !Equals(secondRow.Background, highlighted));
        scene.Press(PhysicalKey.ArrowDown);
        Assert.Equal(1, results.SelectedIndex);
        await scene.Until(() => secondRow.IsSelected && !firstRow.IsSelected &&
                                Equals(secondRow.Background, highlighted) && !Equals(firstRow.Background, highlighted));
        Assert.True(editor.IsKeyboardFocusWithin);
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => !dialog.IsOpen && trigger.IsFocused && scene.Shows("Editorial draft closed"));

        async Task<SearchEdit> Open()
        {
            scene.Click(trigger);
            await scene.Until(() => scene.Window.GetVisualDescendants().OfType<SearchEdit>()
                .Any(item => item.IsEffectivelyVisible && item.IsKeyboardFocusWithin));
            return Assert.Single(scene.Window.GetVisualDescendants().OfType<SearchEdit>(), item => item.IsEffectivelyVisible);
        }
    }

    [AvaloniaFact]
    public async Task NotificationsKeepGroupExpansionReadStateAndRowFocusUponReturn()
    {
        using var scene = new GalleryScenario("notification-center");
        var trigger = Command(scene, "Open notifications · 2");
        scene.Click(trigger);
        await scene.Until(() => FindRow("Notice_review")?.IsFocused == true);
        var earlier = Assert.Single(scene.Window.GetVisualDescendants().OfType<Expander>(),
            group => Equals(group.Header, "Earlier") && group.IsEffectivelyVisible);
        Assert.False(earlier.IsExpanded);
        scene.Click(Assert.Single(earlier.GetVisualDescendants().OfType<Control>(), item => item.Name == "PART_ExpandButton"));
        await scene.Until(() => earlier.IsExpanded && CanHit(FindRow("Notice_archive")));
        var archived = FindRow("Notice_archive")!;
        scene.Click(archived);
        await scene.Until(() => GlobalCommand("Back to notices")?.IsFocused == true);
        Assert.Equal("Open notifications · 2", trigger.Content);
        scene.Click(GlobalCommand("Back to notices")!);
        await scene.Until(() => archived.IsFocused);
        Assert.Same(archived, FindRow("Notice_archive"));
        Assert.True(earlier.IsExpanded);

        scene.Click(FindRow("Notice_review")!);
        Assert.Equal("Open notifications · 1", trigger.Content);
        scene.Click(GlobalCommand("Back to notices")!);
        Assert.Equal("Review requested", FindRow("Notice_review")!.Content);
        scene.Click(GlobalCommand("Mark all read")!);
        Assert.Equal("Open notifications", trigger.Content);
        Assert.True(FindRow("Notice_review")!.IsFocused);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => trigger.IsFocused);

        Button? FindRow(string name) => scene.Window.GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(item => item.Name == name && item.IsEffectivelyVisible);

        Button? GlobalCommand(string caption) => scene.Window.GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(item => Equals(item.Content, caption) && item.IsEffectivelyVisible);

        bool CanHit(Control? item) => item is { Bounds.Height: > 0 } &&
            scene.Window.InputHitTest(scene.Center(item)) is Visual hit && hit.GetSelfAndVisualAncestors().Contains(item);
    }

    [AvaloniaFact]
    public async Task UploadUsesRealQueueConcurrencyAndCanCancelAndRetryLocally()
    {
        using var scene = new GalleryScenario("file-upload");
        var upload = Assert.Single(scene.Controls<Upload>());
        var transport = Assert.IsType<WorkspaceShowcases.LocalReviewTransport>(upload.UploadTransport);
        UploadInputBatchCompletedEventArgs? initial = null;
        string? cancelled = null;
        upload.InputBatchCompleted += (_, info) => initial ??= info;
        upload.UploadTaskCancelled += (_, info) => cancelled = info.UploadFileInfo.Name;
        scene.Click(Command(scene, "Queue sample files"));
        await scene.Until(() => File("brief.md")?.Status == FileUploadStatus.Uploading &&
                                File("proof.txt")?.Status == FileUploadStatus.Uploading &&
                                File("handoff.txt")?.Status == FileUploadStatus.Pending);
        Assert.Equal(2, upload.MaxConcurrentTasks);
        Assert.Equal("archive.zip", Assert.Single(initial!.RejectedItems).Name);
        await scene.Until(() => File("proof.txt")?.Status == FileUploadStatus.Failed && File("handoff.txt")?.Status == FileUploadStatus.Uploading);
        var failed = File("proof.txt")!;
        scene.Click(Command(scene, "Cancel handoff"));
        await scene.Until(() => cancelled == "handoff.txt" && File("handoff.txt") is null);

        scene.Click(Command(scene, "Retry failed file"));
        await scene.Until(() => File("proof.txt")?.Status == FileUploadStatus.Success);
        var stored = File("proof.txt")!;
        Assert.NotEqual(failed.Id, stored.Id);
        var memory = transport.ReadStored(stored.Result!.FileId!);
        Assert.Equal(stored.Size, memory.Length);
        Assert.StartsWith("Proof the final draft.\n", Encoding.UTF8.GetString(memory.Span));
        Assert.False(upload.IsTaskRunning);

        UploadFileItem? File(string name) => upload.Files?.FirstOrDefault(item => item.Name == name);
    }

    [AvaloniaFact]
    public async Task OtpUsesClipboardCellsKeyboardAndARealSubmitState()
    {
        using var scene = new GalleryScenario("otp-input");
        var editor = Assert.Single(scene.Controls<OtpLineEdit>());
        var submit = Command(scene, "Verify code");
        Assert.False(submit.IsEnabled);
        var cells = editor.GetVisualDescendants().OfType<TextBox>().Where(item => item.Name == "PART_TextBox").ToArray();
        Assert.Equal(6, cells.Length);
        scene.Click(cells[0]);
        foreach (var digit in "111111")
        {
            scene.Type(digit.ToString());
        }
        Assert.Equal("111111", editor.Text);
        scene.Click(submit);
        Assert.Equal(InputControlStatus.Error, editor.Status);
        Assert.True(editor.IsKeyboardFocusWithin);
        scene.Click(cells[0]);
        await scene.Window.Clipboard!.SetTextAsync("682419");
        scene.Press(PhysicalKey.V, OperatingSystem.IsMacOS() ? RawInputModifiers.Meta : RawInputModifiers.Control);
        await scene.Until(() => editor.Text == "682419");
        scene.Click(cells[^1]);
        scene.Press(PhysicalKey.ArrowLeft);
        var active = Assert.Single(editor.GetVisualDescendants().OfType<Control>(), item =>
            item.GetType().Name == "OtpLineEditCell" && AvaloniaPropertyRegistry.Instance.FindRegistered(item, "IsActive") is { } property &&
            Equals(item.GetValue(property), true));
        Assert.Contains(cells[^2], active.GetVisualDescendants());
        scene.Click(cells[^1]);
        scene.Press(PhysicalKey.End);
        scene.Press(PhysicalKey.Backspace);
        Assert.Equal("68241", editor.Text);
        Assert.False(submit.IsEnabled);
        scene.Click(cells[^1]);
        scene.Type("9");
        scene.Press(PhysicalKey.Enter);
        Assert.True(scene.Shows("Code verified"));
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));
}
