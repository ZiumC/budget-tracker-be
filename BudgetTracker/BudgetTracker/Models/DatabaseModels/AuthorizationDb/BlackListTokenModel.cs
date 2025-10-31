namespace BudgetTracker.Models.DatabaseModels.AuthorizationDb
{
    public class BlackListTokenModel
    {
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public required string AccessToken { get; set; }
        public required DateTime DateCreated { get; set; }
    }
}
