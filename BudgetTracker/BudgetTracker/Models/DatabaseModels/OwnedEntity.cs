namespace BudgetTracker.Models.DatabaseModels
{
    public abstract class OwnedEntity
    {
        public Guid OwnerId { get; set; }
    }
}
