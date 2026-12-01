using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Automation;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Form = AtomUI.Desktop.Controls.Form;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcAccountShowcaseTests
{
    [AvaloniaFact]
    public void SignupFocusesTheFirstInvalidFieldAndOnlyCompletesAfterConsent()
    {
        using var scene = new GalleryScenario("signup-form");
        var form = Assert.Single(scene.Controls<Form>());
        var name = Field(scene, "Name");
        var email = Field(scene, "Email address");
        var password = Field(scene, "Password");
        var terms = Assert.Single(scene.Controls<CheckBox>());
        var create = Command(scene, "Create demo account");
        scene.Click(create);
        Assert.True(name.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter your name"));
        Enter(scene, name, "Ada Sun");
        Enter(scene, email, "invalid");
        Enter(scene, password, "weak");
        scene.Click(create);
        Assert.True(email.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter a valid email address"));

        Enter(scene, email, "ada@example.com");
        scene.Click(create);
        Assert.True(password.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Meet all four password rules"));
        Enter(scene, password, "ArcReview42!");
        Assert.True(scene.Shows("Strong password"));
        scene.Click(create);
        Assert.True(terms.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Accept the demo terms to continue"));
        scene.Click(terms);
        scene.Click(create);
        Assert.True(scene.Shows("Demo account created"));
        Assert.True(scene.Shows("Ada Sun"));
        Assert.True(scene.Shows("ada@example.com"));
        Assert.True(string.IsNullOrEmpty(password.Text));
        var repeat = Command(scene, "Create another account");
        Assert.True(repeat.IsFocused);
        scene.Click(repeat);
        Assert.Same(form, Assert.Single(scene.Controls<Form>()));
        Assert.True(name.IsKeyboardFocusWithin);
        Assert.True(string.IsNullOrEmpty(name.Text));
    }

    [AvaloniaFact]
    public void SignInCanCancelAndRetryTheCodeAndReopenTheSameAddress()
    {
        using var scene = new GalleryScenario("sign-in");
        var email = Field(scene, "Email address");
        Enter(scene, email, "editor@example.com");
        scene.Click(Command(scene, "Continue with email"));
        var code = Assert.Single(scene.Controls<OtpLineEdit>());
        Assert.True(code.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Code for editor@example.com"));
        scene.Type("111111");
        scene.Click(Command(scene, "Enter workspace"));
        Assert.Equal(InputControlStatus.Error, code.Status);
        Assert.True(code.IsKeyboardFocusWithin);
        scene.Click(Command(scene, "Request another code"));
        Assert.True(string.IsNullOrEmpty(code.Text));
        Assert.True(scene.Shows("A new demo code is ready"));

        scene.Click(Command(scene, "Use a different email"));
        Assert.True(email.IsKeyboardFocusWithin);
        Assert.Equal("editor@example.com", email.Text);
        scene.Press(PhysicalKey.Enter);
        Assert.Same(code, Assert.Single(scene.Controls<OtpLineEdit>()));
        scene.Type("682419");
        scene.Press(PhysicalKey.Enter);
        Assert.True(scene.Shows("Demo workspace open"));
        Assert.True(scene.Shows("editor@example.com"));
        Assert.True(scene.Shows("Demo code accepted"));
        var signOut = Command(scene, "Sign out of demo");
        Assert.True(signOut.IsFocused);
        scene.Click(signOut);
        Assert.True(email.IsKeyboardFocusWithin);
    }

    [AvaloniaFact]
    public async Task CenteredLoginCanFallBackAndCancelsAStalePasskeyAttempt()
    {
        using var scene = new GalleryScenario("login-centered");
        var passkey = Command(scene, "Try demo passkey");
        var fallback = Command(scene, "Use email instead");
        scene.Click(passkey);
        Assert.True(scene.Shows("Checking demo passkey…"));
        await scene.Until(() => fallback.IsFocused && scene.Shows("Demo passkey unavailable. Continue with email."));
        scene.Click(fallback);
        var email = Field(scene, "Email address");
        Assert.True(email.IsKeyboardFocusWithin);
        Enter(scene, email, "reviewer@example.com");
        scene.Click(Command(scene, "Continue with email"));
        scene.Type("682419");
        scene.Click(Command(scene, "Enter workspace"));
        Assert.True(scene.Shows("Demo code accepted"));

        scene.Click(Command(scene, "Sign out of demo"));
        var unavailable = Assert.Single(scene.Controls<ToggleSwitch>());
        scene.Click(unavailable);
        Assert.False(unavailable.IsChecked);
        scene.Click(passkey);
        scene.Click(fallback);
        await Task.Delay(540, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.True(email.IsKeyboardFocusWithin);
        Assert.False(scene.Shows("Demo passkey accepted"));

        scene.Click(Command(scene, "Back to sign-in methods"));
        scene.Click(passkey);
        await scene.Until(() => scene.Shows("Demo passkey accepted") && scene.Shows("Demo workspace open"));
        Assert.True(scene.Shows("reviewer@example.com"));
        Assert.True(Command(scene, "Sign out of demo").IsFocused);
    }

    private static Button Command(GalleryScenario scene, string text) =>
        Assert.Single(scene.Controls<Button>(), button => Equals(button.Content, text) && button.IsEffectivelyVisible);

    private static LineEdit Field(GalleryScenario scene, string accessibleName) =>
        Assert.Single(scene.Controls<LineEdit>(), field => AutomationProperties.GetName(field) == accessibleName && field.IsEffectivelyVisible);

    private static void Enter(GalleryScenario scene, LineEdit field, string value)
    {
        scene.Click(field);
        field.SelectAll();
        scene.Type(value);
    }
}
