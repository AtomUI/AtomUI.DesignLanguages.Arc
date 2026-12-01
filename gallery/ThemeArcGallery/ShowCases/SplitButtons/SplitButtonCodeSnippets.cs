using System.Xml.Linq;
using AtomUI.Toolkits.GalleryBase.SourceCode;

namespace ThemeArcGallery.ShowCases.SplitButtons;

internal sealed class SplitButtonCodeSnippets : IShowCaseCodeSnippetProvider
{
    private static readonly Lazy<XDocument> Showcase = new(() => XDocument.Parse(Read("SplitButton.Showcase.axaml")));
    private static readonly Lazy<string> Examples = new(() => Read("SplitButton.Examples.cs"));

    public bool TryGetSnippetGroup(ShowCaseCodeSnippetKey key, out ShowCaseCodeSnippetGroup group)
    {
        group = null!;
        if (key.ViewTypeName != typeof(SplitButtonShowcase).FullName || key.PanelKey != "Examples" ||
            key.SourceKey is not { } source)
        {
            return false;
        }

        var page = Showcase.Value.Root!;
        var card = page.Descendants().FirstOrDefault(element =>
            element.Name.LocalName == "ShowCaseItem" && element.Attribute("SourceKey")?.Value == source);
        if (card is null)
        {
            return false;
        }

        var title = (string)card.Attribute("Title")!;
        var markup = source switch
        {
            "basic" => """
                <atom:SplitButton Content="Save draft" Click="SaveDraft">
                    <atom:SplitButton.Flyout>
                        <atom:MenuFlyout>
                            <atom:MenuItem Header="Save a copy" Click="SaveCopy"
                                           Icon="{antd:AntDesignIconProvider Kind=CopyOutlined}" />
                            <atom:MenuItem Header="Export draft" Click="ExportDraft"
                                           Icon="{antd:AntDesignIconProvider Kind=ExportOutlined}" />
                        </atom:MenuFlyout>
                    </atom:SplitButton.Flyout>
                </atom:SplitButton>
                """,
            "arc" => """
                <atom:SplitButton x:Name="CopyButton"
                                  Content="Copy page" IsPrimaryButtonType="True"
                                  OpenIndicator="{antd:AntDesignIconProvider Kind=DownOutlined}">
                    <atom:SplitButton.Flyout>
                        <atom:MenuFlyout>
                            <atom:MenuItem Header="Copy title" />
                            <atom:MenuItem Header="Copy selection" IsEnabled="False" />
                            <atom:MenuSeparator />
                            <atom:MenuItem Header="Clear copy status" IsDanger="True" />
                        </atom:MenuFlyout>
                    </atom:SplitButton.Flyout>
                </atom:SplitButton>
                """,
            "sizes" => """
                <atom:SplitButton SizeType="Small" Content="Small" />
                <atom:SplitButton SizeType="Middle" Content="Middle" />
                <atom:SplitButton SizeType="Large" Content="Large" />
                <atom:SplitButton SizeType="Custom" Content="Custom"
                                  Height="{atom:SharedTokenResource ControlHeightLG}"
                                  Padding="{atom:SharedTokenResource PaddingXS}"
                                  FontSize="{atom:SharedTokenResource FontSizeLG}" />
                """,
            "states" => """
                <atom:SplitButton Content="Discard draft" IsDanger="True" />
                <atom:SplitButton Content="Discard copy" IsDanger="True" IsPrimaryButtonType="True" />
                <atom:SplitButton Content="Unavailable" IsEnabled="False" />
                """,
            "commands" => """
                <atom:SplitButton Content="Run command"
                                  Command="{Binding RunCommand}" CommandParameter="Draft"
                                  HotKey="F7" Click="OnCommandClick" />
                """,
            "flyout" => """
                <atom:SplitButton Content="Preview flyout" TriggerType="Hover"
                                  MouseEnterDelay="200" MouseLeaveDelay="200" Placement="Bottom"
                                  IsArrowVisible="True" IsPointAtCenter="True" ShouldUseOverlayPopup="True">
                    <atom:SplitButton.Flyout>
                        <atom:MenuFlyout>
                            <atom:MenuItem Header="Save a copy" />
                        </atom:MenuFlyout>
                    </atom:SplitButton.Flyout>
                </atom:SplitButton>
                """,
            "motion" => """
                <atom:SplitButton Content="Preview motion" IsMotionEnabled="True"
                                  IsInteractionEffectEnabled="True" CloseMotion="{x:Null}" />
                """,
            _ => new XElement(page.Name, page.Attributes().Where(attribute => attribute.IsNamespaceDeclaration),
                    card.Elements()).ToString()
        };

        var snippets = new List<ShowCaseCodeSnippet> { Make("AXAML", "xml", markup) };
        if (source == "basic")
        {
            snippets.Add(Make("C#", "csharp", Read("SplitButton.BasicExamples.cs")));
        }
        else if (source is "arc" or "sizes" or "states" or "commands" or "flyout" or "motion")
        {
            snippets.Add(Make("C#", "csharp", SelectExample(source)));
            if (source == "arc")
            {
                snippets.Add(Make("Arc motion", "csharp", Read("SplitButton.ArcPreview.cs")));
            }
        }
        else
        {
            snippets.Add(Make("C#", "csharp", source == "content"
                ? """
                    var split = new SplitButton
                    {
                        Content = "Export",
                        IsPrimaryButtonType = true,
                        Icon = new ExportOutlined(),
                        OpenIndicator = new DownOutlined()
                    };
                    """
                : """
                    var secondary = new SplitButtonSecondaryStyle();
                    secondary.Setters.Add(new Setter(Button.ForegroundProperty,
                        new DynamicResourceExtension(SharedTokenKind.ColorLink)));
                    split.Styles.Add(new Style(selector => selector.OfType<SplitButton>())
                    {
                        Children = { secondary }
                    });
                    """));
        }

        group = new ShowCaseCodeSnippetGroup(title, snippets);
        return true;
    }

    private static ShowCaseCodeSnippet Make(string title, string language, string contents) =>
        new(title, language, contents, null, 0, 0);

    private static string SelectExample(string name)
    {
        var file = Examples.Value;
        var firstRegion = file.IndexOf("    #region", StringComparison.Ordinal);
        var start = file.IndexOf($"    #region {name}", StringComparison.Ordinal);
        var end = file.IndexOf("    #endregion", start, StringComparison.Ordinal);
        var helpers = file.IndexOf("    private static SplitButton ExampleButton", end, StringComparison.Ordinal);
        return file[..firstRegion] + file[start..end] + "    #endregion\n\n" + file[helpers..];
    }

    private static string Read(string name)
    {
        using var stream = typeof(SplitButtonCodeSnippets).Assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
