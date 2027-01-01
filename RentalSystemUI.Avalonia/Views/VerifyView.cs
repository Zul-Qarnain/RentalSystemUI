using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Verification code entry screen (demo: any 6-digit code passes).</summary>
    public partial class VerifyView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBox _code = new() { Watermark = "6-digit code", MaxLength = 6 };
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public VerifyView(RentalContext ctx)
        {
            _ctx = ctx;

            var panel = new StackPanel { Spacing = 12, Width = 380, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(UiKit.Text("Verify your email", "pageTitle"));
            panel.Children.Add(UiKit.Text("Enter the 6-digit code we sent to your email.", "secondaryText"));
            if (_ctx.Data.IsDemo)
            {
                panel.Children.Add(UiKit.Banner("Demo mode: any 6-digit code works.", "neutral"));
            }
            panel.Children.Add(UiKit.Field("Verification code", _code));
            panel.Children.Add(_message);

            var verifyButton = new Button { Content = "Verify", Classes = { "accent" }, HorizontalAlignment = HorizontalAlignment.Stretch };
            verifyButton.Click += (_, _) => DoVerify();
            panel.Children.Add(verifyButton);

            var skip = new Button { Content = "Back to log in", Classes = { "nav" } };
            skip.Click += (_, _) => { _ctx.CurrentUser = null; _ctx.Navigate("Login"); };
            panel.Children.Add(skip);

            var card = new Border { Classes = { "panel" }, Child = panel, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Content = new Grid { Children = { card } };
        }

        private void DoVerify()
        {
            var code = _code.Text?.Trim() ?? "";
            if (code.Length != 6 || !code.All(char.IsDigit))
            {
                _message.Text = "Enter the 6-digit code from your email.";
                return;
            }

            if (_ctx.CurrentUser == null)
            {
                _ctx.Navigate("Login");
                return;
            }

            _ctx.Shell?.RefreshChrome();
            _ctx.Navigate(_ctx.IsAdmin ? "AdminOverview" : "Dashboard");
        }
    }
}
