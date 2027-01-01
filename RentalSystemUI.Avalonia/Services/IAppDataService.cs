using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Services
{
    /// <summary>
    /// Data access abstraction for the Avalonia app. Two implementations:
    /// - DemoDataService: rich in-memory seed data (free, offline, clearly labelled).
    /// - UnavailableDataService: real DB configured but not reachable / not yet
    ///   wired for Avalonia - returns no data and explains why. Never fakes live data.
    /// </summary>
    public interface IAppDataService
    {
        bool IsDemo { get; }
        string StatusMessage { get; }

        // Auth
        User? Login(string email, string password);
        User Register(string fullName, string email, string phone, string role, string password);

        // Collections (views filter by the current user)
        IReadOnlyList<User> Users { get; }
        IReadOnlyList<PropertyModel> Properties { get; }
        IReadOnlyList<BookingWithProperty> Bookings { get; }
        IReadOnlyList<Payment> Payments { get; }
        IReadOnlyList<RefundRequestModel> Refunds { get; }
        IReadOnlyList<Message> Messages { get; }
        IReadOnlyList<Notification> Notifications { get; }
        IReadOnlyList<Review> Reviews { get; }

        // Mutations (demo: in-memory; real path: not yet wired)
        void SetBookingStatus(int bookingId, string status);
        int CreateBookingRequest(int propertyId, int tenantId, int months);
        int AddProperty(PropertyModel property);
        int SendMessage(Message message);
        void MarkNotificationRead(int notificationId);
        void MarkAllNotificationsRead(int userId);
        bool AddReview(Review review);
    }

    /// <summary>Picks the data service: demo when no DB connection is configured.</summary>
    public static class AppDataServiceFactory
    {
        public static IAppDataService Create()
        {
            try { DotNetEnv.Env.Load(); } catch { /* .env optional */ }

            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return new DemoDataService();
            }

            // A real connection string is configured, but the Avalonia real-DB path
            // is not wired yet. Be explicit instead of showing fake data.
            return new UnavailableDataService();
        }
    }

    /// <summary>Real-DB configured but not reachable / not yet wired for Avalonia.</summary>
    public sealed class UnavailableDataService : IAppDataService
    {
        public bool IsDemo => false;
        public string StatusMessage =>
            "A database connection is configured, but the live database path is not yet wired " +
            "into the Avalonia app (or the server is unreachable). No live data is shown. " +
            "Run without DB_CONNECTION_STRING for the offline demo mode.";

        public User? Login(string email, string password) => null;
        public User Register(string fullName, string email, string phone, string role, string password)
            => throw new NotSupportedException("Registration against a live database is not yet wired into Avalonia.");

        public IReadOnlyList<User> Users => Array.Empty<User>();
        public IReadOnlyList<PropertyModel> Properties => Array.Empty<PropertyModel>();
        public IReadOnlyList<BookingWithProperty> Bookings => Array.Empty<BookingWithProperty>();
        public IReadOnlyList<Payment> Payments => Array.Empty<Payment>();
        public IReadOnlyList<RefundRequestModel> Refunds => Array.Empty<RefundRequestModel>();
        public IReadOnlyList<Message> Messages => Array.Empty<Message>();
        public IReadOnlyList<Notification> Notifications => Array.Empty<Notification>();
        public IReadOnlyList<Review> Reviews => Array.Empty<Review>();

        public void SetBookingStatus(int bookingId, string status) => throw NotWired();
        public int CreateBookingRequest(int propertyId, int tenantId, int months) => throw NotWired();
        public int AddProperty(PropertyModel property) => throw NotWired();
        public int SendMessage(Message message) => throw NotWired();
        public void MarkNotificationRead(int notificationId) => throw NotWired();
        public void MarkAllNotificationsRead(int userId) => throw NotWired();
        public bool AddReview(Review review) => throw NotWired();

        private static NotSupportedException NotWired()
            => new("This action needs the live database, which is not yet wired into the Avalonia app. Use demo mode instead.");
    }
}
