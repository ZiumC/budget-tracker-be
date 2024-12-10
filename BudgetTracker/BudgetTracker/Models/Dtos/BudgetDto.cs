namespace BudgetTracker.Models.Dtos
{
    public class BudgetDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
    }
}
