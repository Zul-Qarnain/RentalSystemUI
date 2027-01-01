using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Settings: profile summary, data-mode notice, log out.</summary>
    public partial class SettingsView : UserControl
    {
        public SettingsView(RentalContext ctx)
        {
            var user = ctx.CurrentUser;

            var root = new StackPanel { Spacing = 16, MaxWidth = 560 };
            root.Children.Add(UiKit.Text("Settings", "pageTitle"));

            if (user == null)
            {
                root.Children.Add(UiKit.EmptyState("You are not signed in."));
                Content = new ScrollViewer { Content = root };
                return;
            }

            var profile = new StackPanel { Spacing = 6 };
            profile.Children.Add(UiKit.Text("Profile", "sectionTitle"));
            profile.Children.Add(UiKit.Text($"Name: {user.FullName}", null));
            profile.Children.Add(UiKit.Text($"Email: {user.Email}", null));
            profile.Children.Add(UiKit.Text($"Phone: {(string.IsNullOrEmpty(user.Phone) ? "not set" : user.Phone)}", null));
            profile.Children.Add(UiKit.Text($"Role: {user.UserType}", null));
            root.Children.Add(new Border { Classes = { "card" }, Child = profile });

            var dataPanel = new StackPanel { Spacing = 6 };
            dataPanel.Children.Add(UiKit.Text("Data source", "sectionTitle"));
            dataPanel.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, ctx.Data.IsDemo ? "neutral" : "warning"));
            dataPanel.Children.Add(UiKit.Text(ctx.Data.IsDemo
                ? "Demo mode uses free offline sample data. Nothing is saved between runs."
                : "The live database path is not yet wired into Avalonia.", "secondaryText"));
            root.Children.Add(new Border { Classes = { "card" }, Child = dataPanel });

            var logout = new Button { Content = "Log out" };
            logout.Click += (_, _) => ctx.Shell?.Logout();
            root.Children.Add(logout);

            Content = new ScrollViewer { Content = root };
        }
    }
}
