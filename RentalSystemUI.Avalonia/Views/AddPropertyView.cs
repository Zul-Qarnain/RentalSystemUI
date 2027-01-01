using Avalonia.Controls;
using Avalonia.Layout;
using RentalSystemUI.Avalonia.Services;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>Add property form (landlord). New properties appear in My properties immediately.</summary>
    public partial class AddPropertyView : UserControl
    {
        private readonly RentalContext _ctx;
        private readonly TextBox _title = new();
        private readonly TextBox _address = new();
        private readonly TextBox _city = new();
        private readonly TextBox _rent = new() { Watermark = "Monthly rent (Tk)" };
        private readonly TextBox _description = new() { AcceptsReturn = true };
        private readonly NumericUpDown _rooms = new() { Minimum = 0, Maximum = 20, Value = 1, Width = 90 };
        private readonly NumericUpDown _kitchens = new() { Minimum = 0, Maximum = 10, Value = 1, Width = 90 };
        private readonly NumericUpDown _washrooms = new() { Minimum = 0, Maximum = 10, Value = 1, Width = 90 };
        private readonly CheckBox _pets = new() { Content = "Pets allowed" };
        private readonly CheckBox _ac = new() { Content = "Air conditioned" };
        private readonly TextBlock _message = UiKit.Text("", "secondaryText");

        public AddPropertyView(RentalContext ctx)
        {
            _ctx = ctx;

            var root = new StackPanel { Spacing = 16, MaxWidth = 560 };
            root.Children.Add(UiKit.Text("Add a property", "pageTitle"));
            root.Children.Add(UiKit.Text("List a new place for tenants to discover.", "secondaryText"));

            if (!_ctx.Data.IsDemo)
            {
                root.Children.Add(UiKit.Banner(_ctx.Data.StatusMessage, "warning"));
            }
            if (!_ctx.IsLandlord)
            {
                root.Children.Add(UiKit.Banner("Only landlord accounts can add properties.", "warning"));
            }

            var form = new StackPanel { Spacing = 10 };
            form.Children.Add(UiKit.Field("Title", _title));
            form.Children.Add(UiKit.Field("Address", _address));
            form.Children.Add(UiKit.Field("City", _city));
            form.Children.Add(UiKit.Field("Monthly rent (Tk)", _rent));
            form.Children.Add(UiKit.Field("Description", _description));

            var counts = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
            counts.Children.Add(CountField("Bedrooms", _rooms));
            counts.Children.Add(CountField("Kitchens", _kitchens));
            counts.Children.Add(CountField("Washrooms", _washrooms));
            form.Children.Add(counts);

            var flags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
            flags.Children.Add(_pets);
            flags.Children.Add(_ac);
            form.Children.Add(flags);

            root.Children.Add(new Border { Classes = { "card" }, Child = form });

            var save = new Button { Content = "Save property", Classes = { "accent" } };
            save.Click += (_, _) => Save();
            root.Children.Add(save);
            root.Children.Add(_message);

            Content = new ScrollViewer { Content = root };
        }

        private static Control CountField(string label, Control input)
        {
            var panel = new StackPanel { Spacing = 4 };
            panel.Children.Add(UiKit.Text(label, "fieldLabel"));
            panel.Children.Add(input);
            return panel;
        }

        private void Save()
        {
            if (!_ctx.Data.IsDemo || !_ctx.IsLandlord)
            {
                _message.Text = _ctx.Data.IsDemo
                    ? "Only landlord accounts can add properties."
                    : _ctx.Data.StatusMessage;
                return;
            }

            if (string.IsNullOrWhiteSpace(_title.Text) || string.IsNullOrWhiteSpace(_city.Text) ||
                string.IsNullOrWhiteSpace(_address.Text) || !decimal.TryParse(_rent.Text, out var rent) || rent <= 0)
            {
                _message.Text = "Title, address, city and a valid monthly rent are required.";
                return;
            }

            var id = _ctx.Data.AddProperty(new PropertyModel
            {
                LandlordID = _ctx.CurrentUser!.UserID,
                Title = _title.Text!.Trim(),
                Address = _address.Text!.Trim(),
                City = _city.Text!.Trim(),
                RentAmount = rent,
                Description = _description.Text?.Trim() ?? "",
                Rooms = (int)_rooms.Value,
                Kitchen = (int)_kitchens.Value,
                WashRoom = (int)_washrooms.Value,
                IsPetAllowed = _pets.IsChecked == true,
                IsAC = _ac.IsChecked == true,
            });

            _message.Text = $"Property saved (id {id}). It now appears under My properties.";
        }
    }
}
