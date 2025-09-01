namespace BudgetTracker.Models.Records
{
    public record Statistics
    {
        public required string CategoryName { get; set; }
    }

    public record IncomeStatistics : Statistics
    {
        public decimal IncomeSum { get; set; }
        public decimal SavingsSum { get; set; }
    }

    public record ReguralPaymentStatistics : Statistics
    {
        public decimal PriceSum { get; set; }
        public decimal RefundSum { get; set; }
    }
    public record PlannedPaymentStatistics : Statistics
    {
        public decimal EstimatedSum { get; set; }
        public decimal PriceSum { get; set; }
    }
}
