using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Sign up screen with tenant/landlord role choice (demo: creates an in-memory account).</summary>
    public partial class SignupView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBox _name = new() { Watermark = "Full name" };
        private readonly TextBox _email = new() { Watermark = "you@example.com" };
        private readonly TextBox _phone = new() { Watermark = "Phone number" };
        private readonly TextBox _password = new() { Watermark = "Password", PasswordChar = '*' };
        private readonly RadioButton _tenant = new() { Content = "I want to rent (tenant)", IsChecked = true };
        private readonly RadioButton _landlord = new() { Content = "I want to list (landlord)" };
        private readonly TextBlock _error = UiKit.Text("", "mutedText");

        public SignupView(RentalContext ctx)
        {
            _ctx = ctx;

            var panel = new StackPanel { Spacing = 12, Width = 380, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(UiKit.Text("Create your account", "pageTitle"));
            panel.Children.Add(UiKit.Text("Pick a role - you can only have one.", "secondaryText"));

            if (!_ctx.Data.IsDemo)
            {
                panel.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }

            panel.Children.Add(UiKit.Field("Full name", _name));
            panel.Children.Add(UiKit.Field("Email", _email));
            panel.Children.Add(UiKit.Field("Phone", _phone));
            panel.Children.Add(UiKit.Field("Password", _password));

            var roles = new StackPanel { Spacing = 4 };
            roles.Children.Add(UiKit.Text("I am joining as", "fieldLabel"));
            roles.Children.Add(_tenant);
            roles.Children.Add(_landlord);
            panel.Children.Add(roles);

            panel.Children.Add(_error);

            var signupButton = new Button { Content = "Create account", Classes = { "accent" }, HorizontalAlignment = HorizontalAlignment.Stretch };
            signupButton.Click += (_, _) => DoSignup();
            panel.Children.Add(signupButton);

            var loginLink = new Button { Content = "Already have an account? Log in", Classes = { "nav" } };
            loginLink.Click += (_, _) => _ctx.Navigate("Login");
            panel.Children.Add(loginLink);

            var card = new Border { Classes = { "panel" }, Child = panel, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Content = new Grid { Children = { card } };
        }

        private void DoSignup()
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_email.Text) || string.IsNullOrWhiteSpace(_password.Text))
            {
                _error.Text = "Name, email and password are required.";
                return;
            }

            if (!_ctx.Data.IsDemo)
            {
                _error.Text = "Registration against a live database is not yet wired into Avalonia. Use demo mode.";
                return;
            }

            var role = _landlord.IsChecked == true ? UserRoles.Landlord : UserRoles.Tenant;
            var user = _ctx.Data.Register(_name.Text!, _email.Text!, _phone.Text ?? "", role, _password.Text!);

            // Demo: send new users through the verification screen, then log them in.
            _ctx.CurrentUser = user;
            _ctx.Navigate("Verify");
        }
    }
}
