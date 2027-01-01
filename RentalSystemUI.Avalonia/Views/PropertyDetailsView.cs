using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Property details: full info, reviews, and a request-to-rent action for tenants.</summary>
    public partial class PropertyDetailsView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public PropertyDetailsView(RentalContext ctx, int propertyId)
        {
            _ctx = ctx;

            var property = ctx.Data.Properties.FirstOrDefault(p => p.PropertyID == propertyId);
            if (property == null)
            {
                Content = UiKit.EmptyState("This property could not be found.");
                return;
            }

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text(property.Title, "pageTitle"));
            root.Children.Add(UiKit.Text($"{property.Address}, {property.City}", "secondaryText"));

            if (!_ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }

            var info = new StackPanel { Spacing = 6 };
            info.Children.Add(UiKit.Text($"Tk {property.RentAmount:N0} per month", "cardTitle"));
            info.Children.Add(UiKit.Text($"{property.Rooms} bedrooms - {property.Kitchen} kitchen - {property.WashRoom} washroom", null));
            info.Children.Add(UiKit.Text(property.Description, "secondaryText"));

            var badges = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            badges.Children.Add(UiKit.BadgeForStatus(property.Status));
            badges.Children.Add(UiKit.Badge(property.IsPetAllowed ? "Pets allowed" : "No pets", property.IsPetAllowed ? "success" : "neutral"));
            badges.Children.Add(UiKit.Badge(property.IsAC ? "Air conditioned" : "No AC", "neutral"));
            info.Children.Add(badges);

            var landlord = ctx.Data.Users.FirstOrDefault(u => u.UserID == property.LandlordID);
            info.Children.Add(UiKit.Text($"Listed by {landlord?.FullName ?? "unknown landlord"}", "mutedText"));
            root.Children.Add(new Border { Classes = { "card" }, Child = info });

            if (_ctx.IsTenant)
            {
                var requestPanel = new StackPanel { Spacing = 8 };
                var months = new NumericUpDown { Minimum = 1, Maximum = 60, Value = 12, Width = 110 };
                var requestRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                requestRow.Children.Add(new TextBlock { Text = "Request length (months):", VerticalAlignment = VerticalAlignment.Center, Classes = { "fieldLabel" } });
                requestRow.Children.Add(months);
                requestPanel.Children.Add(requestRow);

                var requestButton = new Button { Content = "Request to rent", Classes = { "accent" } };
                requestButton.Click += (_, _) =>
                {
                    if (!_ctx.Data.IsDemo)
                    {
                        _message.Text = _ctx.Data.StatusMessage;
                        return;
                    }
                    _ctx.Data.CreateBookingRequest(property.PropertyID, _ctx.CurrentUser!.UserID, (int)months.Value);
                    _message.Text = $"Request sent for '{property.Title}'. The landlord can review it under Requests.";
                };
                requestPanel.Children.Add(requestButton);
                requestPanel.Children.Add(_message);
                root.Children.Add(new Border { Classes = { "card" }, Child = requestPanel });
            }

            root.Children.Add(BuildReviews(property.PropertyID));

            Content = new ScrollViewer { Content = root };
        }

        private Control BuildReviews(int propertyId)
        {
            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(UiKit.Text($"Reviews ({_ctx.Data.Reviews.Count(r => r.PropertyID == propertyId)})", "sectionTitle"));

            var reviews = _ctx.Data.Reviews.Where(r => r.PropertyID == propertyId).ToList();
            if (reviews.Count == 0)
            {
                panel.Children.Add(UiKit.EmptyState("No reviews yet for this property."));
            }

            foreach (var review in reviews)
            {
                var row = new StackPanel { Spacing = 4 };
                var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                head.Children.Add(UiKit.Text($"{review.TenantName} - {review.Rating}/5", "cardTitle"));
                row.Children.Add(head);
                row.Children.Add(UiKit.Text(review.Comment, null));
                if (!string.IsNullOrEmpty(review.Reply))
                {
                    row.Children.Add(UiKit.Text($"Landlord reply: {review.Reply}", "secondaryText"));
                }
                panel.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = row });
            }

            return new Border { Classes = { "card" }, Child = panel };
        }
    }
}
