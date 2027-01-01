using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Admin users: all registered accounts.</summary>
    public partial class AdminUsersView : UserControl
    {
        public AdminUsersView(RentalContext ctx)
        {
            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Users", "pageTitle"));
            root.Children.Add(UiKit.Text($"{ctx.Data.Users.Count} registered accounts.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            foreach (var user in ctx.Data.Users.OrderBy(u => u.UserID))
            {
                var panel = new StackPanel { Spacing = 4 };
                var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                head.Children.Add(UiKit.Text(user.FullName, "cardTitle"));
                head.Children.Add(UiKit.Badge(user.UserType, user.UserType == "Admin" ? "warning" : "neutral"));
                panel.Children.Add(head);
                panel.Children.Add(UiKit.Text($"{user.Email} - {user.Phone}", "secondaryText"));
                root.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = panel });
            }

            Content = new ScrollViewer { Content = root };
        }
    }
}
