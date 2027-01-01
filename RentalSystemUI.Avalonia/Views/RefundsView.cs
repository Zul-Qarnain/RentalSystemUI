using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Refunds: refund requests relevant to the current user.</summary>
    public partial class RefundsView : UserControl
    {
        public RefundsView(RentalContext ctx)
        {
            var user = ctx.CurrentUser!;
            var refunds = ctx.IsLandlord
                ? ctx.Data.Refunds.Where(r => ctx.Data.Bookings.Any(b => b.BookingID == r.BookingID && ctx.Data.Properties.Any(p => p.PropertyID == b.PropertyID && p.LandlordID == user.UserID))).ToList()
                : ctx.Data.Refunds.Where(r => ctx.Data.Bookings.Any(b => b.BookingID == r.BookingID && b.TenantID == user.UserID)).ToList();

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Refunds", "pageTitle"));
            root.Children.Add(UiKit.Text("Refund requests and their status.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            if (refunds.Count == 0)
            {
                root.Children.Add(UiKit.EmptyState("No refund requests for your account."));
            }

            foreach (var refund in refunds.OrderByDescending(r => r.RefundRequestID))
            {
                var panel = new StackPanel { Spacing = 4 };
                panel.Children.Add(UiKit.Text($"Tk {refund.Amount:N0} - {refund.PropertyTitle}", "cardTitle"));
                panel.Children.Add(UiKit.Text($"{refund.TenantName} - {refund.Reason}", "secondaryText"));
                panel.Children.Add(UiKit.BadgeForStatus(refund.Status));
                root.Children.Add(new Border { Classes = { "card" }, Child = panel });
            }

            Content = new ScrollViewer { Content = root };
        }
    }
}
