using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Requests (landlord): pending booking requests with approve / decline actions.</summary>
    public partial class RequestsView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly StackPanel _list = new() { Spacing = 12 };
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public RequestsView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Requests", "pageTitle"));
            root.Children.Add(UiKit.Text("Review booking requests from tenants.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            root.Children.Add(_message);
            root.Children.Add(_list);

            Content = new ScrollViewer { Content = root };
            Reload();
        }

        private void Reload()
        {
            _list.Children.Clear();
            var userId = _ctx.CurrentUser?.UserID ?? 0;

            var requests = _ctx.Data.Bookings
                .Where(b => b.Status == StatusStrings.BookingPending)
                .Where(b => _ctx.Data.Properties.Any(p => p.PropertyID == b.PropertyID && p.LandlordID == userId))
                .ToList();

            if (requests.Count == 0)
            {
                _list.Children.Add(UiKit.EmptyState("No pending requests right now. New requests from tenants will appear here."));
                return;
            }

            foreach (var booking in requests)
            {
                var panel = new StackPanel { Spacing = 6 };
                panel.Children.Add(UiKit.Text(booking.PropertyTitle, "cardTitle"));
                panel.Children.Add(UiKit.Text($"{booking.TenantName} - {booking.StartDate:d} to {booking.EndDate:d} - total Tk {booking.TotalAmount:N0}", "secondaryText"));
                panel.Children.Add(UiKit.BadgeForStatus(booking.Status));

                var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                var approve = new Button { Content = "Approve", Classes = { "accent" } };
                approve.Click += (_, _) => Decide(booking.BookingID, StatusStrings.BookingApproved);
                var decline = new Button { Content = "Decline" };
                decline.Click += (_, _) => Decide(booking.BookingID, StatusStrings.BookingRejected);
                actions.Children.Add(approve);
                actions.Children.Add(decline);
                panel.Children.Add(actions);

                _list.Children.Add(new Border { Classes = { "card" }, Child = panel });
            }
        }

        private void Decide(int bookingId, string status)
        {
            if (!_ctx.Data.IsDemo)
            {
                _message.Text = _ctx.Data.StatusMessage;
                return;
            }

            _ctx.Data.SetBookingStatus(bookingId, status);
            _message.Text = status == StatusStrings.BookingApproved ? "Request approved." : "Request declined.";
            Reload();
        }
    }
}
