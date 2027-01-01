using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Login screen. Demo accounts are listed and clickable to fill the form.</summary>
    public partial class LoginView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBox _email = new() { Watermark = "you@example.com" };
        private readonly TextBox _password = new() { Watermark = "Password", PasswordChar = '*' };
        private readonly TextBlock _error = UiKit.Text("", "mutedText");

        public LoginView(RentalContext ctx)
        {
            _ctx = ctx;

            var panel = new StackPanel { Spacing = 12, Width = 380, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(UiKit.Text("Welcome back", "pageTitle"));
            panel.Children.Add(UiKit.Text("Sign in to your RentalSystem account.", "secondaryText"));

            if (!_ctx.Data.IsDemo)
            {
                panel.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }

            panel.Children.Add(UiKit.Field("Email", _email));
            panel.Children.Add(UiKit.Field("Password", _password));
            panel.Children.Add(_error);

            var loginButton = new Button { Content = "Log in", Classes = { "accent" }, HorizontalAlignment = HorizontalAlignment.Stretch };
            loginButton.Click += (_, _) => DoLogin();
            panel.Children.Add(loginButton);

            var signupLink = new Button { Content = "New here? Create an account", Classes = { "nav" } };
            signupLink.Click += (_, _) => _ctx.Navigate("Signup");
            panel.Children.Add(signupLink);

            if (_ctx.Data.IsDemo)
            {
                panel.Children.Add(new Separator());
                panel.Children.Add(UiKit.Text("Demo accounts (any password works)", "fieldLabel"));
                foreach (var (email, role) in new[] { ("landlord@demo", "Landlord"), ("tenant@demo", "Tenant"), ("admin@demo", "Admin") })
                {
                    var fill = new Button { Content = $"{email} - {role}", Classes = { "nav" }, HorizontalAlignment = HorizontalAlignment.Stretch };
                    fill.Click += (_, _) => { _email.Text = email; _password.Text = "demo"; };
                    panel.Children.Add(fill);
                }
            }

            var card = new Border { Classes = { "panel" }, Child = panel, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Content = new Grid { Children = { card } };
        }

        private void DoLogin()
        {
            var user = _ctx.Data.Login(_email.Text ?? "", _password.Text ?? "");
            if (user == null)
            {
                _error.Text = _ctx.Data.IsDemo
                    ? "No demo account with that email. Pick one of the demo accounts below."
                    : "Login with a live database is not yet wired into Avalonia. Use demo mode.";
                return;
            }

            _ctx.CurrentUser = user;
            _ctx.Shell?.RefreshChrome();
            _ctx.Navigate(_ctx.IsAdmin ? "AdminOverview" : "Dashboard");
        }
    }
}
