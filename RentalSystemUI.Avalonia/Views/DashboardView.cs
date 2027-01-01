using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Role-aware dashboard: stat cards + recent activity.</summary>
    public partial class DashboardView : UserControl
    {
        private readonly RentalContext _ctx;

        public DashboardView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Dashboard", "pageTitle"));
            root.Children.Add(UiKit.Text($"Hello {_ctx.CurrentUser?.FullName}, here is what is happening.", "secondaryText"));

            if (!_ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }

            root.Children.Add(BuildStatCards());
            root.Children.Add(BuildRecentActivity());

            Content = new ScrollViewer { Content = root };
        }

        private Control BuildStatCards()
        {
            var data = _ctx.Data;
            var user = _ctx.CurrentUser!;
            var cards = new UniformGrid { Columns = 4, RowSpacing = 12, ColumnSpacing = 12 };

            if (_ctx.IsAdmin)
            {
                cards.Children.Add(UiKit.Card("Users", data.Users.Count.ToString(), "registered accounts"));
                cards.Children.Add(UiKit.Card("Properties", data.Properties.Count.ToString(), "listed homes"));
                cards.Children.Add(UiKit.Card("Bookings", data.Bookings.Count.ToString(), "all requests"));
                cards.Children.Add(UiKit.Card("Transactions", data.Payments.Count.ToString(), "payment records"));
            }
            else if (_ctx.IsLandlord)
            {
                var myProps = data.Properties.Count(p => p.LandlordID == user.UserID);
                var pending = data.Bookings.Count(b => b.Status == StatusStrings.BookingPending && data.Properties.Any(p => p.PropertyID == b.PropertyID && p.LandlordID == user.UserID));
                var earnings = data.Payments
                    .Where(p => p.Status == StatusStrings.PaymentVerified || p.Status == StatusStrings.PaymentPaid)
                    .Where(p => data.Properties.Any(x => x.PropertyID == p.PropertyID && x.LandlordID == user.UserID))
                    .Sum(p => p.Amount);
                var unread = data.Notifications.Count(n => n.UserID == user.UserID && !n.IsRead);

                cards.Children.Add(UiKit.Card("My properties", myProps.ToString(), "listed by you"));
                cards.Children.Add(UiKit.Card("Pending requests", pending.ToString(), "waiting for review"));
                cards.Children.Add(UiKit.Card("Earnings", $"Tk {earnings:N0}", "verified payments"));
                cards.Children.Add(UiKit.Card("Unread alerts", unread.ToString(), "notifications"));
            }
            else
            {
                var myBookings = data.Bookings.Where(b => b.TenantID == user.UserID).ToList();
                var summary = PaymentSummaryCalculator.ComputeSummary(data.Payments.Where(p => p.TenantID == user.UserID));
                var unread = data.Notifications.Count(n => n.UserID == user.UserID && !n.IsRead);

                cards.Children.Add(UiKit.Card("My rentals", myBookings.Count(b => b.Status == StatusStrings.BookingApproved).ToString(), "active bookings"));
                cards.Children.Add(UiKit.Card("My requests", myBookings.Count(b => b.Status == StatusStrings.BookingPending).ToString(), "awaiting approval"));
                cards.Children.Add(UiKit.Card("Unpaid", $"Tk {summary.UnpaidTotal:N0}", $"{summary.UnpaidCount} payments"));
                cards.Children.Add(UiKit.Card("Unread alerts", unread.ToString(), "notifications"));
            }

            return cards;
        }

        private Control BuildRecentActivity()
        {
            var data = _ctx.Data;
            var user = _ctx.CurrentUser!;
            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(UiKit.Text("Recent activity", "sectionTitle"));

            IEnumerable<(string Title, string Detail, string? Status)> items;

            if (_ctx.IsAdmin)
            {
                items = data.Bookings
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(6)
                    .Select(b => ( $"{b.TenantName} - {b.PropertyTitle}", $"Booking #{b.BookingID}, Tk {b.TotalAmount:N0}", (string?)b.Status ));
            }
            else if (_ctx.IsLandlord)
            {
                items = data.Bookings
                    .Where(b => data.Properties.Any(p => p.PropertyID == b.PropertyID && p.LandlordID == user.UserID))
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(6)
                    .Select(b => ($"{b.PropertyTitle}", $"{b.TenantName} - Tk {b.TotalAmount:N0}", (string?)b.Status));
            }
            else
            {
                items = data.Bookings
                    .Where(b => b.TenantID == user.UserID)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(6)
                    .Select(b => ($"{b.PropertyTitle}", $"Booking #{b.BookingID} - Tk {b.TotalAmount:N0}", (string?)b.Status));
            }

            var any = false;
            foreach (var (title, detail, status) in items)
            {
                any = true;
                var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
                var texts = new StackPanel { Spacing = 2 };
                texts.Children.Add(UiKit.Text(title, "cardTitle"));
                texts.Children.Add(UiKit.Text(detail, "secondaryText"));
                row.Children.Add(texts);
                if (status != null)
                {
                    var badge = UiKit.BadgeForStatus(status);
                    Grid.SetColumn(badge, 1);
                    row.Children.Add(badge);
                }
                panel.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = row });
            }

            if (!any)
            {
                panel.Children.Add(UiKit.EmptyState("Nothing here yet - actions you take will show up in this list."));
            }

            return new Border { Classes = { "card" }, Child = panel };
        }
    }
}
