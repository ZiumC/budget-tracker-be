namespace BudgetTracker.Models.Dtos.Statistics
{
    public class GetBudgetStatisticsSumDto
    {
        public required string BudgetName { get; set; }
        public required DateTime DateStart { get; set; }
        public required GetStatisticsSumDto Statistics { get; set; }
    }
}
