using RentalSystemUI.Models;
using RentalSystemUI.Services;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Payment/refund amount math: paid vs unpaid bucketing and totals,
    /// extracted from TenantService.GetPaymentSummary.
    /// </summary>
    public class PaymentSummaryCalculatorTests
    {
        private static Payment P(string status, decimal amount) => new Payment { Status = status, Amount = amount };

        [Fact]
        public void Empty_List_Returns_Zeros()
        {
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(new List<Payment>());
            Assert.Equal(0, paidCount);
            Assert.Equal(0, unpaidCount);
            Assert.Equal(0m, paidTotal);
            Assert.Equal(0m, unpaidTotal);
        }

        [Fact]
        public void Null_List_Returns_Zeros()
        {
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(null);
            Assert.Equal(0, paidCount);
            Assert.Equal(0, unpaidCount);
            Assert.Equal(0m, paidTotal);
            Assert.Equal(0m, unpaidTotal);
        }

        [Fact]
        public void Verified_And_Paid_Count_As_Paid()
        {
            var list = new List<Payment> { P("Verified", 100m), P("Paid", 50.5m) };
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(list);
            Assert.Equal(2, paidCount);
            Assert.Equal(0, unpaidCount);
            Assert.Equal(150.5m, paidTotal);
            Assert.Equal(0m, unpaidTotal);
        }

        [Fact]
        public void Pending_And_Overdue_Count_As_Unpaid()
        {
            var list = new List<Payment> { P("Pending", 200m), P("Overdue", 75m) };
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(list);
            Assert.Equal(0, paidCount);
            Assert.Equal(2, unpaidCount);
            Assert.Equal(0m, paidTotal);
            Assert.Equal(275m, unpaidTotal);
        }

        [Fact]
        public void Mixed_Statuses_Bucket_Correctly()
        {
            var list = new List<Payment>
            {
                P("Verified", 100m),
                P("Pending", 40m),
                P("Paid", 60m),
                P("Overdue", 20m),
            };
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(list);
            Assert.Equal(2, paidCount);
            Assert.Equal(2, unpaidCount);
            Assert.Equal(160m, paidTotal);
            Assert.Equal(60m, unpaidTotal);
        }

        [Fact]
        public void Other_Statuses_Are_Ignored_By_Both_Buckets()
        {
            var list = new List<Payment> { P("Failed", 10m), P("Rejected", 20m), P("Verified", 5m) };
            var (paidCount, unpaidCount, paidTotal, unpaidTotal) = PaymentSummaryCalculator.ComputeSummary(list);
            Assert.Equal(1, paidCount);
            Assert.Equal(0, unpaidCount);
            Assert.Equal(5m, paidTotal);
            Assert.Equal(0m, unpaidTotal);
        }
    }
}
