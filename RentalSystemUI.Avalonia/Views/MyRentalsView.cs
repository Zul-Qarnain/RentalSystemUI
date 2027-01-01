using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>My rentals / requests (tenant): their bookings with status badges.</summary>
    public partial class MyRentalsView : UserControl
    {
        public MyRentalsView(RentalContext ctx)
        {
            var userId = ctx.CurrentUser?.UserID ?? 0;
            var bookings = ctx.Data.Bookings.Where(b => b.TenantID == userId).OrderByDescending(b => b.CreatedAt).ToList();

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("My rentals and requests", "pageTitle"));
            root.Children.Add(UiKit.Text("Your booking requests and active rentals.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            if (bookings.Count == 0)
            {
                root.Children.Add(UiKit.EmptyState("No rentals yet. Search for a property and send a request."));
            }

            foreach (var booking in bookings)
            {
                var panel = new StackPanel { Spacing = 6 };
                panel.Children.Add(UiKit.Text(booking.PropertyTitle, "cardTitle"));
                panel.Children.Add(UiKit.Text($"{booking.PropertyAddress} - Tk {booking.MonthlyRent:N0}/month", "secondaryText"));
                panel.Children.Add(UiKit.Text($"{booking.StartDate:d} to {booking.EndDate:d} ({booking.DurationMonths} months) - total Tk {booking.TotalAmount:N0}", null));
                panel.Children.Add(UiKit.BadgeForStatus(booking.Status));

                root.Children.Add(new Border { Classes = { "card" }, Child = panel });
            }

            Content = new ScrollViewer { Content = root };
        }
    }
}
