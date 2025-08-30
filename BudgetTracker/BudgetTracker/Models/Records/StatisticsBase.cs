namespace BudgetTracker.Models.Records
{
    public record StatisticsBase
    {
        public required string CategoryName { get; set; }
    }

    public record IncomeStatsDto : StatisticsBase
    {
        public decimal IncomeSum { get; set; }
        public decimal SavingsSum { get; set; }
    }

    public record ReguralPaymentStatsDto : StatisticsBase
    {
        public decimal PriceSum { get; set; }
        public decimal RefundSum { get; set; }
    }
    public record PlannedPaymentStatsDto : StatisticsBase
    {
        public decimal EstimatedSum { get; set; }
        public decimal PriceSum { get; set; }
    }
}
