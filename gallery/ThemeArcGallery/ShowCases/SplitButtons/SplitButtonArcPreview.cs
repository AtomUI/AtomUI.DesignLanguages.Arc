using System.Globalization;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.ShowCases.SplitButtons;

// The two labels in this example share "Cop". Keep it in the same visual and animate only the changed suffix.
internal sealed class SplitButtonArcPreview
{
    private static readonly Size Unbounded = new(double.PositiveInfinity, double.PositiveInfinity);
    private readonly SplitButton _split;
    private readonly StackPanel _content;
    private readonly Canvas _suffix = new() { ClipToBounds = true, VerticalAlignment = VerticalAlignment.Center };
    private readonly StackPanel _readyText = Glyphs("y page");
    private readonly StackPanel _copiedText = Glyphs("ied");
    private readonly IconPresenter _readyIcon;
    private readonly IconPresenter _copiedIcon;
    private IDisposable? _finish;
    private IconBlend? _iconBlend;
    private TimeSpan? _iconStarted;
    private Action<TimeSpan>? _iconFrame;
    private bool _iconFrameQueued;
    private bool _copied;

    internal SplitButtonArcPreview(SplitButton split)
    {
        _split = split;
        _content = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        _readyIcon = Icon(new CopyOutlined(), "ArcSplitReadyIcon");
        _copiedIcon = Icon(new CheckOutlined(), "ArcSplitCopiedIcon");
        var icons = new Grid { Children = { _readyIcon, _copiedIcon } };
        var words = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children = { new TextBlock { Text = "Cop", VerticalAlignment = VerticalAlignment.Center }, _suffix }
        };
        _suffix.Children.AddRange([_readyText, _copiedText]);
        _content.Children.AddRange([icons, words]);
        _content.Bind(StackPanel.SpacingProperty, new DynamicResourceExtension(SharedTokenKind.SpacingXS));
        AutomationProperties.SetLiveSetting(_content, AutomationLiveSetting.Polite);
        split.Content = _content;
        split.HorizontalAlignment = HorizontalAlignment.Right;
        Stage = new Grid { HorizontalAlignment = HorizontalAlignment.Center, UseLayoutRounding = false, Children = { split } };
        Stage.SizeChanged += (_, args) =>
        {
            if (args.NewSize.Width > Stage.MinWidth)
            {
                Stage.MinWidth = args.NewSize.Width;
            }
        };
        _content.AttachedToVisualTree += (_, _) => Settle();
        _content.DetachedFromVisualTree += (_, _) => Settle();
        _content.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => Settle());
        Settle();
        AutomationProperties.SetName(split, "Copy page");
        AutomationProperties.SetName(_content, "Copy page");
    }

    internal Grid Stage { get; }

    internal void UseMenu(MenuFlyout menu)
    {
        menu.Opened += (_, _) =>
        {
            var mode = ArcMotion.ResolveMode(_split, _split.IsMotionEnabled);
            var items = menu.Items.OfType<MenuItem>().ToArray();
            if (mode == ArcMotionMode.Standard)
            {
                for (var index = 0; index < items.Length; index++)
                {
                    var item = items[index];
                    var offset = new TranslateTransform();
                    item.RenderTransform = offset;
                    var delay = ArcMotionPresets.SplitButtonMenuStagger * Math.Min(index, 4);
                    Tween(item, Visual.OpacityProperty, 0, 1, ArcMotionPresets.Standard,
                        ArcMotionPresets.CreateEnterEasing(), delay);
                    Tween(offset, TranslateTransform.YProperty, ArcMotionPresets.SplitButtonMenuItemOffset, 0, ArcMotionPresets.Standard,
                        ArcMotionPresets.CreateEnterEasing(), delay);
                }
            }
        };
        menu.Closed += (_, _) =>
        {
            foreach (var item in menu.Items.OfType<MenuItem>())
            {
                item.Transitions = null;
                item.SetCurrentValue(Visual.OpacityProperty, 1);
                item.RenderTransform = null;
            }
        };
    }

    internal void ShowReceipt(bool copied)
    {
        if (_copied == copied)
        {
            return;
        }

        _finish?.Dispose();
        _finish = null;
        _copied = copied;
        var name = copied ? "Copied" : "Copy page";
        AutomationProperties.SetName(_split, name);
        AutomationProperties.SetName(_content, name);

        var mode = ArcMotion.ResolveMode(_split, _split.IsMotionEnabled);
        if (mode == ArcMotionMode.Off || !_content.IsAttachedToVisualTree())
        {
            Settle();
            return;
        }

        var incoming = copied ? _copiedText : _readyText;
        var outgoing = copied ? _readyText : _copiedText;
        var enterIcon = copied ? _copiedIcon : _readyIcon;
        var exitIcon = copied ? _readyIcon : _copiedIcon;
        var startWidth = _suffix.Bounds.Width;
        MeasureSuffix();
        var width = incoming.DesiredSize.Width;
        var spatial = mode == ArcMotionMode.Standard;
        var fade = spatial ? ArcMotionPresets.Fast : ArcMotionPresets.Instant;
        var enter = ArcMotionPresets.CreateEnterEasing();
        var exit = ArcMotionPresets.CreateStandardEasing();

        _iconBlend = new IconBlend(enterIcon, exitIcon, fade, spatial, enter, exit);
        _iconStarted = null;
        RequestIconFrame();
        for (var index = 0; index < incoming.Children.Count; index++)
        {
            var glyph = incoming.Children[index];
            var delay = spatial ? TimeSpan.FromMilliseconds(Math.Min(ArcMotionPresets.SplitButtonGlyphMaxDelay.TotalMilliseconds,
                (index + 3) * ArcMotionPresets.SplitButtonGlyphStagger.TotalMilliseconds)) : TimeSpan.Zero;
            AnimateGlyph(glyph, true, spatial, spatial ? ArcMotionPresets.Standard : fade, enter, delay);
        }
        foreach (var glyph in outgoing.Children)
        {
            AnimateGlyph(glyph, false, spatial, fade, exit, TimeSpan.Zero);
        }

        Tween(_suffix, Layoutable.WidthProperty, startWidth, width,
            spatial ? ArcMotionPresets.MorphVisualDuration : TimeSpan.Zero, ArcMotionPresets.CssSpring);
        _finish = DispatcherTimer.RunOnce(SettleLabel, spatial ? ArcMotionPresets.MorphVisualDuration : fade);
    }

    private void Settle()
    {
        _iconBlend = null;
        SettleLabel();
        ResetGlyph(_readyIcon, !_copied);
        ResetGlyph(_copiedIcon, _copied);
    }

    private void SettleLabel()
    {
        _finish?.Dispose();
        _finish = null;
        _suffix.Transitions = null;
        MeasureSuffix();
        _suffix.Width = (_copied ? _copiedText : _readyText).DesiredSize.Width;
        foreach (var glyph in _readyText.Children)
            ResetGlyph(glyph, !_copied);
        foreach (var glyph in _copiedText.Children)
            ResetGlyph(glyph, _copied);
    }

    private void MeasureSuffix()
    {
        _readyText.Measure(Unbounded);
        _copiedText.Measure(Unbounded);
        _suffix.Height = Math.Max(_readyText.DesiredSize.Height, _copiedText.DesiredSize.Height);
    }

    private IconPresenter Icon(Avalonia.Controls.PathIcon icon, string name)
    {
        var presenter = new IconPresenter { Name = name, Icon = icon, IsHitTestVisible = false };
        presenter.Bind(Layoutable.WidthProperty, new DynamicResourceExtension(SharedTokenKind.IconSize));
        presenter.Bind(Layoutable.HeightProperty, new DynamicResourceExtension(SharedTokenKind.IconSize));
        presenter.Bind(IconPresenter.IconBrushProperty, _content.GetObservable(TextBlock.ForegroundProperty));
        AutomationProperties.SetAccessibilityView(presenter, AccessibilityView.Raw);
        return presenter;
    }

    private static StackPanel Glyphs(string text)
    {
        var result = new StackPanel { Orientation = Orientation.Horizontal, IsHitTestVisible = false };
        var elements = StringInfo.GetTextElementEnumerator(text);
        while (elements.MoveNext())
        {
            var glyph = new TextBlock { Text = elements.GetTextElement() };
            AutomationProperties.SetAccessibilityView(glyph, AccessibilityView.Raw);
            result.Children.Add(glyph);
        }
        return result;
    }

    private static void AnimateGlyph(Control glyph, bool entering, bool spatial, TimeSpan duration, Easing easing, TimeSpan delay)
    {
        var fromOpacity = glyph.Opacity;
        if (spatial)
        {
            var offset = glyph.RenderTransform as TranslateTransform ?? new TranslateTransform();
            var from = entering && fromOpacity == 0 ? ArcMotionPresets.SplitButtonGlyphEnterOffset : offset.Y;
            glyph.RenderTransform = offset;
            Tween(offset, TranslateTransform.YProperty, from, entering ? 0 : ArcMotionPresets.SplitButtonGlyphExitOffset,
                duration, easing, delay);
        }
        Tween(glyph, Visual.OpacityProperty, fromOpacity, entering ? 1 : 0, duration, easing, delay);
    }

    private void RequestIconFrame()
    {
        if (!_iconFrameQueued && TopLevel.GetTopLevel(_split) is { } host)
        {
            _iconFrameQueued = true;
            host.RequestAnimationFrame(_iconFrame ??= AdvanceIcons);
        }
    }

    private void AdvanceIcons(TimeSpan timestamp)
    {
        _iconFrameQueued = false;
        if (_iconBlend is not { } blend)
        {
            return;
        }

        _iconStarted ??= timestamp;
        if (blend.Render(timestamp - _iconStarted.Value))
        {
            RequestIconFrame();
        }
        else
        {
            _iconBlend = null;
        }
    }

    private sealed class IconBlend
    {
        private readonly IconFrame _entering;
        private readonly IconFrame _leaving;
        private readonly TimeSpan _duration;

        internal IconBlend(IconPresenter incoming, IconPresenter outgoing, TimeSpan fade, bool spatial,
            Easing enter, Easing exit)
        {
            _entering = new IconFrame(incoming, true, fade, spatial, enter);
            _leaving = new IconFrame(outgoing, false, fade, spatial, exit);
            _duration = spatial ? ArcMotionPresets.SnappyVisualDuration : fade;
        }

        internal bool Render(TimeSpan elapsed)
        {
            if (elapsed >= _duration)
            {
                ResetGlyph(_leaving.Icon, false);
                ResetGlyph(_entering.Icon, true);
                return false;
            }

            // Advance both icons from the same render timestamp, including during menu opening.
            _leaving.Render(elapsed);
            _entering.Render(elapsed);
            return true;
        }
    }

    private sealed class IconFrame
    {
        private readonly bool _entering;
        private readonly TimeSpan _fade;
        private readonly Easing _easing;
        private readonly double _startOpacity;
        private readonly ScaleTransform? _scale;
        private readonly BlurEffect? _blur;
        private readonly double _startScale;
        private readonly double _startBlur;

        internal IconFrame(IconPresenter icon, bool entering, TimeSpan fade, bool spatial, Easing easing)
        {
            Icon = icon;
            _entering = entering;
            _fade = fade;
            _easing = easing;
            _startOpacity = icon.Opacity;
            if (spatial)
            {
                _scale = icon.RenderTransform as ScaleTransform ?? new ScaleTransform();
                _blur = icon.Effect as BlurEffect ?? new BlurEffect { Radius = 0 };
                var hidden = entering && _startOpacity == 0;
                _startScale = hidden ? ArcMotionPresets.SplitButtonIconHiddenScale : _scale.ScaleX;
                _startBlur = hidden ? ArcMotionPresets.SplitButtonIconBlurRadius : _blur.Radius;
                icon.RenderTransform = _scale;
                icon.Effect = _blur;
            }
        }

        internal IconPresenter Icon { get; }

        internal void Render(TimeSpan elapsed)
        {
            var progress = _easing.Ease(Math.Clamp(elapsed / _fade, 0, 1));
            var opacity = _startOpacity + ((_entering ? 1 : 0) - _startOpacity) * progress;
            Icon.SetCurrentValue(Visual.OpacityProperty, opacity);
            if (_scale is not null && _blur is not null)
            {
                var scaleProgress = _entering
                    ? ArcMotionPresets.CssSpring.Ease(Math.Clamp(elapsed / ArcMotionPresets.SnappyVisualDuration, 0, 1))
                    : progress;
                var target = _entering ? 1 : ArcMotionPresets.SplitButtonIconHiddenScale;
                _scale.ScaleX = _scale.ScaleY = _startScale + (target - _startScale) * scaleProgress;
                var blur = _entering ? 0 : ArcMotionPresets.SplitButtonIconBlurRadius;
                _blur.Radius = _startBlur + (blur - _startBlur) * progress;
            }
        }
    }

    private static void ResetGlyph(Control glyph, bool visible)
    {
        glyph.Transitions = null;
        glyph.SetCurrentValue(Visual.OpacityProperty, visible ? 1 : 0);
        glyph.RenderTransform = null;
        glyph.Effect = null;
    }

    private static void Tween(Animatable target, StyledProperty<double> property,
        double from, double to, TimeSpan duration, Easing easing, TimeSpan delay = default)
    {
        target.Transitions = null;
        if (duration > TimeSpan.Zero && !MathUtils.AreClose(from, to))
        {
            target.SetValue(property, from);
            target.Transitions = [new DoubleTransition { Property = property, Duration = duration, Delay = delay, Easing = easing }];
        }
        target.SetValue(property, to);
    }
}
