using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Notifications: list with mark-read actions.</summary>
    public partial class NotificationsView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly StackPanel _list = new() { Spacing = 8 };

        public NotificationsView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Notifications", "pageTitle"));

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var markAll = new Button { Content = "Mark all as read" };
            markAll.Click += (_, _) =>
            {
                if (!_ctx.Data.IsDemo) return;
                _ctx.Data.MarkAllNotificationsRead(_ctx.CurrentUser!.UserID);
                Reload();
            };
            actions.Children.Add(markAll);
            root.Children.Add(actions);

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            root.Children.Add(_list);
            Content = new ScrollViewer { Content = root };
            Reload();
        }

        private void Reload()
        {
            _list.Children.Clear();
            var userId = _ctx.CurrentUser?.UserID ?? 0;
            var notifications = _ctx.Data.Notifications
                .Where(n => n.UserID == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            if (notifications.Count == 0)
            {
                _list.Children.Add(UiKit.EmptyState("You are all caught up. No notifications."));
                return;
            }

            foreach (var n in notifications)
            {
                var panel = new StackPanel { Spacing = 4 };
                var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                head.Children.Add(UiKit.Text(n.Title, "cardTitle"));
                if (!n.IsRead) head.Children.Add(UiKit.Badge("New", "neutral"));
                panel.Children.Add(head);
                panel.Children.Add(UiKit.Text(n.Message, "secondaryText"));
                panel.Children.Add(UiKit.Text(n.CreatedAt.ToString("g"), "mutedText"));

                if (!n.IsRead && _ctx.Data.IsDemo)
                {
                    var markRead = new Button { Content = "Mark as read", Classes = { "nav" } };
                    markRead.Click += (_, _) => { _ctx.Data.MarkNotificationRead(n.NotificationID); Reload(); };
                    panel.Children.Add(markRead);
                }

                _list.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = panel });
            }
        }
    }
}
