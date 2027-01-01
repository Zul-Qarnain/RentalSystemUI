using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Payments: the current user's payments with a paid/unpaid summary.</summary>
    public partial class PaymentsView : UserControl
    {
        public PaymentsView(RentalContext ctx)
        {
            var user = ctx.CurrentUser!;
            var isLandlord = ctx.IsLandlord;

            var payments = isLandlord
                ? ctx.Data.Payments.Where(p => ctx.Data.Properties.Any(x => x.PropertyID == p.PropertyID && x.LandlordID == user.UserID)).ToList()
                : ctx.Data.Payments.Where(p => p.TenantID == user.UserID).ToList();

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Payments", "pageTitle"));
            root.Children.Add(UiKit.Text(isLandlord ? "Payments received for your properties." : "Your payment history and dues.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            if (payments.Count > 0)
            {
                var summary = PaymentSummaryCalculator.ComputeSummary(payments);
                var cards = new UniformGrid { Columns = 3, ColumnSpacing = 12 };
                cards.Children.Add(UiKit.Card("Paid", $"Tk {summary.PaidTotal:N0}", $"{summary.PaidCount} payments"));
                cards.Children.Add(UiKit.Card("Unpaid", $"Tk {summary.UnpaidTotal:N0}", $"{summary.UnpaidCount} payments"));
                cards.Children.Add(UiKit.Card("Total records", payments.Count.ToString(), "all statuses"));
                root.Children.Add(cards);
            }

            if (payments.Count == 0)
            {
                root.Children.Add(UiKit.EmptyState("No payments yet. Payments will appear here once bookings are active."));
            }

            foreach (var payment in payments.OrderByDescending(p => p.PaymentID))
            {
                var panel = new StackPanel { Spacing = 4 };
                panel.Children.Add(UiKit.Text($"Tk {payment.Amount:N0} - {payment.PropertyTitle}", "cardTitle"));
                panel.Children.Add(UiKit.Text($"{payment.PaymentMethod} - {payment.TransactionID}" + (payment.PaymentDate.HasValue ? $" - paid {payment.PaymentDate.Value:d}" : " - not paid yet"), "secondaryText"));
                panel.Children.Add(UiKit.BadgeForStatus(payment.Status));
                root.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = panel });
            }

            Content = new ScrollViewer { Content = root };
        }
    }
}
