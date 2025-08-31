namespace BudgetTracker.Models.Dtos.Statistics
{
    public class GetCategoryStatsSumDto  
    {
        public decimal Needs { get; set; }
        public decimal Wants { get; set; }
        public decimal Savings { get; set; }
    }
}
