using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AtomUI.Controls.Commons;
using AtomUI.Controls;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckableTag = AtomUI.Desktop.Controls.CheckableTag;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using OptionButton = AtomUI.Desktop.Controls.OptionButton;
using OptionButtonGroup = AtomUI.Desktop.Controls.OptionButtonGroup;
using RadioButton = AtomUI.Desktop.Controls.RadioButton;
using RadioButtonGroup = AtomUI.Desktop.Controls.RadioButtonGroup;
using Rate = AtomUI.Desktop.Controls.Rate;
using Segmented = AtomUI.Desktop.Controls.Segmented;
using SegmentedItem = AtomUI.Desktop.Controls.SegmentedItem;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcSelectionStateTests
{
    [AvaloniaFact]
    public void CheckBoxUsesPointerAndSpaceAndLeavesTheDisabledOptionChecked()
    {
        using var scene = new GalleryScenario("checkbox");
        var active = Assert.Single(scene.Controls<CheckBox>(), option => option.IsEnabled);
        var locked = Assert.Single(scene.Controls<CheckBox>(), option => !option.IsEnabled);
        scene.Click(active);
        Assert.True(active.IsChecked);
        Assert.True(active.IsFocused);
        Assert.True(scene.Shows("Archived drafts included"));
        scene.Press(PhysicalKey.Space);
        Assert.False(active.IsChecked);
        scene.Click(locked);
        Assert.True(locked.IsChecked);
        Assert.False(active.IsChecked);
    }

    [AvaloniaFact]
    public async Task SwitchHasTheArcGeometryAndChangesOnceForCodeAndOnceForRelease()
    {
        using var scene = new GalleryScenario("switch");
        var toggle = Assert.Single(scene.Controls<ToggleSwitch>());
        var track = Assert.Single(toggle.GetVisualDescendants().OfType<Control>(), element => element.Name == "PART_Track");
        var knob = Assert.Single(toggle.GetVisualDescendants().OfType<SwitchKnob>());
        Assert.Equal(new Size(42, 24), track.Bounds.Size);
        Assert.Equal(18, knob.Bounds.Width, 1);
        var start = knob.TranslatePoint(default, toggle)!.Value.X;
        var changes = 0;
        toggle.PropertyChanged += (_, change) =>
        {
            if (change.Property == ToggleSwitch.IsCheckedProperty)
            {
                changes++;
            }
        };
        scene.Click(Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, "Toggle from code")));
        Assert.True(toggle.IsChecked);
        Assert.Equal(1, changes);
        await scene.Until(() => knob.TranslatePoint(default, toggle)!.Value.X >= start + 17);
        var point = scene.Center(toggle);
        scene.Window.MouseDown(point, MouseButton.Left);
        await scene.Until(() => knob.KnobWidthExtension > .5);
        Assert.Equal(1, changes);
        scene.Window.MouseUp(point, MouseButton.Left);
        scene.Flush();
        Assert.False(toggle.IsChecked);
        Assert.Equal(2, changes);
        await scene.Until(() => Math.Abs(knob.TranslatePoint(default, toggle)!.Value.X - start) < 1);
        await scene.Until(() => knob.KnobWidthExtension < .1);
        Assert.Equal(18, knob.Bounds.Width, 1);
    }

    [AvaloniaFact]
    public void RadioGroupMovesThroughExactlyOneCheckedOption()
    {
        using var scene = new GalleryScenario("radio-group");
        var group = Assert.Single(scene.Controls<RadioButtonGroup>());
        var choices = scene.Controls<RadioButton>().ToArray();
        Assert.True(choices[0].Focus(NavigationMethod.Tab));
        scene.Press(PhysicalKey.ArrowDown);
        Assert.Same(choices[1], group.CheckedItem);
        Assert.True(choices[1].IsFocused);
        Assert.Same(choices[1], Assert.Single(choices, choice => choice.IsChecked == true));
        scene.Press(PhysicalKey.ArrowDown);
        Assert.Same(choices[2], group.CheckedItem);
        Assert.Single(choices, choice => choice.IsChecked == true);
    }

    [AvaloniaFact]
    public async Task SegmentedIndicatorFollowsTheSelectedItemAfterPointerAndKeyboard()
    {
        using var scene = new GalleryScenario("segmented-control");
        var group = Assert.Single(scene.Controls<Segmented>());
        var items = group.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
        var indicator = Assert.Single(group.GetVisualDescendants().OfType<SegmentedThumb>());
        Assert.Equal(3, items.Length);
        scene.Click(items[1]);
        await scene.Until(() => group.SelectedIndex == 1 && CenterAligned(items[1]));
        scene.Press(PhysicalKey.ArrowRight);
        await scene.Until(() => group.SelectedIndex == 2 && CenterAligned(items[2]));
        Assert.True(scene.Shows("Monthly summary"));

        bool CenterAligned(Control item) =>
            Math.Abs(scene.Center(item).X - indicator.TranslatePoint(indicator.ThumbBounds.Center, scene.Window)!.Value.X) <= 1.5;
    }

    [AvaloniaFact]
    public async Task RatingHoverLeavesTheCommittedValueAndKeysCanUpdateIt()
    {
        using var scene = new GalleryScenario("rating");
        var rating = Assert.Single(scene.Controls<Rate>());
        var stars = rating.GetVisualDescendants().OfType<Control>().Where(item => item.GetType().Name == "RateItem").ToArray();
        Assert.Equal(5, stars.Length);
        scene.Window.MouseMove(scene.Center(stars[4]));
        scene.Flush();
        Assert.True(stars[4].IsPointerOver);
        Assert.Equal(3, rating.Value);
        scene.Click(stars[4]);
        await scene.Until(() => rating.Value == 5);
        scene.Window.MouseMove(new Point(350, 54));
        scene.Flush();
        Assert.Equal(5, rating.Value);
        Assert.True(rating.Focus());
        scene.Press(PhysicalKey.ArrowLeft);
        await scene.Until(() => rating.Value == 4 && scene.Shows("4 of 5 stars"));
    }

    [AvaloniaFact]
    public void RadioCardsKeepPriceAndDescriptionWhileTheSelectedRingMoves()
    {
        using var scene = new GalleryScenario("radio-cards");
        var choices = scene.Controls<RadioButton>().ToArray();
        Assert.True(scene.Shows("$12"));
        Assert.True(scene.Shows("Shared review and activity history."));
        var selected = Assert.IsType<Border>(choices[0].Content);
        var neutral = Assert.IsType<Border>(choices[1].Content);
        var before = neutral.BorderBrush;
        Assert.NotEqual(before, selected.BorderBrush);
        scene.Click(neutral);
        Assert.True(choices[1].IsChecked);
        Assert.True(choices[1].IsKeyboardFocusWithin);
        Assert.NotEqual(before, neutral.BorderBrush);
        Assert.False(choices[0].IsChecked);
    }

    [AvaloniaFact]
    public void ToggleGroupCombinesIndependentValuesWithoutLosingItsSingleSelection()
    {
        using var scene = new GalleryScenario("toggle-group");
        var group = Assert.Single(scene.Controls<OptionButtonGroup>());
        var choices = group.GetVisualDescendants().OfType<OptionButton>().ToArray();
        scene.Click(choices[1]);
        Assert.Equal(1, group.SelectedIndex);
        var toggles = scene.Controls<CheckableTag>().ToArray();
        Assert.True(toggles[0].Focus());
        scene.Press(PhysicalKey.Space);
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(toggles[1].IsFocused);
        scene.Press(PhysicalKey.Space);
        Assert.True(toggles[0].IsChecked);
        Assert.True(toggles[1].IsChecked);
        Assert.Equal(1, group.SelectedIndex);
        Assert.True(scene.Shows("Center aligned · Bold, Italic"));
    }
}
