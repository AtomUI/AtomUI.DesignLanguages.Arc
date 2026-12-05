using System.Diagnostics;
using AtomUI.Controls.Arc;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;
using Xunit;
using ActionButton = AtomUI.Desktop.Controls.Arc.ActionButton;
using ActionSwap = AtomUI.Desktop.Controls.Arc.ActionSwap;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;
using ActionButtonToken = AtomUI.Desktop.Controls.Arc.ActionButtonToken;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using CopyButton = AtomUI.Desktop.Controls.Arc.CopyButton;
using ListBox = AtomUI.Desktop.Controls.ListBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcActionButtonShowcaseTests
{
    [AvaloniaFact]
    public async Task GalleryActionShowsSavingInsideTheButtonAndRetriesAfterFailure()
    {
        using var scene = new GalleryScenario("action-button");
        var button = Assert.Single(scene.Controls<ActionButton>(), control => AutomationProperties.GetName(control) == "Save preferences");
        var fail = Assert.Single(scene.Controls<CheckBox>(), control => Equals(control.Content, "Fail the next save"));
        scene.Click(fail);
        scene.Click(button);
        var saving = Assert.Single(scene.Controls<TextBlock>(), text => text.Text == "Saving" && text.IsEffectivelyVisible);
        Assert.Contains(saving, button.GetVisualDescendants());

        await scene.Until(() => scene.Shows("Action failed. Try again."));
        Assert.False(fail.IsChecked);
        scene.Click(button);
        await scene.Until(() => button.State == ActionButtonState.Success);
        Assert.False(scene.Shows("Action failed. Try again."));
    }

    [AvaloniaFact]
    public async Task StandardButtonSerializesActivationAndRejectsAStaleResultAfterCancellation()
    {
        var button = new Button { Content = "Save" };
        using var host = new ArcTestWindow(button, 1, new AtomUI.Desktop.Controls.Window());
        var operations = new List<(CancellationToken Token, TaskCompletionSource<bool> Result)>();
        var states = new List<ArcButtonActionState>();
        using var action = new ArcButtonAction(button, cancellation =>
        {
            var result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            operations.Add((cancellation, result));
            return result.Task;
        }, states.Add);

        Activate(host.Window, button);
        Press(host.Window, PhysicalKey.Enter);
        Assert.Single(operations);
        Assert.True(button.IsLoading);
        Assert.True(button.IsFocused);

        action.Cancel();
        Assert.True(operations[0].Token.IsCancellationRequested);
        Assert.Equal(ArcButtonActionState.Cancelled, states[^1]);
        Assert.False(button.IsLoading);
        Activate(host.Window, button);
        Assert.Equal(2, operations.Count);
        operations[0].Result.SetResult(true);
        operations[1].Result.SetResult(false);
        await WaitFor(host.Window, () => states[^1] == ArcButtonActionState.Failed);
        Assert.DoesNotContain(ArcButtonActionState.Succeeded, states);

        Activate(host.Window, button);
        operations[2].Result.SetResult(true);
        await WaitFor(host.Window, () => states[^1] == ArcButtonActionState.Succeeded);
        Assert.False(button.IsLoading);
        Assert.True(button.IsFocused);
    }

    [AvaloniaFact]
    public async Task ClipboardReceiptMatchesTheWindowClipboardAndDenialCanBeRetried()
    {
        var standard = ArcActionButtons.CreateCopy("arc://example/document", "Copy document");
        var attempts = 0;
        var retry = ArcActionButtons.CreateCopy("retry", write: (_, _) => Task.FromResult(++attempts > 1));
        using var host = new ArcTestWindow(new StackPanel { Children = { standard, retry } }, 1,
            new AtomUI.Desktop.Controls.Window());
        Activate(host.Window, standard);
        await WaitFor(host.Window, () => Equals(standard.Content, "Copied"));
        Assert.NotNull(host.Window.Clipboard);
        Assert.Equal("arc://example/document", await host.Window.Clipboard.TryGetTextAsync());

        Activate(host.Window, retry);
        Assert.Equal("Try again", retry.Content);
        Activate(host.Window, retry);
        Assert.Equal(2, attempts);
        Assert.Equal("Copied", retry.Content);
        await WaitFor(host.Window, () => Equals(retry.Content, "Copy"), TimeSpan.FromSeconds(3));
    }

    [AvaloniaFact]
    public async Task CopyGalleryWritesBothReferenceValuesWithoutMovingEitherButton()
    {
        using var scene = new GalleryScenario("copy-button");
        var buttons = scene.Controls<CopyButton>().ToArray();
        Assert.Equal(["CopyShareLink", "CopyInviteCode"], buttons.Select(button => button.Name));
        var link = buttons[0];
        var code = buttons[1];
        var bounds = buttons.Select(button => BoundsOf(button, scene.Window)).ToArray();
        var successfulCopies = 0;
        link.Copied += (_, _) => successfulCopies++;
        Assert.Equal("Copy link", CopyLabel(link));
        Assert.Equal("Copy invite code", AutomationProperties.GetName(code));
        Assert.True(code.IsIconOnly);
        Assert.Equal(CopyButtonVariant.Plain, code.Variant);
        Assert.Equal(new Size(32, 32), code.Bounds.Size);

        scene.Click(link);
        await scene.Until(() => link.State == ActionButtonState.Success);
        Assert.Equal("https://example.com/launch", await scene.Window.Clipboard!.TryGetTextAsync());
        Assert.Equal("Copied", CopyLabel(link));
        Assert.Equal("Copy link", AutomationProperties.GetName(link));
        Assert.True(link.IsFocused);

        scene.Press(PhysicalKey.Space);
        await scene.Until(() => successfulCopies == 2);
        Assert.Equal(1800, link.ResetAfterMs);
        Assert.Equal(bounds, buttons.Select(button => BoundsOf(button, scene.Window)).ToArray());

        scene.Click(code);
        await scene.Until(() => code.State == ActionButtonState.Success);
        Assert.Equal("ARC-4821", await scene.Window.Clipboard!.TryGetTextAsync());
        Assert.Equal(bounds, buttons.Select(button => BoundsOf(button, scene.Window)).ToArray());
        await scene.Until(() => link.State == ActionButtonState.Idle);
        Assert.Equal("Copy link", CopyLabel(link));
    }

    [AvaloniaFact]
    public async Task CopyFailureRetriesAndAnOldWriteCannotPublishAfterDetach()
    {
        var pending = new List<(TaskCompletionSource Completion, CancellationToken Token)>();
        var button = new CopyButton
        {
            Label = "Copy model identifier",
            IsReducedMotion = true,
            Action = token =>
            {
                var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                pending.Add((completion, token));
                return completion.Task;
            }
        };
        var content = new StackPanel { Children = { button } };
        using var host = new ArcTestWindow(content, 1, new AtomUI.Desktop.Controls.Window());
        var width = button.Bounds.Width;
        var copied = 0;
        button.Copied += (_, _) => copied++;
        Activate(host.Window, button);
        Press(host.Window, PhysicalKey.Enter);
        Assert.Single(pending);
        Assert.Equal("Copy model identifier", CopyLabel(button));
        pending[0].Completion.SetException(new InvalidOperationException("Clipboard denied"));
        await WaitFor(host.Window, () => button.State == ActionButtonState.Failure);
        Assert.Equal("Failed", CopyLabel(button));
        Assert.Equal(width, button.Bounds.Width);
        Assert.Equal("Copy model identifier", AutomationProperties.GetName(button));

        Activate(host.Window, button);
        Assert.Equal(2, pending.Count);
        content.Children.Remove(button);
        Assert.True(pending[1].Token.IsCancellationRequested);
        content.Children.Add(button);
        host.FlushLayout();
        Activate(host.Window, button);
        Assert.Equal(3, pending.Count);
        pending[1].Completion.SetResult();
        pending[2].Completion.SetResult();
        await WaitFor(host.Window, () => button.State == ActionButtonState.Success);
        Assert.Equal(1, copied);
        Assert.Equal("Copied", CopyLabel(button));
        Assert.Equal(width, button.Bounds.Width);
    }

    private static string? CopyLabel(CopyButton button) =>
        button.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Name == "PART_Label").Text;

    private static Rect BoundsOf(Control control, Visual ancestor) =>
        new(control.TranslatePoint(default, ancestor)!.Value, control.Bounds.Size);

    [AvaloniaFact]
    public void ActionButtonReleaseSnapsToTheExactScaleWhenAlreadyClose()
    {
        var button = new ActionButton { Label = "Save", IsMotionEnabled = true };
        using var host = new ArcTestWindow(button, 1, new AtomUI.Desktop.Controls.Window());
        var surface = Assert.Single(button.GetVisualDescendants().OfType<Border>(), part => part.Name == "PART_Surface");
        var scale = Assert.IsType<ScaleTransform>(surface.RenderTransform);
        var center = BoundsOf(button, host.Window).Center;
        host.Window.MouseDown(center, MouseButton.Left);
        Assert.True(button.IsPressed);
        Assert.NotNull(scale.Transitions);

        scale.Transitions = null;
        scale.ScaleX = scale.ScaleY = Math.BitIncrement(1d);
        host.Window.MouseUp(center, MouseButton.Left);

        Assert.False(button.IsPressed);
        Assert.Null(scale.Transitions);
        Assert.Equal(1d, scale.ScaleX);
        Assert.Equal(1d, scale.ScaleY);
    }

    [AvaloniaFact]
    public async Task ActionButtonShowsFailureSuccessAndResetsInReducedMotion()
    {
        var attempts = new List<TaskCompletionSource>();
        var button = new ActionButton
        {
            Label = "Save",
            IsReducedMotion = true,
            Action = _ =>
            {
                var result = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                attempts.Add(result);
                return result.Task;
            }
        };
        var failure = new InvalidOperationException("Save failed.");
        Exception? reportedError = null;
        button.ActionFailed += (_, error) => reportedError = error;

        using var host = new ArcTestWindow(button, 1, new AtomUI.Desktop.Controls.Window());
        Activate(host.Window, button);
        Press(host.Window, PhysicalKey.Space);
        Assert.Single(attempts);
        Assert.Equal(ActionButtonState.Pending, button.State);
        Assert.Equal("Saving", AutomationProperties.GetItemStatus(button));
        Assert.True(button.IsFocused);

        attempts[0].SetException(failure);
        await WaitFor(host.Window, () => reportedError is not null);
        Assert.Same(failure, reportedError);
        Assert.Equal(ActionButtonState.Idle, button.State);

        Press(host.Window, PhysicalKey.Space);
        attempts[1].SetResult();
        await WaitFor(host.Window, () => button.State == ActionButtonState.Success);
        Assert.Equal("Saved", AutomationProperties.GetItemStatus(button));
        Assert.Equal("Save", AutomationProperties.GetName(button));
        await WaitFor(host.Window, () => button.State == ActionButtonState.Idle, TimeSpan.FromSeconds(4));
        Assert.True(button.IsFocused);
        Assert.Null(AutomationProperties.GetItemStatus(button));
    }

    [AvaloniaFact]
    public async Task ActionButtonAcceptsTouchAndIgnoresDetachedOperationResults()
    {
        var attempts = new List<(CancellationToken Token, TaskCompletionSource Result)>();
        var button = new ActionButton
        {
            Label = "Save",
            ResetAfterMs = 0,
            Action = cancellation =>
            {
                var result = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                attempts.Add((cancellation, result));
                return result.Task;
            }
        };
        var panel = new StackPanel { Children = { button } };
        using var host = new ArcTestWindow(panel, 1, new AtomUI.Desktop.Controls.Window());
        Touch();
        Assert.Single(attempts);
        Assert.Equal(ActionButtonState.Pending, button.State);

        panel.Children.Remove(button);
        Assert.True(attempts[0].Token.IsCancellationRequested);
        Assert.Equal(ActionButtonState.Idle, button.State);
        panel.Children.Add(button);
        host.FlushLayout();
        Touch();
        Assert.Equal(2, attempts.Count);
        attempts[0].Result.SetResult();
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
        Assert.Equal(ActionButtonState.Pending, button.State);
        attempts[1].Result.SetResult();
        await WaitFor(host.Window, () => button.State == ActionButtonState.Success);
        Touch();
        Assert.Equal(3, attempts.Count);
        attempts[2].Result.SetResult();
        await WaitFor(host.Window, () => button.State == ActionButtonState.Success);

        void Touch()
        {
            var point = button.TranslatePoint(new Rect(button.Bounds.Size).Center, host.Window)!.Value;
            using var pointer = host.Window.TouchBegin(point, RawInputModifiers.None);
            host.Window.TouchEnd(pointer, point, RawInputModifiers.None);
            host.FlushLayout();
        }
    }

    [AvaloniaFact]
    public void ActionButtonTemplateUsesTheScopedTerminalToken()
    {
        var sibling = new ActionButton { Label = "Publish" };
        var scoped = new ActionButton { Label = "Publish" };
        var scope = new ThemeConfigProvider
        {
            Child = scoped,
            Config = new ThemeConfigBuilder()
                .WithControl(ActionButtonTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken(nameof(ActionButtonToken.ContentPadding), "32,0")
                    .WithToken(nameof(ActionButtonToken.SpinnerSweepAngle), "225")
                    .Build()).Build()
        };
        using var host = new ArcTestWindow(new StackPanel { Children = { sibling, scope } }, 1,
            new AtomUI.Desktop.Controls.Window());
        Assert.Equal(new Thickness(20, 0), sibling.Padding);
        Assert.Equal(new Thickness(32, 0), scoped.Padding);
        Assert.Equal(24, scoped.Bounds.Width - sibling.Bounds.Width, precision: 0);
        Assert.Equal(44, scoped.Bounds.Height);
        Assert.Equal(270, Assert.Single(sibling.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Arc>()).SweepAngle);
        Assert.Equal(225, Assert.Single(scoped.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Arc>()).SweepAngle);
        var arrow = Assert.Single(scoped.GetVisualDescendants().OfType<ArrowRightOutlined>());
        var check = Assert.Single(scoped.GetVisualDescendants().OfType<CheckOutlined>());
        Assert.Equal(scoped.Foreground, arrow.StrokeBrush);
        Assert.Equal(scoped.Foreground, check.StrokeBrush);
    }

    [AvaloniaFact]
    public async Task ActionSwapGalleryReplaysFollowLibraryAndInvite()
    {
        using var scene = new GalleryScenario("action-swap");
        var swaps = scene.Controls<ActionSwap>().ToArray();
        Assert.Equal(["FollowSwap", "LibrarySwap", "InviteSwap"], swaps.Select(swap => swap.Name));
        Assert.Equal(["Follow", "Add to library", "Send invite"], swaps.Select(swap => swap.ActiveState?.Label));
        Assert.True(scene.Shows("Emma Collins"));
        Assert.True(scene.Shows("Designing calm interfaces"));
        Assert.True(scene.Shows("ava@example.com"));

        var (follow, library, invite) = (swaps[0], swaps[1], swaps[2]);
        var followRight = BoundsOf(follow, scene.Window).Right;
        var libraryRestWidth = library.Bounds.Width;
        scene.Click(follow);
        Assert.Equal("following", follow.Value);
        Assert.Equal("Following", AutomationProperties.GetName(follow));
        Assert.True(scene.Shows("You’re following Emma Collins"));
        scene.Press(PhysicalKey.Space);
        Assert.Equal("follow", follow.Value);
        await scene.Until(() => Math.Abs(BoundsOf(follow, scene.Window).Right - followRight) < 0.5);

        var offline = Assert.Single(scene.Controls<ToggleSwitch>(), toggle => toggle.Name == "ActionSwapOffline");
        scene.Click(offline);
        Assert.True(offline.IsChecked);
        scene.Click(library);
        Assert.Equal(ActionButtonState.Pending, library.Phase);
        Assert.True(library.IsFocused);
        await scene.Until(() => Math.Abs(library.Bounds.Width - library.Bounds.Height) <= 0.5);
        await scene.Until(() => library.Phase == ActionButtonState.Failure);
        Assert.Equal("add", library.ActiveState!.Id);
        Assert.Equal("Try again", AutomationProperties.GetName(library));
        Assert.True(scene.Shows("Couldn’t save the article. Try again"));
        await WaitFor(scene.Window, () => library.Phase == ActionButtonState.Idle &&
            Math.Abs(library.Bounds.Width - libraryRestWidth) <= 0.5, TimeSpan.FromSeconds(3));
        Assert.Equal("Add to library", AutomationProperties.GetName(library));

        scene.Click(offline);
        scene.Click(library);
        await scene.Until(() => library.Value == "added");
        Assert.Equal("Added", AutomationProperties.GetName(library));
        Assert.True(scene.Shows("Saved to your library"));
        scene.Click(library);
        Assert.Equal("add", library.Value);

        scene.Click(invite);
        Assert.Equal(ActionButtonState.Pending, invite.Phase);
        Assert.Equal("Sending", AutomationProperties.GetName(invite));
        await scene.Until(() => invite.Value == "sent");
        Assert.Equal("Sent", AutomationProperties.GetName(invite));
        Assert.True(scene.Shows("Invite sent to Ava Mitchell"));
        await WaitFor(scene.Window, () => invite.Value == "send", TimeSpan.FromSeconds(3));
        Assert.Equal("Send invite", AutomationProperties.GetName(invite));
    }

    [AvaloniaFact]
    public async Task ActionSwapRejectsAStaleCompletionAndCyclesFromItsBoundState()
    {
        var first = new ActionSwapState { Id = "a", Label = "First" };
        var second = new ActionSwapState { Id = "b", Label = "Second", PendingLabel = "Switching" };
        var third = new ActionSwapState { Id = "c", Label = "Third" };
        var swap = new ActionSwap { DefaultValue = "a", States = { first, second, third } };
        using var host = new ArcTestWindow(swap, 1);
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        CancellationToken actionToken = default;
        swap.Action = (next, current, token) =>
        {
            calls++;
            Assert.Same(second, next);
            Assert.Same(first, current);
            actionToken = token;
            return completion.Task;
        };
        Activate(host.Window, swap);
        Press(host.Window, PhysicalKey.Enter);
        Assert.Equal(1, calls);
        Assert.Equal(ActionButtonState.Pending, swap.Phase);
        Assert.Equal("Switching", AutomationProperties.GetName(swap));
        swap.Value = "c";
        Assert.True(actionToken.IsCancellationRequested);
        completion.SetResult();
        await Task.Yield();
        host.FlushLayout();
        Assert.Equal("c", swap.Value);
        Assert.Same(third, swap.ActiveState);
        Assert.Equal(ActionButtonState.Idle, swap.Phase);

        var superseded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        swap.Action = (_, _, _) =>
        {
            swap.Value = "b";
            return superseded.Task;
        };
        Activate(host.Window, swap);
        superseded.SetResult();
        Assert.Equal(ActionButtonState.Idle, swap.Phase);
        Assert.Equal("b", swap.Value);

        swap.Value = "c";
        swap.Action = null;
        Activate(host.Window, swap);
        Assert.Equal("a", swap.Value);
        Assert.Same(first, swap.ActiveState);
        swap.States.Remove(second);
        swap.States.Remove(third);
        Assert.False(swap.IsEffectivelyEnabled);
    }

    [AvaloniaFact]
    public async Task ConfirmMovesFocusThroughUndo()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            SelectPage(window, "confirm-morph");
            var discard = FindButton(window, "Discard draft");
            Activate(window, discard);
            var confirm = FindButton(window, "Discard");
            Assert.True(confirm.IsFocused);
            Press(window, PhysicalKey.Escape);
            Assert.True(discard.IsFocused);
            Activate(window, discard);
            Activate(window, FindButton(window, "Discard"));
            await WaitFor(window, () => window.GetVisualDescendants().OfType<Button>()
                .Any(button => Equals(button.Content, "Undo")));
            var undo = FindButton(window, "Undo");
            Assert.True(undo.IsFocused);
            Activate(window, undo);
            await WaitFor(window, () => discard.IsAttachedToVisualTree());
            Assert.True(discard.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task ConfirmRequiresACompleteHoldAndCanCancelTheCountdownOrRetryInReducedMotion()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            SelectPage(window, "confirm-morph");
            ArcMotion.SetMode(window, ArcMotionMode.Reduced);
            var mode = Assert.Single(window.GetVisualDescendants().OfType<ComboBox>(),
                input => AutomationProperties.GetName(input) == "Confirmation method");
            var failure = Assert.Single(window.GetVisualDescendants().OfType<CheckBox>(),
                input => Equals(input.Content, "Fail the next discard"));
            var discard = FindButton(window, "Discard draft");
            mode.SelectedIndex = 1;
            Activate(window, discard);
            var hold = FindButton(window, "Hold to discard");
            var holdPoint = hold.TranslatePoint(hold.Bounds.Center - hold.Bounds.Position, window)!.Value;
            window.MouseDown(holdPoint, MouseButton.Left, RawInputModifiers.None);
            window.MouseUp(holdPoint, MouseButton.Left, RawInputModifiers.None);
            Press(window, PhysicalKey.Space);
            await Task.Delay(1100, TestContext.Current.CancellationToken);
            Assert.True(hold.IsAttachedToVisualTree());
            Assert.False(hold.IsLoading);

            failure.IsChecked = true;
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            await WaitFor(window, () => Equals(hold.Content, "Retry"));
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.True(hold.IsFocused);
            Activate(window, hold);
            await WaitFor(window, () => FindButtons(window, "Undo").Any());
            Activate(window, FindButton(window, "Undo"));
            await WaitFor(window, discard.IsAttachedToVisualTree);

            mode.SelectedIndex = 2;
            Activate(window, discard);
            Activate(window, FindButton(window, "Discard"));
            Assert.True(FindButton(window, "Cancel").IsFocused);
            Press(window, PhysicalKey.Escape);
            Assert.True(discard.IsFocused);
            Activate(window, discard);
            Activate(window, FindButton(window, "Discard"));
            var outside = failure.TranslatePoint(failure.Bounds.Center - failure.Bounds.Position, window)!.Value;
            window.MouseDown(outside, MouseButton.Left, RawInputModifiers.None);
            window.MouseUp(outside, MouseButton.Left, RawInputModifiers.None);
            Flush(window);
            Assert.True(discard.IsAttachedToVisualTree());

            failure.IsChecked = false;
            Activate(window, discard);
            Activate(window, FindButton(window, "Discard"));
            await WaitFor(window, () => FindButtons(window, "Undo").Any(), TimeSpan.FromSeconds(5));
            Assert.True(FindButton(window, "Undo").IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task AllEightGlyphsMorphAndReverseOnTheSameIconsAndSnapInReducedMotion()
    {
        var glyphs = Enum.GetValues<ArcIconMorphKind>().Select(kind => new ArcIconMorph(kind)).ToArray();
        var buttons = glyphs.Select(glyph => new Button { Icon = glyph.Icon, Width = 42, Height = 36 }).ToArray();
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(16) };
        row.Children.AddRange(buttons);
        using var host = new ArcTestWindow(row, 1, new AtomUI.Desktop.Controls.Window());
        var baseline = CaptureGlyphs(host.Window, glyphs);
        ArcMotion.SetMode(row, ArcMotionMode.Reduced);
        SetActive(true);
        Assert.All(glyphs, glyph => Assert.Null(glyph.Icon.Transitions));
        var active = CaptureGlyphs(host.Window, glyphs);
        for (var index = 0; index < glyphs.Length; index++)
        {
            Assert.False(baseline[index].SequenceEqual(active[index]), Enum.GetValues<ArcIconMorphKind>()[index].ToString());
        }

        SetActive(false);
        Assert.True(Matches(baseline, CaptureGlyphs(host.Window, glyphs)));
        ArcMotion.SetMode(row, ArcMotionMode.Standard);
        Assert.All(glyphs, glyph => Assert.NotNull(glyph.Icon.Transitions));
        SetActive(true);
        await WaitFor(host.Window, () =>
        {
            var current = CaptureGlyphs(host.Window, glyphs);
            return Enumerable.Range(0, glyphs.Length).All(index =>
                !current[index].SequenceEqual(baseline[index]) && !current[index].SequenceEqual(active[index]));
        });
        SetActive(false);
        await WaitFor(host.Window, () => Matches(baseline, CaptureGlyphs(host.Window, glyphs)));
        SetActive(true);
        await WaitFor(host.Window, () => !Matches(baseline, CaptureGlyphs(host.Window, glyphs)));
        ArcMotion.SetMode(row, ArcMotionMode.Off);
        Assert.True(Matches(active, CaptureGlyphs(host.Window, glyphs)));
        for (var index = 0; index < glyphs.Length; index++)
        {
            Assert.Same(glyphs[index].Icon, buttons[index].Icon);
        }

        void SetActive(bool next)
        {
            foreach (var glyph in glyphs)
            {
                glyph.IsActive = next;
            }
        }

        static bool Matches(SKColor[][] left, SKColor[][] right) =>
            left.Zip(right).All(pair => pair.First.SequenceEqual(pair.Second));
    }

    private static SKColor[][] CaptureGlyphs(Avalonia.Controls.Window window, ArcIconMorph[] glyphs)
    {
        Flush(window);
        using var frame = window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var stream = new MemoryStream();
        frame.Save(stream, PngBitmapEncoderOptions.Default);
        using var bitmap = SKBitmap.Decode(stream.ToArray());
        return glyphs.Select(glyph =>
        {
            var origin = glyph.Icon.TranslatePoint(default, window)!.Value;
            var bounds = PixelRect.FromRect(new Rect(origin, glyph.Icon.Bounds.Size), window.RenderScaling);
            Assert.True(bounds.Width > 0 && bounds.Height > 0);
            return Enumerable.Range(bounds.Y, bounds.Height)
                .SelectMany(y => Enumerable.Range(bounds.X, bounds.Width).Select(x => bitmap.GetPixel(x, y)))
                .ToArray();
        }).ToArray();
    }

    private static Button FindButton(Avalonia.Controls.Window window, string label) =>
        Assert.Single(FindButtons(window, label));

    private static IEnumerable<Button> FindButtons(Avalonia.Controls.Window window, string label) =>
        window.GetVisualDescendants().OfType<Button>().Where(button => Equals(button.Content, label));

    private static void SelectPage(GalleryWindow window, string slug)
    {
        window.NavigateToPage(slug);
        Flush(window);
    }

    private static void Activate(Avalonia.Controls.Window window, Avalonia.Controls.Button button)
    {
        button.BringIntoView();
        Assert.True(button.Focus());
        Press(window, PhysicalKey.Enter);
    }

    private static void Press(Avalonia.Controls.Window window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Flush(window);
    }

    private static async Task WaitFor(Avalonia.Controls.Window window, Func<bool> condition, TimeSpan? timeout = null)
    {
        var elapsed = Stopwatch.StartNew();
        while (!condition() && elapsed.Elapsed < (timeout ?? TimeSpan.FromSeconds(2)))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(condition());
    }

    private static void Flush(Avalonia.Controls.Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
