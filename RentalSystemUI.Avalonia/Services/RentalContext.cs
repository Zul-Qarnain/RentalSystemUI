using RentalSystemUI.Avalonia.Views;
using RentalSystemUI.Models;

namespace RentalSystemUI.Avalonia.Services
{
    /// <summary>Shared app context passed to every view: data service + current user + navigation.</summary>
    public sealed class RentalContext
    {
        public RentalContext(IAppDataService data)
        {
            Data = data;
        }

        public IAppDataService Data { get; }
        public User? CurrentUser { get; set; }
        public MainWindow? Shell { get; set; }

        public bool IsLoggedIn => CurrentUser != null;
        public bool IsLandlord => UserRoles.IsLandlord(CurrentUser?.UserType);
        public bool IsTenant => UserRoles.IsTenant(CurrentUser?.UserType);
        public bool IsAdmin => string.Equals(CurrentUser?.UserType, "Admin", StringComparison.OrdinalIgnoreCase);

        public void Navigate(string view, object? arg = null) => Shell?.ShowView(view, arg);
    }
}
