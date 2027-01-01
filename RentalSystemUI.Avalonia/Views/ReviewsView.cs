using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Reviews: visible reviews; tenants can add one for a property they booked.</summary>
    public partial class ReviewsView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly StackPanel _list = new() { Spacing = 8 };
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public ReviewsView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(UiKit.Text("Reviews", "pageTitle"));
            root.Children.Add(UiKit.Text("What tenants say about properties.", "secondaryText"));

            if (!ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(ctx.Data.StatusMessage, "warning"));
            }

            if (ctx.IsTenant)
            {
                root.Children.Add(BuildAddReviewForm());
            }

            root.Children.Add(_message);
            root.Children.Add(_list);
            Content = new ScrollViewer { Content = root };
            Reload();
        }

        private Control BuildAddReviewForm()
        {
            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(UiKit.Text("Leave a review", "sectionTitle"));

            var bookedProperties = _ctx.Data.Bookings
                .Where(b => b.TenantID == _ctx.CurrentUser!.UserID && b.Status == StatusStrings.BookingApproved)
                .Select(b => _ctx.Data.Properties.FirstOrDefault(p => p.PropertyID == b.PropertyID))
                .Where(p => p != null)
                .ToList();

            if (bookedProperties.Count == 0)
            {
                panel.Children.Add(UiKit.Text("You can review properties once a booking is approved.", "mutedText"));
                return new Border { Classes = { "card" }, Child = panel };
            }

            var propertyPicker = new ComboBox { Width = 300 };
            propertyPicker.ItemsSource = bookedProperties;
            propertyPicker.SelectedIndex = 0;

            var rating = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5, Width = 90 };
            var comment = new TextBox { Watermark = "Your review", AcceptsReturn = true, Width = 300 };

            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            row.Children.Add(new TextBlock { Text = "Property:", VerticalAlignment = VerticalAlignment.Center, Classes = { "fieldLabel" } });
            row.Children.Add(propertyPicker);
            row.Children.Add(new TextBlock { Text = "Rating:", VerticalAlignment = VerticalAlignment.Center, Classes = { "fieldLabel" } });
            row.Children.Add(rating);
            panel.Children.Add(row);
            panel.Children.Add(comment);

            var submit = new Button { Content = "Submit review", Classes = { "accent" } };
            submit.Click += (_, _) =>
            {
                if (!_ctx.Data.IsDemo) { _message.Text = _ctx.Data.StatusMessage; return; }
                var property = (PropertyModel?)propertyPicker.SelectedItem;
                if (property == null) { _message.Text = "Pick a property first."; return; }

                _ctx.Data.AddReview(new Review
                {
                    PropertyID = property.PropertyID,
                    TenantID = _ctx.CurrentUser!.UserID,
                    Rating = (int)rating.Value,
                    Comment = comment.Text?.Trim() ?? "",
                    TenantName = _ctx.CurrentUser.FullName,
                    PropertyTitle = property.Title,
                });
                _message.Text = $"Thanks - your review of '{property.Title}' was added (demo).";
                Reload();
            };
            panel.Children.Add(submit);

            return new Border { Classes = { "card" }, Child = panel };
        }

        private void Reload()
        {
            _list.Children.Clear();
            var reviews = _ctx.Data.Reviews.OrderByDescending(r => r.CreatedAt).ToList();

            if (reviews.Count == 0)
            {
                _list.Children.Add(UiKit.EmptyState("No reviews yet."));
                return;
            }

            foreach (var review in reviews)
            {
                var panel = new StackPanel { Spacing = 4 };
                panel.Children.Add(UiKit.Text($"{review.PropertyTitle} - {review.Rating}/5", "cardTitle"));
                panel.Children.Add(UiKit.Text($"{review.TenantName}: {review.Comment}", null));
                if (!string.IsNullOrEmpty(review.Reply))
                {
                    panel.Children.Add(UiKit.Text($"Landlord reply: {review.Reply}", "secondaryText"));
                }
                _list.Children.Add(new Border { Classes = { "card" }, Padding = new global::Avalonia.Thickness(12, 8), Child = panel });
            }
        }
    }
}
