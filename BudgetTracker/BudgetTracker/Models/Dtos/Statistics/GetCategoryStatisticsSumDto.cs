namespace BudgetTracker.Models.Dtos.Statistics
{
    public class GetCategoryStatisticsSumDto  
    {
        public decimal Needs { get; set; }
        public decimal Wants { get; set; }
        public decimal Savings { get; set; }
    }
}
