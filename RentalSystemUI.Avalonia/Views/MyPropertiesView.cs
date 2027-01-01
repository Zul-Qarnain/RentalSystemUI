using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>My properties (landlord): their listings with status badges.</summary>
    public partial class MyPropertiesView : UserControl
    {
        public MyPropertiesView(RentalContext ctx)
        {
            var userId = ctx.CurrentUser?.UserID ?? 0;
            var properties = ctx.Data.Properties.Where(p => p.LandlordID == userId).ToList();

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("My properties", "pageTitle"));
            root.Children.Add(UiKit.Text($"{properties.Count} listing(s)", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            if (properties.Count == 0)
            {
                root.Children.Add(UiKit.EmptyState("You have not listed any properties yet. Use Add property to create your first listing."));
            }

            var grid = new WrapPanel { ItemWidth = 332 };
            foreach (var property in properties)
            {
                var panel = new StackPanel { Spacing = 6 };
                panel.Children.Add(UiKit.Text(property.Title, "cardTitle"));
                panel.Children.Add(UiKit.Text($"{property.Address}, {property.City}", "secondaryText"));
                panel.Children.Add(UiKit.Text($"Tk {property.RentAmount:N0}/month - {property.Rooms} bed", null));
                panel.Children.Add(UiKit.BadgeForStatus(property.Status));

                var details = new Button { Content = "View details", Classes = { "nav" } };
                details.Click += (_, _) => ctx.Navigate("PropertyDetails", property.PropertyID);
                panel.Children.Add(details);

                grid.Children.Add(new Border { Classes = { "card" }, Child = panel, Width = 320, Margin = new global::Avalonia.Thickness(0, 0, 12, 12) });
            }
            root.Children.Add(grid);

            Content = new ScrollViewer { Content = root };
        }
    }
}
