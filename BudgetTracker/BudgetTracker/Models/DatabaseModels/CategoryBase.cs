namespace BudgetTracker.Models.DatabaseModels
{
    public class CategoryBase
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTime DateUpdated { get; set; }
        public required string Description { get; set; }
    }
}
