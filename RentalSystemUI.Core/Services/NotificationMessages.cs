namespace RentalSystemUI.Services
{
    /// <summary>
    /// Notification title/body strings sent for booking events.
    /// Extracted from LandlordService (no behaviour change: exact same strings)
    /// so the message rules can be unit-tested.
    /// </summary>
    public static class NotificationMessages
    {
        public const string BookingApprovedTitle = "Booking Approved";
        public const string BookingRejectedTitle = "Booking Rejected";
        public const string BookingTerminatedTitle = "Booking Terminated";

        public static string BookingApproved(string propertyTitle)
            => $"Your booking for '{propertyTitle}' has been approved.";

        public static string BookingRejected(string propertyTitle)
            => $"Your booking for '{propertyTitle}' has been rejected.";

        public static string BookingTerminated(string propertyTitle)
            => $"Your booking for '{propertyTitle}' has been terminated by the landlord.";
    }
}
