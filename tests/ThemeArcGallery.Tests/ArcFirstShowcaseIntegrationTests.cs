using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Tests;

public sealed class ArcFirstShowcaseIntegrationTests
{
    [AvaloniaFact]
    public void AnOrdinaryAppCanOverrideAndRestoreTheArcButtonTheme()
    {
        var save = new Button { Content = "Save the current draft" };
        var neighbor = new Button { Content = "Cancel" };
        var controls = new StackPanel { Orientation = Orientation.Horizontal, Children = { save, neighbor } };
        save.Styles.Add(new Style(selector => selector.OfType<Button>())
        {
            Children = { new ButtonContentStyle { Setters = { new Setter(Visual.OpacityProperty, 0.8d) } } }
        });
        using var host = new ArcTestWindow(controls, 1, new AtomUI.Desktop.Controls.Window());
        AssertArcTemplate();

        save.Theme = new ControlTheme(typeof(Button))
        {
            Setters =
            {
                new Setter(TemplatedControl.TemplateProperty, new FuncControlTemplate<Button>((_, _) =>
                    new Border { Name = "ApplicationButtonTemplate", Width = 130, Height = 44 }))
            }
        };
        host.FlushLayout();
        Assert.Contains(save.GetVisualDescendants().OfType<Border>(), part => part.Name == "ApplicationButtonTemplate");
        Assert.DoesNotContain(save.GetVisualDescendants().OfType<Panel>(), part => part.Name == "ArcButtonRoot");

        save.ClearValue(StyledElement.ThemeProperty);
        host.FlushLayout();
        AssertArcTemplate();
        var before = save.Bounds.Width;
        ArcMotion.SetMode(controls, ArcMotionMode.Reduced);
        save.IsLoading = true;
        save.Content = "Saved";
        host.FlushLayout();
        Assert.Equal(before, save.Bounds.Width);
        save.IsLoading = false;
        host.FlushLayout();
        Assert.True(save.Bounds.Width < before);
        Assert.Equal(save.Bounds.Width, host.Sample(neighbor).Bounds.X);

        void AssertArcTemplate()
        {
            Assert.Contains(save.GetVisualDescendants().OfType<Panel>(), part => part.Name == "ArcButtonRoot");
            var part = Assert.Single(save.GetVisualDescendants().OfType<ContentPresenter>(),
                presenter => presenter.Classes.Contains("semantic-content"));
            Assert.Equal(0.8d, part.Opacity);
        }
    }
}
