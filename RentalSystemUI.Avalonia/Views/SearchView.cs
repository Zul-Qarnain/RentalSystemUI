using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Property search: text + filters over the (demo) catalog, results as cards.</summary>
    public partial class SearchView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBox _searchText = new() { Watermark = "City, area or title" };
        private readonly TextBox _maxRent = new() { Watermark = "Max rent (Tk)" };
        private readonly NumericUpDown _bedrooms = new() { Minimum = 0, Maximum = 10, Value = 0, Width = 90 };
        private readonly CheckBox _petFriendly = new() { Content = "Pet friendly" };
        private readonly WrapPanel _results = new() { ItemWidth = 332 };
        private readonly TextBlock _resultCount = UiKit.Text("", "secondaryText");

        public SearchView(RentalContext ctx)
        {
            _ctx = ctx;

            var filters = new StackPanel { Spacing = 8 };
            filters.Children.Add(UiKit.Text("Search properties", "pageTitle"));

            var filterRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            filterRow.Children.Add(_searchText);
            filterRow.Children.Add(_maxRent);
            filterRow.Children.Add(new TextBlock { Text = "Bedrooms:", VerticalAlignment = VerticalAlignment.Center, Classes = { "fieldLabel" } });
            filterRow.Children.Add(_bedrooms);
            filterRow.Children.Add(_petFriendly);

            var searchButton = new Button { Content = "Search", Classes = { "accent" }, VerticalAlignment = VerticalAlignment.Center };
            searchButton.Click += (_, _) => RunSearch();
            filterRow.Children.Add(searchButton);
            filters.Children.Add(filterRow);

            var root = new StackPanel { Spacing = 16 };
            root.Children.Add(filters);
            if (!_ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }
            root.Children.Add(_resultCount);
            root.Children.Add(_results);

            Content = new ScrollViewer { Content = root };
            RunSearch();
        }

        private void RunSearch()
        {
            _results.Children.Clear();

            var text = _searchText.Text?.Trim();
            decimal? maxRent = decimal.TryParse(_maxRent.Text, out var r) ? r : null;
            var bedrooms = _bedrooms.Value > 0 ? (int)_bedrooms.Value : (int?)null;
            var pet = _petFriendly.IsChecked == true ? true : (bool?)null;

            var matches = _ctx.Data.Properties
                .Where(p => string.IsNullOrEmpty(text)
                    || p.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                    || p.City.Contains(text, StringComparison.OrdinalIgnoreCase)
                    || p.Address.Contains(text, StringComparison.OrdinalIgnoreCase))
                .Where(p => !maxRent.HasValue || p.RentAmount <= maxRent.Value)
                .Where(p => !bedrooms.HasValue || p.Rooms >= bedrooms.Value)
                .Where(p => pet != true || p.IsPetAllowed)
                .ToList();

            _resultCount.Text = $"{matches.Count} propert{(matches.Count == 1 ? "y" : "ies")} found";

            if (matches.Count == 0)
            {
                _results.Children.Add(UiKit.EmptyState("No properties match those filters. Try widening your search."));
                return;
            }

            foreach (var property in matches)
            {
                _results.Children.Add(PropertyCard(property));
            }
        }

        private Control PropertyCard(PropertyModel property)
        {
            var panel = new StackPanel { Spacing = 6 };
            panel.Children.Add(UiKit.Text(property.Title, "cardTitle"));
            panel.Children.Add(UiKit.Text($"{property.Address}, {property.City}", "secondaryText"));
            panel.Children.Add(UiKit.Text($"Tk {property.RentAmount:N0}/month - {property.Rooms} bed, {property.WashRoom} bath", null));

            var badges = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            badges.Children.Add(UiKit.BadgeForStatus(property.Status));
            if (property.IsPetAllowed) badges.Children.Add(UiKit.Badge("Pet friendly", "success"));
            if (property.IsAC) badges.Children.Add(UiKit.Badge("Air conditioned", "neutral"));
            panel.Children.Add(badges);

            var open = new Button { Content = "View details", Classes = { "nav" } };
            open.Click += (_, _) => _ctx.Navigate("PropertyDetails", property.PropertyID);
            panel.Children.Add(open);

            return new Border { Classes = { "card" }, Child = panel, Width = 320, Margin = new global::Avalonia.Thickness(0, 0, 12, 12) };
        }
    }
}
