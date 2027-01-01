using RentalSystemUI.Models;
using RentalSystemUI.Services;

namespace RentalSystemUI.Avalonia.Services
{
    /// <summary>
    /// Free, offline demo data for the Avalonia app. Everything lives in memory and
    /// mutations (approve request, send message, add property, ...) only change this
    /// session's data. Clearly labelled "Demo mode" in the UI - never presented as live data.
    /// </summary>
    public sealed class DemoDataService : IAppDataService
    {
        public bool IsDemo => true;
        public string StatusMessage => "Demo mode - free offline sample data. Changes are not saved.";

        private readonly List<User> _users;
        private readonly List<PropertyModel> _properties;
        private readonly List<BookingWithProperty> _bookings;
        private readonly List<Payment> _payments;
        private readonly List<RefundRequestModel> _refunds;
        private readonly List<Message> _messages;
        private readonly List<Notification> _notifications;
        private readonly List<Review> _reviews;

        public DemoDataService()
        {
            _users = SeedUsers();
            _properties = SeedProperties();
            _bookings = SeedBookings();
            _payments = SeedPayments();
            _refunds = SeedRefunds();
            _messages = SeedMessages();
            _notifications = SeedNotifications();
            _reviews = SeedReviews();
        }

        // ---- Auth (demo: any password accepted for known demo accounts) ----

        public User? Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            return _users.FirstOrDefault(u =>
                string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public User Register(string fullName, string email, string phone, string role, string password)
        {
            var user = new User
            {
                UserID = _users.Max(u => u.UserID) + 1,
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Phone = phone?.Trim() ?? string.Empty,
                UserType = UserRoles.IsLandlord(role) ? UserRoles.Landlord : UserRoles.Tenant,
            };
            _users.Add(user);
            return user;
        }

        // ---- Collections ----

        public IReadOnlyList<User> Users => _users;
        public IReadOnlyList<PropertyModel> Properties => _properties;
        public IReadOnlyList<BookingWithProperty> Bookings => _bookings;
        public IReadOnlyList<Payment> Payments => _payments;
        public IReadOnlyList<RefundRequestModel> Refunds => _refunds;
        public IReadOnlyList<Message> Messages => _messages;
        public IReadOnlyList<Notification> Notifications => _notifications;
        public IReadOnlyList<Review> Reviews => _reviews;

        // ---- Mutations ----

        public void SetBookingStatus(int bookingId, string status)
        {
            var booking = _bookings.FirstOrDefault(b => b.BookingID == bookingId);
            if (booking != null) booking.Status = status;
        }

        public int CreateBookingRequest(int propertyId, int tenantId, int months)
        {
            var property = _properties.First(p => p.PropertyID == propertyId);
            var tenant = _users.First(u => u.UserID == tenantId);
            var booking = new BookingWithProperty
            {
                BookingID = _bookings.Max(b => b.BookingID) + 1,
                PropertyID = propertyId,
                TenantID = tenantId,
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(7 + 30 * months),
                DurationMonths = months,
                TotalAmount = property.RentAmount * months,
                Status = StatusStrings.BookingPending,
                CreatedAt = DateTime.Now,
                PropertyTitle = property.Title,
                PropertyAddress = property.Address,
                MonthlyRent = property.RentAmount,
                TenantName = tenant.FullName,
            };
            _bookings.Add(booking);
            return booking.BookingID;
        }

        public int AddProperty(PropertyModel property)
        {
            property.PropertyID = _properties.Max(p => p.PropertyID) + 1;
            property.CreatedAt = DateTime.Now;
            property.Status = StatusStrings.PropertyAvailable;
            property.AvailabilityStatus = true;
            _properties.Add(property);
            return property.PropertyID;
        }

        public int SendMessage(Message message)
        {
            message.MessageID = _messages.Count == 0 ? 1 : _messages.Max(m => m.MessageID) + 1;
            message.CreatedAt = DateTime.Now;
            message.IsRead = false;
            _messages.Add(message);
            return message.MessageID;
        }

        public void MarkNotificationRead(int notificationId)
        {
            var n = _notifications.FirstOrDefault(x => x.NotificationID == notificationId);
            if (n != null) n.IsRead = true;
        }

        public void MarkAllNotificationsRead(int userId)
        {
            foreach (var n in _notifications.Where(x => x.UserID == userId)) n.IsRead = true;
        }

        public bool AddReview(Review review)
        {
            review.ReviewID = _reviews.Count == 0 ? 1 : _reviews.Max(r => r.ReviewID) + 1;
            review.CreatedAt = DateTime.Now;
            _reviews.Add(review);
            var property = _properties.FirstOrDefault(p => p.PropertyID == review.PropertyID);
            if (property != null) property.ReviewCount++;
            return true;
        }

        // ---- Seed data ----

        private static List<User> SeedUsers() => new()
        {
            new User { UserID = 1, FullName = "Ava Landlord", Email = "landlord@demo", Phone = "01700000001", UserType = UserRoles.Landlord },
            new User { UserID = 2, FullName = "Tim Tenant", Email = "tenant@demo", Phone = "01700000002", UserType = UserRoles.Tenant },
            new User { UserID = 3, FullName = "Ada Admin", Email = "admin@demo", Phone = "01700000003", UserType = "Admin" },
            new User { UserID = 4, FullName = "Olivia Owner", Email = "olivia@demo", Phone = "01700000004", UserType = UserRoles.Landlord },
            new User { UserID = 5, FullName = "Sam Renter", Email = "sam@demo", Phone = "01700000005", UserType = UserRoles.Tenant },
            new User { UserID = 6, FullName = "Liam Lease", Email = "liam@demo", Phone = "01700000006", UserType = UserRoles.Tenant },
            new User { UserID = 7, FullName = "Nora Nest", Email = "nora@demo", Phone = "01700000007", UserType = UserRoles.Landlord },
            new User { UserID = 8, FullName = "Eli Earn", Email = "eli@demo", Phone = "01700000008", UserType = UserRoles.Tenant },
        };

        private static List<PropertyModel> SeedProperties() => new()
        {
            new PropertyModel { PropertyID = 1, LandlordID = 1, Title = "Sunny studio near campus", City = "Dhaka", Address = "12 University Road", RentAmount = 12000, Rooms = 1, Kitchen = 1, WashRoom = 1, IsPetAllowed = false, IsAC = true, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 1, Description = "Bright studio a short walk from campus.", CreatedAt = DateTime.Now.AddDays(-40) },
            new PropertyModel { PropertyID = 2, LandlordID = 1, Title = "Family apartment in Gulshan", City = "Dhaka", Address = "44 Gulshan Avenue", RentAmount = 35000, Rooms = 3, Kitchen = 1, WashRoom = 2, IsPetAllowed = true, IsAC = true, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 1, Description = "Spacious 3-bedroom apartment for families.", CreatedAt = DateTime.Now.AddDays(-35) },
            new PropertyModel { PropertyID = 3, LandlordID = 4, Title = "Cozy studio in Dhanmondi", City = "Dhaka", Address = "7 Dhanmondi Road", RentAmount = 15000, Rooms = 1, Kitchen = 1, WashRoom = 1, IsPetAllowed = false, IsAC = false, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 0, Description = "Quiet studio in a leafy neighbourhood.", CreatedAt = DateTime.Now.AddDays(-30) },
            new PropertyModel { PropertyID = 4, LandlordID = 4, Title = "Lakeside villa", City = "Chattogram", Address = "9 Lake Drive", RentAmount = 60000, Rooms = 4, Kitchen = 2, WashRoom = 3, IsPetAllowed = true, IsAC = true, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 1, Description = "Large villa with a private lake view.", CreatedAt = DateTime.Now.AddDays(-25) },
            new PropertyModel { PropertyID = 5, LandlordID = 7, Title = "Budget room in Mirpur", City = "Dhaka", Address = "21 Mirpur Road", RentAmount = 8000, Rooms = 1, Kitchen = 1, WashRoom = 1, IsPetAllowed = false, IsAC = false, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 0, Description = "Simple, affordable room with shared kitchen.", CreatedAt = DateTime.Now.AddDays(-20) },
            new PropertyModel { PropertyID = 6, LandlordID = 1, Title = "Modern loft in Banani", City = "Dhaka", Address = "15 Banani Link Road", RentAmount = 28000, Rooms = 2, Kitchen = 1, WashRoom = 2, IsPetAllowed = true, IsAC = true, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 1, Description = "Modern 2-bedroom loft near the highway.", CreatedAt = DateTime.Now.AddDays(-15) },
            new PropertyModel { PropertyID = 7, LandlordID = 7, Title = "Garden house in Sylhet", City = "Sylhet", Address = "3 Tulaighar Point", RentAmount = 22000, Rooms = 3, Kitchen = 1, WashRoom = 2, IsPetAllowed = true, IsAC = false, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 1, Description = "House with a garden, tea estate views.", CreatedAt = DateTime.Now.AddDays(-10) },
            new PropertyModel { PropertyID = 8, LandlordID = 4, Title = "City centre flat", City = "Khulna", Address = "18 Shibbari Road", RentAmount = 10000, Rooms = 2, Kitchen = 1, WashRoom = 1, IsPetAllowed = false, IsAC = true, Status = StatusStrings.PropertyAvailable, AvailabilityStatus = true, ReviewCount = 0, Description = "Practical flat in the city centre.", CreatedAt = DateTime.Now.AddDays(-5) },
        };

        private List<BookingWithProperty> SeedBookings()
        {
            BookingWithProperty B(int id, int propertyId, int tenantId, string status, int months, decimal total)
            {
                var p = _properties.First(x => x.PropertyID == propertyId);
                var t = _users.First(x => x.UserID == tenantId);
                return new BookingWithProperty
                {
                    BookingID = id, PropertyID = propertyId, TenantID = tenantId,
                    StartDate = DateTime.Now.AddDays(10), EndDate = DateTime.Now.AddDays(10 + 30 * months),
                    DurationMonths = months, TotalAmount = total, Status = status, CreatedAt = DateTime.Now.AddDays(-3),
                    PropertyTitle = p.Title, PropertyAddress = p.Address, MonthlyRent = p.RentAmount, TenantName = t.FullName,
                };
            }

            return new List<BookingWithProperty>
            {
                B(1, 2, 2, StatusStrings.BookingPending, 2, 70000),
                B(2, 6, 2, StatusStrings.BookingApproved, 2, 56000),
                B(3, 1, 5, StatusStrings.BookingPending, 1, 12000),
                B(4, 4, 6, StatusStrings.BookingApproved, 1, 60000),
                B(5, 3, 2, StatusStrings.BookingRejected, 1, 15000),
                B(6, 7, 5, StatusStrings.BookingTerminated, 6, 132000),
                B(7, 8, 6, StatusStrings.BookingPending, 1, 10000),
            };
        }

        private List<Payment> SeedPayments()
        {
            Payment P(int id, int bookingId, int tenantId, int propertyId, decimal amount, string status) => new()
            {
                PaymentID = id, BookingID = bookingId, TenantID = tenantId, PropertyID = propertyId,
                Amount = amount, Status = status, PaymentMethod = "bKash", TransactionID = $"TXN-{1000 + id}",
                PaymentDate = status == StatusStrings.PaymentPending || status == StatusStrings.PaymentOverdue ? (DateTime?)null : DateTime.Now.AddDays(-5),
                TenantName = _users.First(x => x.UserID == tenantId).FullName,
                PropertyTitle = _properties.First(x => x.PropertyID == propertyId).Title,
            };

            return new List<Payment>
            {
                P(1, 2, 2, 6, 28000, StatusStrings.PaymentVerified),
                P(2, 2, 2, 6, 28000, StatusStrings.PaymentPending),
                P(3, 4, 6, 4, 60000, StatusStrings.PaymentPaid),
                P(4, 1, 2, 2, 35000, StatusStrings.PaymentOverdue),
                P(5, 3, 5, 1, 12000, StatusStrings.PaymentPending),
                P(6, 5, 2, 3, 15000, StatusStrings.PaymentFailed),
                P(7, 7, 6, 8, 10000, StatusStrings.PaymentPending),
            };
        }

        private List<RefundRequestModel> SeedRefunds() => new()
        {
            new RefundRequestModel { RefundRequestID = 1, BookingID = 5, Status = "Pending", Reason = "Changed my mind about the location", CreatedAt = DateTime.Now.AddDays(-2), Amount = 15000, TenantName = "Tim Tenant", PropertyTitle = "Cozy studio in Dhanmondi" },
            new RefundRequestModel { RefundRequestID = 2, BookingID = 6, Status = "Approved", Reason = "Moved out earlier than planned", CreatedAt = DateTime.Now.AddDays(-8), Amount = 22000, TenantName = "Sam Renter", PropertyTitle = "Garden house in Sylhet" },
            new RefundRequestModel { RefundRequestID = 3, BookingID = 3, Status = "Rejected", Reason = "Damage claim dispute", CreatedAt = DateTime.Now.AddDays(-12), Amount = 12000, TenantName = "Sam Renter", PropertyTitle = "Sunny studio near campus" },
        };

        private List<Message> SeedMessages()
        {
            Message M(int id, int sender, int receiver, int propertyId, string content, bool read) => new()
            {
                MessageID = id, SenderID = sender, ReceiverID = receiver, PropertyID = propertyId,
                Content = content, IsRead = read, CreatedAt = DateTime.Now.AddHours((id - 7) * 3),
                SenderName = _users.First(x => x.UserID == sender).FullName,
                ReceiverName = _users.First(x => x.UserID == receiver).FullName,
                PropertyTitle = _properties.First(x => x.PropertyID == propertyId).Title,
            };

            return new List<Message>
            {
                M(1, 2, 1, 2, "Hi, is the Gulshan apartment still available?", true),
                M(2, 1, 2, 2, "Yes, it is. Would you like to schedule a viewing?", true),
                M(3, 2, 1, 2, "Sure, Saturday works for me.", true),
                M(4, 1, 2, 2, "Great, see you then.", false),
                M(5, 2, 4, 4, "Is the lakeside villa pet friendly?", true),
                M(6, 4, 2, 4, "Yes, pets are welcome there.", false),
            };
        }

        private List<Notification> SeedNotifications()
        {
            Notification N(int id, int userId, string title, string message, bool read) => new()
            {
                NotificationID = id, UserID = userId, Title = title, Message = message,
                IsRead = read, CreatedAt = DateTime.Now.AddHours(-id * 5),
            };

            return new List<Notification>
            {
                N(1, 2, "Booking approved", "Your booking for 'Modern loft in Banani' has been approved.", true),
                N(2, 2, "Payment overdue", "Payment of Tk 35,000 for 'Family apartment in Gulshan' is overdue.", false),
                N(3, 2, "New message", "Ava Landlord sent you a message.", false),
                N(4, 1, "New request", "Sam Renter requested 'Sunny studio near campus'.", false),
                N(5, 1, "Payment received", "A payment of Tk 28,000 was verified.", true),
                N(6, 3, "Weekly report", "The weekly admin report is ready to review.", false),
            };
        }

        private List<Review> SeedReviews()
        {
            Review R(int id, int propertyId, int tenantId, int rating, string comment, string reply) => new()
            {
                ReviewID = id, PropertyID = propertyId, TenantID = tenantId, Rating = rating,
                Comment = comment, Reply = reply, CreatedAt = DateTime.Now.AddDays(-id * 4), IsResolved = false,
                TenantName = _users.First(x => x.UserID == tenantId).FullName,
                PropertyTitle = _properties.First(x => x.PropertyID == propertyId).Title,
            };

            return new List<Review>
            {
                R(1, 2, 5, 5, "Great family apartment, very quiet.", "Thanks Sam!"),
                R(2, 6, 6, 4, "Nice loft, close to the highway.", ""),
                R(3, 1, 2, 5, "Cozy and clean.", "Glad you liked it!"),
                R(4, 4, 6, 4, "Beautiful lake view.", ""),
                R(5, 7, 5, 3, "Okay location, road noise at night.", ""),
            };
        }
    }
}
