using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Admin transactions: all payment records.</summary>
    public partial class AdminTransactionsView : UserControl
    {
        public AdminTransactionsView(RentalContext ctx)
        {
            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Transactions", "pageTitle"));
            root.Children.Add(UiKit.Text($"{ctx.Data.Payments.Count} payment records.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            foreach (var payment in ctx.Data.Payments.OrderByDescending(p => p.PaymentID))
            {
                var panel = new StackPanel { Spacing = 4 };
                panel.Children.Add(UiKit.Text($"Tk {payment.Amount:N0} - {payment.PropertyTitle}", "cardTitle"));
                panel.Children.Add(UiKit.Text($"{payment.TenantName} - {payment.PaymentMethod} - {payment.TransactionID}", "secondaryText"));
                panel.Children.Add(UiKit.BadgeForStatus(payment.Status));
                root.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = panel });
            }

            Content = new ScrollViewer { Content = root };
        }
    }
}
