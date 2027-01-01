using RentalSystemUI.Models;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Status string mapping: constants and the model defaults that reference them.
    /// </summary>
    public class StatusStringsTests
    {
        [Fact]
        public void BookingStatus_Constants_HaveExpectedValues()
        {
            Assert.Equal("Pending", StatusStrings.BookingPending);
            Assert.Equal("Approved", StatusStrings.BookingApproved);
            Assert.Equal("Rejected", StatusStrings.BookingRejected);
            Assert.Equal("Terminated", StatusStrings.BookingTerminated);
        }

        [Fact]
        public void ApplicationStatus_Constants_HaveExpectedValues()
        {
            Assert.Equal("Pending", StatusStrings.ApplicationPending);
            Assert.Equal("Accepted", StatusStrings.ApplicationAccepted);
            Assert.Equal("Rejected", StatusStrings.ApplicationRejected);
        }

        [Fact]
        public void PaymentStatus_Constants_HaveExpectedValues()
        {
            Assert.Equal("Verified", StatusStrings.PaymentVerified);
            Assert.Equal("Failed", StatusStrings.PaymentFailed);
            Assert.Equal("Paid", StatusStrings.PaymentPaid);
            Assert.Equal("Pending", StatusStrings.PaymentPending);
            Assert.Equal("Overdue", StatusStrings.PaymentOverdue);
            Assert.Equal("Rejected", StatusStrings.PaymentRejected);
        }

        [Fact]
        public void Model_DefaultStatuses_Match_Constants()
        {
            Assert.Equal(StatusStrings.BookingPending, new Booking().Status);
            Assert.Equal(StatusStrings.ApplicationPending, new Application().Status);
            Assert.Equal(StatusStrings.PaymentVerified, new Payment().Status);
            Assert.Equal(StatusStrings.PropertyAvailable, new Property().Status);
        }
    }
}
