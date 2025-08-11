namespace BudgetTracker.Models.Dtos.Statistics
{
    public class StatisticsBaseDto
    {
        public required string CategoryName { get; set; }
    }

    public class IncomeStatsDto : StatisticsBaseDto
    {
        public decimal IncomeSum { get; set; }
        public decimal SavingsSum { get; set; }
    }

    public class ReguralPaymentStatsDto : StatisticsBaseDto
    {
        public decimal PriceSum { get; set; }
        public decimal RefundSum { get; set; }
    }
    public class PlannedPaymentStatsDto : StatisticsBaseDto
    {
        public decimal EstimatedSum { get; set; }
        public decimal PriceSum { get; set; }
    }
}
