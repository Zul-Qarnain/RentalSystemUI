using System;

namespace RentalSystemUI.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int PropertyID { get; set; }
        public int TenantID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? DurationMonths { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = StatusStrings.BookingPending; // Pending, Approved, Rejected, Terminated
        public DateTime CreatedAt { get; set; }
    }
}
