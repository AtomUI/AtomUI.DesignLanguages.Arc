using System.Globalization;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using Card = AtomUI.Desktop.Controls.Card;
using Carousel = AtomUI.Desktop.Controls.Carousel;
using CarouselPage = AtomUI.Desktop.Controls.CarouselPage;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Collections;

internal static partial class CollectionShowcases
{
    internal static Control Compare(GalleryPreviewContext context)
    {
        var image = CoverArtwork(((GalleryWindow)context.Window).Banner);
        var before = CoverImage("OriginalCover", image);
        var after = CoverImage("GradedCover", image);
        var graded = new Grid
        {
            IsHitTestVisible = false,
            Children = { after, Tint(Color.FromArgb(101, 27, 52, 142)) }
        };
        var line = new Border { Width = 2, Background = Brushes.White, IsHitTestVisible = false };
        var grip = Command("↔");
        grip.Width = 41;
        grip.Height = 39;
        grip.Padding = default;
        var layer = new Canvas { Children = { line, grip } };
        var frame = new Grid
        {
            Name = "ComparisonViewport", Width = 455, Height = 236, ClipToBounds = true,
            Background = Brushes.Transparent, Children = { before, graded, layer }
        };
        var report = Status();
        var fraction = .5;
        IPointer? pointer = null;
        grip.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (pointer is null && args.GetCurrentPoint(frame).Properties.IsLeftButtonPressed)
            {
                grip.Focus();
                pointer = args.Pointer;
                args.Pointer.Capture(frame);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        frame.PointerMoved += (_, args) =>
        {
            if (ReferenceEquals(args.Pointer, pointer) && frame.Bounds.Width > 0)
            {
                fraction = Math.Clamp(args.GetPosition(frame).X / frame.Bounds.Width, 0, 1);
                Position();
            }
        };
        frame.PointerReleased += (_, args) =>
        {
            if (ReferenceEquals(args.Pointer, pointer))
            {
                pointer = null;
                args.Pointer.Capture(null);
            }
        };
        frame.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(args.Pointer, pointer))
            {
                pointer = null;
            }
        };
        frame.DetachedFromVisualTree += (_, _) =>
        {
            var captured = pointer;
            pointer = null;
            captured?.Capture(null);
        };
        grip.KeyDown += (_, args) =>
        {
            var target = args.Key switch
            {
                Key.Left => Math.Max(0, fraction - .05),
                Key.Right => Math.Min(1, fraction + .05),
                Key.Home => 0,
                Key.End => 1,
                _ => fraction
            };
            if (target != fraction)
            {
                fraction = target;
                Position();
                args.Handled = true;
            }
        };
        frame.SizeChanged += (_, _) => Position();
        Position();
        return Column(Panel(frame, 0), Row(new TextBlock { Text = "Adjusted" }, new TextBlock { Text = "Original" }), report);

        void Position()
        {
            var width = frame.Bounds.Width;
            var height = frame.Bounds.Height;
            var x = width * fraction;
            graded.Clip = new RectangleGeometry(new Rect(0, 0, x, height));
            line.Height = height;
            Canvas.SetLeft(line, Math.Clamp(x - 1, 0, Math.Max(0, width - 2)));
            Canvas.SetLeft(grip, Math.Clamp(x - grip.Width / 2, 0, Math.Max(0, width - grip.Width)));
            Canvas.SetTop(grip, (height - grip.Height) / 2);
            var percent = (fraction * 100).ToString("0", CultureInfo.InvariantCulture) + "%";
            AutomationProperties.SetName(grip, $"Comparison divider, {percent} adjusted");
            report.Text = $"{percent} adjusted";
        }
    }

    internal static Control Carousel(GalleryPreviewContext context)
    {
        var banner = CoverArtwork(((GalleryWindow)context.Window).Banner);
        var carousel = new Carousel
        {
            Width = 460, Height = 240, IsInfinite = false, IsShowNavButtons = true,
            IsShowPagination = true, IsSwipeEnabled = true, Focusable = true
        };
        var report = Status();
        var covers = new[]
        {
            (Title: "Draft cover", Shade: Color.FromArgb(138, 45, 36, 101)),
            (Title: "Proofing cover", Shade: Color.FromArgb(147, 24, 76, 66)),
            (Title: "Release cover", Shade: Color.FromArgb(143, 117, 44, 38))
        };
        foreach (var (title, shade) in covers)
        {
            carousel.Items.Add(new CarouselPage
            {
                Content = new Grid
                {
                    Background = Brushes.Transparent,
                    Children =
                    {
                        CoverImage("SlideArtwork", banner), Tint(shade),
                        new TextBlock
                        {
                            Text = title, FontSize = 27, FontWeight = FontWeight.Bold, Foreground = Brushes.White,
                            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                            IsHitTestVisible = false
                        }
                    }
                }
            });
        }
        carousel.GetObservable(AtomUI.Desktop.Controls.Carousel.SelectedIndexProperty).Subscribe(index =>
        {
            if (index >= 0 && index < covers.Length)
            {
                var label = $"{index + 1} of {covers.Length} · {covers[index].Title}";
                report.Text = label;
                AutomationProperties.SetName(carousel, label);
            }
        });
        carousel.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            switch (args.Key)
            {
                case Key.Left:
                    carousel.Previous();
                    break;
                case Key.Right:
                    carousel.Next();
                    break;
                default:
                    return;
            }
            args.Handled = true;
        }, RoutingStrategies.Tunnel);
        carousel.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (args.Source is Visual source &&
                !source.GetSelfAndVisualAncestors().OfType<CarouselNavButton>().Any())
            {
                carousel.Focus();
            }
        }, RoutingStrategies.Tunnel);
        carousel.SelectedIndex = 0;
        return Column(Panel(carousel, 0), report);
    }

    internal static Control CardStack(GalleryPreviewContext context)
    {
        var drafts = new List<DraftCard>
        {
            new("outline", "Draft outline", "Decide the sections for the launch notes."),
            new("copy", "Copy review", "Check the cover language before handoff."),
            new("layout", "Layout proof", "Confirm headings and body copy align.")
        };
        var discarded = new Stack<DraftCard>();
        var stage = new Canvas { Width = 380, Height = 186, Background = Brushes.Transparent };
        var discard = Command("Discard current card");
        var undo = Command("Undo discard");
        var report = Status();
        var transform = new TranslateTransform();
        Card? topCard = null;
        Card? exiting = null;
        IPointer? pointer = null;
        var origin = 0d;
        discard.Click += (_, _) => Discard(1);
        undo.Click += (_, _) =>
        {
            if (discarded.TryPop(out var restored))
            {
                drafts.Insert(0, restored);
                RenderStack();
                report.Text = $"Restored {restored.Title}";
            }
        };
        stage.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (pointer is null && topCard is { } card && args.Source is Visual source &&
                source.GetSelfAndVisualAncestors().Contains(card) && args.GetCurrentPoint(stage).Properties.IsLeftButtonPressed)
            {
                pointer = args.Pointer;
                origin = args.GetPosition(stage).X;
                args.Pointer.Capture(stage);
            }
        }, RoutingStrategies.Tunnel);
        stage.PointerMoved += (_, args) =>
        {
            if (ReferenceEquals(pointer, args.Pointer))
            {
                transform.X = args.GetPosition(stage).X - origin;
            }
        };
        stage.PointerReleased += (_, args) =>
        {
            if (!ReferenceEquals(pointer, args.Pointer))
            {
                return;
            }
            var step = Math.Sign(transform.X);
            var toss = Math.Abs(transform.X) >= 95;
            var offset = transform.X;
            Release();
            if (toss)
            {
                Discard(step, offset);
            }
        };
        stage.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(pointer, args.Pointer))
            {
                Release();
            }
        };
        stage.DetachedFromVisualTree += (_, _) => Release();
        stage.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            if (mode != ArcMotionMode.Standard && exiting is { } outgoing)
            {
                stage.Children.Remove(outgoing);
                exiting = null;
            }
        });
        RenderStack();
        return Column(stage, Row(discard, undo), report);

        void Release()
        {
            var captured = pointer;
            pointer = null;
            captured?.Capture(null);
            transform.X = 0;
        }

        void RenderStack()
        {
            stage.Children.Clear();
            exiting = null;
            topCard = null;
            for (var index = Math.Min(2, drafts.Count - 1); index >= 0; index--)
            {
                var item = drafts[index];
                var card = new Card
                {
                    Width = 336 - index * 10, Height = 145, Header = item.Title,
                    Content = new TextBlock { Text = item.Detail, TextWrapping = TextWrapping.Wrap },
                    Tag = item.Key, IsHitTestVisible = index == 0
                };
                Canvas.SetLeft(card, 16 + index * 5);
                Canvas.SetTop(card, 18 - index * 8);
                stage.Children.Add(card);
                if (index == 0)
                {
                    transform = new TranslateTransform();
                    card.RenderTransform = transform;
                    topCard = card;
                }
            }
            discard.IsEnabled = drafts.Count > 0;
            undo.IsEnabled = discarded.Count > 0;
            report.Text = drafts.Count > 0 ? $"Current · {drafts[0].Title}" : "No cards remain";
        }

        async void Discard(int step, double offset = 0)
        {
            if (drafts.Count == 0)
            {
                return;
            }
            var outgoing = topCard;
            var removed = drafts[0];
            drafts.RemoveAt(0);
            discarded.Push(removed);
            RenderStack();
            report.Text = $"Discarded {removed.Title}";
            if (outgoing is null || ArcMotion.GetMode(stage) != ArcMotionMode.Standard)
            {
                return;
            }
            exiting = outgoing;
            outgoing.IsHitTestVisible = false;
            var slide = new TranslateTransform(offset, 0);
            outgoing.RenderTransform = slide;
            stage.Children.Add(outgoing);
            slide.Transitions = new Transitions
            {
                new DoubleTransition
                {
                    Property = TranslateTransform.XProperty, Duration = ArcMotionPresets.Standard,
                    Easing = ArcMotionPresets.CreateExitEasing()
                }
            };
            slide.X = step * 450;
            try
            {
                await Task.Delay(ArcMotionPresets.Standard, context.Cancellation);
                if (ReferenceEquals(exiting, outgoing))
                {
                    stage.Children.Remove(outgoing);
                    exiting = null;
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        }
    }

    private static Image CoverImage(string name, IImage image) =>
        new() { Name = name, Source = image, Stretch = Stretch.UniformToFill, IsHitTestVisible = false };

    private static CroppedBitmap CoverArtwork(Bitmap source)
    {
        var start = source.PixelSize.Width / 2;
        return new CroppedBitmap
        {
            Source = source,
            SourceRect = new PixelRect(start, 0, source.PixelSize.Width - start, source.PixelSize.Height)
        };
    }

    private static Border Tint(Color color) => new() { Background = new SolidColorBrush(color), IsHitTestVisible = false };

    private sealed record DraftCard(string Key, string Title, string Detail);
}
