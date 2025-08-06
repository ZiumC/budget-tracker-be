namespace BudgetTracker.Models.Dtos
{
    public class StatisticsBaseDto
    {
        public string CategoryName { get; set; }
    }

    public class IncomeStatisticsDto : StatisticsBaseDto
    {
        public decimal IncomeSum { get; set; }
        public decimal SavingsSum { get; set; }
    }

}
