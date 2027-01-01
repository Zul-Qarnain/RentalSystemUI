using System;
using System.Collections.Generic;
using RentalSystemUI.Data;
using RentalSystemUI.Models;

namespace RentalSystemUI.Services
{
    public class LandlordService
    {
        private LandlordRepository _repo = new LandlordRepository();
        private readonly NotificationService _notifications = new NotificationService();
         
        // --- DASHBOARD ---
        public (int TotalProps, int PendingReqs, decimal MonthlyEarnings, int Unpaid) GetStats(int landlordId)
        {
            return _repo.GetDashboardStats(landlordId);
        }

        /// <summary>
        /// Gets comprehensive dashboard stats for the landlord:
        /// Total properties, total earnings, approved tenants, pending requests, occupancy %
        /// </summary>
        public (int TotalProps, decimal TotalEarnings, int ApprovedTenants, int PendingReqs, int OccupancyPercent) GetComprehensiveStats(int landlordId)
        {
            return _repo.GetComprehensiveStats(landlordId);
        }

        // --- BOOKINGS (Requests) ---
        public List<BookingWithProperty> GetBookings(int landlordId)
        {
            return _repo.GetBookingsByLandlord(landlordId);
        }

        public void ApproveBooking(int bookingId)
        {
            _repo.UpdateBookingStatus(bookingId, StatusStrings.BookingApproved);

// Notify tenant about booking approval
            var info = _repo.GetBookingNotificationInfo(bookingId);
            if (info.HasValue)
            {
                _notifications.Notify(info.Value.TenantId, NotificationMessages.BookingApprovedTitle, NotificationMessages.BookingApproved(info.Value.PropertyTitle));
            }
        }

        public void RejectBooking(int bookingId)
        {
            _repo.UpdateBookingStatus(bookingId, StatusStrings.BookingRejected);

// Notify tenant about booking rejection
            var info = _repo.GetBookingNotificationInfo(bookingId);
            if (info.HasValue)
            {
                _notifications.Notify(info.Value.TenantId, NotificationMessages.BookingRejectedTitle, NotificationMessages.BookingRejected(info.Value.PropertyTitle));
            }
        }

        public void TerminateBooking(int bookingId)
        {
            _repo.UpdateBookingStatus(bookingId, StatusStrings.BookingTerminated);

// Notify tenant about booking termination
            var info = _repo.GetBookingNotificationInfo(bookingId);
            if (info.HasValue)
            {
                _notifications.Notify(info.Value.TenantId, NotificationMessages.BookingTerminatedTitle, NotificationMessages.BookingTerminated(info.Value.PropertyTitle));
            }
        }

        // --- PAYMENTS ---
        public List<Payment> GetPayments(int landlordId)
        {
            return _repo.GetPaymentsByLandlord(landlordId);
        }

        public void VerifyPayment(int paymentId)
        {
            _repo.UpdatePaymentStatus(paymentId, StatusStrings.PaymentVerified);
        }

         public void RejectPayment(int paymentId)
        {
            _repo.UpdatePaymentStatus(paymentId, StatusStrings.PaymentRejected);
        }

        // --- REVIEWS ---
        public List<Review> GetReviews(int landlordId)
        {
            return _repo.GetReviewsByLandlord(landlordId);
        }

    public void ReplyToReview(int reviewId, string reply)
        {
            _repo.ReplyToReview(reviewId, reply);
        }

        // --- REFUNDS ---
        public List<RefundRequestModel> GetRefundRequests(int landlordId)
        {
            return _repo.GetRefundRequests(landlordId);
        }

        public void ApproveRefund(int refundId)
        {
            _repo.ApproveRefund(refundId);
            // Could add notification here
        }

        public void RejectRefund(int refundId)
        {
            _repo.RejectRefund(refundId);
            // Could add notification here
        }
    }
}
