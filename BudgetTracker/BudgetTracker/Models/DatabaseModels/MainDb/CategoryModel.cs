namespace BudgetTracker.Models.DatabaseModels.MainDb
{
    public class CategoryModel : OwnedEntity
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTime DateUpdated { get; set; }
        public required string Description { get; set; }
    }
}
