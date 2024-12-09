namespace BudgetTracker.Models.Dtos
{
    public class IncomeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Wage { get; set; } 
        public DateTime DateUpdated { get; set; }
        public bool IsSurplus { get; set; }
    }
}
