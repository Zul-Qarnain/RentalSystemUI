using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Admin overview: platform-wide stats.</summary>
    public partial class AdminOverviewView : UserControl
    {
        public AdminOverviewView(RentalContext ctx)
        {
            var data = ctx.Data;

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Admin overview", "pageTitle"));
            root.Children.Add(UiKit.Text("Platform-wide summary.", "secondaryText"));

            if (!data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(data.StatusMessage, "warning"));
            }

            var cards = new UniformGrid { Columns = 4, ColumnSpacing = 12 };
            cards.Children.Add(UiKit.Card("Users", data.Users.Count.ToString(), "registered"));
            cards.Children.Add(UiKit.Card("Properties", data.Properties.Count.ToString(), "listed"));
            cards.Children.Add(UiKit.Card("Bookings", data.Bookings.Count.ToString(), $"{data.Bookings.Count(b => b.Status == StatusStrings.BookingPending)} pending"));
            cards.Children.Add(UiKit.Card("Payments", $"Tk {data.Payments.Sum(p => p.Amount):N0}", $"{data.Payments.Count} records"));
            root.Children.Add(cards);

            var pendingPanel = new StackPanel { Spacing = 8 };
            pendingPanel.Children.Add(UiKit.Text("Pending requests", "sectionTitle"));
            var pending = data.Bookings.Where(b => b.Status == StatusStrings.BookingPending).ToList();
            if (pending.Count == 0)
            {
                pendingPanel.Children.Add(UiKit.Text("No pending requests.", "secondaryText"));
            }
            foreach (var b in pending)
            {
                pendingPanel.Children.Add(UiKit.Text($"{b.TenantName} - {b.PropertyTitle} - Tk {b.TotalAmount:N0}", null));
            }
            root.Children.Add(new Border { Classes = { "card" }, Child = pendingPanel });

            Content = new ScrollViewer { Content = root };
        }
    }
}
