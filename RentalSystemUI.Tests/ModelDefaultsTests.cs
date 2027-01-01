using RentalSystemUI.Models;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Model default values and computed/default behaviour.
    /// </summary>
    public class ModelDefaultsTests
    {
        [Fact]
        public void User_DefaultsToTenantRole()
        {
            var user = new User();
            Assert.Equal("Tenant", user.UserType);
            Assert.Equal(string.Empty, user.FullName);
            Assert.Equal(string.Empty, user.Email);
            Assert.Equal(string.Empty, user.Phone);
            Assert.Equal(0, user.UserID);
        }

        [Fact]
        public void Booking_DefaultsToPendingStatus()
        {
            var booking = new Booking();
            Assert.Equal("Pending", booking.Status);
            Assert.Equal(0m, booking.TotalAmount);
            Assert.Null(booking.DurationMonths);
        }

        [Fact]
        public void Application_DefaultsToPendingStatus()
        {
            var app = new Application();
            Assert.Equal("Pending", app.Status);
            Assert.Equal(string.Empty, app.Message);
        }

        [Fact]
        public void Payment_DefaultsToVerifiedStatus()
        {
            var payment = new Payment();
            Assert.Equal("Verified", payment.Status);
            Assert.Null(payment.PaymentDate);
            Assert.Equal(string.Empty, payment.TransactionID);
        }

        [Fact]
        public void Property_DefaultsToAvailableStatus()
        {
            var property = new Property();
            Assert.Equal("Available", property.Status);
            Assert.NotNull(property.ImagePaths);
            Assert.Empty(property.ImagePaths);
        }

        [Fact]
        public void PropertySearchFilter_DefaultsToOnlyAvailable()
        {
            var filter = new PropertySearchFilter();
            Assert.True(filter.OnlyAvailable);
            Assert.Null(filter.SearchText);
            Assert.Null(filter.MaxMonthlyRent);
            Assert.Null(filter.Bedrooms);
            Assert.Null(filter.PetFriendly);
        }

        [Fact]
        public void PropertySearchFilter_DefaultReturnsFreshInstance()
        {
            var a = PropertySearchFilter.Default;
            var b = PropertySearchFilter.Default;
            Assert.NotSame(a, b);
            Assert.True(a.OnlyAvailable);
            Assert.True(b.OnlyAvailable);
        }

        [Fact]
        public void Message_And_Notification_And_Review_Defaults()
        {
            var message = new Message();
            Assert.False(message.IsRead);
            Assert.Null(message.BookingID);
            Assert.Equal(string.Empty, message.Content);

            var notification = new Notification();
            Assert.False(notification.IsRead);
            Assert.Equal(string.Empty, notification.Title);

            var review = new Review();
            Assert.False(review.IsResolved);
            Assert.Equal(string.Empty, review.Comment);
            Assert.Equal(string.Empty, review.Reply);
        }

        [Fact]
        public void RefundRequestModel_Defaults()
        {
            var refund = new RefundRequestModel();
            Assert.Null(refund.Status);
            Assert.Null(refund.Reason);
            Assert.Equal(0m, refund.Amount);
        }
    }
}
