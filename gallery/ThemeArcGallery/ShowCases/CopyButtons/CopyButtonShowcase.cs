using AtomUI;
using AtomUI.Controls.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace ThemeArcGallery.ShowCases.CopyButtons;

internal static class CopyButtonShowcase
{
    internal static Control Create(GalleryPreviewContext _)
    {
        var capsule = new Border
        {
            Name = "ShareLinkField",
            MinHeight = 40,
            CornerRadius = new CornerRadius(9999),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(16, 3, 3, 3)
        };
        capsule.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        capsule.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        var copyLink = new CopyButton
        {
            Name = "CopyShareLink", Label = "Copy link", Value = "https://example.com/launch",
            CornerRadius = capsule.CornerRadius
        };
        var link = Text("example.com/launch", code: true);
        var linkRow = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 12 };
        Grid.SetColumn(copyLink, 1);
        linkRow.Children.Add(link);
        linkRow.Children.Add(copyLink);
        capsule.Child = linkRow;

        var invite = Text("Invite code");
        var code = Text("ARC-4821", code: true);
        var copyCode = new CopyButton
        {
            Name = "CopyInviteCode", Label = "Copy invite code", Value = "ARC-4821",
            IsIconOnly = true, Variant = CopyButtonVariant.Plain
        };
        var inviteRow = new Grid
        {
            Name = "InviteCodeRow",
            MinHeight = 32,
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"),
            ColumnSpacing = 12
        };
        Grid.SetColumn(code, 1);
        Grid.SetColumn(copyCode, 2);
        inviteRow.Children.Add(invite);
        inviteRow.Children.Add(code);
        inviteRow.Children.Add(copyCode);

        var preview = new Border
        {
            Name = "CopyButtonPreview",
            MinHeight = 520,
            CornerRadius = new CornerRadius(14),
            Child = new StackPanel
            {
                MaxWidth = 400,
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 20,
                Children =
                {
                    new StackPanel { Spacing = 8, Children = { Text("Share link"), capsule } },
                    inviteRow
                }
            }
        };
        preview.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillAlter));
        return preview;
    }

    private static TextBlock Text(string value, bool code = false)
    {
        var text = new TextBlock
        {
            Text = value,
            FontSize = 13,
            LetterSpacing = -0.13,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };
        if (code)
        {
            text.FontFamily = ArcTypography.Code;
        }
        text.Bind(TextBlock.ForegroundProperty,
            new DynamicResourceExtension(code ? SharedTokenKind.ColorText : SharedTokenKind.ColorTextSecondary));
        return text;
    }
}
