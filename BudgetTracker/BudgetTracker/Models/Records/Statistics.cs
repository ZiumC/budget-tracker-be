namespace BudgetTracker.Models.Records
{
    public record Statistics
    {
        public string? CategoryName { get; set; }
    }

    public record IncomeStatisticsSum : Statistics
    {
        public decimal IncomeSum { get; set; }
        public decimal SavingsSum { get; set; }
    }

    public record RegularPaymentStatisticsSum : Statistics
    {
        public decimal PriceSum { get; set; }
        public decimal RefundSum { get; set; }
    }
    public record PlannedPaymentStatisticsSum : Statistics
    {
        public decimal EstimatedSum { get; set; }
        public decimal PriceSum { get; set; }
    }
}
