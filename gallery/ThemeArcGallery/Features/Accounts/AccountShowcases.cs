using System.Net.Mail;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using ThemeArcGallery.Features.Editing;
using ThemeArcGallery.Features.Workspace;
using Button = AtomUI.Desktop.Controls.Button;
using Card = AtomUI.Desktop.Controls.Card;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.Accounts;

internal static class AccountShowcases
{
    internal static Control Signup(GalleryPreviewContext _)
    {
        var name = Field("Name");
        var email = Field("Email address");
        var password = Field("Password");
        password.PasswordChar = '●';
        var terms = new CheckBox { Content = "I accept the demo terms" };
        var meter = new ProgressBar { Maximum = 4, Width = 280, IsProgressInfoVisible = false, IsMotionEnabled = false };
        var strength = Status();
        var nameField = FormField("Name", "name", name);
        var emailField = FormField("Email address", "email", email);
        var passwordField = FormField("Password", "password", password);
        var termsField = FormField("Terms", "terms", terms);
        var form = new Form { Width = 365, FormLayout = FormLayout.Vertical, IsShowColon = false };
        form.Items.Add(nameField);
        form.Items.Add(emailField);
        form.Items.Add(passwordField);
        form.Items.Add(new FormActionsItem { Content = Column(meter, strength) });
        form.Items.Add(termsField);
        var submit = Command("Create demo account", primary: true);
        var standby = Column(form, submit);
        var host = new ContentControl { Content = standby };
        name.TextChanged += (_, _) => Apply(nameField, null);
        email.TextChanged += (_, _) => Apply(emailField, null);
        password.TextChanged += (_, _) =>
        {
            Apply(passwordField, null);
            RefreshStrength();
        };
        terms.GetObservable(CheckBox.IsCheckedProperty).Subscribe(_ => Apply(termsField, null));
        RefreshStrength();
        submit.Click += (_, _) =>
        {
            var member = name.Text?.Trim() ?? string.Empty;
            var emailValue = email.Text?.Trim() ?? string.Empty;
            var passwordValue = password.Text ?? string.Empty;
            var checks = new (FormItem Field, Control Input, string? Message)[]
            {
                (nameField, name, member.Length == 0 ? "Enter your name" : null),
                (emailField, email, ValidEmail(emailValue) ? null : "Enter a valid email address"),
                (passwordField, password, EditingShowcases.PasswordRequirements(passwordValue).All(rule => rule.Passed)
                    ? null : "Meet all four password rules"),
                (termsField, terms, terms.IsChecked == true ? null : "Accept the demo terms to continue")
            };
            foreach (var (field, _, message) in checks)
            {
                Apply(field, message);
            }
            var first = checks.FirstOrDefault(check => check.Message is not null);
            if (first.Message is not null)
            {
                first.Input.Focus();
                return;
            }

            password.Clear();
            var back = Command("Create another account");
            back.Click += (_, _) =>
            {
                name.Clear();
                email.Clear();
                terms.IsChecked = false;
                Show(host, standby, name);
            };
            Show(host, AccountCard("Demo account created", member, emailValue, back), back);
        };
        return host;

        void RefreshStrength()
        {
            var rules = EditingShowcases.PasswordRequirements(password.Text ?? string.Empty);
            var count = rules.Count(rule => rule.Passed);
            meter.Value = count;
            strength.Text = count == 4 ? "Strong password"
                : $"Password requirements · {count} of 4 met";
        }
    }

    internal static Control SignIn(GalleryPreviewContext context) => SignInFlow(context, centered: false);

    internal static Control Centered(GalleryPreviewContext context) => SignInFlow(context, centered: true);

    private static Control SignInFlow(GalleryPreviewContext context, bool centered)
    {
        var host = new ContentControl();
        var report = Status();
        var email = Field("Email address");
        email.Width = 328;
        var send = Command("Continue with email", primary: true);
        var returnToMethods = Command("Back to sign-in methods");
        var emailStage = Column(new TextBlock { Text = "Email address" }, email, send);
        if (centered)
        {
            emailStage.Children.Add(returnToMethods);
        }
        var code = WorkspaceShowcases.CreateOtp(context);
        var verify = Command("Enter workspace", primary: true);
        var resend = Command("Request another code");
        var cancel = Command("Use a different email");
        var sentTo = new TextBlock();
        var codeStage = Column(sentTo, new TextBlock { Text = $"Demo code {WorkspaceShowcases.DemoCode}" },
            code, Row(verify, resend), cancel);
        var useEmail = Command("Use email instead");
        var passkey = Command("Try demo passkey", primary: true);
        var simulateError = new ToggleSwitch { IsChecked = true };
        AutomationProperties.SetName(simulateError, "Simulate an unavailable passkey");
        var methods = Column(new TextBlock { Text = "Choose a sign-in method" }, passkey,
            Row(simulateError, new TextBlock { Text = "Simulate unavailable passkey", VerticalAlignment = VerticalAlignment.Center }),
            useEmail);
        CancellationTokenSource? activePasskey = null;
        var address = string.Empty;
        host.Content = centered ? methods : emailStage;
        email.TextChanged += (_, _) => email.ClearValue(LineEdit.StatusProperty);
        send.Click += (_, _) => Send();
        email.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Enter)
            {
                Send();
                args.Handled = true;
            }
        };
        returnToMethods.Click += (_, _) =>
        {
            report.Text = null;
            Show(host, methods, passkey);
        };
        useEmail.Click += (_, _) =>
        {
            activePasskey?.Cancel();
            report.Text = null;
            Show(host, emailStage, email);
        };
        code.GetObservable(OtpLineEdit.TextProperty).Subscribe(value =>
        {
            verify.IsEnabled = value?.Length == code.Length;
            code.ClearValue(OtpLineEdit.StatusProperty);
        });
        verify.Click += (_, _) => Verify();
        code.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key == Key.Enter && verify.IsEnabled)
            {
                Verify();
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        resend.Click += (_, _) =>
        {
            code.Clear();
            report.Text = "A new demo code is ready";
            code.Focus();
        };
        cancel.Click += (_, _) =>
        {
            code.Clear();
            report.Text = null;
            Show(host, emailStage, email);
        };
        passkey.Click += async (_, _) =>
        {
            using var request = CancellationTokenSource.CreateLinkedTokenSource(context.Cancellation);
            activePasskey = request;
            var unavailable = simulateError.IsChecked == true;
            passkey.IsEnabled = false;
            try
            {
                report.Text = "Checking demo passkey…";
                await Task.Delay(380, request.Token);
                if (unavailable)
                {
                    report.Text = "Demo passkey unavailable. Continue with email.";
                    useEmail.Focus();
                }
                else
                {
                    Finish("reviewer@example.com", "Demo passkey accepted");
                }
            }
            catch (OperationCanceledException) when (request.IsCancellationRequested)
            {
            }
            finally
            {
                if (ReferenceEquals(activePasskey, request))
                {
                    activePasskey = null;
                    passkey.IsEnabled = true;
                }
            }
        };
        var content = Column(host, report);
        return centered
            ? new Grid
            {
                Children =
                {
                    new Card
                    {
                        Header = "Sign in to Arc", Width = 405, HorizontalAlignment = HorizontalAlignment.Center, Content = content
                    }
                }
            }
            : content;

        void Send()
        {
            var value = email.Text?.Trim() ?? string.Empty;
            if (!ValidEmail(value))
            {
                email.Status = InputControlStatus.Error;
                report.Text = "Enter a valid email address";
                email.Focus();
                return;
            }
            address = value;
            code.Clear();
            sentTo.Text = $"Code for {address}";
            report.Text = "Demo code ready";
            Show(host, codeStage, code);
        }

        void Verify()
        {
            if (code.Text != WorkspaceShowcases.DemoCode)
            {
                code.Status = InputControlStatus.Error;
                report.Text = "Enter the six-digit demo code";
                code.Focus();
                return;
            }
            Finish(address, "Demo code accepted");
        }

        void Finish(string destination, string method)
        {
            code.Clear();
            var signOut = Command("Sign out of demo");
            signOut.Click += (_, _) =>
            {
                report.Text = null;
                Show(host, centered ? methods : emailStage, centered ? passkey : email);
            };
            const string label = "Demo workspace open";
            var name = destination[..destination.IndexOf('@')];
            report.Text = method;
            Show(host, AccountCard(label, name, destination, signOut), signOut);
        }
    }

    private static void Show(ContentControl host, Control stage, Control focus)
    {
        host.Content = stage;
        host.UpdateLayout();
        focus.Focus();
    }

    internal static FormItem FormField(string label, string key, Control input) => new()
    {
        LabelText = label, FieldName = key, Content = input, IsRequired = true
    };

    internal static void Apply(FormItem field, string? message)
    {
        field.Help = message;
        field.ValidateStatus = message is null ? default : FormValidateStatus.Error;
    }

    internal static bool ValidEmail(string candidate) => MailAddress.TryCreate(candidate, out var address) &&
        string.Equals(address.Address, candidate, StringComparison.Ordinal) && address.Host.Contains('.');

    private static LineEdit Field(string name)
    {
        var field = new LineEdit { PlaceholderText = name };
        AutomationProperties.SetName(field, name);
        return field;
    }

    private static Card AccountCard(string title, string name, string email, Button action)
    {
        var avatar = new AtomUI.Controls.Avatar { Text = name[..1].ToUpperInvariant(), Width = 44, Height = 44 };
        var details = Column(new TextBlock { Text = name, FontWeight = FontWeight.SemiBold }, new TextBlock { Text = email });
        return new Card { Header = title, Width = 350, Content = Column(Row(avatar, details), action) };
    }

    private static Button Command(string text, bool primary = false) => new()
    {
        Content = text, HorizontalAlignment = HorizontalAlignment.Left,
        Variant = primary ? ButtonVariant.Filled : ButtonVariant.Outlined,
        Color = primary ? ButtonColor.Primary : ButtonColor.Default
    };

    private static StackPanel Column(params Control[] items)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(items);
        return panel;
    }

    private static WrapPanel Row(params Control[] items)
    {
        var panel = new WrapPanel { ItemSpacing = 8 };
        panel.Children.AddRange(items);
        return panel;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }
}
