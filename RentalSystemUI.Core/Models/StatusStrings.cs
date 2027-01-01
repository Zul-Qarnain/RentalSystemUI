namespace RentalSystemUI.Models
{
    /// <summary>
    /// Status string constants used across models, services and repositories.
    /// Centralising them keeps the string mapping explicit and unit-testable
    /// (no behaviour change: values are identical to the previous literals).
    /// </summary>
    public static class StatusStrings
    {
        // Booking statuses (Pending, Approved, Rejected, Terminated)
        public const string BookingPending = "Pending";
        public const string BookingApproved = "Approved";
        public const string BookingRejected = "Rejected";
        public const string BookingTerminated = "Terminated";

        // Application statuses (Pending, Accepted, Rejected)
        public const string ApplicationPending = "Pending";
        public const string ApplicationAccepted = "Accepted";
        public const string ApplicationRejected = "Rejected";

        // Payment statuses (Verified, Failed, Paid, Pending, Overdue, Rejected)
        public const string PaymentVerified = "Verified";
        public const string PaymentFailed = "Failed";
        public const string PaymentPaid = "Paid";
        public const string PaymentPending = "Pending";
        public const string PaymentOverdue = "Overdue";
        public const string PaymentRejected = "Rejected";

        // Property statuses
        public const string PropertyAvailable = "Available";
    }
}
