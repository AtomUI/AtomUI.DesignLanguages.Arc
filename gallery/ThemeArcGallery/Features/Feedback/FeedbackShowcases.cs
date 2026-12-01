using System.Diagnostics;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Threading;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Expander = AtomUI.Desktop.Controls.Expander;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.Feedback;

internal static class FeedbackShowcases
{
    internal static Control Alert(GalleryPreviewContext _)
    {
        var alert = new Alert
        {
            Message = "Review required", Description = "A second editor must approve this draft.",
            Type = AlertType.Warning, IsShowIcon = true, IsClosable = true
        };
        var restore = Command("Restore warning");
        restore.IsEnabled = false;
        var history = Command("Open draft history");
        alert.ExtraAction = history;
        var status = Status();
        alert.CloseRequest += (_, _) =>
        {
            alert.IsVisible = false;
            restore.IsEnabled = true;
            restore.Focus();
        };
        restore.Click += (_, _) =>
        {
            alert.IsVisible = true;
            restore.IsEnabled = false;
            history.Focus();
        };
        history.Click += (_, _) => status.Text = "Draft history opened";
        return Column(alert, restore, status);
    }

    internal static Control Toast(GalleryPreviewContext context)
    {
        WindowMessageManager? manager = null;
        var counter = 0;
        var announce = Command("Show saved receipt");
        var clear = Command("Dismiss receipts");
        var status = Status();
        var content = Column(new WrapPanel { ItemSpacing = 9, Children = { announce, clear } }, status);
        content.AttachedToVisualTree += (_, _) =>
            manager = new WindowMessageManager(context.Window) { MaxItems = 3, IsPauseOnHover = true };
        content.DetachedFromVisualTree += (_, _) =>
        {
            manager?.Dispose();
            manager = null;
        };
        announce.Click += (_, _) =>
        {
            var number = ++counter;
            manager?.Show(new Message($"Draft saved · {number}", MessageType.Success,
                expiration: TimeSpan.FromMilliseconds(2300), onClose: () => status.Text = $"Receipt {number} closed"));
        };
        clear.Click += (_, _) => manager?.DestroyAll();
        return content;
    }

    internal static Control Progress(GalleryPreviewContext context)
    {
        var run = Command("Start review check");
        var bar = Meter(100, 0);
        var status = Status();
        status.Text = "Ready to check";
        run.Click += async (_, _) =>
        {
            run.IsEnabled = false;
            try
            {
                bar.Value = 0;
                status.Text = "Checking draft";
                for (var value = 20; value <= 100; value += 20)
                {
                    await Task.Delay(125, context.Cancellation);
                    bar.Value = value;
                }
                status.Text = "Review check complete";
                run.Content = "Run again";
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                run.IsEnabled = true;
            }
        };
        return Column(bar, run, status);
    }

    internal static Control Skeleton(GalleryPreviewContext context)
    {
        var skeleton = new Skeleton
        {
            Width = 300, IsLoading = true, IsActive = true,
            Content = new TextBlock { Text = "Draft review ready" }
        };
        var frame = new Border { MinHeight = 120, Child = skeleton };
        var load = Command("Load draft review");
        frame.GetObservable(ArcMotion.ModeProperty).Subscribe(mode => skeleton.IsActive = mode == ArcMotionMode.Standard);
        frame.DetachedFromVisualTree += (_, _) => skeleton.IsActive = false;
        load.Click += async (_, _) =>
        {
            load.IsEnabled = false;
            skeleton.IsLoading = true;
            try
            {
                await Task.Delay(400, context.Cancellation);
                skeleton.IsLoading = false;
                load.Content = "Reload draft review";
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                load.IsEnabled = true;
            }
        };
        return Column(frame, load);
    }

    internal static Control ToastStack(GalleryPreviewContext context)
    {
        WindowNotificationManager? manager = null;
        var show = Command("Show review notices");
        var clear = Command("Dismiss all notices");
        var status = Status();
        var content = Column(new WrapPanel { ItemSpacing = 9, Children = { show, clear } }, status);
        content.AttachedToVisualTree += (_, _) => manager = new WindowNotificationManager(context.Window)
        {
            Position = NotificationPosition.TopRight, IsStackEnabled = true, StackThreshold = 2, MaxItems = 5,
            IsPauseOnHover = true
        };
        content.DetachedFromVisualTree += (_, _) =>
        {
            manager?.Dispose();
            manager = null;
        };
        show.Click += (_, _) =>
        {
            manager?.DestroyAll();
            foreach (var title in new[] { "Copy review", "Design review", "Accessibility review", "Publish review" })
            {
                manager?.Show(new Notification(title, "Ready for the draft owner.", expiration: TimeSpan.Zero,
                    onClose: () => status.Text = $"{title} dismissed"));
            }
        };
        clear.Click += (_, _) => manager?.DestroyAll();
        return content;
    }

    internal static Control Usage(GalleryPreviewContext _)
    {
        var values = new[] { 58, 12, 30 };
        var bar = new Grid { Width = 325, Height = 10 };
        var tokens = new object[] { SharedTokenKind.ColorText, SharedTokenKind.ColorWarning, SharedTokenKind.ColorFillSecondary };
        for (var index = 0; index < values.Length; index++)
        {
            bar.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var segment = new Border { Name = $"UsageSegment{index}", IsHitTestVisible = false };
            segment.Bind(Border.BackgroundProperty, new DynamicResourceExtension(tokens[index]));
            Grid.SetColumn(segment, index);
            bar.Children.Add(segment);
        }
        var status = Status();
        var add = Command("Allocate 10 more");
        add.Click += (_, _) =>
        {
            values[0] += Math.Min(10, values[2]);
            values[2] = 100 - values[0] - values[1];
            Update();
        };
        Update();
        return Column(bar, status, add);

        void Update()
        {
            for (var index = 0; index < values.Length; index++)
            {
                bar.ColumnDefinitions[index].Width = new GridLength(values[index], GridUnitType.Star);
            }
            status.Text = $"Used {values[0]} · Reserved {values[1]} · Available {values[2]}";
            add.IsEnabled = values[2] > 0;
        }
    }

    internal static Control Checklist(GalleryPreviewContext _)
    {
        var items = new[] { "Create a draft", "Invite a reviewer", "Publish the first draft" }
            .Select(label => new CheckBox { Content = label }).ToArray();
        var meter = Meter(items.Length, 0);
        var list = new Expander { Width = 320, IsExpanded = true, Content = Column(items) };
        foreach (var item in items)
        {
            item.GetObservable(CheckBox.IsCheckedProperty).Subscribe(_ =>
            {
                var selected = items.Count(entry => entry.IsChecked == true);
                meter.Value = selected;
                list.Header = $"{selected} of {items.Length} complete";
            });
        }
        return Column(meter, list);
    }

    internal static Control Steps(GalleryPreviewContext _)
    {
        var steps = new Steps { Current = 0, Width = 470 };
        var names = new[] { "Draft", "Review", "Publish" };
        foreach (var name in names)
        {
            steps.Items.Add(new StepsItem { Header = name });
        }
        var earlier = Command("Previous step");
        var next = Command("Next step");
        var status = Status();
        earlier.Click += (_, _) => steps.Current = Math.Max(0, steps.Current - 1);
        next.Click += (_, _) => steps.Current = Math.Min(names.Length - 1, steps.Current + 1);
        steps.GetObservable(AtomUI.Desktop.Controls.Steps.CurrentProperty).Subscribe(current =>
        {
            if (current >= 0 && current < names.Length)
            {
                status.Text = $"Step {current + 1} of {names.Length} · {names[current]}";
                earlier.IsEnabled = current > 0;
                next.IsEnabled = current < names.Length - 1;
            }
        });
        return Column(steps, new WrapPanel { ItemSpacing = 9, Children = { earlier, next } }, status);
    }

    internal static Control Cookies(GalleryPreviewContext _)
    {
        var host = new ContentControl();
        var manage = Command("Manage preferences");
        var refuse = Command("Use essentials only");
        var reopen = Command("Reopen preferences");
        var analytics = new ToggleSwitch();
        var personalization = new ToggleSwitch();
        AutomationProperties.SetName(analytics, "Analytics");
        AutomationProperties.SetName(personalization, "Personalization");
        var saved = (Analytics: false, Personalization: false);
        var save = Command("Save preferences");
        var cancel = Command("Cancel changes");
        var status = Status();
        var banner = Column(new TextBlock { Text = "Optional cookies" },
            new WrapPanel { ItemSpacing = 9, Children = { manage, refuse } });
        var settings = Column(new TextBlock { Text = "Analytics" }, analytics, new TextBlock { Text = "Personalization" },
            personalization, new WrapPanel { ItemSpacing = 9, Children = { save, cancel } });
        host.Content = banner;
        manage.Click += (_, _) => Open();
        reopen.Click += (_, _) => Open();
        refuse.Click += (_, _) =>
        {
            saved = (false, false);
            Close();
        };
        save.Click += (_, _) =>
        {
            saved = (analytics.IsChecked == true, personalization.IsChecked == true);
            Close();
        };
        cancel.Click += (_, _) => Close();
        return Column(host, status);

        void Open()
        {
            analytics.IsChecked = saved.Analytics;
            personalization.IsChecked = saved.Personalization;
            host.Content = settings;
            host.UpdateLayout();
            analytics.Focus();
        }

        void Close()
        {
            host.Content = reopen;
            status.Text = $"Analytics {(saved.Analytics ? "on" : "off")} · Personalization {(saved.Personalization ? "on" : "off")}";
            host.UpdateLayout();
            reopen.Focus();
        }
    }

    internal static Control Announcement(GalleryPreviewContext _)
    {
        var topics = new[] { "Draft review is open", "Review closes in", "The style guide has been updated" };
        var clock = Stopwatch.StartNew();
        var rotation = Stopwatch.StartNew();
        var interval = TimeSpan.FromSeconds(6);
        var closesAt = TimeSpan.FromMinutes(2);
        var message = Status();
        var countdown = new TextBlock();
        var action = Command("Read announcement");
        var previous = Command("Previous announcement");
        var next = Command("Next announcement");
        var pause = Command("Pause rotation");
        var dismiss = Command("Dismiss announcement");
        var restore = Command("Restore announcements");
        var status = Status();
        restore.IsVisible = false;
        var face = Column(new WrapPanel { ItemSpacing = 8, Children = { message, countdown, action } },
            new WrapPanel { ItemSpacing = 8, Children = { previous, next, pause, dismiss } });
        var bar = new Border { Padding = new Thickness(12), Child = face, ClipToBounds = true };
        bar.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        var collapse = new Transitions
        {
            new DoubleTransition
            {
                Property = Layoutable.HeightProperty, Duration = ArcMotionPresets.Standard,
                Easing = ArcMotionPresets.CreateStandardEasing()
            }
        };
        var tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        var index = 0;
        var paused = false;
        tick.Tick += (_, _) =>
        {
            var shouldRotate = !paused && !bar.IsPointerOver && !bar.IsKeyboardFocusWithin &&
                               ArcMotion.GetMode(bar) == ArcMotionMode.Standard;
            if (shouldRotate && !rotation.IsRunning)
            {
                rotation.Start();
            }
            else if (!shouldRotate)
            {
                rotation.Stop();
            }

            if (rotation.Elapsed >= interval)
            {
                Move(1);
            }
            UpdateCountdown();
        };
        bar.AttachedToVisualTree += (_, _) =>
        {
            if (bar.IsEnabled)
            {
                tick.Start();
            }
        };
        bar.DetachedFromVisualTree += (_, _) => tick.Stop();
        previous.Click += (_, _) => Move(-1);
        next.Click += (_, _) => Move(1);
        action.Click += (_, _) => status.Text = $"Opened · {topics[index]}";
        pause.Click += (_, _) =>
        {
            paused = !paused;
            pause.Content = paused ? "Resume rotation" : "Pause rotation";
        };
        dismiss.Click += (_, _) =>
        {
            tick.Stop();
            rotation.Stop();
            bar.Height = bar.Bounds.Height;
            bar.Transitions = ArcMotion.GetMode(bar) == ArcMotionMode.Standard ? collapse : null;
            bar.Height = 0;
            bar.IsEnabled = false;
            restore.IsVisible = true;
            restore.Focus();
        };
        restore.Click += (_, _) =>
        {
            bar.Transitions = null;
            bar.ClearValue(Layoutable.HeightProperty);
            bar.IsEnabled = true;
            restore.IsVisible = false;
            UpdateCountdown();
            tick.Start();
            next.Focus();
        };
        Move(0);
        return Column(bar, restore, status);

        void Move(int step)
        {
            index = (index + step + topics.Length) % topics.Length;
            message.Text = topics[index];
            rotation.Reset();
            UpdateCountdown();
        }

        void UpdateCountdown()
        {
            countdown.IsVisible = index == 1;
            if (countdown.IsVisible)
            {
                var remaining = TimeSpan.FromSeconds(Math.Max(0, Math.Ceiling((closesAt - clock.Elapsed).TotalSeconds)));
                countdown.Text = remaining.ToString(@"mm\:ss");
            }
        }
    }

    private static ProgressBar Meter(int maximum, int current)
    {
        var valueLabel = new TextBlock { MinWidth = 42, TextAlignment = Avalonia.Media.TextAlignment.Right };
        var bar = new ProgressBar
        {
            Width = 290, Maximum = maximum, Value = current, ProgressInfoContent = valueLabel,
            IsMotionEnabled = false, HorizontalAlignment = HorizontalAlignment.Left
        };
        bar.GetObservable(ProgressBar.ValueProperty).Subscribe(value => valueLabel.Text = $"{value / maximum:P0}");
        return bar;
    }

    private static Button Command(string label) => new() { Content = label, HorizontalAlignment = HorizontalAlignment.Left };

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
