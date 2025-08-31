namespace BudgetTracker.Models.Dtos.Statistics
{
    public class GetStatsBaseSumDto
    {
        public required PlannedPaymentSum PlannedPayment { get; set; }
        public required RegularPaymentSum RegularPayment { get; set; }
        public required IncomeSum Income { get; set; }

        public class PlannedPaymentSum
        {
            public decimal Estimated { get; set; }
            public decimal RealPrice { get; set; }
        }
        public class RegularPaymentSum
        {
            public decimal Price { get; set; }
            public decimal Refund { get; set; }
        }
        public class IncomeSum
        {
            public decimal Wage { get; set; }
            public decimal Savings { get; set; }
        }
    }
}
