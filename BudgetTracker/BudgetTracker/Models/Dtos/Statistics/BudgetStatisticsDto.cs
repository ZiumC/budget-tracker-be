namespace BudgetTracker.Models.Dtos.Statistics
{
    public class BudgetStatisticsDto
    {
        public required PlannedPaymentStats PlannedPayment { get; set; }
        public required RegularPaymentStats RegularPayment { get; set; }
        public required IncomeStats Income { get; set; }

        public class PlannedPaymentStats
        {
            public decimal Estimated { get; set; }
            public decimal RealPrice { get; set; }
        }
        public class RegularPaymentStats
        {
            public decimal Price { get; set; }
            public decimal Refund { get; set; }
        }
        public class IncomeStats
        {
            public decimal Wage { get; set; }
            public decimal Savings { get; set; }
        }
    }

}
