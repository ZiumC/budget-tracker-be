namespace BudgetTracker.Models.Dtos.Statistics
{
    public class GetStatisticsSumDto
    {
        public required PlannedSum PlannedPayment { get; set; }
        public required RegularSum RegularPayment { get; set; }
        public required IncomeSum Income { get; set; }

        public class PlannedSum
        {
            public decimal Estimated { get; set; }
            public decimal RealPrice { get; set; }
            public decimal Paid { get; set; }
        }
        public class RegularSum
        {
            public decimal Price { get; set; }
            public decimal Refund { get; set; }
            public decimal Paid { get; set; }
            public decimal PaidRefundSurplus { get; set; }
        }
        public class IncomeSum
        {
            public decimal Wage { get; set; }
            public decimal Savings { get; set; }
            public decimal BudgetSurplus { get; set; }
            public decimal SavingsSurplus { get; set; }
        }
    }
}
