using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using RentalSystemUI.Avalonia.Services;

namespace RentalSystemUI.Avalonia.Views
{
    /// <summary>App shell: role-based sidebar navigation + content host.</summary>
    public partial class MainWindow : Window
    {
        private readonly RentalContext _ctx;
        private readonly StackPanel _navItems = new() { Spacing = 2 };
        private readonly List<Button> _navButtons = new();
        private readonly TextBlock _userLabel = new() { Classes = { "secondaryText" } };
        private readonly Button _logoutButton = new() { Content = "Log out", Classes = { "nav" } };
        private readonly Border _modeBadge;
        private readonly ContentControl _content = new();

        public MainWindow(RentalContext ctx)
        {
            _ctx = ctx;
            ctx.Shell = this;
            AvaloniaXamlLoader.Load(this);

            _modeBadge = UiKit.Badge(ctx.Data.IsDemo ? "Demo mode" : "Live DB", ctx.Data.IsDemo ? "neutral" : "warning");

            BuildChrome();
            RefreshChrome();
            ShowView("Login");
        }

        private void BuildChrome()
        {
            var sidebar = new Border
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.Parse("#e2e8f0")),
                BorderThickness = new global::Avalonia.Thickness(0, 0, 1, 0),
                Width = 230,
            };

            var sidePanel = new StackPanel { Spacing = 12 };
            sidePanel.Children.Add(UiKit.Text("RentalSystem", "sectionTitle"));
            sidePanel.Children.Add(_modeBadge);
            sidePanel.Children.Add(new Separator());
            sidePanel.Children.Add(_navItems);

            var userPanel = new StackPanel { Spacing = 6 };
            userPanel.Children.Add(_userLabel);
            _logoutButton.Click += (_, _) => Logout();
            userPanel.Children.Add(_logoutButton);

            var sideGrid = new Grid { RowDefinitions = new RowDefinitions("*,Auto"), Margin = new global::Avalonia.Thickness(16) };
            sideGrid.Children.Add(sidePanel);
            Grid.SetRow(userPanel, 1);
            sideGrid.Children.Add(userPanel);

            sidebar.Child = sideGrid;

            _content.Margin = new global::Avalonia.Thickness(24);
            _content.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            _content.VerticalContentAlignment = VerticalAlignment.Stretch;

            var root = new Grid { ColumnDefinitions = new ColumnDefinitions("230,*") };
            root.Children.Add(sidebar);
            Grid.SetColumn(_content, 1);
            root.Children.Add(_content);

            Content = root;
        }

        /// <summary>Rebuilds sidebar items for the current login state / role.</summary>
        public void RefreshChrome()
        {
            _navItems.Children.Clear();
            _navButtons.Clear();
            _logoutButton.IsVisible = _ctx.IsLoggedIn;

            if (!_ctx.IsLoggedIn)
            {
                _userLabel.Text = "Not signed in";
                AddNav("Log in", "Login");
                AddNav("Sign up", "Signup");
                return;
            }

            _userLabel.Text = $"{_ctx.CurrentUser!.FullName} ({_ctx.CurrentUser.UserType})";

            if (_ctx.IsAdmin)
            {
                AddNav("Overview", "AdminOverview");
                AddNav("Users", "AdminUsers");
                AddNav("Transactions", "AdminTransactions");
            }
            else if (_ctx.IsLandlord)
            {
                AddNav("Dashboard", "Dashboard");
                AddNav("My properties", "MyProperties");
                AddNav("Add property", "AddProperty");
                AddNav("Requests", "Requests");
                AddNav("Payments", "Payments");
                AddNav("Messages", "Messages");
                AddNav("Notifications", "Notifications");
                AddNav("Reviews", "Reviews");
            }
            else
            {
                AddNav("Dashboard", "Dashboard");
                AddNav("Search properties", "Search");
                AddNav("My rentals", "MyRentals");
                AddNav("Payments", "Payments");
                AddNav("Refunds", "Refunds");
                AddNav("Messages", "Messages");
                AddNav("Notifications", "Notifications");
                AddNav("Reviews", "Reviews");
            }

            AddNav("Settings", "Settings");
        }

        private void AddNav(string label, string view)
        {
            var button = new Button { Content = label, Classes = { "nav" }, HorizontalAlignment = HorizontalAlignment.Stretch };
            button.Click += (_, _) =>
            {
                ShowView(view);
                SetSelectedNav(button);
            };
            _navButtons.Add(button);
            _navItems.Children.Add(button);
        }

        private void SetSelectedNav(Button selected)
        {
            foreach (var b in _navButtons) b.Classes.Remove("selected");
            selected.Classes.Add("selected");
        }

        public void Logout()
        {
            _ctx.CurrentUser = null;
            RefreshChrome();
            ShowView("Login");
        }

        public void ShowView(string view, object? arg = null)
        {
            Control page = view switch
            {
                "Login" => new LoginView(_ctx),
                "Signup" => new SignupView(_ctx),
                "Verify" => new VerifyView(_ctx),
                "Dashboard" => new DashboardView(_ctx),
                "Search" => new SearchView(_ctx),
                "PropertyDetails" => new PropertyDetailsView(_ctx, arg is int id ? id : 1),
                "AddProperty" => new AddPropertyView(_ctx),
                "MyProperties" => new MyPropertiesView(_ctx),
                "MyRentals" => new MyRentalsView(_ctx),
                "Requests" => new RequestsView(_ctx),
                "Payments" => new PaymentsView(_ctx),
                "Refunds" => new RefundsView(_ctx),
                "Messages" => new MessagesView(_ctx),
                "Notifications" => new NotificationsView(_ctx),
                "Reviews" => new ReviewsView(_ctx),
                "Settings" => new SettingsView(_ctx),
                "AdminOverview" => new AdminOverviewView(_ctx),
                "AdminUsers" => new AdminUsersView(_ctx),
                "AdminTransactions" => new AdminTransactionsView(_ctx),
                _ => new LoginView(_ctx),
            };

            _content.Content = page;
        }
    }
}
