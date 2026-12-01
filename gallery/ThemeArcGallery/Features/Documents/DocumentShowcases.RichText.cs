using ArcDesktopExamples;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaRichEditor.Controls;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Documents;

internal static partial class DocumentShowcases
{
    internal static Control RichText(GalleryPreviewContext context)
    {
        var editor = new DraftEditor
        {
            DefaultFontSize = 10.5, Margin = new Thickness(8), MinHeight = 200,
            AutoLinkOnType = false, AllowImages = false, AllowTables = false, AllowRichPaste = false,
            AllowLocalFileImages = false, AllowRemoteImagesOnPaste = false
        };
        AutomationProperties.SetName(editor, "Draft rich text");
        editor.Bind(RichEditor.DefaultForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        editor.Bind(RichEditor.CaretBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        editor.Document = ArcDocumentMarkdown.Read("# Draft review\n\nSelect these words to format them.\n\nType / on an empty line for blocks.");
        var reference = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        editor.RaiseEvent(reference);
        var client = reference.Client;

        var bold = Command("Bold");
        var italic = Command("Italic");
        var strike = Command("Strike");
        var toolbar = Surface(Commands(bold, italic, strike));
        toolbar.Width = 250;
        toolbar.IsVisible = false;
        bold.Focusable = italic.Focusable = strike.Focusable = false;

        var slashItems = new (string Label, Action Change)[]
        {
            ("Paragraph", () => editor.SetHeading(0)),
            ("Heading 1", () => editor.SetHeading(1)),
            ("Heading 2", () => editor.SetHeading(2)),
            ("Heading 3", () => editor.SetHeading(3)),
            ("Bullet list", editor.ToggleBullet),
            ("Numbered list", editor.ToggleNumbering),
            ("Quote", editor.ToggleQuote),
            ("Divider", editor.InsertDivider)
        };
        var query = new TextBlock();
        var results = new AtomUI.Desktop.Controls.ListBox { Width = 196 };
        AutomationProperties.SetName(results, "Block commands");
        var palette = Surface(Column(query, results));
        palette.Width = 215;
        palette.IsVisible = false;

        var field = Surface(new ScrollViewer { Content = editor });
        field.Padding = default;
        var frame = new Grid
        {
            MinWidth = 455, Height = 225,
            Children = { field, new Canvas { Children = { toolbar, palette } } }
        };
        var undo = Command("Undo edit");
        var redo = Command("Redo edit");
        var copyHtml = Command("Copy HTML");
        var copyMarkdown = Command("Copy Markdown");
        var status = Status();
        var slashQuery = string.Empty;
        (int Line, int Column)? anchor = null;
        var isSelecting = false;
        var formatInProgress = false;
        var candidates = Array.Empty<(string Label, Action Change)>();

        editor.TextChanged += (_, _) =>
        {
            if (!formatInProgress)
            {
                toolbar.IsVisible = false;
            }
            UpdateHistory();
        };
        editor.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (palette.IsVisible)
            {
                ClosePalette(insertLiteral: true);
            }
            toolbar.IsVisible = false;
            isSelecting = args.GetCurrentPoint(editor).Properties.IsLeftButtonPressed;
            anchor = isSelecting ? Caret() : null;
            if (isSelecting && args.ClickCount > 1)
            {
                ShowSelectionToolbar();
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        editor.AddHandler(InputElement.PointerReleasedEvent, (_, _) =>
        {
            if (isSelecting && anchor != Caret())
            {
                ShowSelectionToolbar();
            }
            isSelecting = false;
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        editor.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (palette.IsVisible)
            {
                RoutePaletteKey(args);
                return;
            }
            var shift = args.KeyModifiers.HasFlag(KeyModifiers.Shift);
            if (shift && args.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
            {
                anchor ??= Caret();
            }
            else if (args.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.Escape)
            {
                anchor = null;
                toolbar.IsVisible = false;
            }
        }, RoutingStrategies.Tunnel);
        editor.AddHandler(InputElement.KeyUpEvent, (_, args) =>
        {
            if (!palette.IsVisible && args.KeyModifiers.HasFlag(KeyModifiers.Shift) && anchor is { } start)
            {
                if (start != Caret())
                {
                    ShowSelectionToolbar();
                }
                else
                {
                    toolbar.IsVisible = false;
                }
            }
            else if (!palette.IsVisible && args.Key == Key.A &&
                     (args.KeyModifiers.HasFlag(KeyModifiers.Control) || args.KeyModifiers.HasFlag(KeyModifiers.Meta)))
            {
                ShowSelectionToolbar();
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        editor.AddHandler(InputElement.TextInputEvent, (_, args) =>
        {
            if (string.IsNullOrEmpty(args.Text))
            {
                return;
            }
            if (palette.IsVisible)
            {
                slashQuery += args.Text;
                RefreshCandidates();
                args.Handled = true;
            }
            else if (args.Text == "/" && IsEmptyCurrentLine())
            {
                slashQuery = string.Empty;
                toolbar.IsVisible = false;
                palette.IsVisible = true;
                RefreshCandidates();
                args.Handled = true;
            }
            else if (args.Text == " " && TryFormatMarker())
            {
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        results.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (args.InitialPressMouseButton == MouseButton.Left && args.Source is Visual source &&
                source.GetSelfAndVisualAncestors().OfType<AtomUI.Desktop.Controls.ListBoxItem>().Any())
            {
                ApplyCandidate();
                args.Handled = true;
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        bold.Click += (_, _) => Format(editor.ToggleBold);
        italic.Click += (_, _) => Format(editor.ToggleItalic);
        strike.Click += (_, _) => Format(editor.ToggleStrikethrough);
        undo.Click += (_, _) => { editor.Undo(); editor.Focus(); };
        redo.Click += (_, _) => { editor.Redo(); editor.Focus(); };
        copyHtml.Click += async (_, _) => await CopyAsync(context, editor.ToHtml(), status, "HTML copied");
        copyMarkdown.Click += async (_, _) =>
        {
            if (editor.Document is { } document)
            {
                await CopyAsync(context, ArcDocumentMarkdown.Write(document), status, "Markdown copied");
            }
        };
        frame.SizeChanged += (_, _) =>
        {
            if (toolbar.IsVisible)
            {
                Position(toolbar, 55, above: true);
            }
            if (palette.IsVisible)
            {
                Position(palette, results.Height + 44, above: false);
            }
        };
        UpdateHistory();
        return Column(frame, Commands(undo, redo, copyHtml, copyMarkdown), status);

        void Format(Action apply)
        {
            formatInProgress = true;
            try
            {
                apply();
                editor.Focus();
            }
            finally
            {
                formatInProgress = false;
            }
        }

        void UpdateHistory()
        {
            undo.IsEnabled = editor.CanUndo;
            redo.IsEnabled = editor.CanRedo;
        }

        (int Line, int Column) Caret()
        {
            var (_, _, line, column) = editor.GetStatus();
            return (line, column);
        }

        string CurrentLine()
        {
            var lines = editor.GetPlainText().ReplaceLineEndings("\n").Split('\n');
            return lines.ElementAtOrDefault(Caret().Line - 1) ?? string.Empty;
        }

        bool IsEmptyCurrentLine() => Caret().Column == 1 && CurrentLine().Length == 0;

        bool TryFormatMarker()
        {
            var marker = CurrentLine();
            if (Caret().Column != marker.Length + 1)
            {
                return false;
            }
            switch (marker)
            {
                case "#" or "##" or "###":
                    editor.RemoveCurrentMarker();
                    editor.SetHeading(marker.Length);
                    return true;
                case ">":
                    editor.RemoveCurrentMarker();
                    editor.ToggleQuote();
                    return true;
                default:
                    return false;
            }
        }

        void ShowSelectionToolbar()
        {
            toolbar.IsVisible = true;
            Position(toolbar, 55, above: true);
        }

        void Position(Control popup, double estimatedHeight, bool above)
        {
            var caret = client?.CursorRectangle ?? default;
            var point = editor.TranslatePoint(caret.BottomLeft, frame) ?? new Point(14, 28);
            var top = above && point.Y >= estimatedHeight + 8 ? point.Y - estimatedHeight - caret.Height : point.Y + 5;
            Canvas.SetLeft(popup, Math.Clamp(point.X, 0, Math.Max(0, frame.Bounds.Width - popup.Width)));
            Canvas.SetTop(popup, Math.Clamp(top, 0, Math.Max(0, frame.Bounds.Height - estimatedHeight)));
        }

        void RefreshCandidates()
        {
            candidates = slashItems.Where(item => item.Label.Contains(slashQuery, StringComparison.OrdinalIgnoreCase)).ToArray();
            results.ItemsSource = candidates.Select(item => item.Label).ToArray();
            results.SelectedIndex = candidates.Length == 0 ? -1 : 0;
            results.Height = Math.Clamp(candidates.Length * 44 + 2, 44, 136);
            query.Text = candidates.Length == 0 ? "No matching block" : slashQuery.Length == 0 ? "Block commands" : $"/{slashQuery}";
            Position(palette, results.Height + 44, above: false);
        }

        void RoutePaletteKey(KeyEventArgs args)
        {
            switch (args.Key)
            {
                case Key.Back:
                    if (slashQuery.Length > 0)
                    {
                        slashQuery = slashQuery[..^1];
                        RefreshCandidates();
                    }
                    else
                    {
                        ClosePalette(insertLiteral: false);
                    }
                    break;
                case Key.Escape:
                    ClosePalette(insertLiteral: true);
                    break;
                case Key.Up or Key.Down:
                    if (candidates.Length > 0)
                    {
                        var offset = args.Key == Key.Up ? -1 : 1;
                        results.SelectedIndex = (results.SelectedIndex + offset + candidates.Length) % candidates.Length;
                    }
                    break;
                case Key.Enter:
                    ApplyCandidate();
                    break;
                default:
                    return;
            }
            args.Handled = true;
        }

        void ApplyCandidate()
        {
            if (results.SelectedIndex < 0 || results.SelectedIndex >= candidates.Length)
            {
                return;
            }
            var change = candidates[results.SelectedIndex].Change;
            ClosePalette(insertLiteral: false);
            Format(change);
        }

        void ClosePalette(bool insertLiteral)
        {
            palette.IsVisible = false;
            if (insertLiteral)
            {
                editor.InsertText($"/{slashQuery}");
            }
        }
    }

    private static Border Surface(Control child)
    {
        var border = new Border
        {
            Child = child, Padding = new Thickness(8), CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(1)
        };
        border.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        border.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        return border;
    }

    private sealed class DraftEditor : RichEditor
    {
        internal void RemoveCurrentMarker()
        {
            base.OnKeyDown(new KeyEventArgs { RoutedEvent = KeyDownEvent, Key = Key.Home, KeyModifiers = KeyModifiers.Shift });
            base.OnKeyDown(new KeyEventArgs { RoutedEvent = KeyDownEvent, Key = Key.Back });
        }
    }
}
