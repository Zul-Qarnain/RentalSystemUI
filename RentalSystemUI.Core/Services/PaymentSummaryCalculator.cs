using RentalSystemUI.Models;

namespace RentalSystemUI.Services
{
    /// <summary>
    /// Pure payment summary math extracted from TenantService.GetPaymentSummary
    /// (no behaviour change): "Verified"/"Paid" count as paid, "Pending"/"Overdue"
    /// count as unpaid; any other status is ignored by both buckets.
    /// </summary>
    public static class PaymentSummaryCalculator
    {
        public static (int PaidCount, int UnpaidCount, decimal PaidTotal, decimal UnpaidTotal) ComputeSummary(IEnumerable<Payment>? payments)
        {
            var list = payments?.ToList() ?? new List<Payment>();
            var paid = list.Where(p => p.Status == StatusStrings.PaymentVerified || p.Status == StatusStrings.PaymentPaid).ToList();
            var unpaid = list.Where(p => p.Status == StatusStrings.PaymentPending || p.Status == StatusStrings.PaymentOverdue).ToList();

            return (
                paid.Count,
                unpaid.Count,
                paid.Sum(p => p.Amount),
                unpaid.Sum(p => p.Amount)
            );
        }
    }
}
