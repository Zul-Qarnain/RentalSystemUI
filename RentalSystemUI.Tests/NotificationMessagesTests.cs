using RentalSystemUI.Services;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Notification title/body strings for booking events (used by LandlordService).
    /// </summary>
    public class NotificationMessagesTests
    {
        [Fact]
        public void Titles_HaveExpectedValues()
        {
            Assert.Equal("Booking Approved", NotificationMessages.BookingApprovedTitle);
            Assert.Equal("Booking Rejected", NotificationMessages.BookingRejectedTitle);
            Assert.Equal("Booking Terminated", NotificationMessages.BookingTerminatedTitle);
        }

        [Fact]
        public void BookingApproved_Body_Matches_Original_String()
        {
            Assert.Equal("Your booking for 'Sunny Apt' has been approved.", NotificationMessages.BookingApproved("Sunny Apt"));
        }

        [Fact]
        public void BookingRejected_Body_Matches_Original_String()
        {
            Assert.Equal("Your booking for 'Sunny Apt' has been rejected.", NotificationMessages.BookingRejected("Sunny Apt"));
        }

        [Fact]
        public void BookingTerminated_Body_Matches_Original_String()
        {
            Assert.Equal("Your booking for 'Sunny Apt' has been terminated by the landlord.",
                NotificationMessages.BookingTerminated("Sunny Apt"));
        }
    }
}
